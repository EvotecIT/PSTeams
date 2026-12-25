using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Connection and transport options for commands that change messages of a Teams bot.</summary>
public abstract class TeamsLifecycleCmdletBase : MessageHttpCmdletBase {
    private TeamsClient? _client;

    /// <summary>Teams bot connection.</summary>
    [Parameter(Mandatory = true)]
    public TeamsConnection Connection { get; set; } = null!;

    /// <summary>Returns the delivery result.</summary>
    [Parameter]
    public SwitchParameter PassThru { get; set; }

    /// <summary>Client for the current command.</summary>
    protected TeamsClient Client => _client ??
        throw new InvalidOperationException("The client is not available outside the cmdlet processing lifecycle.");

    /// <inheritdoc />
    protected override Task BeginProcessingAsync() {
        _client = CreateTeamsClient(Connection);
        return Task.CompletedTask;
    }

    /// <summary>Writes the error or the requested result.</summary>
    protected void WriteResult(TeamsDeliveryResult result, string commandName) {
        if (!result.IsSuccess) {
            WriteError(TeamsPowerShellDeliverySupport.CreateDeliveryFailureError(result, commandName));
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
