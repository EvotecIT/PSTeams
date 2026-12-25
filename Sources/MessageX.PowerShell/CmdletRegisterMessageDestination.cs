using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Names a Teams, Slack, or Discord destination so that Send-Message can use it.</summary>
/// <remarks>
/// Destinations stay in memory until the PowerShell process ends. Nothing is written to disk, so register them
/// in a script or profile and read webhook addresses and tokens from a secret store.
/// </remarks>
/// <example>
/// <summary>Register a Teams Workflow and a Slack webhook</summary>
/// <code>Register-MessageDestination -Name Ops -Uri $Env:TEAMS_WORKFLOW_URL -Provider Teams; Register-MessageDestination -Name DevSlack -Uri $Env:SLACK_WEBHOOK_URL</code>
/// </example>
/// <example>
/// <summary>Register a Slack channel that uses a bot</summary>
/// <code>$connection = New-SlackConnection -BotToken $secureToken; Register-MessageDestination -Name Releases -Target (New-SlackConversationTarget -ConversationId 'C0123456789') -Connection $connection</code>
/// </example>
/// <example>
/// <summary>Register a Teams channel that uses a bot</summary>
/// <code>$bot = New-TeamsConnection -AppId $appId -TenantId $tenantId -ClientSecret $secret; Register-MessageDestination -Name Ops -Target (New-TeamsConversationTarget $channelLink) -Connection $bot</code>
/// </example>
[Cmdlet(VerbsLifecycle.Register, "MessageDestination", DefaultParameterSetName = "Uri")]
[OutputType(typeof(IMessageDestination))]
public sealed class CmdletRegisterMessageDestination : MessageHttpCmdletBase {
    /// <summary>Name used with Send-Message -To. Registering the same name again replaces it.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    [ValidateNotNullOrEmpty]
    public string Name { get; set; } = string.Empty;

    /// <summary>Webhook address. Treat it as a secret.</summary>
    [Parameter(Mandatory = true, Position = 1, ParameterSetName = "Uri")]
    public Uri Uri { get; set; } = null!;

    /// <summary>Webhook provider. Slack and Discord are recognized from the address; Teams Workflows must be named.</summary>
    [Parameter(ParameterSetName = "Uri")]
    public MessageProviderName? Provider { get; set; }

    /// <summary>Target created by a New-Teams*Target, New-Slack*Target, or New-Discord*Target command.</summary>
    [Parameter(Mandatory = true, ParameterSetName = "Target")]
    public PSObject Target { get; set; } = null!;

    /// <summary>Teams, Slack, or Discord bot connection. Required for channel, thread, and direct-message targets.</summary>
    [Parameter(ParameterSetName = "Target")]
    public PSObject? Connection { get; set; }

    /// <summary>Returns the registered destination.</summary>
    [Parameter]
    public SwitchParameter PassThru { get; set; }

    /// <inheritdoc />
    protected override Task ProcessRecordAsync() {
        IDisposable? ownedClient = null;
        try {
            var target = ParameterSetName == "Uri" ? CreateWebhookTarget() : Target.BaseObject;
            var destination = CreateDestination(target, Connection?.BaseObject, out ownedClient);
            MessageDestinationRegistry.Set(destination, ownedClient);
            if (PassThru) {
                WriteObject(destination);
            }
        } catch (ArgumentException exception) {
            ownedClient?.Dispose();
            ThrowTerminatingError(new ErrorRecord(
                exception, "MessageDestinationInvalid", ErrorCategory.InvalidArgument, Name));
        }
        return Task.CompletedTask;
    }

    private object CreateWebhookTarget() {
        var provider = Provider ?? (Uri.IsAbsoluteUri ? Uri.Host.ToLowerInvariant() : string.Empty) switch {
            "hooks.slack.com" or "hooks.slack-gov.com" => MessageProviderName.Slack,
            "discord.com" => MessageProviderName.Discord,
            _ => throw new ArgumentException(
                "The provider cannot be recognized from this address. Use -Provider Teams for a Teams Workflow.")
        };
        return provider switch {
            MessageProviderName.Teams => TeamsMessageTarget.ForWorkflowWebhook(Uri, Name),
            MessageProviderName.Slack => SlackMessageTarget.ForIncomingWebhook(Uri, Name),
            _ => DiscordMessageTarget.ForIncomingWebhook(Uri, displayName: Name)
        };
    }

    private IMessageDestination CreateDestination(object target, object? connection, out IDisposable? ownedClient) {
        ownedClient = null;
        switch (target) {
            case TeamsMessageTarget teams when connection is null or TeamsConnection:
                if (teams.DeliveryMethod == TeamsDeliveryMethod.Bot && connection is null) {
                    throw new ArgumentException("This Teams target requires -Connection.");
                }
                var teamsClient = CreateTeamsClient(connection as TeamsConnection);
                ownedClient = teamsClient;
                return new TeamsDestination(teams, Name, teamsClient);
            case SlackMessageTarget slack when connection is null or SlackConnection:
                if (slack.DeliveryMethod != SlackDeliveryMethod.IncomingWebhook && connection is null) {
                    throw new ArgumentException("This Slack target requires -Connection.");
                }
                var slackClient = CreateSlackClient(connection as SlackConnection);
                ownedClient = slackClient;
                return new SlackDestination(slack, Name, slackClient);
            case DiscordMessageTarget discord when connection is null or DiscordConnection:
                if (discord.DeliveryMethod != DiscordDeliveryMethod.IncomingWebhook && connection is null) {
                    throw new ArgumentException("This Discord target requires -Connection.");
                }
                var discordClient = CreateDiscordClient(connection as DiscordConnection);
                ownedClient = discordClient;
                return new DiscordDestination(discord, Name, discordClient);
            default:
                throw new ArgumentException(
                    "Use a Teams, Slack, or Discord target, with a connection from the same provider.");
        }
    }
}
