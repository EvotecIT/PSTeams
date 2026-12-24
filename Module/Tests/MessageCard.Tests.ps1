Describe 'Send one card to any provider' {
    BeforeAll {
        Get-Module MessageX, MessageX.PowerShell | Remove-Module -Force -ErrorAction SilentlyContinue
        Import-Module "$PSScriptRoot\..\MessageX\MessageX.psd1" -Force
        $script:TeamsUri = 'https://example.test/workflow/secret'
    }

    AfterEach {
        Get-MessageDestination | Unregister-MessageDestination
    }

    It 'keeps the order of ordered facts and links in <Provider> JSON' -ForEach @(
        @{ Provider = 'Teams' }, @{ Provider = 'Slack' }, @{ Provider = 'Discord' }
    ) {
        $json = New-MessageCard -Title 'Build failed' -Severity Error -Facts ([ordered] @{ Zebra = 1; Apple = $null }) -Links ([ordered] @{
                Second = 'https://example.test/2'; First = 'https://example.test/1'
            }) | ConvertTo-MessageJson -Provider $Provider

        $json | Should -Match 'Zebra.*Apple'
        $json | Should -Match 'https://example.test/2.*https://example.test/1'
    }

    It 'recognizes Slack and Discord addresses but not unknown ones' {
        (Register-MessageDestination Dev 'https://hooks.slack.com/services/T0/B0/secret' -PassThru).Provider | Should -Be 'slack'
        (Register-MessageDestination Chat "https://discord.com/api/webhooks/123456789012345678/$('a' * 20)" -PassThru).Provider | Should -Be 'discord'
        { Register-MessageDestination Ops $TeamsUri } | Should -Throw '*-Provider Teams*'
        (Register-MessageDestination Ops $TeamsUri -Provider Teams -PassThru).Provider | Should -Be 'teams'
        (Get-MessageDestination).Name | Should -Be @('Chat', 'Dev', 'Ops')
        Get-MessageDestination | Format-List * | Out-String | Should -Not -Match 'secret'
    }

    It 'requires a connection for bot targets' {
        $target = New-SlackConversationTarget -ConversationId 'C0123456789'
        { Register-MessageDestination Bot -Target $target } | Should -Throw '*-Connection*'
        $connection = New-SlackConnection -BotToken (ConvertTo-SecureString 'xoxb-test' -AsPlainText -Force)
        (Register-MessageDestination Bot -Target $target -Connection $connection -PassThru).Provider | Should -Be 'slack'
    }

    It 'stops before sending when any destination name is unknown' {
        Register-MessageDestination Ops $TeamsUri -Provider Teams
        { Send-Message -To Ops, Typo -Title 'Hello' -WhatIf } | Should -Throw "*'Typo' is not registered*"
    }

    It 'supports WhatIf with the short form' {
        Register-MessageDestination Ops $TeamsUri -Provider Teams
        Send-Message -To Ops -Title 'Hello' -Severity Success -Links 'https://example.test' -WhatIf -PassThru | Should -BeNullOrEmpty
    }

    It 'reports a failed delivery as an error and a result' {
        # Nothing listens on this port, so the request fails locally.
        Register-MessageDestination Ops 'https://127.0.0.1:9/secret' -Provider Teams
        $result = Send-Message -To Ops -Title 'Hello' -PassThru -ErrorAction SilentlyContinue -ErrorVariable failure
        $result.IsSuccess | Should -BeFalse
        $failure[0].FullyQualifiedErrorId | Should -Match 'MessageDeliveryFailed'
        "$failure" | Should -Not -Match 'secret'
    }

    It 'explains follow-ups that a destination cannot do' -ForEach @(
        @{ Command = { $args[0] | Update-Message 'Back' -PassThru -ErrorAction SilentlyContinue } }
        @{ Command = { $args[0] | Send-MessageReply -Text 'Restarting' -PassThru -ErrorAction SilentlyContinue } }
        @{ Command = { $args[0] | Remove-Message -PassThru -Confirm:$false -ErrorAction SilentlyContinue } }
    ) {
        Register-MessageDestination Ops 'https://127.0.0.1:9/secret' -Provider Teams
        $sent = Send-Message -To Ops -Title 'Down' -PassThru -ErrorAction SilentlyContinue
        $result = & $Command $sent
        $result.ErrorKind | Should -Be 'Unsupported'
        "$($result.Destination)" | Should -Be 'Ops'
    }
}
