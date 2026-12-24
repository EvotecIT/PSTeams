using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates Discord embed image or thumbnail media.</summary>
/// <example>
/// <summary>Add an image to an embed</summary>
/// <code>New-DiscordEmbed 'Failures per day' -Image (New-DiscordImage 'https://example.com/chart.png')</code>
/// </example>
[Cmdlet(VerbsCommon.New, "DiscordImage")]
[OutputType(typeof(DiscordEmbedMedia))]
public sealed class CmdletNewDiscordImage : PSCmdlet {
    /// <summary>HTTPS or attachment media URI.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public Uri Url { get; set; } = null!;

    /// <inheritdoc />
    protected override void ProcessRecord() {
        WriteObject(new DiscordEmbedMedia { Url = Url });
    }
}
