namespace MessageX.Teams;

/// <summary>Audio or video file for a media element.</summary>
public sealed class TeamsAdaptiveMediaSource {
    /// <summary>Media type, such as video/mp4.</summary>
    public string MimeType { get; set; } = string.Empty;

    /// <summary>Absolute HTTPS address.</summary>
    public Uri? Url { get; set; }
}
