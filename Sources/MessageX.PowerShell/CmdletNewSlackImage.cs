using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a Slack Block Kit image.</summary>
/// <example><summary>Create an image block</summary><code>New-SlackImage 'https://example.com/chart.png' -AltText 'Failures per day'</code></example>
[Cmdlet(VerbsCommon.New, "SlackImage")]
[OutputType(typeof(SlackImageBlock))]
public sealed class CmdletNewSlackImage : PSCmdlet {
    /// <summary>HTTPS address of the image.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public Uri Url { get; set; } = null!;

    /// <summary>Description for screen readers.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string AltText { get; set; } = string.Empty;

    /// <summary>Optional unique block identifier.</summary>
    [Parameter]
    public string? BlockId { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() =>
        WriteObject(new SlackImageBlock { ImageUrl = Url, AltText = AltText, BlockId = BlockId });
}
