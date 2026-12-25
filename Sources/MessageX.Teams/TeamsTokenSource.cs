using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace MessageX.Teams;

/// <summary>Signs a bot in with its client secret and keeps the access token.</summary>
internal sealed class TeamsTokenSource {
    private static readonly TimeSpan RenewalMargin = TimeSpan.FromMinutes(5);
    private static readonly Regex EntraError = new("AADSTS[0-9]+", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly Uri _endpoint;
    private readonly KeyValuePair<string, string>[] _form;
    private string? _token;
    private Stopwatch _age = new();
    private TimeSpan _lifetime;

    public TeamsTokenSource(string appId, string clientSecret, string tenantId, bool unitedStatesGovernment) {
        var zone = unitedStatesGovernment ? "us" : "com";
        _endpoint = new Uri($"https://login.microsoftonline.{zone}/{tenantId}/oauth2/v2.0/token");
        _form = new[] {
            new KeyValuePair<string, string>("grant_type", "client_credentials"),
            new KeyValuePair<string, string>("client_id", appId),
            new KeyValuePair<string, string>("client_secret", clientSecret),
            new KeyValuePair<string, string>("scope", $"https://api.botframework.{zone}/.default")
        };
    }

    public async Task<string> GetAsync(HttpClient httpClient, CancellationToken cancellationToken) {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try {
            var token = _token;
            if (token is null || _age.Elapsed >= _lifetime) {
                token = await RequestAsync(httpClient, cancellationToken).ConfigureAwait(false);
                _token = token;
            }
            return token;
        } finally {
            _gate.Release();
        }
    }

    /// <summary>Drops a token that Teams refused, so that the next request signs in again.</summary>
    public void Forget(string token) => Interlocked.CompareExchange(ref _token, null, token);

    private async Task<string> RequestAsync(HttpClient httpClient, CancellationToken cancellationToken) {
        var age = Stopwatch.StartNew();
        using var request = new HttpRequestMessage(HttpMethod.Post, _endpoint) { Content = new FormUrlEncodedContent(_form) };
        using var response = await httpClient
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
        var body = await MessageHttpResponseReader.ReadUtf8BodyAsync(response, cancellationToken).ConfigureAwait(false);
        var statusCode = (int)response.StatusCode;
        try {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            if (response.IsSuccessStatusCode &&
                root.TryGetProperty("access_token", out var token) && !string.IsNullOrWhiteSpace(token.GetString())) {
                var lifetime = TimeSpan.FromSeconds(
                    root.TryGetProperty("expires_in", out var seconds) && seconds.TryGetInt32(out var value) ? value : 0);
                _age = age;
                _lifetime = lifetime > RenewalMargin + RenewalMargin ? lifetime - RenewalMargin : TimeSpan.Zero;
                return token.GetString()!;
            }
            if (!response.IsSuccessStatusCode) {
                throw Refused(statusCode, root);
            }
        } catch (Exception exception) when (exception is JsonException or InvalidOperationException) {
            // The answer did not come from Microsoft Entra, for example because a proxy replaced it.
        }
        throw new MessageDeliveryException(
            $"Microsoft Entra returned an unexpected answer with HTTP status {statusCode}.",
            MessageErrorKind.Transient,
            statusCode);
    }

    private static MessageDeliveryException Refused(int statusCode, JsonElement root) {
        // The description can contain identifiers, so only its error number is kept.
        var description = root.TryGetProperty("error_description", out var text) ? text.GetString() : null;
        var match = EntraError.Match(description ?? string.Empty);
        var code = match.Success ? match.Value : root.TryGetProperty("error", out var error) ? error.GetString() : null;
        code = MessageDiagnosticToken.Normalize(code);
        var kind = statusCode == 429 ? MessageErrorKind.RateLimited
            : statusCode >= 500 ? MessageErrorKind.Transient
            : MessageErrorKind.Authentication;
        return new MessageDeliveryException(
            $"Microsoft Entra refused to sign the Teams bot in{(code is null ? "." : $" with '{code}'.")} " +
            "Check the application, the client secret, and the tenant.",
            kind, statusCode, code);
    }
}
