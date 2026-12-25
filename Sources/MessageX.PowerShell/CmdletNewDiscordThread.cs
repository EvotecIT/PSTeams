using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a thread in a Discord channel, or from a message, and returns it as a target for messages.</summary>
/// <example><summary>Follow an incident in its own thread</summary><code>$thread = New-DiscordThread 'Incident 42' -ChannelId '123456789012345678' -Connection $connection; Send-DiscordMessage (New-DiscordMessage 'Looking into it.') $thread -Connection $connection</code></example>
/// <example><summary>Discuss a message that was already sent</summary><code>$sent = Send-DiscordMessage $message $target -Connection $connection -PassThru; $thread = $sent.Reference | New-DiscordThread 'Questions' -Connection $connection</code></example>
[Cmdlet(VerbsCommon.New, "DiscordThread", SupportsShouldProcess = true, DefaultParameterSetName = "Channel")]
[OutputType(typeof(DiscordMessageTarget))]
public sealed class CmdletNewDiscordThread : DiscordBotLifecycleCmdletBase {
    /// <summary>Name, up to 100 characters.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    [ValidateLength(1, 100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Text channel that receives the thread.</summary>
    [Parameter(Mandatory = true, ParameterSetName = "Channel")]
    public string ChannelId { get; set; } = string.Empty;

    /// <summary>Optional server identifier kept in the target.</summary>
    [Parameter(ParameterSetName = "Channel")]
    public string? GuildId { get; set; }

    /// <summary>Shows the thread only to invited people.</summary>
    [Parameter(ParameterSetName = "Channel")]
    public SwitchParameter Private { get; set; }

    /// <summary>Reference of the message that the thread starts from.</summary>
    [Parameter(Mandatory = true, ValueFromPipeline = true, ParameterSetName = "Message")]
    public MessageReference Reference { get; set; } = null!;

    /// <summary>Minutes without activity after which Discord hides the thread.</summary>
    [Parameter]
    [ValidateSet("60", "1440", "4320", "10080")]
    public int? ArchiveMinutes { get; set; }

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        var fromMessage = ParameterSetName == "Message";
        if (!ShouldProcess(fromMessage ? Reference.ConversationId : ChannelId, $"Create Discord thread '{Name}'")) {
            return;
        }
        var thread = new DiscordThread(Name) { AutoArchiveMinutes = ArchiveMinutes, IsPrivate = Private };
        var result = fromMessage
            ? await Client.CreateThreadAsync(thread, Reference, CancelToken).ConfigureAwait(false)
            : await Client.CreateThreadAsync(thread, DiscordMessageTarget.ForChannel(ChannelId, GuildId), CancelToken)
                .ConfigureAwait(false);
        if (!result.IsSuccess) {
            WriteError(DiscordPowerShellDeliverySupport.CreateDeliveryFailureError(result, "New-DiscordThread"));
            return;
        }
        WriteObject(DiscordMessageTarget.ForThread(result.Reference!.ThreadId!, result.Reference.ScopeId, Name));
    }
}
