using System.Globalization;
using System.Text;

namespace MessageX.Teams;

/// <summary>Turns a shared <see cref="MessageCard"/> into a Teams message with an Adaptive Card.</summary>
public static class TeamsCardRenderer {
    /// <summary>Name of the value that holds the request identifier of an approval.</summary>
    public const string RequestIdKey = "messagex.requestId";

    // Teams documents a limit of 28 KB for webhook messages. The difference leaves room for small later changes.
    private const int MaximumMessageBytes = 27 * 1024;
    private const int MaximumFallbackLength = 500;
    private const int MinimumTextLength = 200;
    private const int MinimumValueLength = 40;

    /// <summary>
    /// Creates a Teams message that can be changed further before it is sent. Table rows, then text, and
    /// then fact values are shortened when the message would be too large for Teams.
    /// </summary>
    public static TeamsMessageRequest ToTeamsMessage(this MessageCard source) {
        if (source is null) {
            throw new ArgumentNullException(nameof(source));
        }
        var card = source.Prepare();
        var message = Render(card);
        while (Encoding.UTF8.GetByteCount(TeamsMessageRenderer.Render(message)) > MaximumMessageBytes && Reduce(card)) {
            message = Render(card);
        }
        return message;
    }

    private static bool Reduce(MessageCard card) {
        if (card.Table?.Rows.Count > 1) {
            card.Table = card.Table.Take(card.Table.Rows.Count * 3 / 4);
            return true;
        }
        if (card.Text?.Length > MinimumTextLength) {
            card.Text = MessageCard.Shorten(card.Text, Math.Max(MinimumTextLength, card.Text.Length * 3 / 4));
            return true;
        }
        if (card.Facts.Any(static fact => fact.Value.Length > MinimumValueLength)) {
            for (var index = 0; index < card.Facts.Count; index++) {
                var fact = card.Facts[index];
                var length = Math.Max(MinimumValueLength, fact.Value.Length * 3 / 4);
                card.Facts[index] = new MessageCardFact(fact.Label, MessageCard.Shorten(fact.Value, length));
            }
            return true;
        }
        return false;
    }

    private static TeamsMessageRequest Render(MessageCard card) {
        // Only clients without card support show the fallback, so it stays short to save space.
        var adaptive = new TeamsAdaptiveCard {
            FallbackText = MessageCard.Shorten(card.ToPlainText(), MaximumFallbackLength)
        };

        if (card.DisplayTitle is not null) {
            var style = ContainerStyle(card.Severity);
            var heading = new TeamsAdaptiveContainer { Style = style, Bleed = style is not null };
            heading.Items.Add(new TeamsAdaptiveTextBlock {
                Text = EscapeText(card.DisplayTitle), Size = TeamsTextSize.Large, Weight = TeamsTextWeight.Bolder
            });
            adaptive.Body.Add(heading);
        }
        if (card.Mentions.Count > 0) {
            adaptive.Body.Add(new TeamsAdaptiveTextBlock {
                Text = string.Join(" ", card.Mentions.Select(mention => RenderMention(mention, adaptive)))
            });
        }
        if (card.Text is not null) {
            adaptive.Body.Add(new TeamsAdaptiveTextBlock { Text = EscapeText(card.Text) });
        }
        if (card.Facts.Count > 0) {
            var facts = new TeamsAdaptiveFactSet();
            foreach (var fact in card.Facts) {
                facts.Facts.Add(new TeamsAdaptiveFact { Title = EscapeText(fact.Label), Value = EscapeText(fact.Value) });
            }
            adaptive.Body.Add(facts);
        }
        if (card.Table is { Rows.Count: > 0 }) {
            AddTable(adaptive, card.Table);
        }
        if (card.ImageUrl is not null) {
            adaptive.Body.Add(new TeamsAdaptiveImage {
                Url = card.ImageUrl, AltText = card.ImageDescription, Size = TeamsImageSize.Stretch
            });
        }

        if (card.FilesNotice is not null) {
            adaptive.Body.Add(new TeamsAdaptiveTextBlock { Text = EscapeText(card.FilesNotice), Subtle = true });
        }

        var footer = card.Footer is null ? null : EscapeText(card.Footer);
        if (card.Timestamp is not null) {
            var utc = card.Timestamp.Value.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
            var time = $"{{{{DATE({utc},SHORT)}}}} {{{{TIME({utc})}}}}";
            footer = footer is null ? time : footer + " | " + time;
        }
        if (footer is not null) {
            adaptive.Body.Add(new TeamsAdaptiveTextBlock {
                Text = footer, Size = TeamsTextSize.Small, Subtle = true, Separator = true
            });
        }
        if (card.Approval is not null) {
            if (card.Approval.CommentLabel is not null) {
                adaptive.Body.Add(new TeamsAdaptiveTextInput {
                    Id = MessageCardApproval.CommentKey,
                    Label = card.Approval.CommentLabel,
                    Multiline = true,
                    MaximumLength = MessageCardApproval.MaximumCommentLength
                });
            }
            adaptive.Actions.Add(ApprovalButton(
                card.Approval.ApproveText, MessageCardApproval.ApproveAction, TeamsActionStyle.Positive, card.Approval));
            adaptive.Actions.Add(ApprovalButton(
                card.Approval.RejectText, MessageCardApproval.RejectAction, TeamsActionStyle.Destructive, card.Approval));
        }
        foreach (var link in card.Links) {
            adaptive.Actions.Add(new TeamsAdaptiveOpenUrlAction { Title = link.Title, Url = link.Url });
        }

        return new TeamsMessageRequest {
            Summary = card.DisplayTitle ?? MessageCard.Shorten(card.Text, 140),
            AdaptiveCard = adaptive
        };
    }

    private static TeamsAdaptiveExecuteAction ApprovalButton(
        string title, string verb, TeamsActionStyle style, MessageCardApproval approval) => new() {
        Title = title, Verb = verb, Style = style, Data = { [RequestIdKey] = approval.RequestId }
    };

    private static string RenderMention(MessageCardMention mention, TeamsAdaptiveCard card) {
        if (mention.TeamsUserId is null) {
            return "@" + EscapeText(mention.Name);
        }
        var name = mention.Name.Replace('<', ' ').Replace('>', ' ').Trim();
        var text = $"<at>{name}</at>";
        card.Mentions.Add(new TeamsAdaptiveMention { Text = text, UserId = mention.TeamsUserId, Name = name });
        return text;
    }

    private static void AddTable(TeamsAdaptiveCard card, MessageCardTable source) {
        var table = new TeamsAdaptiveTable();
        table.Rows.Add(Row(source.Columns, TeamsTextWeight.Bolder));
        foreach (var row in source.Rows) {
            table.Rows.Add(Row(row, null));
        }
        card.Body.Add(table);
        if (source.OmittedRowsNotice is not null) {
            card.Body.Add(new TeamsAdaptiveTextBlock { Text = source.OmittedRowsNotice, Subtle = true });
        }
    }

    private static TeamsAdaptiveTableRow Row(IEnumerable<string> cells, TeamsTextWeight? weight) {
        var row = new TeamsAdaptiveTableRow();
        foreach (var cell in cells) {
            row.Cells.Add(new TeamsAdaptiveTableCell {
                Items = { new TeamsAdaptiveTextBlock { Text = EscapeText(cell), Weight = weight } }
            });
        }
        return row;
    }

    private static TeamsContainerStyle? ContainerStyle(MessageSeverity severity) => severity switch {
        MessageSeverity.Information => TeamsContainerStyle.Accent,
        MessageSeverity.Success or MessageSeverity.Resolved => TeamsContainerStyle.Good,
        MessageSeverity.Warning => TeamsContainerStyle.Warning,
        MessageSeverity.Error or MessageSeverity.Critical => TeamsContainerStyle.Attention,
        _ => null
    };

    /// <summary>Escapes text so that Teams shows it literally instead of reading it as Markdown.</summary>
    public static string EscapeText(string text) {
        if (text is null) {
            throw new ArgumentNullException(nameof(text));
        }
        var builder = new StringBuilder(text.Length + 16);
        var listMarker = ListMarker(text, 0);
        for (var index = 0; index < text.Length; index++) {
            var character = text[index];
            if (character == '\n') {
                // Teams joins single line breaks.
                builder.Append("\n\n");
                listMarker = ListMarker(text, index + 1);
                continue;
            }
            if (index == listMarker || character is '\\' or '*' or '_' or '[' or ']' or '`' or '~') {
                builder.Append('\\');
            }
            builder.Append(character);
        }
        return builder.ToString();
    }

    // Finds the character that makes the line a list item, such as the dash in "- item" or the dot in "1. item".
    private static int ListMarker(string text, int start) {
        while (start < text.Length && text[start] == ' ') {
            start++;
        }
        var index = start;
        while (index < text.Length && text[index] is >= '0' and <= '9') {
            index++;
        }
        var isMarker = index < text.Length &&
            (index == start ? text[index] is '-' or '+' : text[index] is '.' or ')');
        return isMarker && (index + 1 == text.Length || char.IsWhiteSpace(text[index + 1])) ? index : -1;
    }
}
