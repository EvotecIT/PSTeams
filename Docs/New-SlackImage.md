---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-SlackImage
## SYNOPSIS
Creates a Slack Block Kit image.

## SYNTAX
### __AllParameterSets
```powershell
New-SlackImage [-Url] <uri> [-AltText] <string> [-BlockId <string>] [<CommonParameters>]
```

## DESCRIPTION
Creates a Slack Block Kit image.

## EXAMPLES

### EXAMPLE 1
```powershell
New-SlackImage 'https://example.com/chart.png' -AltText 'Failures per day'
```


## PARAMETERS

### -AltText
Description for screen readers.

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

### -BlockId
Optional unique block identifier.

```yaml
Type: String
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Url
HTTPS address of the image.

```yaml
Type: Uri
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

- `MessageX.Slack.SlackImageBlock`

## RELATED LINKS

- None
