---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-DiscordPoll
## SYNOPSIS
Creates a poll for a Discord message.

## SYNTAX
### __AllParameterSets
```powershell
New-DiscordPoll [-Question] <string> [-Answers] <DiscordPollAnswer[]> [-Hours <int>] [-Multiple] [<CommonParameters>]
```

## DESCRIPTION
Creates a poll for a Discord message.

## EXAMPLES

### EXAMPLE 1
```powershell
New-DiscordMessage -Poll (New-DiscordPoll 'When should we deploy?' 'Today', 'Tomorrow')
```


### EXAMPLE 2
```powershell
New-DiscordPoll 'Which days work?' @{ Text = 'Monday'; Emoji = '☕' }, 'Friday' -Multiple -Hours 168
```


## PARAMETERS

### -Answers
One to ten answers of up to 55 characters, as text or dictionaries with Text and Emoji.

```yaml
Type: DiscordPollAnswer[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 1
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Hours
Hours until the poll closes, up to 768, which is 32 days.

```yaml
Type: Int32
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
Lets people choose more than one answer.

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

### -Question
Question, up to 300 characters.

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

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `None`

## OUTPUTS

- `MessageX.Discord.DiscordPoll`

## RELATED LINKS

- None
