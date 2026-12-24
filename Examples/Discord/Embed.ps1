# Full control over a Discord embed with a link button.
. "$PSScriptRoot/../Import-MessageX.ps1"

$message = New-DiscordMessage -Embeds @(
    New-DiscordEmbed -Title 'Release 1.4 is out' -Description 'Thanks to everyone who tested it.' -Color 0x2E8540 -Fields @(
        New-DiscordField -Name 'Version' -Value '1.4.0' -Inline
        New-DiscordField -Name 'Environment' -Value 'Production' -Inline
    ) -Footer (New-DiscordFooter -Text 'Release pipeline')
) -Components @(
    New-DiscordActionRow -Components @(
        New-DiscordButton -Label 'Release notes' -Url 'https://example.com/releases/1.4'
    )
)

if (-not $Env:MESSAGEX_DISCORD_WEBHOOK_URL) {
    $message | ConvertTo-DiscordJson -Target (New-DiscordChannelTarget -ChannelId '123456789012345678')
    return
}

$target = New-DiscordWebhookTarget -Uri $Env:MESSAGEX_DISCORD_WEBHOOK_URL -DisplayName 'Releases'
Send-DiscordMessage -Message $message -Target $target -PassThru
