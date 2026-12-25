---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-DiscordContainer
## SYNOPSIS
Creates a framed box with a colored edge for a Discord layout.

## SYNTAX
### __AllParameterSets
```powershell
New-DiscordContainer [-Content] <scriptblock> [-Color <Int32>] [-Spoiler] [<CommonParameters>]
```

## DESCRIPTION
Creates a framed box with a colored edge for a Discord layout.

## EXAMPLES

### EXAMPLE 1
```powershell
New-DiscordMessage -Components (New-DiscordContainer -Color 0x2E8540 { '# Release 1.4'; New-DiscordSeparator; 'The deployment **finished**.' })
```


## PARAMETERS

### -Color
Color of the edge as a 24-bit RGB value.

```yaml
Type: Int32
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Content
Commands that create the content. Plain strings become text.

```yaml
Type: ScriptBlock
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Spoiler
Blurs the box until people select it.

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

- `MessageX.Discord.DiscordContainer`

## RELATED LINKS

- None
