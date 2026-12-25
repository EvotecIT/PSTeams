---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-DiscordText
## SYNOPSIS
Creates Markdown text for a Discord layout.

## SYNTAX
### __AllParameterSets
```powershell
New-DiscordText [-Content] <string[]> [<CommonParameters>]
```

## DESCRIPTION
Creates Markdown text for a Discord layout.

## EXAMPLES

### EXAMPLE 1
```powershell
New-DiscordText '# Release 1.4', 'The deployment **finished**.'
```


## PARAMETERS

### -Content
Discord Markdown. Several strings become several lines.

```yaml
Type: String[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `None`

## OUTPUTS

- `MessageX.Discord.DiscordTextDisplay`

## RELATED LINKS

- None
