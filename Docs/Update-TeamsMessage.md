---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# Update-TeamsMessage
## SYNOPSIS
Replaces the content of a message that a Teams bot sent.

## SYNTAX
### Typed (Default)
```powershell
Update-TeamsMessage [-Message] <TeamsMessageRequest> [-Reference] <MessageReference> -Connection <TeamsConnection> [-PassThru] [-Proxy <uri>] [-TimeoutSeconds <int>] [-UserAgent <string>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

### Text
```powershell
Update-TeamsMessage [-Text] <string> [-Reference] <MessageReference> -Connection <TeamsConnection> [-PassThru] [-Proxy <uri>] [-TimeoutSeconds <int>] [-UserAgent <string>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

## DESCRIPTION
Replaces the content of a message that a Teams bot sent.

## EXAMPLES

### EXAMPLE 1
```powershell
$sent = Send-TeamsMessage 'Update started' -Target $channel -Connection $bot -PassThru; Update-TeamsMessage 'Update finished' -Reference $sent.Reference -Connection $bot
```


## PARAMETERS

### -Connection
Teams bot connection.

```yaml
Type: TeamsConnection
Parameter Sets: Typed, Text
Aliases: None
Possible values:

Required: True
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Message
New content created by New-TeamsMessage.

```yaml
Type: TeamsMessageRequest
Parameter Sets: Typed
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: True (ByValue)
Accept wildcard characters: False
```

### -PassThru
Returns the delivery result.

```yaml
Type: SwitchParameter
Parameter Sets: Typed, Text
Aliases: None
Possible values:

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
Parameter Sets: Typed, Text
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Reference
Reference returned when the message was sent.

```yaml
Type: MessageReference
Parameter Sets: Typed, Text
Aliases: None
Possible values:

Required: True
Position: 1
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Text
New text. Teams applies basic Markdown to it.

```yaml
Type: String
Parameter Sets: Text
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -TimeoutSeconds
HTTP request timeout in seconds.

```yaml
Type: Int32
Parameter Sets: Typed, Text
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
Parameter Sets: Typed, Text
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

- `MessageX.Teams.TeamsMessageRequest`

## OUTPUTS

- `MessageX.Teams.TeamsDeliveryResult`

## RELATED LINKS

- None
