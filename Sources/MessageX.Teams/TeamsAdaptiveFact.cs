namespace MessageX.Teams;

/// <summary>A label and value in a fact set.</summary>
public sealed class TeamsAdaptiveFact {
    /// <summary>Label.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Value.</summary>
    public string Value { get; set; } = string.Empty;
}
