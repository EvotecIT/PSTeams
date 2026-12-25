using System.Net.Http;

namespace MessageX.Discord;

/// <summary>
/// Everything MessageX can do in Discord. Incoming webhooks and interaction responses work without a
/// connection. All other operations need a client created with a <see cref="DiscordConnection"/>.
/// </summary>
public sealed class DiscordClient :
    IMessageSender<DiscordMessageRequest, DiscordMessageTarget, DiscordDeliveryResult>,
    IMessageLifecycleClient<DiscordMessageRequest, DiscordDeliveryResult>,
    IMessageReader<DiscordRetrievedMessage>,
    IReactionClient<DiscordDeliveryResult>,
    IDisposable {
    private readonly HttpClient _httpClient;
    private readonly bool _ownsHttpClient;
    private readonly DiscordConnection? _connection;

    /// <summary>Creates a webhook client that shares one HTTP connection pool with other default clients.</summary>
    public DiscordClient() : this(null, DiscordHttpClientPool.Shared, ownsHttpClient: false) {
    }

    /// <summary>Creates a webhook client with its own proxy, timeout, retry, and user-agent settings.</summary>
    public DiscordClient(MessageHttpTransportOptions options)
        : this(null, CreateHttpClient(options), ownsHttpClient: true) {
    }

    /// <summary>Creates a webhook client over an HTTP client that the caller owns.</summary>
    public DiscordClient(HttpClient httpClient) : this(null, httpClient, ownsHttpClient: false) {
    }

    /// <summary>Creates a bot client that shares one HTTP connection pool with other default clients.</summary>
    public DiscordClient(DiscordConnection connection)
        : this(Require(connection), DiscordHttpClientPool.Shared, ownsHttpClient: false) {
    }

    /// <summary>Creates a bot client with its own proxy, timeout, retry, and user-agent settings.</summary>
    public DiscordClient(DiscordConnection connection, MessageHttpTransportOptions options)
        : this(Require(connection), CreateHttpClient(options), ownsHttpClient: true) {
    }

    /// <summary>Creates a bot client over an HTTP client that the caller owns.</summary>
    public DiscordClient(DiscordConnection connection, HttpClient httpClient)
        : this(Require(connection), httpClient, ownsHttpClient: false) {
    }

    private DiscordClient(DiscordConnection? connection, HttpClient httpClient, bool ownsHttpClient) {
        _connection = connection;
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _ownsHttpClient = ownsHttpClient;
    }

    /// <summary>Whether the client can use bot operations.</summary>
    public bool IsConnected => _connection is not null;

    /// <summary>Sends a message to an incoming webhook, channel, thread, or person.</summary>
    public Task<DiscordDeliveryResult> SendAsync(
        DiscordMessageRequest message,
        DiscordMessageTarget target,
        CancellationToken cancellationToken = default) {
        if (message is null) {
            throw new ArgumentNullException(nameof(message));
        }
        if (target is null) {
            throw new ArgumentNullException(nameof(target));
        }
        return target.DeliveryMethod == DiscordDeliveryMethod.IncomingWebhook
            ? new DiscordIncomingWebhookSender(_httpClient).SendAsync(message, target, cancellationToken)
            : new DiscordBotMessageSender(Connection, _httpClient).SendAsync(message, target, cancellationToken);
    }

    /// <summary>Replaces the content of a message sent by the bot.</summary>
    public Task<DiscordDeliveryResult> UpdateAsync(
        DiscordMessageRequest message,
        MessageReference reference,
        CancellationToken cancellationToken = default) =>
        Bot.UpdateAsync(message, reference, cancellationToken);

    /// <summary>Replaces the content of a message sent by an incoming webhook.</summary>
    public Task<DiscordDeliveryResult> UpdateAsync(
        DiscordMessageRequest message,
        MessageReference reference,
        DiscordMessageTarget webhook,
        CancellationToken cancellationToken = default) =>
        Webhook(webhook).UpdateAsync(message, reference, cancellationToken);

    /// <summary>Deletes a message sent by the bot.</summary>
    public Task<DiscordDeliveryResult> DeleteAsync(
        MessageReference reference,
        CancellationToken cancellationToken = default) =>
        Bot.DeleteAsync(reference, cancellationToken);

    /// <summary>Deletes a message sent by an incoming webhook.</summary>
    public Task<DiscordDeliveryResult> DeleteAsync(
        MessageReference reference,
        DiscordMessageTarget webhook,
        CancellationToken cancellationToken = default) =>
        Webhook(webhook).DeleteAsync(reference, cancellationToken);

    /// <summary>Reads a message as the bot.</summary>
    public Task<DiscordRetrievedMessage> GetAsync(
        MessageReference reference,
        CancellationToken cancellationToken = default) =>
        Bot.GetAsync(reference, cancellationToken);

    /// <summary>Reads a message sent by an incoming webhook.</summary>
    public Task<DiscordRetrievedMessage> GetAsync(
        MessageReference reference,
        DiscordMessageTarget webhook,
        CancellationToken cancellationToken = default) =>
        Webhook(webhook).GetAsync(reference, cancellationToken);

    /// <summary>Adds the bot's reaction to a message.</summary>
    public Task<DiscordDeliveryResult> AddReactionAsync(
        MessageReference reference,
        string reaction,
        CancellationToken cancellationToken = default) =>
        Bot.AddReactionAsync(reference, reaction, cancellationToken);

    /// <summary>Removes the bot's reaction from a message.</summary>
    public Task<DiscordDeliveryResult> RemoveReactionAsync(
        MessageReference reference,
        string reaction,
        CancellationToken cancellationToken = default) =>
        Bot.RemoveReactionAsync(reference, reaction, cancellationToken);

    /// <summary>
    /// Closes a poll sent by the bot. Read the message afterwards for the votes, which Discord finishes counting
    /// shortly after the poll closes.
    /// </summary>
    public Task<DiscordDeliveryResult> EndPollAsync(
        MessageReference reference,
        CancellationToken cancellationToken = default) =>
        Bot.EndPollAsync(reference, cancellationToken);

    /// <summary>
    /// Creates a thread in a text channel. The reference in the result has the ThreadId for
    /// <see cref="DiscordMessageTarget.ForThread"/>. Announcement channels accept only threads that start from a message.
    /// </summary>
    public Task<DiscordDeliveryResult> CreateThreadAsync(
        DiscordThread thread,
        DiscordMessageTarget channel,
        CancellationToken cancellationToken = default) =>
        Threads.CreateAsync(thread, channel, cancellationToken);

    /// <summary>Creates a public thread from a message in a channel. A message can have one thread.</summary>
    public Task<DiscordDeliveryResult> CreateThreadAsync(
        DiscordThread thread,
        MessageReference message,
        CancellationToken cancellationToken = default) =>
        Threads.CreateAsync(thread, message, cancellationToken);

    /// <summary>Renames, closes, locks, or reopens a thread or forum post.</summary>
    public Task<DiscordDeliveryResult> UpdateThreadAsync(
        string threadId,
        DiscordThreadUpdate update,
        CancellationToken cancellationToken = default) =>
        Threads.UpdateAsync(threadId, update, cancellationToken);

    /// <summary>Sends another message in answer to a verified interaction. No bot connection is needed.</summary>
    public Task<DiscordDeliveryResult> RespondAsync(
        DiscordTransientInteractionContext interaction,
        DiscordMessageRequest message,
        CancellationToken cancellationToken = default) =>
        Interaction.FollowUpAsync(interaction, message, cancellationToken);

    /// <summary>Replaces the first answer to an interaction.</summary>
    public Task<DiscordDeliveryResult> UpdateResponseAsync(
        DiscordTransientInteractionContext interaction,
        DiscordMessageRequest message,
        CancellationToken cancellationToken = default) =>
        Interaction.UpdateOriginalAsync(interaction, message, cancellationToken);

    /// <summary>Replaces a later answer to an interaction.</summary>
    public Task<DiscordDeliveryResult> UpdateResponseAsync(
        DiscordTransientInteractionContext interaction,
        DiscordMessageRequest message,
        MessageReference reference,
        CancellationToken cancellationToken = default) =>
        Interaction.UpdateFollowUpAsync(interaction, message, reference, cancellationToken);

    /// <summary>Deletes the first answer to an interaction.</summary>
    public Task<DiscordDeliveryResult> DeleteResponseAsync(
        DiscordTransientInteractionContext interaction,
        CancellationToken cancellationToken = default) =>
        Interaction.DeleteOriginalAsync(interaction, cancellationToken);

    /// <summary>Deletes a later answer to an interaction.</summary>
    public Task<DiscordDeliveryResult> DeleteResponseAsync(
        DiscordTransientInteractionContext interaction,
        MessageReference reference,
        CancellationToken cancellationToken = default) =>
        Interaction.DeleteFollowUpAsync(interaction, reference, cancellationToken);

    /// <inheritdoc />
    public void Dispose() {
        if (_ownsHttpClient) {
            _httpClient.Dispose();
        }
    }

    private DiscordConnection Connection => _connection ?? throw new InvalidOperationException(
        "This Discord operation requires a client created with a DiscordConnection.");

    private DiscordBotLifecycleClient Bot => new(Connection, _httpClient);

    private DiscordThreadClient Threads => new(Connection, _httpClient);

    private DiscordInteractionResponseClient Interaction => new(_httpClient);

    private DiscordWebhookLifecycleClient Webhook(DiscordMessageTarget webhook) => new(webhook, _httpClient);

    private static DiscordConnection Require(DiscordConnection connection) =>
        connection ?? throw new ArgumentNullException(nameof(connection));

    private static HttpClient CreateHttpClient(MessageHttpTransportOptions options) =>
        DiscordHttpClientFactory.CreateClient(options ?? throw new ArgumentNullException(nameof(options)));
}
