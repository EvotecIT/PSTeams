using System.Net.Http;

namespace MessageX.Teams;

/// <summary>Sends messages to Microsoft Teams.</summary>
public sealed class TeamsClient :
    IMessageSender<TeamsMessageRequest, TeamsMessageTarget, TeamsDeliveryResult>,
    IDisposable {
    private static readonly HttpClient SharedHttpClient = MessageHttpClientFactory.CreateClient();

    private readonly TeamsWebhookSender _webhook;
    private readonly HttpClient? _ownedHttpClient;

    /// <summary>Creates a client that shares one HTTP connection pool with other default clients.</summary>
    public TeamsClient() : this(SharedHttpClient) {
    }

    /// <summary>Creates a client with its own proxy, timeout, retry, and user-agent settings.</summary>
    public TeamsClient(MessageHttpTransportOptions options)
        : this(MessageHttpClientFactory.CreateClient(options ?? throw new ArgumentNullException(nameof(options)))) {
        _ownedHttpClient = _webhook.HttpClient;
    }

    /// <summary>Creates a client over an HTTP client that the caller owns.</summary>
    public TeamsClient(HttpClient httpClient) {
        _webhook = new TeamsWebhookSender(httpClient);
    }

    /// <summary>Sends a message to a Teams Workflow webhook.</summary>
    public Task<TeamsDeliveryResult> SendAsync(
        TeamsMessageRequest message,
        TeamsMessageTarget target,
        CancellationToken cancellationToken = default) =>
        _webhook.SendAsync(message, target, cancellationToken);

    /// <inheritdoc />
    public void Dispose() => _ownedHttpClient?.Dispose();
}
