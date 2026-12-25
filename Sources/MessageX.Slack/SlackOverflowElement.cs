namespace MessageX.Slack;

/// <summary>A compact "..." menu with up to five options.</summary>
public sealed class SlackOverflowElement : SlackInteractiveElement {
    /// <inheritdoc />
    public override string Type => "overflow";

    /// <summary>One to five options. Options may open a web address.</summary>
    public List<SlackOption> Options { get; } = new();
}
