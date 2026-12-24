using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a paragraph made of differently formatted parts.</summary>
/// <example><summary>Mix normal and bold text</summary><code>New-TeamsAdaptiveRichTextBlock { New-TeamsAdaptiveTextRun 'Build ' ; New-TeamsAdaptiveTextRun 'failed' -Weight Bolder }</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveRichTextBlock")]
[OutputType(typeof(TeamsAdaptiveRichTextBlock))]
public sealed class CmdletNewTeamsAdaptiveRichTextBlock : TeamsAdaptiveElementCmdletBase {
    /// <summary>Commands that create the text parts.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public ScriptBlock Inlines { get; set; } = null!;

    /// <summary>Horizontal alignment.</summary>
    [Parameter]
    public TeamsHorizontalAlignment? HorizontalAlignment { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var block = new TeamsAdaptiveRichTextBlock { HorizontalAlignment = HorizontalAlignment };
        block.Inlines.AddRange(TeamsAdaptiveScriptBlock.Evaluate<TeamsAdaptiveTextRun>(Inlines));
        WriteElement(block);
    }
}
