namespace MessageX.Core;

/// <summary>Sends one card to several destinations.</summary>
public static class MessageBroadcaster {
    /// <summary>
    /// Sends the card to all destinations at the same time. A failure in one destination is returned
    /// in its result and does not stop the others. Results keep the order of the destinations.
    /// </summary>
    public static async Task<IReadOnlyList<MessageDestinationResult>> SendAsync(
        MessageCard card,
        IEnumerable<IMessageDestination> destinations,
        CancellationToken cancellationToken = default) {
        if (card is null) {
            throw new ArgumentNullException(nameof(card));
        }
        var targets = destinations?.ToArray() ?? throw new ArgumentNullException(nameof(destinations));
        if (targets.Any(static target => target is null)) {
            throw new ArgumentException("Destinations cannot contain null entries.", nameof(destinations));
        }

        var prepared = card.Prepare();
        return await Task.WhenAll(targets.Select(target => SendOneAsync(prepared, target, cancellationToken)))
            .ConfigureAwait(false);
    }

    private static async Task<MessageDestinationResult> SendOneAsync(
        MessageCard card,
        IMessageDestination destination,
        CancellationToken cancellationToken) {
        try {
            var result = await destination.SendAsync(card, cancellationToken).ConfigureAwait(false);
            return new MessageDestinationResult(destination, result);
        } catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) {
            throw;
        } catch (MessageDeliveryException exception) {
            return new MessageDestinationResult(destination, exception.Kind, exception.Message);
        } catch (ArgumentException exception) {
            return new MessageDestinationResult(destination, MessageErrorKind.Validation, exception.Message);
        } catch (Exception exception) {
            // Unknown exception text may contain a webhook address, so only the type is reported.
            return new MessageDestinationResult(
                destination,
                MessageErrorKind.Unknown,
                $"Sending failed with {exception.GetType().Name}.");
        }
    }
}
