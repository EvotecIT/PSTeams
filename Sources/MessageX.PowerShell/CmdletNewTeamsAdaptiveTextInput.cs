using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a text field for a card that a Teams bot sends.</summary>
/// <example><summary>Ask for a reason</summary><code>New-TeamsAdaptiveTextInput 'reason' -Label 'Reason' -Multiline -Required -ErrorMessage 'Please give a reason.'</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveTextInput")]
[OutputType(typeof(TeamsAdaptiveTextInput))]
public sealed class CmdletNewTeamsAdaptiveTextInput : TeamsAdaptiveInputCmdletBase {
    /// <summary>Initial text.</summary>
    [Parameter]
    public string? Value { get; set; }

    /// <summary>Hint shown while the field is empty.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>Allows several lines.</summary>
    [Parameter]
    public SwitchParameter Multiline { get; set; }

    /// <summary>Largest number of characters.</summary>
    [Parameter]
    [ValidateRange(1, int.MaxValue)]
    public int? MaximumLength { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteInput(new TeamsAdaptiveTextInput {
        Value = Value, Placeholder = Placeholder, Multiline = Multiline, MaximumLength = MaximumLength
    });
}
