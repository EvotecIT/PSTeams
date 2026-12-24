---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-DiscordAuthor
## SYNOPSIS
Creates Discord embed author metadata.

## SYNTAX
### __AllParameterSets
```powershell
New-DiscordAuthor [-Name] <string> [-Url <uri>] [-IconUrl <uri>] [<CommonParameters>]
```

## DESCRIPTION
Creates Discord embed author metadata.

## EXAMPLES

### EXAMPLE 1
```powershell
New-DiscordAuthor -Name 'Name'
```


## PARAMETERS

### -IconUrl
Optional author icon.

```yaml
Type: Uri
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Name
Author name.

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

### -Url
Optional author link.

```yaml
Type: Uri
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

- `MessageX.Discord.DiscordEmbedAuthor`

## RELATED LINKS

- None
