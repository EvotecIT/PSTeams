using System.Globalization;

namespace MessageX.Core;

/// <summary>
/// Collects many events into one card, instead of one message for each. The most serious items are listed first and
/// decide the severity of the card.
/// </summary>
public sealed class MessageDigest {
    /// <summary>Digest name.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Short introduction. An empty digest says that there is nothing to report when this is not set.</summary>
    public string? Text { get; set; }

    /// <summary>Time that the digest covers, such as <c>Last 24 hours</c>.</summary>
    public string? Period { get; set; }

    /// <summary>Items in any order. The card shows the first 30 after sorting and says how many were left out.</summary>
    public IList<MessageDigestItem> Items { get; } = new List<MessageDigestItem>();

    /// <summary>Tool that created the digest.</summary>
    public string? Source { get; set; }

    /// <summary>When the digest was created.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>HTTPS page with all items.</summary>
    public Uri? DetailsUrl { get; set; }

    /// <summary>Adds the title, severity, and text of a card, such as an alert that was not sent on its own.</summary>
    public void Add(MessageCard card) {
        if (card is null) {
            throw new ArgumentNullException(nameof(card));
        }
        var hasTitle = !string.IsNullOrWhiteSpace(card.Title);
        Items.Add(new MessageDigestItem((hasTitle ? card.Title : card.Text)!, card.Severity, hasTitle ? card.Text : null));
    }

    /// <summary>Creates a card that can be changed further before it is sent.</summary>
    public MessageCard ToCard() {
        if (string.IsNullOrWhiteSpace(Title)) {
            throw new ArgumentException("A digest requires a title.");
        }
        if (Items.Any(static item => item is null)) {
            throw new ArgumentException("A digest cannot contain null items.");
        }
        var items = Items.OrderByDescending(static item => Rank(item.Severity)).ToArray();
        var card = new MessageCard {
            Title = Title,
            Text = string.IsNullOrWhiteSpace(Text) && items.Length == 0 ? "Nothing to report." : Text,
            Severity = items.Length == 0 ? MessageSeverity.None : items[0].Severity,
            Footer = Source,
            Timestamp = CreatedAt
        };
        if (!string.IsNullOrWhiteSpace(Period)) {
            card.Facts.Add(new MessageCardFact("Period", Period));
        }
        foreach (var group in items.Where(static item => item.Severity != MessageSeverity.None).GroupBy(static item => item.Severity)) {
            card.Facts.Add(new MessageCardFact(group.Key.ToString(), group.Count().ToString(CultureInfo.InvariantCulture)));
        }
        if (items.Length > 0) {
            card.Table = CreateTable(items);
        }
        if (DetailsUrl is not null) {
            card.Links.Add(new MessageCardLink("View details", DetailsUrl));
        }
        return card;
    }

    private static MessageCardTable CreateTable(MessageDigestItem[] items) {
        // Columns without any value only take space away from the others.
        var hasSeverity = items.Any(static item => item.Severity != MessageSeverity.None);
        var hasDetails = items.Any(static item => !string.IsNullOrWhiteSpace(item.Details));
        IEnumerable<string?> Row(string? severity, string? title, string? details) {
            if (hasSeverity) {
                yield return severity;
            }
            yield return title;
            if (hasDetails) {
                yield return details;
            }
        }
        var table = new MessageCardTable(Row("Severity", "Item", "Details").Select(static name => name!).ToArray());
        foreach (var item in items) {
            table.AddRow(Row(
                item.Severity == MessageSeverity.None ? null : item.Severity.ToString(), item.Title, item.Details).ToArray());
        }
        return table;
    }

    private static int Rank(MessageSeverity severity) => severity switch {
        MessageSeverity.Critical => 6,
        MessageSeverity.Error => 5,
        MessageSeverity.Warning => 4,
        MessageSeverity.Information => 3,
        MessageSeverity.Resolved => 2,
        MessageSeverity.Success => 1,
        _ => 0
    };
}
