---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-SlackSelect
## SYNOPSIS
Creates a Slack select menu with fixed options, people, conversations, or channels.

## SYNTAX
### Options (Default)
```powershell
New-SlackSelect [-ActionId] <string> [-Options] <SlackOption[]> [-Placeholder <string>] [-Multiple] [-MaximumSelected <Int32>] [-InitialValues <string[]>] [-ConfirmDialog <SlackConfirmDialog>] [<CommonParameters>]
```

### Source
```powershell
New-SlackSelect [-ActionId] <string> -Source <SlackSelectSource> [-Placeholder <string>] [-Multiple] [-MaximumSelected <Int32>] [-InitialValues <string[]>] [-ConfirmDialog <SlackConfirmDialog>] [<CommonParameters>]
```

## DESCRIPTION
Creates a Slack select menu with fixed options, people, conversations, or channels.

## EXAMPLES

### EXAMPLE 1
```powershell
New-SlackSelect 'environment' -Options 'Test', 'Production' -Placeholder 'Choose an environment'
```


### EXAMPLE 2
```powershell
New-SlackSelect 'reviewers' -Source Users -Multiple -MaximumSelected 3
```


## PARAMETERS

### -ActionId
Application-defined action identifier.

```yaml
Type: String
Parameter Sets: Options, Source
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
Parameter Sets: Options, Source
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -InitialValues
Values already chosen: option values, or Slack user, conversation, or channel identifiers.

```yaml
Type: String[]
Parameter Sets: Options, Source
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -MaximumSelected
Most items people can choose. Requires -Multiple.

```yaml
Type: Int32
Parameter Sets: Options, Source
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Multiple
Lets people choose more than one item.

```yaml
Type: SwitchParameter
Parameter Sets: Options, Source
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Options
Up to 100 options, as text or New-SlackOption objects.

```yaml
Type: SlackOption[]
Parameter Sets: Options
Aliases: None
Possible values:

Required: True
Position: 1
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Placeholder
Text shown before a choice is made.

```yaml
Type: String
Parameter Sets: Options, Source
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Source
Lists people, conversations, or channels instead of options.

```yaml
Type: SlackSelectSource
Parameter Sets: Source
Aliases: None
Possible values: Users, Conversations, Channels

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

- `MessageX.Slack.SlackSelectElement`

## RELATED LINKS

- None
