# The shortest way to send one message to any mix of Teams, Slack, and Discord.
. "$PSScriptRoot/Import-MessageX.ps1"

# Webhook addresses are secrets. Read them from the environment or a secret store.
$destinations = @(
    if ($Env:MESSAGEX_TEAMS_WORKFLOW_URL) {
        Register-MessageDestination -Name Ops -Uri $Env:MESSAGEX_TEAMS_WORKFLOW_URL -Provider Teams -PassThru
    }
    if ($Env:MESSAGEX_SLACK_WEBHOOK_URL) {
        Register-MessageDestination -Name DevSlack -Uri $Env:MESSAGEX_SLACK_WEBHOOK_URL -PassThru
    }
    if ($Env:MESSAGEX_DISCORD_WEBHOOK_URL) {
        Register-MessageDestination -Name Community -Uri $Env:MESSAGEX_DISCORD_WEBHOOK_URL -PassThru
    }
)
if (-not $destinations) {
    Write-Warning 'Set at least one of the MESSAGEX_*_URL environment variables first.'
    return
}

Send-Message -To $destinations -Title 'Hello from MessageX' -PassThru

Send-Message -To $destinations -Title 'Build 42 failed' -Severity Error -Text 'Two tests failed on Windows.' -Facts ([ordered] @{
        Branch = 'main'
        Stage  = 'Test'
    }) -Links 'https://example.com/build/42' -PassThru
