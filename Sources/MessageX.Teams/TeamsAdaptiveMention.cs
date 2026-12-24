namespace MessageX.Teams;

/// <summary>Notifies a person mentioned in the card text.</summary>
public sealed class TeamsAdaptiveMention {
    /// <summary>Text used in the card, including the at tags.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>User principal name or Microsoft Entra object identifier.</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>Display name.</summary>
    public string? Name { get; set; }
}
