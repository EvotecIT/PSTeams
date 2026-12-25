using System.Management.Automation;
using System.Security;

namespace MessageX.PowerShell;

/// <summary>Creates a Teams bot connection without exposing its client secret.</summary>
/// <remarks>
/// The bot is a single-tenant Azure Bot with the Teams channel. Its Teams app must be installed in the team or chat,
/// or for the person, that receives messages.
/// </remarks>
/// <example>
/// <summary>Connect a bot</summary>
/// <code>$bot = New-TeamsConnection -AppId $appId -TenantId $tenantId -ClientSecret (Read-Host 'Client secret' -AsSecureString)</code>
/// </example>
[Cmdlet(VerbsCommon.New, "TeamsConnection")]
[OutputType(typeof(TeamsConnection))]
public sealed class CmdletNewTeamsConnection : PSCmdlet {
    /// <summary>Application identifier of the bot.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string AppId { get; set; } = string.Empty;

    /// <summary>Client secret of the application.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public SecureString ClientSecret { get; set; } = null!;

    /// <summary>Microsoft Entra tenant identifier.</summary>
    [Parameter(Mandatory = true, Position = 2)]
    public string TenantId { get; set; } = string.Empty;

    /// <summary>Teams service address. It is needed only for government clouds.</summary>
    [Parameter]
    public Uri? ServiceUri { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteObject(SecureStringSupport.Use(
        ClientSecret,
        secret => TeamsConnection.ForClientSecret(AppId, secret, TenantId, ServiceUri)));
}
