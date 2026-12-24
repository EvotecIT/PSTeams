namespace MessageX.Teams;

/// <summary>Shows or hides card elements.</summary>
public sealed class TeamsAdaptiveToggleVisibilityAction : TeamsAdaptiveAction {
    /// <inheritdoc />
    public override string Type => "Action.ToggleVisibility";

    /// <summary>Identifiers of the elements to show or hide.</summary>
    public List<string> TargetElementIds { get; } = new();
}
