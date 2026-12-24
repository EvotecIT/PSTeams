using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a button that opens a web page.</summary>
/// <example><summary>Create a link button</summary><code>New-TeamsAdaptiveOpenUrlAction 'Open report' 'https://example.com/report'</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveOpenUrlAction")]
[OutputType(typeof(TeamsAdaptiveOpenUrlAction))]
public sealed class CmdletNewTeamsAdaptiveOpenUrlAction : PSCmdlet {
    /// <summary>Button text.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Title { get; set; } = string.Empty;

    /// <summary>HTTPS address.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public Uri Url { get; set; } = null!;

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
        WriteObject(new TeamsAdaptiveOpenUrlAction { Title = Title, Id = Id, Style = Style, IconUrl = IconUrl, Url = Url });
    }
}
