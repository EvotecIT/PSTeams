---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-MessageMention
## SYNOPSIS
Creates a mention that notifies a person or group in Teams, Slack, and Discord.

## SYNTAX
### User (Default)
```powershell
New-MessageMention [-Name] <string> [-TeamsUserId <string>] [-SlackId <string>] [-DiscordUserId <string>] [<CommonParameters>]
```

### Role
```powershell
New-MessageMention [-Name] <string> -DiscordRoleId <string> [-TeamsUserId <string>] [-SlackId <string>] [<CommonParameters>]
```

## DESCRIPTION
Set an identifier for each provider you use. A provider without one shows the name and notifies nobody.

## EXAMPLES

### EXAMPLE 1
```powershell
$anna = New-MessageMention 'Anna Nowak' -TeamsUserId 'anna@example.com' -SlackId 'U012AB3CD' -DiscordUserId '123456789012345678'; New-MessageCard -Title 'Disk is full' -Severity Critical -Mentions $anna
```


## PARAMETERS

### -DiscordRoleId
Discord role identifier.

```yaml
Type: String
Parameter Sets: Role
Aliases: None
Possible values:

Required: True
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -DiscordUserId
Discord user identifier.

```yaml
Type: String
Parameter Sets: User
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Name
Display name, without an at sign.

```yaml
Type: String
Parameter Sets: User, Role
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -SlackId
Slack user identifier (U...) or user group identifier (S...).

```yaml
Type: String
Parameter Sets: User, Role
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -TeamsUserId
Teams user principal name or Microsoft Entra object identifier.

```yaml
Type: String
Parameter Sets: User, Role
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

- `MessageX.Core.MessageCardMention`

## RELATED LINKS

- None
