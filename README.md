# MessageX

MessageX provides provider-native .NET libraries and a PowerShell module for Microsoft Teams, Slack, and Discord. It succeeds the PSTeams and PSDiscord modules.

[![Test .NET](https://github.com/EvotecIT/MessageX/actions/workflows/test-dotnet.yml/badge.svg)](https://github.com/EvotecIT/MessageX/actions/workflows/test-dotnet.yml)
[![Test PowerShell](https://github.com/EvotecIT/MessageX/actions/workflows/test-powershell.yml/badge.svg)](https://github.com/EvotecIT/MessageX/actions/workflows/test-powershell.yml)
[![license](https://img.shields.io/github/license/EvotecIT/MessageX.svg)](LICENSE)

Send one message to any of them:

```powershell
Register-MessageDestination -Name Ops -Uri $Env:TEAMS_WORKFLOW_URL -Provider Teams
Register-MessageDestination -Name DevSlack -Uri $Env:SLACK_WEBHOOK_URL

Send-Message -To Ops, DevSlack -Title 'Build 42 failed' -Severity Error -Facts @{ Branch = 'main' } -Links 'https://example.com/build/42'
```

## Release status

| Item | Status |
| --- | --- |
| `MessageX.*` NuGet packages | `0.1.0` is on NuGet.org. It has the provider libraries and hosting, but not the shared cards described below. |
| `MessageX` PowerShell module | Not on PowerShell Gallery yet. Build it from this repository to try it. |
| `PSTeams` module | `2.4.0` is the last release. Its connector cards no longer work because Microsoft retired Office 365 connectors in May 2026. |

The live provider checks in [ROADMAP.md](ROADMAP.md) are still open, so treat `0.x` versions as previews.

## Design

MessageX keeps one reusable C# owner for each capability and leaves PowerShell, ASP.NET Core, and product integrations as thin surfaces:

- `MessageX.Core` owns the product notification data contract, delivery results, durable references, capability flags, errors, bounded provider data, and shared HTTP behavior.
- `MessageX.Teams` owns Teams Workflow and bot messages, and Adaptive Cards.
- `MessageX.Slack` owns Slack incoming webhooks, Web API messaging, Block Kit, file upload, and transient interaction responses.
- `MessageX.Discord` owns Discord webhooks, bot REST messaging, embeds, attachments, components, and transient interaction responses.
- `MessageX.Hosting` owns provider-neutral routing, acknowledgement deadlines, deduplication, queues, retries, and durable dispatch contracts.
- Provider hosting packages verify native requests and project them into the shared hosting pipeline.
- `MessageX.Persistence.DbaClientX` persists MessageX domain state through DbaClientX without taking ownership of database-provider behavior.
- `MessageX.PowerShell` exposes compiled cmdlets over the same libraries.

There are two ways to write a message:

- **Shared card:** `MessageCard` has a title, text, severity, mentions, facts, a table, links, an image, files, approval buttons, and a footer. `MessageAlert`, `MessageReport`, `MessageRelease`, and `MessageDigest` create ready-made cards, and any card can ask for an approval. Each provider package renders it in its own style. Use it for alerts, reports, and announcements.
- **Provider-native message:** Adaptive Cards, Block Kit, and Discord embeds and components stay fully available for layouts and interaction that only one provider supports.

## Current capability matrix

| Capability | Teams | Slack | Discord |
| --- | --- | --- | --- |
| Notification send | Workflow webhook and bot | Incoming webhook and bot Web API | Incoming webhook and bot REST |
| Shared card (`Send-Message`) | Workflow webhook and bot | Incoming webhook and bot Web API | Incoming webhook and bot REST |
| Rich content | Adaptive Cards with tables, charts, gauges, code blocks, badges, input fields, and buttons that open links, show or hide content, or call a bot | Sections, headers, context, images, tables, charts, Markdown, buttons, menus, date pickers, modal inputs | Embeds, layouts with containers and galleries, forum posts, attachments, buttons, menus, modal inputs |
| Rate limits | Retried after the delay the provider asks for | Same | Same |
| Message lifecycle | Reply, update, delete through a bot; Workflow webhooks can only send | Reply, update, delete, reactions | Reply, read, update, delete, reactions |
| Everyday messaging | Channel threads and direct messages through a bot | Direct messages by email address, scheduled messages, messages for one channel member | Polls, threads, silent messages |
| Approvals on shared cards | Bot, with an optional comment | App or bot, with an optional comment | Bot |
| File delivery | Card images and media links; no channel file upload | Current external upload workflow | Multipart attachments |
| Verified HTTP receive | Teams app activities and card actions | Events API, commands, actions, views | Commands, components, autocomplete, modals |
| Interaction continuation | Answer with a card or text, then update the message for everyone | Transient response URL and `views.open` | Follow-up, edit, and delete within token lifetime |
| Durable hosting | Shared queue, replay, retry, dead-letter, health, DbaClientX adapter | Shared | Shared |
| Realtime connection | Deferred | Socket Mode deferred | Gateway deferred |

Teams Graph administration and collaboration lifecycle belong in GraphEssentialsX. MessageX does not embed a second Microsoft Graph client.

## PowerShell quick start

Credentials should come from environment variables, a secret store, or `SecureString`; never commit webhook URLs or tokens.

### One card for every provider

A destination is a name for a webhook or a bot channel. Slack and Discord webhooks are recognized from their address. Names stay in memory for the current PowerShell process and are never written to disk, so register them in the script or profile that uses them.

```powershell
$connection = New-SlackConnection -BotToken $slackToken
Register-MessageDestination -Name Releases -Connection $connection `
    -Target (New-SlackConversationTarget -ConversationId 'C0123456789')

$card = New-MessageCard -Title 'Certificate expires soon' -Severity Warning -Facts ([ordered] @{
    Server  = 'web_01'
    Expires = '2027-01-15'
}) -Links ([ordered] @{
    'Open report'  = 'https://example.com/certificates/42'
    'How to renew' = 'https://example.com/docs/renew'
}) -Footer 'Certificate check'

$card | ConvertTo-MessageJson -Provider Teams    # look before sending
$card | Send-Message -To Ops, Releases -PassThru
```

Keep the results to follow up later. This works for Teams and Slack bots and for Discord:

```powershell
$sent = Send-Message -To Releases -Title 'Service is down' -Severity Critical -PassThru
$sent | Send-MessageReply -Text 'The server is restarting.'
$sent | Update-Message -Title 'Service is back' -Severity Resolved
```

Ready-made cards give alerts, reports, releases, and digests the same layout everywhere. [See all of them](Docs/Ready-Made-Cards.md).

![Preview of a critical alert in Teams, Slack, and Discord](Docs/Images/Cards/alert.png)

Mentions notify people on every provider where you set their identifier:

```powershell
$anna = New-MessageMention 'Anna Nowak' -TeamsUserId 'anna@example.com' -SlackId 'U012AB3CD'
New-MessageAlert 'Disk is almost full' -Severity Critical -Affected 'SQL01' -Mentions $anna |
    Send-Message -To Ops, Releases

$failed = $results | Where-Object Status -eq 'Failed' | Select-Object Server, Status, Size
New-MessageReport 'Nightly backup' -Failed $failed.Count -Table $failed -Files ./backup.csv |
    Send-Message -To Releases
```

- Card text is literal. `web_01` and `*` appear exactly as written on every provider.
- A card holds up to 20 facts and 5 links, with up to 2048 characters of link addresses in total. Text that is too long for a provider is shortened with an ellipsis.
- A table holds up to 6 columns and shows up to 30 rows, or fewer if the message would be too large. The card says how many rows are missing. Discord shows the table as aligned text.
- Discord and Slack bots deliver up to 10 files with 20 MB in total. Slack adds them as replies to the card. Teams Workflow and Slack webhooks cannot carry files, so the card names them and `Send-Message` writes a warning.
- If one destination fails, the others still receive the message and the failure is written as an error.

A digest collects many events into one message. It accepts cards, texts, and objects with `Title`, `Severity`, and `Details`, and lists the most serious ones first:

```powershell
$alerts | New-MessageDigest 'Daily checks' -Period 'Last 24 hours' | Send-Message -To Ops
```

### Approvals

Every shared card can have Approve and Reject buttons. Use your own identifier of the request, or `New-MessageApproval` to change the texts or add a comment field:

```powershell
$approval = New-MessageApproval 'deploy-42' -CommentLabel 'Comment'
New-MessageCard 'Deploy version 2.1?' 'All tests passed.' -Approval $approval | Send-Message -To Releases
```

PowerShell sends the card, but it cannot wait for the answer. The application that hosts your bot or app receives it, as shown in [Approval answers](#approval-answers). Teams Workflow webhooks and Discord webhooks cannot receive answers, so they refuse the card. A Slack webhook works when its app has an interactivity address. Discord messages cannot contain a comment field, so the card leaves it out there.

### Teams Workflow notification

```powershell
$target = New-TeamsWebhookTarget `
    -Uri $Env:MESSAGEX_TEAMS_WORKFLOW_URL `
    -Destination Channel `
    -DisplayName 'Release alerts'

$services = Get-Service | Select-Object -First 5 -Property Name, Status
$openBuild = New-TeamsAdaptiveOpenUrlAction `
    -Title 'Open build' `
    -Url 'https://example.com/build/42'

$card = New-TeamsAdaptiveCard -Body {
    New-TeamsAdaptiveTextBlock 'Build 42 is ready' -Size Large -Weight Bolder
    $services | New-TeamsAdaptiveTable -Property Name, Status
} -Actions { $openBuild } -FallbackText 'Build 42 is ready. Open https://example.com/build/42'

$message = New-TeamsMessage -Summary 'Build ready' -AdaptiveCard $card
Send-TeamsMessage -Message $message -Target $target -PassThru
```

Workflow URLs are send-only capabilities. They do not grant conversation reads, replies, updates, deletes, file upload, or inbound events. Buttons can open a link, show or hide parts of the card, or open another card. Input fields and buttons that send data back need a Teams bot.

Charts take PowerShell objects directly. By default they use the `Name` and `Count` properties, so the output of `Group-Object` works as it is:

```powershell
New-TeamsAdaptiveCard {
    New-TeamsAdaptiveBadge 'Attention needed' -Style Warning
    Get-Service | Group-Object Status | New-TeamsAdaptiveChart 'Services' -Kind Donut
    $builds | New-TeamsAdaptiveChart 'Builds' -Kind Line -Label Day -Value Passed, Failed
    New-TeamsAdaptiveCodeBlock 'Restart-Service -Name Spooler' -Language PowerShell
}
```

Teams shows code blocks on the desktop and in the browser, but not on phones.

### Teams bot

A bot can write to channels, chats, and people, answer in the same thread, and change or delete its messages. It needs a single-tenant Azure Bot with the Teams channel, and a Teams app that is installed in the team or chat, or for the person:

```powershell
$bot = New-TeamsConnection -AppId $appId -TenantId $tenantId `
    -ClientSecret (Read-Host 'Client secret' -AsSecureString)
$channel = New-TeamsConversationTarget $linkToChannel -DisplayName 'Releases'

$started = Send-TeamsMessage 'The update has started.' -Target $channel -Connection $bot -PassThru
foreach ($site in $sites) {
    # Update the site, then add the result to the thread.
    Send-TeamsMessage "$site is ready." -ReplyTo $started.Reference -Connection $bot
}
Update-TeamsMessage 'The update is complete.' -Reference $started.Reference -Connection $bot
```

`$linkToChannel` is the address from "Get link to channel" in Teams. For a direct message, use `-UserId` with the Microsoft Entra object identifier of the person, because Teams does not accept email addresses there. `Register-MessageDestination` accepts the target with `-Connection $bot`, so shared cards can use the bot too.

Shared cards with an [approval](#approvals) also need the bot in Teams.

### Slack Block Kit and file upload

```powershell
$connection = New-SlackConnection `
    -BotToken (Read-Host 'Slack bot token' -AsSecureString) `
    -WorkspaceId 'T0123456789'
$target = New-SlackConversationTarget -ConversationId 'C0123456789' -DisplayName 'Release alerts'

$message = New-SlackMessage -Text 'Build 42 is ready' -Blocks @(
    New-SlackHeader -Text 'Build approval'
    New-SlackSection -Markdown 'Build *42* is ready for review.'
    New-SlackActions -Elements @(
        New-SlackButton -Text 'Approve' -ActionId 'approve-build' -Value '42' -Style Primary
        New-SlackButton -Text 'Reject' -ActionId 'reject-build' -Value '42' -Style Danger
    )
)

Send-SlackMessage -Message $message -Target $target -Connection $connection -PassThru
Send-SlackFile -Path .\build.log -ConversationId 'C0123456789' -Connection $connection -PassThru
```

`Send-SlackFile` uses `files.getUploadURLExternal`, the provider upload URL, and `files.completeUploadExternal`. It does not use the retired `files.upload` API.

`New-SlackChart` works like the Teams chart, with up to two charts in a message. `New-SlackMarkdown` accepts ordinary Markdown, such as a changelog. Menus, checkboxes, and date pickers go into `New-SlackActions`, next to a section, or into a modal:

```powershell
New-SlackMessage 'Build report' -Blocks @(
    $builds | New-SlackChart 'Builds' -Label Day -Value Passed, Failed
    Get-Content .\CHANGELOG.md | New-SlackMarkdown
    New-SlackActions @(
        New-SlackSelect 'environment' 'Test', 'Production' -Placeholder 'Deploy to'
        New-SlackDatePicker 'deploy-date'
    )
)
```

### Slack people and schedules

A bot can send a direct message to an email address, let Slack send a message later, or show a message to one member of a channel:

```powershell
Send-SlackMessage 'Your access expires on Friday.' -Email 'anna@example.com' -Connection $connection
Send-SlackMessage 'The maintenance starts now.' -ConversationId 'C0123456789' -SendAt (Get-Date).AddHours(6) -Connection $connection
Send-SlackMessage 'Your request was received.' -ConversationId 'C0123456789' -VisibleTo 'U0123456789' -Connection $connection

Get-SlackScheduledMessage 'C0123456789' -Connection $connection | Remove-SlackScheduledMessage -Connection $connection
```

Finding people by email address needs the `users:read.email` scope. Slack schedules messages up to 120 days ahead, and cannot cancel them in the last minute. It shows a message for one member only while that person is active.

### Discord components

```powershell
$connection = New-DiscordConnection -BotToken (Read-Host 'Discord bot token' -AsSecureString)
$target = New-DiscordChannelTarget -ChannelId '123456789012345678' -GuildId '223456789012345678'

$message = New-DiscordMessage -Content 'Build 42 is ready' -Components @(
    New-DiscordActionRow -Components @(
        New-DiscordButton -Label 'Approve' -CustomId 'approve-build' -Style Success
        New-DiscordButton -Label 'Open build' -Url 'https://example.com/build/42'
    )
)

Send-DiscordMessage -Message $message -Target $target -Connection $connection -PassThru
```

Discord mention parsing defaults to nobody. Opt in with an explicit `New-DiscordAllowedMentions` policy.

A layout replaces the message text and embeds with containers, sections, galleries, files, and separators. `-PostTitle` creates a post in a forum channel, through a bot or the webhook of that channel:

```powershell
New-DiscordMessage -PostTitle 'Contoso Agent 2.1.0' -Components (
    New-DiscordContainer -Color 0x2E8540 {
        '# Contoso Agent 2.1.0'
        New-DiscordSection 'Faster startup.' -Button (New-DiscordButton 'Release notes' -Url 'https://example.com/releases/2.1.0')
        New-DiscordSeparator
        New-DiscordGallery 'https://example.com/dashboard.png'
    }
)
```

Files inside a layout need a bot, because Discord documents them as unsupported for webhooks.

### Discord polls and threads

Webhooks and bots can send polls and silent messages, which arrive without a push or desktop notification. Threads and closing a poll early need a bot:

```powershell
$poll = New-DiscordPoll 'When should we deploy?' 'Today', 'Tomorrow', @{ Text = 'Never'; Emoji = '🙈' } -Hours 8
$sent = Send-DiscordMessage (New-DiscordMessage -Poll $poll -Silent) $target -Connection $connection -PassThru

$thread = $sent.Reference | New-DiscordThread 'Deployment questions' -Connection $connection
Send-DiscordMessage (New-DiscordMessage 'Ask here.') $thread -Connection $connection

Stop-DiscordPoll $sent.Reference -Connection $connection
(Get-DiscordMessage $sent.Reference -Connection $connection).Poll.Answers
$thread | Set-DiscordThread -Archived $true -Connection $connection
```

See the examples for [charts and layouts](Examples/04-Charts-And-Layouts.ps1) and [everyday messaging](Examples/05-Everyday-Messaging.ps1).

## C# example

Products can accept `IMessageDestination` and leave the choice of provider to configuration:

```csharp
using MessageX.Core;
using MessageX.Discord;
using MessageX.Teams;

var card = new MessageCard { Title = "Deployment finished", Severity = MessageSeverity.Success };
card.Facts.Add(new MessageCardFact("Version", "1.4.0"));

IMessageDestination[] destinations = {
    new TeamsDestination(TeamsMessageTarget.ForWorkflowWebhook(teamsWorkflowUri), "Ops"),
    new DiscordDestination(DiscordMessageTarget.ForIncomingWebhook(discordWebhookUri), "Community")
};

foreach (var result in await MessageBroadcaster.SendAsync(card, destinations)) {
    Console.WriteLine($"{result.Destination}: {(result.IsSuccess ? "sent" : result.ErrorMessage)}");
}
```

Keep the results to call `MessageBroadcaster.ReplyAsync`, `UpdateAsync`, or `DeleteAsync` later. `destination.Capabilities` says what a destination supports.

`card.ToTeamsMessage()`, `card.ToSlackMessage()`, and `card.ToDiscordMessage()` return the native message, so a shared card can be a starting point for provider-specific changes.

A provider-native message looks like this:

```csharp
using MessageX.Slack;

var connection = SlackConnection.ForBotToken(
    Environment.GetEnvironmentVariable("SLACK_BOT_TOKEN")!,
    workspaceId: "T0123456789");

var message = new SlackMessageRequest { Text = "Deployment completed" };
message.Blocks.Add(new SlackHeaderBlock {
    Text = SlackTextObject.Plain("Release")
});
message.Blocks.Add(new SlackSectionBlock {
    Text = SlackTextObject.Markdown("Production deployment completed successfully.")
});

using var client = new SlackClient(connection);
var result = await client.SendAsync(
    message,
    SlackMessageTarget.ForConversation("C0123456789"));

if (!result.IsSuccess) {
    throw new InvalidOperationException($"Slack delivery failed: {result.ErrorKind}");
}
```

## Hosting

The ASP.NET Core provider packages expose verified endpoints over the shared MessageX host. The host acknowledges within provider deadlines, bounds synchronous work, deduplicates retries, and can move asynchronous work into durable storage.

Routes that must open a Slack or Discord modal use an explicit inline registration so the handler runs before the provider acknowledgement:

```csharp
router.OnAction<SlackInteractionEvent>(
    "open-approval",
    HandleApprovalAsync,
    MessageDispatchMode.Synchronous);
```

Keep ordinary handlers deferred. Synchronous registrations use bounded process-local replay protection and cannot be persisted or replayed after restart.

Transient Slack response URLs, Slack trigger IDs, and Discord interaction tokens never enter durable codecs. A restored durable event intentionally cannot use those short-lived capabilities.

### Approval answers

Each provider package handles the buttons of a `MessageCardApproval` and creates the same `MessageApprovalDecision`, so one method can decide for all of them:

```csharp
router.OnTeamsApproval(async (decision, cancellationToken) => {
    var card = await DecideAsync(decision, teams, cancellationToken);
    return card is null
        ? TeamsCardActionResponse.ShowMessage("You cannot decide this request, or it is already closed.")
        : TeamsCardActionResponse.ShowCard(card);
});
router.OnSlackApproval((decision, response, cancellationToken) => DecideAsync(decision, slack, cancellationToken));
router.OnDiscordApproval((decision, response, cancellationToken) => DecideAsync(decision, discord, cancellationToken));

async Task<MessageCard?> DecideAsync(
    MessageApprovalDecision decision, IMessageDestination destination, CancellationToken cancellationToken) {
    if (!await requests.TryDecideAsync(
            decision.Message.Provider, decision.SenderId, decision.RequestId, decision.Approved, cancellationToken)) {
        return null;
    }
    var card = (await requests.GetCardAsync(decision.RequestId, cancellationToken)).ToDecided(
        decision.Approved ? "Approved" : "Rejected", decision.Approved, decision.Comment);
    await destination.UpdateAsync(card, decision.Message, cancellationToken);
    return card;
}
```

`requests` stands for your own storage, and `teams`, `slack`, and `discord` are destinations with a bot connection. Everyone who sees the card can select a button, so the application must check the person and close the request only once. The provider verified `SenderId`. In Slack and Discord, `response` can answer only the person who selected the button, through `SlackInteractionResponseClient` or `DiscordInteractionResponseClient`.

Realtime transports are deliberately outside the first package candidate. Slack Socket Mode and the Discord Gateway need separate reconnect, heartbeat, sequence, resume, and health contracts; HTTP receive remains the supported production path for this preview.

## Supported runtimes

- `MessageX.Core`, provider libraries, hosting core, and `MessageX.PowerShell`: .NET Framework 4.7.2, .NET 8, and .NET 10 where the project contract allows it.
- ASP.NET Core hosting and DbaClientX persistence: .NET 8 and .NET 10.
- PowerShell: Windows PowerShell 5.1 and supported PowerShell 7 runtimes through target-specific binary assets.

## Build and test

```powershell
dotnet restore Sources/MessageX.slnx
dotnet build Sources/MessageX.slnx --configuration Release --no-restore
dotnet test --project Sources/MessageX.Tests/MessageX.Tests.csproj --configuration Release --no-build
```

NuGet staging is configured by `Build/project.build.json`. The PowerShell module is built by `Build/Build-Module.ps1` through PSPublishModule/PowerForge. Both publish paths are disabled by default.

## Compatibility and boundaries

- The `v2.4.0` tag preserves the historical PSTeams script implementation and its examples.
- MessageX is a separate module with its own identity. Familiar builders remain useful, but historical PSTeams and PSDiscord parameter compatibility is not a release contract. See [MIGRATION.md](MIGRATION.md).
- New code should target typed `MessageX.*` libraries and binary cmdlets rather than adding another PowerShell implementation layer.
- Repository renaming and public package publication are separate maintainer decisions; neither is implied by a local release-candidate build.

See [ARCHITECTURE.md](ARCHITECTURE.md), [SUPPORT.md](SUPPORT.md), and [ROADMAP.md](ROADMAP.md) for ownership, supported boundaries, and the remaining release gates.

## License and support

This project is licensed under the repository [LICENSE](LICENSE). Issues and focused pull requests are welcome. Commercial users can support ongoing maintenance through [GitHub Sponsors](https://github.com/sponsors/PrzemyslawKlys).
