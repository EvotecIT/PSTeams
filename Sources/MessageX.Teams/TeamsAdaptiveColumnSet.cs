namespace MessageX.Teams;

/// <summary>Places columns side by side.</summary>
public sealed class TeamsAdaptiveColumnSet : TeamsAdaptiveCardElement {
    /// <inheritdoc />
    public override string Type => "ColumnSet";

    /// <summary>Background style.</summary>
    public TeamsContainerStyle? Style { get; set; }

    /// <summary>Minimum height in pixels.</summary>
    public int? MinimumHeight { get; set; }

    /// <summary>Extends the background to the edge of the parent.</summary>
    public bool Bleed { get; set; }

    /// <summary>Horizontal alignment.</summary>
    public TeamsHorizontalAlignment? HorizontalAlignment { get; set; }

    /// <summary>Action that runs when the area is selected. A show-card action is not allowed here.</summary>
    public TeamsAdaptiveAction? SelectAction { get; set; }

    /// <summary>Columns, from left to right.</summary>
    public List<TeamsAdaptiveColumn> Columns { get; } = new();
}
