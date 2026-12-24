using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Options for commands that work with messages sent by a Discord bot or webhook.</summary>
public abstract class DiscordMessageLifecycleCmdletBase : MessageHttpCmdletBase {
    private DiscordClient? _client;

    /// <summary>Discord bot connection that owns the message.</summary>
    [Parameter(Mandatory = true, ParameterSetName = "Bot")]
    public DiscordConnection? Connection { get; set; }

    /// <summary>Incoming webhook that owns the message.</summary>
    [Parameter(Mandatory = true, ParameterSetName = "Webhook")]
    public DiscordMessageTarget? WebhookTarget { get; set; }

    /// <summary>Whether the message belongs to the bot.</summary>
    protected bool UsesBot => ParameterSetName == "Bot";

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
