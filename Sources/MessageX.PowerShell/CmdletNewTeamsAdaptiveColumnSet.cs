using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Places columns side by side.</summary>
/// <example><summary>Place an icon next to text</summary><code>New-TeamsAdaptiveColumnSet { New-TeamsAdaptiveColumn -Width Auto { New-TeamsAdaptiveImage 'https://example.com/icon.png' }; New-TeamsAdaptiveColumn { New-TeamsAdaptiveTextBlock 'Ready' } }</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveColumnSet")]
[OutputType(typeof(TeamsAdaptiveColumnSet))]
public sealed class CmdletNewTeamsAdaptiveColumnSet : TeamsAdaptiveElementCmdletBase {
    /// <summary>Commands that create the columns.</summary>
    [Parameter(Position = 0)]
    public ScriptBlock? Columns { get; set; }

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

    /// <summary>Horizontal alignment.</summary>
    [Parameter]
    public TeamsHorizontalAlignment? HorizontalAlignment { get; set; }

    /// <summary>Action that runs when the area is selected.</summary>
    [Parameter]
    public TeamsAdaptiveAction? SelectAction { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var columnSet = new TeamsAdaptiveColumnSet {
            Style = Style, Bleed = Bleed, MinimumHeight = MinimumHeight,
            HorizontalAlignment = HorizontalAlignment, SelectAction = SelectAction
        };
        columnSet.Columns.AddRange(TeamsAdaptiveScriptBlock.Evaluate<TeamsAdaptiveColumn>(Columns));
        WriteElement(columnSet);
    }
}
