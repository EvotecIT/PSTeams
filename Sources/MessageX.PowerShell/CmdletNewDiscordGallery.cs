using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a grid of pictures or videos for a Discord layout.</summary>
/// <example><summary>Show two pictures</summary><code>New-DiscordGallery 'https://example.com/cpu.png', @{ Url = 'https://example.com/disk.png'; Description = 'Disk usage' }</code></example>
[Cmdlet(VerbsCommon.New, "DiscordGallery")]
[OutputType(typeof(DiscordMediaGallery))]
public sealed class CmdletNewDiscordGallery : PSCmdlet {
    /// <summary>One to ten HTTPS or attachment:// addresses, or dictionaries with Url, Description, and Spoiler.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    [ValidateCount(1, 10)]
    public DiscordMediaItem[] Items { get; set; } = Array.Empty<DiscordMediaItem>();

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var gallery = new DiscordMediaGallery();
        foreach (var item in Items) {
            gallery.Items.Add(item);
        }
        WriteObject(gallery);
    }
}
