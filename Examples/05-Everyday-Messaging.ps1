# Polls, silent messages, threads, direct messages, and schedules.
# This shows the JSON of a poll and what the other commands would do. It sends nothing.
. "$PSScriptRoot/Import-MessageX.ps1"

'--- Discord: a silent poll'
$poll = New-DiscordPoll 'When should we deploy?' 'Today', 'Tomorrow', @{ Text = 'Never'; Emoji = '🙈' } -Hours 8
New-DiscordMessage -Poll $poll -Silent |
    ConvertTo-DiscordJson -Target (New-DiscordChannelTarget '123456789012345678')

# These tokens are not real. Remove -WhatIf and use your own to send the messages.
$slack = New-SlackConnection -BotToken (ConvertTo-SecureString 'xoxb-example' -AsPlainText -Force)
$discord = New-DiscordConnection -BotToken (ConvertTo-SecureString 'example-token-that-is-not-real' -AsPlainText -Force)

'--- Slack: a direct message, a scheduled message, and a message for one person'
Send-SlackMessage 'Your access expires on Friday.' -Email 'anna@example.com' -Connection $slack -WhatIf
Send-SlackMessage 'The maintenance starts now.' -ConversationId 'C0123456789' -SendAt (Get-Date).AddHours(6) -Connection $slack -WhatIf
Send-SlackMessage 'Your request was received.' -ConversationId 'C0123456789' -VisibleTo 'U0123456789' -Connection $slack -WhatIf

'--- Discord: a thread'
New-DiscordThread 'Incident 42' -ChannelId '123456789012345678' -Connection $discord -WhatIf
