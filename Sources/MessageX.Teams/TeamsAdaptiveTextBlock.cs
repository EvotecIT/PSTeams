namespace MessageX.Teams;

/// <summary>A paragraph of text. Teams applies basic Markdown to it.</summary>
public sealed class TeamsAdaptiveTextBlock : TeamsAdaptiveCardElement {
    /// <inheritdoc />
    public override string Type => "TextBlock";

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

    /// <summary>Horizontal alignment.</summary>
    public TeamsHorizontalAlignment? HorizontalAlignment { get; set; }

    /// <summary>Maximum number of lines.</summary>
    public int? MaximumLines { get; set; }

    /// <summary>Wraps long text. On by default.</summary>
    public bool Wrap { get; set; } = true;
}
