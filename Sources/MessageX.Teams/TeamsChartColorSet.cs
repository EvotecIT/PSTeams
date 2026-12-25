namespace MessageX.Teams;

/// <summary>Palette used for the parts of a chart that have no color of their own.</summary>
public enum TeamsChartColorSet {
    /// <summary>Clearly different colors.</summary>
    Categorical,
    /// <summary>Shades of one color.</summary>
    Sequential,
    /// <summary>Two colors that move apart from a neutral middle.</summary>
    Diverging
}
