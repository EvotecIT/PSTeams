using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a button that opens another card below the buttons.</summary>
/// <example><summary>Open details</summary><code>New-TeamsAdaptiveShowCardAction 'Details' (New-TeamsAdaptiveCard { New-TeamsAdaptiveTextBlock 'More information' })</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveShowCardAction")]
[OutputType(typeof(TeamsAdaptiveShowCardAction))]
public sealed class CmdletNewTeamsAdaptiveShowCardAction : PSCmdlet {
    /// <summary>Button text.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Card to show.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public TeamsAdaptiveCard Card { get; set; } = null!;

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
        WriteObject(new TeamsAdaptiveShowCardAction { Title = Title, Id = Id, Style = Style, IconUrl = IconUrl, Card = Card });
    }
}
