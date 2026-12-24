---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# ConvertTo-MessageJson
## SYNOPSIS
Shows the exact JSON a card becomes for one provider, without sending it.

## SYNTAX
### __AllParameterSets
```powershell
ConvertTo-MessageJson [-Card] <MessageCard> [-Provider] <MessageProviderName> [<CommonParameters>]
```

## DESCRIPTION
Paste the Teams card content into the Adaptive Cards designer, or the Slack JSON into Block Kit Builder, to see it.

## EXAMPLES

### EXAMPLE 1
```powershell
New-MessageCard -Title 'Backup finished' -Severity Success | ConvertTo-MessageJson -Provider Slack
```


## PARAMETERS

### -Card
Card to render.

```yaml
Type: MessageCard
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: True (ByValue)
Accept wildcard characters: False
```

### -Provider
Provider whose format is shown.

```yaml
Type: MessageProviderName
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Teams, Slack, Discord

Required: True
Position: 1
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `MessageX.Core.MessageCard`

## OUTPUTS

- `System.String`

## RELATED LINKS

- None
