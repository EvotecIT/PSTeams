namespace MessageX.Slack;

/// <summary>What a Slack date picker asks for.</summary>
public enum SlackDatePickerKind {
    /// <summary>A date.</summary>
    Date,
    /// <summary>A time of day.</summary>
    Time,
    /// <summary>A date and a time. Slack does not allow this kind next to a section.</summary>
    DateTime
}
