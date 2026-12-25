namespace MessageX.Slack;

/// <summary>A message that Slack sends later.</summary>
public sealed class SlackScheduledMessage {
    /// <summary>Identifier used to cancel the message.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Conversation that receives the message.</summary>
    public string ConversationId { get; set; } = string.Empty;

    /// <summary>When Slack sends the message.</summary>
    public DateTimeOffset SendAt { get; set; }

    /// <summary>When the message was scheduled. Slack reports it only for listed messages.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>Message text, when Slack returns it.</summary>
    public string? Text { get; set; }
}
