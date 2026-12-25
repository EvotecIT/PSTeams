# Charts, code, menus, and layouts that only one provider offers. This shows the JSON and sends nothing.
. "$PSScriptRoot/Import-MessageX.ps1"

$builds = @(
    [pscustomobject] @{ Day = 'Monday'; Passed = 14; Failed = 2 }
    [pscustomobject] @{ Day = 'Tuesday'; Passed = 18; Failed = 0 }
    [pscustomobject] @{ Day = 'Wednesday'; Passed = 16; Failed = 1 }
)

'--- Teams: chart, gauge, badge, and code'
$card = New-TeamsAdaptiveCard -FullWidth {
    New-TeamsAdaptiveBadge 'Build failed' -Style Attention
    $builds | New-TeamsAdaptiveChart 'Builds' -Kind StackedVerticalBar -Label Day -Value Passed, Failed -Color Good, Attention
    New-TeamsAdaptiveGauge 87 -Title 'Disk C:' -Segments @{ Label = 'Fine'; Size = 80; Color = 'Good' }, @{ Label = 'Nearly full'; Size = 20; Color = 'Attention' }
    New-TeamsAdaptiveCodeBlock 'Restart-Service -Name Spooler' -Language PowerShell
}
New-TeamsMessage $card | ConvertTo-TeamsJson

'--- Slack: chart, Markdown, and menus'
$blocks = @(
    $builds | New-SlackChart 'Builds' -Label Day -Value Passed, Failed
    New-SlackMarkdown "## Wednesday`n1. One build failed`n2. The disk is nearly full"
    New-SlackActions @(
        New-SlackSelect 'environment' 'Test', 'Production' -Placeholder 'Deploy to'
        New-SlackDatePicker 'deploy-date'
        New-SlackButton 'Restart' 'restart' -Style Danger -ConfirmDialog @{ Title = 'Restart the service?'; Text = 'Users are disconnected.'; Danger = $true }
    )
)
New-SlackMessage 'Build report' -Blocks $blocks | ConvertTo-SlackJson -Target (New-SlackConversationTarget 'C0123456789')

'--- Discord: a layout as a forum post'
$layout = New-DiscordContainer -Color 0x2E8540 {
    '# Contoso Agent 2.1.0'
    New-DiscordSection 'Faster startup and a **new dashboard**.' -Button (New-DiscordButton 'Release notes' -Url 'https://example.com/releases/2.1.0')
    New-DiscordSeparator
    New-DiscordGallery @{ Url = 'https://example.com/dashboard.png'; Description = 'The new dashboard' }
}
New-DiscordMessage -Components $layout -PostTitle 'Contoso Agent 2.1.0' |
    ConvertTo-DiscordJson -Target (New-DiscordChannelTarget '123456789012345678')
