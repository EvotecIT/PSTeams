namespace MessageX.Teams;

/// <summary>Base for Adaptive Card buttons and select actions that work through a Teams Workflow.</summary>
public abstract class TeamsAdaptiveAction {
    private protected TeamsAdaptiveAction() {
    }

    /// <summary>Adaptive Cards action type.</summary>
    public abstract string Type { get; }

    /// <summary>Optional action identifier.</summary>
    public string? Id { get; set; }

    /// <summary>Button text.</summary>
    public string? Title { get; set; }

    /// <summary>Button look.</summary>
    public TeamsActionStyle? Style { get; set; }

    /// <summary>Optional HTTPS address of a button icon.</summary>
    public Uri? IconUrl { get; set; }
}
