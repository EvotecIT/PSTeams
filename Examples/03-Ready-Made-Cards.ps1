# Ready-made cards for alerts, reports, and releases. This shows the JSON and sends nothing.
. "$PSScriptRoot/Import-MessageX.ps1"

$anna = New-MessageMention 'Anna Nowak' -TeamsUserId 'anna@example.com' -SlackId 'U012AB3CD' -DiscordUserId '123456789012345678'
$started = (Get-Date).AddMinutes(-42)

$cards = @(
    New-MessageAlert 'Disk is almost full' -Severity Critical -Affected 'SQL01' -Source 'Disk check' -StartedAt $started -Mentions $anna -RunbookUrl 'https://example.com/runbooks/disk'
    New-MessageAlert 'Disk has free space again' -Affected 'SQL01' -Source 'Disk check' -StartedAt $started -ResolvedAt (Get-Date)
    New-MessageReport 'Nightly backup' -Failed 1 -Passed 2 -Source 'Backup check' -ReportUrl 'https://example.com/reports/42' -Table @(
        [pscustomobject] @{ Server = 'SQL01'; Status = 'Failed'; Size = '-' }
        [pscustomobject] @{ Server = 'WEB01'; Status = 'OK'; Size = '12 GB' }
        [pscustomobject] @{ Server = 'WEB02'; Status = 'OK'; Size = '14 GB' }
    )
    New-MessageRelease 'Contoso Agent' '2.1.0' -BreakingChanges 'The configuration file moved' -Changes 'Faster startup', 'New dashboard' -ReleaseNotesUrl 'https://example.com/releases/2.1.0'
)

foreach ($card in $cards) {
    foreach ($provider in 'Teams', 'Slack', 'Discord') {
        "--- $($card.Title) in $provider"
        $card | ConvertTo-MessageJson -Provider $provider
    }
}
