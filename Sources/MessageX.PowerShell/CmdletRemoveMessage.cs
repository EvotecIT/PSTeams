using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Deletes messages that were sent with Send-Message.</summary>
/// <remarks>Teams and Slack bots and Discord destinations support this. Teams Workflow and Slack webhooks can only send new messages.</remarks>
/// <example>
/// <summary>Remove a message sent by mistake</summary>
/// <code>$sent = Send-Message -To Releases -Title 'Test' -PassThru; $sent | Remove-Message</code>
/// </example>
[Cmdlet(VerbsCommon.Remove, "Message", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(MessageDestinationResult))]
public sealed class CmdletRemoveMessage : AsyncPSCmdlet {
    /// <summary>Results returned by Send-Message -PassThru.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
    public MessageDestinationResult[] Message { get; set; } = Array.Empty<MessageDestinationResult>();

    /// <summary>Returns one result per message.</summary>
    [Parameter]
    public SwitchParameter PassThru { get; set; }

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        var messages = Message
            .Where(item => ShouldProcess($"{item.Destination.Name} ({item.Provider})", "Delete message"))
            .ToArray();
        foreach (var result in await MessageBroadcaster.DeleteAsync(messages, CancelToken)) {
            if (!result.IsSuccess) {
                WriteError(MessageCardPowerShellSupport.DeliveryFailed(result));
            }
            if (PassThru) {
                WriteObject(result);
            }
        }
    }
}
