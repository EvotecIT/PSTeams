namespace MessageX.Discord;

/// <summary>Text with a picture or a button next to it.</summary>
public sealed class DiscordSection : DiscordComponent {
    /// <inheritdoc />
    public override int Type => 9;

    /// <summary>One to three texts, from top to bottom.</summary>
    public IList<DiscordTextDisplay> Texts { get; } = new List<DiscordTextDisplay>();

    /// <summary>Picture on the right. Set either this or <see cref="Button"/>.</summary>
    public DiscordMediaItem? Thumbnail { get; set; }

    /// <summary>Button on the right. Set either this or <see cref="Thumbnail"/>.</summary>
    public DiscordButton? Button { get; set; }
}
