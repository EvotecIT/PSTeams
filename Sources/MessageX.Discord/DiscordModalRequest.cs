namespace MessageX.Discord;

/// <summary>A modal returned as the immediate response to a Discord interaction.</summary>
public sealed class DiscordModalRequest {
    /// <summary>Application-defined modal identifier.</summary>
    public string CustomId { get; set; } = string.Empty;

    /// <summary>User-visible modal title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>One to five text inputs, from top to bottom.</summary>
    public IList<DiscordTextInput> Inputs { get; } = new List<DiscordTextInput>();
}
