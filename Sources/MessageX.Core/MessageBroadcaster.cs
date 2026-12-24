namespace MessageX.Core;

/// <summary>Sends one card to several destinations, and later replies to, changes, or deletes what was sent.</summary>
/// <remarks>
/// All destinations are handled at the same time. A failure in one is returned in its result and does not
/// stop the others. Results keep the order of the input.
/// </remarks>
public static class MessageBroadcaster {
    /// <summary>Sends the card to all destinations.</summary>
    public static Task<IReadOnlyList<MessageDestinationResult>> SendAsync(
        MessageCard card,
        IEnumerable<IMessageDestination> destinations,
        CancellationToken cancellationToken = default) {
        var prepared = Prepare(card);
        var targets = RequireItems(destinations, nameof(destinations));
        return RunAsync(targets, static target => target,
            target => target.SendAsync(prepared, cancellationToken), cancellationToken);
    }

    /// <summary>Replies to messages from an earlier broadcast.</summary>
    public static Task<IReadOnlyList<MessageDestinationResult>> ReplyAsync(
        MessageCard card,
        IEnumerable<MessageDestinationResult> sent,
        CancellationToken cancellationToken = default) {
        var prepared = Prepare(card);
        return ForSentAsync(sent, MessageCapabilities.Reply,
            (target, reference) => target.ReplyAsync(prepared, reference, cancellationToken), cancellationToken);
    }

    /// <summary>Replaces messages from an earlier broadcast with the card.</summary>
    public static Task<IReadOnlyList<MessageDestinationResult>> UpdateAsync(
        MessageCard card,
        IEnumerable<MessageDestinationResult> sent,
        CancellationToken cancellationToken = default) {
        var prepared = Prepare(card);
        return ForSentAsync(sent, MessageCapabilities.Update,
            (target, reference) => target.UpdateAsync(prepared, reference, cancellationToken), cancellationToken);
    }

    /// <summary>Deletes messages from an earlier broadcast.</summary>
    public static Task<IReadOnlyList<MessageDestinationResult>> DeleteAsync(
        IEnumerable<MessageDestinationResult> sent,
        CancellationToken cancellationToken = default) =>
        ForSentAsync(sent, MessageCapabilities.Delete,
            (target, reference) => target.DeleteAsync(reference, cancellationToken), cancellationToken);

    private static Task<IReadOnlyList<MessageDestinationResult>> ForSentAsync(
        IEnumerable<MessageDestinationResult> sent,
        MessageCapabilities capability,
        Func<IMessageDestination, MessageReference, Task<MessageDeliveryResult>> operation,
        CancellationToken cancellationToken) =>
        RunAsync(RequireItems(sent, nameof(sent)), static item => item.Destination, item => {
            if ((item.Destination.Capabilities & capability) == 0) {
                throw new MessageDeliveryException(
                    $"This destination does not support '{capability}'.", MessageErrorKind.Unsupported);
            }
            if (item.Reference is null) {
                throw new MessageDeliveryException(
                    "The original message was not delivered, so there is nothing to work with.",
                    MessageErrorKind.NotFound);
            }
            return operation(item.Destination, item.Reference);
        }, cancellationToken);

    private static async Task<IReadOnlyList<MessageDestinationResult>> RunAsync<T>(
        T[] items,
        Func<T, IMessageDestination> destination,
        Func<T, Task<MessageDeliveryResult>> operation,
        CancellationToken cancellationToken) =>
        await Task.WhenAll(items.Select(item =>
            RunOneAsync(destination(item), () => operation(item), cancellationToken))).ConfigureAwait(false);

    private static async Task<MessageDestinationResult> RunOneAsync(
        IMessageDestination destination,
        Func<Task<MessageDeliveryResult>> operation,
        CancellationToken cancellationToken) {
        try {
            return new MessageDestinationResult(destination, await operation().ConfigureAwait(false));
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
                $"The operation failed with {exception.GetType().Name}.");
        }
    }

    private static MessageCard Prepare(MessageCard card) =>
        (card ?? throw new ArgumentNullException(nameof(card))).Prepare();

    private static T[] RequireItems<T>(IEnumerable<T> items, string parameterName) where T : class {
        var result = items?.ToArray() ?? throw new ArgumentNullException(parameterName);
        return result.Any(static item => item is null)
            ? throw new ArgumentException("The list cannot contain null entries.", parameterName)
            : result;
    }
}
