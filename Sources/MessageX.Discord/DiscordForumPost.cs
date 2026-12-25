namespace MessageX.Discord;

/// <summary>Turns a message into a new post in a forum or media channel.</summary>
public sealed class DiscordForumPost {
    /// <summary>Creates an empty post.</summary>
    public DiscordForumPost() {
    }

    /// <summary>Creates a post with a title.</summary>
    public DiscordForumPost(string title) {
        Title = title;
    }

    /// <summary>Title, up to 100 characters.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Identifiers of up to five tags from the channel.</summary>
    public IList<string> TagIds { get; } = new List<string>();

    /// <summary>Minutes without activity after which Discord hides the post: 60, 1440, 4320, or 10080. Bots only.</summary>
    public int? AutoArchiveMinutes { get; set; }
}
