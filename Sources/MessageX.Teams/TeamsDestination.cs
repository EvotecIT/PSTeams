namespace MessageX.Teams;

/// <summary>
/// Delivers shared message cards to one Teams target. Workflow webhooks can only send new messages.
/// </summary>
public sealed class TeamsDestination : IMessageDestination {
    private readonly TeamsMessageTarget _target;
    private readonly TeamsClient _client;

    /// <summary>Creates a destination. The caller keeps ownership of a supplied client.</summary>
    public TeamsDestination(TeamsMessageTarget target, string? name = null, TeamsClient? client = null) {
        _target = target ?? throw new ArgumentNullException(nameof(target));
        _client = client ?? new TeamsClient();
        Name = string.IsNullOrWhiteSpace(name) ? target.ToString() : name!.Trim();
    }

    /// <inheritdoc />
    public string Name { get; }

    /// <inheritdoc />
    public string Provider => MessageProviders.Teams;

    /// <inheritdoc />
    public MessageCapabilities Capabilities => MessageCapabilities.Send;

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> SendAsync(MessageCard card, CancellationToken cancellationToken = default) =>
        await _client.SendAsync(card.ToTeamsMessage(), _target, cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public Task<MessageDeliveryResult> ReplyAsync(
        MessageCard card, MessageReference reference, CancellationToken cancellationToken = default) =>
        throw Unsupported("reply to a message");

    /// <inheritdoc />
    public Task<MessageDeliveryResult> UpdateAsync(
        MessageCard card, MessageReference reference, CancellationToken cancellationToken = default) =>
        throw Unsupported("change a message");

    /// <inheritdoc />
    public Task<MessageDeliveryResult> DeleteAsync(
        MessageReference reference, CancellationToken cancellationToken = default) =>
        throw Unsupported("delete a message");

    /// <inheritdoc />
    public override string ToString() => Name;

    private static MessageDeliveryException Unsupported(string operation) =>
        new($"A Teams Workflow webhook cannot {operation}.", MessageErrorKind.Unsupported);
}
