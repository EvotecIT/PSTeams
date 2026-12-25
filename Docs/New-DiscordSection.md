---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-DiscordSection
## SYNOPSIS
Creates text with a picture or a button next to it, for a Discord layout.

## SYNTAX
### Button (Default)
```powershell
New-DiscordSection [-Texts] <string[]> -Button <DiscordButton> [<CommonParameters>]
```

### Thumbnail
```powershell
New-DiscordSection [-Texts] <string[]> -Thumbnail <DiscordMediaItem> [<CommonParameters>]
```

## DESCRIPTION
Creates text with a picture or a button next to it, for a Discord layout.

## EXAMPLES

### EXAMPLE 1
```powershell
New-DiscordSection 'Build **42** failed.' -Button (New-DiscordButton 'Open build' -Url 'https://example.com/build/42')
```


## PARAMETERS

### -Button
Button on the right.

```yaml
Type: DiscordButton
Parameter Sets: Button
Aliases: None
Possible values:

Required: True
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Texts
One to three texts in Discord Markdown.

```yaml
Type: String[]
Parameter Sets: Button, Thumbnail
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Thumbnail
Address of the picture on the right, or a dictionary with Url and Description.

```yaml
Type: DiscordMediaItem
Parameter Sets: Thumbnail
Aliases: None
Possible values:

Required: True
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

- `MessageX.Discord.DiscordSection`

## RELATED LINKS

- None
