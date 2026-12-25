using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates an alert card, or its recovery message, with a consistent layout.</summary>
/// <remarks>The result is a normal card for Send-Message, Send-MessageReply, Update-Message, and ConvertTo-MessageJson.</remarks>
/// <example>
/// <summary>Report a problem</summary>
/// <code>New-MessageAlert 'Disk is almost full' -Severity Critical -Affected 'SQL01' -Source 'Disk check' -StartedAt (Get-Date) -RunbookUrl 'https://example.com/runbooks/disk'</code>
/// </example>
/// <example>
/// <summary>Report that it is resolved, with the duration</summary>
/// <code>New-MessageAlert 'Disk has free space again' -Affected 'SQL01' -StartedAt (Get-Date).AddMinutes(-42) -ResolvedAt (Get-Date)</code>
/// </example>
[Cmdlet(VerbsCommon.New, "MessageAlert")]
[OutputType(typeof(MessageCard))]
public sealed class CmdletNewMessageAlert : NewMessageCardCmdletBase {
    /// <summary>What happened, in a few words.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Details and what to do next.</summary>
    [Parameter(Position = 1)]
    public string? Text { get; set; }

    /// <summary>How serious the problem is. The default is Error.</summary>
    [Parameter]
    public MessageSeverity Severity { get; set; } = MessageSeverity.Error;

    /// <summary>Server, service, or product with the problem.</summary>
    [Parameter]
    public string? Affected { get; set; }

    /// <summary>Tool or check that raised the alert.</summary>
    [Parameter]
    public string? Source { get; set; }

    /// <summary>When the problem started.</summary>
    [Parameter]
    public DateTimeOffset? StartedAt { get; set; }

    /// <summary>When the problem ended. It turns the card into a recovery message.</summary>
    [Parameter]
    public DateTimeOffset? ResolvedAt { get; set; }

    /// <summary>HTTPS page with more information.</summary>
    [Parameter]
    public Uri? DetailsUrl { get; set; }

    /// <summary>HTTPS page with instructions.</summary>
    [Parameter]
    public Uri? RunbookUrl { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteCard(new MessageAlert {
        Title = Title,
        Text = Text,
        Severity = Severity,
        Affected = Affected,
        Source = Source,
        StartedAt = StartedAt,
        ResolvedAt = ResolvedAt,
        DetailsUrl = DetailsUrl,
        RunbookUrl = RunbookUrl
    }.ToCard());
}
