using System.Collections;
using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a card that looks right in Teams, Slack, and Discord.</summary>
/// <example>
/// <summary>Create a card with facts and two links</summary>
/// <code>New-MessageCard -Title 'Build 42 failed' -Severity Error -Facts ([ordered] @{ Branch = 'main'; Stage = 'Test' }) -Links ([ordered] @{ 'Open build' = 'https://example.com/build/42'; Logs = 'https://example.com/build/42/logs' })</code>
/// </example>
[Cmdlet(VerbsCommon.New, "MessageCard")]
[OutputType(typeof(MessageCard))]
public sealed class CmdletNewMessageCard : PSCmdlet {
    /// <summary>Card title.</summary>
    [Parameter(Position = 0)]
    public string? Title { get; set; }

    /// <summary>Main text. It is shown literally, without Markdown.</summary>
    [Parameter(Position = 1)]
    public string? Text { get; set; }

    /// <summary>Severity that sets the accent color and title symbol.</summary>
    [Parameter]
    public MessageSeverity Severity { get; set; }

    /// <summary>Labels and values. Use an [ordered] dictionary to control the order.</summary>
    [Parameter]
    public IDictionary? Facts { get; set; }

    /// <summary>One HTTPS URL, or a dictionary of button titles and HTTPS URLs.</summary>
    [Parameter]
    public object? Links { get; set; }

    /// <summary>HTTPS image shown below the content.</summary>
    [Parameter]
    public Uri? ImageUrl { get; set; }

    /// <summary>Image description for screen readers.</summary>
    [Parameter]
    public string? ImageDescription { get; set; }

    /// <summary>Small print, such as the script or server name.</summary>
    [Parameter]
    public string? Footer { get; set; }

    /// <summary>Event time, shown in the reader's time zone.</summary>
    [Parameter]
    public DateTimeOffset? Timestamp { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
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
        card.Prepare();
        WriteObject(card);
    }
}
