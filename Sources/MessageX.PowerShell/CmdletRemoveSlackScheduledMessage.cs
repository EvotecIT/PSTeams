using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Cancels a scheduled Slack message. Slack refuses this in the last 60 seconds before it is sent.</summary>
/// <example><summary>Cancel everything that waits for one channel</summary><code>Get-SlackScheduledMessage 'C0123456789' -Connection $connection | Remove-SlackScheduledMessage -Connection $connection</code></example>
[Cmdlet(VerbsCommon.Remove, "SlackScheduledMessage", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(SlackDeliveryResult))]
public sealed class CmdletRemoveSlackScheduledMessage : SlackLifecycleCmdletBase {
    /// <summary>Message from Get-SlackScheduledMessage, or ScheduledMessage from the result of Send-SlackMessage.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
    public SlackScheduledMessage Message { get; set; } = null!;

    /// <summary>Returns the typed operation result.</summary>
    [Parameter]
    public SwitchParameter PassThru { get; set; }

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        if (!ShouldProcess(Message.ConversationId, $"Cancel Slack message scheduled for {Message.SendAt.ToLocalTime():g}")) {
            return;
        }
        var result = await Client.CancelScheduledAsync(Message, CancelToken).ConfigureAwait(false);
        if (!result.IsSuccess) {
            WriteError(SlackPowerShellDeliverySupport.CreateDeliveryFailureError(result, "Remove-SlackScheduledMessage"));
        }
        if (PassThru) {
            WriteObject(result);
        }
    }
}
