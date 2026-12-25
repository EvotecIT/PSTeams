namespace MessageX.Teams;

/// <summary>
/// Where a Teams message goes: a Workflow webhook, or a channel, chat, or person that a bot can reach.
/// The webhook address stays out of text output.
/// </summary>
public sealed class TeamsMessageTarget : IProviderCapabilities {
    private const string ChannelLinkPath = "/l/channel/";
    private const int MaximumIdentifierLength = 512;

    internal TeamsMessageTarget() {
    }

    /// <summary>How the message is delivered.</summary>
    public TeamsDeliveryMethod DeliveryMethod { get; internal set; }

    internal Uri? TargetUri { get; set; }

    /// <summary>Name shown in results and errors.</summary>
    public string? DisplayName { get; internal set; }

    /// <summary>Kind of conversation the Workflow posts to. It is informational and does not change delivery.</summary>
    public TeamsWorkflowDestinationKind WorkflowDestination { get; internal set; }

    /// <summary>Teams identifier of the channel or chat, when a bot delivers to one.</summary>
    public string? ConversationId { get; internal set; }

    /// <summary>Identifier of the person, when a bot delivers to one.</summary>
    public string? UserId { get; internal set; }

    /// <summary>Shape of the conversation, when a bot delivers the message.</summary>
    public MessageConversationKind ConversationKind { get; internal set; }

    /// <summary>What can be done with messages sent to this target.</summary>
    public MessageCapabilities Capabilities => DeliveryMethod switch {
        TeamsDeliveryMethod.WorkflowWebhook => MessageCapabilities.Send,
        TeamsDeliveryMethod.Bot => MessageCapabilities.Send | MessageCapabilities.Reply |
            MessageCapabilities.Update | MessageCapabilities.Delete,
        _ => MessageCapabilities.None
    };

    /// <summary>Creates a target for the HTTPS address of a Teams Workflow webhook.</summary>
    public static TeamsMessageTarget ForWorkflowWebhook(
        Uri uri,
        string? displayName = null,
        TeamsWorkflowDestinationKind destination = TeamsWorkflowDestinationKind.Unknown) {
        ValidateUri(uri);

        return new TeamsMessageTarget {
            DeliveryMethod = TeamsDeliveryMethod.WorkflowWebhook,
            TargetUri = uri,
            DisplayName = displayName,
            WorkflowDestination = destination
        };
    }

    /// <summary>Creates a target for a channel. The Teams app of the bot must be installed in the team.</summary>
    /// <param name="channel">
    /// Channel identifier, such as <c>19:abc@thread.tacv2</c>, or the link that Teams copies with "Get link to channel".
    /// </param>
    /// <param name="displayName">Name shown in results and errors.</param>
    public static TeamsMessageTarget ForChannel(string channel, string? displayName = null) {
        var identifier = RequireIdentifier(ReadChannelLink(channel), nameof(channel));
        if (!TeamsConversationAddress.CanBeChannelId(identifier)) {
            throw new ArgumentException(
                "Use a channel identifier such as 19:abc@thread.tacv2, or the link to the channel.", nameof(channel));
        }
        return ForBot(identifier, null, MessageConversationKind.Channel, displayName);
    }

    /// <summary>Creates a target for a chat. The Teams app of the bot must be installed in the chat.</summary>
    /// <param name="conversationId">Conversation identifier that the bot received from Teams.</param>
    /// <param name="displayName">Name shown in results and errors.</param>
    public static TeamsMessageTarget ForChat(string conversationId, string? displayName = null) {
        var identifier = RequireIdentifier(conversationId, nameof(conversationId));
        if (TeamsConversationAddress.IsChannelId(identifier)) {
            throw new ArgumentException("This identifier belongs to a channel.", nameof(conversationId));
        }
        return ForBot(identifier, null, MessageConversationKind.Unknown, displayName);
    }

    /// <summary>
    /// Creates a target for a direct message. The Teams app of the bot must be installed for the person.
    /// </summary>
    /// <param name="userId">Microsoft Entra object identifier, or the identifier that the bot received from Teams.</param>
    /// <param name="displayName">Name shown in results and errors.</param>
    public static TeamsMessageTarget ForUser(string userId, string? displayName = null) {
        var identifier = RequireIdentifier(userId, nameof(userId));
        if (!Guid.TryParse(identifier, out _) && !identifier.StartsWith("29:", StringComparison.Ordinal)) {
            throw new ArgumentException(
                "Use the Microsoft Entra object identifier of the person. Teams does not accept email addresses here.",
                nameof(userId));
        }
        return ForBot(null, identifier, MessageConversationKind.DirectMessage, displayName);
    }

    /// <summary>
    /// Returns the webhook endpoint for a sender implementation. The URI contains a credential and
    /// must not be written to logs, diagnostic output, or delivery results.
    /// </summary>
    public Uri GetWebhookUri() =>
        TargetUri ?? throw new InvalidOperationException("Only Teams Workflow targets have a webhook address.");

    internal static void ValidateUri(Uri? uri) {
        if (uri is null) {
            throw new ArgumentNullException(nameof(uri));
        }

        if (!uri.IsAbsoluteUri) {
            throw new ArgumentException("Target URI must be absolute.", nameof(uri));
        }

        if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)) {
            throw new ArgumentException("Teams webhook targets must use HTTPS.", nameof(uri));
        }
    }

    /// <summary>Returns the display name, or the conversation or host without the secret address.</summary>
    public override string ToString() {
        if (!string.IsNullOrWhiteSpace(DisplayName)) {
            return DisplayName!;
        }
        return DeliveryMethod == TeamsDeliveryMethod.Bot
            ? $"Teams {(UserId is null ? "conversation" : "user")} {ConversationId ?? UserId}"
            : $"{DeliveryMethod} target at {TargetUri?.Host ?? "unknown host"}";
    }

    private static TeamsMessageTarget ForBot(
        string? conversationId, string? userId, MessageConversationKind kind, string? displayName) => new() {
            DeliveryMethod = TeamsDeliveryMethod.Bot,
            ConversationId = conversationId,
            UserId = userId,
            ConversationKind = kind,
            DisplayName = displayName
        };

    private static string ReadChannelLink(string channel) {
        if (!Uri.TryCreate(channel?.Trim(), UriKind.Absolute, out var link) || link.Scheme != Uri.UriSchemeHttps) {
            return channel!;
        }
        var start = link.AbsolutePath.IndexOf(ChannelLinkPath, StringComparison.OrdinalIgnoreCase);
        return start < 0
            ? channel!
            : Uri.UnescapeDataString(link.AbsolutePath.Substring(start + ChannelLinkPath.Length).Split('/')[0]);
    }

    private static string RequireIdentifier(string? value, string parameterName) {
        var identifier = value?.Trim();
        if (string.IsNullOrEmpty(identifier) || identifier!.Length > MaximumIdentifierLength ||
            identifier.Any(static character => char.IsControl(character) || char.IsWhiteSpace(character))) {
            throw new ArgumentException("A Teams identifier without spaces is required.", parameterName);
        }
        return identifier;
    }
}
