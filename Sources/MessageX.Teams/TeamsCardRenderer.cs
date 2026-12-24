using System.Globalization;
using System.Text;

namespace MessageX.Teams;

/// <summary>Turns a shared <see cref="MessageCard"/> into a Teams message with an Adaptive Card.</summary>
public static class TeamsCardRenderer {
    /// <summary>Creates a Teams message that can be changed further before it is sent.</summary>
    public static TeamsMessageRequest ToTeamsMessage(this MessageCard source) {
        if (source is null) {
            throw new ArgumentNullException(nameof(source));
        }
        var card = source.Prepare();
        var adaptive = new TeamsAdaptiveCard { FallbackText = card.ToPlainText() };

        if (card.DisplayTitle is not null) {
            var style = ContainerStyle(card.Severity);
            var heading = new TeamsAdaptiveContainer { Style = style, Bleed = style is not null };
            heading.Items.Add(new TeamsAdaptiveTextBlock {
                Text = EscapeText(card.DisplayTitle), Size = TeamsTextSize.Large, Weight = TeamsTextWeight.Bolder
            });
            adaptive.Body.Add(heading);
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
        if (card.ImageUrl is not null) {
            adaptive.Body.Add(new TeamsAdaptiveImage {
                Url = card.ImageUrl, AltText = card.ImageDescription, Size = TeamsImageSize.Stretch
            });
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
        foreach (var link in card.Links) {
            adaptive.Actions.Add(new TeamsAdaptiveOpenUrlAction { Title = link.Title, Url = link.Url });
        }

        return new TeamsMessageRequest {
            Summary = card.DisplayTitle ?? MessageCard.Shorten(card.Text, 140),
            AdaptiveCard = adaptive
        };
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
        foreach (var character in text) {
            if (character == '\n') {
                // Teams joins single line breaks.
                builder.Append("\n\n");
                continue;
            }
            if (character is '\\' or '*' or '_' or '[' or ']' or '`' or '~') {
                builder.Append('\\');
            }
            builder.Append(character);
        }
        return builder.ToString();
    }
}
