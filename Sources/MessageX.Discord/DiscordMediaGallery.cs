namespace MessageX.Discord;

/// <summary>One to ten pictures or videos in a grid.</summary>
public sealed class DiscordMediaGallery : DiscordComponent {
    /// <inheritdoc />
    public override int Type => 12;

    /// <summary>Pictures and videos, in display order.</summary>
    public IList<DiscordMediaItem> Items { get; } = new List<DiscordMediaItem>();
}
