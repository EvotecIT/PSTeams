namespace MessageX.Core;

/// <summary>Outcome of sending one card to one destination.</summary>
public sealed class MessageDestinationResult {
    internal MessageDestinationResult(IMessageDestination destination, MessageDeliveryResult result) {
        Destination = destination.Name;
        Provider = destination.Provider;
        Delivery = result;
        IsSuccess = result.IsSuccess;
        ErrorKind = result.ErrorKind;
        ErrorMessage = result.IsSuccess
            ? null
            : result.ErrorMessage ?? $"The {destination.Provider} provider rejected the message.";
    }

    internal MessageDestinationResult(IMessageDestination destination, MessageErrorKind errorKind, string errorMessage) {
        Destination = destination.Name;
        Provider = destination.Provider;
        ErrorKind = errorKind;
        ErrorMessage = errorMessage;
    }

    /// <summary>Destination display name.</summary>
    public string Destination { get; }

    /// <summary>Stable provider identifier.</summary>
    public string Provider { get; }

    /// <summary>Whether the provider accepted the message.</summary>
    public bool IsSuccess { get; }

    /// <summary>Failure category. Meaningful only when <see cref="IsSuccess"/> is false.</summary>
    public MessageErrorKind ErrorKind { get; }

    /// <summary>Sanitized failure text.</summary>
    public string? ErrorMessage { get; }

    /// <summary>Provider delivery details, when a response was received.</summary>
    public MessageDeliveryResult? Delivery { get; }
}
