---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-DiscordGallery
## SYNOPSIS
Creates a grid of pictures or videos for a Discord layout.

## SYNTAX
### __AllParameterSets
```powershell
New-DiscordGallery [-Items] <DiscordMediaItem[]> [<CommonParameters>]
```

## DESCRIPTION
Creates a grid of pictures or videos for a Discord layout.

## EXAMPLES

### EXAMPLE 1
```powershell
New-DiscordGallery 'https://example.com/cpu.png', @{ Url = 'https://example.com/disk.png'; Description = 'Disk usage' }
```


## PARAMETERS

### -Items
One to ten HTTPS or attachment:// addresses, or dictionaries with Url, Description, and Spoiler.

```yaml
Type: DiscordMediaItem[]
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

- `MessageX.Discord.DiscordMediaGallery`

## RELATED LINKS

- None
