namespace MessageX.Teams;

/// <summary>Shows several images as a gallery.</summary>
public sealed class TeamsAdaptiveImageSet : TeamsAdaptiveCardElement {
    /// <inheritdoc />
    public override string Type => "ImageSet";

    /// <summary>Size of every image.</summary>
    public TeamsImageSize? ImageSize { get; set; }

    /// <summary>Images.</summary>
    public List<TeamsAdaptiveImage> Images { get; } = new();
}
