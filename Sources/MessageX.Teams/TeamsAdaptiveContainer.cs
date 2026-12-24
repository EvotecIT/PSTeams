namespace MessageX.Teams;

/// <summary>Groups elements and can give them a background.</summary>
public sealed class TeamsAdaptiveContainer : TeamsAdaptiveCardElement {
    /// <inheritdoc />
    public override string Type => "Container";

    /// <summary>Background style.</summary>
    public TeamsContainerStyle? Style { get; set; }

    /// <summary>Minimum height in pixels.</summary>
    public int? MinimumHeight { get; set; }

    /// <summary>Extends the background to the edge of the parent.</summary>
    public bool Bleed { get; set; }

    /// <summary>Vertical alignment of the content.</summary>
    public TeamsVerticalAlignment? VerticalContentAlignment { get; set; }

    /// <summary>Background image.</summary>
    public TeamsAdaptiveBackgroundImage? BackgroundImage { get; set; }

    /// <summary>Action that runs when the area is selected. A show-card action is not allowed here.</summary>
    public TeamsAdaptiveAction? SelectAction { get; set; }

    /// <summary>Content, from top to bottom.</summary>
    public List<TeamsAdaptiveCardElement> Items { get; } = new();
}
