namespace MessageX.Teams;

/// <summary>A paragraph made of differently formatted parts.</summary>
public sealed class TeamsAdaptiveRichTextBlock : TeamsAdaptiveCardElement {
    /// <inheritdoc />
    public override string Type => "RichTextBlock";

    /// <summary>Horizontal alignment.</summary>
    public TeamsHorizontalAlignment? HorizontalAlignment { get; set; }

    /// <summary>Text parts.</summary>
    public List<TeamsAdaptiveTextRun> Inlines { get; } = new();
}
