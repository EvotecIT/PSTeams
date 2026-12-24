namespace MessageX.Teams;

/// <summary>
/// Message for a Teams Workflow. Set <see cref="AdaptiveCard"/> for full control, or <see cref="Title"/> and
/// <see cref="Text"/> for a simple message.
/// </summary>
public sealed class TeamsMessageRequest {
    /// <summary>Heading of a simple message.</summary>
    public string? Title { get; set; }

    /// <summary>Text of a simple message. Teams applies basic Markdown to it.</summary>
    public string? Text { get; set; }

    /// <summary>Short text for notifications. The title or text is used when it is not set.</summary>
    public string? Summary { get; set; }

    /// <summary>Adaptive Card to send.</summary>
    public TeamsAdaptiveCard? AdaptiveCard { get; set; }

    /// <summary>Summary that will be sent.</summary>
    public string EffectiveSummary => new[] { Summary, Title, Text }
        .FirstOrDefault(static value => !string.IsNullOrWhiteSpace(value)) ?? string.Empty;
}
