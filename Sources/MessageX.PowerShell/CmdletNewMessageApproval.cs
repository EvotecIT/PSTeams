using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates Approve and Reject buttons with your own texts or a comment field, for any message card.</summary>
/// <remarks>
/// Teams needs a bot. In Slack and Discord, the app or bot that sends the card must receive its interactions.
/// PowerShell sends the card, but it cannot wait for the answer. The application that hosts the bot receives it with
/// OnTeamsApproval, OnSlackApproval, or OnDiscordApproval from the hosting packages.
/// </remarks>
/// <example>
/// <summary>Ask for an approval with a comment</summary>
/// <code>New-MessageCard 'Deploy version 2.1?' 'All tests passed.' -Approval (New-MessageApproval 'deploy-42' -CommentLabel 'Comment') | Send-Message -To Releases</code>
/// </example>
[Cmdlet(VerbsCommon.New, "MessageApproval")]
[OutputType(typeof(MessageCardApproval))]
public sealed class CmdletNewMessageApproval : PSCmdlet {
    /// <summary>Your identifier of the request, with up to 80 characters. It comes back with the answer.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string RequestId { get; set; } = string.Empty;

    /// <summary>Adds a comment field with this label in Teams and Slack. Discord messages cannot contain fields.</summary>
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
    protected override void ProcessRecord() => WriteObject(new MessageCardApproval(RequestId) {
        CommentLabel = CommentLabel, ApproveText = ApproveText, RejectText = RejectText
    });
}
