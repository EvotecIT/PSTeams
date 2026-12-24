using System.Collections;
using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Sends one message to any mix of Teams, Slack, and Discord destinations.</summary>
/// <remarks>A failed destination writes an error and does not stop delivery to the others.</remarks>
/// <example>
/// <summary>Send an alert to two registered destinations</summary>
/// <code>Send-Message -To Ops, DevSlack -Title 'Build 42 failed' -Severity Error -Facts @{ Branch = 'main' } -Link 'https://example.com/build/42'</code>
/// </example>
/// <example>
/// <summary>Send a prepared card</summary>
/// <code>New-MessageCard -Title 'Backup finished' -Severity Success | Send-Message -To Ops</code>
/// </example>
[Cmdlet(VerbsCommunications.Send, "Message", SupportsShouldProcess = true, DefaultParameterSetName = "Simple")]
[OutputType(typeof(MessageDestinationResult))]
public sealed class CmdletSendMessage : AsyncPSCmdlet {
    /// <summary>Registered destination names, or objects from Get-MessageDestination.</summary>
    [Parameter(Mandatory = true)]
    [ValidateNotNullOrEmpty]
    public object[] To { get; set; } = Array.Empty<object>();

    /// <summary>Card created by New-MessageCard.</summary>
    [Parameter(Mandatory = true, ValueFromPipeline = true, ParameterSetName = "Card")]
    public MessageCard Card { get; set; } = null!;

    /// <summary>Card title.</summary>
    [Parameter(ParameterSetName = "Simple", Position = 0)]
    public string? Title { get; set; }

    /// <summary>Main text. It is shown literally, without Markdown.</summary>
    [Parameter(ParameterSetName = "Simple", Position = 1)]
    public string? Text { get; set; }

    /// <summary>Severity that sets the accent color and title symbol.</summary>
    [Parameter(ParameterSetName = "Simple")]
    public MessageSeverity Severity { get; set; }

    /// <summary>Labels and values. Use an [ordered] dictionary to control the order.</summary>
    [Parameter(ParameterSetName = "Simple")]
    public IDictionary? Facts { get; set; }

    /// <summary>One HTTPS URL, or a dictionary of button titles and HTTPS URLs.</summary>
    [Parameter(ParameterSetName = "Simple")]
    public object? Links { get; set; }

    /// <summary>HTTPS image shown below the content.</summary>
    [Parameter(ParameterSetName = "Simple")]
    public Uri? ImageUrl { get; set; }

    /// <summary>Image description for screen readers.</summary>
    [Parameter(ParameterSetName = "Simple")]
    public string? ImageDescription { get; set; }

    /// <summary>Small print, such as the script or server name.</summary>
    [Parameter(ParameterSetName = "Simple")]
    public string? Footer { get; set; }

    /// <summary>Event time, shown in the reader's time zone.</summary>
    [Parameter(ParameterSetName = "Simple")]
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>Returns one result for each destination.</summary>
    [Parameter]
    public SwitchParameter PassThru { get; set; }

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        var card = ParameterSetName == "Card" ? Card : CreateCard();
        // Everything is checked before the first send, so a typo cannot cause a partial delivery.
        card.Prepare();
        var destinations = To.Select(Resolve).Distinct().ToArray()
            .Where(destination => ShouldProcess($"{destination.Name} ({destination.Provider})", "Send message"))
            .ToArray();

        var results = await MessageBroadcaster.SendAsync(card, destinations, CancelToken);
        foreach (var result in results) {
            if (!result.IsSuccess) {
                WriteError(new ErrorRecord(
                    new MessageDeliveryException(
                        $"Message was not delivered to '{result.Destination}' ({result.Provider}). {result.ErrorMessage}",
                        result.ErrorKind,
                        result.Delivery?.StatusCode,
                        result.Delivery?.ProviderCode),
                    "MessageDeliveryFailed",
                    ErrorCategory.ConnectionError,
                    result.Destination));
            }
            if (PassThru) {
                WriteObject(result);
            }
        }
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

    private MessageCard CreateCard() {
        var card = new MessageCard {
            Title = Title,
            Text = Text,
            Severity = Severity,
            ImageUrl = ImageUrl,
            ImageDescription = ImageDescription,
            Footer = Footer,
            Timestamp = Timestamp
        };
        MessageCardPowerShellSupport.AddFacts(card, Facts);
        MessageCardPowerShellSupport.AddLinks(card, Links);
        return card;
    }
}
