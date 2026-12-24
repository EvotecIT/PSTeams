namespace MessageX.Teams;

/// <summary>Background image of a card or container.</summary>
public sealed class TeamsAdaptiveBackgroundImage {
    /// <summary>Absolute HTTPS address.</summary>
    public Uri? Url { get; set; }

    /// <summary>How the image fills the area.</summary>
    public TeamsImageFillMode? FillMode { get; set; }

    /// <summary>Horizontal alignment.</summary>
    public TeamsHorizontalAlignment? HorizontalAlignment { get; set; }

    /// <summary>Vertical alignment.</summary>
    public TeamsVerticalAlignment? VerticalAlignment { get; set; }
}
