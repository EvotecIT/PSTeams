# MessageX.Teams

MessageX.Teams provides typed Microsoft Teams Adaptive Card composition, and delivery through Workflow webhooks or a bot. Buttons can open a link, show or hide parts of a card, open another card, or call the bot. It depends on `MessageX.Core` and does not include a second Microsoft Graph client.

```csharp
using MessageX.Teams;

var message = new TeamsMessageRequest {
    Title = "Deployment completed",
    Text = "Production is healthy."
};
var target = TeamsMessageTarget.ForWorkflowWebhook(workflowUri);

using var client = new TeamsClient();
var result = await client.SendAsync(message, target, cancellationToken);
```

A bot can also write to channels, chats, and people, answer in the same thread, and change or delete its messages. Its Teams app must be installed there:

```csharp
var connection = TeamsConnection.ForClientSecret(appId, clientSecret, tenantId);
using var bot = new TeamsClient(connection);

var started = await bot.SendAsync(message, TeamsMessageTarget.ForChannel(linkToChannel), cancellationToken);
if (started.IsSuccess) {
    await bot.ReplyAsync(new TeamsMessageRequest { Text = "Site 1 is ready." }, started.Reference!, cancellationToken);
}
```

Reuse the connection, because it keeps the access token. `TeamsConnection.ForTokenProvider` works with managed identities and certificates. A shared card with a `MessageCardApproval` shows Approve and Reject buttons, and `MessageX.Teams.Hosting.AspNetCore` receives the answers.

Webhook addresses and client secrets are credentials: read them from the secret store of the application and do not write them to logs. Message references contain no credentials and can be stored.
