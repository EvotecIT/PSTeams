using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MessageX.Discord;

/// <summary>Creates and changes Discord threads as a bot.</summary>
internal sealed class DiscordThreadClient {
    private readonly DiscordConnection _connection;
    private readonly HttpClient _httpClient;

    public DiscordThreadClient(DiscordConnection connection, HttpClient httpClient) {
        _connection = connection;
        _httpClient = httpClient;
    }

    public Task<DiscordDeliveryResult> CreateAsync(
        DiscordThread thread, DiscordMessageTarget channel, CancellationToken cancellationToken) {
        if (channel is null) {
            throw new ArgumentNullException(nameof(channel));
        }
        if (channel.DeliveryMethod != DiscordDeliveryMethod.BotChannel) {
            throw new ArgumentException("A Discord thread starts in a channel of the bot.", nameof(channel));
        }
        var payload = CreatePayload(thread);
        payload["type"] = thread.IsPrivate ? 12 : 11;
        return ExecuteAsync(
            HttpMethod.Post, $"channels/{channel.ChannelId}/threads", payload, channel.GuildId, "thread creation", cancellationToken);
    }

    public Task<DiscordDeliveryResult> CreateAsync(
        DiscordThread thread, MessageReference message, CancellationToken cancellationToken) {
        var coordinates = DiscordLifecycleReference.Validate(message, MessageCapabilities.None);
        if (message.ThreadId is not null || message.ConversationKind == MessageConversationKind.DirectMessage) {
            throw new ArgumentException("Discord starts threads only from messages in a channel.", nameof(message));
        }
        var payload = CreatePayload(thread);
        if (thread.IsPrivate) {
            throw new ArgumentException("A Discord thread that starts from a message is always public.", nameof(thread));
        }
        return ExecuteAsync(
            HttpMethod.Post,
            $"channels/{coordinates.ConversationId}/messages/{coordinates.MessageId}/threads",
            payload,
            message.ScopeId,
            "thread creation",
            cancellationToken);
    }

    public Task<DiscordDeliveryResult> UpdateAsync(
        string threadId, DiscordThreadUpdate update, CancellationToken cancellationToken) {
        var id = DiscordSnowflake.Normalize(threadId, nameof(threadId));
        if (update is null) {
            throw new ArgumentNullException(nameof(update));
        }
        var payload = new Dictionary<string, object?>();
        if (update.Name is not null) {
            payload["name"] = ValidateName(update.Name);
        }
        if (update.Archived is not null) {
            payload["archived"] = update.Archived;
        }
        if (update.Locked is not null) {
            payload["locked"] = update.Locked;
        }
        AddAutoArchive(payload, update.AutoArchiveMinutes);
        if (payload.Count == 0) {
            throw new ArgumentException("A Discord thread update requires at least one change.", nameof(update));
        }
        return ExecuteAsync(new HttpMethod("PATCH"), $"channels/{id}", payload, null, "thread update", cancellationToken);
    }

    private async Task<DiscordDeliveryResult> ExecuteAsync(
        HttpMethod method,
        string path,
        Dictionary<string, object?> payload,
        string? guildId,
        string operation,
        CancellationToken cancellationToken) {
        using var request = new HttpRequestMessage(method, new Uri(DiscordConnection.DefaultApiBaseUri, path)) {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bot", _connection.BotToken);
        return await DiscordLifecycleHttp.ExecuteAsync(
            _httpClient,
            request,
            operation,
            (response, body) => DiscordHttpResponseSupport.CreateThreadResult(response, body, guildId),
            cancellationToken).ConfigureAwait(false);
    }

    private static Dictionary<string, object?> CreatePayload(DiscordThread thread) {
        if (thread is null) {
            throw new ArgumentNullException(nameof(thread));
        }
        var payload = new Dictionary<string, object?> { ["name"] = ValidateName(thread.Name) };
        AddAutoArchive(payload, thread.AutoArchiveMinutes);
        return payload;
    }

    private static string ValidateName(string name) => string.IsNullOrWhiteSpace(name) || name.Length > 100
        ? throw new ArgumentException("Discord thread names require 1 to 100 characters.", nameof(name))
        : name;

    private static void AddAutoArchive(Dictionary<string, object?> payload, int? minutes) {
        if (minutes is null) {
            return;
        }
        if (minutes is not (60 or 1440 or 4320 or 10080)) {
            throw new ArgumentException("Discord hides inactive threads after 60, 1440, 4320, or 10080 minutes.", nameof(minutes));
        }
        payload["auto_archive_duration"] = minutes;
    }
}
