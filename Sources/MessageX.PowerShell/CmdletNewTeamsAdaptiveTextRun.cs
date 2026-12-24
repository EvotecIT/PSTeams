using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates one formatted part of a rich text block.</summary>
/// <example><summary>Create bold text</summary><code>New-TeamsAdaptiveTextRun 'failed' -Weight Bolder -Color Attention</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveTextRun")]
[OutputType(typeof(TeamsAdaptiveTextRun))]
public sealed class CmdletNewTeamsAdaptiveTextRun : PSCmdlet {
    /// <summary>Text to show.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Text { get; set; } = string.Empty;

    /// <summary>Text size.</summary>
    [Parameter]
    public TeamsTextSize? Size { get; set; }

    /// <summary>Text weight.</summary>
    [Parameter]
    public TeamsTextWeight? Weight { get; set; }

    /// <summary>Text color.</summary>
    [Parameter]
    public TeamsTextColor? Color { get; set; }

    /// <summary>Font family.</summary>
    [Parameter]
    public TeamsFontType? FontType { get; set; }

    /// <summary>Makes the text less prominent.</summary>
    [Parameter]
    public SwitchParameter Subtle { get; set; }

    /// <summary>Italic text.</summary>
    [Parameter]
    public SwitchParameter Italic { get; set; }

    /// <summary>Struck-through text.</summary>
    [Parameter]
    public SwitchParameter StrikeThrough { get; set; }

    /// <summary>Highlighted text.</summary>
    [Parameter]
    public SwitchParameter Highlight { get; set; }

    /// <summary>Underlined text.</summary>
    [Parameter]
    public SwitchParameter Underline { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        WriteObject(new TeamsAdaptiveTextRun {
            Text = Text, Size = Size, Weight = Weight, Color = Color, FontType = FontType, Subtle = Subtle,
            Italic = Italic, StrikeThrough = StrikeThrough, Highlight = Highlight, Underline = Underline
        });
    }
}
