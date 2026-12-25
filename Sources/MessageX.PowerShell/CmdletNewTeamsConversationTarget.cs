using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a target for a channel, chat, or person that a Teams bot can reach.</summary>
/// <example>
/// <summary>Use the link that Teams copies for a channel</summary>
/// <code>New-TeamsConversationTarget 'https://teams.microsoft.com/l/channel/19%3Aabc%40thread.tacv2/Releases' -DisplayName 'Releases'</code>
/// </example>
/// <example>
/// <summary>Send direct messages to a person</summary>
/// <code>New-TeamsConversationTarget -UserId '00000000-0000-0000-0000-000000000000' -DisplayName 'Anna Nowak'</code>
/// </example>
[Cmdlet(VerbsCommon.New, "TeamsConversationTarget", DefaultParameterSetName = "Channel")]
[OutputType(typeof(TeamsMessageTarget))]
public sealed class CmdletNewTeamsConversationTarget : PSCmdlet {
    /// <summary>Channel identifier, or the link to the channel.</summary>
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "Channel")]
    public string Channel { get; set; } = string.Empty;

    /// <summary>Conversation identifier that the bot received from Teams.</summary>
    [Parameter(Mandatory = true, ParameterSetName = "Chat")]
    public string ChatId { get; set; } = string.Empty;

    /// <summary>Microsoft Entra object identifier of the person. Email addresses do not work.</summary>
    [Parameter(Mandatory = true, ParameterSetName = "User")]
    public string UserId { get; set; } = string.Empty;

    /// <summary>Name shown in results and errors.</summary>
    [Parameter]
    public string? DisplayName { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteObject(ParameterSetName switch {
        "Chat" => TeamsMessageTarget.ForChat(ChatId, DisplayName),
        "User" => TeamsMessageTarget.ForUser(UserId, DisplayName),
        _ => TeamsMessageTarget.ForChannel(Channel, DisplayName)
    });
}
