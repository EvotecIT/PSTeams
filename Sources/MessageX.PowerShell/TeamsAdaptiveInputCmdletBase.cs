using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Options shared by all commands that create an input field of an Adaptive Card.</summary>
public abstract class TeamsAdaptiveInputCmdletBase : PSCmdlet {
    /// <summary>Identifier under which the bot receives the value.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Id { get; set; } = string.Empty;

    /// <summary>Text above the field.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Requires a value.</summary>
    [Parameter]
    public SwitchParameter Required { get; set; }

    /// <summary>Text shown when the value is missing or not valid.</summary>
    [Parameter]
    public string? ErrorMessage { get; set; }

    /// <summary>Space above the field.</summary>
    [Parameter]
    public TeamsSpacing? Spacing { get; set; }

    /// <summary>Draws a line above the field.</summary>
    [Parameter]
    public SwitchParameter Separator { get; set; }

    /// <summary>Hides the field until an action shows it.</summary>
    [Parameter]
    public SwitchParameter Hidden { get; set; }

    /// <summary>Applies the shared options and writes the field.</summary>
    protected void WriteInput(TeamsAdaptiveInput input) {
        input.Id = Id;
        input.Label = Label;
        input.Required = Required;
        input.ErrorMessage = ErrorMessage;
        input.Spacing = Spacing;
        input.Separator = Separator;
        input.Hidden = Hidden;
        WriteObject(input);
    }
}
