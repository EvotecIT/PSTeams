namespace MessageX.Teams;

/// <summary>A date picker. The bot receives the date as <c>yyyy-MM-dd</c>.</summary>
public sealed class TeamsAdaptiveDateInput : TeamsAdaptiveInput {
    /// <inheritdoc />
    public override string Type => "Input.Date";

    /// <summary>Initial date. The time is ignored.</summary>
    public DateTime? Value { get; set; }

    /// <summary>First date that can be selected.</summary>
    public DateTime? Minimum { get; set; }

    /// <summary>Last date that can be selected.</summary>
    public DateTime? Maximum { get; set; }
}
