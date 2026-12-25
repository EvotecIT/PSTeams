using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a message with Approve and Reject buttons for a Teams bot.</summary>
/// <remarks>
/// PowerShell sends the message, but it cannot wait for the answer. The application that hosts the bot receives it,
/// for example with OnTeamsApproval from MessageX.Teams.Hosting.AspNetCore.
/// </remarks>
/// <example>
/// <summary>Ask for an approval</summary>
/// <code>$card = New-MessageCard -Title 'Deploy version 2.1?' -Text 'All tests passed.'; New-TeamsApproval $card -RequestId 'deploy-42' -CommentLabel 'Comment' | Send-TeamsMessage -Target $channel -Connection $bot</code>
/// </example>
[Cmdlet(VerbsCommon.New, "TeamsApproval")]
[OutputType(typeof(TeamsMessageRequest))]
public sealed class CmdletNewTeamsApproval : PSCmdlet {
    /// <summary>Description of the request, created by New-MessageCard.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
    public MessageCard Card { get; set; } = null!;

    /// <summary>Your identifier of the request. The bot receives it with the answer.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string RequestId { get; set; } = string.Empty;

    /// <summary>Adds a comment field with this label.</summary>
    [Parameter]
    public string? CommentLabel { get; set; }

    /// <summary>Text of the Approve button.</summary>
    [Parameter]
    [ValidateNotNullOrEmpty]
    public string ApproveText { get; set; } = "Approve";

    /// <summary>Text of the Reject button.</summary>
    [Parameter]
    [ValidateNotNullOrEmpty]
    public string RejectText { get; set; } = "Reject";

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteObject(new TeamsApproval(RequestId, Card) {
        CommentLabel = CommentLabel, ApproveText = ApproveText, RejectText = RejectText
    }.ToTeamsMessage());
}
