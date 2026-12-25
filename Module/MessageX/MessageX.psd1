@{
    RootModule           = 'MessageX.psm1'
    ModuleVersion        = '0.1.0'
    GUID                 = 'd62b583e-c92b-4ac1-b83d-b7d710e48cb5'
    Author               = 'Przemyslaw Klys'
    CompanyName          = 'Evotec'
    Copyright            = '(c) 2011 - 2026 Przemyslaw Klys @ Evotec. All rights reserved.'
    Description          = 'Compose and deliver Teams, Slack, and Discord messages with typed MessageX libraries and compiled PowerShell cmdlets.'
    PowerShellVersion    = '5.1'
    CompatiblePSEditions = @('Desktop', 'Core')
    FunctionsToExport    = @()
    CmdletsToExport      = @('Add-DiscordReaction', 'Add-SlackReaction', 'ConvertTo-DiscordJson', 'ConvertTo-MessageJson', 'ConvertTo-SlackJson', 'ConvertTo-TeamsJson', 'Get-DiscordMessage', 'Get-MessageDestination', 'Get-SlackScheduledMessage', 'Get-SlackUser', 'New-DiscordActionRow', 'New-DiscordAllowedMentions', 'New-DiscordAttachment', 'New-DiscordAuthor', 'New-DiscordButton', 'New-DiscordChannelTarget', 'New-DiscordConnection', 'New-DiscordContainer', 'New-DiscordDirectMessageTarget', 'New-DiscordEmbed', 'New-DiscordEntitySelect', 'New-DiscordField', 'New-DiscordFileDisplay', 'New-DiscordFooter', 'New-DiscordGallery', 'New-DiscordImage', 'New-DiscordMessage', 'New-DiscordModal', 'New-DiscordPoll', 'New-DiscordSection', 'New-DiscordSelectOption', 'New-DiscordSeparator', 'New-DiscordStringSelect', 'New-DiscordText', 'New-DiscordTextInput', 'New-DiscordThread', 'New-DiscordThreadTarget', 'New-DiscordWebhookTarget', 'New-MessageAlert', 'New-MessageApproval', 'New-MessageCard', 'New-MessageDigest', 'New-MessageMention', 'New-MessageRelease', 'New-MessageReport', 'New-SlackActions', 'New-SlackButton', 'New-SlackChart', 'New-SlackChoices', 'New-SlackConnection', 'New-SlackContext', 'New-SlackConversationTarget', 'New-SlackDatePicker', 'New-SlackDivider', 'New-SlackHeader', 'New-SlackImage', 'New-SlackInput', 'New-SlackMarkdown', 'New-SlackMessage', 'New-SlackModal', 'New-SlackOption', 'New-SlackOverflow', 'New-SlackPlainTextInput', 'New-SlackSection', 'New-SlackSelect', 'New-SlackText', 'New-SlackWebhookTarget', 'New-TeamsAdaptiveActionSet', 'New-TeamsAdaptiveBadge', 'New-TeamsAdaptiveCard', 'New-TeamsAdaptiveChart', 'New-TeamsAdaptiveChoiceInput', 'New-TeamsAdaptiveCodeBlock', 'New-TeamsAdaptiveColumn', 'New-TeamsAdaptiveColumnSet', 'New-TeamsAdaptiveContainer', 'New-TeamsAdaptiveDateInput', 'New-TeamsAdaptiveExecuteAction', 'New-TeamsAdaptiveFact', 'New-TeamsAdaptiveFactSet', 'New-TeamsAdaptiveGauge', 'New-TeamsAdaptiveImage', 'New-TeamsAdaptiveImageSet', 'New-TeamsAdaptiveMedia', 'New-TeamsAdaptiveMediaSource', 'New-TeamsAdaptiveMention', 'New-TeamsAdaptiveOpenUrlAction', 'New-TeamsAdaptiveRichTextBlock', 'New-TeamsAdaptiveShowCardAction', 'New-TeamsAdaptiveTable', 'New-TeamsAdaptiveTextBlock', 'New-TeamsAdaptiveTextInput', 'New-TeamsAdaptiveTextRun', 'New-TeamsAdaptiveToggleInput', 'New-TeamsAdaptiveToggleVisibilityAction', 'New-TeamsConnection', 'New-TeamsConversationTarget', 'New-TeamsMessage', 'New-TeamsWebhookTarget', 'Register-MessageDestination', 'Remove-DiscordMessage', 'Remove-DiscordReaction', 'Remove-Message', 'Remove-SlackMessage', 'Remove-SlackReaction', 'Remove-SlackScheduledMessage', 'Remove-TeamsMessage', 'Resolve-SlackConversation', 'Send-DiscordMessage', 'Send-Message', 'Send-MessageReply', 'Send-SlackFile', 'Send-SlackMessage', 'Send-TeamsMessage', 'Set-DiscordThread', 'Stop-DiscordPoll', 'Test-DiscordInteractionSignature', 'Unregister-MessageDestination', 'Update-DiscordMessage', 'Update-Message', 'Update-SlackMessage', 'Update-TeamsMessage')
    AliasesToExport      = @()
    PrivateData          = @{
        PSData = @{
            Tags                       = @('Teams', 'Slack', 'Discord', 'Microsoft', 'MSTeams', 'Notifications', 'Webhook', 'PowerShell', 'Windows', 'MacOS', 'Linux')
            ProjectUri                 = 'https://github.com/EvotecIT/MessageX'
            ReleaseNotes               = 'Initial MessageX candidate. See MIGRATION.md for the transition from historical PSTeams and PSDiscord modules.'
            RequireLicenseAcceptance   = $false
            ExternalModuleDependencies = @()
        }
    }
    RequiredModules      = @()
}
