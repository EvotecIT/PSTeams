namespace MessageX.Teams;

/// <summary>Creates the exact JSON that is sent to Teams.</summary>
public static class TeamsJsonSerializer {
    /// <summary>Validates and serializes a message without sending it.</summary>
    public static string Serialize(TeamsMessageRequest message) => TeamsMessageRenderer.Render(message);

    /// <summary>Validates and serializes only the Adaptive Card, for example to answer a card action.</summary>
    public static string SerializeCard(TeamsAdaptiveCard card) => TeamsMessageRenderer.RenderCardJson(card);
}
