namespace MessageX.Teams;

/// <summary>One value in a Teams chart.</summary>
public sealed class TeamsChartPoint {
    /// <summary>Creates an empty point.</summary>
    public TeamsChartPoint() {
    }

    /// <summary>Creates a point.</summary>
    public TeamsChartPoint(string label, double value, TeamsChartColor? color = null) {
        Label = label;
        Value = value;
        Color = color;
    }

    /// <summary>Name of the bar, slice, or position on the horizontal axis. Dates such as 2026-01-31 also work.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Value.</summary>
    public double Value { get; set; }

    /// <summary>Color of this bar or slice. Charts with several series use the color of the series.</summary>
    public TeamsChartColor? Color { get; set; }
}
