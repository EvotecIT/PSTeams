namespace MessageX.Slack;

/// <summary>A named list of values in a Slack chart.</summary>
public sealed class SlackChartSeries {
    /// <summary>Name shown in the legend, up to 20 characters. Not used by pie charts.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Values, in display order.</summary>
    public List<SlackChartPoint> Points { get; } = new();
}
