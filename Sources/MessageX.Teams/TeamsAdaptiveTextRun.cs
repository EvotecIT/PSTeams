namespace MessageX.Teams;

/// <summary>A formatted part of a rich text block.</summary>
public sealed class TeamsAdaptiveTextRun {
    /// <summary>Text to show.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Text size.</summary>
    public TeamsTextSize? Size { get; set; }

    /// <summary>Text weight.</summary>
    public TeamsTextWeight? Weight { get; set; }

    /// <summary>Text color.</summary>
    public TeamsTextColor? Color { get; set; }

    /// <summary>Font family.</summary>
    public TeamsFontType? FontType { get; set; }

    /// <summary>Makes the text less prominent.</summary>
    public bool Subtle { get; set; }

    /// <summary>Italic text.</summary>
    public bool Italic { get; set; }

    /// <summary>Struck-through text.</summary>
    public bool StrikeThrough { get; set; }

    /// <summary>Highlighted text.</summary>
    public bool Highlight { get; set; }

    /// <summary>Underlined text.</summary>
    public bool Underline { get; set; }
}
