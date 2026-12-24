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
            var heading = new TeamsAdaptiveContainer { Style = style, Bleed = style is null ? null : true };
            heading.Items.Add(new TeamsAdaptiveTextBlock {
                Text = Escape(card.DisplayTitle), Size = "Large", Weight = "Bolder", Wrap = true
            });
            adaptive.Body.Add(heading);
        }
        if (card.Text is not null) {
            adaptive.Body.Add(new TeamsAdaptiveTextBlock { Text = Escape(card.Text), Wrap = true });
        }
        if (card.Facts.Count > 0) {
            var facts = new TeamsAdaptiveFactSet();
            foreach (var fact in card.Facts) {
                facts.Facts.Add(new TeamsAdaptiveFact { Title = Escape(fact.Label), Value = Escape(fact.Value) });
            }
            adaptive.Body.Add(facts);
        }
        if (card.ImageUrl is not null) {
            adaptive.Body.Add(new TeamsAdaptiveImage {
                Url = card.ImageUrl.AbsoluteUri, AltText = card.ImageDescription, Size = "Stretch"
            });
        }

        var footer = card.Footer is null ? null : Escape(card.Footer);
        if (card.Timestamp is not null) {
            var utc = card.Timestamp.Value.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
            var time = $"{{{{DATE({utc},SHORT)}}}} {{{{TIME({utc})}}}}";
            footer = footer is null ? time : footer + " | " + time;
        }
        if (footer is not null) {
            adaptive.Body.Add(new TeamsAdaptiveTextBlock {
                Text = footer, Size = "Small", Subtle = true, Wrap = true, Separator = true
            });
        }
        foreach (var link in card.Links) {
            adaptive.Actions.Add(new TeamsAdaptiveOpenUrlAction { Title = link.Title, Url = link.Url.AbsoluteUri });
        }

        return new TeamsMessageRequest {
            Summary = card.DisplayTitle ?? MessageCard.Shorten(card.Text, 140),
            AdaptiveCard = adaptive
        };
    }

    private static string? ContainerStyle(MessageSeverity severity) => severity switch {
        MessageSeverity.Information => "accent",
        MessageSeverity.Success or MessageSeverity.Resolved => "good",
        MessageSeverity.Warning => "warning",
        MessageSeverity.Error or MessageSeverity.Critical => "attention",
        _ => null
    };

    // Teams reads TextBlock and FactSet text as Markdown and joins single line breaks.
    private static string Escape(string text) {
        var builder = new StringBuilder(text.Length + 16);
        foreach (var character in text) {
            if (character == '\n') {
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
