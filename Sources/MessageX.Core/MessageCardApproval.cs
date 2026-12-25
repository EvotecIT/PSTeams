namespace MessageX.Core;

/// <summary>
/// Approve and Reject buttons on a <see cref="MessageCard"/>. The application that hosts the bot or app receives the
/// answer. It then replaces the card with <see cref="MessageCard.ToDecided"/>, so that everyone sees the decision.
/// </summary>
/// <remarks>
/// Everyone who sees the card can select a button. The application must check that the person may decide and that
/// the request is still open.
/// </remarks>
public sealed class MessageCardApproval {
    /// <summary>Maximum length of the request identifier. Discord sends it back inside the name of the button.</summary>
    public const int MaximumRequestIdLength = 80;

    /// <summary>Maximum length of a comment.</summary>
    public const int MaximumCommentLength = 1000;

    /// <summary>Action name of the Approve button.</summary>
    public const string ApproveAction = "messagex.approve";

    /// <summary>Action name of the Reject button.</summary>
    public const string RejectAction = "messagex.reject";

    /// <summary>Name of the comment field.</summary>
    public const string CommentKey = "messagex.comment";

    private const int MaximumLabelLength = 75;

    /// <summary>Creates an approval.</summary>
    /// <param name="requestId">Your identifier of the request, with up to 80 characters. It comes back with the answer.</param>
    public MessageCardApproval(string requestId) {
        if (string.IsNullOrWhiteSpace(requestId) || requestId.Length > MaximumRequestIdLength || requestId.Any(char.IsControl)) {
            throw new ArgumentException(
                $"A request identifier with up to {MaximumRequestIdLength} characters is required.", nameof(requestId));
        }
        RequestId = requestId;
    }

    /// <summary>Your identifier of the request.</summary>
    public string RequestId { get; }

    /// <summary>Text of the Approve button.</summary>
    public string ApproveText { get; set; } = "Approve";

    /// <summary>Text of the Reject button.</summary>
    public string RejectText { get; set; } = "Reject";

    /// <summary>
    /// Label of an optional comment field in Teams and Slack. Discord messages cannot contain fields, so it is left
    /// out there.
    /// </summary>
    public string? CommentLabel { get; set; }

    internal MessageCardApproval Prepare() => new(RequestId) {
        ApproveText = Label(ApproveText) ?? "Approve",
        RejectText = Label(RejectText) ?? "Reject",
        CommentLabel = Label(CommentLabel)
    };

    private static string? Label(string? text) => MessageCard.Shorten(MessageCard.SingleLine(text), MaximumLabelLength);
}
