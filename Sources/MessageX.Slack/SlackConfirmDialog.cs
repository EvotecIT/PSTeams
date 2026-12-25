namespace MessageX.Slack;

/// <summary>Asks people to confirm before Slack sends their choice.</summary>
public sealed class SlackConfirmDialog {
    /// <summary>Title, up to 100 characters.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Question, up to 300 characters.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Label of the button that continues, up to 30 characters.</summary>
    public string Confirm { get; set; } = "Yes";

    /// <summary>Label of the button that cancels, up to 30 characters.</summary>
    public string Deny { get; set; } = "Cancel";

    /// <summary>Shows the continue button in red.</summary>
    public bool Danger { get; set; }
}
