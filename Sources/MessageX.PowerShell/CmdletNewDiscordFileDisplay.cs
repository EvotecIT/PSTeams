using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Shows a file of the message in a Discord layout. Files in a layout need a bot.</summary>
/// <example><summary>Show an attached log</summary><code>New-DiscordMessage -Attachments (New-DiscordAttachment .\build.log) -Components (New-DiscordFileDisplay 'build.log')</code></example>
[Cmdlet(VerbsCommon.New, "DiscordFileDisplay")]
[OutputType(typeof(DiscordFileDisplay))]
public sealed class CmdletNewDiscordFileDisplay : PSCmdlet {
    /// <summary>Name of an attached file.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string FileName { get; set; } = string.Empty;

    /// <summary>Blurs the file until people select it.</summary>
    [Parameter]
    public SwitchParameter Spoiler { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteObject(new DiscordFileDisplay(FileName) { Spoiler = Spoiler });
}
