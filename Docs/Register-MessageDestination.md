---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# Register-MessageDestination
## SYNOPSIS
Names a Teams, Slack, or Discord destination so that Send-Message can use it.

## SYNTAX
### Uri (Default)
```powershell
Register-MessageDestination [-Name] <string> [-Uri] <uri> [-Provider <MessageProviderName>] [-PassThru] [-Proxy <uri>] [-TimeoutSeconds <int>] [-UserAgent <string>] [<CommonParameters>]
```

### Target
```powershell
Register-MessageDestination [-Name] <string> -Target <psobject> [-Connection <psobject>] [-PassThru] [-Proxy <uri>] [-TimeoutSeconds <int>] [-UserAgent <string>] [<CommonParameters>]
```

## DESCRIPTION
Destinations stay in memory until the PowerShell process ends. Nothing is written to disk, so register them
in a script or profile and read webhook addresses and tokens from a secret store.

## EXAMPLES

### EXAMPLE 1
```powershell
Register-MessageDestination -Name Ops -Uri $Env:TEAMS_WORKFLOW_URL -Provider Teams; Register-MessageDestination -Name DevSlack -Uri $Env:SLACK_WEBHOOK_URL
```


### EXAMPLE 2
```powershell
$connection = New-SlackConnection -BotToken $secureToken; Register-MessageDestination -Name Releases -Target (New-SlackConversationTarget -ConversationId 'C0123456789') -Connection $connection
```


### EXAMPLE 3
```powershell
$bot = New-TeamsConnection -AppId $appId -TenantId $tenantId -ClientSecret $secret; Register-MessageDestination -Name Ops -Target (New-TeamsConversationTarget $channelLink) -Connection $bot
```


## PARAMETERS

### -Connection
Teams, Slack, or Discord bot connection. Required for channel, thread, and direct-message targets.

```yaml
Type: PSObject
Parameter Sets: Target
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Name
Name used with Send-Message -To. Registering the same name again replaces it.

```yaml
Type: String
Parameter Sets: Uri, Target
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -PassThru
Returns the registered destination.

```yaml
Type: SwitchParameter
Parameter Sets: Uri, Target
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Provider
Webhook provider. Slack and Discord are recognized from the address; Teams Workflows must be named.

```yaml
Type: MessageProviderName
Parameter Sets: Uri
Aliases: None
Possible values: Teams, Slack, Discord

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Proxy
HTTP proxy used for provider requests.

```yaml
Type: Uri
Parameter Sets: Uri, Target
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Target
Target created by a New-Teams*Target, New-Slack*Target, or New-Discord*Target command.

```yaml
Type: PSObject
Parameter Sets: Target
Aliases: None
Possible values:

Required: True
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -TimeoutSeconds
HTTP request timeout in seconds.

```yaml
Type: Int32
Parameter Sets: Uri, Target
Aliases: None
Possible values:

Required: False
Position: named
Default value: 100 (valid range: 1-3600)
Accept pipeline input: False
Accept wildcard characters: False
```

### -Uri
Webhook address. Treat it as a secret.

```yaml
Type: Uri
Parameter Sets: Uri
Aliases: None
Possible values:

Required: True
Position: 1
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -UserAgent
Optional product user-agent sent with provider requests.

```yaml
Type: String
Parameter Sets: Uri, Target
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `None`

## OUTPUTS

- `MessageX.Core.IMessageDestination`

## RELATED LINKS

- None
