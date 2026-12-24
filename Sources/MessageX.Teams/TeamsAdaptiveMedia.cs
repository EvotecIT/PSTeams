namespace MessageX.Teams;

/// <summary>Audio or video player.</summary>
public sealed class TeamsAdaptiveMedia : TeamsAdaptiveCardElement {
    /// <inheritdoc />
    public override string Type => "Media";

    /// <summary>HTTPS address of the image shown before playback.</summary>
    public Uri? PosterUrl { get; set; }

    /// <summary>Description for screen readers.</summary>
    public string? AltText { get; set; }

    /// <summary>Media files.</summary>
    public List<TeamsAdaptiveMediaSource> Sources { get; } = new();
}
