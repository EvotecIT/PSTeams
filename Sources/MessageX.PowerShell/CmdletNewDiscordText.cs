using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates Markdown text for a Discord layout.</summary>
/// <example><summary>Create a heading and text</summary><code>New-DiscordText '# Release 1.4', 'The deployment **finished**.'</code></example>
[Cmdlet(VerbsCommon.New, "DiscordText")]
[OutputType(typeof(DiscordTextDisplay))]
public sealed class CmdletNewDiscordText : PSCmdlet {
    /// <summary>Discord Markdown. Several strings become several lines.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    [AllowEmptyString]
    public string[] Content { get; set; } = Array.Empty<string>();

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteObject(new DiscordTextDisplay(string.Join("\n", Content)));
}
