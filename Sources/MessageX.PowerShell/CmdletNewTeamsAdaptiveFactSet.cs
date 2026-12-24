using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Groups label and value facts in a Teams Adaptive Card.</summary>
/// <example><summary>Add incident facts</summary><code>New-TeamsAdaptiveFactSet -Facts { New-TeamsAdaptiveFact -Title 'Incident ID' -Value 'inc-42' }</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveFactSet")]
[OutputType(typeof(TeamsAdaptiveFactSet))]
public sealed class CmdletNewTeamsAdaptiveFactSet : TeamsAdaptiveElementCmdletBase {
    /// <summary>Commands that create the facts.</summary>
    [Parameter(Position = 0)]
    public ScriptBlock? Facts { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var factSet = new TeamsAdaptiveFactSet();
        factSet.Facts.AddRange(TeamsAdaptiveScriptBlock.Evaluate<TeamsAdaptiveFact>(Facts));
        WriteElement(factSet);
    }
}
