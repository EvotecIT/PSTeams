namespace MessageX.Teams;

/// <summary>A bar, line, pie, or donut chart drawn by Teams.</summary>
public sealed class TeamsAdaptiveChart : TeamsAdaptiveCardElement {
    /// <inheritdoc />
    public override string Type => Kind switch {
        TeamsChartKind.VerticalBar => "Chart.VerticalBar",
        TeamsChartKind.HorizontalBar => "Chart.HorizontalBar",
        TeamsChartKind.Line => "Chart.Line",
        TeamsChartKind.Pie => "Chart.Pie",
        TeamsChartKind.Donut => "Chart.Donut",
        TeamsChartKind.StackedHorizontalBar => "Chart.HorizontalBar.Stacked",
        _ => "Chart.VerticalBar.Grouped"
    };

    /// <summary>Shape of the chart.</summary>
    public TeamsChartKind Kind { get; set; }

    /// <summary>Title above the chart.</summary>
    public string? Title { get; set; }

    /// <summary>Title of the horizontal axis.</summary>
    public string? XAxisTitle { get; set; }

    /// <summary>Title of the vertical axis.</summary>
    public string? YAxisTitle { get; set; }

    /// <summary>Palette for parts without their own color.</summary>
    public TeamsChartColorSet? ColorSet { get; set; }

    /// <summary>Shows the value on each vertical bar.</summary>
    public bool ShowValues { get; set; }

    /// <summary>Values. Line, grouped, and stacked charts take several series; the other kinds take one.</summary>
    public List<TeamsChartSeries> Series { get; } = new();
}
