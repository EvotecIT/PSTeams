using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a highlighted code block for a Teams Adaptive Card. Teams shows it on the desktop and in the browser, but not on phones.</summary>
/// <example><summary>Show the end of a log</summary><code>New-TeamsAdaptiveCard { Get-Content build.log -Tail 10 | New-TeamsAdaptiveCodeBlock }</code></example>
/// <example><summary>Show a script with its line numbers</summary><code>New-TeamsAdaptiveCodeBlock 'Restart-Service Spooler' -Language PowerShell -StartLine 12</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveCodeBlock")]
[OutputType(typeof(TeamsAdaptiveCodeBlock))]
public sealed class CmdletNewTeamsAdaptiveCodeBlock : TeamsAdaptiveElementCmdletBase {
    private readonly List<string> _lines = new();

    /// <summary>Code. Several strings become several lines.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
    [AllowEmptyString]
    public string[] Code { get; set; } = Array.Empty<string>();

    /// <summary>Language used for highlighting.</summary>
    [Parameter]
    public TeamsCodeLanguage Language { get; set; }

    /// <summary>Number of the first line.</summary>
    [Parameter]
    [ValidateRange(1, int.MaxValue)]
    public int StartLine { get; set; } = 1;

    /// <inheritdoc />
    protected override void ProcessRecord() => _lines.AddRange(Code);

    /// <inheritdoc />
    protected override void EndProcessing() => WriteElement(new TeamsAdaptiveCodeBlock {
        Code = string.Join("\n", _lines), Language = Language, StartLine = StartLine
    });
}
