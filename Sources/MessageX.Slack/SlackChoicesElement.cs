namespace MessageX.Slack;

/// <summary>A visible list of up to ten checkboxes or radio buttons.</summary>
public sealed class SlackChoicesElement : SlackInteractiveElement {
    /// <inheritdoc />
    public override string Type => Multiple ? "checkboxes" : "radio_buttons";

    /// <summary>Shows checkboxes, so people can choose several options. Otherwise radio buttons are used.</summary>
    public bool Multiple { get; set; }

    /// <summary>One to ten options.</summary>
    public List<SlackOption> Options { get; } = new();

    /// <summary>Values of the options that are already chosen.</summary>
    public List<string> InitialValues { get; } = new();
}
