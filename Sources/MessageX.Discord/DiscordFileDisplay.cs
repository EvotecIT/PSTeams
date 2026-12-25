namespace MessageX.Discord;

/// <summary>Shows a file that is sent with the message.</summary>
public sealed class DiscordFileDisplay : DiscordComponent {
    /// <summary>Creates an empty file display.</summary>
    public DiscordFileDisplay() {
    }

    /// <summary>Creates a file display.</summary>
    public DiscordFileDisplay(string fileName) {
        FileName = fileName;
    }

    /// <inheritdoc />
    public override int Type => 13;

    /// <summary>Name of a file in <see cref="DiscordMessageRequest.Attachments"/>.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Blurs the file until people select it.</summary>
    public bool Spoiler { get; set; }
}
