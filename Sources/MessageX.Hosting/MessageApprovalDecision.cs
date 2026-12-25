namespace MessageX.Hosting;

/// <summary>A person's answer to a <see cref="MessageCardApproval"/>, the same for every provider.</summary>
/// <remarks>
/// Everyone who sees the card can answer, also more than once. Check <see cref="SenderId"/> and whether the request is
/// still open before acting on it.
/// </remarks>
public sealed class MessageApprovalDecision {
    /// <summary>Creates a decision from a verified provider event.</summary>
    /// <param name="requestId">Identifier of the request.</param>
    /// <param name="approved">Whether the Approve button was selected.</param>
    /// <param name="comment">Comment of the person.</param>
    /// <param name="senderId">Verified identifier of the person.</param>
    /// <param name="senderName">Display name of the person.</param>
    /// <param name="message">Message with the card.</param>
    public MessageApprovalDecision(
        string? requestId, bool approved, string? comment, string? senderId, string? senderName, MessageReference? message) {
        if (string.IsNullOrWhiteSpace(requestId)) {
            throw new ArgumentException("The approval does not identify its request.", nameof(requestId));
        }
        if (string.IsNullOrWhiteSpace(senderId)) {
            throw new ArgumentException("The approval does not identify the person.", nameof(senderId));
        }
        RequestId = requestId!;
        Approved = approved;
        Comment = string.IsNullOrWhiteSpace(comment) ? null : comment;
        SenderId = senderId!;
        SenderName = senderName;
        Message = OwnMessage(message ?? throw new ArgumentNullException(nameof(message)));
    }

    /// <summary>Your identifier of the request.</summary>
    public string RequestId { get; }

    /// <summary>Whether the Approve button was selected.</summary>
    public bool Approved { get; }

    /// <summary>Comment, when the person wrote one.</summary>
    public string? Comment { get; }

    /// <summary>
    /// Verified identifier of the person: the Microsoft Entra object identifier in Teams, or the user identifier in
    /// Slack or Discord. Compare it together with the provider of <see cref="Message"/>.
    /// </summary>
    public string SenderId { get; }

    /// <summary>Display name of the person. Only Teams supplies it.</summary>
    public string? SenderName { get; }

    /// <summary>Message with the card. Use it to update the card for everyone.</summary>
    public MessageReference Message { get; }

    // Received events grant no operations. Providers send button events only to the app that owns the message, so
    // the app can change this one.
    private static MessageReference OwnMessage(MessageReference source) => new(source.Provider, source.MessageId) {
        InstallationId = source.InstallationId,
        ScopeId = source.ScopeId,
        ConversationId = source.ConversationId,
        ConversationKind = source.ConversationKind,
        ThreadId = source.ThreadId,
        CorrelationId = source.CorrelationId,
        Timestamp = source.Timestamp,
        Capabilities = source.Capabilities |
            MessageCapabilities.Reply | MessageCapabilities.Update | MessageCapabilities.Delete
    };
}
