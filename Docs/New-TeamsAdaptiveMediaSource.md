---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsAdaptiveMediaSource
## SYNOPSIS
Creates an audio or video source for a media element.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsAdaptiveMediaSource [-MimeType] <string> [-Url] <uri> [<CommonParameters>]
```

## DESCRIPTION
New-TeamsAdaptiveMediaSource [-Type] <string> [-Url] <string> [<CommonParameters>]

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsAdaptiveMediaSource 'video/mp4' 'https://example.com/demo.mp4'
```


## PARAMETERS

### -MimeType
Media type, such as video/mp4.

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
HTTPS address of the file.

```yaml
Type: Uri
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

- `MessageX.Teams.TeamsAdaptiveMediaSource`

## RELATED LINKS

- None
