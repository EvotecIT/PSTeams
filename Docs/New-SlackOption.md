---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-SlackOption
## SYNOPSIS
Creates an option for a Slack menu, checkbox list, or radio button list. Plain strings also work as options.

## SYNTAX
### __AllParameterSets
```powershell
New-SlackOption [-Text] <string> [[-Value] <string>] [-Description <string>] [-Url <uri>] [<CommonParameters>]
```

## DESCRIPTION
Creates an option for a Slack menu, checkbox list, or radio button list. Plain strings also work as options.

## EXAMPLES

### EXAMPLE 1
```powershell
New-SlackOption 'Production' 'prod' -Description 'Needs approval'
```


## PARAMETERS

### -Description
Optional second line, up to 75 characters.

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

### -Text
Visible text, up to 75 characters.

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
HTTPS address to open. Only overflow menus support it.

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

### -Value
Value sent to the application. The text by default.

```yaml
Type: String
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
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

- `MessageX.Slack.SlackOption`

## RELATED LINKS

- None
