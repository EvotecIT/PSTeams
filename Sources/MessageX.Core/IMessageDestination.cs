namespace MessageX.Core;

/// <summary>
/// A named place that can receive a <see cref="MessageCard"/>. Products can accept this interface
/// and let their configuration decide which provider delivers the card.
/// </summary>
/// <remarks>
/// An operation missing from <see cref="Capabilities"/> throws a <see cref="MessageDeliveryException"/>
/// with <see cref="MessageErrorKind.Unsupported"/>. Implementations should return <see cref="Name"/> from ToString.
/// </remarks>
public interface IMessageDestination {
    /// <summary>Display name without credentials.</summary>
    string Name { get; }

    /// <summary>Stable provider identifier.</summary>
    string Provider { get; }

    /// <summary>What can be done with cards sent to this destination.</summary>
    MessageCapabilities Capabilities { get; }

    /// <summary>Renders and sends the card.</summary>
    Task<MessageDeliveryResult> SendAsync(MessageCard card, CancellationToken cancellationToken = default);

    /// <summary>Sends the card as a reply to an earlier message.</summary>
    Task<MessageDeliveryResult> ReplyAsync(
        MessageCard card,
        MessageReference reference,
        CancellationToken cancellationToken = default);

    /// <summary>Replaces an earlier message with the card.</summary>
    Task<MessageDeliveryResult> UpdateAsync(
        MessageCard card,
        MessageReference reference,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes an earlier message.</summary>
    Task<MessageDeliveryResult> DeleteAsync(MessageReference reference, CancellationToken cancellationToken = default);
}
