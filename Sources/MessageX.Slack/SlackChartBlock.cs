namespace MessageX.Slack;

/// <summary>A bar, line, area, or pie chart drawn by Slack. A message can hold two charts; a modal cannot hold any.</summary>
public sealed class SlackChartBlock : SlackBlock {
    /// <inheritdoc />
    public override string Type => "data_visualization";

    /// <summary>Shape of the chart.</summary>
    public SlackChartKind Kind { get; set; }

    /// <summary>Title, up to 50 characters.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Title of the horizontal axis, up to 50 characters.</summary>
    public string? XAxisTitle { get; set; }

    /// <summary>Title of the vertical axis, up to 50 characters.</summary>
    public string? YAxisTitle { get; set; }

    /// <summary>
    /// Up to 12 series with up to 20 values each. Every series needs the same labels. A pie chart takes one series
    /// with up to 12 values.
    /// </summary>
    public List<SlackChartSeries> Series { get; } = new();
}
