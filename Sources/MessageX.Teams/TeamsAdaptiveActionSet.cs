namespace MessageX.Teams;

/// <summary>A row of buttons inside the card body.</summary>
public sealed class TeamsAdaptiveActionSet : TeamsAdaptiveCardElement {
    /// <inheritdoc />
    public override string Type => "ActionSet";

    /// <summary>Buttons.</summary>
    public List<TeamsAdaptiveAction> Actions { get; } = new();
}
