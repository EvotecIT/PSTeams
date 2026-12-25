namespace MessageX.Teams;

/// <summary>How a message reaches Teams.</summary>
public enum TeamsDeliveryMethod {
    /// <summary>A Teams Workflow that starts when a webhook request is received.</summary>
    WorkflowWebhook,
    /// <summary>A Teams bot that is installed for the person, chat, or team.</summary>
    Bot
}
