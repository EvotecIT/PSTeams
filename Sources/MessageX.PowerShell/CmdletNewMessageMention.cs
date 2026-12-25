using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a mention that notifies a person or group in Teams, Slack, and Discord.</summary>
/// <remarks>Set an identifier for each provider you use. A provider without one shows the name and notifies nobody.</remarks>
/// <example>
/// <summary>Notify the same person on every provider</summary>
/// <code>$anna = New-MessageMention 'Anna Nowak' -TeamsUserId 'anna@example.com' -SlackId 'U012AB3CD' -DiscordUserId '123456789012345678'; New-MessageCard -Title 'Disk is full' -Severity Critical -Mentions $anna</code>
/// </example>
[Cmdlet(VerbsCommon.New, "MessageMention", DefaultParameterSetName = "User")]
[OutputType(typeof(MessageCardMention))]
public sealed class CmdletNewMessageMention : PSCmdlet {
    /// <summary>Display name, without an at sign.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Teams user principal name or Microsoft Entra object identifier.</summary>
    [Parameter]
    public string? TeamsUserId { get; set; }

    /// <summary>Slack user identifier (U...) or user group identifier (S...).</summary>
    [Parameter]
    public string? SlackId { get; set; }

    /// <summary>Discord user identifier.</summary>
    [Parameter(ParameterSetName = "User")]
    public string? DiscordUserId { get; set; }

    /// <summary>Discord role identifier.</summary>
    [Parameter(ParameterSetName = "Role", Mandatory = true)]
    public string? DiscordRoleId { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteObject(new MessageCardMention(Name) {
        TeamsUserId = TeamsUserId,
        SlackId = SlackId,
        DiscordUserId = DiscordUserId,
        DiscordRoleId = DiscordRoleId
    });
}
