using System.Text;

namespace MessageX.Discord;

/// <summary>Turns a shared <see cref="MessageCard"/> into a Discord embed with link buttons.</summary>
public static class DiscordCardRenderer {
    private const int MaximumEmbedLength = 6000;
    private const int MaximumFactsLength = 4800;
    private const int MaximumHeadingLength = 256 + 200;
    private const int MaximumButtonUrlLength = 512;

    /// <summary>Creates a Discord message that can be changed further before it is sent.</summary>
    public static DiscordMessageRequest ToDiscordMessage(this MessageCard source) {
        if (source is null) {
            throw new ArgumentNullException(nameof(source));
        }
        var card = source.Prepare();
        var embed = new DiscordEmbed {
            Title = card.DisplayTitle is null ? null : Escape(card.DisplayTitle, 256),
            Color = Color(card.Severity),
            Timestamp = card.Timestamp
        };
        if (card.Footer is not null) {
            embed.Footer = new DiscordEmbedFooter { Text = card.Footer };
        }
        if (card.ImageUrl is not null) {
            embed.Image = new DiscordEmbedMedia { Url = card.ImageUrl };
        }

        // Discord rejects link buttons with longer addresses, so those links go into the description.
        var textLinks = string.Join("\n", card.Links.Where(static link => !FitsButton(link))
            .Select(static link => $"[{Escape(link.Title, 150)}](<{link.Url.AbsoluteUri}>)"));
        var factsLength = Math.Min(MaximumFactsLength, MaximumEmbedLength - MaximumHeadingLength - textLinks.Length);

        var names = card.Facts.Select(static fact => Escape(fact.Label, 120)).ToArray();
        var values = card.Facts.Select(static fact => Escape(fact.Value, 1024)).ToArray();
        if (names.Concat(values).Sum(static text => text.Length) > factsLength) {
            // Escaping can double the length, so share the space evenly only when it really runs out.
            var limit = Math.Min(1024, factsLength / card.Facts.Count - 120);
            values = card.Facts.Select(fact => Escape(fact.Value, limit)).ToArray();
        }
        for (var index = 0; index < names.Length; index++) {
            embed.Fields.Add(new DiscordEmbedField {
                Name = names[index],
                Value = values[index],
                Inline = card.Facts[index].Value.Length <= 40
            });
        }
        if (card.Text is not null) {
            var used = (embed.Title?.Length ?? 0) + (embed.Footer?.Text.Length ?? 0) +
                embed.Fields.Sum(static field => field.Name.Length + field.Value.Length);
            var available = Math.Min(4096, MaximumEmbedLength - used);
            if (textLinks.Length > 0) {
                available -= textLinks.Length + 2;
            }
            if (available > 1) {
                embed.Description = Escape(card.Text, available);
            }
        }
        if (textLinks.Length > 0) {
            embed.Description = embed.Description is null ? textLinks : embed.Description + "\n\n" + textLinks;
        }

        var message = new DiscordMessageRequest();
        message.Embeds.Add(embed);
        if (card.Links.Any(FitsButton)) {
            var row = new DiscordActionRow();
            foreach (var link in card.Links.Where(FitsButton)) {
                row.Components.Add(new DiscordButton {
                    Style = DiscordButtonStyle.Link, Label = link.Title, Url = link.Url
                });
            }
            message.Components.Add(row);
        }
        return message;
    }

    private static bool FitsButton(MessageCardLink link) => link.Url.AbsoluteUri.Length <= MaximumButtonUrlLength;

    private static int? Color(MessageSeverity severity) => severity switch {
        MessageSeverity.Information => 0x0078D4,
        MessageSeverity.Success or MessageSeverity.Resolved => 0x2E8540,
        MessageSeverity.Warning => 0xF2A900,
        MessageSeverity.Error => 0xD13438,
        MessageSeverity.Critical => 0x8B0000,
        _ => null
    };

    private static string Escape(string text, int maximumLength) {
        var builder = new StringBuilder(text.Length + 16);
        var lineStart = true;
        var inUrl = false;
        for (var index = 0; index < text.Length; index++) {
            var character = text[index];
            // Discord links bare URLs itself, and a backslash inside one would change the address.
            inUrl = inUrl ? !char.IsWhiteSpace(character) : StartsUrl(text, index);
            var isMarkup = character is '\\' or '*' or '_' or '~' or '`' or '|' or '<' or '[' or ']';
            var escape = !inUrl && (isMarkup || (lineStart && character is ('#' or '-' or '>')));
            var pair = char.IsHighSurrogate(character) && index + 1 < text.Length;
            var needed = escape || pair ? 2 : 1;
            var isLast = index + (pair ? 2 : 1) >= text.Length;
            if (builder.Length + needed > maximumLength - (isLast ? 0 : 1)) {
                return builder.Append('\u2026').ToString();
            }
            if (escape) {
                builder.Append('\\');
            }
            builder.Append(character);
            if (pair) {
                builder.Append(text[++index]);
            }
            lineStart = character == '\n' || lineStart && character == ' ';
        }
        return builder.ToString();
    }

    private static bool StartsUrl(string text, int index) =>
        string.CompareOrdinal(text, index, "https://", 0, 8) == 0 ||
        string.CompareOrdinal(text, index, "http://", 0, 7) == 0;
}
