---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsAdaptiveMention
## SYNOPSIS
Mentions a person in the card text.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsAdaptiveMention [-Text] <string> [-UserId] <string> [[-Name] <string>] [<CommonParameters>]
```

## DESCRIPTION
New-TeamsAdaptiveMention [-Text] <string> [-UserPrincipalName] <string> [[-Name] <string>] [<CommonParameters>]

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsAdaptiveCard -Body { New-TeamsAdaptiveTextBlock 'Please check, <at>Anna</at>' } -Mentions (New-TeamsAdaptiveMention 'Anna' 'anna@example.com')
```


## PARAMETERS

### -Name
Display name. The text is used when it is not set.

```yaml
Type: String
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: 2
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Text
Name used between the at tags in the card text.

```yaml
Type: String
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -UserId
User principal name or Microsoft Entra object identifier.

```yaml
Type: String
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 1
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `None`

## OUTPUTS

- `MessageX.Teams.TeamsAdaptiveMention`

## RELATED LINKS

- None
