using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a line or space between parts of a Discord layout.</summary>
/// <example><summary>Add a larger space without a line</summary><code>New-DiscordSeparator -Large -HideLine</code></example>
[Cmdlet(VerbsCommon.New, "DiscordSeparator")]
[OutputType(typeof(DiscordSeparator))]
public sealed class CmdletNewDiscordSeparator : PSCmdlet {
    /// <summary>Hides the line and leaves only the space.</summary>
    [Parameter]
    public SwitchParameter HideLine { get; set; }

    /// <summary>Uses a larger space.</summary>
    [Parameter]
    public SwitchParameter Large { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteObject(new DiscordSeparator { HideLine = HideLine, Large = Large });
}
