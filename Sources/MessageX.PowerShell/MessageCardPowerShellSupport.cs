using System.Collections;
using System.Globalization;
using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Converts friendly PowerShell values to message card content.</summary>
internal static class MessageCardPowerShellSupport {
    public static ErrorRecord DestinationNotFound(string name) => new(
        new ItemNotFoundException(
            $"Message destination '{name}' is not registered. Use Register-MessageDestination first."),
        "MessageDestinationNotFound",
        ErrorCategory.ObjectNotFound,
        name);

    public static ErrorRecord DeliveryFailed(MessageDestinationResult result) => new(
        new MessageDeliveryException(
            $"Message operation failed for '{result.Destination.Name}' ({result.Provider}). {result.ErrorMessage}",
            result.ErrorKind,
            result.Delivery?.StatusCode,
            result.Delivery?.ProviderCode),
        "MessageDeliveryFailed",
        ErrorCategory.ConnectionError,
        result.Destination.Name);

    public static void AddFacts(MessageCard card, IDictionary? facts) {
        if (facts is null) {
            return;
        }
        foreach (DictionaryEntry entry in facts) {
            card.Facts.Add(new MessageCardFact(ToText(entry.Key)!, ToText(entry.Value)));
        }
    }

    public static void AddLinks(MessageCard card, object? links) {
        links = links is PSObject wrapper ? wrapper.BaseObject : links;
        if (links is null) {
            return;
        }
        if (links is IDictionary dictionary) {
            foreach (DictionaryEntry entry in dictionary) {
                card.Links.Add(new MessageCardLink(ToText(entry.Key)!, ToUri(entry.Value)));
            }
            return;
        }
        card.Links.Add(new MessageCardLink("Open", ToUri(links)));
    }

    public static void AddMentions(MessageCard card, IEnumerable<MessageCardMention>? mentions) {
        foreach (var mention in mentions ?? Array.Empty<MessageCardMention>()) {
            card.Mentions.Add(mention);
        }
    }

    public static void AddFiles(MessageCard card, IEnumerable<object?>? files, SessionState session) {
        foreach (var item in files ?? Array.Empty<object?>()) {
            var value = item is PSObject wrapper ? wrapper.BaseObject : item;
            card.Files.Add(value switch {
                MessageCardFile file => file,
                FileInfo info => MessageCardFile.FromFile(info.FullName),
                string path => MessageCardFile.FromFile(session.Path.GetUnresolvedProviderPathFromPSPath(path)),
                _ => throw new ArgumentException("Files must be paths, FileInfo objects, or MessageCardFile objects.")
            });
        }
    }

    /// <summary>Turns objects or dictionaries into a table. The first object decides the columns.</summary>
    public static MessageCardTable? ToTable(object?[]? items) {
        if (items is null || items.Length == 0) {
            return null;
        }
        if (items.Length == 1 && Unwrap(items[0]) is MessageCardTable ready) {
            return ready;
        }
        var columns = PropertyNames(items[0]);
        if (columns.Length is 0 or > MessageCardTable.MaximumColumns) {
            throw new ArgumentException(
                $"A table needs objects with 1 to {MessageCardTable.MaximumColumns} properties, but the first object has {columns.Length}. Choose them with Select-Object.");
        }
        var table = new MessageCardTable(columns);
        foreach (var item in items) {
            table.AddRow(columns.Select(column => ToText(ReadProperty(item, column))).ToArray());
        }
        return table;
    }

    private static string[] PropertyNames(object? item) => Unwrap(item) switch {
        IDictionary dictionary => dictionary.Keys.Cast<object>().Select(static key => ToText(key) ?? string.Empty).ToArray(),
        null or IConvertible => throw new ArgumentException(
            "A table needs objects with properties, such as the output of Select-Object."),
        _ => PSObject.AsPSObject(item).Properties.Where(static property => property.IsGettable)
            .Select(static property => property.Name).ToArray()
    };

    internal static object? ReadProperty(object? item, string name) {
        switch (Unwrap(item)) {
            case null:
                return null;
            case IDictionary dictionary:
                var key = dictionary.Keys.Cast<object>().FirstOrDefault(candidate =>
                    string.Equals(ToText(candidate), name, StringComparison.OrdinalIgnoreCase));
                return key is null ? null : dictionary[key];
        }
        try {
            return PSObject.AsPSObject(item).Properties[name]?.Value;
        } catch (GetValueException) {
            // Some properties, such as the exit code of a running process, cannot be read. PowerShell shows them as empty.
            return null;
        }
    }

    internal static object? Unwrap(object? value) => value is PSObject wrapper ? wrapper.BaseObject : value;

    private static Uri ToUri(object? value) {
        value = value is PSObject wrapper ? wrapper.BaseObject : value;
        if (value is Uri uri) {
            return uri;
        }
        return Uri.TryCreate(value as string, UriKind.Absolute, out var parsed)
            ? parsed
            : throw new ArgumentException("Links must be an HTTPS URL or a dictionary of titles and HTTPS URLs.");
    }

    internal static string? ToText(object? value) {
        value = value is PSObject wrapper ? wrapper.BaseObject : value;
        return value switch {
            null => null,
            string text => text,
            IEnumerable items => string.Join(", ", items.Cast<object?>().Select(ToText)),
            _ => Convert.ToString(value, CultureInfo.CurrentCulture)
        };
    }
}
