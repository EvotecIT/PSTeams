using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates an audio or video source for a media element.</summary>
/// <example><summary>Create a video source</summary><code>New-TeamsAdaptiveMediaSource 'video/mp4' 'https://example.com/demo.mp4'</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveMediaSource")]
[OutputType(typeof(TeamsAdaptiveMediaSource))]
public sealed class CmdletNewTeamsAdaptiveMediaSource : PSCmdlet {
    /// <summary>Media type, such as video/mp4.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string MimeType { get; set; } = string.Empty;

    /// <summary>HTTPS address of the file.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public Uri Url { get; set; } = null!;

    /// <inheritdoc />
    protected override void ProcessRecord() {
        WriteObject(new TeamsAdaptiveMediaSource { MimeType = MimeType, Url = Url });
    }
}
