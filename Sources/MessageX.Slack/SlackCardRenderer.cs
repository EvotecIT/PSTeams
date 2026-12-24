using System.Globalization;

namespace MessageX.Slack;

/// <summary>Turns a shared <see cref="MessageCard"/> into a Slack Block Kit message.</summary>
public static class SlackCardRenderer {
    private const int FactsPerSection = 5;

    /// <summary>Creates a Slack message that can be changed further before it is sent.</summary>
    public static SlackMessageRequest ToSlackMessage(this MessageCard source) {
        if (source is null) {
            throw new ArgumentNullException(nameof(source));
        }
        var card = source.Prepare();
        var message = new SlackMessageRequest { Text = Escape(card.ToPlainText()), UnfurlLinks = false };

        if (card.DisplayTitle is not null) {
            message.Blocks.Add(new SlackHeaderBlock { Text = Literal(card.DisplayTitle) });
        }
        if (card.Text is not null) {
            message.Blocks.Add(new SlackSectionBlock { Text = Literal(card.Text) });
        }
        for (var index = 0; index < card.Facts.Count; index += FactsPerSection) {
            // Slack lays fields out in two columns, so each fact is a label field and a value field.
            var section = new SlackSectionBlock();
            foreach (var fact in card.Facts.Skip(index).Take(FactsPerSection)) {
                section.Fields.Add(Label(fact.Label));
                section.Fields.Add(Literal(fact.Value));
            }
            message.Blocks.Add(section);
        }
        if (card.ImageUrl is not null) {
            message.Blocks.Add(new SlackImageBlock { ImageUrl = card.ImageUrl, AltText = card.ImageDescription! });
        }
        if (card.Links.Count > 0) {
            var actions = new SlackActionsBlock();
            for (var index = 0; index < card.Links.Count; index++) {
                actions.Elements.Add(new SlackButtonElement {
                    ActionId = $"messagex-link-{index}",
                    Text = Literal(card.Links[index].Title),
                    Url = card.Links[index].Url
                });
            }
            message.Blocks.Add(actions);
        }
        if (card.Footer is not null || card.Timestamp is not null) {
            var context = new SlackContextBlock();
            if (card.Footer is not null) {
                context.Elements.Add(Literal(card.Footer));
            }
            if (card.Timestamp is not null) {
                var fallback = card.Timestamp.Value.UtcDateTime.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture);
                context.Elements.Add(SlackTextObject.Markdown(
                    $"<!date^{card.Timestamp.Value.ToUnixTimeSeconds()}^{{date_short_pretty}} {{time}}|{fallback}>"));
            }
            message.Blocks.Add(context);
        }
        return message;
    }

    private static SlackTextObject Literal(string text) => SlackTextObject.Plain(text, emoji: false);

    // Slack mrkdwn has no escape character for its style markers, so such labels stay plain.
    private static SlackTextObject Label(string text) =>
        text.IndexOfAny(new[] { '*', '_', '~', '`' }) >= 0
            ? Literal(text)
            : SlackTextObject.Markdown($"*{Escape(text)}*");

    private static string Escape(string text) =>
        text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
}
