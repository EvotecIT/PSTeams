using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Sends text or an Adaptive Card through a Teams Workflow webhook.</summary>
/// <example>
/// <summary>Send simple text</summary>
/// <code>Send-TeamsMessage 'Build finished' $Env:TEAMS_WORKFLOW_URL</code>
/// </example>
/// <example>
/// <summary>Send an Adaptive Card</summary>
/// <code>$card = New-TeamsAdaptiveCard { New-TeamsAdaptiveTextBlock 'Build failed' -Weight Bolder }; New-TeamsMessage $card -Summary 'Build failed' | Send-TeamsMessage -Target (New-TeamsWebhookTarget $Env:TEAMS_WORKFLOW_URL)</code>
/// </example>
[Cmdlet(VerbsCommunications.Send, "TeamsMessage", SupportsShouldProcess = true, DefaultParameterSetName = "Typed")]
[OutputType(typeof(TeamsDeliveryResult))]
public sealed class CmdletSendTeamsMessage : MessageHttpCmdletBase {
    private TeamsClient? _client;

    /// <summary>Message created by New-TeamsMessage.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ParameterSetName = "Typed")]
    public TeamsMessageRequest Message { get; set; } = null!;

    /// <summary>Target created by New-TeamsWebhookTarget.</summary>
    [Parameter(Mandatory = true, Position = 1, ParameterSetName = "Typed")]
    public TeamsMessageTarget Target { get; set; } = null!;

    /// <summary>Simple message text. Teams applies basic Markdown to it.</summary>
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "WebhookText")]
    public string Text { get; set; } = string.Empty;

    /// <summary>Workflow webhook address. Treat it as a secret.</summary>
    [Parameter(Mandatory = true, Position = 1, ParameterSetName = "WebhookText")]
    public Uri WebhookUri { get; set; } = null!;

    /// <summary>Returns the delivery result.</summary>
    [Parameter]
    public SwitchParameter PassThru { get; set; }

    /// <inheritdoc />
    protected override Task BeginProcessingAsync() {
        _client = CreateTeamsClient();
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        var simple = ParameterSetName == "WebhookText";
        var message = simple ? new TeamsMessageRequest { Text = Text } : Message;
        var target = simple ? TeamsMessageTarget.ForWorkflowWebhook(WebhookUri) : Target;
        if (!ShouldProcess(target.ToString(), "Send Teams Workflow message")) {
            return;
        }
        var result = await _client!.SendAsync(message, target, CancelToken).ConfigureAwait(false);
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
