using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a Slack picker for a date, a time, or both.</summary>
/// <example><summary>Ask for a maintenance date</summary><code>New-SlackDatePicker 'maintenance' -InitialValue (Get-Date).AddDays(7)</code></example>
[Cmdlet(VerbsCommon.New, "SlackDatePicker")]
[OutputType(typeof(SlackDatePickerElement))]
public sealed class CmdletNewSlackDatePicker : SlackInteractiveElementCmdletBase {
    /// <summary>What to ask for. A picker for both a date and a time cannot stand next to a section.</summary>
    [Parameter]
    public SlackDatePickerKind Kind { get; set; }

    /// <summary>Date or time already chosen.</summary>
    [Parameter]
    public DateTimeOffset? InitialValue { get; set; }

    /// <summary>Text shown before a choice is made.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteElement(new SlackDatePickerElement {
        Kind = Kind, InitialValue = InitialValue, Placeholder = Placeholder
    });
}
