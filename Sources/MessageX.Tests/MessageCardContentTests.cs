using System.Net;
using System.Text;
using System.Text.Json;
using MessageX.Discord;
using MessageX.Slack;

namespace MessageX.Tests;

/// <summary>Mentions, tables, files, and ready-made cards across providers.</summary>
public class MessageCardContentTests {
    private static readonly SlackMessageTarget SlackWebhook =
        SlackMessageTarget.ForIncomingWebhook(new Uri("https://hooks.slack.com/services/T0/B0/test"));
    private static readonly DiscordMessageTarget DiscordChannel = DiscordMessageTarget.ForChannel("123456789012345678");

    [Fact]
    public void MentionsNotifyKnownPeopleAndNameTheOthers() {
        var card = new MessageCard { Title = "Disk is full" };
        card.Mentions.Add(new MessageCardMention("@Anna Nowak") {
            TeamsUserId = "anna@example.test", SlackId = "U012AB3CD", DiscordUserId = "111111111111111111"
        });
        card.Mentions.Add(new MessageCardMention("Ops") { SlackId = "S012AB3CD", DiscordRoleId = "222222222222222222" });
        card.Mentions.Add(new MessageCardMention("everyone"));

        var teams = card.ToTeamsMessage().AdaptiveCard!;
        Assert.Equal("<at>Anna Nowak</at> @Ops @everyone", ((TeamsAdaptiveTextBlock)teams.Body[1]).Text);
        var teamsMention = Assert.Single(teams.Mentions);
        Assert.Equal(("<at>Anna Nowak</at>", "anna@example.test"), (teamsMention.Text, teamsMention.UserId));

        var slack = card.ToSlackMessage();
        Assert.Equal("<@U012AB3CD> <!subteam^S012AB3CD>", ((SlackSectionBlock)slack.Blocks[1]).Text!.Text);
        Assert.Equal(("@everyone", SlackTextStyle.PlainText),
            (((SlackSectionBlock)slack.Blocks[2]).Text!.Text, ((SlackSectionBlock)slack.Blocks[2]).Text!.Style));

        using var discord = JsonDocument.Parse(DiscordJsonSerializer.Serialize(card.ToDiscordMessage(), DiscordChannel));
        Assert.Equal("<@111111111111111111> <@&222222222222222222> @everyone", discord.RootElement.GetProperty("content").GetString());
        var allowed = discord.RootElement.GetProperty("allowed_mentions");
        Assert.Empty(allowed.GetProperty("parse").EnumerateArray());
        Assert.Equal("111111111111111111", allowed.GetProperty("users")[0].GetString());
        Assert.Equal("222222222222222222", allowed.GetProperty("roles")[0].GetString());
    }

    [Fact]
    public void InvalidMentionsAreRejectedBeforeSending() {
        Assert.Throws<ArgumentException>(() => CardWith(new MessageCardMention("Anna") { SlackId = "!channel" }).Prepare());
        Assert.Throws<ArgumentException>(() => CardWith(new MessageCardMention("Anna") { DiscordUserId = "@everyone" }).Prepare());
        Assert.Throws<ArgumentException>(() => CardWith(new MessageCardMention("Anna"), new MessageCardMention("@anna")).Prepare());

        static MessageCard CardWith(params MessageCardMention[] mentions) {
            var card = new MessageCard { Title = "Hello" };
            foreach (var mention in mentions) {
                card.Mentions.Add(mention);
            }
            return card;
        }
    }

    [Fact]
    public void TablesKeepTheirContentInEveryProvider() {
        var card = new MessageCard {
            Title = "Services",
            Table = new MessageCardTable("Server", "Status").AddRow("web_01", "OK").AddRow("sql`01", null)
        };

        var teams = card.ToTeamsMessage().AdaptiveCard!.Body.OfType<TeamsAdaptiveTable>().Single();
        Assert.Equal(@"web\_01", ((TeamsAdaptiveTextBlock)teams.Rows[1].Cells[0].Items[0]).Text);

        using var slack = JsonDocument.Parse(SlackJsonSerializer.Serialize(card.ToSlackMessage(), SlackWebhook));
        var rows = slack.RootElement.GetProperty("blocks")[1].GetProperty("rows");
        Assert.Equal(new[] { "Server|Status", "web_01|OK", "sql`01|-" }, rows.EnumerateArray().Select(row =>
            string.Join("|", row.EnumerateArray().Select(cell => cell.GetProperty("text").GetString()))));

        Assert.Equal(
            "```\nServer  Status\n------  ------\nweb_01  OK\nsql'01  -\n```",
            card.ToDiscordMessage().Embeds[0].Description);
    }

    [Fact]
    public void LongTablesSayHowManyRowsAreMissing() {
        var table = new MessageCardTable("Name", "Description");
        for (var index = 0; index < 100; index++) {
            table.AddRow($"item {index}", new string('x', 200));
        }
        var card = new MessageCard { Title = "Items", Table = table };

        // Senders prepare a card more than once, so the count has to stay correct.
        Assert.Equal(70, card.Prepare().Prepare().Table!.OmittedRows);
        var discord = card.ToDiscordMessage().Embeds[0].Description!;
        var shown = discord.Split('\n').Count(line => line.StartsWith("item ", StringComparison.Ordinal));
        Assert.InRange(shown, 1, 30);
        Assert.EndsWith($"\u2026and {100 - shown} more rows", discord);
        Assert.All(discord.Split('\n'), line => Assert.InRange(line.Length, 0, 56));
    }

    [Theory]
    [InlineData("\u30b5")]
    [InlineData("\U0001F6A8")]
    [InlineData("*")]
    [InlineData("&")]
    [InlineData("\"")]
    public void LargestCardsFitTeams(string filler) {
        string Text(int length) => string.Concat(Enumerable.Repeat(filler, length));
        var card = new MessageCard { Title = Text(500), Text = Text(5000), Footer = Text(500), Table = new MessageCardTable("A", "B", "C", "D", "E", "F") };
        for (var index = 0; index < MessageCard.MaximumFacts; index++) {
            card.Facts.Add(new MessageCardFact(Text(100), Text(500)));
        }
        for (var index = 0; index < 50; index++) {
            card.Table.AddRow(Enumerable.Repeat(Text(40), 6).ToArray());
        }

        Assert.InRange(Encoding.UTF8.GetByteCount(TeamsJsonSerializer.Serialize(card.ToTeamsMessage())), 1, 28 * 1024);
        Assert.NotEmpty(SlackJsonSerializer.Serialize(card.ToSlackMessage(), SlackWebhook));
        var discord = card.ToDiscordMessage();
        Assert.NotEmpty(DiscordJsonSerializer.Serialize(discord, DiscordChannel));
        // Discord either shows the first rows and counts the others, or says that the table is missing.
        Assert.Matches("and [0-9]+ more rows|table with 50 rows did not fit", discord.Embeds[0].Description + discord.Content);
    }

    [Fact]
    public async Task SlackBotUploadsFilesIntoTheThreadOfTheCard() {
        var handler = new SlackApi();
        var result = await SendFiles(handler);

        Assert.True(result.IsSuccess, result.ErrorMessage);
        Assert.DoesNotContain("Not attached", handler.Bodies["chat.postMessage"].Single());
        Assert.Equal(2, handler.Bodies["files.completeUploadExternal"].Count);
        Assert.All(handler.Bodies["files.completeUploadExternal"], body => Assert.Contains("1767323045.000100", Uri.UnescapeDataString(body)));
    }

    [Fact]
    public async Task FailedUploadReportsThatTheCardWasDelivered() {
        var handler = new SlackApi { RejectUploads = true };
        var result = await SendFiles(handler);

        Assert.False(result.IsSuccess);
        Assert.StartsWith("The message was delivered, but the file 'a.log' was not.", result.ErrorMessage);
        Assert.Equal("1767323045.000100", result.Reference!.MessageId);
        Assert.Single(handler.Bodies["chat.postMessage"]);
    }

    [Fact]
    public void WebhooksWithoutFileSupportNameTheMissingFiles() {
        var card = CardWithFiles();

        Assert.Contains("Not attached here: a.log, b.csv", TeamsJsonSerializer.Serialize(card.ToTeamsMessage()));
        Assert.Contains("Not attached here: a.log, b.csv", SlackJsonSerializer.Serialize(card.ToSlackMessage(), SlackWebhook));
        Assert.Equal(new[] { "a.log", "b.csv" }, card.ToDiscordMessage().Attachments.Select(file => file.FileName));
    }

    [Fact]
    public void ResolvedAlertShowsDurationAndRecovery() {
        var started = new DateTimeOffset(2026, 1, 1, 22, 30, 0, TimeSpan.Zero);
        var card = new MessageAlert {
            Title = "Disk has space again", Severity = MessageSeverity.Critical, Affected = "SQL01",
            StartedAt = started, ResolvedAt = started.AddHours(26).AddMinutes(5)
        }.ToCard();

        Assert.Equal(MessageSeverity.Resolved, card.Severity);
        Assert.Equal(started.AddHours(26).AddMinutes(5), card.Timestamp);
        Assert.Equal(new[] { "SQL01", "1 d 2 h 5 min" }, card.Facts.Select(fact => fact.Value));
    }

    [Theory]
    [InlineData(1, 2, 3, MessageSeverity.Error)]
    [InlineData(0, 2, 3, MessageSeverity.Warning)]
    [InlineData(0, null, 3, MessageSeverity.Success)]
    [InlineData(null, null, null, MessageSeverity.None)]
    public void ReportCountsDecideTheSeverity(int? failed, int? warnings, int? passed, MessageSeverity expected) =>
        Assert.Equal(expected, new MessageReport {
            Title = "Backup", Failed = failed, Warnings = warnings, Passed = passed
        }.ToCard().Severity);

    [Fact]
    public void ReleaseListsBreakingChangesFirst() {
        var release = new MessageRelease { Product = "Contoso", Version = "2.0.0", Changes = { "Faster" }, BreakingChanges = { "New config" } };
        Assert.Equal("Breaking changes\n\u2022 New config\n\nWhat's new\n\u2022 Faster", release.ToCard().Text);
    }

    private static MessageCard CardWithFiles() {
        var card = new MessageCard { Title = "Build log" };
        card.Files.Add(MessageCardFile.FromText("a.log", "failed"));
        card.Files.Add(MessageCardFile.FromText("b.csv", "a,b"));
        return card;
    }

    private static async Task<MessageDeliveryResult> SendFiles(SlackApi handler) {
        using var http = new HttpClient(handler);
        var client = new SlackClient(SlackConnection.ForBotToken("xoxb-test"), http);
        var destination = new SlackDestination(SlackMessageTarget.ForConversation("C0123456789"), client: client);
        return await destination.SendAsync(CardWithFiles(), TestContext.Current.CancellationToken);
    }

    private sealed class SlackApi : HttpMessageHandler {
        public Dictionary<string, List<string>> Bodies { get; } = new();
        public bool RejectUploads { get; set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
            var method = request.RequestUri!.Segments.Last();
            if (!Bodies.TryGetValue(method, out var bodies)) {
                Bodies[method] = bodies = new List<string>();
            }
            bodies.Add(request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken));
            var json = method switch {
                "chat.postMessage" => """{"ok":true,"channel":"C0123456789","ts":"1767323045.000100"}""",
                "files.getUploadURLExternal" when RejectUploads => """{"ok":false,"error":"missing_scope"}""",
                "files.getUploadURLExternal" => """{"ok":true,"upload_url":"https://files.slack.com/upload/v1/x","file_id":"F0123456789"}""",
                "files.completeUploadExternal" => """{"ok":true,"files":[{"id":"F0123456789"}]}""",
                _ => "OK"
            };
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
        }
    }
}
