using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates an option for a Slack menu, checkbox list, or radio button list. Plain strings also work as options.</summary>
/// <example><summary>Create an option with a description</summary><code>New-SlackOption 'Production' 'prod' -Description 'Needs approval'</code></example>
[Cmdlet(VerbsCommon.New, "SlackOption")]
[OutputType(typeof(SlackOption))]
public sealed class CmdletNewSlackOption : PSCmdlet {
    /// <summary>Visible text, up to 75 characters.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Text { get; set; } = string.Empty;

    /// <summary>Value sent to the application. The text by default.</summary>
    [Parameter(Position = 1)]
    public string? Value { get; set; }

    /// <summary>Optional second line, up to 75 characters.</summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary>HTTPS address to open. Only overflow menus support it.</summary>
    [Parameter]
    public Uri? Url { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() =>
        WriteObject(new SlackOption(Text, Value ?? Text) { Description = Description, Url = Url });
}
