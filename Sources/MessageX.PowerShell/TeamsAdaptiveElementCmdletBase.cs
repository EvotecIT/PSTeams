using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Options shared by all commands that create an Adaptive Card element.</summary>
public abstract class TeamsAdaptiveElementCmdletBase : PSCmdlet {
    /// <summary>Identifier used to show or hide the element.</summary>
    [Parameter]
    public string? Id { get; set; }

    /// <summary>Space above the element.</summary>
    [Parameter]
    public TeamsSpacing? Spacing { get; set; }

    /// <summary>Draws a line above the element.</summary>
    [Parameter]
    public SwitchParameter Separator { get; set; }

    /// <summary>Height behavior.</summary>
    [Parameter]
    public TeamsElementHeight? Height { get; set; }

    /// <summary>Hides the element until an action shows it.</summary>
    [Parameter]
    public SwitchParameter Hidden { get; set; }

    /// <summary>Applies the shared options and writes the element.</summary>
    protected void WriteElement(TeamsAdaptiveCardElement element) {
        element.Id = Id;
        element.Spacing = Spacing;
        element.Separator = Separator;
        element.Height = Height;
        element.Hidden = Hidden;
        WriteObject(element);
    }
}
