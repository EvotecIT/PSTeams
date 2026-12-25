namespace MessageX.Teams;

/// <summary>One choice of a <see cref="TeamsAdaptiveChoiceInput"/>.</summary>
public sealed class TeamsAdaptiveChoice {
    /// <summary>Creates a choice. The title is also the value when no value is given.</summary>
    public TeamsAdaptiveChoice(string title, string? value = null) {
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Value = value ?? title;
    }

    /// <summary>Text that people see.</summary>
    public string Title { get; }

    /// <summary>Value that the bot receives.</summary>
    public string Value { get; }
}
