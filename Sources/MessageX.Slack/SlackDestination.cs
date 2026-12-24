namespace MessageX.Slack;

/// <summary>
/// Delivers shared message cards to one Slack target. Conversations also support replies, changes, and
/// deletion. Incoming webhooks can only send new messages.
/// </summary>
public sealed class SlackDestination : IMessageDestination {
    private readonly SlackMessageTarget _target;
    private readonly SlackClient _client;

    /// <summary>Creates a destination. The caller keeps ownership of a supplied client.</summary>
    public SlackDestination(SlackMessageTarget target, string? name = null, SlackClient? client = null) {
        _target = target ?? throw new ArgumentNullException(nameof(target));
        _client = client ?? new SlackClient();
        if (!IsWebhook && !_client.IsConnected) {
            throw new ArgumentException("Slack conversation targets require a client with a bot connection.", nameof(client));
        }
        Name = string.IsNullOrWhiteSpace(name) ? target.ToString() : name!.Trim();
    }

    /// <inheritdoc />
    public string Name { get; }

    /// <inheritdoc />
    public string Provider => MessageProviders.Slack;

    /// <inheritdoc />
    public MessageCapabilities Capabilities => IsWebhook
        ? MessageCapabilities.Send
        : MessageCapabilities.Send | MessageCapabilities.Reply | MessageCapabilities.Update | MessageCapabilities.Delete;

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> SendAsync(MessageCard card, CancellationToken cancellationToken = default) =>
        await _client.SendAsync(card.ToSlackMessage(), _target, cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> ReplyAsync(
        MessageCard card, MessageReference reference, CancellationToken cancellationToken = default) {
        Require(reference, MessageCapabilities.Reply);
        var message = card.ToSlackMessage();
        message.ThreadTimestamp = reference.ThreadId ?? reference.MessageId;
        return await _client.SendAsync(
            message,
            SlackMessageTarget.ForConversation(reference.ConversationId!, Name),
            cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> UpdateAsync(
        MessageCard card, MessageReference reference, CancellationToken cancellationToken = default) {
        Require(reference, MessageCapabilities.Update);
        var message = card.ToSlackMessage();
        // Slack accepts link preview options only when a message is sent.
        message.UnfurlLinks = null;
        message.UnfurlMedia = null;
        return await _client.UpdateAsync(message, reference, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> DeleteAsync(
        MessageReference reference, CancellationToken cancellationToken = default) {
        Require(reference, MessageCapabilities.Delete);
        return await _client.DeleteAsync(reference, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public override string ToString() => Name;

    private bool IsWebhook => _target.DeliveryMethod == SlackDeliveryMethod.IncomingWebhook;

    private void Require(MessageReference reference, MessageCapabilities capability) {
        if (reference is null) {
            throw new ArgumentNullException(nameof(reference));
        }
        if ((Capabilities & capability) == 0) {
            throw new MessageDeliveryException(
                $"A Slack incoming webhook does not support '{capability}'.", MessageErrorKind.Unsupported);
        }
        if (reference.Provider != MessageProviders.Slack || (reference.Capabilities & capability) == 0 ||
            string.IsNullOrWhiteSpace(reference.ConversationId) || string.IsNullOrWhiteSpace(reference.MessageId)) {
            throw new ArgumentException($"The reference does not identify a Slack message that supports '{capability}'.", nameof(reference));
        }
    }
}
