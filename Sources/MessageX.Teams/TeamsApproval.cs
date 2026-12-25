namespace MessageX.Teams;

/// <summary>
/// A card with Approve and Reject buttons. Send it with a bot, handle the answer in the application that hosts the
/// bot, and then replace the card with <see cref="ToDecidedMessage"/> so that everyone sees the decision.
/// </summary>
/// <remarks>
/// Everyone who sees the card can select a button. The application must check that the person may decide and that
/// the request is still open.
/// </remarks>
public sealed class TeamsApproval {
    /// <summary>Verb of the Approve button.</summary>
    public const string ApproveVerb = "messagex.approve";

    /// <summary>Verb of the Reject button.</summary>
    public const string RejectVerb = "messagex.reject";

    /// <summary>Name of the value that holds the request identifier.</summary>
    public const string RequestIdKey = "messagex.requestId";

    /// <summary>Identifier of the comment field.</summary>
    public const string CommentKey = "messagex.comment";

    private const int MaximumRequestIdLength = 256;
    private const int MaximumCommentLength = 1000;

    /// <summary>Creates an approval.</summary>
    /// <param name="requestId">Your identifier of the request. The bot receives it with the answer.</param>
    /// <param name="card">Description of the request.</param>
    public TeamsApproval(string requestId, MessageCard card) {
        if (string.IsNullOrWhiteSpace(requestId) || requestId.Length > MaximumRequestIdLength) {
            throw new ArgumentException(
                $"A request identifier with up to {MaximumRequestIdLength} characters is required.", nameof(requestId));
        }
        RequestId = requestId;
        Card = card ?? throw new ArgumentNullException(nameof(card));
    }

    /// <summary>Your identifier of the request.</summary>
    public string RequestId { get; }

    /// <summary>Description of the request.</summary>
    public MessageCard Card { get; }

    /// <summary>Text of the Approve button.</summary>
    public string ApproveText { get; set; } = "Approve";

    /// <summary>Text of the Reject button.</summary>
    public string RejectText { get; set; } = "Reject";

    /// <summary>Label of an optional comment field. The field is left out when this is not set.</summary>
    public string? CommentLabel { get; set; }

    /// <summary>Creates the message with the buttons.</summary>
    public TeamsMessageRequest ToTeamsMessage() {
        var message = Card.ToTeamsMessage();
        var card = message.AdaptiveCard!;
        if (!string.IsNullOrWhiteSpace(CommentLabel)) {
            card.Body.Add(new TeamsAdaptiveTextInput {
                Id = CommentKey, Label = CommentLabel, Multiline = true, MaximumLength = MaximumCommentLength
            });
        }
        card.Actions.Insert(0, CreateButton(ApproveText, ApproveVerb, TeamsActionStyle.Positive));
        card.Actions.Insert(1, CreateButton(RejectText, RejectVerb, TeamsActionStyle.Destructive));
        return message;
    }

    /// <summary>Creates the message that replaces the buttons with the decision.</summary>
    /// <param name="decision">Decision, such as <c>Approved by Anna Nowak</c>.</param>
    /// <param name="approved">Whether to show the decision in the color of success.</param>
    /// <param name="comment">Comment of the person who decided.</param>
    public TeamsMessageRequest ToDecidedMessage(string decision, bool approved, string? comment = null) {
        if (string.IsNullOrWhiteSpace(decision)) {
            throw new ArgumentException("The text of the decision is required.", nameof(decision));
        }
        var message = Card.ToTeamsMessage();
        var result = new TeamsAdaptiveContainer {
            Style = approved ? TeamsContainerStyle.Good : TeamsContainerStyle.Attention
        };
        result.Items.Add(new TeamsAdaptiveTextBlock {
            Text = TeamsCardRenderer.EscapeText(decision), Weight = TeamsTextWeight.Bolder
        });
        if (!string.IsNullOrWhiteSpace(comment)) {
            result.Items.Add(new TeamsAdaptiveTextBlock { Text = TeamsCardRenderer.EscapeText(comment!) });
        }
        message.AdaptiveCard!.Body.Add(result);
        return message;
    }

    private TeamsAdaptiveExecuteAction CreateButton(string title, string verb, TeamsActionStyle style) => new() {
        Title = title, Verb = verb, Style = style, Data = { [RequestIdKey] = RequestId }
    };
}
