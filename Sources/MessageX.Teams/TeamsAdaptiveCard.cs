namespace MessageX.Teams;

/// <summary>A Microsoft Teams Adaptive Card.</summary>
public sealed class TeamsAdaptiveCard {
    /// <summary>Adaptive Cards schema version. When not set, the lowest version that supports the content is used.</summary>
    public string? Version { get; set; }

    /// <summary>Text for clients that cannot show the card.</summary>
    public string? FallbackText { get; set; }

    /// <summary>Minimum height in pixels.</summary>
    public int? MinimumHeight { get; set; }

    /// <summary>Text for screen readers and speech.</summary>
    public string? Speak { get; set; }

    /// <summary>Two-letter language used for dates and times.</summary>
    public string? Language { get; set; }

    /// <summary>Vertical alignment of the content.</summary>
    public TeamsVerticalAlignment? VerticalContentAlignment { get; set; }

    /// <summary>Background image.</summary>
    public TeamsAdaptiveBackgroundImage? BackgroundImage { get; set; }

    /// <summary>Action that runs when the area is selected. A show-card action is not allowed here.</summary>
    public TeamsAdaptiveAction? SelectAction { get; set; }

    /// <summary>Lets people open images in full size.</summary>
    public bool AllowImageExpand { get; set; }

    /// <summary>Uses the full width of the conversation.</summary>
    public bool FullWidth { get; set; }

    /// <summary>Content, from top to bottom.</summary>
    public List<TeamsAdaptiveCardElement> Body { get; } = new();

    /// <summary>Buttons at the bottom of the card.</summary>
    public List<TeamsAdaptiveAction> Actions { get; } = new();

    /// <summary>Lets Teams ask the bot for a current version of the card.</summary>
    public TeamsAdaptiveRefresh? Refresh { get; set; }

    /// <summary>People mentioned in the text.</summary>
    public List<TeamsAdaptiveMention> Mentions { get; } = new();
}
