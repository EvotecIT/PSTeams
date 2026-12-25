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

    It 'shows objects and dictionaries as a table' {
        $rows = [pscustomobject] @{ Server = 'web_01'; Free = 5 }, @{ Free = 7; Server = 'web_02' }
        $card = New-MessageCard -Title 'Disks' -Table $rows
        $card.Table.Columns | Should -Be @('Server', 'Free')
        $card.Table.Rows[1] | Should -Be @('web_02', '7')

        $row = [System.Collections.Generic.Dictionary[string, object]]::new()
        $row['Server'] = 'web_03'
        (New-MessageCard -Title 'Disks' -Table $row).Table.Rows[0] | Should -Be @('web_03')
    }

    It 'explains tables it cannot show' {
        { New-MessageCard -Title 'Text' -Table 'one', 'two' } | Should -Throw '*objects with properties*'
        { New-MessageCard -Title 'Wide' -Table (Get-Process -Id $PID) } | Should -Throw '*Select-Object*'
    }

    It 'resolves file paths and warns when a destination cannot receive files' {
        Set-Content TestDrive:/build.log 'failed'
        Register-MessageDestination Ops 'https://127.0.0.1:9/secret' -Provider Teams
        Send-Message -To Ops -Title 'Log' -Files TestDrive:/build.log -ErrorAction SilentlyContinue -WarningVariable warning -WarningAction SilentlyContinue
        "$warning" | Should -Match "'Ops' \(teams\) cannot receive files"
    }

    It 'creates ready-made cards that every provider accepts' {
        $anna = New-MessageMention 'Anna' -TeamsUserId 'anna@example.test' -SlackId 'U012AB3CD'
        $cards = @(
            New-MessageAlert 'Disk is full' -Affected 'SQL01' -StartedAt (Get-Date) -Mentions $anna
            New-MessageReport 'Backup' -Failed 1 -Passed 4 -Table ([pscustomobject] @{ Server = 'SQL01' })
            New-MessageRelease 'Contoso Agent' '2.1.0' -Changes 'Faster', 'Smaller' -Links 'https://example.test'
        )
        "$($cards.Severity)" | Should -Be 'Error Error Information'
        foreach ($provider in 'Teams', 'Slack', 'Discord') {
            @($cards | ConvertTo-MessageJson -Provider $provider).Count | Should -Be 3
        }
    }

    It 'adds approval buttons with an identifier or with more options' {
        $short = New-MessageCard 'Deploy?' -Approval 'deploy-42' | ConvertTo-MessageJson -Provider Discord | ConvertFrom-Json
        $short.components[0].components.custom_id | Should -Be 'messagex.approve:deploy-42', 'messagex.reject:deploy-42'

        $card = New-MessageCard 'Deploy?' -Approval (New-MessageApproval 'deploy-42' -CommentLabel 'Comment' -RejectText 'Stop')
        $teams = ($card | ConvertTo-MessageJson -Provider Teams | ConvertFrom-Json).attachments[0].content
        $teams.actions.title | Should -Be 'Approve', 'Stop'
        $teams.body[-1].label | Should -Be 'Comment'
    }

    It 'collects cards, objects, and texts in a digest' {
        $digest = @(
            'Backup finished'
            [pscustomobject] @{ Title = 'Certificate expires'; Severity = 'Warning'; Details = 'In 5 days' }
            New-MessageAlert 'Disk is full' -Severity Critical
        ) | New-MessageDigest 'Daily checks' -Period 'Last 24 hours'
        $digest.Severity | Should -Be 'Critical'
        $digest.Table.Rows | ForEach-Object { $_[1] } | Should -Be 'Disk is full', 'Certificate expires', 'Backup finished'
        (@() | New-MessageDigest 'Daily checks').Text | Should -Be 'Nothing to report.'
    }
}
