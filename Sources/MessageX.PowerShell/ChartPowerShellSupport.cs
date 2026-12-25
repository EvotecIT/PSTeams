using System.Collections;
using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Reads chart values from PowerShell objects.</summary>
internal static class ChartPowerShellSupport {
    /// <summary>Returns one series per value property. A single dictionary becomes one series of its keys and values.</summary>
    public static List<(string Name, List<(string Label, double Value)> Points)> Read(
        List<PSObject> items,
        string? label,
        string[]? values) {
        if (label is null && values is null && items.Count == 1 && items[0].BaseObject is IDictionary dictionary) {
            var points = dictionary.Cast<DictionaryEntry>()
                .Select(static entry => (ToLabel(entry.Key), ToNumber(entry.Value, ToLabel(entry.Key))))
                .ToList();
            return new() { ("Value", points) };
        }
        label ??= "Name";
        return (values ?? new[] { "Count" }).Select(name => (name, items.Select(item => (
            ToLabel(MessageCardPowerShellSupport.ReadProperty(item, label)),
            ToNumber(MessageCardPowerShellSupport.ReadProperty(item, name), name))).ToList())).ToList();
    }

    private static string ToLabel(object? value) => MessageCardPowerShellSupport.ToText(value) ?? string.Empty;

    private static double ToNumber(object? value, string name) {
        if (MessageCardPowerShellSupport.Unwrap(value) is not null &&
            LanguagePrimitives.TryConvertTo<double>(value, out var number)) {
            return number;
        }
        throw new ArgumentException($"The chart value '{name}' is missing or not a number.");
    }
}
