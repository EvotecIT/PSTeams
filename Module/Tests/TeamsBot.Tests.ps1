Describe 'Teams bot messages' {
    BeforeAll {
        Get-Module MessageX, MessageX.PowerShell | Remove-Module -Force -ErrorAction SilentlyContinue
        Import-Module "$PSScriptRoot\..\MessageX\MessageX.psd1" -Force
        $script:bot = New-TeamsConnection -AppId '11111111-1111-1111-1111-111111111111' `
            -TenantId '22222222-2222-2222-2222-222222222222' -ClientSecret (ConvertTo-SecureString 'example' -AsPlainText -Force)
        $script:channel = New-TeamsConversationTarget '19:releases@thread.tacv2' -DisplayName 'Releases'
    }

    It 'chooses text, message, and reply parameters' {
        $reference = [MessageX.Core.MessageReference]::new('teams', '100')
        $reference.ConversationId = '19:releases@thread.tacv2'
        $message = New-TeamsMessage (New-TeamsAdaptiveCard { New-TeamsAdaptiveTextBlock 'Hello' })

        { Send-TeamsMessage 'Hello' -Target $channel -Connection $bot -WhatIf } | Should -Not -Throw
        { $message | Send-TeamsMessage -Target $channel -Connection $bot -WhatIf } | Should -Not -Throw
        { Send-TeamsMessage 'Hello' -ReplyTo $reference -Connection $bot -WhatIf } | Should -Not -Throw
        { $message | Send-TeamsMessage -ReplyTo $reference -Connection $bot -WhatIf } | Should -Not -Throw
        { Update-TeamsMessage 'Done' $reference -Connection $bot -WhatIf } | Should -Not -Throw
    }

    It 'asks for a connection before it uses a channel' {
        { Send-TeamsMessage 'Hello' -Target $channel } | Should -Throw '*requires -Connection*'
        { Register-MessageDestination -Name Ops -Target $channel } | Should -Throw '*requires -Connection*'
    }

    It 'hides the client secret' {
        ($bot | Out-String) + ($bot | ConvertTo-Json -Depth 3) | Should -Not -Match '"example"|: example'
    }

    It 'creates an approval from a shared card' {
        $json = New-MessageCard -Title 'Deploy version 2.1?' | New-TeamsApproval -RequestId 'deploy-42' -CommentLabel 'Comment' |
            ConvertTo-TeamsJson | ConvertFrom-Json
        $card = $json.attachments[0].content

        $card.actions.title | Should -Be 'Approve', 'Reject'
        $card.actions[0].data.'messagex.requestId' | Should -Be 'deploy-42'
        $card.body[-1].label | Should -Be 'Comment'
    }

    It 'creates a form' {
        $card = New-TeamsAdaptiveCard {
            New-TeamsAdaptiveChoiceInput 'server' ([ordered]@{ 'Web server' = 'WEB01'; 'Database' = 'SQL01' }) -Required
            New-TeamsAdaptiveToggleInput 'notify' 'Notify the team'
            New-TeamsAdaptiveDateInput 'day' -Minimum '2027-01-02'
        } -Actions { New-TeamsAdaptiveExecuteAction 'Restart' 'restart' -Data @{ Attempt = 2 } }
        $content = (New-TeamsMessage $card | ConvertTo-TeamsJson | ConvertFrom-Json).attachments[0].content

        $content.body[0].choices.value | Should -Be 'WEB01', 'SQL01'
        $content.body[1].value | Should -Be 'false'
        $content.actions[0].data.Attempt | Should -Be '2'
    }
}
