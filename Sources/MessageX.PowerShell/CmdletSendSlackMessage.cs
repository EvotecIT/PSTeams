using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Sends simple or typed messages through Slack incoming webhooks or the authenticated Web API.</summary>
/// <example>
/// <summary>Send text to a channel</summary>
/// <code>Send-SlackMessage 'Build finished' -ConversationId 'C0123456789' -Connection $connection -PassThru</code>
/// </example>
/// <example>
/// <summary>Send a direct message to a person tomorrow morning</summary>
/// <code>Send-SlackMessage 'The maintenance starts at noon.' -Email 'anna@example.com' -SendAt (Get-Date).Date.AddDays(1).AddHours(8) -Connection $connection</code>
/// </example>
/// <example>
/// <summary>Show a message to one person in a channel</summary>
/// <code>Send-SlackMessage 'Your request was received.' -ConversationId 'C0123456789' -VisibleTo 'U0123456789' -Connection $connection</code>
/// </example>
[Cmdlet(VerbsCommunications.Send, "SlackMessage", SupportsShouldProcess = true, DefaultParameterSetName = "Typed")]
[OutputType(typeof(SlackDeliveryResult))]
public sealed class CmdletSendSlackMessage : SlackMessageCmdletBase {
    /// <summary>Typed Slack message.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ParameterSetName = "Typed")]
    public SlackMessageRequest Message { get; set; } = null!;

    /// <summary>Typed Slack webhook or conversation target.</summary>
    [Parameter(Mandatory = true, Position = 1, ParameterSetName = "Typed")]
    public SlackMessageTarget Target { get; set; } = null!;

    /// <summary>Simple message text.</summary>
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "WebhookText")]
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "ConversationText")]
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "EmailText")]
    public string Text { get; set; } = string.Empty;

    /// <summary>Secret incoming-webhook URI used by the simple webhook flow.</summary>
    [Parameter(Mandatory = true, Position = 1, ParameterSetName = "WebhookText")]
    public Uri WebhookUri { get; set; } = null!;

    /// <summary>Slack channel, direct-message, multiparty-message, or user identifier.</summary>
    [Parameter(Mandatory = true, Position = 1, ParameterSetName = "ConversationText")]
    public string ConversationId { get; set; } = string.Empty;

    /// <summary>Email address of the person who receives a direct message. The bot needs the users:read.email scope.</summary>
    [Parameter(Mandatory = true, ParameterSetName = "EmailText")]
    public string Email { get; set; } = string.Empty;

    /// <summary>Slack sends the message at this time, up to 120 days ahead. Use Get-SlackScheduledMessage to see it.</summary>
    [Parameter(ParameterSetName = "Typed")]
    [Parameter(ParameterSetName = "ConversationText")]
    [Parameter(ParameterSetName = "EmailText")]
    public DateTimeOffset? SendAt { get; set; }

    /// <summary>
    /// Identifier of the only channel member who sees the message. Slack shows it while the person is active and
    /// cannot change or delete it later.
    /// </summary>
    [Parameter(ParameterSetName = "Typed")]
    [Parameter(ParameterSetName = "ConversationText")]
    public string? VisibleTo { get; set; }

    /// <summary>Parent Slack timestamp when sending a simple conversation reply.</summary>
    [Parameter(Mandatory = false, ParameterSetName = "ConversationText")]
    public string? ThreadTimestamp { get; set; }

    /// <summary>Broadcasts a simple conversation reply to the parent conversation.</summary>
    [Parameter(Mandatory = false, ParameterSetName = "ConversationText")]
    public SwitchParameter ReplyBroadcast { get; set; }

    /// <summary>Returns the typed delivery result.</summary>
    [Parameter(Mandatory = false)]
    public SwitchParameter PassThru { get; set; }

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        if (SendAt is not null && VisibleTo is not null) {
            ThrowTerminatingError(new ErrorRecord(
                new ArgumentException("Slack cannot schedule a message for one person in a channel. Use -SendAt or -VisibleTo."),
                "SlackDeliveryOptionsConflict",
                ErrorCategory.InvalidArgument,
                null));
        }
        // An email address becomes a target only after Slack finds the person.
        var (message, target) = ResolveRequest();
        EnsureConnectionAvailable(target);
        var action = SendAt is not null
            ? $"Schedule Slack message for {SendAt.Value.ToLocalTime():g}"
            : $"Send Slack message using {target?.DeliveryMethod ?? SlackDeliveryMethod.WebApi}";
        if (!ShouldProcess(target?.ToString() ?? Email, action)) {
            return;
        }
        if (target is null) {
            var user = await Client.FindUserByEmailAsync(Email, CancelToken).ConfigureAwait(false);
            if (user is null) {
                WriteError(SlackPowerShellDeliverySupport.CreateUserNotFoundError(Email));
                return;
            }
            target = SlackMessageTarget.ForConversation(user.Id);
        }

        var result = SendAt is not null
            ? await Client.ScheduleAsync(message, target, SendAt.Value, CancelToken).ConfigureAwait(false)
            : VisibleTo is not null
                ? await Client.SendEphemeralAsync(message, target, VisibleTo, CancelToken).ConfigureAwait(false)
                : await Client.SendAsync(message, target, CancelToken).ConfigureAwait(false);
        if (!result.IsSuccess) {
            WriteError(SlackPowerShellDeliverySupport.CreateDeliveryFailureError(result, "Send-SlackMessage"));
        }
        if (PassThru) {
            WriteObject(result);
        }
    }

    private (SlackMessageRequest Message, SlackMessageTarget? Target) ResolveRequest() {
        return ParameterSetName switch {
            "WebhookText" => (
                new SlackMessageRequest { Text = Text },
                SlackMessageTarget.ForIncomingWebhook(WebhookUri)),
            "ConversationText" => (
                new SlackMessageRequest {
                    Text = Text,
                    ThreadTimestamp = ThreadTimestamp,
                    ReplyBroadcast = ReplyBroadcast.IsPresent
                },
                SlackMessageTarget.ForConversation(ConversationId)),
            "EmailText" => (new SlackMessageRequest { Text = Text }, null),
            _ => (Message, Target)
        };
    }

    private void EnsureConnectionAvailable(SlackMessageTarget? target) {
        if (target?.DeliveryMethod != SlackDeliveryMethod.IncomingWebhook && Connection is null) {
            ThrowTerminatingError(new ErrorRecord(
                new InvalidOperationException("A SlackConnection is required for authenticated conversation targets."),
                "SlackConnectionRequired",
                ErrorCategory.AuthenticationError,
                target?.ConversationId ?? Email));
        }
    }
}
