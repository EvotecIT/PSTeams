namespace MessageX.Slack;

/// <summary>Delivers shared message cards to one Slack target.</summary>
public sealed class SlackDestination : IMessageDestination {
    private readonly SlackMessageTarget _target;
    private readonly SlackClient _client;

    /// <summary>Creates a destination. The caller keeps ownership of a supplied client.</summary>
    public SlackDestination(SlackMessageTarget target, string? name = null, SlackClient? client = null) {
        _target = target ?? throw new ArgumentNullException(nameof(target));
        if (client is null && target.DeliveryMethod != SlackDeliveryMethod.IncomingWebhook) {
            throw new ArgumentException("Slack conversation targets require a client with a bot connection.", nameof(client));
        }
        _client = client ?? new SlackClient();
        Name = string.IsNullOrWhiteSpace(name) ? target.ToString() : name!.Trim();
    }

    /// <inheritdoc />
    public string Name { get; }

    /// <inheritdoc />
    public string Provider => MessageProviders.Slack;

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> SendAsync(MessageCard card, CancellationToken cancellationToken = default) =>
        await _client.SendAsync(card.ToSlackMessage(), _target, cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public override string ToString() => Name;
}
