using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Closes a poll that the Discord bot sent. Use Get-DiscordMessage to read the votes.</summary>
/// <example><summary>Close a poll early</summary><code>$sent = Send-DiscordMessage $message $target -Connection $connection -PassThru; Stop-DiscordPoll $sent.Reference -Connection $connection</code></example>
[Cmdlet(VerbsLifecycle.Stop, "DiscordPoll", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(DiscordDeliveryResult))]
public sealed class CmdletStopDiscordPoll : DiscordBotLifecycleCmdletBase {
    /// <summary>Reference of the message with the poll.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
    public MessageReference Reference { get; set; } = null!;

    /// <summary>Returns the typed operation result.</summary>
    [Parameter]
    public SwitchParameter PassThru { get; set; }

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        if (!ShouldProcess(Reference.ConversationId, "Close Discord poll")) {
            return;
        }
        var result = await Client.EndPollAsync(Reference, CancelToken).ConfigureAwait(false);
        if (!result.IsSuccess) {
            WriteError(DiscordPowerShellDeliverySupport.CreateDeliveryFailureError(result, "Stop-DiscordPoll"));
        }
        if (PassThru) {
            WriteObject(result);
        }
    }
}
