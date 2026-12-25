namespace MessageX.Discord;

/// <summary>A menu with the people, roles, or channels of the Discord server.</summary>
public sealed class DiscordEntitySelect : DiscordInteractiveComponent {
    /// <inheritdoc />
    public override int Type => (int)Kind;

    /// <summary>What people can choose from.</summary>
    public DiscordEntitySelectKind Kind { get; set; } = DiscordEntitySelectKind.User;

    /// <summary>Application-defined identifier.</summary>
    public string CustomId { get; set; } = string.Empty;

    /// <summary>Placeholder shown before selection.</summary>
    public string? Placeholder { get; set; }

    /// <summary>Minimum selections required.</summary>
    public int MinimumValues { get; set; } = 1;

    /// <summary>Maximum selections allowed.</summary>
    public int MaximumValues { get; set; } = 1;

    /// <summary>Whether the menu is disabled.</summary>
    public bool Disabled { get; set; }
}
