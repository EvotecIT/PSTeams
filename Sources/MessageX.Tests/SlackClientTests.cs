using System.Net;
using System.Text;
using MessageX.Slack;

namespace MessageX.Tests;

public sealed class SlackClientTests {
    private static readonly SlackConnection Connection = SlackConnection.ForBotToken("xoxb-secret-token", workspaceId: "T0123");

    [Fact]
    public async Task OneClientHandlesTheWholeLifeOfAMessage() {
        var handler = new SlackHandler();
        using var client = new SlackClient(Connection, new HttpClient(handler));
        var target = SlackMessageTarget.ForConversation("C0123456789");
        var token = TestContext.Current.CancellationToken;

        var sent = await client.SendAsync(new SlackMessageRequest { Text = "hello" }, target, token);
        await client.UpdateAsync(new SlackMessageRequest { Text = "changed" }, sent.Reference!, token);
        await client.AddReactionAsync(sent.Reference!, "eyes", token);
        await client.DeleteAsync(sent.Reference!, token);

        Assert.Equal(new[] { "chat.postMessage", "chat.update", "reactions.add", "chat.delete" }, handler.Methods);
    }

    [Fact]
    public async Task DestinationRepliesToUpdatesAndDeletesTheOriginalMessage() {
        var handler = new SlackHandler();
        using var client = new SlackClient(Connection, new HttpClient(handler));
        var destination = new SlackDestination(SlackMessageTarget.ForConversation("C0123456789"), "Ops", client);
        var token = TestContext.Current.CancellationToken;

        var sent = await destination.SendAsync(new MessageCard { Title = "Down" }, token);
        await destination.ReplyAsync(new MessageCard { Title = "Restarting" }, sent.Reference!, token);
        await destination.UpdateAsync(new MessageCard { Title = "Back" }, sent.Reference!, token);
        await destination.DeleteAsync(sent.Reference!, token);

        Assert.Equal(new[] { "chat.postMessage", "chat.postMessage", "chat.update", "chat.delete" }, handler.Methods);
        Assert.Contains("\"thread_ts\":\"1700000000.000100\"", handler.Bodies[1]);
    }

    [Fact]
    public async Task ConversationsRequireABotConnection() {
        using var client = new SlackClient();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => client.SendAsync(
            new SlackMessageRequest { Text = "hello" },
            SlackMessageTarget.ForConversation("C0123456789"),
            TestContext.Current.CancellationToken));

        Assert.False(client.IsConnected);
        Assert.Contains("SlackConnection", exception.Message, StringComparison.Ordinal);
    }

    private sealed class SlackHandler : HttpMessageHandler {
        public List<string> Methods { get; } = new();
        public List<string> Bodies { get; } = new();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
            Methods.Add(request.RequestUri!.Segments.Last());
            Bodies.Add(await request.Content!.ReadAsStringAsync(cancellationToken));
            return new HttpResponseMessage(HttpStatusCode.OK) {
                Content = new StringContent(
                    "{\"ok\":true,\"channel\":\"C0123456789\",\"ts\":\"1700000000.000100\"}", Encoding.UTF8, "application/json")
            };
        }
    }
}
