---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-DiscordFileDisplay
## SYNOPSIS
Shows a file of the message in a Discord layout. Files in a layout need a bot.

## SYNTAX
### __AllParameterSets
```powershell
New-DiscordFileDisplay [-FileName] <string> [-Spoiler] [<CommonParameters>]
```

## DESCRIPTION
Shows a file of the message in a Discord layout. Files in a layout need a bot.

## EXAMPLES

### EXAMPLE 1
```powershell
New-DiscordMessage -Attachments (New-DiscordAttachment .\build.log) -Components (New-DiscordFileDisplay 'build.log')
```


## PARAMETERS

### -FileName
Name of an attached file.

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

### -Spoiler
Blurs the file until people select it.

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

- `MessageX.Discord.DiscordFileDisplay`

## RELATED LINKS

- None
