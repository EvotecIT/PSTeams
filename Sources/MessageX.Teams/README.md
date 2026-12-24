# MessageX.Teams

MessageX.Teams provides typed Microsoft Teams Adaptive Card composition and Workflow delivery. Buttons can open a link, show or hide parts of a card, or open another card. It depends on `MessageX.Core` and does not include a second Microsoft Graph client.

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

Webhook URLs are credentials: resolve them from the consuming application's secret store and do not persist them in message references or logs. Authenticated Teams conversation lifecycle will integrate through Teams app/bot contracts or a thin adapter to GraphEssentialsX rather than duplicating Graph authentication, paging, throttling, and governance.
