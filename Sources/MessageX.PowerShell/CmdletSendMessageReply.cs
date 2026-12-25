using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Replies to messages that were sent with Send-Message.</summary>
/// <remarks>Teams, Slack, and Discord bot destinations support this. Webhooks cannot reply.</remarks>
/// <example>
/// <summary>Add details to an alert</summary>
/// <code>$sent = Send-Message -To Releases -Title 'Service is down' -Severity Critical -PassThru; $sent | Send-MessageReply -Text 'The server is restarting.'</code>
/// </example>
[Cmdlet(VerbsCommunications.Send, "MessageReply", SupportsShouldProcess = true, DefaultParameterSetName = "Simple")]
[OutputType(typeof(MessageDestinationResult))]
public sealed class CmdletSendMessageReply : MessageCardCmdletBase {
    /// <summary>Results returned by Send-Message -PassThru.</summary>
    [Parameter(Mandatory = true, ValueFromPipeline = true)]
    public MessageDestinationResult[] Message { get; set; } = Array.Empty<MessageDestinationResult>();

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        var card = ResolveCard();
        var messages = Message
            .Where(item => ShouldProcess($"{item.Destination.Name} ({item.Provider})", "Reply to message"))
            .ToArray();
        WarnAboutFiles(card, messages.Select(static item => item.Destination));
        WriteResults(await MessageBroadcaster.ReplyAsync(card, messages, CancelToken));
    }
}
