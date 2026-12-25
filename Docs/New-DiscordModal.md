---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-DiscordModal
## SYNOPSIS
Creates a Discord modal for an immediate interaction response.

## SYNTAX
### __AllParameterSets
```powershell
New-DiscordModal [-CustomId] <string> [-Title] <string> [-Inputs] <DiscordTextInput[]> [<CommonParameters>]
```

## DESCRIPTION
Creates a Discord modal for an immediate interaction response.

## EXAMPLES

### EXAMPLE 1
```powershell
New-DiscordModal -CustomId 'approval' -Title 'Approval' -Inputs (New-DiscordTextInput -CustomId 'reason' -Label 'Reason')
```


## PARAMETERS

### -CustomId
Application-defined modal identifier.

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

### -Inputs
One to five text inputs, from top to bottom.

```yaml
Type: DiscordTextInput[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 2
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Title
User-visible modal title.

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

- `MessageX.Discord.DiscordModalRequest`

## RELATED LINKS

- None
