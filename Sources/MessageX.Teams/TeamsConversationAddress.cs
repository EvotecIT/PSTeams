namespace MessageX.Teams;

/// <summary>
/// Conversation part of a bot request. Replies in a channel belong to a thread, which Teams addresses as
/// <c>channel;messageid=root</c>. Chats have no threads.
/// </summary>
internal readonly struct TeamsConversationAddress {
    private const string ThreadMarker = ";messageid=";

    private TeamsConversationAddress(string conversationId, string? threadId) {
        ConversationId = conversationId;
        ThreadId = threadId;
    }

    public string ConversationId { get; }

    public string? ThreadId { get; }

    /// <summary>Address used in the request path.</summary>
    public string Path => Uri.EscapeDataString(ThreadId is null ? ConversationId : ConversationId + ThreadMarker + ThreadId);

    /// <summary>Address of a whole conversation, without a thread.</summary>
    public static TeamsConversationAddress ForConversation(string conversationId) => new(conversationId, null);

    /// <summary>Address of the thread that contains the referenced message.</summary>
    public static TeamsConversationAddress ForMessage(MessageReference reference) {
        if (reference is null) {
            throw new ArgumentNullException(nameof(reference));
        }
        if (reference.Provider != MessageProviders.Teams ||
            string.IsNullOrWhiteSpace(reference.ConversationId) || string.IsNullOrWhiteSpace(reference.MessageId)) {
            throw new ArgumentException("The reference does not identify a Teams message.", nameof(reference));
        }
        var conversationId = reference.ConversationId!;
        var marker = conversationId.IndexOf(ThreadMarker, StringComparison.OrdinalIgnoreCase);
        // Teams adds the thread to the conversation of received messages.
        var root = marker < 0 ? null : conversationId.Substring(marker + ThreadMarker.Length);
        conversationId = marker < 0 ? conversationId : conversationId.Substring(0, marker);
        return new TeamsConversationAddress(
            conversationId,
            root ?? (IsChannel(conversationId, reference.ConversationKind) ? reference.ThreadId ?? reference.MessageId : null));
    }

    /// <summary>Whether only a channel can have this identifier.</summary>
    public static bool IsChannelId(string conversationId) =>
        conversationId.EndsWith("@thread.tacv2", StringComparison.OrdinalIgnoreCase);

    /// <summary>Whether a channel can have this identifier. Older channels and group chats share one ending.</summary>
    public static bool CanBeChannelId(string conversationId) =>
        IsChannelId(conversationId) || conversationId.EndsWith("@thread.skype", StringComparison.OrdinalIgnoreCase);

    private static bool IsChannel(string conversationId, MessageConversationKind kind) => kind switch {
        MessageConversationKind.Channel => true,
        MessageConversationKind.DirectMessage or MessageConversationKind.GroupChat => false,
        _ => IsChannelId(conversationId)
    };
}
