using System.Text.Json;
using MessageX.Teams;

namespace MessageX.Tests;

public class TeamsJsonSerializerTests {
    [Fact]
    public void TextMessageUsesWorkflowAdaptiveAttachment() {
        var json = TeamsJsonSerializer.Serialize(new TeamsMessageRequest {
            Title = "Build failed", Text = "Pipeline_42"
        });
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        Assert.Equal("message", root.GetProperty("type").GetString());
        Assert.Equal("Build failed", root.GetProperty("summary").GetString());
        var attachment = Assert.Single(root.GetProperty("attachments").EnumerateArray());
        Assert.Equal("application/vnd.microsoft.card.adaptive", attachment.GetProperty("contentType").GetString());
        var card = attachment.GetProperty("content");
        Assert.Equal("AdaptiveCard", card.GetProperty("type").GetString());
        Assert.Equal("Pipeline_42", card.GetProperty("fallbackText").GetString());
        Assert.Equal("Pipeline_42", card.GetProperty("body")[1].GetProperty("text").GetString());
        Assert.False(root.TryGetProperty("sections", out _));
        Assert.False(root.TryGetProperty("potentialAction", out _));
    }

    [Fact]
    public void ReportLinkUsesOpenUrlAndRetainsFallback() {
        var card = new TeamsAdaptiveCard { FallbackText = "Incident inc-42: build failed. https://example.test/report/42" };
        card.Body.Add(new TeamsAdaptiveFactSet { Facts = {
            new TeamsAdaptiveFact { Title = "Incident ID", Value = "inc-42" }
        } });
        card.Actions.Add(new TeamsAdaptiveOpenUrlAction { Title = "Open report", Url = new Uri("https://example.test/report/42") });
        var json = TeamsJsonSerializer.Serialize(new TeamsMessageRequest { AdaptiveCard = card, Summary = "Build failed" });
        using var document = JsonDocument.Parse(json);
        var content = document.RootElement.GetProperty("attachments")[0].GetProperty("content");
        Assert.Contains("inc-42", content.GetProperty("fallbackText").GetString());
        Assert.Equal("Action.OpenUrl", content.GetProperty("actions")[0].GetProperty("type").GetString());
        Assert.Equal("https://example.test/report/42", content.GetProperty("actions")[0].GetProperty("url").GetString());
    }

    [Fact]
    public void NestedOpenUrlActionIsValidated() {
        var card = new TeamsAdaptiveCard();
        card.Body.Add(new TeamsAdaptiveContainer { Items = {
            new TeamsAdaptiveActionSet { Actions = {
                new TeamsAdaptiveOpenUrlAction { Url = new Uri("http://example.test/insecure") }
            } }
        } });
        Assert.Throws<ArgumentException>(() => TeamsJsonSerializer.Serialize(new TeamsMessageRequest { AdaptiveCard = card }));
    }

    [Fact]
    public void EmptyMessageIsRejected() {
        Assert.Throws<ArgumentException>(() => TeamsJsonSerializer.Serialize(new TeamsMessageRequest()));
    }

    [Fact]
    public void OptionsUseTheNamesFromTheAdaptiveCardsSchema() {
        var card = new TeamsAdaptiveCard();
        card.Body.Add(new TeamsAdaptiveTextBlock {
            Text = "Disk is almost full", Size = TeamsTextSize.ExtraLarge, Color = TeamsTextColor.Attention,
            Height = TeamsElementHeight.Auto, Spacing = TeamsSpacing.ExtraLarge, Hidden = true, Id = "details"
        });
        card.Actions.Add(new TeamsAdaptiveToggleVisibilityAction { Title = "Details", TargetElementIds = { "details" } });
        var nested = new TeamsAdaptiveCard();
        nested.Body.Add(new TeamsAdaptiveTextBlock { Text = "More" });
        card.Actions.Add(new TeamsAdaptiveShowCardAction { Title = "More", Card = nested });

        var content = RenderCard(card);

        var block = content.GetProperty("body")[0];
        Assert.Equal("extraLarge", block.GetProperty("size").GetString());
        Assert.Equal("attention", block.GetProperty("color").GetString());
        Assert.Equal("auto", block.GetProperty("height").GetString());
        Assert.False(block.GetProperty("isVisible").GetBoolean());
        Assert.True(block.GetProperty("wrap").GetBoolean());
        Assert.Equal("1.2", content.GetProperty("version").GetString());
        Assert.Equal("Action.ToggleVisibility", content.GetProperty("actions")[0].GetProperty("type").GetString());
        Assert.Equal("Action.ShowCard", content.GetProperty("actions")[1].GetProperty("type").GetString());
        Assert.Equal("AdaptiveCard", content.GetProperty("actions")[1].GetProperty("card").GetProperty("type").GetString());
    }

    [Fact]
    public void TablesRaiseTheSchemaVersionEvenInsideAnotherElement() {
        var table = new TeamsAdaptiveTable();
        foreach (var text in new[] { "Name", "Spooler" }) {
            table.Rows.Add(new TeamsAdaptiveTableRow { Cells = {
                new TeamsAdaptiveTableCell { Items = { new TeamsAdaptiveTextBlock { Text = text } } }
            } });
        }
        var card = new TeamsAdaptiveCard();
        card.Body.Add(new TeamsAdaptiveContainer { Items = { table } });

        var content = RenderCard(card);

        Assert.Equal("1.5", content.GetProperty("version").GetString());
        var rendered = content.GetProperty("body")[0].GetProperty("items")[0];
        Assert.Equal("Table", rendered.GetProperty("type").GetString());
        Assert.Single(rendered.GetProperty("columns").EnumerateArray());
        Assert.Equal(2, rendered.GetProperty("rows").GetArrayLength());
    }

    [Fact]
    public void EmptyAndBlankTextIsKeptBecauseTeamsRequiresIt() {
        var card = new TeamsAdaptiveCard();
        card.Body.Add(new TeamsAdaptiveTextBlock { Text = string.Empty });
        card.Body.Add(new TeamsAdaptiveFactSet { Facts = { new TeamsAdaptiveFact { Title = "Owner", Value = string.Empty } } });

        card.Body.Add(new TeamsAdaptiveRichTextBlock { Inlines = {
            new TeamsAdaptiveTextRun { Text = "Build" }, new TeamsAdaptiveTextRun { Text = " " }, new TeamsAdaptiveTextRun { Text = "failed" }
        } });

        var body = RenderCard(card).GetProperty("body");

        Assert.Equal(string.Empty, body[0].GetProperty("text").GetString());
        Assert.Equal(string.Empty, body[1].GetProperty("facts")[0].GetProperty("value").GetString());
        Assert.Equal(" ", body[2].GetProperty("inlines")[1].GetProperty("text").GetString());
    }

    [Fact]
    public void ACardThatContainsItselfIsRejected() {
        var card = new TeamsAdaptiveCard();
        card.Body.Add(new TeamsAdaptiveTextBlock { Text = "Loop" });
        card.Actions.Add(new TeamsAdaptiveShowCardAction { Title = "Again", Card = card });
        Assert.Throws<ArgumentException>(() => RenderCard(card));
    }

    private static JsonElement RenderCard(TeamsAdaptiveCard card) {
        using var document = JsonDocument.Parse(TeamsJsonSerializer.Serialize(new TeamsMessageRequest { AdaptiveCard = card }));
        return document.RootElement.GetProperty("attachments")[0].GetProperty("content").Clone();
    }
}
