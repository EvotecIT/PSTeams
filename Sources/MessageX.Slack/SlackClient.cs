using System.Net.Http;

namespace MessageX.Slack;

/// <summary>
/// Everything MessageX can do in Slack. Incoming webhooks and interaction responses work without a
/// connection. All other operations need a client created with a <see cref="SlackConnection"/>.
/// </summary>
public sealed class SlackClient :
    IMessageSender<SlackMessageRequest, SlackMessageTarget, SlackDeliveryResult>,
    IMessageLifecycleClient<SlackMessageRequest, SlackDeliveryResult>,
    IReactionClient<SlackDeliveryResult>,
    IDisposable {
    private readonly HttpClient _httpClient;
    private readonly bool _ownsHttpClient;
    private readonly SlackConnection? _connection;

    /// <summary>Creates a webhook client that shares one HTTP connection pool with other default clients.</summary>
    public SlackClient() : this(null, SlackHttpClientPool.Shared, ownsHttpClient: false) {
    }

    /// <summary>Creates a webhook client with its own proxy, timeout, retry, and user-agent settings.</summary>
    public SlackClient(MessageHttpTransportOptions options)
        : this(null, CreateHttpClient(options), ownsHttpClient: true) {
    }

    /// <summary>Creates a webhook client over an HTTP client that the caller owns.</summary>
    public SlackClient(HttpClient httpClient) : this(null, httpClient, ownsHttpClient: false) {
    }

    /// <summary>Creates a bot client that shares one HTTP connection pool with other default clients.</summary>
    public SlackClient(SlackConnection connection)
        : this(Require(connection), SlackHttpClientPool.Shared, ownsHttpClient: false) {
    }

    /// <summary>Creates a bot client with its own proxy, timeout, retry, and user-agent settings.</summary>
    public SlackClient(SlackConnection connection, MessageHttpTransportOptions options)
        : this(Require(connection), CreateHttpClient(options), ownsHttpClient: true) {
    }

    /// <summary>Creates a bot client over an HTTP client that the caller owns.</summary>
    public SlackClient(SlackConnection connection, HttpClient httpClient)
        : this(Require(connection), httpClient, ownsHttpClient: false) {
    }

    private SlackClient(SlackConnection? connection, HttpClient httpClient, bool ownsHttpClient) {
        _connection = connection;
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _ownsHttpClient = ownsHttpClient;
    }

    /// <summary>Whether the client can use bot operations.</summary>
    public bool IsConnected => _connection is not null;

    /// <summary>Sends a message to an incoming webhook or a conversation.</summary>
    public Task<SlackDeliveryResult> SendAsync(
        SlackMessageRequest message,
        SlackMessageTarget target,
        CancellationToken cancellationToken = default) {
        if (message is null) {
            throw new ArgumentNullException(nameof(message));
        }
        if (target is null) {
            throw new ArgumentNullException(nameof(target));
        }
        return target.DeliveryMethod == SlackDeliveryMethod.IncomingWebhook
            ? new SlackIncomingWebhookSender(_httpClient).SendAsync(message, target, cancellationToken)
            : new SlackWebApiMessageSender(Connection, _httpClient).SendAsync(message, target, cancellationToken);
    }

    /// <summary>
    /// Shows a message to one member of a conversation. Slack delivers it only while that person is active and
    /// cannot change or delete it later.
    /// </summary>
    /// <param name="message">Message without reply broadcast or link preview options.</param>
    /// <param name="target">Channel or open conversation that includes the person.</param>
    /// <param name="userId">Slack user identifier.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    public Task<SlackDeliveryResult> SendEphemeralAsync(
        SlackMessageRequest message,
        SlackMessageTarget target,
        string userId,
        CancellationToken cancellationToken = default) =>
        Lifecycle.SendEphemeralAsync(
            message ?? throw new ArgumentNullException(nameof(message)),
            target ?? throw new ArgumentNullException(nameof(target)),
            userId,
            cancellationToken);

    /// <summary>Asks Slack to send a message later. The result describes the scheduled message.</summary>
    /// <param name="message">Message to send.</param>
    /// <param name="target">Conversation, or a user identifier for a direct message.</param>
    /// <param name="sendAt">Time in the future, up to 120 days ahead.</param>
    /// <param name="cancellationToken">Cancels the request, not the scheduled message.</param>
    public Task<SlackDeliveryResult> ScheduleAsync(
        SlackMessageRequest message,
        SlackMessageTarget target,
        DateTimeOffset sendAt,
        CancellationToken cancellationToken = default) =>
        Schedule.ScheduleAsync(
            message ?? throw new ArgumentNullException(nameof(message)),
            target ?? throw new ArgumentNullException(nameof(target)),
            sendAt,
            cancellationToken);

    /// <summary>Lists messages that this bot scheduled and Slack has not sent yet.</summary>
    /// <param name="conversationId">Limits the list to one conversation.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    public Task<IReadOnlyList<SlackScheduledMessage>> GetScheduledAsync(
        string? conversationId = null,
        CancellationToken cancellationToken = default) =>
        Schedule.ListAsync(conversationId, cancellationToken);

    /// <summary>Cancels a scheduled message. Slack refuses this in the last 60 seconds before it is sent.</summary>
    public Task<SlackDeliveryResult> CancelScheduledAsync(
        SlackScheduledMessage message,
        CancellationToken cancellationToken = default) {
        if (message is null) {
            throw new ArgumentNullException(nameof(message));
        }
        return Schedule.CancelAsync(message.ConversationId, message.Id, cancellationToken);
    }

    /// <summary>Finds an active person by email address, or returns null. The bot needs the users:read.email scope.</summary>
    public Task<SlackUser?> FindUserByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        new SlackUserDirectory(Connection, _httpClient).FindByEmailAsync(email, cancellationToken);

    /// <summary>Replaces the content of a message sent by the bot.</summary>
    public Task<SlackDeliveryResult> UpdateAsync(
        SlackMessageRequest message,
        MessageReference reference,
        CancellationToken cancellationToken = default) =>
        Lifecycle.UpdateAsync(message, reference, cancellationToken);

    /// <summary>Deletes a message sent by the bot.</summary>
    public Task<SlackDeliveryResult> DeleteAsync(
        MessageReference reference,
        CancellationToken cancellationToken = default) =>
        Lifecycle.DeleteAsync(reference, cancellationToken);

    /// <summary>Adds the bot's reaction, such as <c>eyes</c>, to a message.</summary>
    public Task<SlackDeliveryResult> AddReactionAsync(
        MessageReference reference,
        string reaction,
        CancellationToken cancellationToken = default) =>
        Lifecycle.AddReactionAsync(reference, reaction, cancellationToken);

    /// <summary>Removes the bot's reaction from a message.</summary>
    public Task<SlackDeliveryResult> RemoveReactionAsync(
        MessageReference reference,
        string reaction,
        CancellationToken cancellationToken = default) =>
        Lifecycle.RemoveReactionAsync(reference, reaction, cancellationToken);

    /// <summary>Opens a direct message with one to eight people and returns its reference.</summary>
    /// <param name="userIds">Slack user identifiers.</param>
    /// <param name="preventCreation">Only finds a conversation that already exists.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    public Task<SlackDeliveryResult> OpenDirectMessageAsync(
        IEnumerable<string> userIds,
        bool preventCreation = false,
        CancellationToken cancellationToken = default) =>
        new SlackConversationDirectory(Connection, _httpClient)
            .OpenDirectMessageAsync(userIds, preventCreation, cancellationToken);

    /// <summary>Uploads a file and optionally shares it in a conversation.</summary>
    public Task<SlackFileUploadResult> UploadFileAsync(
        SlackFileUploadRequest file,
        CancellationToken cancellationToken = default) =>
        new SlackExternalFileUploadClient(Connection, _httpClient).UploadAsync(file, cancellationToken);

    /// <summary>Opens a modal in response to a verified interaction.</summary>
    public Task<SlackViewResult> OpenModalAsync(
        SlackTransientInteractionContext interaction,
        SlackModalView view,
        CancellationToken cancellationToken = default) =>
        new SlackViewClient(Connection, _httpClient).OpenModalAsync(interaction, view, cancellationToken);

    /// <summary>Answers a verified interaction or slash command. No bot connection is needed.</summary>
    public Task<SlackDeliveryResult> RespondAsync(
        SlackTransientInteractionContext interaction,
        SlackInteractionResponseRequest response,
        CancellationToken cancellationToken = default) =>
        new SlackInteractionResponseClient(_httpClient).RespondAsync(interaction, response, cancellationToken);

    /// <inheritdoc />
    public void Dispose() {
        if (_ownsHttpClient) {
            _httpClient.Dispose();
        }
    }

    private SlackConnection Connection => _connection ?? throw new InvalidOperationException(
        "This Slack operation requires a client created with a SlackConnection.");

    private SlackScheduleClient Schedule => new(Connection, _httpClient);

    private SlackWebApiLifecycleClient Lifecycle => new(Connection, _httpClient);

    private static SlackConnection Require(SlackConnection connection) =>
        connection ?? throw new ArgumentNullException(nameof(connection));

    private static HttpClient CreateHttpClient(MessageHttpTransportOptions options) =>
        MessageHttpClientFactory.CreateClient(options ?? throw new ArgumentNullException(nameof(options)));
}
