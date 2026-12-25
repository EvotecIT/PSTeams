---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-DiscordSeparator
## SYNOPSIS
Creates a line or space between parts of a Discord layout.

## SYNTAX
### __AllParameterSets
```powershell
New-DiscordSeparator [-HideLine] [-Large] [<CommonParameters>]
```

## DESCRIPTION
Creates a line or space between parts of a Discord layout.

## EXAMPLES

### EXAMPLE 1
```powershell
New-DiscordSeparator -Large -HideLine
```


## PARAMETERS

### -HideLine
Hides the line and leaves only the space.

```yaml
Type: SwitchParameter
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Large
Uses a larger space.

```yaml
Type: SwitchParameter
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

- `MessageX.Discord.DiscordSeparator`

## RELATED LINKS

- None
