using System.Text.Json;
using MessageX.Discord;
using MessageX.Slack;
using MessageX.Teams;

namespace MessageX.Tests;

public sealed class ProviderContentTests {
    private static readonly SlackMessageTarget SlackTarget = SlackMessageTarget.ForConversation("C0123456789");
    private static readonly DiscordMessageTarget DiscordBot = DiscordMessageTarget.ForChannel("123456789012345678");
    private static readonly DiscordMessageTarget DiscordWebhook = DiscordMessageTarget.ForIncomingWebhook(
        new Uri("https://discord.com/api/webhooks/123456789012345678/abcdefghijklmnopqrstuvwxyz"));

    [Theory]
    [InlineData(TeamsChartKind.Pie, "Chart.Pie", """[{"legend":"Mon","value":3,"color":"good"},{"legend":"Tue","value":5}]""")]
    [InlineData(TeamsChartKind.HorizontalBar, "Chart.HorizontalBar", """[{"x":"Mon","y":3,"color":"good"},{"x":"Tue","y":5}]""")]
    [InlineData(TeamsChartKind.Line, "Chart.Line", """[{"legend":"Passed","values":[{"x":"Mon","y":3},{"x":"Tue","y":5}]}]""")]
    public void TeamsChartUsesTheDataShapeOfItsKind(TeamsChartKind kind, string type, string data) {
        var chart = new TeamsAdaptiveChart { Kind = kind, Title = "Builds", Series = { new TeamsChartSeries {
            Name = "Passed", Points = { new("Mon", 3, TeamsChartColor.Good), new("Tue", 5) }
        } } };

        var card = RenderTeams(chart);

        Assert.Equal("1.5", card.GetProperty("version").GetString());
        var element = card.GetProperty("body")[0];
        Assert.Equal(type, element.GetProperty("type").GetString());
        Assert.True(element.GetProperty("showTitle").GetBoolean());
        Assert.Equal(data, element.GetProperty("data").GetRawText());
    }

    [Fact]
    public void TeamsStackedChartsKeepSeriesAndBarsApart() {
        var vertical = CreateTwoSeries(TeamsChartKind.StackedVerticalBar);
        var horizontal = CreateTwoSeries(TeamsChartKind.StackedHorizontalBar);

        var body = RenderTeams(vertical, horizontal).GetProperty("body");

        Assert.Equal("Chart.VerticalBar.Grouped", body[0].GetProperty("type").GetString());
        Assert.True(body[0].GetProperty("stacked").GetBoolean());
        // The horizontal chart lists bars first, so each day holds one value per series.
        Assert.Equal(
            """[{"title":"Mon","data":[{"legend":"Passed","value":3,"color":"good"},{"legend":"Failed","value":1}]},{"title":"Tue","data":[{"legend":"Passed","value":5,"color":"good"},{"legend":"Failed","value":0}]}]""",
            body[1].GetProperty("data").GetRawText());
    }

    [Fact]
    public void TeamsGaugeCodeAndBadgeUseTheirTeamsNames() {
        var body = RenderTeams(
            new TeamsAdaptiveGauge { Value = 0, Segments = { new TeamsGaugeSegment {
                Label = "Fine", Size = 80, Color = TeamsChartColor.Good
            } } },
            new TeamsAdaptiveCodeBlock { Code = "Get-Date\nGet-Host", Language = TeamsCodeLanguage.PowerShell, StartLine = 7 },
            new TeamsAdaptiveBadge { Text = "Passed", Style = TeamsBadgeStyle.Good, Size = TeamsBadgeSize.ExtraLarge, Tint = true })
            .GetProperty("body");

        Assert.Equal(
            """{"type":"Chart.Gauge","value":0,"min":0,"max":100,"segments":[{"legend":"Fine","size":80,"color":"good"}]}""",
            body[0].GetRawText());
        Assert.Equal(
            """{"type":"CodeBlock","codeSnippet":"Get-Date\nGet-Host","language":"PowerShell","startLineNumber":7}""",
            body[1].GetRawText());
        Assert.Equal(
            """{"type":"Badge","text":"Passed","style":"Good","size":"ExtraLarge","appearance":"Tint"}""",
            body[2].GetRawText());
    }

    [Fact]
    public void TeamsRejectsContentItWouldDrawWrong() {
        Assert.Throws<ArgumentException>(() => RenderTeams(new TeamsAdaptiveChart()));
        Assert.Throws<ArgumentException>(() => RenderTeams(CreateTwoSeries(TeamsChartKind.Pie)));
        Assert.Throws<ArgumentException>(() => RenderTeams(new TeamsAdaptiveChart {
            Kind = TeamsChartKind.Donut, Series = { new TeamsChartSeries { Points = { new("Mon", -1) } } }
        }));
        Assert.Throws<ArgumentException>(() => RenderTeams(new TeamsAdaptiveGauge { Value = 101 }));
        Assert.Throws<ArgumentException>(() => RenderTeams(new TeamsAdaptiveCodeBlock()));
        Assert.Throws<ArgumentException>(() => RenderTeams(new TeamsAdaptiveBadge()));
    }

    [Fact]
    public void SlackChartsAndMarkdownUseBlockKitShapes() {
        var blocks = RenderSlack(
            CreateSlackChart(SlackChartKind.Pie, "Jobs"),
            CreateSlackChart(SlackChartKind.Line, "Passed", "Failed"),
            new SlackMarkdownBlock { Text = "# Release\n- Faster" });

        Assert.Equal(
            """{"type":"data_visualization","title":"Builds","chart":{"type":"pie","segments":[{"label":"Mon","value":3},{"label":"Tue","value":5}]}}""",
            blocks[0].GetRawText());
        var line = blocks[1].GetProperty("chart");
        Assert.Equal("line", line.GetProperty("type").GetString());
        Assert.Equal("Failed", line.GetProperty("series")[1].GetProperty("name").GetString());
        Assert.Equal("""{"categories":["Mon","Tue"]}""", line.GetProperty("axis_config").GetRawText());
        Assert.Equal("""{"type":"markdown","text":"# Release\n- Faster"}""", blocks[2].GetRawText());
    }

    [Fact]
    public void SlackEnforcesChartAndMarkdownLimits() {
        var uneven = CreateSlackChart(SlackChartKind.Bar, "Passed", "Failed");
        uneven.Series[1].Points[0].Label = "Sun";
        Assert.Throws<ArgumentException>(() => RenderSlack(uneven));
        Assert.Throws<ArgumentException>(() => RenderSlack(CreateSlackChart(SlackChartKind.Pie, "One", "Two")));
        Assert.Throws<ArgumentException>(() => RenderSlack(Enumerable.Range(0, 3)
            .Select(static _ => (SlackBlock)CreateSlackChart(SlackChartKind.Bar, "Passed")).ToArray()));
        Assert.Throws<ArgumentException>(() => RenderSlack(
            new SlackMarkdownBlock { Text = new string('a', 7000) },
            new SlackMarkdownBlock { Text = new string('b', 7000) }));
        Assert.Throws<ArgumentException>(() => SlackMessageValidator.ValidateModal(new SlackModalView {
            CallbackId = "modal", Title = SlackTextObject.Plain("Chart"),
            Blocks = { CreateSlackChart(SlackChartKind.Bar, "Passed") }
        }));
    }

    [Fact]
    public void SlackMenusWriteTheirInitialChoice() {
        var elements = RenderSlack(new SlackActionsBlock { Elements = {
            new SlackSelectElement {
                ActionId = "environment", Placeholder = "Choose",
                Options = { new SlackOption("Test"), new SlackOption("Production", "prod") },
                InitialValues = { "prod" },
                Confirm = new SlackConfirmDialog { Title = "Switch?", Text = "This changes the target." }
            },
            new SlackSelectElement {
                ActionId = "reviewers", Source = SlackSelectSource.Users, Multiple = true, MaximumSelected = 2,
                InitialValues = { "U1", "U2" }
            },
            new SlackChoicesElement {
                ActionId = "checks", Multiple = true, Options = { new SlackOption("Backup") }, InitialValues = { "Backup" }
            },
            new SlackDatePickerElement {
                ActionId = "day", InitialValue = new DateTimeOffset(2026, 3, 1, 23, 30, 0, TimeSpan.FromHours(-8))
            }
        } })[0].GetProperty("elements");

        Assert.Equal("static_select", elements[0].GetProperty("type").GetString());
        Assert.Equal("prod", elements[0].GetProperty("initial_option").GetProperty("value").GetString());
        Assert.Equal("Cancel", elements[0].GetProperty("confirm").GetProperty("deny").GetProperty("text").GetString());
        Assert.Equal(
            """{"type":"multi_users_select","action_id":"reviewers","initial_users":["U1","U2"],"max_selected_items":2}""",
            elements[1].GetRawText());
        Assert.Equal("checkboxes", elements[2].GetProperty("type").GetString());
        Assert.Equal(1, elements[2].GetProperty("initial_options").GetArrayLength());
        Assert.Equal("""{"type":"datepicker","action_id":"day","initial_date":"2026-03-01"}""", elements[3].GetRawText());
    }

    [Fact]
    public void SlackRejectsMenusInPlacesThatDoNotSupportThem() {
        var overflow = new SlackOverflowElement { ActionId = "more", Options = { new SlackOption("Docs") {
            Url = new Uri("https://example.com/docs")
        } } };
        Assert.Equal("overflow", RenderSlack(CreateSection(overflow))[0].GetProperty("accessory").GetProperty("type").GetString());
        Assert.Throws<ArgumentException>(() => SlackMessageValidator.ValidateModal(new SlackModalView {
            CallbackId = "modal", Title = SlackTextObject.Plain("More"), Submit = SlackTextObject.Plain("OK"),
            Blocks = { new SlackInputBlock { Label = SlackTextObject.Plain("More"), Element = overflow } }
        }));
        Assert.Throws<ArgumentException>(() => RenderSlack(CreateSection(
            new SlackDatePickerElement { ActionId = "when", Kind = SlackDatePickerKind.DateTime })));
        Assert.Throws<ArgumentException>(() => RenderSlack(CreateSection(new SlackSelectElement {
            ActionId = "environment", Options = { new SlackOption("Test") }, InitialValues = { "Production" }
        })));
    }

    [Fact]
    public void DiscordLayoutUsesTheLayoutFlagAndUploadedFiles() {
        var message = CreateLayoutWithFile();

        using var json = JsonDocument.Parse(DiscordMessageRenderer.Render(message, DiscordBot));

        Assert.Equal(1 << 15, json.RootElement.GetProperty("flags").GetInt32());
        Assert.False(json.RootElement.TryGetProperty("content", out _));
        var container = json.RootElement.GetProperty("components")[0];
        Assert.Equal(17, container.GetProperty("type").GetInt32());
        Assert.Equal(0x2E8540, container.GetProperty("accent_color").GetInt32());
        var children = container.GetProperty("components");
        Assert.Equal(
            """{"type":9,"components":[{"type":10,"content":"# Release"}],"accessory":{"media":{"url":"https://example.com/logo.png"},"description":"Logo","type":11}}""",
            children[0].GetRawText());
        Assert.Equal("""{"type":14,"divider":true,"spacing":2}""", children[1].GetRawText());
        Assert.Equal("""{"type":13,"file":{"url":"attachment://SPOILER_build.log"}}""", children[2].GetRawText());
    }

    [Fact]
    public void DiscordLayoutUpdateClearsContentAndKeepsTheFlag() {
        var message = new DiscordMessageRequest { Components = { new DiscordTextDisplay("Done") } };

        using var json = JsonDocument.Parse(DiscordMessageRenderer.RenderUpdate(message, DiscordBot));

        Assert.Equal(1 << 15, json.RootElement.GetProperty("flags").GetInt32());
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("content").ValueKind);
        Assert.Equal(0, json.RootElement.GetProperty("embeds").GetArrayLength());
    }

    [Fact]
    public void DiscordRejectsLayoutsItWouldRefuse() {
        var withContent = new DiscordMessageRequest { Content = "Text", Components = { new DiscordTextDisplay("Text") } };
        Assert.Throws<ArgumentException>(() => DiscordMessageRenderer.Render(withContent, DiscordBot));

        var hiddenFile = CreateLayoutWithFile();
        hiddenFile.Attachments.Add(DiscordAttachment.FromBytes("other.log", new byte[] { 1 }));
        Assert.Throws<ArgumentException>(() => DiscordMessageRenderer.Render(hiddenFile, DiscordBot));

        // Discord documents files as rejected when a webhook message has a layout.
        Assert.Throws<ArgumentException>(() => DiscordMessageRenderer.Render(CreateLayoutWithFile(), DiscordWebhook));

        var nested = new DiscordMessageRequest { Components = { new DiscordContainer { Components = {
            new DiscordContainer { Components = { new DiscordTextDisplay("Inner") } }
        } } } };
        Assert.Throws<ArgumentException>(() => DiscordMessageRenderer.Render(nested, DiscordBot));

        var tooMany = new DiscordMessageRequest { Components = { new DiscordContainer() } };
        for (var index = 0; index < 40; index++) {
            ((DiscordContainer)tooMany.Components[0]).Components.Add(new DiscordTextDisplay("Line"));
        }
        Assert.Throws<ArgumentException>(() => DiscordMessageRenderer.Render(tooMany, DiscordBot));
        ((DiscordContainer)tooMany.Components[0]).Components.RemoveAt(0);
        DiscordMessageRenderer.Render(tooMany, DiscordBot);
    }

    [Fact]
    public void DiscordWebhookRejectsInteractiveComponentsInsideALayout() {
        var section = new DiscordSection {
            Texts = { new DiscordTextDisplay("Build 42") },
            Button = new DiscordButton { Label = "Approve", CustomId = "approve" }
        };
        var message = new DiscordMessageRequest { Components = { new DiscordContainer { Components = { section } } } };
        Assert.Throws<ArgumentException>(() => DiscordMessageRenderer.Render(message, DiscordWebhook));

        section.Button = new DiscordButton {
            Label = "Open", Style = DiscordButtonStyle.Link, Url = new Uri("https://example.com/build/42")
        };
        Assert.Contains("\"style\":5", DiscordMessageRenderer.Render(message, DiscordWebhook), StringComparison.Ordinal);
    }

    [Fact]
    public void DiscordForumPostRequiresAForumChannelAndSupportedOptions() {
        var message = new DiscordMessageRequest { Content = "Changes", ForumPost = new DiscordForumPost("Release") };
        Assert.Throws<ArgumentException>(() => DiscordMessageRenderer.Render(
            message, DiscordMessageTarget.ForThread("323456789012345678")));
        Assert.Throws<ArgumentException>(() => DiscordMessageRenderer.RenderUpdate(message, DiscordBot));

        message.ForumPost.AutoArchiveMinutes = 60;
        Assert.Throws<ArgumentException>(() => DiscordMessageRenderer.Render(message, DiscordWebhook));
        message.ForumPost.AutoArchiveMinutes = 90;
        Assert.Throws<ArgumentException>(() => DiscordMessageRenderer.Render(message, DiscordBot));
    }

    private static JsonElement RenderTeams(params TeamsAdaptiveCardElement[] elements) {
        var card = new TeamsAdaptiveCard();
        card.Body.AddRange(elements);
        using var json = JsonDocument.Parse(TeamsJsonSerializer.Serialize(new TeamsMessageRequest { AdaptiveCard = card }));
        return json.RootElement.GetProperty("attachments")[0].GetProperty("content").Clone();
    }

    private static JsonElement RenderSlack(params SlackBlock[] blocks) {
        var message = new SlackMessageRequest { Text = "Builds" };
        foreach (var block in blocks) {
            message.Blocks.Add(block);
        }
        using var json = JsonDocument.Parse(SlackMessageRenderer.Render(message, SlackTarget));
        return json.RootElement.GetProperty("blocks").Clone();
    }

    private static SlackSectionBlock CreateSection(SlackBlockElement accessory) =>
        new() { Text = SlackTextObject.Plain("Build 42"), Accessory = accessory };

    private static TeamsAdaptiveChart CreateTwoSeries(TeamsChartKind kind) => new() {
        Kind = kind,
        Series = {
            new TeamsChartSeries { Name = "Passed", Color = TeamsChartColor.Good, Points = { new("Mon", 3), new("Tue", 5) } },
            new TeamsChartSeries { Name = "Failed", Points = { new("Mon", 1), new("Tue", 0) } }
        }
    };

    private static SlackChartBlock CreateSlackChart(SlackChartKind kind, params string[] names) {
        var chart = new SlackChartBlock { Kind = kind, Title = "Builds" };
        chart.Series.AddRange(names.Select(static name => new SlackChartSeries {
            Name = name, Points = { new("Mon", 3), new("Tue", 5) }
        }));
        return chart;
    }

    private static DiscordMessageRequest CreateLayoutWithFile() => new() {
        Attachments = { DiscordAttachment.FromBytes("build.log", new byte[] { 1 }, isSpoiler: true) },
        Components = { new DiscordContainer {
            AccentColor = 0x2E8540,
            Components = {
                new DiscordSection {
                    Texts = { new DiscordTextDisplay("# Release") },
                    Thumbnail = new DiscordMediaItem("https://example.com/logo.png") { Description = "Logo" }
                },
                new DiscordSeparator { Large = true },
                new DiscordFileDisplay("build.log")
            }
        } }
    };
}
