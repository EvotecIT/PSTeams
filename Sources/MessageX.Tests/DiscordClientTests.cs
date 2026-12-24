using System.Net;
using System.Text;
using MessageX.Discord;

namespace MessageX.Tests;

public sealed class DiscordClientTests {
    private const string Channel = "123456789012345678";
    private const string Message = "223456789012345678";
    private static readonly DiscordConnection Connection = DiscordConnection.ForBotToken("discord-super-secret-token-value");
    private static readonly DiscordMessageTarget Webhook = DiscordMessageTarget.ForIncomingWebhook(
        new Uri("https://discord.com/api/webhooks/123456789012345678/abcdefghijklmnopqrstuvwxyz123456"));

    [Fact]
    public async Task OneClientHandlesTheWholeLifeOfABotMessage() {
        var handler = new DiscordHandler();
        using var client = new DiscordClient(Connection, new HttpClient(handler));
        var token = TestContext.Current.CancellationToken;

        var sent = await client.SendAsync(
            new DiscordMessageRequest { Content = "hello" }, DiscordMessageTarget.ForChannel(Channel), token);
        await client.UpdateAsync(new DiscordMessageRequest { Content = "changed" }, sent.Reference!, token);
        await client.DeleteAsync(sent.Reference!, token);

        Assert.Equal(new[] { "POST", "PATCH", "DELETE" }, handler.Changes.Select(request => request.Method));
        Assert.All(handler.Changes, request => Assert.Contains($"/channels/{Channel}/messages", request.Path));
    }

    [Fact]
    public async Task WebhookDestinationChangesAndDeletesItsOwnMessages() {
        var handler = new DiscordHandler();
        using var client = new DiscordClient(new HttpClient(handler));
        var destination = new DiscordDestination(Webhook, "Ops", client);
        var token = TestContext.Current.CancellationToken;

        var sent = await destination.SendAsync(new MessageCard { Title = "Down" }, token);
        await destination.UpdateAsync(new MessageCard { Title = "Back" }, sent.Reference!, token);
        await destination.DeleteAsync(sent.Reference!, token);

        Assert.Equal(new[] { "POST", "PATCH", "DELETE" }, handler.Changes.Select(request => request.Method));
        Assert.EndsWith($"/messages/{Message}", handler.Changes[2].Path);
        await Assert.ThrowsAsync<MessageDeliveryException>(() =>
            destination.ReplyAsync(new MessageCard { Title = "Reply" }, sent.Reference!, token));
    }

    [Fact]
    public async Task BotDestinationRepliesToTheOriginalMessage() {
        var handler = new DiscordHandler();
        using var client = new DiscordClient(Connection, new HttpClient(handler));
        var destination = new DiscordDestination(DiscordMessageTarget.ForChannel(Channel), "Ops", client);
        var token = TestContext.Current.CancellationToken;

        var sent = await destination.SendAsync(new MessageCard { Title = "Down" }, token);
        await destination.ReplyAsync(new MessageCard { Title = "Restarting" }, sent.Reference!, token);

        Assert.Contains($"\"message_id\":\"{Message}\"", handler.Changes[1].Body);
    }

    [Fact]
    public async Task ChannelsRequireABotConnection() {
        using var client = new DiscordClient();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => client.SendAsync(
            new DiscordMessageRequest { Content = "hello" },
            DiscordMessageTarget.ForDirectMessage("423456789012345678"),
            TestContext.Current.CancellationToken));

        Assert.Contains("DiscordConnection", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("MessageX.Tests/1.0")]
    public void UserAgentIsTheDiscordDefaultUnlessItIsSet(string? userAgent) {
        using var client = DiscordHttpClientFactory.CreateClient(new MessageHttpTransportOptions { UserAgent = userAgent });
        Assert.Equal(
            userAgent ?? DiscordHttpClientFactory.DefaultUserAgent,
            client.DefaultRequestHeaders.UserAgent.ToString());
    }

    private sealed class DiscordHandler : HttpMessageHandler {
        // Reads that check who owns the message are left out.
        public List<(string Method, string Path, string Body)> Changes { get; } = new();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
            var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            if (request.Method != HttpMethod.Get) {
                Changes.Add((request.Method.Method, request.RequestUri!.AbsolutePath, body));
            }
            return request.Method == HttpMethod.Delete
                ? new HttpResponseMessage(HttpStatusCode.NoContent)
                : new HttpResponseMessage(HttpStatusCode.OK) {
                    Content = new StringContent(
                        $"{{\"id\":\"{Message}\",\"channel_id\":\"{Channel}\",\"author\":{{\"id\":\"{Message}\"}}}}", Encoding.UTF8, "application/json")
                };
        }
    }
}
