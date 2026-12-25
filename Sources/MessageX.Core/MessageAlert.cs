using System.Globalization;

namespace MessageX.Core;

/// <summary>Describes a problem and later its recovery, and turns it into a consistent card.</summary>
public sealed class MessageAlert {
    /// <summary>What happened, in a few words.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Details and what to do next.</summary>
    public string? Text { get; set; }

    /// <summary>How serious the problem is. A resolved alert always looks resolved.</summary>
    public MessageSeverity Severity { get; set; } = MessageSeverity.Error;

    /// <summary>Server, service, or product with the problem.</summary>
    public string? Affected { get; set; }

    /// <summary>Tool or check that raised the alert.</summary>
    public string? Source { get; set; }

    /// <summary>When the problem started.</summary>
    public DateTimeOffset? StartedAt { get; set; }

    /// <summary>When the problem ended. Setting it turns the card into a recovery message.</summary>
    public DateTimeOffset? ResolvedAt { get; set; }

    /// <summary>HTTPS page with more information.</summary>
    public Uri? DetailsUrl { get; set; }

    /// <summary>HTTPS page with instructions.</summary>
    public Uri? RunbookUrl { get; set; }

    /// <summary>Creates a card that can be changed further before it is sent.</summary>
    public MessageCard ToCard() {
        if (string.IsNullOrWhiteSpace(Title)) {
            throw new ArgumentException("An alert requires a title.");
        }
        if (ResolvedAt < StartedAt) {
            throw new ArgumentException("An alert cannot be resolved before it started.");
        }
        var card = new MessageCard {
            Title = Title,
            Text = Text,
            Severity = ResolvedAt is null ? Severity : MessageSeverity.Resolved,
            Footer = Source,
            Timestamp = ResolvedAt ?? StartedAt
        };
        if (!string.IsNullOrWhiteSpace(Affected)) {
            card.Facts.Add(new MessageCardFact("Affected", Affected));
        }
        if (ResolvedAt - StartedAt is { } duration) {
            card.Facts.Add(new MessageCardFact("Duration", Describe(duration)));
        }
        if (DetailsUrl is not null) {
            card.Links.Add(new MessageCardLink("View details", DetailsUrl));
        }
        if (RunbookUrl is not null) {
            card.Links.Add(new MessageCardLink("Open runbook", RunbookUrl));
        }
        return card;
    }

    private static string Describe(TimeSpan duration) {
        var parts = new[] {
            (Value: (int)duration.TotalDays, Unit: "d"),
            (Value: duration.Hours, Unit: "h"),
            (Value: duration.Minutes, Unit: "min")
        }.Where(static part => part.Value > 0)
            .Select(static part => part.Value.ToString(CultureInfo.InvariantCulture) + " " + part.Unit)
            .ToArray();
        return parts.Length == 0 ? "less than a minute" : string.Join(" ", parts);
    }
}
