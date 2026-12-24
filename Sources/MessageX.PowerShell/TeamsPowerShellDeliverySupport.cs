using System.Management.Automation;
using MessageX.Teams;

namespace MessageX.PowerShell;

internal static class TeamsPowerShellDeliverySupport {
    public static ErrorRecord CreateDeliveryFailureError(TeamsDeliveryResult result, string commandName) {
        var statusCode = result.StatusCode?.ToString() ?? "unknown";
        var message = string.IsNullOrWhiteSpace(result.ErrorMessage)
            ? $"{commandName} could not send the message. HTTP status: {statusCode}."
            : result.ErrorMessage!;
        var details = $"{message} Error kind: {result.ErrorKind}.";
        if (!string.IsNullOrWhiteSpace(result.CorrelationId)) {
            details += $" Correlation ID: {result.CorrelationId}.";
        }
        if (result.RetryAfter is not null) {
            details += $" Retry after: {Math.Ceiling(result.RetryAfter.Value.TotalSeconds)} seconds.";
        }

        var error = new ErrorRecord(
            new MessageDeliveryException(message, result.ErrorKind, result.StatusCode, result.ProviderCode),
            "TeamsMessageDeliveryFailed",
            ErrorCategory.ConnectionError,
            result.Target) {
            ErrorDetails = new ErrorDetails(details)
        };

        return error;
    }

}
