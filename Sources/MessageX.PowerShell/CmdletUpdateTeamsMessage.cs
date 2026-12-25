using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Replaces the content of a message that a Teams bot sent.</summary>
/// <example>
/// <summary>Show that work has finished</summary>
/// <code>$sent = Send-TeamsMessage 'Update started' -Target $channel -Connection $bot -PassThru; Update-TeamsMessage 'Update finished' -Reference $sent.Reference -Connection $bot</code>
/// </example>
[Cmdlet(VerbsData.Update, "TeamsMessage", SupportsShouldProcess = true, DefaultParameterSetName = "Typed")]
[OutputType(typeof(TeamsDeliveryResult))]
public sealed class CmdletUpdateTeamsMessage : TeamsLifecycleCmdletBase {
    /// <summary>New content created by New-TeamsMessage.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ParameterSetName = "Typed")]
    public TeamsMessageRequest Message { get; set; } = null!;

    /// <summary>New text. Teams applies basic Markdown to it.</summary>
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "Text")]
    public string Text { get; set; } = string.Empty;

    /// <summary>Reference returned when the message was sent.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public MessageReference Reference { get; set; } = null!;

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        if (ShouldProcess(Reference.ConversationId, "Update Teams message")) {
            var message = ParameterSetName == "Text" ? new TeamsMessageRequest { Text = Text } : Message;
            WriteResult(await Client.UpdateAsync(message, Reference, CancelToken), "Update-TeamsMessage");
        }
    }
}
