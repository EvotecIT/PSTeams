---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# Get-SlackUser
## SYNOPSIS
Finds an active person in the Slack workspace by email address.

## SYNTAX
### __AllParameterSets
```powershell
Get-SlackUser [-Email] <string> -Connection <SlackConnection> [-Proxy <uri>] [-TimeoutSeconds <int>] [-UserAgent <string>] [<CommonParameters>]
```

## DESCRIPTION
The bot needs the users:read.email scope.

## EXAMPLES

### EXAMPLE 1
```powershell
Get-SlackUser 'anna@example.com' -Connection $connection
```


### EXAMPLE 2
```powershell
$anna = Get-SlackUser 'anna@example.com' -Connection $connection; New-MessageMention $anna.RealName -SlackId $anna.Id
```


## PARAMETERS

### -Connection
Slack bot connection.

```yaml
Type: SlackConnection
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Email
Email address of the Slack account.

```yaml
Type: String
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: True (ByValue)
Accept wildcard characters: False
```

### -Proxy
HTTP proxy used for provider requests.

```yaml
Type: Uri
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -TimeoutSeconds
HTTP request timeout in seconds.

```yaml
Type: Int32
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: 100 (valid range: 1-3600)
Accept pipeline input: False
Accept wildcard characters: False
```

### -UserAgent
Optional product user-agent sent with provider requests.

```yaml
Type: String
Parameter Sets: __AllParameterSets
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

- `System.String`

## OUTPUTS

- `MessageX.Slack.SlackUser`

## RELATED LINKS

- None
