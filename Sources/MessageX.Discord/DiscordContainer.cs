namespace MessageX.Discord;

/// <summary>A framed box with an optional colored edge. It holds everything except another container.</summary>
public sealed class DiscordContainer : DiscordComponent {
    /// <inheritdoc />
    public override int Type => 17;

    /// <summary>Content, from top to bottom.</summary>
    public IList<DiscordComponent> Components { get; } = new List<DiscordComponent>();

    /// <summary>Color of the edge as a 24-bit RGB value.</summary>
    public int? AccentColor { get; set; }

    /// <summary>Blurs the box until people select it.</summary>
    public bool Spoiler { get; set; }
}
