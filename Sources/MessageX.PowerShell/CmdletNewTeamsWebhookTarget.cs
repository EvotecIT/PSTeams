using System.Management.Automation;
using MessageX.Teams;

namespace MessageX.PowerShell;

/// <summary>Creates a send-only Teams Workflow webhook target.</summary>
/// <example><summary>Create a channel destination</summary><code>New-TeamsWebhookTarget -Uri $workflowUrl -Destination Channel -DisplayName 'Release alerts'</code></example>
[Cmdlet(VerbsCommon.New, "TeamsWebhookTarget")]
[OutputType(typeof(TeamsMessageTarget))]
public sealed class CmdletNewTeamsWebhookTarget : PSCmdlet {
    /// <summary>Workflow webhook address. Treat it as a secret.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public Uri Uri { get; set; } = null!;

    /// <summary>Name shown in results and errors.</summary>
    [Parameter]
    public string? DisplayName { get; set; }

    /// <summary>Kind of conversation the Workflow posts to. It is informational.</summary>
    [Parameter]
    public TeamsWorkflowDestinationKind Destination { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() =>
        WriteObject(TeamsMessageTarget.ForWorkflowWebhook(Uri, DisplayName, Destination));
}
