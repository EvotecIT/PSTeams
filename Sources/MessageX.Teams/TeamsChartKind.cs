namespace MessageX.Teams;

/// <summary>Shape of a Teams chart.</summary>
public enum TeamsChartKind {
    /// <summary>Vertical bars, one per label.</summary>
    VerticalBar,
    /// <summary>Horizontal bars, one per label.</summary>
    HorizontalBar,
    /// <summary>Lines, one per series.</summary>
    Line,
    /// <summary>A pie with one slice per label.</summary>
    Pie,
    /// <summary>A ring with one slice per label.</summary>
    Donut,
    /// <summary>Vertical bars with the series next to each other.</summary>
    GroupedVerticalBar,
    /// <summary>Vertical bars with the series on top of each other.</summary>
    StackedVerticalBar,
    /// <summary>Horizontal bars with the series after each other.</summary>
    StackedHorizontalBar
}
