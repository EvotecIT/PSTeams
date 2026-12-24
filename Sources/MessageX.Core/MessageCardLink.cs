namespace MessageX.Core;

/// <summary>A link button shown on a <see cref="MessageCard"/>.</summary>
public sealed class MessageCardLink {
    /// <summary>Creates a link to an absolute HTTPS address.</summary>
    public MessageCardLink(string title, Uri url) {
        if (string.IsNullOrWhiteSpace(title)) {
            throw new ArgumentException("A link title is required.", nameof(title));
        }
        if (url is null) {
            throw new ArgumentNullException(nameof(url));
        }
        Title = title;
        Url = MessageCard.RequireHttps(url, nameof(url));
    }

    /// <summary>Button text.</summary>
    public string Title { get; }

    /// <summary>Absolute HTTPS address.</summary>
    public Uri Url { get; }
}
