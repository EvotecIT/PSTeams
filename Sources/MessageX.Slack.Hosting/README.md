# MessageX.Slack.Hosting

Optional host-neutral Slack request verification, Events API and interaction receivers, and durable codecs for MessageX services. Simple outbound `MessageX.Slack` consumers do not need this package.

`router.OnSlackApproval` handles the Approve and Reject buttons of a shared card with a `MessageCardApproval`. The application checks who may decide, and then updates the card with `MessageCard.ToDecided`.
