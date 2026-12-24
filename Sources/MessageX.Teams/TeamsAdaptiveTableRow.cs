namespace MessageX.Teams;

/// <summary>One table row.</summary>
public sealed class TeamsAdaptiveTableRow {
    /// <summary>Background style.</summary>
    public TeamsContainerStyle? Style { get; set; }

    /// <summary>Cells, from left to right.</summary>
    public List<TeamsAdaptiveTableCell> Cells { get; } = new();
}
