namespace MessageX.Discord;

/// <summary>Discord Markdown text in a layout. All text of one message shares a limit of 4,000 characters.</summary>
public sealed class DiscordTextDisplay : DiscordComponent {
    /// <summary>Creates empty text.</summary>
    public DiscordTextDisplay() {
    }

    /// <summary>Creates text.</summary>
    public DiscordTextDisplay(string content) {
        Content = content;
    }

    /// <inheritdoc />
    public override int Type => 10;

    /// <summary>Markdown text, including headings such as "# Title".</summary>
    public string Content { get; set; } = string.Empty;
}
