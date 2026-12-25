using System.Collections;
using System.Globalization;
using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a button that sends the values of the card to the bot that posted it.</summary>
/// <remarks>The application that hosts the bot must handle the answer. Teams Workflow webhooks cannot receive it.</remarks>
/// <example><summary>Ask for a restart</summary><code>New-TeamsAdaptiveExecuteAction 'Restart' 'restart-server' -Data @{ Server = 'WEB01' } -Style Destructive</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveExecuteAction")]
[OutputType(typeof(TeamsAdaptiveExecuteAction))]
public sealed class CmdletNewTeamsAdaptiveExecuteAction : PSCmdlet {
    /// <summary>Button text.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Name of the operation. The bot chooses the handler with it.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string Verb { get; set; } = string.Empty;

    /// <summary>Hidden values that the bot receives together with the inputs.</summary>
    [Parameter]
    public IDictionary? Data { get; set; }

    /// <summary>Leaves the inputs out, so that required inputs do not block the button.</summary>
    [Parameter]
    public SwitchParameter IgnoreInputs { get; set; }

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
        var action = new TeamsAdaptiveExecuteAction {
            Title = Title, Verb = Verb, IgnoreInputs = IgnoreInputs, Id = Id, Style = Style, IconUrl = IconUrl
        };
        if (Data is not null) {
            foreach (DictionaryEntry entry in Data) {
                action.Data[entry.Key.ToString()!] = Convert.ToString(
                    entry.Value is PSObject value ? value.BaseObject : entry.Value, CultureInfo.InvariantCulture) ?? string.Empty;
            }
        }
        WriteObject(action);
    }
}
