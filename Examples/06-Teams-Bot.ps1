# A Teams bot that starts a thread, adds replies, updates the first message, and asks for an approval.
# This shows the JSON of the approval and what the other commands would do. It sends nothing.
. "$PSScriptRoot/Import-MessageX.ps1"

# These identifiers are not real. Remove -WhatIf and use your own to send the messages.
$bot = New-TeamsConnection -AppId '11111111-1111-1111-1111-111111111111' `
    -TenantId '22222222-2222-2222-2222-222222222222' `
    -ClientSecret (ConvertTo-SecureString 'example' -AsPlainText -Force)
$channel = New-TeamsConversationTarget 'https://teams.microsoft.com/l/channel/19%3Areleases%40thread.tacv2/Releases' -DisplayName 'Releases'

'--- One thread for a long script'
$started = Send-TeamsMessage 'The update of 3 sites has started.' -Target $channel -Connection $bot -PassThru -WhatIf
if ($started) {
    foreach ($site in 'Sales', 'Support', 'Finance') {
        Send-TeamsMessage "$site is ready." -ReplyTo $started.Reference -Connection $bot
    }
    Update-TeamsMessage 'The update of 3 sites is complete.' -Reference $started.Reference -Connection $bot
}

'--- A direct message'
Send-TeamsMessage 'Your access expires on Friday.' -Connection $bot -WhatIf `
    -Target (New-TeamsConversationTarget -UserId '33333333-3333-3333-3333-333333333333' -DisplayName 'Anna Nowak')

'--- An approval. The application that hosts the bot receives the answer.'
New-MessageCard -Title 'Deploy version 2.1?' -Text 'All tests passed.' -Facts @{ Environment = 'Production' } |
    New-TeamsApproval -RequestId 'deploy-42' -CommentLabel 'Comment' |
    ConvertTo-TeamsJson
