namespace MessageX.Slack;

/// <summary>A person or app in a Slack workspace.</summary>
public sealed class SlackUser {
    /// <summary>User identifier, which also works as a conversation target for a direct message.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Workspace identifier.</summary>
    public string? WorkspaceId { get; set; }

    /// <summary>Name the person chose to show in Slack.</summary>
    public string? DisplayName { get; set; }

    /// <summary>Full name.</summary>
    public string? RealName { get; set; }

    /// <summary>Email address.</summary>
    public string? Email { get; set; }

    /// <summary>Time zone, such as Europe/Warsaw.</summary>
    public string? TimeZone { get; set; }

    /// <summary>Whether the account belongs to an app.</summary>
    public bool IsBot { get; set; }

    /// <summary>Whether the person is a guest in the workspace.</summary>
    public bool IsGuest { get; set; }

    /// <inheritdoc />
    public override string ToString() => Id;
}
