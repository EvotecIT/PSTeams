using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Connection and transport options for commands that need a Slack bot.</summary>
public abstract class SlackLifecycleCmdletBase : MessageHttpCmdletBase {
    private SlackClient? _client;

    /// <summary>Slack bot connection.</summary>
    [Parameter(Mandatory = true)]
    public SlackConnection Connection { get; set; } = null!;

    /// <summary>Client for the current command.</summary>
    protected SlackClient Client => _client ??
        throw new InvalidOperationException("The client is not available outside the cmdlet processing lifecycle.");

    /// <inheritdoc />
    protected override Task BeginProcessingAsync() {
        _client = CreateSlackClient(Connection);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    protected override Task EndProcessingAsync() {
        DisposeClient();
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public override void Dispose() {
        DisposeClient();
        base.Dispose();
    }

    private void DisposeClient() {
        _client?.Dispose();
        _client = null;
    }
}
