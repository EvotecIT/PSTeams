namespace MessageX.Discord;

/// <summary>Changes to a Discord thread. Properties without a value stay as they are.</summary>
public sealed class DiscordThreadUpdate {
    /// <summary>New name, up to 100 characters.</summary>
    public string? Name { get; set; }

    /// <summary>Closes the thread, or opens it again.</summary>
    public bool? Archived { get; set; }

    /// <summary>Lets only moderators open the thread again, or removes that limit.</summary>
    public bool? Locked { get; set; }

    /// <summary>Minutes without activity after which Discord hides the thread: 60, 1440, 4320, or 10080.</summary>
    public int? AutoArchiveMinutes { get; set; }
}
