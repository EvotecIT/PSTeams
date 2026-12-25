namespace MessageX.Discord;

/// <summary>An answer in a Discord poll.</summary>
public sealed class DiscordPollAnswer {
    /// <summary>Creates an empty answer.</summary>
    public DiscordPollAnswer() {
    }

    /// <summary>Creates an answer.</summary>
    public DiscordPollAnswer(string text) {
        Text = text;
    }

    /// <summary>Text, up to 55 characters.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Unicode emoji, or a custom emoji in name:id form.</summary>
    public string? Emoji { get; set; }
}
