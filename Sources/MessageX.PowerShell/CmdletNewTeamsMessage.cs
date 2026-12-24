using System.Management.Automation;
using MessageX.Teams;

namespace MessageX.PowerShell;

/// <summary>Creates a Teams Workflow message with an Adaptive Card.</summary>
/// <example><summary>Create a message</summary><code>New-TeamsMessage (New-TeamsAdaptiveCard { New-TeamsAdaptiveTextBlock 'Build failed' }) -Summary 'Build failed'</code></example>
[Cmdlet(VerbsCommon.New, "TeamsMessage")]
[OutputType(typeof(TeamsMessageRequest))]
public sealed class CmdletNewTeamsMessage : PSCmdlet {
    /// <summary>Card created by New-TeamsAdaptiveCard.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
    public TeamsAdaptiveCard AdaptiveCard { get; set; } = null!;

    /// <summary>Short text for notifications.</summary>
    [Parameter]
    public string? Summary { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() =>
        WriteObject(new TeamsMessageRequest { AdaptiveCard = AdaptiveCard, Summary = Summary });
}
