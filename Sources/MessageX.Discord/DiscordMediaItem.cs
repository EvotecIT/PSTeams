namespace MessageX.Discord;

/// <summary>A picture or video in a Discord layout.</summary>
public sealed class DiscordMediaItem {
    /// <summary>Creates an empty item.</summary>
    public DiscordMediaItem() {
    }

    /// <summary>Creates an item from an HTTPS address or attachment://file-name.</summary>
    public DiscordMediaItem(string url) {
        Url = new Uri(url, UriKind.Absolute);
    }

    /// <summary>HTTPS address, or attachment://file-name for a file sent with the message.</summary>
    public Uri? Url { get; set; }

    /// <summary>Alternative text, up to 1024 characters.</summary>
    public string? Description { get; set; }

    /// <summary>Blurs the item until people select it.</summary>
    public bool Spoiler { get; set; }
}
