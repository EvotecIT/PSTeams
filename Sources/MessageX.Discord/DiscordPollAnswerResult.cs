namespace MessageX.Discord;

/// <summary>Votes for one answer in a Discord poll.</summary>
public sealed class DiscordPollAnswerResult {
    /// <summary>Identifier of the answer inside the poll.</summary>
    public int Id { get; set; }

    /// <summary>Answer text.</summary>
    public string? Text { get; set; }

    /// <summary>Number of votes, or null when Discord did not return the results.</summary>
    public int? Votes { get; set; }
}
