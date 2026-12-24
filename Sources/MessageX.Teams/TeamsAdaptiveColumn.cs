namespace MessageX.Teams;

/// <summary>One column of a column set.</summary>
public sealed class TeamsAdaptiveColumn : TeamsAdaptiveCardElement {
    /// <inheritdoc />
    public override string Type => "Column";

    /// <summary>Width: auto, stretch, a relative weight such as 2, or pixels such as 50px.</summary>
    public string? Width { get; set; }

    /// <summary>Minimum height in pixels.</summary>
    public int? MinimumHeight { get; set; }

    /// <summary>Vertical alignment of the content.</summary>
    public TeamsVerticalAlignment? VerticalContentAlignment { get; set; }

    /// <summary>Background style.</summary>
    public TeamsContainerStyle? Style { get; set; }

    /// <summary>Extends the background to the edge of the parent.</summary>
    public bool Bleed { get; set; }

    /// <summary>Action that runs when the area is selected. A show-card action is not allowed here.</summary>
    public TeamsAdaptiveAction? SelectAction { get; set; }

    /// <summary>Content, from top to bottom.</summary>
    public List<TeamsAdaptiveCardElement> Items { get; } = new();
}
