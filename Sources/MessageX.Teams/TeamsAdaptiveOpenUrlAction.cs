namespace MessageX.Teams;

/// <summary>Opens a web page.</summary>
public sealed class TeamsAdaptiveOpenUrlAction : TeamsAdaptiveAction {
    /// <inheritdoc />
    public override string Type => "Action.OpenUrl";

    /// <summary>Absolute HTTPS address.</summary>
    public Uri? Url { get; set; }
}
