namespace MessageX.Slack;

/// <summary>Lets people choose a date, a time, or both.</summary>
public sealed class SlackDatePickerElement : SlackInteractiveElement {
    /// <inheritdoc />
    public override string Type => Kind switch {
        SlackDatePickerKind.Time => "timepicker",
        SlackDatePickerKind.DateTime => "datetimepicker",
        _ => "datepicker"
    };

    /// <summary>What to ask for.</summary>
    public SlackDatePickerKind Kind { get; set; }

    /// <summary>Date or time already chosen. Dates and times are shown as written, without a time zone change.</summary>
    public DateTimeOffset? InitialValue { get; set; }

    /// <summary>Text shown before a choice is made, up to 150 characters. Not used when both a date and a time are asked for.</summary>
    public string? Placeholder { get; set; }
}
