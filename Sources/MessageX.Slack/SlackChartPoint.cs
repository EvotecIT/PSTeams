namespace MessageX.Slack;

/// <summary>One value in a Slack chart.</summary>
public sealed class SlackChartPoint {
    /// <summary>Creates an empty point.</summary>
    public SlackChartPoint() {
    }

    /// <summary>Creates a point.</summary>
    public SlackChartPoint(string label, double value) {
        Label = label;
        Value = value;
    }

    /// <summary>Name of the slice or category, up to 20 characters.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Value. Pie slices must be larger than zero.</summary>
    public double Value { get; set; }
}
