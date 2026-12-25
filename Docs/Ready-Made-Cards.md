# Ready-made cards

Every card below comes from one command and works in Teams, Slack, and Discord.

The images are previews drawn from the JSON that MessageX sends. They are not screenshots, so fonts, colors, and spacing differ a little in the real applications. [Build/CardPreviews](../Build/CardPreviews/README.md) draws them again after a change.

## Card

```powershell
New-MessageCard 'Certificate expires soon' 'Renew it before Friday.' -Severity Warning -Facts ([ordered] @{
    Server  = 'web_01'
    Subject = 'CN=www.example.com'
    Expires = '2027-01-15'
}) -Links ([ordered] @{
    'Open report'  = 'https://example.com/certificates/42'
    'How to renew' = 'https://example.com/docs/renew'
}) -Footer 'Certificate check' -Timestamp (Get-Date)
```

![A warning card with three facts and two links in Teams, Slack, and Discord](Images/Cards/card.png)

## Alert

```powershell
$anna = New-MessageMention 'Anna Nowak' -TeamsUserId 'anna@example.com' -SlackId 'U012AB3CD' -DiscordUserId '123456789012345678'
New-MessageAlert 'Disk is almost full' 'SQL01 has 2 GB left.' -Severity Critical -Affected 'SQL01' -Source 'Disk check' `
    -StartedAt $started -Mentions $anna -RunbookUrl 'https://example.com/runbooks/disk'
```

![A critical alert that mentions a person in Teams, Slack, and Discord](Images/Cards/alert.png)

Add `-ResolvedAt` when the problem is over. The card turns green and shows how long it took:

```powershell
New-MessageAlert 'Disk has free space again' -Affected 'SQL01' -Source 'Disk check' -StartedAt $started -ResolvedAt (Get-Date)
```

![A resolved alert with its duration in Teams, Slack, and Discord](Images/Cards/alert-resolved.png)

## Report

```powershell
New-MessageReport 'Nightly backup' -Failed 1 -Passed 2 -Table $results -Source 'Backup check' -ReportUrl 'https://example.com/reports/42'
```

![A report with counts and a table in Teams, Slack, and Discord](Images/Cards/report.png)

## Release

```powershell
New-MessageRelease 'Contoso Agent' '2.1.0' -BreakingChanges 'The configuration file moved' -Changes 'Faster startup', 'New dashboard' `
    -ReleaseNotesUrl 'https://example.com/releases/2.1.0' -DownloadUrl 'https://example.com/download/2.1.0'
```

![A release with breaking changes and news in Teams, Slack, and Discord](Images/Cards/release.png)

## Digest

```powershell
$alerts | New-MessageDigest 'Daily checks' -Period 'Last 24 hours' -Source 'Monitoring' -DetailsUrl 'https://example.com/checks'
```

![A digest of three events in Teams, Slack, and Discord](Images/Cards/digest.png)

Discord has no tables, so it shows aligned text and shortens long values.

## Approval

```powershell
New-MessageCard 'Deploy version 2.1?' 'All tests passed.' -Facts ([ordered] @{
    Environment = 'Production'
    Window      = '20:00 to 20:30'
}) -Approval (New-MessageApproval 'deploy-42' -CommentLabel 'Comment')
```

![An approval with Approve and Reject buttons in Teams, Slack, and Discord](Images/Cards/approval.png)

Discord messages cannot contain a comment field. After the decision, the application that hosts the bot can replace the buttons with the answer:

![The same card after it was approved in Teams, Slack, and Discord](Images/Cards/approval-decided.png)
