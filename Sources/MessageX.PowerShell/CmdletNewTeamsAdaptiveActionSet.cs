using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a row of buttons inside the card body.</summary>
/// <example><summary>Add a button row</summary><code>New-TeamsAdaptiveActionSet { New-TeamsAdaptiveOpenUrlAction 'Open report' 'https://example.com/report' }</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveActionSet")]
[OutputType(typeof(TeamsAdaptiveActionSet))]
public sealed class CmdletNewTeamsAdaptiveActionSet : TeamsAdaptiveElementCmdletBase {
    /// <summary>Commands that create the buttons.</summary>
    [Parameter(Position = 0)]
    public ScriptBlock? Actions { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var actionSet = new TeamsAdaptiveActionSet();
        actionSet.Actions.AddRange(TeamsAdaptiveScriptBlock.Evaluate<TeamsAdaptiveAction>(Actions));
        WriteElement(actionSet);
    }
}
