using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a date picker for a card that a Teams bot sends. The bot receives the date as yyyy-MM-dd.</summary>
/// <example><summary>Ask for a maintenance day</summary><code>New-TeamsAdaptiveDateInput 'day' -Label 'Maintenance day' -Minimum (Get-Date) -Required</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveDateInput")]
[OutputType(typeof(TeamsAdaptiveDateInput))]
public sealed class CmdletNewTeamsAdaptiveDateInput : TeamsAdaptiveInputCmdletBase {
    /// <summary>Initial date.</summary>
    [Parameter]
    public DateTime? Value { get; set; }

    /// <summary>First date that can be selected.</summary>
    [Parameter]
    public DateTime? Minimum { get; set; }

    /// <summary>Last date that can be selected.</summary>
    [Parameter]
    public DateTime? Maximum { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() =>
        WriteInput(new TeamsAdaptiveDateInput { Value = Value, Minimum = Minimum, Maximum = Maximum });
}
