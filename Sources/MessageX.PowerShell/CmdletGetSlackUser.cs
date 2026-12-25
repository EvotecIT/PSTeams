using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Finds an active person in the Slack workspace by email address.</summary>
/// <remarks>The bot needs the users:read.email scope.</remarks>
/// <example><summary>Find a person</summary><code>Get-SlackUser 'anna@example.com' -Connection $connection</code></example>
/// <example><summary>Mention a person in a shared card</summary><code>$anna = Get-SlackUser 'anna@example.com' -Connection $connection; New-MessageMention $anna.RealName -SlackId $anna.Id</code></example>
[Cmdlet(VerbsCommon.Get, "SlackUser")]
[OutputType(typeof(SlackUser))]
public sealed class CmdletGetSlackUser : SlackLifecycleCmdletBase {
    /// <summary>Email address of the Slack account.</summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
    public string Email { get; set; } = string.Empty;

    /// <inheritdoc />
    protected override async Task ProcessRecordAsync() {
        var user = await Client.FindUserByEmailAsync(Email, CancelToken).ConfigureAwait(false);
        if (user is null) {
            WriteError(SlackPowerShellDeliverySupport.CreateUserNotFoundError(Email));
            return;
        }
        WriteObject(user);
    }
}
