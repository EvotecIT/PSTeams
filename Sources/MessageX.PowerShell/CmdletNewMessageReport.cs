using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a report card with counts, a table, and a link. The counts decide the severity.</summary>
/// <example>
/// <summary>Summarize a check</summary>
/// <code>New-MessageReport 'Nightly backup' -Failed 1 -Passed 41 -Table ([pscustomobject] @{ Server = 'SQL01'; Status = 'Failed' }) -Source 'Backup check' -ReportUrl 'https://example.com/reports/42'</code>
/// </example>
[Cmdlet(VerbsCommon.New, "MessageReport")]
[OutputType(typeof(MessageCard))]
public sealed class CmdletNewMessageReport : NewMessageCardCmdletBase {
    /// <summary>Report name.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Short summary.</summary>
    [Parameter(Position = 1)]
    public string? Text { get; set; }

    /// <summary>Number of failed items. Any failure makes the report an error.</summary>
    [Parameter]
    public int? Failed { get; set; }

    /// <summary>Number of items that need attention.</summary>
    [Parameter]
    public int? Warnings { get; set; }

    /// <summary>Number of items without problems.</summary>
    [Parameter]
    public int? Passed { get; set; }

    /// <summary>Objects to show as a table, with up to 6 properties. Choose them with Select-Object.</summary>
    [Parameter]
    public object[]? Table { get; set; }

    /// <summary>Tool that created the report.</summary>
    [Parameter]
    public string? Source { get; set; }

    /// <summary>When the report was created.</summary>
    [Parameter]
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>HTTPS page with the full report.</summary>
    [Parameter]
    public Uri? ReportUrl { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteCard(new MessageReport {
        Title = Title,
        Text = Text,
        Failed = Failed,
        Warnings = Warnings,
        Passed = Passed,
        Table = MessageCardPowerShellSupport.ToTable(Table),
        Source = Source,
        CreatedAt = CreatedAt,
        ReportUrl = ReportUrl
    }.ToCard());
}
