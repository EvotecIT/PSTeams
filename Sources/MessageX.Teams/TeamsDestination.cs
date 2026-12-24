namespace MessageX.Teams;

/// <summary>Delivers shared message cards to one Teams target.</summary>
public sealed class TeamsDestination : IMessageDestination {
    private readonly TeamsMessageTarget _target;
    private readonly TeamsClient _client;

    /// <summary>Creates a destination. The caller keeps ownership of a supplied client.</summary>
    public TeamsDestination(TeamsMessageTarget target, string? name = null, TeamsClient? client = null) {
        _target = target ?? throw new ArgumentNullException(nameof(target));
        _client = client ?? TeamsClient.Default;
        Name = string.IsNullOrWhiteSpace(name) ? target.ToString() : name!.Trim();
    }

    /// <inheritdoc />
    public string Name { get; }

    /// <inheritdoc />
    public string Provider => MessageProviders.Teams;

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> SendAsync(MessageCard card, CancellationToken cancellationToken = default) =>
        await _client.SendAsync(card.ToTeamsMessage(), _target, cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public override string ToString() => Name;
}
