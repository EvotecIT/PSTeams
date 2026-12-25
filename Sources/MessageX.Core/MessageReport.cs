using System.Globalization;

namespace MessageX.Core;

/// <summary>Summarizes a scheduled check or job. The counts decide the severity.</summary>
public sealed class MessageReport {
    /// <summary>Report name.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Short summary.</summary>
    public string? Text { get; set; }

    /// <summary>Number of failed items. Any failure makes the report an error.</summary>
    public int? Failed { get; set; }

    /// <summary>Number of items that need attention. Any warning makes the report a warning.</summary>
    public int? Warnings { get; set; }

    /// <summary>Number of items without problems.</summary>
    public int? Passed { get; set; }

    /// <summary>The most important rows of the report.</summary>
    public MessageCardTable? Table { get; set; }

    /// <summary>Tool that created the report.</summary>
    public string? Source { get; set; }

    /// <summary>When the report was created.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>HTTPS page with the full report.</summary>
    public Uri? ReportUrl { get; set; }

    /// <summary>Creates a card that can be changed further before it is sent.</summary>
    public MessageCard ToCard() {
        if (string.IsNullOrWhiteSpace(Title)) {
            throw new ArgumentException("A report requires a title.");
        }
        if (Failed < 0 || Warnings < 0 || Passed < 0) {
            throw new ArgumentException("Report counts cannot be negative.");
        }
        var card = new MessageCard {
            Title = Title,
            Text = Text,
            Severity = Failed > 0 ? MessageSeverity.Error
                : Warnings > 0 ? MessageSeverity.Warning
                : (Failed ?? Warnings ?? Passed) is null ? MessageSeverity.None
                : MessageSeverity.Success,
            Table = Table,
            Footer = Source,
            Timestamp = CreatedAt
        };
        AddCount(card, "Failed", Failed);
        AddCount(card, "Warnings", Warnings);
        AddCount(card, "Passed", Passed);
        if (ReportUrl is not null) {
            card.Links.Add(new MessageCardLink("Open report", ReportUrl));
        }
        return card;
    }

    private static void AddCount(MessageCard card, string label, int? count) {
        if (count is not null) {
            card.Facts.Add(new MessageCardFact(label, count.Value.ToString(CultureInfo.InvariantCulture)));
        }
    }
}
