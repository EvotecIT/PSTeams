namespace MessageX.Core;

/// <summary>
/// A person or group to notify. Set an identifier for each provider you use. A provider without one shows the
/// name as plain text and notifies nobody.
/// </summary>
public sealed class MessageCardMention {
    /// <summary>Creates a mention.</summary>
    public MessageCardMention(string name) {
        if (string.IsNullOrWhiteSpace(name)) {
            throw new ArgumentException("A mention requires a name.", nameof(name));
        }
        Name = name;
    }

    /// <summary>Display name, without an at sign.</summary>
    public string Name { get; }

    /// <summary>Teams user principal name or Microsoft Entra object identifier.</summary>
    public string? TeamsUserId { get; set; }

    /// <summary>Slack user identifier such as <c>U012AB3CD</c>, or user group identifier such as <c>S012AB3CD</c>.</summary>
    public string? SlackId { get; set; }

    /// <summary>Discord user identifier.</summary>
    public string? DiscordUserId { get; set; }

    /// <summary>Discord role identifier. Use it instead of a user identifier.</summary>
    public string? DiscordRoleId { get; set; }

    internal MessageCardMention Prepare(string name) {
        if (SlackId is not null && !IsSlackId(SlackId)) {
            throw new ArgumentException($"'{SlackId}' is not a Slack user or user group identifier.");
        }
        if (DiscordUserId is not null && DiscordRoleId is not null) {
            throw new ArgumentException("A mention can have a Discord user or a Discord role, not both.");
        }
        foreach (var id in new[] { DiscordUserId, DiscordRoleId }) {
            if (id is not null && (id.Length is < 1 or > 20 || id.Any(static c => c is < '0' or > '9'))) {
                throw new ArgumentException($"'{id}' is not a Discord identifier.");
            }
        }
        return new MessageCardMention(name) {
            TeamsUserId = string.IsNullOrWhiteSpace(TeamsUserId) ? null : TeamsUserId!.Trim(),
            SlackId = SlackId,
            DiscordUserId = DiscordUserId,
            DiscordRoleId = DiscordRoleId
        };
    }

    private static bool IsSlackId(string id) =>
        id.Length is > 2 and <= 32 && id[0] is 'U' or 'W' or 'S' &&
        id.All(static c => c is >= 'A' and <= 'Z' or >= '0' and <= '9');
}
