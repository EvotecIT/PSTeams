# See what a card becomes for each provider without sending anything.
. "$PSScriptRoot/Import-MessageX.ps1"

$card = New-MessageCard -Title 'Certificate expires soon' -Severity Warning -Text 'Renew it before Friday.' -Facts ([ordered] @{
        Server  = 'web_01'
        Subject = 'CN=www.example.com'
        Expires = (Get-Date).AddDays(5).ToString('yyyy-MM-dd')
    }) -Links ([ordered] @{
        'Open report'  = 'https://example.com/certificates/42'
        'How to renew' = 'https://example.com/docs/renew'
    }) -Footer 'Certificate check' -Timestamp (Get-Date)

foreach ($provider in 'Teams', 'Slack', 'Discord') {
    "--- $provider"
    $card | ConvertTo-MessageJson -Provider $provider
}
