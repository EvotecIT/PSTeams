using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates one column of a column set.</summary>
/// <example><summary>Create a narrow column</summary><code>New-TeamsAdaptiveColumn -Width Auto { New-TeamsAdaptiveImage 'https://example.com/icon.png' -Size Small }</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveColumn")]
[OutputType(typeof(TeamsAdaptiveColumn))]
public sealed class CmdletNewTeamsAdaptiveColumn : TeamsAdaptiveElementCmdletBase {
    /// <summary>Commands that create the content.</summary>
    [Parameter(Position = 0)]
    public ScriptBlock? Items { get; set; }

    /// <summary>Auto, Stretch, a relative weight such as 2, or pixels such as 50px.</summary>
    [Parameter]
    public string? Width { get; set; }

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

    /// <summary>Action that runs when the area is selected.</summary>
    [Parameter]
    public TeamsAdaptiveAction? SelectAction { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var column = new TeamsAdaptiveColumn {
            Width = Width?.ToLowerInvariant(), Style = Style, Bleed = Bleed, MinimumHeight = MinimumHeight,
            VerticalContentAlignment = VerticalContentAlignment, SelectAction = SelectAction
        };
        column.Items.AddRange(TeamsAdaptiveScriptBlock.Evaluate<TeamsAdaptiveCardElement>(Items));
        WriteElement(column);
    }
}
