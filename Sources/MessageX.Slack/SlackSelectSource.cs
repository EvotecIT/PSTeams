namespace MessageX.Slack;

/// <summary>What people can choose from in a Slack select menu.</summary>
public enum SlackSelectSource {
    /// <summary>Options listed in the message.</summary>
    Options,
    /// <summary>People in the workspace.</summary>
    Users,
    /// <summary>Channels, direct messages, and group conversations.</summary>
    Conversations,
    /// <summary>Public channels.</summary>
    Channels
}
