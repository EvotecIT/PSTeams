using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a gauge for a Teams Adaptive Card.</summary>
/// <example><summary>Show disk usage</summary><code>New-TeamsAdaptiveCard { New-TeamsAdaptiveGauge 87 -Title 'Disk C:' -SubLabel 'used' -Segments @{ Label = 'Fine'; Size = 80; Color = 'Good' }, @{ Label = 'Nearly full'; Size = 20; Color = 'Attention' } }</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveGauge")]
[OutputType(typeof(TeamsAdaptiveGauge))]
public sealed class CmdletNewTeamsAdaptiveGauge : TeamsAdaptiveElementCmdletBase {
    /// <summary>Value the needle points to.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public double Value { get; set; }

    /// <summary>Title above the gauge.</summary>
    [Parameter]
    public string? Title { get; set; }

    /// <summary>Text below the value.</summary>
    [Parameter]
    public string? SubLabel { get; set; }

    /// <summary>Start of the scale.</summary>
    [Parameter]
    public double Minimum { get; set; }

    /// <summary>End of the scale.</summary>
    [Parameter]
    public double Maximum { get; set; } = 100;

    /// <summary>Colored parts of the scale, as dictionaries with Label, Size, and Color.</summary>
    [Parameter]
    public TeamsGaugeSegment[] Segments { get; set; } = Array.Empty<TeamsGaugeSegment>();

    /// <summary>Shows the value as a fraction, such as 7/10, instead of a percentage.</summary>
    [Parameter]
    public SwitchParameter ShowAsFraction { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var gauge = new TeamsAdaptiveGauge {
            Value = Value, Title = Title, SubLabel = SubLabel,
            Minimum = Minimum, Maximum = Maximum, ShowAsFraction = ShowAsFraction
        };
        gauge.Segments.AddRange(Segments);
        WriteElement(gauge);
    }
}
