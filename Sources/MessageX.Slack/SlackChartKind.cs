namespace MessageX.Slack;

/// <summary>Shape of a Slack chart.</summary>
public enum SlackChartKind {
    /// <summary>Bars.</summary>
    Bar,
    /// <summary>Lines.</summary>
    Line,
    /// <summary>Filled areas.</summary>
    Area,
    /// <summary>A pie with one slice per label.</summary>
    Pie
}
