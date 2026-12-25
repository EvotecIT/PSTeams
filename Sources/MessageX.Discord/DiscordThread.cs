namespace MessageX.Discord;

/// <summary>A new Discord thread.</summary>
public sealed class DiscordThread {
    /// <summary>Creates a thread without a name.</summary>
    public DiscordThread() {
    }

    /// <summary>Creates a thread with a name.</summary>
    public DiscordThread(string name) {
        Name = name;
    }

    /// <summary>Name, up to 100 characters.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Minutes without activity after which Discord hides the thread: 60, 1440, 4320, or 10080.</summary>
    public int? AutoArchiveMinutes { get; set; }

    /// <summary>Only invited people see the thread. A thread that starts from a message is always public.</summary>
    public bool IsPrivate { get; set; }
}
