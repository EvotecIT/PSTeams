using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Sends one message to any mix of Teams, Slack, and Discord destinations.</summary>
/// <remarks>
/// A failed destination writes an error and does not stop delivery to the others.
/// Keep the PassThru results to reply to, update, or remove the message later.
/// </remarks>
/// <example>
/// <summary>Report a failed build in two places</summary>
/// <code>Send-Message -To Ops, DevSlack -Title 'Build 42 failed' -Severity Error -Facts @{ Branch = 'main' } -Links 'https://example.com/build/42'</code>
/// </example>
/// <example>
/// <summary>Send a prepared card</summary>
/// <code>New-MessageCard -Title 'Backup finished' -Severity Success | Send-Message -To Ops</code>
/// </example>
[Cmdlet(VerbsCommunications.Send, "Message", SupportsShouldProcess = true, DefaultParameterSetName = "Simple")]
[OutputType(typeof(MessageDestinationResult))]
public sealed class CmdletSendMessage : MessageCardCmdletBase {
    /// <summary>Registered destination names, or destinations returned by Get-MessageDestination.</summary>
    [Parameter(Mandatory = true)]
    [ValidateNotNullOrEmpty]
    public object[] To { get; set; } = Array.Empty<object>();

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        // Everything is checked before the first send, so a typo cannot cause a partial delivery.
        var card = ResolveCard();
        var destinations = To.Select(Resolve).Distinct().ToArray()
            .Where(destination => ShouldProcess($"{destination.Name} ({destination.Provider})", "Send message"))
            .ToArray();
        WarnAboutFiles(card, destinations);
        WriteResults(await MessageBroadcaster.SendAsync(card, destinations, CancelToken));
    }

    private IMessageDestination Resolve(object item) {
        item = item is PSObject wrapper ? wrapper.BaseObject : item;
        if (item is IMessageDestination destination) {
            return destination;
        }
        var name = item as string ?? string.Empty;
        var registered = MessageDestinationRegistry.Find(name);
        if (registered is null) {
            ThrowTerminatingError(MessageCardPowerShellSupport.DestinationNotFound(name));
        }
        return registered!;
    }
}
