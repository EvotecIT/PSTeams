namespace MessageX.Slack;

/// <summary>A Slack Block Kit image block.</summary>
public sealed class SlackImageBlock : SlackBlock {
    /// <inheritdoc />
    public override string Type => "image";

    /// <summary>Public HTTPS image address.</summary>
    public Uri ImageUrl { get; set; } = null!;

    /// <summary>Plain-text description of the image.</summary>
    public string AltText { get; set; } = string.Empty;
}
