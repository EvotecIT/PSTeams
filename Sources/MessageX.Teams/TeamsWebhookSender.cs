using System.IO;
using System.Net.Http;
using System.Text;

namespace MessageX.Teams;

/// <summary>Posts messages to Teams Workflow webhooks.</summary>
internal sealed class TeamsWebhookSender {
    private readonly HttpClient _httpClient;

    internal HttpClient HttpClient => _httpClient;

    public TeamsWebhookSender(HttpClient httpClient) {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task<TeamsDeliveryResult> SendAsync(
        TeamsMessageRequest message,
        TeamsMessageTarget target,
        CancellationToken cancellationToken = default) {
        if (message is null) {
            throw new ArgumentNullException(nameof(message));
        }
        if (target is null) {
            throw new ArgumentNullException(nameof(target));
        }

        var jsonBody = TeamsMessageRenderer.Render(message);
        TeamsMessageTarget.ValidateUri(target.TargetUri);

        using var operationCancellation = MessageHttpClientFactory.CreateOperationCancellation(
            _httpClient,
            cancellationToken);
        try {
            return await SendJsonCoreAsync(jsonBody, target, operationCancellation.Token).ConfigureAwait(false);
        } catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) {
            throw new MessageDeliveryException(
                "Teams webhook request timed out.",
                MessageErrorKind.Transient);
        } catch (Exception exception) when (exception is HttpRequestException or IOException) {
            cancellationToken.ThrowIfCancellationRequested();
            throw new MessageDeliveryException(
                "Teams webhook request failed.",
                MessageErrorKind.Transient);
        }
    }

    private async Task<TeamsDeliveryResult> SendJsonCoreAsync(
        string jsonBody,
        TeamsMessageTarget target,
        CancellationToken cancellationToken) {
        using var request = new HttpRequestMessage(HttpMethod.Post, target.TargetUri) {
            Content = new StringContent(jsonBody, Encoding.UTF8, "application/json")
        };
        using var response = await _httpClient
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
        var responseBody = await MessageHttpResponseReader
            .ReadUtf8BodyAsync(response, cancellationToken)
            .ConfigureAwait(false);

        var statusCode = (int)response.StatusCode;
        var isSuccess = response.IsSuccessStatusCode;
        return new TeamsDeliveryResult {
            DeliveryMethod = target.DeliveryMethod,
            Target = string.IsNullOrWhiteSpace(target.DisplayName) ? target.TargetUri.Host : target.DisplayName!,
            IsSuccess = isSuccess,
            StatusCode = statusCode,
            ResponseBody = responseBody,
            CorrelationId = ReadCorrelationId(response),
            RetryAfter = ReadRetryAfter(response),
            ErrorKind = isSuccess ? MessageErrorKind.Unknown : ClassifyFailure(statusCode),
            ErrorMessage = isSuccess ? null : $"Teams Workflow returned HTTP status {statusCode}."
        };
    }

    private static MessageErrorKind ClassifyFailure(int statusCode) {
        return statusCode switch {
            401 => MessageErrorKind.Authentication,
            403 => MessageErrorKind.Authorization,
            404 or 410 => MessageErrorKind.NotFound,
            408 => MessageErrorKind.Transient,
            429 => MessageErrorKind.RateLimited,
            >= 500 => MessageErrorKind.Transient,
            _ => MessageErrorKind.Validation
        };
    }

    private static string? ReadCorrelationId(HttpResponseMessage response) {
        foreach (var name in new[] { "request-id", "x-ms-request-id", "client-request-id" }) {
            if (response.Headers.TryGetValues(name, out var values)) {
                var value = values.FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(value)) {
                    return value;
                }
            }
        }

        return null;
    }

    private static TimeSpan? ReadRetryAfter(HttpResponseMessage response) {
        var retryAfter = response.Headers.RetryAfter;
        if (retryAfter?.Delta is not null) {
            return retryAfter.Delta;
        }

        if (retryAfter?.Date is not null) {
            var delay = retryAfter.Date.Value - DateTimeOffset.UtcNow;
            return delay > TimeSpan.Zero ? delay : TimeSpan.Zero;
        }

        return null;
    }
}
