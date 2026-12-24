namespace MessageX.Teams;

/// <summary>One table cell.</summary>
public sealed class TeamsAdaptiveTableCell {
    /// <summary>Background style.</summary>
    public TeamsContainerStyle? Style { get; set; }

    /// <summary>Vertical alignment of the content.</summary>
    public TeamsVerticalAlignment? VerticalContentAlignment { get; set; }

    /// <summary>Content, from top to bottom.</summary>
    public List<TeamsAdaptiveCardElement> Items { get; } = new();
}
