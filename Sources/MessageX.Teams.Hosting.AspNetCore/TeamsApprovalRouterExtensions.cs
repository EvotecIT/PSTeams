using MessageX.Core;
using MessageX.Hosting;

namespace MessageX.Teams.Hosting.AspNetCore;

/// <summary>Handles the answers to a <see cref="MessageCardApproval"/> in Teams.</summary>
public static class TeamsApprovalRouterExtensions {
    /// <summary>
    /// Registers one handler for the Approve and Reject buttons. Return an answer from
    /// <see cref="TeamsCardActionResponse"/> for the person who selected the button.
    /// </summary>
    public static void OnTeamsApproval(
        this MessageRouter router,
        Func<MessageApprovalDecision, CancellationToken, Task<MessageAcknowledgement>> handler) {
        ArgumentNullException.ThrowIfNull(router);
        ArgumentNullException.ThrowIfNull(handler);
        router.OnAction<TeamsInboundActivity>(MessageCardApproval.ApproveAction, (context, token) => HandleAsync(context, true, token));
        router.OnAction<TeamsInboundActivity>(MessageCardApproval.RejectAction, (context, token) => HandleAsync(context, false, token));

        async Task<MessageHandlerResult> HandleAsync(
            MessageHandlerContext<TeamsInboundActivity> context, bool approved, CancellationToken cancellationToken) {
            var activity = context.Envelope.Payload;
            activity.InputData.TryGetValue(TeamsCardRenderer.RequestIdKey, out var requestId);
            activity.InputData.TryGetValue(MessageCardApproval.CommentKey, out var comment);
            var decision = new MessageApprovalDecision(
                requestId, approved, comment, activity.SenderId, activity.SenderName, context.Envelope.Message);
            return MessageHandlerResult.Respond(await handler(decision, cancellationToken).ConfigureAwait(false));
        }
    }
}
