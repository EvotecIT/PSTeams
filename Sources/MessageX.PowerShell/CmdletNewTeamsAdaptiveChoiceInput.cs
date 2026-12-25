using System.Collections;
using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a list of choices for a card that a Teams bot sends.</summary>
/// <example><summary>Choose an environment</summary><code>New-TeamsAdaptiveChoiceInput 'environment' 'Test', 'Production' -Label 'Environment' -Selected 'Test'</code></example>
/// <example><summary>Use separate values</summary><code>New-TeamsAdaptiveChoiceInput 'server' ([ordered]@{ 'Web server' = 'WEB01'; 'Database' = 'SQL01' }) -Expanded -Multiple</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveChoiceInput")]
[OutputType(typeof(TeamsAdaptiveChoiceInput))]
public sealed class CmdletNewTeamsAdaptiveChoiceInput : TeamsAdaptiveInputCmdletBase {
    /// <summary>Choices as text, or a dictionary with the text and value of each choice.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public object[] Choices { get; set; } = Array.Empty<object>();

    /// <summary>Values selected at the start.</summary>
    [Parameter]
    public string[] Selected { get; set; } = Array.Empty<string>();

    /// <summary>Allows several choices. The bot receives their values separated by commas.</summary>
    [Parameter]
    public SwitchParameter Multiple { get; set; }

    /// <summary>Shows all choices instead of a menu.</summary>
    [Parameter]
    public SwitchParameter Expanded { get; set; }

    /// <summary>Hint shown while nothing is selected in the menu.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var input = new TeamsAdaptiveChoiceInput { Multiple = Multiple, Expanded = Expanded, Placeholder = Placeholder };
        foreach (var item in Choices) {
            var choice = item is PSObject value ? value.BaseObject : item;
            if (choice is IDictionary dictionary) {
                foreach (DictionaryEntry entry in dictionary) {
                    input.Choices.Add(new TeamsAdaptiveChoice(entry.Key.ToString()!, entry.Value?.ToString()));
                }
            } else {
                input.Choices.Add(new TeamsAdaptiveChoice(choice?.ToString() ?? string.Empty));
            }
        }
        input.SelectedValues.AddRange(Selected);
        WriteInput(input);
    }
}
