using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a short colored label for a Teams Adaptive Card.</summary>
/// <example><summary>Show a status</summary><code>New-TeamsAdaptiveBadge 'Passed' -Style Good -Icon Checkmark</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveBadge")]
[OutputType(typeof(TeamsAdaptiveBadge))]
public sealed class CmdletNewTeamsAdaptiveBadge : TeamsAdaptiveElementCmdletBase {
    /// <summary>Text. Required when there is no icon.</summary>
    [Parameter(Position = 0)]
    public string? Text { get; set; }

    /// <summary>Name of a Fluent icon, such as Checkmark or 'Calendar,filled'.</summary>
    [Parameter]
    public string? Icon { get; set; }

    /// <summary>Color.</summary>
    [Parameter]
    public TeamsBadgeStyle? Style { get; set; }

    /// <summary>Size.</summary>
    [Parameter]
    public TeamsBadgeSize? Size { get; set; }

    /// <summary>Shape.</summary>
    [Parameter]
    public TeamsBadgeShape? Shape { get; set; }

    /// <summary>Uses a light tint instead of a filled background.</summary>
    [Parameter]
    public SwitchParameter Tint { get; set; }

    /// <summary>Text shown when the pointer rests on the badge.</summary>
    [Parameter]
    public string? Tooltip { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteElement(new TeamsAdaptiveBadge {
        Text = Text, Icon = Icon, Style = Style, Size = Size, Shape = Shape, Tint = Tint, Tooltip = Tooltip
    });
}
