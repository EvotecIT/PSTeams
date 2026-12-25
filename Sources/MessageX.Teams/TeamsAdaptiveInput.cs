namespace MessageX.Teams;

/// <summary>
/// Base for fields that people fill in. A <see cref="TeamsAdaptiveExecuteAction"/> sends the values under
/// the identifier of each field, so the identifier is required.
/// </summary>
public abstract class TeamsAdaptiveInput : TeamsAdaptiveCardElement {
    private protected TeamsAdaptiveInput() {
    }

    /// <summary>Text above the field.</summary>
    public string? Label { get; set; }

    /// <summary>Whether a value is needed.</summary>
    public bool Required { get; set; }

    /// <summary>Text shown when the value is missing or not valid.</summary>
    public string? ErrorMessage { get; set; }
}
