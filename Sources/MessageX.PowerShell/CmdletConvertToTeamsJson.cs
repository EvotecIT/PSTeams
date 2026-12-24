using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Renders a Teams Workflow message as JSON without sending it.</summary>
/// <example><summary>Preview a message</summary><code>New-TeamsMessage (New-TeamsAdaptiveCard { New-TeamsAdaptiveTextBlock 'Build failed' }) | ConvertTo-TeamsJson</code></example>
[Cmdlet(VerbsData.ConvertTo, "TeamsJson")]
[OutputType(typeof(string))]
public sealed class CmdletConvertToTeamsJson : PSCmdlet {
    /// <summary>Teams message to render.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
    public TeamsMessageRequest Message { get; set; } = null!;

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteObject(TeamsJsonSerializer.Serialize(Message));
}
