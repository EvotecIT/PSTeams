namespace MessageX.Teams;

/// <summary>Base for everything that can be placed in an Adaptive Card.</summary>
public abstract class TeamsAdaptiveCardElement {
    private protected TeamsAdaptiveCardElement() {
    }

    /// <summary>Adaptive Cards element type.</summary>
    public abstract string Type { get; }

    /// <summary>Identifier used by <see cref="TeamsAdaptiveToggleVisibilityAction"/> and by input fields.</summary>
    public string? Id { get; set; }

    /// <summary>Space above the element.</summary>
    public TeamsSpacing? Spacing { get; set; }

    /// <summary>Draws a line above the element.</summary>
    public bool Separator { get; set; }

    /// <summary>Height behavior.</summary>
    public TeamsElementHeight? Height { get; set; }

    /// <summary>Hides the element until an action shows it.</summary>
    public bool Hidden { get; set; }
}
