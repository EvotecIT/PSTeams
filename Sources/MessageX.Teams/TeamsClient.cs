using System.Net.Http;

namespace MessageX.Teams;

/// <summary>
/// Everything MessageX can do in Microsoft Teams. Workflow webhooks work without a connection. Channels, chats,
/// people, replies, changes, and deletion need a client created with a <see cref="TeamsConnection"/>.
/// </summary>
public sealed class TeamsClient :
    IMessageSender<TeamsMessageRequest, TeamsMessageTarget, TeamsDeliveryResult>,
    IMessageLifecycleClient<TeamsMessageRequest, TeamsDeliveryResult>,
    IDisposable {
    private static readonly HttpClient SharedHttpClient = MessageHttpClientFactory.CreateClient();

    private readonly HttpClient _httpClient;
    private readonly bool _ownsHttpClient;
    private readonly TeamsConnection? _connection;

    /// <summary>Creates a webhook client that shares one HTTP connection pool with other default clients.</summary>
    public TeamsClient() : this(null, SharedHttpClient, ownsHttpClient: false) {
    }

    /// <summary>Creates a webhook client with its own proxy, timeout, retry, and user-agent settings.</summary>
    public TeamsClient(MessageHttpTransportOptions options)
        : this(null, CreateHttpClient(options), ownsHttpClient: true) {
    }

    /// <summary>Creates a webhook client over an HTTP client that the caller owns.</summary>
    public TeamsClient(HttpClient httpClient) : this(null, httpClient, ownsHttpClient: false) {
    }

    /// <summary>Creates a bot client that shares one HTTP connection pool with other default clients.</summary>
    public TeamsClient(TeamsConnection connection)
        : this(Require(connection), SharedHttpClient, ownsHttpClient: false) {
    }

    /// <summary>Creates a bot client with its own proxy, timeout, retry, and user-agent settings.</summary>
    public TeamsClient(TeamsConnection connection, MessageHttpTransportOptions options)
        : this(Require(connection), CreateHttpClient(options), ownsHttpClient: true) {
    }

    /// <summary>Creates a bot client over an HTTP client that the caller owns.</summary>
    public TeamsClient(TeamsConnection connection, HttpClient httpClient)
        : this(Require(connection), httpClient, ownsHttpClient: false) {
    }

    private TeamsClient(TeamsConnection? connection, HttpClient httpClient, bool ownsHttpClient) {
        _connection = connection;
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _ownsHttpClient = ownsHttpClient;
    }

    /// <summary>Whether the client can use bot operations.</summary>
    public bool IsConnected => _connection is not null;

    /// <summary>Sends a message to a Workflow webhook, channel, chat, or person.</summary>
    public Task<TeamsDeliveryResult> SendAsync(
        TeamsMessageRequest message,
        TeamsMessageTarget target,
        CancellationToken cancellationToken = default) {
        if (message is null) {
            throw new ArgumentNullException(nameof(message));
        }
        if (target is null) {
            throw new ArgumentNullException(nameof(target));
        }
        return target.DeliveryMethod == TeamsDeliveryMethod.Bot
            ? Bot.SendAsync(message, target, cancellationToken)
            : new TeamsWebhookSender(_httpClient).SendAsync(message, target, cancellationToken);
    }

    /// <summary>
    /// Answers a message that the bot sent or received. The answer joins the thread in a channel. In a chat, it
    /// is a new message.
    /// </summary>
    public Task<TeamsDeliveryResult> ReplyAsync(
        TeamsMessageRequest message,
        MessageReference reference,
        CancellationToken cancellationToken = default) =>
        Bot.ReplyAsync(message ?? throw new ArgumentNullException(nameof(message)), reference, cancellationToken);

    /// <summary>Replaces the content of a message sent by the bot.</summary>
    public Task<TeamsDeliveryResult> UpdateAsync(
        TeamsMessageRequest message,
        MessageReference reference,
        CancellationToken cancellationToken = default) =>
        Bot.UpdateAsync(message ?? throw new ArgumentNullException(nameof(message)), reference, cancellationToken);

    /// <summary>Deletes a message sent by the bot.</summary>
    public Task<TeamsDeliveryResult> DeleteAsync(
        MessageReference reference,
        CancellationToken cancellationToken = default) =>
        Bot.DeleteAsync(reference, cancellationToken);

    /// <inheritdoc />
    public void Dispose() {
        if (_ownsHttpClient) {
            _httpClient.Dispose();
        }
    }

    private TeamsBotSender Bot => new(_connection ?? throw new InvalidOperationException(
        "This Teams operation requires a client created with a TeamsConnection."), _httpClient);

    private static TeamsConnection Require(TeamsConnection connection) =>
        connection ?? throw new ArgumentNullException(nameof(connection));

    private static HttpClient CreateHttpClient(MessageHttpTransportOptions options) =>
        MessageHttpClientFactory.CreateClient(options ?? throw new ArgumentNullException(nameof(options)));
}
