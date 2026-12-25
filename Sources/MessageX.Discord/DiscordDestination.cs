namespace MessageX.Discord;

/// <summary>
/// Delivers shared message cards to one Discord target. Sent cards can be changed and deleted, and bot
/// targets also support replies.
/// </summary>
public sealed class DiscordDestination : IMessageDestination {
    private readonly DiscordMessageTarget _target;
    private readonly DiscordClient _client;

    /// <summary>Creates a destination. The caller keeps ownership of a supplied client.</summary>
    public DiscordDestination(DiscordMessageTarget target, string? name = null, DiscordClient? client = null) {
        _target = target ?? throw new ArgumentNullException(nameof(target));
        _client = client ?? new DiscordClient();
        if (!IsWebhook && !_client.IsConnected) {
            throw new ArgumentException("Discord bot targets require a client with a bot connection.", nameof(client));
        }
        Name = string.IsNullOrWhiteSpace(name) ? target.ToString() : name!.Trim();
    }

    /// <inheritdoc />
    public string Name { get; }

    /// <inheritdoc />
    public string Provider => MessageProviders.Discord;

    /// <inheritdoc />
    public MessageCapabilities Capabilities =>
        MessageCapabilities.Send | MessageCapabilities.Update | MessageCapabilities.Delete |
        MessageCapabilities.UploadFile |
        (IsWebhook ? MessageCapabilities.None : MessageCapabilities.Reply);

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> SendAsync(MessageCard card, CancellationToken cancellationToken = default) =>
        await _client.SendAsync(card.ToDiscordMessage(), _target, cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> ReplyAsync(
        MessageCard card, MessageReference reference, CancellationToken cancellationToken = default) {
        if (reference is null) {
            throw new ArgumentNullException(nameof(reference));
        }
        if (IsWebhook) {
            throw new MessageDeliveryException(
                "A Discord incoming webhook cannot reply to a message.", MessageErrorKind.Unsupported);
        }
        if (reference.Provider != MessageProviders.Discord ||
            string.IsNullOrWhiteSpace(reference.ConversationId) || string.IsNullOrWhiteSpace(reference.MessageId)) {
            throw new ArgumentException("The reference does not identify a Discord message.", nameof(reference));
        }
        var message = card.ToDiscordMessage();
        message.ReplyToMessageId = reference.MessageId;
        return await _client.SendAsync(
            message,
            DiscordMessageTarget.ForChannel(reference.ConversationId!, reference.ScopeId, Name),
            cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> UpdateAsync(
        MessageCard card, MessageReference reference, CancellationToken cancellationToken = default) {
        if (card?.Files.Count > 0) {
            throw new MessageDeliveryException(
                "Files can be added when a message is sent or replied to, but not when it is updated.",
                MessageErrorKind.Unsupported);
        }
        var message = card!.ToDiscordMessage();
        return IsWebhook
            ? await _client.UpdateAsync(message, reference, _target, cancellationToken).ConfigureAwait(false)
            : await _client.UpdateAsync(message, reference, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> DeleteAsync(
        MessageReference reference, CancellationToken cancellationToken = default) => IsWebhook
        ? await _client.DeleteAsync(reference, _target, cancellationToken).ConfigureAwait(false)
        : await _client.DeleteAsync(reference, cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public override string ToString() => Name;

    private bool IsWebhook => _target.DeliveryMethod == DiscordDeliveryMethod.IncomingWebhook;
}
