namespace MessageX.Discord;

/// <summary>Space between parts of a layout, with or without a line.</summary>
public sealed class DiscordSeparator : DiscordComponent {
    /// <inheritdoc />
    public override int Type => 14;

    /// <summary>Hides the line and leaves only the space.</summary>
    public bool HideLine { get; set; }

    /// <summary>Uses a larger space.</summary>
    public bool Large { get; set; }
}
