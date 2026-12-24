using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Mentions a person in the card text.</summary>
/// <example><summary>Mention a person</summary><code>New-TeamsAdaptiveCard -Body { New-TeamsAdaptiveTextBlock 'Please check, &lt;at&gt;Anna&lt;/at&gt;' } -Mentions (New-TeamsAdaptiveMention 'Anna' 'anna@example.com')</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveMention")]
[OutputType(typeof(TeamsAdaptiveMention))]
public sealed class CmdletNewTeamsAdaptiveMention : PSCmdlet {
    /// <summary>Name used between the at tags in the card text.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Text { get; set; } = string.Empty;

    /// <summary>User principal name or Microsoft Entra object identifier.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string UserId { get; set; } = string.Empty;

    /// <summary>Display name. The text is used when it is not set.</summary>
    [Parameter(Position = 2)]
    public string? Name { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var text = Text.IndexOf("<at>", StringComparison.OrdinalIgnoreCase) >= 0 ? Text : $"<at>{Text}</at>";
        WriteObject(new TeamsAdaptiveMention { Text = text, UserId = UserId, Name = Name ?? Text });
    }
}
