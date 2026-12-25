namespace MessageX.Teams;

/// <summary>A gauge that shows one value on a scale.</summary>
public sealed class TeamsAdaptiveGauge : TeamsAdaptiveCardElement {
    /// <inheritdoc />
    public override string Type => "Chart.Gauge";

    /// <summary>Title above the gauge.</summary>
    public string? Title { get; set; }

    /// <summary>Text below the value.</summary>
    public string? SubLabel { get; set; }

    /// <summary>Value the needle points to.</summary>
    public double Value { get; set; }

    /// <summary>Start of the scale.</summary>
    public double Minimum { get; set; }

    /// <summary>End of the scale.</summary>
    public double Maximum { get; set; } = 100;

    /// <summary>Shows the value as a fraction, such as 7/10, instead of a percentage.</summary>
    public bool ShowAsFraction { get; set; }

    /// <summary>Colored parts of the scale. Together they are as long as the scale.</summary>
    public List<TeamsGaugeSegment> Segments { get; } = new();
}
