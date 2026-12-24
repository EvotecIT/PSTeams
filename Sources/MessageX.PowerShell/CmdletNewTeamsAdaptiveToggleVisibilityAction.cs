using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a button that shows or hides card elements.</summary>
/// <example><summary>Show hidden details</summary><code>New-TeamsAdaptiveCard -Body { New-TeamsAdaptiveTextBlock 'Full log' -Id 'log' -Hidden } -Actions { New-TeamsAdaptiveToggleVisibilityAction 'Show log' 'log' }</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveToggleVisibilityAction")]
[OutputType(typeof(TeamsAdaptiveToggleVisibilityAction))]
public sealed class CmdletNewTeamsAdaptiveToggleVisibilityAction : PSCmdlet {
    /// <summary>Button text.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Identifiers of the elements to show or hide.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string[] TargetElementId { get; set; } = null!;

    /// <summary>Optional action identifier.</summary>
    [Parameter]
    public string? Id { get; set; }

    /// <summary>Button look.</summary>
    [Parameter]
    public TeamsActionStyle? Style { get; set; }

    /// <summary>HTTPS address of a button icon.</summary>
    [Parameter]
    public Uri? IconUrl { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var action = new TeamsAdaptiveToggleVisibilityAction { Title = Title, Id = Id, Style = Style, IconUrl = IconUrl };
        action.TargetElementIds.AddRange(TargetElementId);
        WriteObject(action);
    }
}
