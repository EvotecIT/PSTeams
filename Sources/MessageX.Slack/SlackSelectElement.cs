namespace MessageX.Slack;

/// <summary>A Slack select menu with fixed options, people, conversations, or channels.</summary>
public sealed class SlackSelectElement : SlackInteractiveElement {
    /// <inheritdoc />
    public override string Type => (Multiple ? "multi_" : string.Empty) + Source switch {
        SlackSelectSource.Users => "users_select",
        SlackSelectSource.Conversations => "conversations_select",
        SlackSelectSource.Channels => "channels_select",
        _ => "static_select"
    };

    /// <summary>What people can choose from.</summary>
    public SlackSelectSource Source { get; set; }

    /// <summary>Lets people choose more than one item.</summary>
    public bool Multiple { get; set; }

    /// <summary>Most items people can choose when <see cref="Multiple"/> is set.</summary>
    public int? MaximumSelected { get; set; }

    /// <summary>Text shown before a choice is made, up to 150 characters.</summary>
    public string? Placeholder { get; set; }

    /// <summary>Up to 100 options, used when <see cref="Source"/> is <see cref="SlackSelectSource.Options"/>.</summary>
    public List<SlackOption> Options { get; } = new();

    /// <summary>Values already chosen: option values, or Slack user, conversation, or channel identifiers.</summary>
    public List<string> InitialValues { get; } = new();
}
