using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Sends text or an Adaptive Card through a Teams Workflow webhook or a bot.</summary>
/// <example>
/// <summary>Send simple text</summary>
/// <code>Send-TeamsMessage 'Build finished' $Env:TEAMS_WORKFLOW_URL</code>
/// </example>
/// <example>
/// <summary>Send an Adaptive Card</summary>
/// <code>$card = New-TeamsAdaptiveCard { New-TeamsAdaptiveTextBlock 'Build failed' -Weight Bolder }; New-TeamsMessage $card -Summary 'Build failed' | Send-TeamsMessage -Target (New-TeamsWebhookTarget $Env:TEAMS_WORKFLOW_URL)</code>
/// </example>
/// <example>
/// <summary>Start a thread with a bot and add replies</summary>
/// <code>$started = Send-TeamsMessage 'Site updates started' -Target (New-TeamsConversationTarget $channelLink) -Connection $bot -PassThru; Send-TeamsMessage 'Site 1 is ready' -ReplyTo $started.Reference -Connection $bot</code>
/// </example>
[Cmdlet(VerbsCommunications.Send, "TeamsMessage", SupportsShouldProcess = true, DefaultParameterSetName = "Typed")]
[OutputType(typeof(TeamsDeliveryResult))]
public sealed class CmdletSendTeamsMessage : MessageHttpCmdletBase {
    private TeamsClient? _client;

    /// <summary>Message created by New-TeamsMessage.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ParameterSetName = "Typed")]
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ParameterSetName = "TypedReply")]
    public TeamsMessageRequest Message { get; set; } = null!;

    /// <summary>Simple message text. Teams applies basic Markdown to it.</summary>
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "Text")]
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "TextReply")]
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "WebhookText")]
    public string Text { get; set; } = string.Empty;

    /// <summary>Target created by New-TeamsWebhookTarget or New-TeamsConversationTarget.</summary>
    [Parameter(Mandatory = true, Position = 1, ParameterSetName = "Typed")]
    [Parameter(Mandatory = true, ParameterSetName = "Text")]
    public TeamsMessageTarget Target { get; set; } = null!;

    /// <summary>Reference of the message to answer. In a channel, the answer joins its thread. This needs a bot.</summary>
    [Parameter(Mandatory = true, ParameterSetName = "TypedReply")]
    [Parameter(Mandatory = true, ParameterSetName = "TextReply")]
    public MessageReference ReplyTo { get; set; } = null!;

    /// <summary>Workflow webhook address. Treat it as a secret.</summary>
    [Parameter(Mandatory = true, Position = 1, ParameterSetName = "WebhookText")]
    public Uri WebhookUri { get; set; } = null!;

    /// <summary>Bot connection created by New-TeamsConnection. Required for channels, chats, people, and replies.</summary>
    [Parameter(ParameterSetName = "Typed")]
    [Parameter(ParameterSetName = "Text")]
    [Parameter(Mandatory = true, ParameterSetName = "TypedReply")]
    [Parameter(Mandatory = true, ParameterSetName = "TextReply")]
    public TeamsConnection? Connection { get; set; }

    /// <summary>Returns the delivery result.</summary>
    [Parameter]
    public SwitchParameter PassThru { get; set; }

    /// <inheritdoc />
    protected override Task BeginProcessingAsync() {
        if (Connection is null && Target?.DeliveryMethod == TeamsDeliveryMethod.Bot) {
            ThrowTerminatingError(new ErrorRecord(
                new PSArgumentException("This Teams target requires -Connection. Create one with New-TeamsConnection."),
                "TeamsConnectionRequired",
                ErrorCategory.InvalidArgument,
                Target));
        }
        _client = CreateTeamsClient(Connection);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        var message = Message ?? new TeamsMessageRequest { Text = Text };
        TeamsDeliveryResult result;
        if (ReplyTo is not null) {
            if (!ShouldProcess(ReplyTo.ConversationId, "Reply to Teams message")) {
                return;
            }
            result = await _client!.ReplyAsync(message, ReplyTo, CancelToken).ConfigureAwait(false);
        } else {
            var target = Target ?? TeamsMessageTarget.ForWorkflowWebhook(WebhookUri);
            if (!ShouldProcess(target.ToString(), "Send Teams message")) {
                return;
            }
            result = await _client!.SendAsync(message, target, CancelToken).ConfigureAwait(false);
        }
        if (!result.IsSuccess) {
            WriteError(TeamsPowerShellDeliverySupport.CreateDeliveryFailureError(result, "Send-TeamsMessage"));
        }
        if (PassThru) {
            WriteObject(result);
        }
    }

    /// <inheritdoc />
    public override void Dispose() {
        _client?.Dispose();
        _client = null;
        base.Dispose();
    }
}
