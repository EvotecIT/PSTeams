using MessageX.Hosting;

namespace MessageX.Slack;

/// <summary>Handles the answers to a <see cref="MessageCardApproval"/> in Slack.</summary>
public static class SlackApprovalRouterExtensions {
    /// <summary>
    /// Registers one handler for the Approve and Reject buttons. The second argument can answer only the person who
    /// selected the button, with <see cref="SlackInteractionResponseClient"/>, while
    /// <see cref="SlackTransientInteractionContext.CanRespond"/> is true.
    /// </summary>
    public static void OnSlackApproval(
        this MessageRouter router,
        Func<MessageApprovalDecision, SlackTransientInteractionContext, CancellationToken, Task> handler) {
        ArgumentNullException.ThrowIfNull(router);
        ArgumentNullException.ThrowIfNull(handler);
        router.OnAction<SlackInteractionEvent>(MessageCardApproval.ApproveAction, (context, token) => HandleAsync(context, true, token));
        router.OnAction<SlackInteractionEvent>(MessageCardApproval.RejectAction, (context, token) => HandleAsync(context, false, token));

        async Task<MessageHandlerResult> HandleAsync(
            MessageHandlerContext<SlackInteractionEvent> context, bool approved, CancellationToken cancellationToken) {
            var interaction = context.Envelope.Payload;
            var decision = new MessageApprovalDecision(
                interaction.ProviderPayload?.Actions.FirstOrDefault()?.Value,
                approved,
                interaction.ProviderPayload?.State
                    .FirstOrDefault(static input => input.ActionId == MessageCardApproval.CommentKey)?.Value,
                interaction.UserId,
                senderName: null,
                context.Envelope.Message);
            await handler(decision, interaction.TransientContext, cancellationToken).ConfigureAwait(false);
            return MessageHandlerResult.Completed();
        }
    }
}
