using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Turns PowerShell objects into a chart in a Teams Adaptive Card.</summary>
/// <example><summary>Show services by status</summary><code>New-TeamsAdaptiveCard { Get-Service | Group-Object Status | New-TeamsAdaptiveChart 'Services' -Kind Donut }</code></example>
/// <example><summary>Compare two values per month</summary><code>$months | New-TeamsAdaptiveChart 'Builds' -Kind Line -Label Month -Value Passed, Failed</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveChart")]
[OutputType(typeof(TeamsAdaptiveChart))]
public sealed class CmdletNewTeamsAdaptiveChart : TeamsAdaptiveElementCmdletBase {
    private readonly List<PSObject> _items = new();

    /// <summary>Title above the chart.</summary>
    [Parameter(Position = 0)]
    public string? Title { get; set; }

    /// <summary>Objects with a label and one or more numbers, or one dictionary of labels and numbers.</summary>
    [Parameter(Mandatory = true, ValueFromPipeline = true)]
    public PSObject[] InputObject { get; set; } = Array.Empty<PSObject>();

    /// <summary>Shape of the chart. By default, vertical bars are used, grouped when there are several values.</summary>
    [Parameter]
    public TeamsChartKind? Kind { get; set; }

    /// <summary>Property that names each bar, slice, or position. Name by default.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Properties with the numbers. Each one becomes a series. Count by default.</summary>
    [Parameter]
    public string[]? Value { get; set; }

    /// <summary>Colors of the series, or of the bars or slices when there is one series.</summary>
    [Parameter]
    public TeamsChartColor[] Color { get; set; } = Array.Empty<TeamsChartColor>();

    /// <summary>Palette for parts without their own color.</summary>
    [Parameter]
    public TeamsChartColorSet? ColorSet { get; set; }

    /// <summary>Title of the horizontal axis.</summary>
    [Parameter]
    public string? XAxisTitle { get; set; }

    /// <summary>Title of the vertical axis.</summary>
    [Parameter]
    public string? YAxisTitle { get; set; }

    /// <summary>Shows the value on each vertical bar.</summary>
    [Parameter]
    public SwitchParameter ShowValues { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => _items.AddRange(InputObject);

    /// <inheritdoc />
    protected override void EndProcessing() {
        if (_items.Count == 0) {
            return;
        }
        var data = ChartPowerShellSupport.Read(_items, Label, Value);
        var chart = new TeamsAdaptiveChart {
            Kind = Kind ?? (data.Count > 1 ? TeamsChartKind.GroupedVerticalBar : TeamsChartKind.VerticalBar),
            Title = Title,
            XAxisTitle = XAxisTitle,
            YAxisTitle = YAxisTitle,
            ColorSet = ColorSet,
            ShowValues = ShowValues
        };
        var colorPoints = chart.Kind is TeamsChartKind.VerticalBar or TeamsChartKind.HorizontalBar or
            TeamsChartKind.Pie or TeamsChartKind.Donut;
        for (var index = 0; index < data.Count; index++) {
            var series = new TeamsChartSeries { Name = data[index].Name, Color = colorPoints ? null : ColorAt(index) };
            series.Points.AddRange(data[index].Points.Select((point, position) =>
                new TeamsChartPoint(point.Label, point.Value, colorPoints ? ColorAt(position) : null)));
            chart.Series.Add(series);
        }
        WriteElement(chart);
    }

    private TeamsChartColor? ColorAt(int index) => index < Color.Length ? Color[index] : null;
}
