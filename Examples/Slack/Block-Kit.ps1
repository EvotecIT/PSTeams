# Full control over Slack Block Kit, sent by a bot that can reply later.
. "$PSScriptRoot/../Import-MessageX.ps1"

$message = New-SlackMessage -Text 'Release 1.4 is ready for approval' -Blocks @(
    New-SlackHeader -Text 'Release 1.4'
    New-SlackSection -Markdown 'Ready for *production*.' -Fields @(
        New-SlackText -Markdown "*Version*`n1.4.0"
        New-SlackText -Markdown "*Environment*`nProduction"
    )
    New-SlackDivider
    New-SlackActions -Elements @(
        New-SlackButton -Text 'Approve' -ActionId 'approve-release' -Value '1.4.0' -Style Primary
        New-SlackButton -Text 'Reject' -ActionId 'reject-release' -Value '1.4.0' -Style Danger
    )
)

if (-not $Env:MESSAGEX_SLACK_BOT_TOKEN -or -not $Env:MESSAGEX_SLACK_CHANNEL_ID) {
    $message | ConvertTo-SlackJson -Target (New-SlackConversationTarget -ConversationId 'C0123456789')
    return
}

$connection = New-SlackConnection -BotToken (ConvertTo-SecureString $Env:MESSAGEX_SLACK_BOT_TOKEN -AsPlainText -Force)
$target = New-SlackConversationTarget -ConversationId $Env:MESSAGEX_SLACK_CHANNEL_ID
Send-SlackMessage -Message $message -Target $target -Connection $connection -PassThru
