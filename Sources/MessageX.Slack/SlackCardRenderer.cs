using System.Globalization;

namespace MessageX.Slack;

/// <summary>Turns a shared <see cref="MessageCard"/> into a Slack Block Kit message.</summary>
public static class SlackCardRenderer {
    private const int FactsPerSection = 5;
    // Slack accepts 40000 characters, and escaping can turn one character into five.
    private const int MaximumFallbackLength = 8000;

    /// <summary>Creates a Slack message that can be changed further before it is sent.</summary>
    /// <remarks>
    /// The message itself does not carry the files of the card, so it names them. A <see cref="SlackDestination"/>
    /// with a bot connection uploads them instead.
    /// </remarks>
    public static SlackMessageRequest ToSlackMessage(this MessageCard source) => Render(source, uploadsFiles: false);

    internal static SlackMessageRequest Render(MessageCard source, bool uploadsFiles) {
        if (source is null) {
            throw new ArgumentNullException(nameof(source));
        }
        var card = source.Prepare();
        var message = new SlackMessageRequest { Text = Escape(MessageCard.Shorten(card.ToPlainText(), MaximumFallbackLength)!), UnfurlLinks = false };

        if (card.DisplayTitle is not null) {
            message.Blocks.Add(new SlackHeaderBlock { Text = Literal(card.DisplayTitle) });
        }
        AddMentions(message, card.Mentions);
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
        if (card.Table is { Rows.Count: > 0 }) {
            var table = new SlackTableBlock();
            table.Rows.Add(card.Table.Columns);
            foreach (var row in card.Table.Rows) {
                table.Rows.Add(row);
            }
            message.Blocks.Add(table);
            AddNote(message, card.Table.OmittedRowsNotice);
        }
        if (card.ImageUrl is not null) {
            message.Blocks.Add(new SlackImageBlock { ImageUrl = card.ImageUrl, AltText = card.ImageDescription! });
        }
        if (card.Approval is not null) {
            AddApproval(message, card.Approval);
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
        if (!uploadsFiles) {
            AddNote(message, card.FilesNotice);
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

    private static void AddMentions(SlackMessageRequest message, IEnumerable<MessageCardMention> mentions) {
        // Slack only reads mentions in mrkdwn, which has no escape for style markers. Plain names get their own block.
        foreach (var group in mentions.GroupBy(static mention => mention.SlackId is not null).OrderByDescending(static group => group.Key)) {
            message.Blocks.Add(new SlackSectionBlock {
                Text = group.Key
                    ? SlackTextObject.Markdown(string.Join(" ", group.Select(static mention =>
                        mention.SlackId![0] == 'S' ? $"<!subteam^{mention.SlackId}>" : $"<@{mention.SlackId}>")))
                    : Literal(string.Join(" ", group.Select(static mention => "@" + mention.Name)))
            });
        }
    }

    private static void AddApproval(SlackMessageRequest message, MessageCardApproval approval) {
        if (approval.CommentLabel is not null) {
            message.Blocks.Add(new SlackInputBlock {
                Label = Literal(approval.CommentLabel),
                Optional = true,
                Element = new SlackPlainTextInputElement {
                    ActionId = MessageCardApproval.CommentKey,
                    Multiline = true,
                    MaximumLength = MessageCardApproval.MaximumCommentLength
                }
            });
        }
        var actions = new SlackActionsBlock();
        actions.Elements.Add(new SlackButtonElement {
            ActionId = MessageCardApproval.ApproveAction,
            Text = Literal(approval.ApproveText),
            Value = approval.RequestId,
            Style = SlackButtonStyle.Primary
        });
        actions.Elements.Add(new SlackButtonElement {
            ActionId = MessageCardApproval.RejectAction,
            Text = Literal(approval.RejectText),
            Value = approval.RequestId,
            Style = SlackButtonStyle.Danger
        });
        message.Blocks.Add(actions);
    }

    private static void AddNote(SlackMessageRequest message, string? text) {
        if (text is not null) {
            var note = new SlackContextBlock();
            note.Elements.Add(Literal(text));
            message.Blocks.Add(note);
        }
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
