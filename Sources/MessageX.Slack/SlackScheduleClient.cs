using System.Net.Http;
using System.Text.Json;

namespace MessageX.Slack;

/// <summary>Schedules, lists, and cancels messages that Slack sends later.</summary>
internal sealed class SlackScheduleClient {
    private const int PageSize = 100;
    private static readonly TimeSpan MaximumDelay = TimeSpan.FromDays(120);
    private readonly SlackWebApiInvoker _invoker;

    public SlackScheduleClient(SlackConnection connection, HttpClient httpClient) {
        _invoker = new SlackWebApiInvoker(connection, httpClient);
    }

    public async Task<SlackDeliveryResult> ScheduleAsync(
        SlackMessageRequest message,
        SlackMessageTarget target,
        DateTimeOffset sendAt,
        CancellationToken cancellationToken) {
        if (target.DeliveryMethod != SlackDeliveryMethod.WebApi) {
            throw new ArgumentException("Slack schedules messages only for conversations, not for webhooks.", nameof(target));
        }
        var now = DateTimeOffset.UtcNow;
        if (sendAt <= now || sendAt - now > MaximumDelay) {
            throw new ArgumentOutOfRangeException(
                nameof(sendAt), "Slack schedules messages for a time in the future, up to 120 days ahead.");
        }
        var json = SlackMessageRenderer.RenderScheduled(message, target, sendAt);
        SlackScheduledMessage? scheduled = null;
        var result = await _invoker.ExecuteAsync(
            "chat.scheduleMessage",
            json,
            target.SafeLabel(),
            parsed => SlackMessageTarget.TryNormalizeProviderIdentifier(parsed.ScheduledMessageId, out var id) &&
                SlackMessageTarget.TryNormalizeProviderIdentifier(parsed.Channel, out var channel) &&
                (scheduled = new SlackScheduledMessage {
                    Id = id, ConversationId = channel, SendAt = parsed.PostAt ?? sendAt, Text = message.Text
                }) is not null,
            static (_, _) => null,
            cancellationToken).ConfigureAwait(false);
        result.ScheduledMessage = result.IsSuccess ? scheduled : null;
        return result;
    }

    public async Task<IReadOnlyList<SlackScheduledMessage>> ListAsync(
        string? conversationId,
        CancellationToken cancellationToken) {
        var channel = conversationId is null ? null : SlackMessageTarget.ValidateConversationId(conversationId);
        var messages = new List<SlackScheduledMessage>();
        var seenCursors = new HashSet<string>(StringComparer.Ordinal);
        string? cursor = null;
        do {
            var arguments = new Dictionary<string, object> { ["limit"] = PageSize };
            if (channel is not null) {
                arguments["channel"] = channel;
            }
            if (cursor is not null) {
                arguments["cursor"] = cursor;
            }
            cursor = await _invoker.ReadAsync(
                "chat.scheduledMessages.list",
                SlackWebApiInvoker.JsonContent(JsonSerializer.Serialize(arguments)),
                root => ReadPage(root, messages),
                cancellationToken).ConfigureAwait(false);
        } while (cursor is not null && seenCursors.Add(cursor));
        return messages;
    }

    public Task<SlackDeliveryResult> CancelAsync(
        string conversationId,
        string scheduledMessageId,
        CancellationToken cancellationToken) {
        var channel = SlackMessageTarget.ValidateConversationId(conversationId);
        if (!SlackMessageTarget.TryNormalizeProviderIdentifier(scheduledMessageId, out var id)) {
            throw new ArgumentException("A scheduled Slack message identifier is required.", nameof(scheduledMessageId));
        }
        return _invoker.ExecuteAsync(
            "chat.deleteScheduledMessage",
            JsonSerializer.Serialize(new Dictionary<string, string> {
                ["channel"] = channel,
                ["scheduled_message_id"] = id
            }),
            channel,
            static _ => true,
            static (_, _) => null,
            cancellationToken);
    }

    private static string? ReadPage(JsonElement root, List<SlackScheduledMessage> messages) {
        foreach (var item in root.GetProperty("scheduled_messages").EnumerateArray()) {
            messages.Add(new SlackScheduledMessage {
                Id = SlackApiResponse.ReadText(item, "id") ?? throw new KeyNotFoundException(),
                ConversationId = SlackApiResponse.ReadText(item, "channel_id") ?? throw new KeyNotFoundException(),
                SendAt = SlackApiResponse.ReadUnixTime(item, "post_at") ?? throw new KeyNotFoundException(),
                CreatedAt = SlackApiResponse.ReadUnixTime(item, "date_created"),
                Text = SlackApiResponse.ReadText(item, "text")
            });
        }
        var next = root.TryGetProperty("response_metadata", out var metadata) && metadata.ValueKind == JsonValueKind.Object
            ? SlackApiResponse.ReadText(metadata, "next_cursor")
            : null;
        return string.IsNullOrWhiteSpace(next) ? null : next;
    }
}
