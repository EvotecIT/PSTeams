# MessageX.Discord.Hosting

Optional host-neutral Discord interaction receivers and durable codecs for MessageX services. Simple outbound `MessageX.Discord` consumers do not need this package.

`router.OnDiscordApproval` handles the Approve and Reject buttons of a shared card with a `MessageCardApproval`. The application checks who may decide, and then updates the card with `MessageCard.ToDecided`.
