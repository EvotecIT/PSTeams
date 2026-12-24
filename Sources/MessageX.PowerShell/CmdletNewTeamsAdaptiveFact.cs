using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a label and value for a fact set.</summary>
/// <example><summary>Create a fact</summary><code>New-TeamsAdaptiveFact 'Branch' 'main'</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveFact")]
[OutputType(typeof(TeamsAdaptiveFact))]
public sealed class CmdletNewTeamsAdaptiveFact : PSCmdlet {
    /// <summary>Label.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Value.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    [AllowEmptyString]
    public string Value { get; set; } = string.Empty;

    /// <inheritdoc />
    protected override void ProcessRecord() {
        WriteObject(new TeamsAdaptiveFact { Title = Title, Value = Value });
    }
}
