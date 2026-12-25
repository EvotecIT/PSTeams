using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Lists messages that the bot scheduled and Slack has not sent yet.</summary>
/// <example><summary>Show everything that is waiting</summary><code>Get-SlackScheduledMessage -Connection $connection</code></example>
[Cmdlet(VerbsCommon.Get, "SlackScheduledMessage")]
[OutputType(typeof(SlackScheduledMessage))]
public sealed class CmdletGetSlackScheduledMessage : SlackLifecycleCmdletBase {
    /// <summary>Limits the list to one conversation.</summary>
    [Parameter(Position = 0)]
    public string? ConversationId { get; set; }

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        foreach (var message in await Client.GetScheduledAsync(ConversationId, CancelToken).ConfigureAwait(false)) {
            WriteObject(message);
        }
    }
}
