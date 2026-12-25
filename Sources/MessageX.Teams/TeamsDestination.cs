namespace MessageX.Teams;

/// <summary>
/// Delivers shared message cards to one Teams target. Channels, chats, and people also support replies, changes,
/// and deletion through a bot. Workflow webhooks can only send new messages.
/// </summary>
public sealed class TeamsDestination : IMessageDestination {
    private readonly TeamsMessageTarget _target;
    private readonly TeamsClient _client;

    /// <summary>Creates a destination. The caller keeps ownership of a supplied client.</summary>
    public TeamsDestination(TeamsMessageTarget target, string? name = null, TeamsClient? client = null) {
        _target = target ?? throw new ArgumentNullException(nameof(target));
        _client = client ?? new TeamsClient();
        if (target.DeliveryMethod == TeamsDeliveryMethod.Bot && !_client.IsConnected) {
            throw new ArgumentException("Teams channels, chats, and people require a client with a bot connection.", nameof(client));
        }
        Name = string.IsNullOrWhiteSpace(name) ? target.ToString() : name!.Trim();
    }

    /// <inheritdoc />
    public string Name { get; }

    /// <inheritdoc />
    public string Provider => MessageProviders.Teams;

    /// <inheritdoc />
    public MessageCapabilities Capabilities => _target.Capabilities;

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> SendAsync(MessageCard card, CancellationToken cancellationToken = default) =>
        await _client.SendAsync(card.ToTeamsMessage(), _target, cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> ReplyAsync(
        MessageCard card, MessageReference reference, CancellationToken cancellationToken = default) {
        Require(MessageCapabilities.Reply, "reply to a message");
        return await _client.ReplyAsync(card.ToTeamsMessage(), reference, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> UpdateAsync(
        MessageCard card, MessageReference reference, CancellationToken cancellationToken = default) {
        Require(MessageCapabilities.Update, "change a message");
        return await _client.UpdateAsync(card.ToTeamsMessage(), reference, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> DeleteAsync(
        MessageReference reference, CancellationToken cancellationToken = default) {
        Require(MessageCapabilities.Delete, "delete a message");
        return await _client.DeleteAsync(reference, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public override string ToString() => Name;

    private void Require(MessageCapabilities capability, string operation) {
        if ((Capabilities & capability) == 0) {
            throw new MessageDeliveryException(
                $"A Teams Workflow webhook cannot {operation}.", MessageErrorKind.Unsupported);
        }
    }
}
