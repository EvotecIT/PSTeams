using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates an audio or video player.</summary>
/// <example><summary>Add a video</summary><code>New-TeamsAdaptiveMedia -Sources { New-TeamsAdaptiveMediaSource 'video/mp4' 'https://example.com/demo.mp4' } -AltText 'Demo'</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveMedia")]
[OutputType(typeof(TeamsAdaptiveMedia))]
public sealed class CmdletNewTeamsAdaptiveMedia : TeamsAdaptiveElementCmdletBase {
    /// <summary>Commands that create the media sources.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public ScriptBlock Sources { get; set; } = null!;

    /// <summary>HTTPS address of the image shown before playback.</summary>
    [Parameter]
    public Uri? PosterUrl { get; set; }

    /// <summary>Description for screen readers.</summary>
    [Parameter]
    public string? AltText { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var media = new TeamsAdaptiveMedia { PosterUrl = PosterUrl, AltText = AltText };
        media.Sources.AddRange(TeamsAdaptiveScriptBlock.Evaluate<TeamsAdaptiveMediaSource>(Sources));
        WriteElement(media);
    }
}
