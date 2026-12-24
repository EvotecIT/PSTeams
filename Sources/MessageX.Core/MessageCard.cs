using System.Text;

namespace MessageX.Core;

/// <summary>
/// A simple card that every provider can render: a title, text, facts, an image, links, and a footer.
/// All text is literal. Providers escape their own markup, so names such as <c>app_pool_01</c> stay intact.
/// Use the provider-native message types when a card needs layout or interaction beyond this.
/// </summary>
public sealed class MessageCard {
    /// <summary>Maximum number of facts on one card.</summary>
    public const int MaximumFacts = 20;

    /// <summary>Maximum number of links on one card.</summary>
    public const int MaximumLinks = 5;

    /// <summary>Maximum length of the image address, and of all link addresses together.</summary>
    public const int MaximumUrlLength = 2048;

    private const int MaximumTitleLength = 140;
    private const int MaximumTextLength = 3000;
    private const int MaximumFooterLength = 200;
    private const int MaximumLabelLength = 60;
    private const int MaximumValueLength = 1000;
    private const int MaximumValuesLength = 2400;
    private const int MaximumLinkTitleLength = 75;
    private const int MaximumCardLength = 5900;

    /// <summary>Severity used for the accent color and title symbol.</summary>
    public MessageSeverity Severity { get; set; }

    /// <summary>Single-line title.</summary>
    public string? Title { get; set; }

    /// <summary>Main text. Line breaks are preserved.</summary>
    public string? Text { get; set; }

    /// <summary>Rows of labels and values, in display order.</summary>
    public IList<MessageCardFact> Facts { get; } = new List<MessageCardFact>();

    /// <summary>Link buttons, in display order.</summary>
    public IList<MessageCardLink> Links { get; } = new List<MessageCardLink>();

    /// <summary>Optional HTTPS image shown below the content.</summary>
    public Uri? ImageUrl { get; set; }

    /// <summary>Image description for screen readers. The title is used when this is empty.</summary>
    public string? ImageDescription { get; set; }

    /// <summary>Small print, such as the product or server that sent the card.</summary>
    public string? Footer { get; set; }

    /// <summary>Optional event time. Providers show it in the reader's time zone.</summary>
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>Title with its severity symbol, or the severity name when the card has no title.</summary>
    public string? DisplayTitle {
        get {
            var title = string.IsNullOrWhiteSpace(Title)
                ? Severity == MessageSeverity.None ? null : Severity.ToString()
                : Title;
            var symbol = Severity switch {
                MessageSeverity.Information => "\u2139\uFE0F",
                MessageSeverity.Success => "\u2705",
                MessageSeverity.Warning => "\u26A0\uFE0F",
                MessageSeverity.Error => "\u274C",
                MessageSeverity.Critical => "\U0001F6A8",
                MessageSeverity.Resolved => "\u2705",
                _ => null
            };
            return symbol is null ? title : symbol + " " + title;
        }
    }

    /// <summary>
    /// Validates the card and returns a copy that fits every supported provider.
    /// Overlong text is shortened with an ellipsis, so an alert is still delivered.
    /// </summary>
    /// <exception cref="ArgumentException">The card is empty, has too many facts or links, or has addresses that are too long.</exception>
    public MessageCard Prepare() {
        if (!Enum.IsDefined(typeof(MessageSeverity), Severity)) {
            throw new ArgumentException("The message card severity is not supported.", nameof(Severity));
        }
        if (string.IsNullOrWhiteSpace(Title) && string.IsNullOrWhiteSpace(Text)) {
            throw new ArgumentException("A message card requires a title or text.");
        }
        if (Facts.Count > MaximumFacts || Facts.Any(static fact => fact is null)) {
            throw new ArgumentException($"A message card supports up to {MaximumFacts} non-null facts.", nameof(Facts));
        }
        if (Links.Count > MaximumLinks || Links.Any(static link => link is null)) {
            throw new ArgumentException($"A message card supports up to {MaximumLinks} non-null links.", nameof(Links));
        }
        if (Links.Sum(static link => link.Url.AbsoluteUri.Length) > MaximumUrlLength) {
            throw new ArgumentException($"Message card links support up to {MaximumUrlLength} address characters in total.", nameof(Links));
        }
        if (ImageUrl is { IsAbsoluteUri: true } && ImageUrl.AbsoluteUri.Length > MaximumUrlLength) {
            throw new ArgumentException($"The message card image address supports up to {MaximumUrlLength} characters.", nameof(ImageUrl));
        }

        var title = Shorten(SingleLine(Title), MaximumTitleLength);
        var card = new MessageCard {
            Severity = Severity,
            Title = title,
            ImageUrl = ImageUrl is null ? null : RequireHttps(ImageUrl, nameof(ImageUrl)),
            ImageDescription = Shorten(SingleLine(ImageDescription), MaximumTitleLength) ?? title ?? "Image",
            Footer = Shorten(SingleLine(Footer), MaximumFooterLength),
            Timestamp = Timestamp
        };
        var valueLimit = Facts.Sum(static fact => fact.Value.Length) > MaximumValuesLength
            ? Math.Min(MaximumValueLength, MaximumValuesLength / Facts.Count)
            : MaximumValueLength;
        foreach (var fact in Facts) {
            card.Facts.Add(new MessageCardFact(
                Shorten(SingleLine(fact.Label), MaximumLabelLength)!,
                Shorten(NormalizeLines(fact.Value), valueLimit)));
        }
        foreach (var link in Links) {
            card.Links.Add(new MessageCardLink(Shorten(SingleLine(link.Title), MaximumLinkTitleLength)!, link.Url));
        }

        var used = (card.DisplayTitle?.Length ?? 0) + (card.Footer?.Length ?? 0) +
            card.Facts.Sum(static fact => fact.Label.Length + fact.Value.Length);
        card.Text = Shorten(NormalizeLines(Text), Math.Min(MaximumTextLength, MaximumCardLength - used));
        return card;
    }

    /// <summary>Returns a plain-text version for notification previews and clients without card support.</summary>
    public string ToPlainText() {
        var card = Prepare();
        var builder = new StringBuilder();
        foreach (var line in new[] { card.DisplayTitle, card.Text }
            .Concat(card.Facts.Select(static fact => $"{fact.Label}: {fact.Value}"))
            .Concat(card.Links.Select(static link => $"{link.Title}: {link.Url.AbsoluteUri}"))
            .Concat(new[] { card.Footer })) {
            if (line is null) {
                continue;
            }
            if (builder.Length > 0) {
                builder.Append('\n');
            }
            builder.Append(line);
        }
        return builder.ToString();
    }

    /// <summary>Shortens text to a maximum length with an ellipsis, without splitting a surrogate pair.</summary>
    public static string? Shorten(string? text, int maximumLength) {
        if (maximumLength < 1) {
            throw new ArgumentOutOfRangeException(nameof(maximumLength));
        }
        if (text is null || text.Length <= maximumLength) {
            return text;
        }
        var length = maximumLength - 1;
        if (length > 0 && char.IsHighSurrogate(text[length - 1])) {
            length--;
        }
        return text.Substring(0, length) + "\u2026";
    }

    internal static Uri RequireHttps(Uri uri, string parameterName) =>
        uri.IsAbsoluteUri && string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
            ? uri
            : throw new ArgumentException("Message card addresses must be absolute HTTPS URLs.", parameterName);

    private static string? SingleLine(string? text) => string.IsNullOrWhiteSpace(text)
        ? null
        : new string(text!.Replace("\r\n", " ").Select(static c => char.IsControl(c) ? ' ' : c).ToArray()).Trim();

    private static string? NormalizeLines(string? text) => string.IsNullOrWhiteSpace(text)
        ? null
        : text!.Replace("\r\n", "\n").Replace('\r', '\n').Trim();
}
