using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a Slack block with standard Markdown, including headings, lists, tables, and code blocks.</summary>
/// <example><summary>Send release notes written in Markdown</summary><code>New-SlackMessage 'Release 1.4' -Blocks (Get-Content .\CHANGELOG.md | New-SlackMarkdown)</code></example>
[Cmdlet(VerbsCommon.New, "SlackMarkdown")]
[OutputType(typeof(SlackMarkdownBlock))]
public sealed class CmdletNewSlackMarkdown : PSCmdlet {
    private readonly List<string> _lines = new();

    /// <summary>Markdown. Several strings become several lines. One message can hold 12,000 characters.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
    [AllowEmptyString]
    public string[] Text { get; set; } = Array.Empty<string>();

    /// <inheritdoc />
    protected override void ProcessRecord() => _lines.AddRange(Text);

    /// <inheritdoc />
    protected override void EndProcessing() =>
        WriteObject(new SlackMarkdownBlock { Text = string.Join("\n", _lines) });
}
