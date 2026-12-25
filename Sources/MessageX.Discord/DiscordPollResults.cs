namespace MessageX.Discord;

/// <summary>State and votes of a Discord poll.</summary>
public sealed class DiscordPollResults {
    /// <summary>Question.</summary>
    public string Question { get; set; } = string.Empty;

    /// <summary>When the poll closes or closed.</summary>
    public DateTimeOffset? ExpiresAt { get; set; }

    /// <summary>Whether the poll is closed and the votes are final. Votes in an open poll can be slightly off.</summary>
    public bool IsFinal { get; set; }

    /// <summary>Answers with their votes.</summary>
    public IReadOnlyList<DiscordPollAnswerResult> Answers { get; set; } = Array.Empty<DiscordPollAnswerResult>();
}
