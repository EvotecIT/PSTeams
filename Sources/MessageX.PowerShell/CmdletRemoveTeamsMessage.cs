using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Deletes a message that a Teams bot sent.</summary>
/// <example>
/// <summary>Delete a message</summary>
/// <code>$sent = Send-TeamsMessage 'Test' -Target $channel -Connection $bot -PassThru; Remove-TeamsMessage $sent.Reference -Connection $bot</code>
/// </example>
[Cmdlet(VerbsCommon.Remove, "TeamsMessage", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(TeamsDeliveryResult))]
public sealed class CmdletRemoveTeamsMessage : TeamsLifecycleCmdletBase {
    /// <summary>Reference returned when the message was sent.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
    public MessageReference Reference { get; set; } = null!;

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        if (ShouldProcess(Reference.ConversationId, "Delete Teams message")) {
            WriteResult(await Client.DeleteAsync(Reference, CancelToken), "Remove-TeamsMessage");
        }
    }
}
