---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-SlackChoices
## SYNOPSIS
Creates Slack radio buttons, or checkboxes with -Multiple.

## SYNTAX
### __AllParameterSets
```powershell
New-SlackChoices [-ActionId] <string> [-Options] <SlackOption[]> [-Multiple] [-InitialValues <string[]>] [-ConfirmDialog <SlackConfirmDialog>] [<CommonParameters>]
```

## DESCRIPTION
Creates Slack radio buttons, or checkboxes with -Multiple.

## EXAMPLES

### EXAMPLE 1
```powershell
New-SlackChoices 'checks' 'Tests passed', 'Backup taken' -Multiple
```


## PARAMETERS

### -ActionId
Application-defined action identifier.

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

### -ConfirmDialog
Confirmation shown first, such as @{ Title = 'Restart?'; Text = 'Users are disconnected.' }.

```yaml
Type: SlackConfirmDialog
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -InitialValues
Values of the options that are already chosen.

```yaml
Type: String[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Multiple
Creates checkboxes, so people can choose several options.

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

### -Options
One to ten options, as text or New-SlackOption objects.

```yaml
Type: SlackOption[]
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

- `MessageX.Slack.SlackChoicesElement`

## RELATED LINKS

- None
