using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a Slack Block Kit divider.</summary>
/// <example>
/// <summary>Separate two sections</summary>
/// <code>New-SlackMessage 'Build finished' -Blocks @(New-SlackHeader 'Release 1.4'; New-SlackDivider; New-SlackSection 'The deployment *finished*.')</code>
/// </example>
[Cmdlet(VerbsCommon.New, "SlackDivider")]
[OutputType(typeof(SlackDividerBlock))]
public sealed class CmdletNewSlackDivider : PSCmdlet {
    /// <summary>Optional unique Slack block identifier.</summary>
    [Parameter(Mandatory = false)]
    public string? BlockId { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        WriteObject(new SlackDividerBlock { BlockId = BlockId });
    }
}
