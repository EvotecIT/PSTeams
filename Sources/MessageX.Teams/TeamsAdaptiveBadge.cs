namespace MessageX.Teams;

/// <summary>A short colored label, such as a status.</summary>
public sealed class TeamsAdaptiveBadge : TeamsAdaptiveCardElement {
    /// <inheritdoc />
    public override string Type => "Badge";

    /// <summary>Text. Required when there is no icon.</summary>
    public string? Text { get; set; }

    /// <summary>Name of a Fluent icon, such as Checkmark or "Calendar,filled".</summary>
    public string? Icon { get; set; }

    /// <summary>Color.</summary>
    public TeamsBadgeStyle? Style { get; set; }

    /// <summary>Size.</summary>
    public TeamsBadgeSize? Size { get; set; }

    /// <summary>Shape.</summary>
    public TeamsBadgeShape? Shape { get; set; }

    /// <summary>Uses a light tint instead of a filled background.</summary>
    public bool Tint { get; set; }

    /// <summary>Text shown when the pointer rests on the badge.</summary>
    public string? Tooltip { get; set; }
}
