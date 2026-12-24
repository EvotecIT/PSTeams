using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Groups elements and can give them a background.</summary>
/// <example><summary>Create a warning area</summary><code>New-TeamsAdaptiveContainer -Style Warning -Bleed { New-TeamsAdaptiveTextBlock 'Disk is almost full' }</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveContainer")]
[OutputType(typeof(TeamsAdaptiveContainer))]
public sealed class CmdletNewTeamsAdaptiveContainer : TeamsAdaptiveElementCmdletBase {
    /// <summary>Commands that create the content.</summary>
    [Parameter(Position = 0)]
    public ScriptBlock? Items { get; set; }

    /// <summary>Background style.</summary>
    [Parameter]
    public TeamsContainerStyle? Style { get; set; }

    /// <summary>Extends the background to the edge of the parent.</summary>
    [Parameter]
    public SwitchParameter Bleed { get; set; }

    /// <summary>Minimum height in pixels.</summary>
    [Parameter]
    [ValidateRange(1, 10000)]
    public int? MinimumHeight { get; set; }

    /// <summary>Vertical alignment of the content.</summary>
    [Parameter]
    public TeamsVerticalAlignment? VerticalContentAlignment { get; set; }

    /// <summary>HTTPS address of a background image.</summary>
    [Parameter]
    public Uri? BackgroundUrl { get; set; }

    /// <summary>How the background image fills the area.</summary>
    [Parameter]
    public TeamsImageFillMode? BackgroundFillMode { get; set; }

    /// <summary>Horizontal alignment of the background image.</summary>
    [Parameter]
    public TeamsHorizontalAlignment? BackgroundHorizontalAlignment { get; set; }

    /// <summary>Vertical alignment of the background image.</summary>
    [Parameter]
    public TeamsVerticalAlignment? BackgroundVerticalAlignment { get; set; }

    /// <summary>Action that runs when the area is selected.</summary>
    [Parameter]
    public TeamsAdaptiveAction? SelectAction { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var container = new TeamsAdaptiveContainer {
            Style = Style, Bleed = Bleed, MinimumHeight = MinimumHeight,
            VerticalContentAlignment = VerticalContentAlignment, SelectAction = SelectAction,
            BackgroundImage = BackgroundUrl is null ? null : new TeamsAdaptiveBackgroundImage {
                Url = BackgroundUrl,
                FillMode = BackgroundFillMode,
                HorizontalAlignment = BackgroundHorizontalAlignment,
                VerticalAlignment = BackgroundVerticalAlignment
            }
        };
        container.Items.AddRange(TeamsAdaptiveScriptBlock.Evaluate<TeamsAdaptiveCardElement>(Items));
        WriteElement(container);
    }
}
