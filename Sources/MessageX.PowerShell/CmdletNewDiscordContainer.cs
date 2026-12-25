using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a framed box with a colored edge for a Discord layout.</summary>
/// <example><summary>Create a release layout</summary><code>New-DiscordMessage -Components (New-DiscordContainer -Color 0x2E8540 { '# Release 1.4'; New-DiscordSeparator; 'The deployment **finished**.' })</code></example>
[Cmdlet(VerbsCommon.New, "DiscordContainer")]
[OutputType(typeof(DiscordContainer))]
public sealed class CmdletNewDiscordContainer : PSCmdlet {
    /// <summary>Commands that create the content. Plain strings become text.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public ScriptBlock Content { get; set; } = null!;

    /// <summary>Color of the edge as a 24-bit RGB value.</summary>
    [Parameter]
    [ValidateRange(0, 0xFFFFFF)]
    public int? Color { get; set; }

    /// <summary>Blurs the box until people select it.</summary>
    [Parameter]
    public SwitchParameter Spoiler { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var container = new DiscordContainer { AccentColor = Color, Spoiler = Spoiler };
        foreach (var output in Content.Invoke()) {
            container.Components.Add(output?.BaseObject switch {
                DiscordComponent component => component,
                string text => new DiscordTextDisplay(text),
                _ => throw new ArgumentException("A Discord container accepts text and Discord components.")
            });
        }
        WriteObject(container);
    }
}
