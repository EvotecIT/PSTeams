using System.Net;
using System.Text;
using System.Text.Json;
using MessageX.Discord;
using MessageX.Slack;

namespace MessageX.Tests;

public sealed class EverydayMessagingTests {
    private const string Channel = "123456789012345678";
    private const string Message = "223456789012345678";
    private const string Thread = "323456789012345678";
    private static readonly SlackMessageTarget SlackChannel = SlackMessageTarget.ForConversation("C0123456789");
    private static readonly SlackMessageRequest Hello = new() { Text = "hello" };
    private static readonly DiscordMessageTarget DiscordChannel = DiscordMessageTarget.ForChannel(Channel);

    [Fact]
    public async Task SlackShowsAMessageToOneMember() {
        var handler = new Handler("{\"ok\":true,\"message_ts\":\"1700000000.000100\"}");
        using var client = Slack(handler);

        var result = await client.SendEphemeralAsync(Hello, SlackChannel, "U0123456789", Token);

        Assert.True(result.IsSuccess);
        Assert.Equal("chat.postEphemeral", handler.Requests[0].Uri.Segments[^1]);
        Assert.Equal("U0123456789", handler.Json(0).GetProperty("user").GetString());
        Assert.Equal(MessageCapabilities.None, result.Reference!.Capabilities);
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendEphemeralAsync(
            Hello, SlackMessageTarget.ForConversation("U0123456789"), "U0123456789", Token));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendEphemeralAsync(
            new SlackMessageRequest { Text = "hello", UnfurlLinks = true }, SlackChannel, "U0123456789", Token));
    }

    [Fact]
    public async Task SlackSchedulesAMessageAndCancelsIt() {
        var sendAt = DateTimeOffset.UtcNow.AddDays(2);
        var handler = new Handler(
            $"{{\"ok\":true,\"channel\":\"C0123456789\",\"scheduled_message_id\":\"Q1298393284\",\"post_at\":\"{sendAt.ToUnixTimeSeconds()}\"}}",
            "{\"ok\":true}");
        using var client = Slack(handler);

        var result = await client.ScheduleAsync(Hello, SlackChannel, sendAt, Token);
        await client.CancelScheduledAsync(result.ScheduledMessage!, Token);

        Assert.Equal(sendAt.ToUnixTimeSeconds(), handler.Json(0).GetProperty("post_at").GetInt64());
        Assert.Equal(sendAt.ToUnixTimeSeconds(), result.ScheduledMessage!.SendAt.ToUnixTimeSeconds());
        Assert.Null(result.Reference);
        Assert.Equal("Q1298393284", handler.Json(1).GetProperty("scheduled_message_id").GetString());
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            client.ScheduleAsync(Hello, SlackChannel, DateTimeOffset.UtcNow.AddDays(121), Token));
    }

    [Fact]
    public async Task SlackListsEveryPageOfScheduledMessages() {
        // Slack documents numeric identifiers here and text identifiers when it schedules a message.
        var handler = new Handler(
            "{\"ok\":true,\"scheduled_messages\":[{\"id\":1298393284,\"channel_id\":\"C0123456789\",\"post_at\":1551991428,\"date_created\":1551891734,\"text\":\"first\"}],\"response_metadata\":{\"next_cursor\":\"next\"}}",
            "{\"ok\":true,\"scheduled_messages\":[{\"id\":\"Q2\",\"channel_id\":\"C0123456789\",\"post_at\":1551991429}],\"response_metadata\":{\"next_cursor\":\"\"}}");
        using var client = Slack(handler);

        var messages = await client.GetScheduledAsync("C0123456789", Token);

        Assert.Equal(new[] { "1298393284", "Q2" }, messages.Select(message => message.Id));
        Assert.Equal(1551991428, messages[0].SendAt.ToUnixTimeSeconds());
        Assert.Equal("next", handler.Json(1).GetProperty("cursor").GetString());
    }

    [Fact]
    public async Task SlackFindsAPersonWithoutPuttingTheAddressIntoTheUrl() {
        var handler = new Handler(
            "{\"ok\":true,\"user\":{\"id\":\"U0123456789\",\"team_id\":\"T0123\",\"tz\":\"Europe/Warsaw\",\"is_restricted\":true,\"profile\":{\"display_name\":\"\",\"real_name\":\"Anna Nowak\",\"email\":\"anna@example.com\"}}}",
            "{\"ok\":false,\"error\":\"users_not_found\"}",
            "{\"ok\":false,\"error\":\"missing_scope\"}");
        using var client = Slack(handler);

        var user = await client.FindUserByEmailAsync(" anna@example.com ", Token);
        var missing = await client.FindUserByEmailAsync("nobody@example.com", Token);
        var refused = await Assert.ThrowsAsync<MessageDeliveryException>(() =>
            client.FindUserByEmailAsync("anna@example.com", Token));

        Assert.Equal("U0123456789", user!.Id);
        Assert.Null(user.DisplayName);
        Assert.Equal("Anna Nowak", user.RealName);
        Assert.True(user.IsGuest);
        Assert.Empty(handler.Requests[0].Uri.Query);
        Assert.Equal("email=anna%40example.com", handler.Requests[0].Body);
        Assert.Null(missing);
        Assert.Equal(MessageErrorKind.Authorization, refused.Kind);
    }

    [Fact]
    public void DiscordPollsFollowTheirLimits() {
        Assert.Throws<ArgumentException>(() => Render(new DiscordPoll("Which?")));
        Assert.Throws<ArgumentException>(() => Render(new DiscordPoll("Which?", new string('a', 56))));
        Assert.Throws<ArgumentException>(() => Render(new DiscordPoll("Which?", "A") { DurationHours = 769 }));
        var inLayout = new DiscordMessageRequest { Poll = new DiscordPoll("Which?", "A") };
        inLayout.Components.Add(new DiscordTextDisplay("Text"));
        Assert.Throws<ArgumentException>(() => DiscordMessageRenderer.Render(inLayout, DiscordChannel));
        var changed = new DiscordMessageRequest { Poll = new DiscordPoll("Which?", "A") };
        Assert.Throws<ArgumentException>(() => DiscordMessageRenderer.RenderUpdate(changed, DiscordChannel));

        static string Render(DiscordPoll poll) =>
            DiscordMessageRenderer.Render(new DiscordMessageRequest { Poll = poll }, DiscordChannel);
    }

    [Fact]
    public void DiscordCombinesSilentAndLayoutFlags() {
        var message = new DiscordMessageRequest { Silent = true };
        message.Components.Add(new DiscordTextDisplay("Text"));

        using var json = JsonDocument.Parse(DiscordMessageRenderer.Render(message, DiscordChannel));

        Assert.Equal((1 << 12) | (1 << 15), json.RootElement.GetProperty("flags").GetInt32());
        Assert.Throws<ArgumentException>(() => DiscordMessageRenderer.RenderUpdate(message, DiscordChannel));
    }

    [Fact]
    public async Task DiscordClosesAPollAndReadsItsVotes() {
        const string start = "{\"id\":\"" + Message + "\",\"channel_id\":\"" + Channel + "\"";
        const string poll = ",\"poll\":{\"question\":{\"text\":\"Which?\"},\"expiry\":\"2026-12-28T10:00:00+00:00\",\"answers\":[{\"answer_id\":1,\"poll_media\":{\"text\":\"A\"}},{\"answer_id\":2,\"poll_media\":{\"text\":\"B\"}}]";
        var handler = new Handler(
            start + "}",
            start + poll + ",\"results\":{\"is_finalized\":true,\"answer_counts\":[{\"id\":1,\"count\":3,\"me_voted\":false}]}}}",
            start + poll + "}}");
        using var client = Discord(handler);
        var reference = ChannelMessage();

        await client.EndPollAsync(reference, Token);
        var closed = (await client.GetAsync(reference, Token)).Poll!;
        var unknown = (await client.GetAsync(reference, Token)).Poll!;

        Assert.EndsWith($"/channels/{Channel}/polls/{Message}/expire", handler.Requests[0].Uri.AbsolutePath);
        Assert.True(closed.IsFinal);
        Assert.Equal(new int?[] { 3, 0 }, closed.Answers.Select(answer => answer.Votes));
        Assert.False(unknown.IsFinal);
        Assert.All(unknown.Answers, answer => Assert.Null(answer.Votes));
    }

    [Fact]
    public async Task DiscordCreatesAndClosesThreads() {
        const string thread = "{\"id\":\"" + Thread + "\",\"name\":\"Incident\"}";
        var handler = new Handler(thread, thread, thread, "{}");
        using var client = Discord(handler);

        var standalone = await client.CreateThreadAsync(
            new DiscordThread("Incident") { IsPrivate = true, AutoArchiveMinutes = 1440 }, DiscordChannel, Token);
        await client.CreateThreadAsync(new DiscordThread("Incident"), ChannelMessage(), Token);
        await client.UpdateThreadAsync(Thread, new DiscordThreadUpdate { Archived = true }, Token);
        var invalid = await client.CreateThreadAsync(new DiscordThread("Incident"), DiscordChannel, Token);

        Assert.Equal(Thread, standalone.Reference!.ThreadId);
        Assert.Equal(12, handler.Json(0).GetProperty("type").GetInt32());
        Assert.Equal(1440, handler.Json(0).GetProperty("auto_archive_duration").GetInt32());
        Assert.EndsWith($"/channels/{Channel}/messages/{Message}/threads", handler.Requests[1].Uri.AbsolutePath);
        Assert.False(handler.Json(1).TryGetProperty("type", out _));
        Assert.Equal("{\"archived\":true}", handler.Requests[2].Body);
        Assert.False(invalid.IsSuccess);
        Assert.Null(invalid.Reference);
        await Assert.ThrowsAsync<ArgumentException>(() =>
            client.CreateThreadAsync(new DiscordThread("Incident") { IsPrivate = true }, ChannelMessage(), Token));
    }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private static MessageReference ChannelMessage() => new(MessageProviders.Discord, Message) {
        ConversationId = Channel, ConversationKind = MessageConversationKind.Channel, Capabilities = MessageCapabilities.Read
    };

    private static SlackClient Slack(Handler handler) =>
        new(SlackConnection.ForBotToken("xoxb-secret-token"), new HttpClient(handler));

    private static DiscordClient Discord(Handler handler) =>
        new(DiscordConnection.ForBotToken("discord-super-secret-token-value"), new HttpClient(handler));

    private sealed class Handler : HttpMessageHandler {
        private readonly Queue<string> _responses;

        public Handler(params string[] responses) => _responses = new Queue<string>(responses);

        public List<(Uri Uri, string Body)> Requests { get; } = new();

        public JsonElement Json(int index) => JsonDocument.Parse(Requests[index].Body).RootElement;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
            Requests.Add((request.RequestUri!, request.Content is null
                ? string.Empty
                : await request.Content.ReadAsStringAsync(cancellationToken)));
            return new HttpResponseMessage(HttpStatusCode.OK) {
                Content = new StringContent(_responses.Dequeue(), Encoding.UTF8, "application/json")
            };
        }
    }
}
