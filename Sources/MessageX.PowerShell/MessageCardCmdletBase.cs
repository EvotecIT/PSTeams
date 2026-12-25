using System.Collections;
using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Card input and result handling shared by the commands that work with every provider.</summary>
public abstract class MessageCardCmdletBase : AsyncPSCmdlet {
    /// <summary>Card created by New-MessageCard, New-MessageAlert, New-MessageReport, or New-MessageRelease.</summary>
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

    /// <summary>People and groups to notify, created with New-MessageMention.</summary>
    [Parameter(ParameterSetName = "Simple")]
    public MessageCardMention[]? Mentions { get; set; }

    /// <summary>Objects to show as a table, with up to 6 properties. Choose them with Select-Object.</summary>
    [Parameter(ParameterSetName = "Simple")]
    public object[]? Table { get; set; }

    /// <summary>File paths to send with the card. Discord and Slack bots deliver files. Webhooks for Teams and Slack only name them.</summary>
    [Parameter(ParameterSetName = "Simple")]
    public object[]? Files { get; set; }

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

    /// <summary>Returns one result per destination.</summary>
    [Parameter]
    public SwitchParameter PassThru { get; set; }

    /// <summary>Creates the card and checks it before anything is sent.</summary>
    protected MessageCard ResolveCard() {
        var card = Card;
        if (ParameterSetName != "Card") {
            card = new MessageCard {
                Title = Title,
                Text = Text,
                Severity = Severity,
                ImageUrl = ImageUrl,
                ImageDescription = ImageDescription,
                Footer = Footer,
                Timestamp = Timestamp,
                Table = MessageCardPowerShellSupport.ToTable(Table)
            };
            MessageCardPowerShellSupport.AddFacts(card, Facts);
            MessageCardPowerShellSupport.AddLinks(card, Links);
            MessageCardPowerShellSupport.AddMentions(card, Mentions);
            MessageCardPowerShellSupport.AddFiles(card, Files, SessionState);
        }
        card.Prepare();
        return card;
    }

    /// <summary>Warns about destinations that can only name the files of the card.</summary>
    protected void WarnAboutFiles(MessageCard card, IEnumerable<IMessageDestination> destinations) {
        if (card.Files.Count == 0) {
            return;
        }
        foreach (var destination in destinations.Where(static item =>
            (item.Capabilities & MessageCapabilities.UploadFile) == 0)) {
            WriteWarning($"'{destination.Name}' ({destination.Provider}) cannot receive files. The card names them instead.");
        }
    }

    /// <summary>Writes an error for every failure and, with PassThru, every result.</summary>
    protected void WriteResults(IEnumerable<MessageDestinationResult> results) {
        foreach (var result in results) {
            if (!result.IsSuccess) {
                WriteError(MessageCardPowerShellSupport.DeliveryFailed(result));
            }
            if (PassThru) {
                WriteObject(result);
            }
        }
    }
}
