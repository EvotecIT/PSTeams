namespace MessageX.Core;

/// <summary>One line of a <see cref="MessageDigest"/>.</summary>
public sealed class MessageDigestItem {
    /// <summary>Creates a line.</summary>
    public MessageDigestItem(string title, MessageSeverity severity = MessageSeverity.None, string? details = null) {
        if (string.IsNullOrWhiteSpace(title)) {
            throw new ArgumentException("A digest item requires a title.", nameof(title));
        }
        if (!Enum.IsDefined(typeof(MessageSeverity), severity)) {
            throw new ArgumentOutOfRangeException(nameof(severity));
        }
        Title = title;
        Severity = severity;
        Details = details;
    }

    /// <summary>What happened.</summary>
    public string Title { get; }

    /// <summary>How serious it is. The most serious items are listed first.</summary>
    public MessageSeverity Severity { get; }

    /// <summary>Optional short explanation.</summary>
    public string? Details { get; }
}
