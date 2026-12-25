using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates Slack radio buttons, or checkboxes with -Multiple.</summary>
/// <example><summary>Create checkboxes</summary><code>New-SlackChoices 'checks' 'Tests passed', 'Backup taken' -Multiple</code></example>
[Cmdlet(VerbsCommon.New, "SlackChoices")]
[OutputType(typeof(SlackChoicesElement))]
public sealed class CmdletNewSlackChoices : SlackInteractiveElementCmdletBase {
    /// <summary>One to ten options, as text or New-SlackOption objects.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    [ValidateCount(1, 10)]
    public SlackOption[] Options { get; set; } = Array.Empty<SlackOption>();

    /// <summary>Creates checkboxes, so people can choose several options.</summary>
    [Parameter]
    public SwitchParameter Multiple { get; set; }

    /// <summary>Values of the options that are already chosen.</summary>
    [Parameter]
    public string[] InitialValues { get; set; } = Array.Empty<string>();

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var choices = new SlackChoicesElement { Multiple = Multiple };
        choices.Options.AddRange(Options);
        choices.InitialValues.AddRange(InitialValues);
        WriteElement(choices);
    }
}
