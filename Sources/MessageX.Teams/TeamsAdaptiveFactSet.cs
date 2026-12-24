namespace MessageX.Teams;

/// <summary>Shows labels and values in two columns.</summary>
public sealed class TeamsAdaptiveFactSet : TeamsAdaptiveCardElement {
    /// <inheritdoc />
    public override string Type => "FactSet";

    /// <summary>Facts, from top to bottom.</summary>
    public List<TeamsAdaptiveFact> Facts { get; } = new();
}
