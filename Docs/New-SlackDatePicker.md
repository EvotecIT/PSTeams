---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-SlackDatePicker
## SYNOPSIS
Creates a Slack picker for a date, a time, or both.

## SYNTAX
### __AllParameterSets
```powershell
New-SlackDatePicker [-ActionId] <string> [-Kind <SlackDatePickerKind>] [-InitialValue <DateTimeOffset>] [-Placeholder <string>] [-ConfirmDialog <SlackConfirmDialog>] [<CommonParameters>]
```

## DESCRIPTION
Creates a Slack picker for a date, a time, or both.

## EXAMPLES

### EXAMPLE 1
```powershell
New-SlackDatePicker 'maintenance' -InitialValue (Get-Date).AddDays(7)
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

### -InitialValue
Date or time already chosen.

```yaml
Type: DateTimeOffset
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Kind
What to ask for. A picker for both a date and a time cannot stand next to a section.

```yaml
Type: SlackDatePickerKind
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Date, Time, DateTime

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Placeholder
Text shown before a choice is made.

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

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `None`

## OUTPUTS

- `MessageX.Slack.SlackDatePickerElement`

## RELATED LINKS

- None
