# An approval and a digest for Teams, Slack, and Discord. This shows the JSON and sends nothing.
. "$PSScriptRoot/Import-MessageX.ps1"

# The application that hosts your bot receives the answer, together with 'deploy-42'.
$approval = New-MessageApproval 'deploy-42' -CommentLabel 'Comment'

$checks = @(
    New-MessageAlert 'Disk is almost full' 'SQL01 has 2 GB left.' -Severity Critical
    New-MessageAlert 'Website is available again' -ResolvedAt (Get-Date)
    [pscustomobject] @{ Title = 'Certificate expires'; Severity = 'Warning'; Details = 'In 5 days' }
)

$cards = @(
    New-MessageCard 'Deploy version 2.1?' 'All tests passed.' -Facts @{ Environment = 'Production' } -Approval $approval
    $checks | New-MessageDigest 'Daily checks' -Period 'Last 24 hours' -Source 'Monitoring' -DetailsUrl 'https://example.com/checks'
)

foreach ($card in $cards) {
    foreach ($provider in 'Teams', 'Slack', 'Discord') {
        "--- $($card.Title) in $provider"
        $card | ConvertTo-MessageJson -Provider $provider
    }
}
