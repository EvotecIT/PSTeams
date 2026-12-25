namespace MessageX.Discord;

/// <summary>A poll in a Discord message. Discord does not allow changes after the poll is sent.</summary>
public sealed class DiscordPoll {
    /// <summary>Creates an empty poll.</summary>
    public DiscordPoll() {
    }

    /// <summary>Creates a poll with a question and answers.</summary>
    public DiscordPoll(string question, params string[] answers) {
        Question = question;
        foreach (var answer in answers) {
            Answers.Add(new DiscordPollAnswer(answer));
        }
    }

    /// <summary>Question, up to 300 characters.</summary>
    public string Question { get; set; } = string.Empty;

    /// <summary>One to ten answers.</summary>
    public IList<DiscordPollAnswer> Answers { get; } = new List<DiscordPollAnswer>();

    /// <summary>Hours until the poll closes, up to 768, which is 32 days.</summary>
    public int DurationHours { get; set; } = 24;

    /// <summary>Lets people choose more than one answer.</summary>
    public bool AllowMultiple { get; set; }
}
