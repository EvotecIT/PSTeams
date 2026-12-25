using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a checkbox for a card that a Teams bot sends. The bot receives true or false.</summary>
/// <example><summary>Ask for a confirmation</summary><code>New-TeamsAdaptiveToggleInput 'notify' 'Tell the team when it is done' -Checked</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveToggleInput")]
[OutputType(typeof(TeamsAdaptiveToggleInput))]
public sealed class CmdletNewTeamsAdaptiveToggleInput : TeamsAdaptiveInputCmdletBase {
    /// <summary>Text next to the checkbox.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Selects the checkbox at the start.</summary>
    [Parameter]
    public SwitchParameter Checked { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteInput(new TeamsAdaptiveToggleInput { Title = Title, Checked = Checked });
}
