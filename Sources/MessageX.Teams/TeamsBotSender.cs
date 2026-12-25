using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MessageX.Teams;

/// <summary>Calls the Bot Connector service of Teams.</summary>
internal sealed class TeamsBotSender {
    private const MessageCapabilities OwnMessage =
        MessageCapabilities.Reply | MessageCapabilities.Update | MessageCapabilities.Delete;
    private readonly TeamsConnection _connection;
    private readonly HttpClient _httpClient;

    public TeamsBotSender(TeamsConnection connection, HttpClient httpClient) {
        _connection = connection;
        _httpClient = httpClient;
    }

    public async Task<TeamsDeliveryResult> SendAsync(
        TeamsMessageRequest message, TeamsMessageTarget target, CancellationToken cancellationToken) {
        var json = TeamsMessageRenderer.Render(message);
        var conversationId = target.ConversationId;
        if (target.UserId is not null) {
            var opened = await OpenDirectMessageAsync(target, cancellationToken).ConfigureAwait(false);
            if (!opened.IsSuccess) {
                return opened;
            }
            conversationId = opened.Reference!.ConversationId;
        }
        var address = TeamsConversationAddress.ForConversation(conversationId!);
        return await ExecuteAsync(
            HttpMethod.Post,
            $"v3/conversations/{address.Path}/activities",
            json,
            target.ToString(),
            id => Reference(address, id, target.ConversationKind),
            cancellationToken).ConfigureAwait(false);
    }

    public Task<TeamsDeliveryResult> ReplyAsync(
        TeamsMessageRequest message, MessageReference reference, CancellationToken cancellationToken) {
        var address = TeamsConversationAddress.ForMessage(reference);
        // A channel thread is part of the address. A chat needs the message that is answered.
        var answered = address.ThreadId is null ? "/" + Uri.EscapeDataString(reference.MessageId!) : string.Empty;
        return ExecuteAsync(
            HttpMethod.Post,
            $"v3/conversations/{address.Path}/activities{answered}",
            TeamsMessageRenderer.Render(message),
            "Reply",
            id => Reference(address, id, Kind(address, reference)),
            cancellationToken);
    }

    public Task<TeamsDeliveryResult> UpdateAsync(
        TeamsMessageRequest message, MessageReference reference, CancellationToken cancellationToken) {
        var address = TeamsConversationAddress.ForMessage(reference);
        return ExecuteAsync(
            HttpMethod.Put,
            MessagePath(address, reference),
            TeamsMessageRenderer.Render(message),
            "Update",
            _ => Reference(address, reference.MessageId, Kind(address, reference)),
            cancellationToken);
    }

    public Task<TeamsDeliveryResult> DeleteAsync(MessageReference reference, CancellationToken cancellationToken) {
        var address = TeamsConversationAddress.ForMessage(reference);
        return ExecuteAsync(HttpMethod.Delete, MessagePath(address, reference), null, "Delete", static _ => null, cancellationToken);
    }

    // Teams returns the existing conversation when the bot already talked to the person.
    private async Task<TeamsDeliveryResult> OpenDirectMessageAsync(
        TeamsMessageTarget target, CancellationToken cancellationToken) {
        var json = JsonSerializer.Serialize(new Dictionary<string, object> {
            ["bot"] = new Dictionary<string, object> { ["id"] = "28:" + _connection.AppId },
            ["isGroup"] = false,
            ["members"] = new[] { new Dictionary<string, object> { ["id"] = target.UserId! } },
            ["tenantId"] = _connection.TenantId,
            ["channelData"] = new Dictionary<string, object> {
                ["tenant"] = new Dictionary<string, object> { ["id"] = _connection.TenantId }
            }
        });
        var result = await ExecuteAsync(
            HttpMethod.Post, "v3/conversations", json, target.ToString(),
            static id => new MessageReference(MessageProviders.Teams) { ConversationId = id },
            cancellationToken).ConfigureAwait(false);
        if (result.IsSuccess && string.IsNullOrWhiteSpace(result.Reference?.ConversationId)) {
            result.IsSuccess = false;
            result.Reference = null;
            result.ErrorKind = MessageErrorKind.Transient;
            result.ErrorMessage = "Teams did not return the conversation with this person.";
        }
        return result;
    }

    private async Task<TeamsDeliveryResult> ExecuteAsync(
        HttpMethod method,
        string path,
        string? json,
        string target,
        Func<string?, MessageReference?> createReference,
        CancellationToken cancellationToken) {
        using var operation = MessageHttpClientFactory.CreateOperationCancellation(_httpClient, cancellationToken);
        try {
            var token = await _connection.GetTokenAsync(_httpClient, operation.Token).ConfigureAwait(false);
            using var request = new HttpRequestMessage(method, new Uri(_connection.ServiceUri, path));
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            if (json is not null) {
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }
            using var response = await _httpClient
                .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, operation.Token).ConfigureAwait(false);
            var body = await MessageHttpResponseReader.ReadUtf8BodyAsync(response, operation.Token).ConfigureAwait(false);
            if ((int)response.StatusCode == 401) {
                _connection.ForgetToken(token);
            }
            return CreateResult(response, body, target, createReference);
        } catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) {
            throw new MessageDeliveryException("The Teams bot request timed out.", MessageErrorKind.Transient);
        } catch (Exception exception) when (exception is HttpRequestException or IOException) {
            cancellationToken.ThrowIfCancellationRequested();
            throw new MessageDeliveryException("The Teams bot request failed.", MessageErrorKind.Transient);
        }
    }

    private static TeamsDeliveryResult CreateResult(
        HttpResponseMessage response, string body, string target, Func<string?, MessageReference?> createReference) {
        var statusCode = (int)response.StatusCode;
        var (id, code) = Parse(body);
        var result = new TeamsDeliveryResult {
            DeliveryMethod = TeamsDeliveryMethod.Bot,
            Target = target,
            IsSuccess = response.IsSuccessStatusCode,
            StatusCode = statusCode,
            ResponseBody = body,
            ProviderCode = code,
            CorrelationId = TeamsHttpResponseSupport.ReadCorrelationId(response),
            RetryAfter = TeamsHttpResponseSupport.ReadRetryAfter(response)
        };
        if (result.IsSuccess) {
            result.Reference = createReference(id);
            return result;
        }
        // Teams documents 412 as a temporary failure for bots.
        result.ErrorKind = statusCode == 412 ? MessageErrorKind.Transient : TeamsHttpResponseSupport.Classify(statusCode);
        result.ErrorMessage = $"Teams rejected the bot request with HTTP status {statusCode}" +
            (result.ProviderCode is null ? "." : $" and '{result.ProviderCode}'.") +
            (statusCode switch {
                403 => " Check that the Teams app of the bot is installed for this person, chat, or team.",
                413 => " The message is too large.",
                _ => string.Empty
            });
        return result;
    }

    private static (string? Id, string? Code) Parse(string body) {
        if (string.IsNullOrWhiteSpace(body)) {
            return default;
        }
        try {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            return root.ValueKind == JsonValueKind.Object
                ? (Text(root, "id"),
                    root.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.Object ? Text(error, "code") : null)
                : default;
        } catch (JsonException) {
            return default;
        }
    }

    private static string? Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static string MessagePath(TeamsConversationAddress address, MessageReference reference) =>
        $"v3/conversations/{address.Path}/activities/{Uri.EscapeDataString(reference.MessageId!)}";

    private static MessageConversationKind Kind(TeamsConversationAddress address, MessageReference reference) =>
        address.ThreadId is not null ? MessageConversationKind.Channel : reference.ConversationKind;

    // Teams does not return an identifier in every case. Without one the message cannot be changed later.
    private MessageReference Reference(TeamsConversationAddress address, string? id, MessageConversationKind kind) =>
        new(MessageProviders.Teams, id) {
            ScopeId = _connection.TenantId,
            ConversationId = address.ConversationId,
            ConversationKind = kind,
            ThreadId = address.ThreadId,
            Capabilities = string.IsNullOrWhiteSpace(id) ? MessageCapabilities.None : OwnMessage
        };
}
