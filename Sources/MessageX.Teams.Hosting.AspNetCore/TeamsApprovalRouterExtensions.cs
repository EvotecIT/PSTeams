using MessageX.Hosting;

namespace MessageX.Teams.Hosting.AspNetCore;

/// <summary>Handles the answers to <see cref="TeamsApproval"/> cards.</summary>
public static class TeamsApprovalRouterExtensions {
    /// <summary>
    /// Registers one handler for the Approve and Reject buttons. Return an answer from
    /// <see cref="TeamsCardActionResponse"/> for the person who selected the button.
    /// </summary>
    public static void OnTeamsApproval(
        this MessageRouter router,
        Func<TeamsApprovalDecision, CancellationToken, Task<MessageAcknowledgement>> handler) {
        ArgumentNullException.ThrowIfNull(router);
        ArgumentNullException.ThrowIfNull(handler);
        router.OnAction<TeamsInboundActivity>(TeamsApproval.ApproveVerb, (context, token) => HandleAsync(context, true, token));
        router.OnAction<TeamsInboundActivity>(TeamsApproval.RejectVerb, (context, token) => HandleAsync(context, false, token));

        async Task<MessageHandlerResult> HandleAsync(
            MessageHandlerContext<TeamsInboundActivity> context, bool approved, CancellationToken cancellationToken) {
            var activity = context.Envelope.Payload;
            if (!activity.InputData.TryGetValue(TeamsApproval.RequestIdKey, out var requestId) ||
                string.IsNullOrWhiteSpace(requestId)) {
                throw new ArgumentException("The Teams approval does not identify its request.");
            }
            activity.InputData.TryGetValue(TeamsApproval.CommentKey, out var comment);
            var decision = new TeamsApprovalDecision(
                requestId,
                approved,
                string.IsNullOrWhiteSpace(comment) ? null : comment,
                activity.SenderId!,
                activity.SenderName,
                context.Envelope.Message!);
            return MessageHandlerResult.Respond(await handler(decision, cancellationToken).ConfigureAwait(false));
        }
    }
}
