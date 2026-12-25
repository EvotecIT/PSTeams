using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a card that looks right in Teams, Slack, and Discord.</summary>
/// <example>
/// <summary>Create a card with facts and two links</summary>
/// <code>New-MessageCard -Title 'Build 42 failed' -Severity Error -Facts ([ordered] @{ Branch = 'main'; Stage = 'Test' }) -Links ([ordered] @{ 'Open build' = 'https://example.com/build/42'; Logs = 'https://example.com/build/42/logs' })</code>
/// </example>
/// <example>
/// <summary>Show objects as a table and attach the full list</summary>
/// <code>$services = Get-Service | Where-Object Status -eq 'Stopped' | Select-Object Name, Status; $services | Export-Csv ./services.csv; New-MessageCard -Title 'Stopped services' -Severity Warning -Table $services -Files ./services.csv</code>
/// </example>
[Cmdlet(VerbsCommon.New, "MessageCard")]
[OutputType(typeof(MessageCard))]
public sealed class CmdletNewMessageCard : NewMessageCardCmdletBase {
    /// <summary>Card title.</summary>
    [Parameter(Position = 0)]
    public string? Title { get; set; }

    /// <summary>Main text. It is shown literally, without Markdown.</summary>
    [Parameter(Position = 1)]
    public string? Text { get; set; }

    /// <summary>Severity that sets the accent color and title symbol.</summary>
    [Parameter]
    public MessageSeverity Severity { get; set; }

    /// <summary>Objects to show as a table, with up to 6 properties. Choose them with Select-Object.</summary>
    [Parameter]
    public object[]? Table { get; set; }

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
        WriteCard(new MessageCard {
            Title = Title,
            Text = Text,
            Severity = Severity,
            ImageUrl = ImageUrl,
            ImageDescription = ImageDescription,
            Footer = Footer,
            Timestamp = Timestamp,
            Table = MessageCardPowerShellSupport.ToTable(Table)
        });
    }
}
