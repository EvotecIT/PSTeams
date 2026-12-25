using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates text with a picture or a button next to it, for a Discord layout.</summary>
/// <example><summary>Put a button next to text</summary><code>New-DiscordSection 'Build **42** failed.' -Button (New-DiscordButton 'Open build' -Url 'https://example.com/build/42')</code></example>
[Cmdlet(VerbsCommon.New, "DiscordSection", DefaultParameterSetName = "Button")]
[OutputType(typeof(DiscordSection))]
public sealed class CmdletNewDiscordSection : PSCmdlet {
    /// <summary>One to three texts in Discord Markdown.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    [ValidateCount(1, 3)]
    public string[] Texts { get; set; } = Array.Empty<string>();

    /// <summary>Button on the right.</summary>
    [Parameter(Mandatory = true, ParameterSetName = "Button")]
    public DiscordButton Button { get; set; } = null!;

    /// <summary>Address of the picture on the right, or a dictionary with Url and Description.</summary>
    [Parameter(Mandatory = true, ParameterSetName = "Thumbnail")]
    public DiscordMediaItem Thumbnail { get; set; } = null!;

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var section = new DiscordSection { Button = Button, Thumbnail = Thumbnail };
        foreach (var text in Texts) {
            section.Texts.Add(new DiscordTextDisplay(text));
        }
        WriteObject(section);
    }
}
