---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsMessage
## SYNOPSIS
Creates a Teams Workflow message with an Adaptive Card.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsMessage [-AdaptiveCard] <TeamsAdaptiveCard> [-Summary <string>] [<CommonParameters>]
```

## DESCRIPTION
Creates a Teams Workflow message with an Adaptive Card.

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsMessage (New-TeamsAdaptiveCard { New-TeamsAdaptiveTextBlock 'Build failed' }) -Summary 'Build failed'
```


## PARAMETERS

### -AdaptiveCard
Card created by New-TeamsAdaptiveCard.

```yaml
Type: TeamsAdaptiveCard
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: True (ByValue)
Accept wildcard characters: False
```

### -Summary
Short text for notifications.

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

- `None`

## OUTPUTS

- `MessageX.Teams.TeamsMessageRequest`

## RELATED LINKS

- None
