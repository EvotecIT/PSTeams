namespace MessageX.Teams;

/// <summary>Creates the exact JSON that is sent to a Teams Workflow webhook.</summary>
public static class TeamsJsonSerializer {
    /// <summary>Validates and serializes a message without sending it.</summary>
    public static string Serialize(TeamsMessageRequest message) => TeamsMessageRenderer.Render(message);
}
