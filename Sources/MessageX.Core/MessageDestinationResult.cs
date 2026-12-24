namespace MessageX.Core;

/// <summary>
/// Outcome of one card operation on one destination. Keep it to reply to, change, or delete the message later.
/// </summary>
public sealed class MessageDestinationResult {
    internal MessageDestinationResult(IMessageDestination destination, MessageDeliveryResult result) {
        Destination = destination;
        Delivery = result;
        IsSuccess = result.IsSuccess;
        ErrorKind = result.ErrorKind;
        ErrorMessage = result.IsSuccess
            ? null
            : result.ErrorMessage ?? $"The {destination.Provider} provider rejected the message.";
    }

    internal MessageDestinationResult(IMessageDestination destination, MessageErrorKind errorKind, string errorMessage) {
        Destination = destination;
        ErrorKind = errorKind;
        ErrorMessage = errorMessage;
    }

    /// <summary>Destination that handled the card.</summary>
    public IMessageDestination Destination { get; }

    /// <summary>Stable provider identifier.</summary>
    public string Provider => Destination.Provider;

    /// <summary>Whether the provider accepted the message.</summary>
    public bool IsSuccess { get; }

    /// <summary>Failure category. Meaningful only when <see cref="IsSuccess"/> is false.</summary>
    public MessageErrorKind ErrorKind { get; }

    /// <summary>Sanitized failure text.</summary>
    public string? ErrorMessage { get; }

    /// <summary>Identifies the delivered message, when the provider returned its identifier.</summary>
    public MessageReference? Reference => Delivery?.Reference;

    /// <summary>Provider delivery details, when a response was received.</summary>
    public MessageDeliveryResult? Delivery { get; }
}
