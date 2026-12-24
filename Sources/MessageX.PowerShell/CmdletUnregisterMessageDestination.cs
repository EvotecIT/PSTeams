using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Removes a registered message destination from this PowerShell process.</summary>
/// <example><summary>Remove one destination</summary><code>Unregister-MessageDestination -Name Ops</code></example>
[Cmdlet(VerbsLifecycle.Unregister, "MessageDestination")]
public sealed class CmdletUnregisterMessageDestination : PSCmdlet {
    /// <summary>Exact destination names.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string[] Name { get; set; } = Array.Empty<string>();

    /// <inheritdoc />
    protected override void ProcessRecord() {
        foreach (var name in Name) {
            if (!MessageDestinationRegistry.Remove(name)) {
                WriteError(MessageCardPowerShellSupport.DestinationNotFound(name));
            }
        }
    }
}
