namespace MessageX.Discord;

/// <summary>Delivers shared message cards to one Discord target.</summary>
public sealed class DiscordDestination : IMessageDestination {
    private readonly DiscordMessageTarget _target;
    private readonly DiscordClient _client;

    /// <summary>Creates a destination. The caller keeps ownership of a supplied client.</summary>
    public DiscordDestination(DiscordMessageTarget target, string? name = null, DiscordClient? client = null) {
        _target = target ?? throw new ArgumentNullException(nameof(target));
        if (client is null && target.DeliveryMethod != DiscordDeliveryMethod.IncomingWebhook) {
            throw new ArgumentException("Discord bot targets require a client with a bot connection.", nameof(client));
        }
        _client = client ?? new DiscordClient();
        Name = string.IsNullOrWhiteSpace(name) ? target.ToString() : name!.Trim();
    }

    /// <inheritdoc />
    public string Name { get; }

    /// <inheritdoc />
    public string Provider => MessageProviders.Discord;

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> SendAsync(MessageCard card, CancellationToken cancellationToken = default) =>
        await _client.SendAsync(card.ToDiscordMessage(), _target, cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public override string ToString() => Name;
}
