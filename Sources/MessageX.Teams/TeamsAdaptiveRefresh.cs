namespace MessageX.Teams;

/// <summary>Lets Teams ask the bot for a current version of the card when a person looks at it.</summary>
public sealed class TeamsAdaptiveRefresh {
    /// <summary>Creates a refresh that runs the action.</summary>
    public TeamsAdaptiveRefresh(TeamsAdaptiveExecuteAction action) {
        Action = action ?? throw new ArgumentNullException(nameof(action));
    }

    /// <summary>Action that Teams sends to the bot.</summary>
    public TeamsAdaptiveExecuteAction Action { get; }

    /// <summary>
    /// Teams identifiers of up to 60 people whose card is refreshed automatically. When the list is empty,
    /// Teams decides, which works in conversations with up to 60 members.
    /// </summary>
    public List<string> UserIds { get; } = new();
}
