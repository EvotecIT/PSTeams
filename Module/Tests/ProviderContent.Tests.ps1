Describe 'Charts, menus, and layouts' {
    BeforeAll {
        Get-Module MessageX, MessageX.PowerShell | Remove-Module -Force -ErrorAction SilentlyContinue
        Import-Module "$PSScriptRoot\..\MessageX\MessageX.psd1" -Force
        $script:months = @(
            [pscustomobject] @{ Month = 'January'; Passed = 40; Failed = 2 }
            [pscustomobject] @{ Month = 'February'; Passed = '44'; Failed = 0 }
        )
        function Get-SlackBlock($Blocks) {
            (New-SlackMessage 'Test' -Blocks $Blocks |
                ConvertTo-SlackJson -Target (New-SlackConversationTarget 'C0123456789') | ConvertFrom-Json).blocks
        }
        function Get-DiscordPayload($Message) {
            $Message | ConvertTo-DiscordJson -Target (New-DiscordChannelTarget '123456789012345678') | ConvertFrom-Json
        }
    }

    It 'draws grouped objects, several properties, and dictionaries in Teams' {
        $card = New-TeamsAdaptiveCard {
            'Running', 'Stopped', 'Running' | Group-Object | New-TeamsAdaptiveChart 'Services' -Kind Donut -Color Good
            $months | New-TeamsAdaptiveChart 'Builds' -Label Month -Value Passed, Failed
            [ordered] @{ Passed = 12; Failed = 1 } | New-TeamsAdaptiveChart 'Tests'
        }
        $body = (New-TeamsMessage $card | ConvertTo-TeamsJson | ConvertFrom-Json).attachments[0].content.body

        $body[0].data.legend | Should -Be 'Running', 'Stopped'
        $body[0].data.value | Should -Be 2, 1
        $body[0].data[0].color | Should -Be 'good'
        $body[1].type | Should -Be 'Chart.VerticalBar.Grouped'
        $body[1].data.legend | Should -Be 'Passed', 'Failed'
        $body[1].data[0].values.y | Should -Be 40, 44
        $body[2].data.x | Should -Be 'Passed', 'Failed'
    }

    It 'rejects chart values that are not numbers' {
        { $months | New-SlackChart 'Builds' -Label Month -Value Skipped } | Should -Throw '*Skipped*'
    }

    It 'builds gauges, code blocks, and badges from friendly values' {
        $card = New-TeamsAdaptiveCard {
            New-TeamsAdaptiveGauge 87 -Segments @{ Label = 'Fine'; Size = 80; Color = 'Good' }, @{ Label = 'Full'; Size = 20 }
            'line 1', '', 'line 3' | New-TeamsAdaptiveCodeBlock -Language Bash
            New-TeamsAdaptiveBadge 'Passed' -Style Good
        }
        $body = (New-TeamsMessage $card | ConvertTo-TeamsJson | ConvertFrom-Json).attachments[0].content.body

        $body[0].segments.size | Should -Be 80, 20
        $body[1].codeSnippet | Should -Be "line 1`n`nline 3"
        $body[2].style | Should -Be 'Good'
    }

    It 'creates Slack charts, Markdown, and menus' {
        $blocks = Get-SlackBlock @(
            $months | New-SlackChart 'Builds' -Kind Line -Label Month -Value Passed, Failed
            '# Release', '- Faster' | New-SlackMarkdown
            New-SlackActions @(
                New-SlackSelect 'environment' 'Test', 'Production' -InitialValues 'Test' -ConfirmDialog @{ Title = 'Switch?'; Text = 'Sure?' }
                New-SlackSelect 'reviewers' -Source Users -Multiple
                New-SlackOverflow 'more' (New-SlackOption 'Docs' -Url 'https://example.com/docs')
                New-SlackChoices 'checks' 'Tests passed', 'Backup taken' -Multiple
                New-SlackDatePicker 'day' -InitialValue '2026-03-01'
            )
        )

        $blocks[0].chart.series[1].data.value | Should -Be 2, 0
        $blocks[1].text | Should -Be "# Release`n- Faster"
        $blocks[2].elements.type | Should -Be 'static_select', 'multi_users_select', 'overflow', 'checkboxes', 'datepicker'
        $blocks[2].elements[0].initial_option.value | Should -Be 'Test'
        $blocks[2].elements[0].confirm.title.text | Should -Be 'Switch?'
    }

    It 'creates Discord layouts from text and components' {
        $payload = Get-DiscordPayload (New-DiscordMessage -Components @(
                New-DiscordContainer -Color 0x2E8540 {
                    '# Release 1.4'
                    New-DiscordSeparator
                    New-DiscordSection 'Everything is **ready**.' -Button (New-DiscordButton 'Open' -Url 'https://example.com')
                    New-DiscordGallery 'https://example.com/cpu.png', @{ Url = 'https://example.com/disk.png'; Description = 'Disk' }
                }
                New-DiscordActionRow (New-DiscordEntitySelect 'reviewer' User)
            ))

        $payload.flags | Should -Be 32768
        $payload.components.type | Should -Be 17, 1
        $payload.components[0].components.type | Should -Be 10, 14, 9, 12
        $payload.components[0].components[3].items[1].description | Should -Be 'Disk'
        $payload.components[1].components[0].type | Should -Be 5
    }

    It 'creates Discord forum posts' {
        $payload = Get-DiscordPayload (New-DiscordMessage 'Changes' -PostTitle 'Release 1.4' -PostTagIds '423456789012345678' -PostArchiveMinutes 1440)

        $payload.name | Should -Be 'Release 1.4'
        $payload.applied_tags | Should -Be '423456789012345678'
        $payload.auto_archive_duration | Should -Be 1440
        $payload.message.content | Should -Be 'Changes'
        { New-DiscordMessage 'Changes' -PostArchiveMinutes 1440 } | Should -Throw -ErrorId 'DiscordPostTitleRequired,*'
    }
}
