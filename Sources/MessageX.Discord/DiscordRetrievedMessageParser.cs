using System.Globalization;
using System.Net.Http;
using System.Text.Json;

namespace MessageX.Discord;

internal static class DiscordRetrievedMessageParser {
    public static DiscordRetrievedMessage Parse(
        HttpResponseMessage response,
        string responseBody,
        MessageReference source) {
        if (!response.IsSuccessStatusCode) {
            throw new MessageDeliveryException(
                "Discord message retrieval failed.",
                DiscordHttpResponseSupport.Classify((int)response.StatusCode));
        }
        try {
            using var document = JsonDocument.Parse(responseBody);
            var root = document.RootElement;
            var id = root.GetProperty("id").GetString();
            var channelId = root.GetProperty("channel_id").GetString();
            var sourceIdIsValid = DiscordSnowflake.TryNormalize(source.MessageId, out var sourceMessageId);
            var sourceChannelIsValid = DiscordSnowflake.TryNormalize(source.ConversationId, out var sourceChannelId);
            if (!DiscordSnowflake.TryNormalize(id, out var normalizedId) ||
                !DiscordSnowflake.TryNormalize(channelId, out var normalizedChannelId) ||
                !sourceIdIsValid || !sourceChannelIsValid ||
                !string.Equals(normalizedId, sourceMessageId, StringComparison.Ordinal) ||
                !string.Equals(normalizedChannelId, sourceChannelId, StringComparison.Ordinal)) {
                throw new JsonException();
            }
            var timestamp = ReadTime(root, "timestamp");
            return new DiscordRetrievedMessage {
                Content = root.TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.String
                    ? content.GetString()
                    : null,
                Timestamp = timestamp,
                Poll = root.TryGetProperty("poll", out var poll) && poll.ValueKind == JsonValueKind.Object
                    ? ParsePoll(poll)
                    : null,
                Reference = new MessageReference(MessageProviders.Discord, normalizedId) {
                    InstallationId = source.InstallationId,
                    ScopeId = source.ScopeId,
                    ConversationId = normalizedChannelId,
                    ConversationKind = source.ConversationKind,
                    ThreadId = source.ThreadId is null
                        ? null
                        : DiscordSnowflake.Normalize(source.ThreadId, nameof(source)),
                    Timestamp = timestamp,
                    CorrelationId = DiscordHttpResponseSupport.ReadHeader(response, "cf-ray"),
                    Capabilities = source.Capabilities
                }
            };
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException or KeyNotFoundException or
            FormatException or ArgumentException) {
            throw new MessageDeliveryException(
                "Discord returned an invalid message response.",
                MessageErrorKind.Transient);
        }
    }

    private static DiscordPollResults ParsePoll(JsonElement poll) {
        // Without results the votes are unknown. With results, Discord leaves out answers that nobody chose.
        var votes = poll.TryGetProperty("results", out var results) && results.ValueKind == JsonValueKind.Object
            ? results.GetProperty("answer_counts").EnumerateArray().ToDictionary(
                static count => count.GetProperty("id").GetInt32(),
                static count => count.GetProperty("count").GetInt32())
            : null;
        return new DiscordPollResults {
            Question = ReadText(poll.GetProperty("question")) ?? string.Empty,
            ExpiresAt = ReadTime(poll, "expiry"),
            IsFinal = votes is not null && results.TryGetProperty("is_finalized", out var final) &&
                final.ValueKind == JsonValueKind.True,
            Answers = poll.GetProperty("answers").EnumerateArray().Select(answer => {
                var id = answer.GetProperty("answer_id").GetInt32();
                return new DiscordPollAnswerResult {
                    Id = id,
                    Text = ReadText(answer.GetProperty("poll_media")),
                    Votes = votes is null ? null : votes.TryGetValue(id, out var count) ? count : 0
                };
            }).ToArray()
        };
    }

    private static string? ReadText(JsonElement media) =>
        media.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String ? text.GetString() : null;

    private static DateTimeOffset? ReadTime(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String &&
        DateTimeOffset.TryParse(
            value.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var time)
            ? time
            : null;
}
