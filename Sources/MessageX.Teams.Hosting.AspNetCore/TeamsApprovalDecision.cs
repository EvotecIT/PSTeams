using MessageX.Core;

namespace MessageX.Teams.Hosting.AspNetCore;

/// <summary>A person's answer to a <see cref="TeamsApproval"/>.</summary>
/// <remarks>
/// Everyone who sees the card can answer, also more than once. Check <see cref="SenderId"/> and whether the request is
/// still open before acting on it.
/// </remarks>
public sealed class TeamsApprovalDecision {
    internal TeamsApprovalDecision(
        string requestId, bool approved, string? comment, string senderId, string? senderName, MessageReference message) {
        RequestId = requestId;
        Approved = approved;
        Comment = comment;
        SenderId = senderId;
        SenderName = senderName;
        Message = message;
    }

    /// <summary>Your identifier of the request.</summary>
    public string RequestId { get; }

    /// <summary>Whether the Approve button was selected.</summary>
    public bool Approved { get; }

    /// <summary>Comment, when the person wrote one.</summary>
    public string? Comment { get; }

    /// <summary>Microsoft Entra object identifier of the person, verified by Microsoft Teams.</summary>
    public string SenderId { get; }

    /// <summary>Display name of the person, when Teams supplied it.</summary>
    public string? SenderName { get; }

    /// <summary>Message with the card. Use it to update the card for everyone.</summary>
    public MessageReference Message { get; }
}
