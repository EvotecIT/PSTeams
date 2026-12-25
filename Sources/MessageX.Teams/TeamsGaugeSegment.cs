namespace MessageX.Teams;

/// <summary>One colored part of a Teams gauge.</summary>
public sealed class TeamsGaugeSegment {
    /// <summary>Name shown in the legend.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Size, in the same unit as the gauge.</summary>
    public double Size { get; set; }

    /// <summary>Color.</summary>
    public TeamsChartColor? Color { get; set; }
}
