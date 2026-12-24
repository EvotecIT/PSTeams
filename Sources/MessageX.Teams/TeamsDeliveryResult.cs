namespace MessageX.Teams;

/// <summary>Outcome of one Teams delivery.</summary>
public sealed class TeamsDeliveryResult : MessageDeliveryResult {
    /// <summary>Creates an empty Teams result.</summary>
    public TeamsDeliveryResult()
        : base(MessageProviders.Teams) {
    }

    /// <summary>How the message was delivered.</summary>
    public TeamsDeliveryMethod DeliveryMethod { get; set; }

    /// <summary>Safe target name without the webhook address.</summary>
    public string Target { get; set; } = string.Empty;

    /// <summary>Response text from Teams.</summary>
    public string? ResponseBody { get; set; }
}
