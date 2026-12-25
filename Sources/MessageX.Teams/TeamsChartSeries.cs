namespace MessageX.Teams;

/// <summary>A named list of values in a Teams chart.</summary>
public sealed class TeamsChartSeries {
    /// <summary>Name shown in the legend. Required when the chart has more than one series.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Color of the whole series.</summary>
    public TeamsChartColor? Color { get; set; }

    /// <summary>Values, in display order.</summary>
    public List<TeamsChartPoint> Points { get; } = new();
}
