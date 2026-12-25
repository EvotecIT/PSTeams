using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a Slack select menu with fixed options, people, conversations, or channels.</summary>
/// <example><summary>Choose an environment</summary><code>New-SlackSelect 'environment' -Options 'Test', 'Production' -Placeholder 'Choose an environment'</code></example>
/// <example><summary>Choose reviewers</summary><code>New-SlackSelect 'reviewers' -Source Users -Multiple -MaximumSelected 3</code></example>
[Cmdlet(VerbsCommon.New, "SlackSelect", DefaultParameterSetName = "Options")]
[OutputType(typeof(SlackSelectElement))]
public sealed class CmdletNewSlackSelect : SlackInteractiveElementCmdletBase {
    /// <summary>Up to 100 options, as text or New-SlackOption objects.</summary>
    [Parameter(Mandatory = true, Position = 1, ParameterSetName = "Options")]
    [ValidateCount(1, 100)]
    public SlackOption[] Options { get; set; } = Array.Empty<SlackOption>();

    /// <summary>Lists people, conversations, or channels instead of options.</summary>
    [Parameter(Mandatory = true, ParameterSetName = "Source")]
    [ValidateSet("Users", "Conversations", "Channels")]
    public SlackSelectSource Source { get; set; }

    /// <summary>Text shown before a choice is made.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>Lets people choose more than one item.</summary>
    [Parameter]
    public SwitchParameter Multiple { get; set; }

    /// <summary>Most items people can choose. Requires -Multiple.</summary>
    [Parameter]
    [ValidateRange(1, 100)]
    public int? MaximumSelected { get; set; }

    /// <summary>Values already chosen: option values, or Slack user, conversation, or channel identifiers.</summary>
    [Parameter]
    public string[] InitialValues { get; set; } = Array.Empty<string>();

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var select = new SlackSelectElement {
            Source = Source, Placeholder = Placeholder, Multiple = Multiple, MaximumSelected = MaximumSelected
        };
        select.Options.AddRange(Options);
        select.InitialValues.AddRange(InitialValues);
        WriteElement(select);
    }
}
