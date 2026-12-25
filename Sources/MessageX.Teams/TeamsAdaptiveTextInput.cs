namespace MessageX.Teams;

/// <summary>A text field.</summary>
public sealed class TeamsAdaptiveTextInput : TeamsAdaptiveInput {
    /// <inheritdoc />
    public override string Type => "Input.Text";

    /// <summary>Initial text.</summary>
    public string? Value { get; set; }

    /// <summary>Hint shown while the field is empty.</summary>
    public string? Placeholder { get; set; }

    /// <summary>Allows several lines.</summary>
    public bool Multiline { get; set; }

    /// <summary>Largest number of characters.</summary>
    public int? MaximumLength { get; set; }
}
