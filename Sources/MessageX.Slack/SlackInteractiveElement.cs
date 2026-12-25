namespace MessageX.Slack;

/// <summary>A Slack element that sends an interaction to the application when people use it.</summary>
public abstract class SlackInteractiveElement : SlackBlockElement {
    /// <summary>Application-defined action identifier.</summary>
    public string ActionId { get; set; } = string.Empty;

    /// <summary>Optional confirmation shown first.</summary>
    public SlackConfirmDialog? Confirm { get; set; }
}
