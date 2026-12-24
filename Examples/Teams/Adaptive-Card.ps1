# Full control over a Teams Adaptive Card. The JSON can be pasted into the Adaptive Cards designer.
. "$PSScriptRoot/../Import-MessageX.ps1"

$card = New-TeamsAdaptiveCard -Body {
    New-TeamsAdaptiveContainer -Style good -Bleed -Items {
        New-TeamsAdaptiveTextBlock -Text 'Release 1.4 is out' -Size Large -Weight Bolder
    }
    New-TeamsAdaptiveColumnSet -Columns {
        New-TeamsAdaptiveColumn -Width auto -Items {
            New-TeamsAdaptiveImage -Url 'https://example.com/product.png' -AltText 'Product logo'
        }
        New-TeamsAdaptiveColumn -Width stretch -Items {
            New-TeamsAdaptiveFactSet -Facts {
                New-TeamsAdaptiveFact -Title 'Version' -Value '1.4.0'
                New-TeamsAdaptiveFact -Title 'Environment' -Value 'Production'
            }
        }
    }
} -Actions {
    New-TeamsAdaptiveOpenUrlAction -Title 'Release notes' -Url 'https://example.com/releases/1.4'
} -FallbackText 'Release 1.4 is out.'

$message = New-TeamsMessage -AdaptiveCard $card -Summary 'Release 1.4 is out'
$message | ConvertTo-TeamsJson

if ($Env:MESSAGEX_TEAMS_WORKFLOW_URL) {
    $target = New-TeamsWebhookTarget -Uri $Env:MESSAGEX_TEAMS_WORKFLOW_URL -Destination Channel -DisplayName 'Releases'
    Send-TeamsMessage -Message $message -Target $target -PassThru
}
