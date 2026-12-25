using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Replaces messages that were sent with Send-Message.</summary>
/// <remarks>Teams and Slack bots and Discord destinations support this. Teams Workflow and Slack webhooks can only send new messages.</remarks>
/// <example>
/// <summary>Mark an alert as resolved</summary>
/// <code>$sent = Send-Message -To Releases -Title 'Service is down' -Severity Critical -PassThru; $sent | Update-Message -Title 'Service is back' -Severity Resolved</code>
/// </example>
[Cmdlet(VerbsData.Update, "Message", SupportsShouldProcess = true, DefaultParameterSetName = "Simple")]
[OutputType(typeof(MessageDestinationResult))]
public sealed class CmdletUpdateMessage : MessageCardCmdletBase {
    /// <summary>Results returned by Send-Message -PassThru.</summary>
    [Parameter(Mandatory = true, ValueFromPipeline = true)]
    public MessageDestinationResult[] Message { get; set; } = Array.Empty<MessageDestinationResult>();

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        var card = ResolveCard();
        var messages = Message
            .Where(item => ShouldProcess($"{item.Destination.Name} ({item.Provider})", "Update message"))
            .ToArray();
        WriteResults(await MessageBroadcaster.UpdateAsync(card, messages, CancelToken));
    }
}
