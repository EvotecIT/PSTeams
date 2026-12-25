namespace MessageX.Teams;

/// <summary>A list of choices.</summary>
public sealed class TeamsAdaptiveChoiceInput : TeamsAdaptiveInput {
    /// <inheritdoc />
    public override string Type => "Input.ChoiceSet";

    /// <summary>Available choices.</summary>
    public List<TeamsAdaptiveChoice> Choices { get; } = new();

    /// <summary>Values selected at the start.</summary>
    public List<string> SelectedValues { get; } = new();

    /// <summary>Allows several choices. The bot receives their values separated by commas.</summary>
    public bool Multiple { get; set; }

    /// <summary>Shows all choices instead of a menu.</summary>
    public bool Expanded { get; set; }

    /// <summary>Hint shown while nothing is selected in the menu.</summary>
    public string? Placeholder { get; set; }
}
