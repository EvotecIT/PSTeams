namespace MessageX.Teams;

/// <summary>
/// Sends the values of the card to the bot that posted it, for example to approve a request. The bot can answer
/// with a new card. Teams Workflow webhooks cannot receive the answer, so the card needs a <see cref="TeamsConnection"/>.
/// </summary>
public sealed class TeamsAdaptiveExecuteAction : TeamsAdaptiveAction {
    /// <inheritdoc />
    public override string Type => "Action.Execute";

    /// <summary>Name of the operation. The bot chooses the handler with it.</summary>
    public string Verb { get; set; } = string.Empty;

    /// <summary>Hidden values that the bot receives together with the inputs.</summary>
    public Dictionary<string, string> Data { get; } = new(StringComparer.Ordinal);

    /// <summary>Leaves the inputs out, so that required inputs do not block a button such as Cancel.</summary>
    public bool IgnoreInputs { get; set; }
}
