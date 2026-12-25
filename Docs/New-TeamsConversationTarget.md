---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsConversationTarget
## SYNOPSIS
Creates a target for a channel, chat, or person that a Teams bot can reach.

## SYNTAX
### Channel (Default)
```powershell
New-TeamsConversationTarget [-Channel] <string> [-DisplayName <string>] [<CommonParameters>]
```

### Chat
```powershell
New-TeamsConversationTarget -ChatId <string> [-DisplayName <string>] [<CommonParameters>]
```

### User
```powershell
New-TeamsConversationTarget -UserId <string> [-DisplayName <string>] [<CommonParameters>]
```

## DESCRIPTION
Creates a target for a channel, chat, or person that a Teams bot can reach.

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsConversationTarget 'https://teams.microsoft.com/l/channel/19%3Aabc%40thread.tacv2/Releases' -DisplayName 'Releases'
```


### EXAMPLE 2
```powershell
New-TeamsConversationTarget -UserId '00000000-0000-0000-0000-000000000000' -DisplayName 'Anna Nowak'
```


## PARAMETERS

### -Channel
Channel identifier, or the link to the channel.

```yaml
Type: String
Parameter Sets: Channel
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -ChatId
Conversation identifier that the bot received from Teams.

```yaml
Type: String
Parameter Sets: Chat
Aliases: None
Possible values:

Required: True
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -DisplayName
Name shown in results and errors.

```yaml
Type: String
Parameter Sets: Channel, Chat, User
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -UserId
Microsoft Entra object identifier of the person. Email addresses do not work.

```yaml
Type: String
Parameter Sets: User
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

- `MessageX.Teams.TeamsMessageTarget`

## RELATED LINKS

- None
