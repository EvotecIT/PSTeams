using System.Diagnostics;
using System.Net.Http;

namespace MessageX.Core;

/// <summary>
/// Repeats a request that the provider rejected with HTTP 429 after the requested delay.
/// Other failures are not repeated, because the message may already have been delivered.
/// </summary>
internal sealed class MessageRetryHandler : DelegatingHandler {
    private const int TooManyRequests = 429;
    private readonly int _maximumRetries;
    private readonly TimeSpan _timeout;

    public MessageRetryHandler(HttpMessageHandler innerHandler, int maximumRetries, TimeSpan timeout)
        : base(innerHandler) {
        _maximumRetries = maximumRetries;
        _timeout = timeout;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken) {
        var elapsed = Stopwatch.StartNew();
        for (var attempt = 0; ; attempt++) {
            var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
            if ((int)response.StatusCode != TooManyRequests || attempt >= _maximumRetries ||
                !CanRepeat(request.Content) || ReadDelay(response) is not { } delay ||
                _timeout != Timeout.InfiniteTimeSpan && elapsed.Elapsed + delay >= _timeout) {
                return response;
            }
            response.Dispose();
            await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
        }
    }

    // A stream may already be consumed, so only buffered content is sent again.
    private static bool CanRepeat(HttpContent? content) => content switch {
        null => true,
        ByteArrayContent => true,
        MultipartContent parts => parts.All(CanRepeat),
        _ => false
    };

    private static TimeSpan? ReadDelay(HttpResponseMessage response) {
        var header = response.Headers.RetryAfter;
        var delay = header?.Delta ?? header?.Date - DateTimeOffset.UtcNow;
        return delay < TimeSpan.Zero ? TimeSpan.Zero : delay;
    }
}
