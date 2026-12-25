# Writes the JSON of every ready-made card for Teams, Slack, and Discord. The dates are fixed, so the output is stable.
param(
    [Parameter(Mandatory)] [string] $OutputPath,
    [string] $Configuration = 'Release'
)
$ErrorActionPreference = 'Stop'

$env:MESSAGEX_USE_DEVELOPMENT_BINARIES = 'true'
$env:MESSAGEX_DEVELOPMENT_CONFIGURATION = $Configuration
Import-Module (Join-Path $PSScriptRoot '../../Module/MessageX/MessageX.psd1') -Force

$now = [DateTimeOffset] '2027-01-12T09:42:00Z'
$anna = New-MessageMention 'Anna Nowak' -TeamsUserId 'anna@example.com' -SlackId 'U012AB3CD' -DiscordUserId '123456789012345678'
$approval = New-MessageCard 'Deploy version 2.1?' 'All tests passed.' -Facts ([ordered] @{ Environment = 'Production'; Window = '20:00 to 20:30' }) -Approval (New-MessageApproval 'deploy-42' -CommentLabel 'Comment')

$cards = [ordered] @{
    'card'             = New-MessageCard 'Certificate expires soon' 'Renew it before Friday.' -Severity Warning -Facts ([ordered] @{ Server = 'web_01'; Subject = 'CN=www.example.com'; Expires = '2027-01-15' }) -Links ([ordered] @{ 'Open report' = 'https://example.com/certificates/42'; 'How to renew' = 'https://example.com/docs/renew' }) -Footer 'Certificate check' -Timestamp $now
    'alert'            = New-MessageAlert 'Disk is almost full' 'SQL01 has 2 GB left.' -Severity Critical -Affected 'SQL01' -Source 'Disk check' -StartedAt $now.AddMinutes(-42) -Mentions $anna -RunbookUrl 'https://example.com/runbooks/disk'
    'alert-resolved'   = New-MessageAlert 'Disk has free space again' -Affected 'SQL01' -Source 'Disk check' -StartedAt $now.AddMinutes(-42) -ResolvedAt $now
    'report'           = New-MessageReport 'Nightly backup' -Failed 1 -Passed 2 -Source 'Backup check' -CreatedAt $now -ReportUrl 'https://example.com/reports/42' -Table @(
        [pscustomobject] @{ Server = 'SQL01'; Status = 'Failed'; Size = '-' }
        [pscustomobject] @{ Server = 'WEB01'; Status = 'OK'; Size = '12 GB' }
        [pscustomobject] @{ Server = 'WEB02'; Status = 'OK'; Size = '14 GB' }
    )
    'release'          = New-MessageRelease 'Contoso Agent' '2.1.0' -PublishedAt $now -BreakingChanges 'The configuration file moved' -Changes 'Faster startup', 'New dashboard' -ReleaseNotesUrl 'https://example.com/releases/2.1.0' -DownloadUrl 'https://example.com/download/2.1.0'
    'digest'           = @(
        New-MessageAlert 'Disk is almost full' 'SQL01 has 2 GB left.' -Severity Critical
        [pscustomobject] @{ Title = 'Certificate expires'; Severity = 'Warning'; Details = 'In 5 days' }
        New-MessageAlert 'Website is available again' -ResolvedAt $now
    ) | New-MessageDigest 'Daily checks' -Period 'Last 24 hours' -Source 'Monitoring' -CreatedAt $now -DetailsUrl 'https://example.com/checks'
    'approval'         = $approval
    'approval-decided' = $approval.ToDecided('Approved by Anna Nowak', $true, 'Go ahead.')
}

New-Item -ItemType Directory -Path $OutputPath -Force | Out-Null
foreach ($name in $cards.Keys) {
    foreach ($provider in 'Teams', 'Slack', 'Discord') {
        $cards[$name] | ConvertTo-MessageJson -Provider $provider |
            Set-Content -LiteralPath (Join-Path $OutputPath "$name.$($provider.ToLowerInvariant()).json") -Encoding utf8NoBOM
    }
}
