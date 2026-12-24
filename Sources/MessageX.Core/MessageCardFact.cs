namespace MessageX.Core;

/// <summary>A label and value shown as one row of a <see cref="MessageCard"/>.</summary>
public sealed class MessageCardFact {
    /// <summary>Creates a fact. An empty value is shown as a dash.</summary>
    public MessageCardFact(string label, string? value) {
        if (string.IsNullOrWhiteSpace(label)) {
            throw new ArgumentException("A fact label is required.", nameof(label));
        }
        Label = label;
        Value = string.IsNullOrWhiteSpace(value) ? "-" : value!;
    }

    /// <summary>Literal label text.</summary>
    public string Label { get; }

    /// <summary>Literal value text.</summary>
    public string Value { get; }
}
