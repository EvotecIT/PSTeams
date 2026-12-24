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
