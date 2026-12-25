using System.Net.Http;

namespace MessageX.Teams;

/// <summary>
/// Identity of a Teams bot. Reuse one connection, because it keeps the access token until shortly before it expires.
/// </summary>
public sealed class TeamsConnection : IProviderCapabilities {
    private readonly TeamsTokenSource? _tokenSource;
    private readonly Func<CancellationToken, Task<string>>? _getToken;

    private TeamsConnection(
        string appId, string tenantId, Uri serviceUri, string? clientSecret, Func<CancellationToken, Task<string>>? getToken) {
        AppId = RequireGuid(appId, nameof(appId), "The bot application identifier");
        TenantId = RequireGuid(tenantId, nameof(tenantId), "The Microsoft Entra tenant identifier");
        ServiceUri = NormalizeServiceUri(serviceUri);
        _getToken = getToken;
        if (clientSecret is not null) {
            _tokenSource = new TeamsTokenSource(AppId, clientSecret, TenantId, IsUnitedStatesGovernment(ServiceUri));
        }
    }

    /// <summary>Teams service address for commercial tenants.</summary>
    public static Uri DefaultServiceUri { get; } = new("https://smba.trafficmanager.net/teams/");

    /// <summary>Bot application identifier.</summary>
    public string AppId { get; }

    /// <summary>Microsoft Entra tenant that uses the bot.</summary>
    public string TenantId { get; }

    /// <summary>Teams service address.</summary>
    public Uri ServiceUri { get; }

    /// <inheritdoc />
    public MessageCapabilities Capabilities =>
        MessageCapabilities.Send | MessageCapabilities.Reply | MessageCapabilities.Update | MessageCapabilities.Delete;

    /// <summary>Creates a connection for a single-tenant bot that signs in with a client secret.</summary>
    /// <param name="appId">Bot application identifier.</param>
    /// <param name="clientSecret">Client secret of the application.</param>
    /// <param name="tenantId">Microsoft Entra tenant identifier.</param>
    /// <param name="serviceUri">Teams service address. It is needed only for government clouds.</param>
    public static TeamsConnection ForClientSecret(
        string appId, string clientSecret, string tenantId, Uri? serviceUri = null) {
        if (string.IsNullOrWhiteSpace(clientSecret)) {
            throw new ArgumentException("A client secret is required.", nameof(clientSecret));
        }
        return new TeamsConnection(appId, tenantId, serviceUri ?? DefaultServiceUri, clientSecret, null);
    }

    /// <summary>
    /// Creates a connection that asks your code for an access token, for example from a managed identity or a certificate.
    /// </summary>
    /// <param name="appId">Bot application identifier.</param>
    /// <param name="getToken">Returns a token for the Bot Framework. It runs for every request, so it should cache.</param>
    /// <param name="tenantId">Microsoft Entra tenant identifier.</param>
    /// <param name="serviceUri">Teams service address. It is needed only for government clouds.</param>
    public static TeamsConnection ForTokenProvider(
        string appId, Func<CancellationToken, Task<string>> getToken, string tenantId, Uri? serviceUri = null) =>
        new(appId, tenantId, serviceUri ?? DefaultServiceUri, null,
            getToken ?? throw new ArgumentNullException(nameof(getToken)));

    /// <inheritdoc />
    public override string ToString() => $"Teams bot {AppId}";

    internal async Task<string> GetTokenAsync(HttpClient httpClient, CancellationToken cancellationToken) {
        var token = _tokenSource is not null
            ? await _tokenSource.GetAsync(httpClient, cancellationToken).ConfigureAwait(false)
            : await _getToken!(cancellationToken).ConfigureAwait(false);
        return string.IsNullOrWhiteSpace(token)
            ? throw new MessageDeliveryException("No access token is available for the Teams bot.", MessageErrorKind.Authentication)
            : token;
    }

    internal void ForgetToken(string token) => _tokenSource?.Forget(token);

    private static bool IsUnitedStatesGovernment(Uri serviceUri) =>
        serviceUri.Host.EndsWith(".us", StringComparison.OrdinalIgnoreCase);

    // The access token goes to this address, so only Microsoft hosts are accepted.
    private static Uri NormalizeServiceUri(Uri uri) {
        if (!uri.IsAbsoluteUri || uri.Scheme != Uri.UriSchemeHttps || !uri.IsDefaultPort ||
            uri.UserInfo.Length > 0 || uri.Query.Length > 0 || uri.Fragment.Length > 0 ||
            !(uri.Host.Equals("smba.trafficmanager.net", StringComparison.OrdinalIgnoreCase) ||
              uri.Host.EndsWith(".teams.microsoft.com", StringComparison.OrdinalIgnoreCase) ||
              uri.Host.EndsWith(".teams.microsoft.us", StringComparison.OrdinalIgnoreCase))) {
            throw new ArgumentException("The Teams service address must be an official Microsoft HTTPS address.", nameof(uri));
        }
        return uri.AbsoluteUri.EndsWith("/", StringComparison.Ordinal) ? uri : new Uri(uri.AbsoluteUri + "/");
    }

    private static string RequireGuid(string value, string parameterName, string subject) =>
        Guid.TryParse(value, out var identifier)
            ? identifier.ToString("D")
            : throw new ArgumentException(subject + " must be a GUID.", parameterName);
}
