using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates Discord embed footer metadata.</summary>
/// <example>
/// <summary>Add a footer to an embed</summary>
/// <code>New-DiscordEmbed 'Release 1.4' -Footer (New-DiscordFooter 'Release pipeline')</code>
/// </example>
[Cmdlet(VerbsCommon.New, "DiscordFooter")]
[OutputType(typeof(DiscordEmbedFooter))]
public sealed class CmdletNewDiscordFooter : PSCmdlet {
    /// <summary>Footer text.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Text { get; set; } = string.Empty;

    /// <summary>Optional footer icon.</summary>
    [Parameter(Mandatory = false)]
    public Uri? IconUrl { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        WriteObject(new DiscordEmbedFooter { Text = Text, IconUrl = IconUrl });
    }
}
