namespace MessageX.Discord;

/// <summary>What people can choose from in a Discord server menu. The numbers are Discord component types.</summary>
public enum DiscordEntitySelectKind {
    /// <summary>People.</summary>
    User = 5,
    /// <summary>Roles.</summary>
    Role = 6,
    /// <summary>People and roles.</summary>
    Mentionable = 7,
    /// <summary>Channels.</summary>
    Channel = 8
}
