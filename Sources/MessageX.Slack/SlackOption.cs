namespace MessageX.Slack;

/// <summary>One choice in a Slack menu, checkbox list, or radio button list.</summary>
public sealed class SlackOption {
    /// <summary>Creates an empty option.</summary>
    public SlackOption() {
    }

    /// <summary>Creates an option that uses the same text as its value.</summary>
    public SlackOption(string text) : this(text, text) {
    }

    /// <summary>Creates an option.</summary>
    public SlackOption(string text, string value) {
        Text = text;
        Value = value;
    }

    /// <summary>Visible text, up to 75 characters.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Value sent to the application, up to 150 characters.</summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>Optional second line, up to 75 characters.</summary>
    public string? Description { get; set; }

    /// <summary>HTTPS address to open. Only overflow menus support it.</summary>
    public Uri? Url { get; set; }
}
