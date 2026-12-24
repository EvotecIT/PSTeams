namespace MessageX.Core;

/// <summary>
/// A named place that can receive a <see cref="MessageCard"/>. Products can accept this interface
/// and let their configuration decide which provider delivers the card.
/// </summary>
public interface IMessageDestination {
    /// <summary>Display name without credentials.</summary>
    string Name { get; }

    /// <summary>Stable provider identifier.</summary>
    string Provider { get; }

    /// <summary>Renders and sends the card.</summary>
    Task<MessageDeliveryResult> SendAsync(MessageCard card, CancellationToken cancellationToken = default);
}
