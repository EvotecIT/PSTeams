using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Turns PowerShell objects into a Slack chart. A message can hold two charts.</summary>
/// <example><summary>Show services by status</summary><code>New-SlackMessage 'Services' -Blocks (Get-Service | Group-Object Status | New-SlackChart 'Services' -Kind Pie)</code></example>
/// <example><summary>Compare two values per month</summary><code>$months | New-SlackChart 'Builds' -Kind Line -Label Month -Value Passed, Failed</code></example>
[Cmdlet(VerbsCommon.New, "SlackChart")]
[OutputType(typeof(SlackChartBlock))]
public sealed class CmdletNewSlackChart : PSCmdlet {
    private readonly List<PSObject> _items = new();

    /// <summary>Title, up to 50 characters.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Objects with a label and one or more numbers, or one dictionary of labels and numbers.</summary>
    [Parameter(Mandatory = true, ValueFromPipeline = true)]
    public PSObject[] InputObject { get; set; } = Array.Empty<PSObject>();

    /// <summary>Shape of the chart.</summary>
    [Parameter]
    public SlackChartKind Kind { get; set; }

    /// <summary>Property that names each category or slice, up to 20 characters. Name by default.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Properties with the numbers. Each one becomes a series. Count by default.</summary>
    [Parameter]
    public string[]? Value { get; set; }

    /// <summary>Title of the horizontal axis.</summary>
    [Parameter]
    public string? XAxisTitle { get; set; }

    /// <summary>Title of the vertical axis.</summary>
    [Parameter]
    public string? YAxisTitle { get; set; }

    /// <summary>Optional unique block identifier.</summary>
    [Parameter]
    public string? BlockId { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => _items.AddRange(InputObject);

    /// <inheritdoc />
    protected override void EndProcessing() {
        if (_items.Count == 0) {
            return;
        }
        var chart = new SlackChartBlock {
            Title = Title, Kind = Kind, XAxisTitle = XAxisTitle, YAxisTitle = YAxisTitle, BlockId = BlockId
        };
        foreach (var (name, points) in ChartPowerShellSupport.Read(_items, Label, Value)) {
            var series = new SlackChartSeries { Name = name };
            series.Points.AddRange(points.Select(static point => new SlackChartPoint(point.Label, point.Value)));
            chart.Series.Add(series);
        }
        WriteObject(chart);
    }
}
