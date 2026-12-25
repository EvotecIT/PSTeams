namespace MessageX.Core;

/// <summary>Announces a new product version with its most important changes.</summary>
public sealed class MessageRelease {
    /// <summary>Product name.</summary>
    public string Product { get; set; } = string.Empty;

    /// <summary>Released version.</summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>Short introduction.</summary>
    public string? Text { get; set; }

    /// <summary>Changes that need action from users. They are listed first.</summary>
    public IList<string> BreakingChanges { get; } = new List<string>();

    /// <summary>The most important changes.</summary>
    public IList<string> Changes { get; } = new List<string>();

    /// <summary>When the version was published.</summary>
    public DateTimeOffset? PublishedAt { get; set; }

    /// <summary>HTTPS page with the release notes.</summary>
    public Uri? ReleaseNotesUrl { get; set; }

    /// <summary>HTTPS download page.</summary>
    public Uri? DownloadUrl { get; set; }

    /// <summary>Creates a card that can be changed further before it is sent.</summary>
    public MessageCard ToCard() {
        if (string.IsNullOrWhiteSpace(Product) || string.IsNullOrWhiteSpace(Version)) {
            throw new ArgumentException("A release requires a product and a version.");
        }
        var sections = new[] {
            Text,
            Section("Breaking changes", BreakingChanges),
            Section("What's new", Changes)
        }.Where(static section => !string.IsNullOrWhiteSpace(section));
        var card = new MessageCard {
            Title = $"{Product.Trim()} {Version.Trim()} is available",
            Text = string.Join("\n\n", sections),
            Severity = MessageSeverity.Information,
            Timestamp = PublishedAt
        };
        if (ReleaseNotesUrl is not null) {
            card.Links.Add(new MessageCardLink("Release notes", ReleaseNotesUrl));
        }
        if (DownloadUrl is not null) {
            card.Links.Add(new MessageCardLink("Download", DownloadUrl));
        }
        return card;
    }

    private static string? Section(string heading, IEnumerable<string> items) {
        var lines = items.Where(static item => !string.IsNullOrWhiteSpace(item))
            .Select(static item => "\u2022 " + item.Trim()).ToArray();
        return lines.Length == 0 ? null : heading + "\n" + string.Join("\n", lines);
    }
}
