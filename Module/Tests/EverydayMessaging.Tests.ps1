Describe 'Everyday messaging' {
    BeforeAll {
        Get-Module MessageX, MessageX.PowerShell | Remove-Module -Force -ErrorAction SilentlyContinue
        Import-Module "$PSScriptRoot\..\MessageX\MessageX.psd1" -Force
        $script:slack = New-SlackConnection -BotToken (ConvertTo-SecureString 'xoxb-example' -AsPlainText -Force)
    }

    It 'creates a silent poll from text and dictionaries' {
        $poll = New-DiscordPoll 'Which days work?' 'Monday', @{ Text = 'Friday'; Emoji = 'party:223456789012345678' } -Hours 48 -Multiple
        $payload = New-DiscordMessage -Poll $poll -Silent |
            ConvertTo-DiscordJson -Target (New-DiscordChannelTarget '123456789012345678') | ConvertFrom-Json

        $payload.flags | Should -Be 4096
        $payload.poll.question.text | Should -Be 'Which days work?'
        $payload.poll.answers.poll_media.text | Should -Be 'Monday', 'Friday'
        $payload.poll.answers[1].poll_media.emoji.id | Should -Be '223456789012345678'
        $payload.poll.duration | Should -Be 48
        $payload.poll.allow_multiselect | Should -BeTrue
    }

    It 'refuses to schedule a message for one member' {
        { Send-SlackMessage 'Hi' -ConversationId 'C0123456789' -VisibleTo 'U0123456789' -SendAt (Get-Date).AddHours(1) -Connection $slack } |
            Should -Throw '*-SendAt or -VisibleTo*'
    }

    It 'refuses times that Slack cannot schedule' {
        { Send-SlackMessage 'Hi' -ConversationId 'C0123456789' -SendAt (Get-Date).AddDays(-1) -Connection $slack -ErrorAction Stop } |
            Should -Throw '*in the future*'
    }

    It 'asks for a connection before it looks up an email address' {
        { Send-SlackMessage 'Hi' -Email 'anna@example.com' } | Should -Throw '*SlackConnection is required*'
    }
}
