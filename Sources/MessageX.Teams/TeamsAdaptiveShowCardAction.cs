namespace MessageX.Teams;

/// <summary>Opens another card below the buttons.</summary>
public sealed class TeamsAdaptiveShowCardAction : TeamsAdaptiveAction {
    /// <inheritdoc />
    public override string Type => "Action.ShowCard";

    /// <summary>Card to show.</summary>
    public TeamsAdaptiveCard Card { get; set; } = new();
}
