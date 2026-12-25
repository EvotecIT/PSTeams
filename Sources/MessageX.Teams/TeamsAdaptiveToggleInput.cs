namespace MessageX.Teams;

/// <summary>A checkbox. The bot receives <c>true</c> or <c>false</c>.</summary>
public sealed class TeamsAdaptiveToggleInput : TeamsAdaptiveInput {
    /// <inheritdoc />
    public override string Type => "Input.Toggle";

    /// <summary>Text next to the checkbox.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Whether the checkbox is selected at the start.</summary>
    public bool Checked { get; set; }
}
