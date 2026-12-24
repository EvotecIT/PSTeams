namespace MessageX.Teams;

/// <summary>Teams conversation behind a Workflow webhook. The webhook address stays out of text output.</summary>
public sealed class TeamsMessageTarget : IProviderCapabilities {
    internal TeamsMessageTarget() {
    }

    /// <summary>How the message is delivered.</summary>
    public TeamsDeliveryMethod DeliveryMethod { get; internal set; }

    internal Uri TargetUri { get; set; } = null!;

    /// <summary>Name shown in results and errors.</summary>
    public string? DisplayName { get; internal set; }

    /// <summary>Kind of conversation the Workflow posts to. It is informational and does not change delivery.</summary>
    public TeamsWorkflowDestinationKind WorkflowDestination { get; internal set; }

    /// <summary>What can be done with messages sent to this target.</summary>
    public MessageCapabilities Capabilities => DeliveryMethod == TeamsDeliveryMethod.WorkflowWebhook
        ? MessageCapabilities.Send : MessageCapabilities.None;

    /// <summary>Creates a target for the HTTPS address of a Teams Workflow webhook.</summary>
    public static TeamsMessageTarget ForWorkflowWebhook(
        Uri uri,
        string? displayName = null,
        TeamsWorkflowDestinationKind destination = TeamsWorkflowDestinationKind.Unknown) {
        ValidateUri(uri);

        return new TeamsMessageTarget {
            DeliveryMethod = TeamsDeliveryMethod.WorkflowWebhook,
            TargetUri = uri,
            DisplayName = displayName,
            WorkflowDestination = destination
        };
    }

    /// <summary>
    /// Returns the webhook endpoint for a sender implementation. The URI contains a credential and
    /// must not be written to logs, diagnostic output, or delivery results.
    /// </summary>
    public Uri GetWebhookUri() {
        return TargetUri;
    }

    internal static void ValidateUri(Uri uri) {
        if (uri is null) {
            throw new ArgumentNullException(nameof(uri));
        }

        if (!uri.IsAbsoluteUri) {
            throw new ArgumentException("Target URI must be absolute.", nameof(uri));
        }

        if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)) {
            throw new ArgumentException("Teams webhook targets must use HTTPS.", nameof(uri));
        }
    }

    /// <summary>Returns the display name, or the host without the secret address.</summary>
    public override string ToString() {
        return string.IsNullOrWhiteSpace(DisplayName)
            ? $"{DeliveryMethod} target at {TargetUri?.Host ?? "unknown host"}"
            : DisplayName!;
    }
}
