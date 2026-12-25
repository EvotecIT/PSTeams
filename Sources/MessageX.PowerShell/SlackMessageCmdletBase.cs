using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Owns one Slack client for the complete cmdlet pipeline lifecycle.</summary>
public abstract class SlackMessageCmdletBase : MessageHttpCmdletBase {
    private SlackClient? _client;

    /// <summary>Authenticated Slack bot connection used for Web API targets.</summary>
    [Parameter(Mandatory = false)]
    public SlackConnection? Connection { get; set; }

    /// <summary>Creates one transport client after parameter binding is complete.</summary>
    protected override Task BeginProcessingAsync() {
        _client = CreateSlackClient(Connection);
        return Task.CompletedTask;
    }

    /// <summary>Client for the current command.</summary>
    protected SlackClient Client => _client ??
        throw new InvalidOperationException("The client is not available outside the cmdlet processing lifecycle.");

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
        var client = _client;
        _client = null;
        client?.Dispose();
    }
}
