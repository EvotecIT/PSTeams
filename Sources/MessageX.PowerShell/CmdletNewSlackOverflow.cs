using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a compact Slack "..." menu.</summary>
/// <example><summary>Add more actions next to a section</summary><code>New-SlackSection 'Build 42 failed' -Accessory (New-SlackOverflow 'build-menu' 'Retry', 'Ignore')</code></example>
[Cmdlet(VerbsCommon.New, "SlackOverflow")]
[OutputType(typeof(SlackOverflowElement))]
public sealed class CmdletNewSlackOverflow : SlackInteractiveElementCmdletBase {
    /// <summary>One to five options, as text or New-SlackOption objects.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    [ValidateCount(1, 5)]
    public SlackOption[] Options { get; set; } = Array.Empty<SlackOption>();

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var overflow = new SlackOverflowElement();
        overflow.Options.AddRange(Options);
        WriteElement(overflow);
    }
}
