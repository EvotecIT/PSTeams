using System.Net;
using System.Text;
using System.Text.Json;
using MessageX.Teams;

namespace MessageX.Tests;

public sealed class TeamsBotTests {
    private const string AppId = "11111111-1111-1111-1111-111111111111";
    private const string TenantId = "22222222-2222-2222-2222-222222222222";
    private const string UserId = "33333333-3333-3333-3333-333333333333";
    private const string Channel = "19:releases@thread.tacv2";
    private const string EscapedChannel = "19%3Areleases%40thread.tacv2";
    private const string Service = "https://smba.trafficmanager.net/teams/v3/conversations";
    private const string SignedIn = "{\"token_type\":\"Bearer\",\"expires_in\":3600,\"access_token\":\"token-1\"}";
    private static readonly TeamsMessageRequest Hello = new() { Text = "hello" };

    [Fact]
    public async Task ChannelMessageCanBeAnsweredChangedAndDeleted() {
        var handler = new Handler((200, SignedIn), (201, "{\"id\":\"100\"}"), (201, "{\"id\":\"200\"}"), (200, "{\"id\":\"200\"}"), (200, ""));
        using var client = Connect(handler);

        var sent = await client.SendAsync(Hello, TeamsMessageTarget.ForChannel(Channel), Token);
        var reply = await client.ReplyAsync(Hello, sent.Reference!, Token);
        var update = await client.UpdateAsync(Hello, reply.Reference!, Token);
        var delete = await client.DeleteAsync(sent.Reference!, Token);

        Assert.All(new[] { sent, reply, update, delete }, result => Assert.True(result.IsSuccess));
        Assert.Equal(new[] {
            $"POST https://login.microsoftonline.com/{TenantId}/oauth2/v2.0/token",
            $"POST {Service}/{EscapedChannel}/activities",
            $"POST {Service}/{EscapedChannel}%3Bmessageid%3D100/activities",
            $"PUT {Service}/{EscapedChannel}%3Bmessageid%3D100/activities/200",
            $"DELETE {Service}/{EscapedChannel}%3Bmessageid%3D100/activities/100"
        }, handler.Requests.Select(request => $"{request.Method} {request.Address}"));
        Assert.Contains("client_secret=s%2Bcret", handler.Requests[0].Body);
        Assert.Contains("scope=https%3A%2F%2Fapi.botframework.com%2F.default", handler.Requests[0].Body);
        Assert.Null(handler.Requests[0].Authorization);
        Assert.All(handler.Requests.Skip(1), request => Assert.Equal("Bearer token-1", request.Authorization));
        Assert.Equal(Channel, reply.Reference!.ConversationId);
        Assert.Equal("100", reply.Reference.ThreadId);
    }

    [Fact]
    public async Task DirectMessageOpensTheConversationFirst() {
        var handler = new Handler((200, SignedIn), (201, "{\"id\":\"a:personal\"}"), (201, "{\"id\":\"100\"}"), (201, "{\"id\":\"101\"}"));
        using var client = Connect(handler);

        var sent = await client.SendAsync(Hello, TeamsMessageTarget.ForUser(UserId), Token);
        await client.ReplyAsync(Hello, sent.Reference!, Token);

        using var opened = JsonDocument.Parse(handler.Requests[1].Body);
        Assert.Equal(Service, handler.Requests[1].Address);
        Assert.Equal("28:" + AppId, opened.RootElement.GetProperty("bot").GetProperty("id").GetString());
        Assert.Equal(UserId, opened.RootElement.GetProperty("members")[0].GetProperty("id").GetString());
        Assert.Equal(TenantId, opened.RootElement.GetProperty("tenantId").GetString());
        Assert.Equal($"{Service}/a%3Apersonal/activities", handler.Requests[2].Address);
        Assert.Equal($"{Service}/a%3Apersonal/activities/100", handler.Requests[3].Address);
        Assert.Equal(MessageConversationKind.DirectMessage, sent.Reference!.ConversationKind);
    }

    [Fact]
    public async Task AnswerToAReceivedChannelMessageStaysInItsThread() {
        var handler = new Handler((200, SignedIn), (201, "{\"id\":\"300\"}"));
        using var client = Connect(handler);

        // Teams adds the thread to the conversation of received messages.
        var reply = await client.ReplyAsync(Hello, new MessageReference(MessageProviders.Teams, "200") {
            ConversationId = Channel + ";messageid=100"
        }, Token);

        Assert.Equal($"{Service}/{EscapedChannel}%3Bmessageid%3D100/activities", handler.Requests[1].Address);
        Assert.Equal(Channel, reply.Reference!.ConversationId);
    }

    [Fact]
    public async Task OlderGroupChatIsNotMistakenForAChannel() {
        const string shared = "19:shared@thread.skype";
        var handler = new Handler((200, SignedIn), (201, "{\"id\":\"100\"}"), (200, ""), (200, ""), (201, "{\"id\":\"200\"}"), (200, ""));
        using var client = Connect(handler);

        var chat = await client.SendAsync(Hello, TeamsMessageTarget.ForChat(shared), Token);
        await client.DeleteAsync(chat.Reference!, Token);
        await client.DeleteAsync(new MessageReference(MessageProviders.Teams, "150") {
            ConversationId = shared, ConversationKind = MessageConversationKind.GroupChat
        }, Token);
        var channel = await client.SendAsync(Hello, TeamsMessageTarget.ForChannel(shared), Token);
        await client.DeleteAsync(channel.Reference!, Token);

        Assert.EndsWith("/19%3Ashared%40thread.skype/activities/100", handler.Requests[2].Address);
        Assert.EndsWith("/19%3Ashared%40thread.skype/activities/150", handler.Requests[3].Address);
        Assert.EndsWith("/19%3Ashared%40thread.skype%3Bmessageid%3D200/activities/200", handler.Requests[5].Address);
    }

    [Fact]
    public async Task RefusedTokenIsReplacedOnTheNextRequest() {
        var handler = new Handler(
            (200, SignedIn), (401, "{}"),
            (200, SignedIn.Replace("token-1", "token-2")),
            (403, "{\"error\":{\"code\":\"ForbiddenOperationException\",\"message\":\"private text\"}}"));
        using var client = Connect(handler);
        var target = TeamsMessageTarget.ForChannel(Channel);

        var first = await client.SendAsync(Hello, target, Token);
        var second = await client.SendAsync(Hello, target, Token);

        Assert.Equal(MessageErrorKind.Authentication, first.ErrorKind);
        Assert.Equal("Bearer token-2", handler.Requests[3].Authorization);
        Assert.Equal(MessageErrorKind.Authorization, second.ErrorKind);
        Assert.Equal("ForbiddenOperationException", second.ProviderCode);
        Assert.Contains("installed", second.ErrorMessage);
        Assert.DoesNotContain("private text", second.ErrorMessage);
    }

    [Fact]
    public async Task RefusedSignInNamesTheErrorWithoutItsDescription() {
        var handler = new Handler((401,
            "{\"error\":\"invalid_client\",\"error_description\":\"AADSTS7000215: Invalid client secret provided for app 'private'.\"}"));
        using var client = Connect(handler);

        var exception = await Assert.ThrowsAsync<MessageDeliveryException>(() =>
            client.SendAsync(Hello, TeamsMessageTarget.ForChannel(Channel), Token));

        Assert.Equal(MessageErrorKind.Authentication, exception.Kind);
        Assert.Equal("AADSTS7000215", exception.ProviderCode);
        Assert.DoesNotContain("private", exception.Message);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task GovernmentCloudUsesItsOwnSignInAndTokenProviderReplacesIt() {
        var government = new Uri("https://smba.infra.gov.teams.microsoft.us/teams");
        var handler = new Handler((200, SignedIn), (201, "{\"id\":\"1\"}"), (201, "{\"id\":\"2\"}"));
        using var httpClient = new HttpClient(handler);
        using var withSecret = new TeamsClient(TeamsConnection.ForClientSecret(AppId, "secret", TenantId, government), httpClient);
        using var withProvider = new TeamsClient(
            TeamsConnection.ForTokenProvider(AppId, _ => Task.FromResult("own-token"), TenantId, government), httpClient);

        await withSecret.SendAsync(Hello, TeamsMessageTarget.ForChannel(Channel), Token);
        await withProvider.SendAsync(Hello, TeamsMessageTarget.ForChannel(Channel), Token);

        Assert.StartsWith("https://login.microsoftonline.us/", handler.Requests[0].Address);
        Assert.Contains("api.botframework.us", handler.Requests[0].Body);
        Assert.StartsWith("https://smba.infra.gov.teams.microsoft.us/teams/v3/", handler.Requests[1].Address);
        Assert.Equal("Bearer own-token", handler.Requests[2].Authorization);
    }

    [Theory]
    [InlineData("https://example.com/teams/")]
    [InlineData("https://smba.trafficmanager.net.example.com/teams/")]
    [InlineData("http://smba.trafficmanager.net/teams/")]
    public void TokenIsOnlySentToMicrosoft(string address) =>
        Assert.Throws<ArgumentException>(() =>
            TeamsConnection.ForClientSecret(AppId, "secret", TenantId, new Uri(address)));

    [Fact]
    public void ChannelLinkIsAcceptedAndAnEmailAddressIsExplained() {
        var target = TeamsMessageTarget.ForChannel(
            $"https://teams.microsoft.com/l/channel/{EscapedChannel}/Releases?groupId={UserId}&tenantId={TenantId}");

        Assert.Equal(Channel, target.ConversationId);
        var exception = Assert.Throws<ArgumentException>(() => TeamsMessageTarget.ForUser("anna@example.com"));
        Assert.Contains("object identifier", exception.Message);
    }

    [Fact]
    public async Task SharedCardUsesTheBotForReplies() {
        var handler = new Handler((200, SignedIn), (201, "{\"id\":\"100\"}"), (201, "{\"id\":\"200\"}"));
        using var client = Connect(handler);
        var destination = new TeamsDestination(TeamsMessageTarget.ForChannel(Channel), "Releases", client);

        var sent = await MessageBroadcaster.SendAsync(new MessageCard { Title = "Started" }, new[] { destination }, Token);
        var replies = await MessageBroadcaster.ReplyAsync(new MessageCard { Title = "Finished" }, sent, Token);

        Assert.True(replies[0].IsSuccess);
        Assert.Contains("messageid%3D100", handler.Requests[2].Address);
        Assert.Throws<ArgumentException>(() => new TeamsDestination(TeamsMessageTarget.ForChannel(Channel)));
    }

    [Fact]
    public async Task ApprovalButtonsCarryTheRequestAndNeedABot() {
        var approval = new TeamsApproval("deploy-42", new MessageCard { Title = "Deploy?" }) { CommentLabel = "Comment" };
        var message = approval.ToTeamsMessage();
        using var json = JsonDocument.Parse(TeamsJsonSerializer.SerializeCard(message.AdaptiveCard!));
        var actions = json.RootElement.GetProperty("actions");

        Assert.Equal("1.4", json.RootElement.GetProperty("version").GetString());
        Assert.Equal("Action.Execute", actions[0].GetProperty("type").GetString());
        Assert.Equal(TeamsApproval.ApproveVerb, actions[0].GetProperty("verb").GetString());
        Assert.Equal("deploy-42", actions[1].GetProperty("data").GetProperty(TeamsApproval.RequestIdKey).GetString());
        Assert.Contains(json.RootElement.GetProperty("body").EnumerateArray(),
            element => element.GetProperty("type").GetString() == "Input.Text");

        var decided = TeamsJsonSerializer.Serialize(approval.ToDecidedMessage("Approved by Anna", approved: true, "Go"));
        Assert.DoesNotContain("Action.Execute", decided);
        Assert.Contains("Approved by Anna", decided);

        var handler = new Handler();
        using var webhook = new TeamsClient(new HttpClient(handler));
        await Assert.ThrowsAsync<ArgumentException>(() => webhook.SendAsync(
            message, TeamsMessageTarget.ForWorkflowWebhook(new Uri("https://example.test/secret")), Token));
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task RefreshInANestedCardNeedsABot() {
        var card = new TeamsAdaptiveCard();
        card.Actions.Add(new TeamsAdaptiveShowCardAction {
            Title = "Details",
            Card = new TeamsAdaptiveCard {
                Refresh = new TeamsAdaptiveRefresh(new TeamsAdaptiveExecuteAction { Verb = "refresh" })
            }
        });
        using var json = JsonDocument.Parse(TeamsJsonSerializer.SerializeCard(card));
        using var webhook = new TeamsClient(new HttpClient(new Handler()));

        Assert.Equal("1.4", json.RootElement.GetProperty("version").GetString());
        await Assert.ThrowsAsync<ArgumentException>(() => webhook.SendAsync(
            new TeamsMessageRequest { AdaptiveCard = card },
            TeamsMessageTarget.ForWorkflowWebhook(new Uri("https://example.test/secret")), Token));
    }

    [Fact]
    public void InputsAndRefreshFollowTheCardSchema() {
        var card = new TeamsAdaptiveCard {
            Refresh = new TeamsAdaptiveRefresh(new TeamsAdaptiveExecuteAction { Verb = "refresh" }) { UserIds = { "29:anna" } }
        };
        card.Body.Add(new TeamsAdaptiveChoiceInput {
            Id = "server", Label = "Server", Required = true, ErrorMessage = "Choose", Multiple = true, Expanded = true,
            Choices = { new TeamsAdaptiveChoice("Web", "WEB01"), new TeamsAdaptiveChoice("Database", "SQL01") },
            SelectedValues = { "WEB01", "SQL01" }
        });
        card.Body.Add(new TeamsAdaptiveToggleInput { Id = "notify", Title = "Notify", Checked = true });
        card.Body.Add(new TeamsAdaptiveDateInput { Id = "day", Minimum = new DateTime(2027, 1, 2, 23, 0, 0) });
        card.Actions.Add(new TeamsAdaptiveExecuteAction { Title = "Cancel", Verb = "cancel", IgnoreInputs = true });

        using var json = JsonDocument.Parse(TeamsJsonSerializer.SerializeCard(card));
        var root = json.RootElement;
        var body = root.GetProperty("body");

        Assert.Equal("refresh", root.GetProperty("refresh").GetProperty("action").GetProperty("verb").GetString());
        Assert.Equal("29:anna", root.GetProperty("refresh").GetProperty("userIds")[0].GetString());
        Assert.Equal("WEB01,SQL01", body[0].GetProperty("value").GetString());
        Assert.True(body[0].GetProperty("isRequired").GetBoolean());
        Assert.True(body[0].GetProperty("isMultiSelect").GetBoolean());
        Assert.Equal("true", body[1].GetProperty("value").GetString());
        Assert.Equal("2027-01-02", body[2].GetProperty("min").GetString());
        Assert.Equal("none", root.GetProperty("actions")[0].GetProperty("associatedInputs").GetString());

        card.Body.Add(new TeamsAdaptiveTextInput());
        Assert.Throws<ArgumentException>(() => TeamsJsonSerializer.SerializeCard(card));
    }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private static TeamsClient Connect(Handler handler) =>
        new(TeamsConnection.ForClientSecret(AppId, "s+cret", TenantId), new HttpClient(handler));

    private sealed class Handler : HttpMessageHandler {
        private readonly Queue<(int Status, string Body)> _responses;

        public Handler(params (int Status, string Body)[] responses) => _responses = new(responses);

        public List<(string Method, string Address, string? Authorization, string Body)> Requests { get; } = new();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
            Requests.Add((request.Method.Method, request.RequestUri!.AbsoluteUri, request.Headers.Authorization?.ToString(),
                request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken)));
            var (status, body) = _responses.Dequeue();
            return new HttpResponseMessage((HttpStatusCode)status) {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };
        }
    }
}
