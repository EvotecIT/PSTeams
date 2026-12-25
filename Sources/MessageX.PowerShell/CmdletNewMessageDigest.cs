using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates one card from many events. The most serious items are listed first and decide the severity.</summary>
/// <example>
/// <summary>Send the alerts of a day as one message</summary>
/// <code>$alerts | New-MessageDigest 'Daily checks' -Period 'Last 24 hours' -Source 'Monitoring' | Send-Message -To Ops</code>
/// </example>
/// <example>
/// <summary>Use your own objects</summary>
/// <code>Get-Service | Where-Object Status -eq 'Stopped' | Select-Object @{ n = 'Title'; e = 'DisplayName' }, @{ n = 'Severity'; e = { 'Warning' } }, @{ n = 'Details'; e = 'Name' } | New-MessageDigest 'Stopped services'</code>
/// </example>
[Cmdlet(VerbsCommon.New, "MessageDigest")]
[OutputType(typeof(MessageCard))]
public sealed class CmdletNewMessageDigest : NewMessageCardCmdletBase {
    private readonly MessageDigest _digest = new();

    /// <summary>Digest name.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Short introduction. An empty digest says that there is nothing to report.</summary>
    [Parameter(Position = 1)]
    public string? Text { get; set; }

    /// <summary>Cards, such as the output of New-MessageAlert, texts, or objects with a Title and optionally Severity and Details.</summary>
    [Parameter(ValueFromPipeline = true)]
    [AllowNull]
    [AllowEmptyCollection]
    public object?[]? Items { get; set; }

    /// <summary>Time that the digest covers, such as 'Last 24 hours'.</summary>
    [Parameter]
    public string? Period { get; set; }

    /// <summary>Tool that created the digest.</summary>
    [Parameter]
    public string? Source { get; set; }

    /// <summary>When the digest was created.</summary>
    [Parameter]
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>HTTPS page with all items.</summary>
    [Parameter]
    public Uri? DetailsUrl { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        foreach (var item in Items ?? Array.Empty<object?>()) {
            switch (MessageCardPowerShellSupport.Unwrap(item)) {
                case null:
                    break;
                case MessageCard card:
                    _digest.Add(card);
                    break;
                case MessageDigestItem ready:
                    _digest.Items.Add(ready);
                    break;
                case string text:
                    _digest.Items.Add(new MessageDigestItem(text));
                    break;
                default:
                    _digest.Items.Add(ToItem(item));
                    break;
            }
        }
    }

    /// <inheritdoc />
    protected override void EndProcessing() {
        _digest.Title = Title;
        _digest.Text = Text;
        _digest.Period = Period;
        _digest.Source = Source;
        _digest.CreatedAt = CreatedAt;
        _digest.DetailsUrl = DetailsUrl;
        WriteCard(_digest.ToCard());
    }

    private static MessageDigestItem ToItem(object? item) {
        string? Read(string name) => MessageCardPowerShellSupport.ToText(MessageCardPowerShellSupport.ReadProperty(item, name));
        var title = Read("Title");
        if (string.IsNullOrWhiteSpace(title)) {
            throw new ArgumentException("Digest items need a Title property. Use Select-Object to create it.");
        }
        var severity = Read("Severity");
        return new MessageDigestItem(
            title!,
            string.IsNullOrWhiteSpace(severity) ? MessageSeverity.None : LanguagePrimitives.ConvertTo<MessageSeverity>(severity),
            Read("Details"));
    }
}
