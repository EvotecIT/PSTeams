namespace MessageX.Teams;

/// <summary>An image from the web or from a local file.</summary>
public sealed class TeamsAdaptiveImage : TeamsAdaptiveCardElement {
    /// <inheritdoc />
    public override string Type => "Image";

    /// <summary>Absolute HTTPS address. Not used when the image comes from a file.</summary>
    public Uri? Url { get; set; }

    /// <summary>Description for screen readers.</summary>
    public string? AltText { get; set; }

    /// <summary>Image size.</summary>
    public TeamsImageSize? Size { get; set; }

    /// <summary>Image shape.</summary>
    public TeamsImageStyle? Style { get; set; }

    /// <summary>Horizontal alignment.</summary>
    public TeamsHorizontalAlignment? HorizontalAlignment { get; set; }

    /// <summary>Exact width in pixels.</summary>
    public int? Width { get; set; }

    /// <summary>Exact height in pixels.</summary>
    public int? PixelHeight { get; set; }

    /// <summary>Background for a transparent image, such as #FF0000.</summary>
    public string? BackgroundColor { get; set; }

    /// <summary>Action that runs when the area is selected. A show-card action is not allowed here.</summary>
    public TeamsAdaptiveAction? SelectAction { get; set; }

    internal string? InlineData { get; private set; }

    /// <summary>Embeds a small PNG or JPEG file in the card. A Teams message is limited to about 28 KB.</summary>
    public static TeamsAdaptiveImage FromFile(string path) {
        if (string.IsNullOrWhiteSpace(path)) {
            throw new ArgumentException("Image path must not be empty.", nameof(path));
        }
        var bytes = File.ReadAllBytes(path);
        var mediaType = StartsWith(bytes, 0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a)
            ? "image/png"
            : StartsWith(bytes, 0xff, 0xd8, 0xff)
                ? "image/jpeg"
                : throw new ArgumentException("Inline images must contain PNG or JPEG data.", nameof(path));
        return new TeamsAdaptiveImage { InlineData = $"data:{mediaType};base64,{Convert.ToBase64String(bytes)}" };
    }

    private static bool StartsWith(byte[] bytes, params byte[] prefix) => bytes.Take(prefix.Length).SequenceEqual(prefix);
}
