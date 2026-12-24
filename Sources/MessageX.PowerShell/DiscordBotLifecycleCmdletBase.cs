using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Connection and transport options for commands that need a Discord bot.</summary>
public abstract class DiscordBotLifecycleCmdletBase : MessageHttpCmdletBase {
    private DiscordClient? _client;

    /// <summary>Discord bot connection.</summary>
    [Parameter(Mandatory = true)]
    public DiscordConnection Connection { get; set; } = null!;

    /// <summary>Client for the current command.</summary>
    protected DiscordClient Client => _client ??
        throw new InvalidOperationException("The client is not available outside the cmdlet processing lifecycle.");

    /// <inheritdoc />
    protected override Task BeginProcessingAsync() {
        _client = CreateDiscordClient(Connection);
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
