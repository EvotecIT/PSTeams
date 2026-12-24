namespace MessageX.Teams;

/// <summary>A table with rows and columns.</summary>
public sealed class TeamsAdaptiveTable : TeamsAdaptiveCardElement {
    /// <inheritdoc />
    public override string Type => "Table";

    /// <summary>Relative column widths. When empty, all columns are equally wide.</summary>
    public List<int> ColumnWidths { get; } = new();

    /// <summary>Rows, from top to bottom.</summary>
    public List<TeamsAdaptiveTableRow> Rows { get; } = new();

    /// <summary>Color of the grid lines.</summary>
    public TeamsContainerStyle? GridStyle { get; set; }

    /// <summary>Shows the first row as a header. On by default.</summary>
    public bool FirstRowAsHeader { get; set; } = true;

    /// <summary>Shows grid lines. On by default.</summary>
    public bool ShowGridLines { get; set; } = true;
}
