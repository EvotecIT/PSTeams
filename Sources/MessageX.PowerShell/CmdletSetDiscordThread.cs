using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Renames, closes, locks, or reopens a Discord thread or forum post.</summary>
/// <example><summary>Close a thread when the incident is over</summary><code>$thread | Set-DiscordThread -Name 'Incident 42 (resolved)' -Archived $true -Connection $connection</code></example>
[Cmdlet(VerbsCommon.Set, "DiscordThread", SupportsShouldProcess = true)]
[OutputType(typeof(DiscordDeliveryResult))]
public sealed class CmdletSetDiscordThread : DiscordBotLifecycleCmdletBase {
    /// <summary>Thread identifier. Thread targets and message references from a thread also work.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string ThreadId { get; set; } = string.Empty;

    /// <summary>New name, up to 100 characters.</summary>
    [Parameter]
    [ValidateLength(1, 100)]
    public string? Name { get; set; }

    /// <summary>Closes the thread, or opens it again.</summary>
    [Parameter]
    public bool? Archived { get; set; }

    /// <summary>Lets only moderators open the thread again, or removes that limit.</summary>
    [Parameter]
    public bool? Locked { get; set; }

    /// <summary>Minutes without activity after which Discord hides the thread.</summary>
    [Parameter]
    [ValidateSet("60", "1440", "4320", "10080")]
    public int? ArchiveMinutes { get; set; }

    /// <summary>Returns the typed operation result.</summary>
    [Parameter]
    public SwitchParameter PassThru { get; set; }

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        if (!ShouldProcess(ThreadId, "Change Discord thread")) {
            return;
        }
        var result = await Client.UpdateThreadAsync(ThreadId, new DiscordThreadUpdate {
            Name = Name, Archived = Archived, Locked = Locked, AutoArchiveMinutes = ArchiveMinutes
        }, CancelToken).ConfigureAwait(false);
        if (!result.IsSuccess) {
            WriteError(DiscordPowerShellDeliverySupport.CreateDeliveryFailureError(result, "Set-DiscordThread"));
        }
        if (PassThru) {
            WriteObject(result);
        }
    }
}
