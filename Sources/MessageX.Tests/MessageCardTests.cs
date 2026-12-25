using System.Text.Json;
using MessageX.Discord;
using MessageX.Slack;

namespace MessageX.Tests;

public class MessageCardTests {
    private static readonly SlackMessageTarget SlackTarget =
        SlackMessageTarget.ForIncomingWebhook(new Uri("https://hooks.slack.com/services/T0/B0/test"));
    private static readonly DiscordMessageTarget DiscordTarget = DiscordMessageTarget.ForIncomingWebhook(
        new Uri("https://discord.com/api/webhooks/123456789012345678/" + new string('a', 20)));

    [Fact]
    public void EveryProviderRendersTheSameContent() {
        var card = new MessageCard {
            Severity = MessageSeverity.Error,
            Title = "Build 42 failed",
            Text = "Two tests failed.",
            ImageUrl = new Uri("https://example.test/chart.png"),
            Footer = "Release pipeline",
            Timestamp = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero)
        };
        card.Facts.Add(new MessageCardFact("Branch", "main"));
        card.Links.Add(new MessageCardLink("Open build", new Uri("https://example.test/42")));

        using var teams = JsonDocument.Parse(TeamsJsonSerializer.Serialize(card.ToTeamsMessage()));
        using var slack = JsonDocument.Parse(SlackJsonSerializer.Serialize(card.ToSlackMessage(), SlackTarget));
        using var discord = JsonDocument.Parse(DiscordJsonSerializer.Serialize(card.ToDiscordMessage(), DiscordTarget));

        var content = teams.RootElement.GetProperty("attachments")[0].GetProperty("content");
        Assert.Equal("attention", content.GetProperty("body")[0].GetProperty("style").GetString());
        Assert.Contains("{{DATE(2026-01-02T03:04:05Z,SHORT)}}", content.ToString());
        Assert.Equal("https://example.test/42", content.GetProperty("actions")[0].GetProperty("url").GetString());

        Assert.Equal(
            new[] { "header", "section", "section", "image", "actions", "context" },
            slack.RootElement.GetProperty("blocks").EnumerateArray().Select(b => b.GetProperty("type").GetString()));
        Assert.Contains("<!date^1767323045^", slack.RootElement.GetProperty("blocks")[5].GetProperty("elements")[1]
            .GetProperty("text").GetString());

        var embed = discord.RootElement.GetProperty("embeds")[0];
        Assert.Equal(0xD13438, embed.GetProperty("color").GetInt32());
        Assert.Equal("main", embed.GetProperty("fields")[0].GetProperty("value").GetString());
        foreach (var json in new[] { teams, slack, discord }) {
            var text = json.RootElement.ToString();
            Assert.Contains("Build 42 failed", text);
            Assert.Contains("Two tests failed.", text);
            Assert.Contains("Release pipeline", text);
            Assert.Contains("https://example.test/chart.png", text);
        }
    }

    [Fact]
    public void TextStaysLiteralInEveryProvider() {
        var card = new MessageCard { Title = "app_pool_01", Text = "*not bold* <!channel>\n# not a heading https://example.test/a_b" };
        card.Facts.Add(new MessageCardFact("host_name", "srv_01_a"));

        var teams = card.ToTeamsMessage().AdaptiveCard!;
        Assert.Equal(@"app\_pool\_01", ((TeamsAdaptiveTextBlock)((TeamsAdaptiveContainer)teams.Body[0]).Items[0]).Text);
        Assert.Equal(@"srv\_01\_a", ((TeamsAdaptiveFactSet)teams.Body[2]).Facts[0].Value);

        var slack = card.ToSlackMessage();
        Assert.Contains("&lt;!channel&gt;", slack.Text);
        Assert.Equal(SlackTextStyle.PlainText, ((SlackSectionBlock)slack.Blocks[1]).Text!.Style);
        Assert.All(((SlackSectionBlock)slack.Blocks[2]).Fields, field => Assert.Equal(SlackTextStyle.PlainText, field.Style));

        var embed = card.ToDiscordMessage().Embeds[0];
        Assert.Equal("\\*not bold\\* \\<!channel>\n\\# not a heading https://example.test/a_b", embed.Description);
        Assert.Equal(@"app\_pool\_01", embed.Title);
    }

    [Theory]
    [InlineData("-", @"\-")]
    [InlineData("- one\n + two", "\\- one\n\n \\+ two")]
    [InlineData("1. one\n12) two", "1\\. one\n\n12\\) two")]
    [InlineData("-5 of 1.5 and 2 - 1", "-5 of 1.5 and 2 - 1")]
    public void TeamsDoesNotTurnTextIntoLists(string text, string expected) =>
        Assert.Equal(expected, TeamsCardRenderer.EscapeText(text));

    [Theory]
    [InlineData('x')]
    [InlineData('*')]
    [InlineData('\n')]
    [InlineData('&')]
    public void OversizedCardsAreShortenedToFitEveryProvider(char filler) {
        var noise = "a" + new string(filler, 5000) + "z";
        var card = new MessageCard { Severity = MessageSeverity.Critical, Title = noise, Text = noise, Footer = noise };
        for (var index = 0; index < MessageCard.MaximumFacts; index++) {
            card.Facts.Add(new MessageCardFact(noise, noise));
        }
        for (var index = 0; index < MessageCard.MaximumLinks; index++) {
            card.Links.Add(new MessageCardLink(noise, new Uri($"https://example.test/{index}")));
        }

        // The serializers run the provider validators, which enforce the documented payload limits.
        Assert.NotEmpty(TeamsJsonSerializer.Serialize(card.ToTeamsMessage()));
        Assert.NotEmpty(SlackJsonSerializer.Serialize(card.ToSlackMessage(), SlackTarget));
        Assert.NotEmpty(DiscordJsonSerializer.Serialize(card.ToDiscordMessage(), DiscordTarget));
        Assert.EndsWith("\u2026", card.Prepare().Text);
    }

    [Fact]
    public void ShortenDoesNotSplitSurrogatePairs() {
        Assert.Equal("a\u2026", MessageCard.Shorten("a\U0001F6A8bc", 3));
        Assert.Equal("a\U0001F6A8\u2026", MessageCard.Shorten("a\U0001F6A8bc", 4));
    }

    [Fact]
    public void PrepareRejectsCardsThatCannotBeDelivered() {
        Assert.Throws<ArgumentException>(() => new MessageCard { Severity = MessageSeverity.Error }.Prepare());
        Assert.Throws<ArgumentException>(() => new MessageCardLink("Open", new Uri("http://example.test")));
        var card = new MessageCard { Title = "Facts" };
        for (var index = 0; index <= MessageCard.MaximumFacts; index++) {
            card.Facts.Add(new MessageCardFact("Label", "Value"));
        }
        Assert.Throws<ArgumentException>(() => card.Prepare());
    }

    [Fact]
    public async Task BroadcastReportsFailuresWithoutStoppingOtherDestinations() {
        var good = new FakeDestination("good", () => new TeamsDeliveryResult { IsSuccess = true });
        var rejected = new FakeDestination("rejected", () => new TeamsDeliveryResult {
            ErrorKind = MessageErrorKind.RateLimited, ErrorMessage = "Slow down."
        });
        var broken = new FakeDestination("broken", () => throw new InvalidOperationException("https://secret.test/token"));

        var results = await MessageBroadcaster.SendAsync(
            new MessageCard { Title = "Hello" }, new[] { broken, rejected, good }, TestContext.Current.CancellationToken);

        Assert.Equal(new[] { "broken", "rejected", "good" }, results.Select(result => result.Destination.Name));
        Assert.Equal(new[] { false, false, true }, results.Select(result => result.IsSuccess));
        Assert.DoesNotContain("secret", results[0].ErrorMessage);
        Assert.Equal(MessageErrorKind.RateLimited, results[1].ErrorKind);
    }

    [Fact]
    public void DiscordShowsLinksThatDoNotFitAButtonInTheText() {
        var longUrl = new Uri("https://example.com/report?signature=" + new string('a', 600));
        var card = new MessageCard { Title = "Report ready" };
        card.Links.Add(new MessageCardLink("Signed report", longUrl));
        card.Links.Add(new MessageCardLink("Runbook", new Uri("https://example.com/runbook")));

        var message = card.ToDiscordMessage();

        Assert.Equal($"[Signed report](<{longUrl.AbsoluteUri}>)", message.Embeds.Single().Description);
        var row = Assert.IsType<DiscordActionRow>(message.Components.Single());
        Assert.Equal("Runbook", Assert.IsType<DiscordButton>(row.Components.Single()).Label);
    }

    [Fact]
    public void LongestLinksFactsAndTextStillFitDiscord() {
        var card = new MessageCard {
            Severity = MessageSeverity.Critical, Title = new string('*', 500),
            Text = new string('*', 9000), Footer = new string('f', 500)
        };
        for (var index = 0; index < MessageCard.MaximumFacts; index++) {
            card.Facts.Add(new MessageCardFact(new string('_', 100), new string('*', 2000)));
        }
        for (var index = 0; index < 3; index++) {
            card.Links.Add(new MessageCardLink(new string('*', 200), new Uri("https://example.com/" + new string('a', 660))));
        }

        var message = card.ToDiscordMessage();

        // Serializing applies every Discord limit.
        DiscordJsonSerializer.Serialize(message, DiscordMessageTarget.ForChannel("123456789012345678"));
        Assert.Equal(4, message.Embeds.Single().Description!.Split(new[] { "](<https://example.com/" }, StringSplitOptions.None).Length);
        Assert.Equal(MessageCard.MaximumFacts, message.Embeds.Single().Fields.Count);
    }

    [Fact]
    public void LinkAddressesThatNoProviderCanCarryAreRejectedBeforeSending() {
        var card = new MessageCard { Title = "Report" };
        card.Links.Add(new MessageCardLink("Open", new Uri("https://example.com/" + new string('a', 2048))));
        Assert.Throws<ArgumentException>(() => card.Prepare());
    }

    [Fact]
    public async Task BroadcastSendsNothingWhenTheCardIsInvalid() {
        var destination = new FakeDestination("good", () => new TeamsDeliveryResult { IsSuccess = true });
        await Assert.ThrowsAsync<ArgumentException>(() => MessageBroadcaster.SendAsync(
            new MessageCard(), new[] { destination }, TestContext.Current.CancellationToken));
        Assert.Equal(0, destination.Calls);
    }

    [Fact]
    public void BotTargetsRequireAnAuthenticatedClient() {
        Assert.Throws<ArgumentException>(() => new SlackDestination(SlackMessageTarget.ForConversation("C0123456789")));
        Assert.Throws<ArgumentException>(() => new DiscordDestination(DiscordMessageTarget.ForChannel("123456789012345678")));
    }

    [Fact]
    public async Task FollowUpsReportDestinationsThatCannotDoThem() {
        var token = TestContext.Current.CancellationToken;
        var teams = new FakeDestination("teams", () => new TeamsDeliveryResult { IsSuccess = true });
        var failed = new FakeDestination("failed", () => new TeamsDeliveryResult(), MessageCapabilities.Update);
        var works = new FakeDestination("works", () => new TeamsDeliveryResult {
            IsSuccess = true, Reference = new MessageReference("test", "1")
        }, MessageCapabilities.Update);
        var sent = await MessageBroadcaster.SendAsync(new MessageCard { Title = "Down" }, new[] { teams, failed, works }, token);

        var updated = await MessageBroadcaster.UpdateAsync(new MessageCard { Title = "Back" }, sent, token);

        Assert.Equal(
            new[] { MessageErrorKind.Unsupported, MessageErrorKind.NotFound, MessageErrorKind.Unknown },
            updated.Select(result => result.ErrorKind));
        Assert.True(updated[2].IsSuccess);
        Assert.Equal(new[] { 1, 1, 2 }, new[] { teams.Calls, failed.Calls, works.Calls });
    }

    private sealed class FakeDestination : IMessageDestination {
        private readonly Func<MessageDeliveryResult> _send;

        public FakeDestination(string name, Func<MessageDeliveryResult> send,
            MessageCapabilities capabilities = MessageCapabilities.Send) {
            Name = name;
            Capabilities = capabilities;
            _send = send;
        }

        public string Name { get; }
        public string Provider => MessageProviders.Teams;
        public MessageCapabilities Capabilities { get; }
        public int Calls { get; private set; }

        public Task<MessageDeliveryResult> ReplyAsync(
            MessageCard card, MessageReference reference, CancellationToken cancellationToken = default) => SendAsync(card, cancellationToken);
        public Task<MessageDeliveryResult> UpdateAsync(
            MessageCard card, MessageReference reference, CancellationToken cancellationToken = default) => SendAsync(card, cancellationToken);
        public Task<MessageDeliveryResult> DeleteAsync(
            MessageReference reference, CancellationToken cancellationToken = default) => SendAsync(null!, cancellationToken);

        public async Task<MessageDeliveryResult> SendAsync(MessageCard card, CancellationToken cancellationToken = default) {
            Calls++;
            await Task.Yield();
            return _send();
        }
    }
}
