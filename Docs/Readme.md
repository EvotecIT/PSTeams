---
Module Name: MessageX
Module Guid: d62b583e-c92b-4ac1-b83d-b7d710e48cb5
Download Help Link: https://github.com/EvotecIT/MessageX
Help Version: 0.1.0
Locale: en-US
---
# MessageX Module
## Description
Compose and deliver Teams, Slack, and Discord messages with typed MessageX libraries and compiled PowerShell cmdlets.

## MessageX Cmdlets
### [Add-DiscordReaction](Add-DiscordReaction.md)
Adds the authenticated Discord bot's reaction to a message.

### [Add-SlackReaction](Add-SlackReaction.md)
Adds the authenticated Slack application's reaction to a message.

### [ConvertTo-DiscordJson](ConvertTo-DiscordJson.md)
Serializes a typed Discord message using the exact provider payload contract.

### [ConvertTo-MessageJson](ConvertTo-MessageJson.md)
Shows the exact JSON a card becomes for one provider, without sending it.

### [ConvertTo-SlackJson](ConvertTo-SlackJson.md)
Serializes a typed Slack message using the exact provider payload contract.

### [ConvertTo-TeamsJson](ConvertTo-TeamsJson.md)
Renders a Teams message as JSON without sending it.

### [Get-DiscordMessage](Get-DiscordMessage.md)
Retrieves an application-owned Discord message through a bot or owning webhook.

### [Get-MessageDestination](Get-MessageDestination.md)
Lists the message destinations registered in this PowerShell process.

### [Get-SlackScheduledMessage](Get-SlackScheduledMessage.md)
Lists messages that the bot scheduled and Slack has not sent yet.

### [Get-SlackUser](Get-SlackUser.md)
Finds an active person in the Slack workspace by email address.

### [New-DiscordActionRow](New-DiscordActionRow.md)
Creates a Discord action row.

### [New-DiscordAllowedMentions](New-DiscordAllowedMentions.md)
Creates an explicit Discord mention policy. The default policy notifies nobody.

### [New-DiscordAttachment](New-DiscordAttachment.md)
Creates an in-memory Discord attachment from a file or byte array.

### [New-DiscordAuthor](New-DiscordAuthor.md)
Creates Discord embed author metadata.

### [New-DiscordButton](New-DiscordButton.md)
Creates a Discord interactive or link button.

### [New-DiscordChannelTarget](New-DiscordChannelTarget.md)
Creates a Discord bot channel target.

### [New-DiscordConnection](New-DiscordConnection.md)
Creates an authenticated Discord bot connection without exposing its token.

### [New-DiscordContainer](New-DiscordContainer.md)
Creates a framed box with a colored edge for a Discord layout.

### [New-DiscordDirectMessageTarget](New-DiscordDirectMessageTarget.md)
Creates a Discord bot direct-message target.

### [New-DiscordEmbed](New-DiscordEmbed.md)
Creates a rich Discord embed.

### [New-DiscordEntitySelect](New-DiscordEntitySelect.md)
Creates a Discord menu with the people, roles, or channels of the server.

### [New-DiscordField](New-DiscordField.md)
Creates a Discord embed field.

### [New-DiscordFileDisplay](New-DiscordFileDisplay.md)
Shows a file of the message in a Discord layout. Files in a layout need a bot.

### [New-DiscordFooter](New-DiscordFooter.md)
Creates Discord embed footer metadata.

### [New-DiscordGallery](New-DiscordGallery.md)
Creates a grid of pictures or videos for a Discord layout.

### [New-DiscordImage](New-DiscordImage.md)
Creates Discord embed image or thumbnail media.

### [New-DiscordMessage](New-DiscordMessage.md)
Creates a provider-native Discord message.

### [New-DiscordModal](New-DiscordModal.md)
Creates a Discord modal for an immediate interaction response.

### [New-DiscordPoll](New-DiscordPoll.md)
Creates a poll for a Discord message.

### [New-DiscordSection](New-DiscordSection.md)
Creates text with a picture or a button next to it, for a Discord layout.

### [New-DiscordSelectOption](New-DiscordSelectOption.md)
Creates a Discord string-select option.

### [New-DiscordSeparator](New-DiscordSeparator.md)
Creates a line or space between parts of a Discord layout.

### [New-DiscordStringSelect](New-DiscordStringSelect.md)
Creates a Discord string select menu.

### [New-DiscordText](New-DiscordText.md)
Creates Markdown text for a Discord layout.

### [New-DiscordTextInput](New-DiscordTextInput.md)
Creates a Discord modal text input.

### [New-DiscordThread](New-DiscordThread.md)
Creates a thread in a Discord channel, or from a message, and returns it as a target for messages.

### [New-DiscordThreadTarget](New-DiscordThreadTarget.md)
Creates a Discord bot thread-channel target.

### [New-DiscordWebhookTarget](New-DiscordWebhookTarget.md)
Creates a Discord incoming-webhook target, optionally within an existing thread.

### [New-MessageAlert](New-MessageAlert.md)
Creates an alert card, or its recovery message, with a consistent layout.

### [New-MessageApproval](New-MessageApproval.md)
Creates Approve and Reject buttons with your own texts or a comment field, for any message card.

### [New-MessageCard](New-MessageCard.md)
Creates a card that looks right in Teams, Slack, and Discord.

### [New-MessageDigest](New-MessageDigest.md)
Creates one card from many events. The most serious items are listed first and decide the severity.

### [New-MessageMention](New-MessageMention.md)
Creates a mention that notifies a person or group in Teams, Slack, and Discord.

### [New-MessageRelease](New-MessageRelease.md)
Creates a card that announces a new product version.

### [New-MessageReport](New-MessageReport.md)
Creates a report card with counts, a table, and a link. The counts decide the severity.

### [New-SlackActions](New-SlackActions.md)
Creates a Slack Block Kit actions block.

### [New-SlackButton](New-SlackButton.md)
Creates a Slack Block Kit button.

### [New-SlackChart](New-SlackChart.md)
Turns PowerShell objects into a Slack chart. A message can hold two charts.

### [New-SlackChoices](New-SlackChoices.md)
Creates Slack radio buttons, or checkboxes with -Multiple.

### [New-SlackConnection](New-SlackConnection.md)
Creates an authenticated Slack bot connection without exposing its token.

### [New-SlackContext](New-SlackContext.md)
Creates a Slack Block Kit text context row.

### [New-SlackConversationTarget](New-SlackConversationTarget.md)
Creates a Slack channel, direct-message, multiparty-message, or user target.

### [New-SlackDatePicker](New-SlackDatePicker.md)
Creates a Slack picker for a date, a time, or both.

### [New-SlackDivider](New-SlackDivider.md)
Creates a Slack Block Kit divider.

### [New-SlackHeader](New-SlackHeader.md)
Creates a Slack Block Kit header.

### [New-SlackImage](New-SlackImage.md)
Creates a Slack Block Kit image.

### [New-SlackInput](New-SlackInput.md)
Creates a labeled input field for a Slack message or modal.

### [New-SlackMarkdown](New-SlackMarkdown.md)
Creates a Slack block with standard Markdown, including headings, lists, tables, and code blocks.

### [New-SlackMessage](New-SlackMessage.md)
Creates a provider-native Slack message.

### [New-SlackModal](New-SlackModal.md)
Creates a typed Slack modal view.

### [New-SlackOption](New-SlackOption.md)
Creates an option for a Slack menu, checkbox list, or radio button list. Plain strings also work as options.

### [New-SlackOverflow](New-SlackOverflow.md)
Creates a compact Slack "..." menu.

### [New-SlackPlainTextInput](New-SlackPlainTextInput.md)
Creates a plain-text element for New-SlackInput.

### [New-SlackSection](New-SlackSection.md)
Creates a Slack Block Kit section.

### [New-SlackSelect](New-SlackSelect.md)
Creates a Slack select menu with fixed options, people, conversations, or channels.

### [New-SlackText](New-SlackText.md)
Creates typed Slack plain-text or mrkdwn content.

### [New-SlackWebhookTarget](New-SlackWebhookTarget.md)
Creates a fixed-destination Slack incoming-webhook target.

### [New-TeamsAdaptiveActionSet](New-TeamsAdaptiveActionSet.md)
Creates a row of buttons inside the card body.

### [New-TeamsAdaptiveBadge](New-TeamsAdaptiveBadge.md)
Creates a short colored label for a Teams Adaptive Card.

### [New-TeamsAdaptiveCard](New-TeamsAdaptiveCard.md)
Composes a Teams Adaptive Card from nested PowerShell commands.

### [New-TeamsAdaptiveChart](New-TeamsAdaptiveChart.md)
Turns PowerShell objects into a chart in a Teams Adaptive Card.

### [New-TeamsAdaptiveChoiceInput](New-TeamsAdaptiveChoiceInput.md)
Creates a list of choices for a card that a Teams bot sends.

### [New-TeamsAdaptiveCodeBlock](New-TeamsAdaptiveCodeBlock.md)
Creates a highlighted code block for a Teams Adaptive Card. Teams shows it on the desktop and in the browser, but not on phones.

### [New-TeamsAdaptiveColumn](New-TeamsAdaptiveColumn.md)
Creates one column of a column set.

### [New-TeamsAdaptiveColumnSet](New-TeamsAdaptiveColumnSet.md)
Places columns side by side.

### [New-TeamsAdaptiveContainer](New-TeamsAdaptiveContainer.md)
Groups elements and can give them a background.

### [New-TeamsAdaptiveDateInput](New-TeamsAdaptiveDateInput.md)
Creates a date picker for a card that a Teams bot sends. The bot receives the date as yyyy-MM-dd.

### [New-TeamsAdaptiveExecuteAction](New-TeamsAdaptiveExecuteAction.md)
Creates a button that sends the values of the card to the bot that posted it.

### [New-TeamsAdaptiveFact](New-TeamsAdaptiveFact.md)
Creates a label and value for a fact set.

### [New-TeamsAdaptiveFactSet](New-TeamsAdaptiveFactSet.md)
Groups label and value facts in a Teams Adaptive Card.

### [New-TeamsAdaptiveGauge](New-TeamsAdaptiveGauge.md)
Creates a gauge for a Teams Adaptive Card.

### [New-TeamsAdaptiveImage](New-TeamsAdaptiveImage.md)
Creates an image from the web or from a small local file.

### [New-TeamsAdaptiveImageSet](New-TeamsAdaptiveImageSet.md)
Shows several images as a gallery.

### [New-TeamsAdaptiveMedia](New-TeamsAdaptiveMedia.md)
Creates an audio or video player.

### [New-TeamsAdaptiveMediaSource](New-TeamsAdaptiveMediaSource.md)
Creates an audio or video source for a media element.

### [New-TeamsAdaptiveMention](New-TeamsAdaptiveMention.md)
Mentions a person in the card text.

### [New-TeamsAdaptiveOpenUrlAction](New-TeamsAdaptiveOpenUrlAction.md)
Creates a button that opens a web page.

### [New-TeamsAdaptiveRichTextBlock](New-TeamsAdaptiveRichTextBlock.md)
Creates a paragraph made of differently formatted parts.

### [New-TeamsAdaptiveShowCardAction](New-TeamsAdaptiveShowCardAction.md)
Creates a button that opens another card below the buttons.

### [New-TeamsAdaptiveTable](New-TeamsAdaptiveTable.md)
Turns PowerShell objects into a Teams Adaptive Card table.

### [New-TeamsAdaptiveTextBlock](New-TeamsAdaptiveTextBlock.md)
Creates a paragraph of text. Teams applies basic Markdown to it.

### [New-TeamsAdaptiveTextInput](New-TeamsAdaptiveTextInput.md)
Creates a text field for a card that a Teams bot sends.

### [New-TeamsAdaptiveTextRun](New-TeamsAdaptiveTextRun.md)
Creates one formatted part of a rich text block.

### [New-TeamsAdaptiveToggleInput](New-TeamsAdaptiveToggleInput.md)
Creates a checkbox for a card that a Teams bot sends. The bot receives true or false.

### [New-TeamsAdaptiveToggleVisibilityAction](New-TeamsAdaptiveToggleVisibilityAction.md)
Creates a button that shows or hides card elements.

### [New-TeamsConnection](New-TeamsConnection.md)
Creates a Teams bot connection without exposing its client secret.

### [New-TeamsConversationTarget](New-TeamsConversationTarget.md)
Creates a target for a channel, chat, or person that a Teams bot can reach.

### [New-TeamsMessage](New-TeamsMessage.md)
Creates a Teams message with an Adaptive Card.

### [New-TeamsWebhookTarget](New-TeamsWebhookTarget.md)
Creates a send-only Teams Workflow webhook target.

### [Register-MessageDestination](Register-MessageDestination.md)
Names a Teams, Slack, or Discord destination so that Send-Message can use it.

### [Remove-DiscordMessage](Remove-DiscordMessage.md)
Deletes an application-owned Discord message through a bot or owning webhook.

### [Remove-DiscordReaction](Remove-DiscordReaction.md)
Removes the authenticated Discord bot's reaction from a message.

### [Remove-Message](Remove-Message.md)
Deletes messages that were sent with Send-Message.

### [Remove-SlackMessage](Remove-SlackMessage.md)
Deletes an application-owned Slack message.

### [Remove-SlackReaction](Remove-SlackReaction.md)
Removes the authenticated Slack application's reaction from a message.

### [Remove-SlackScheduledMessage](Remove-SlackScheduledMessage.md)
Cancels a scheduled Slack message. Slack refuses this in the last 60 seconds before it is sent.

### [Remove-TeamsMessage](Remove-TeamsMessage.md)
Deletes a message that a Teams bot sent.

### [Resolve-SlackConversation](Resolve-SlackConversation.md)
Resolves or opens a Slack direct-message conversation for explicit user identifiers.

### [Send-DiscordMessage](Send-DiscordMessage.md)
Sends simple or typed messages through Discord incoming webhooks or authenticated bot REST.

### [Send-Message](Send-Message.md)
Sends one message to any mix of Teams, Slack, and Discord destinations.

### [Send-MessageReply](Send-MessageReply.md)
Replies to messages that were sent with Send-Message.

### [Send-SlackFile](Send-SlackFile.md)
Uploads a file through Slack's external upload workflow.

### [Send-SlackMessage](Send-SlackMessage.md)
Sends simple or typed messages through Slack incoming webhooks or the authenticated Web API.

### [Send-TeamsMessage](Send-TeamsMessage.md)
Sends text or an Adaptive Card through a Teams Workflow webhook or a bot.

### [Set-DiscordThread](Set-DiscordThread.md)
Renames, closes, locks, or reopens a Discord thread or forum post.

### [Stop-DiscordPoll](Stop-DiscordPoll.md)
Closes a poll that the Discord bot sent. Use Get-DiscordMessage to read the votes.

### [Test-DiscordInteractionSignature](Test-DiscordInteractionSignature.md)
Verifies a Discord interaction signature and bounds its age. The hosting service must separately
reject duplicate signatures because an age window alone does not prevent replay.

### [Unregister-MessageDestination](Unregister-MessageDestination.md)
Removes a registered message destination from this PowerShell process.

### [Update-DiscordMessage](Update-DiscordMessage.md)
Updates an application-owned Discord message through a bot or owning webhook.

### [Update-Message](Update-Message.md)
Replaces messages that were sent with Send-Message.

### [Update-SlackMessage](Update-SlackMessage.md)
Updates an application-owned Slack message.

### [Update-TeamsMessage](Update-TeamsMessage.md)
Replaces the content of a message that a Teams bot sent.
