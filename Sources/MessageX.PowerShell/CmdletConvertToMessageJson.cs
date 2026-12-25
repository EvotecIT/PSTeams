using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Shows the exact JSON a card becomes for one provider, without sending it.</summary>
/// <remarks>Paste the Teams card content into the Adaptive Cards designer, or the Slack JSON into Block Kit Builder, to see it.</remarks>
/// <example>
/// <summary>Preview the Slack version of a card</summary>
/// <code>New-MessageCard -Title 'Backup finished' -Severity Success | ConvertTo-MessageJson -Provider Slack</code>
/// </example>
[Cmdlet(VerbsData.ConvertTo, "MessageJson")]
[OutputType(typeof(string))]
public sealed class CmdletConvertToMessageJson : PSCmdlet {
    // The serializers need a target to choose the webhook envelope. These addresses never receive a request.
    private static readonly Uri SlackPreview = new("https://hooks.slack.com/services/preview/preview/preview");
    private static readonly Uri DiscordPreview =
        new("https://discord.com/api/webhooks/100000000000000000/" + new string('0', 20));

    /// <summary>Card to render.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
    public MessageCard Card { get; set; } = null!;

    /// <summary>Provider whose format is shown.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public MessageProviderName Provider { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteObject(Provider switch {
        MessageProviderName.Teams => TeamsJsonSerializer.Serialize(Card.ToTeamsMessage()),
        MessageProviderName.Slack => SlackJsonSerializer.Serialize(
            Card.ToSlackMessage(), SlackMessageTarget.ForIncomingWebhook(SlackPreview)),
        _ => DiscordJsonSerializer.Serialize(
            Card.ToDiscordMessage(),
            // Only a bot can send approval buttons.
            Card.Approval is null
                ? DiscordMessageTarget.ForIncomingWebhook(DiscordPreview)
                : DiscordMessageTarget.ForChannel("100000000000000000"))
    });
}
