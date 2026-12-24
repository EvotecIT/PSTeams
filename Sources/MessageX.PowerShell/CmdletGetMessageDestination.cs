using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Lists the message destinations registered in this PowerShell process.</summary>
/// <example><summary>List all destinations</summary><code>Get-MessageDestination</code></example>
[Cmdlet(VerbsCommon.Get, "MessageDestination")]
[OutputType(typeof(IMessageDestination))]
public sealed class CmdletGetMessageDestination : PSCmdlet {
    /// <summary>Destination names. Wildcards are supported.</summary>
    [Parameter(Position = 0)]
    [SupportsWildcards]
    public string[] Name { get; set; } = { "*" };

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var patterns = Name.Select(static name => new WildcardPattern(name, WildcardOptions.IgnoreCase)).ToArray();
        WriteObject(
            MessageDestinationRegistry.All().Where(item => patterns.Any(pattern => pattern.IsMatch(item.Name))),
            enumerateCollection: true);
    }
}
