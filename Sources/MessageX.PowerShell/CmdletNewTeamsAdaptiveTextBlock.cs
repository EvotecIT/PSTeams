using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a paragraph of text. Teams applies basic Markdown to it.</summary>
/// <example><summary>Add a heading</summary><code>New-TeamsAdaptiveTextBlock 'Build failed' -Size Large -Weight Bolder -Color Attention</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveTextBlock")]
[OutputType(typeof(TeamsAdaptiveTextBlock))]
public sealed class CmdletNewTeamsAdaptiveTextBlock : TeamsAdaptiveElementCmdletBase {
    /// <summary>Text to show.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    [AllowEmptyString]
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

    /// <summary>Horizontal alignment.</summary>
    [Parameter]
    public TeamsHorizontalAlignment? HorizontalAlignment { get; set; }

    /// <summary>Maximum number of lines.</summary>
    [Parameter]
    [ValidateRange(1, 1000)]
    public int? MaximumLines { get; set; }

    /// <summary>Cuts long text instead of wrapping it.</summary>
    [Parameter]
    public SwitchParameter NoWrap { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        WriteElement(new TeamsAdaptiveTextBlock {
            Text = Text, Size = Size, Weight = Weight, Color = Color, FontType = FontType, Subtle = Subtle,
            HorizontalAlignment = HorizontalAlignment, MaximumLines = MaximumLines, Wrap = !NoWrap
        });
    }
}
