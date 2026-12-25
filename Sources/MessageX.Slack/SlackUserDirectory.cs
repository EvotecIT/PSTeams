using System.Net.Http;
using System.Text.Json;

namespace MessageX.Slack;

/// <summary>Finds people in a Slack workspace.</summary>
internal sealed class SlackUserDirectory {
    private readonly SlackWebApiInvoker _invoker;

    public SlackUserDirectory(SlackConnection connection, HttpClient httpClient) {
        _invoker = new SlackWebApiInvoker(connection, httpClient);
    }

    public async Task<SlackUser?> FindByEmailAsync(string email, CancellationToken cancellationToken) {
        var normalized = email?.Trim();
        if (string.IsNullOrEmpty(normalized) || normalized!.Length > 320 || normalized.IndexOf('@') < 1 ||
            normalized.Any(static character => char.IsWhiteSpace(character) || char.IsControl(character))) {
            throw new ArgumentException("An email address is required.", nameof(email));
        }
        try {
            // The method ignores JSON arguments. A form also keeps the address out of the URL.
            return await _invoker.ReadAsync(
                "users.lookupByEmail",
                new FormUrlEncodedContent(new Dictionary<string, string> { ["email"] = normalized }),
                static root => ReadUser(root.GetProperty("user")),
                cancellationToken).ConfigureAwait(false);
        }
        catch (MessageDeliveryException exception) when (exception.ProviderCode == "users_not_found") {
            return null;
        }
    }

    private static SlackUser ReadUser(JsonElement user) {
        if (!SlackMessageTarget.TryNormalizeProviderIdentifier(SlackApiResponse.ReadText(user, "id"), out var id)) {
            throw new KeyNotFoundException();
        }
        var profile = user.TryGetProperty("profile", out var value) && value.ValueKind == JsonValueKind.Object
            ? value
            : default(JsonElement?);
        string? ReadProfile(string name) {
            var text = profile is null ? null : SlackApiResponse.ReadText(profile.Value, name);
            return string.IsNullOrWhiteSpace(text) ? null : text;
        }
        return new SlackUser {
            Id = id,
            WorkspaceId = SlackApiResponse.ReadText(user, "team_id"),
            DisplayName = ReadProfile("display_name"),
            RealName = ReadProfile("real_name") ?? SlackApiResponse.ReadText(user, "real_name"),
            Email = ReadProfile("email"),
            TimeZone = SlackApiResponse.ReadText(user, "tz"),
            IsBot = SlackApiResponse.ReadBoolean(user, "is_bot") is true,
            IsGuest = SlackApiResponse.ReadBoolean(user, "is_restricted") is true
        };
    }
}
