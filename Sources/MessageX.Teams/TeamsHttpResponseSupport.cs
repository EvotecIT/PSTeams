using System.Net.Http;

namespace MessageX.Teams;

internal static class TeamsHttpResponseSupport {
    private static readonly string[] CorrelationHeaders = {
        "X-Correlating-OperationId", "request-id", "x-ms-request-id", "client-request-id"
    };

    public static MessageErrorKind Classify(int statusCode) => statusCode switch {
        401 => MessageErrorKind.Authentication,
        403 => MessageErrorKind.Authorization,
        404 or 410 => MessageErrorKind.NotFound,
        408 => MessageErrorKind.Transient,
        429 => MessageErrorKind.RateLimited,
        >= 500 => MessageErrorKind.Transient,
        _ => MessageErrorKind.Validation
    };

    public static string? ReadCorrelationId(HttpResponseMessage response) {
        foreach (var name in CorrelationHeaders) {
            if (response.Headers.TryGetValues(name, out var values)) {
                var value = values.FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(value)) {
                    return value;
                }
            }
        }
        return null;
    }

    public static TimeSpan? ReadRetryAfter(HttpResponseMessage response) {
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
