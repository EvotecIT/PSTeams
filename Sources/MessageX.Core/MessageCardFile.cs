using System.Text;

namespace MessageX.Core;

/// <summary>
/// A file sent with a <see cref="MessageCard"/>. Discord and Slack bots deliver it. Teams Workflow and Slack
/// webhooks cannot carry files, so the card names the files that are missing there.
/// </summary>
public sealed class MessageCardFile {
    private const int MaximumNameLength = 200;
    private const int MaximumDescriptionLength = 1000;
    private readonly byte[] _content;

    private MessageCardFile(string name, byte[] content, string? description) {
        if (string.IsNullOrWhiteSpace(name) || name.Length > MaximumNameLength || name.Any(char.IsControl) ||
            name.IndexOfAny(new[] { '/', '\\', ':', '*', '?', '"', '<', '>', '|' }) >= 0) {
            throw new ArgumentException(
                $"A file name can have up to {MaximumNameLength} characters and cannot contain a path or \\ / : * ? \" < > |.", nameof(name));
        }
        if (content.Length == 0) {
            throw new ArgumentException($"The file '{name}' is empty.", nameof(content));
        }
        if (content.Length > MessageCard.MaximumFilesLength) {
            throw TooLarge(name);
        }
        Name = name.Trim();
        Description = MessageCard.Shorten(MessageCard.SingleLine(description), MaximumDescriptionLength);
        _content = content;
    }

    /// <summary>File name shown to readers.</summary>
    public string Name { get; }

    /// <summary>Description for screen readers.</summary>
    public string? Description { get; }

    /// <summary>Size in bytes.</summary>
    public int Length => _content.Length;

    /// <summary>Reads a file from disk.</summary>
    public static MessageCardFile FromFile(string path, string? description = null) {
        if (string.IsNullOrWhiteSpace(path)) {
            throw new ArgumentException("A file path is required.", nameof(path));
        }
        var file = new FileInfo(path);
        if (file.Exists && file.Length > MessageCard.MaximumFilesLength) {
            throw TooLarge(file.Name);
        }
        return new MessageCardFile(file.Name, File.ReadAllBytes(file.FullName), description);
    }

    /// <summary>Creates a file from bytes. The content is copied.</summary>
    public static MessageCardFile FromBytes(string name, byte[] content, string? description = null) =>
        new(name, (byte[])(content ?? throw new ArgumentNullException(nameof(content))).Clone(), description);

    /// <summary>Creates a UTF-8 text file, such as a log or CSV report.</summary>
    public static MessageCardFile FromText(string name, string content, string? description = null) =>
        new(name, Encoding.UTF8.GetBytes(content ?? throw new ArgumentNullException(nameof(content))), description);

    /// <summary>Returns a copy of the content.</summary>
    public byte[] ToArray() => (byte[])_content.Clone();

    private static ArgumentException TooLarge(string name) =>
        new($"The file '{name}' is larger than {MessageCard.MaximumFilesLength / (1024 * 1024)} MB.");
}
