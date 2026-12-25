using MessageX.Hosting;

namespace MessageX.Discord;

/// <summary>Handles the answers to a <see cref="MessageCardApproval"/> in Discord.</summary>
public static class DiscordApprovalRouterExtensions {
    /// <summary>
    /// Registers one handler for the Approve and Reject buttons. The second argument can answer only the person who
    /// selected the button, with <see cref="DiscordInteractionResponseClient"/>, while
    /// <see cref="DiscordTransientInteractionContext.CanFollowUp"/> is true.
    /// </summary>
    public static void OnDiscordApproval(
        this MessageRouter router,
        Func<MessageApprovalDecision, DiscordTransientInteractionContext, CancellationToken, Task> handler) {
        ArgumentNullException.ThrowIfNull(router);
        ArgumentNullException.ThrowIfNull(handler);
        router.OnAction<DiscordInboundInteraction>(MessageCardApproval.ApproveAction, (context, token) => HandleAsync(context, true, token));
        router.OnAction<DiscordInboundInteraction>(MessageCardApproval.RejectAction, (context, token) => HandleAsync(context, false, token));

        async Task<MessageHandlerResult> HandleAsync(
            MessageHandlerContext<DiscordInboundInteraction> context, bool approved, CancellationToken cancellationToken) {
            var interaction = context.Envelope.Payload;
            var separator = interaction.Name.IndexOf(':');
            var decision = new MessageApprovalDecision(
                separator < 0 ? null : interaction.Name.Substring(separator + 1),
                approved,
                comment: null,
                interaction.UserId,
                senderName: null,
                context.Envelope.Message);
            await handler(decision, interaction.TransientContext, cancellationToken).ConfigureAwait(false);
            return MessageHandlerResult.Completed();
        }
    }

    // Discord returns only the identifier of a button, so an approval keeps the request behind the action name.
    internal static string RouteName(string customId) =>
        customId.StartsWith(MessageCardApproval.ApproveAction + ":", StringComparison.Ordinal) ? MessageCardApproval.ApproveAction
        : customId.StartsWith(MessageCardApproval.RejectAction + ":", StringComparison.Ordinal) ? MessageCardApproval.RejectAction
        : customId;
}
