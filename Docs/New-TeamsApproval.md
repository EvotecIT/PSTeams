---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsApproval
## SYNOPSIS
Creates a message with Approve and Reject buttons for a Teams bot.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsApproval [-Card] <MessageCard> [-RequestId] <string> [-CommentLabel <string>] [-ApproveText <string>] [-RejectText <string>] [<CommonParameters>]
```

## DESCRIPTION
PowerShell sends the message, but it cannot wait for the answer. The application that hosts the bot receives it,
for example with OnTeamsApproval from MessageX.Teams.Hosting.AspNetCore.

## EXAMPLES

### EXAMPLE 1
```powershell
$card = New-MessageCard -Title 'Deploy version 2.1?' -Text 'All tests passed.'; New-TeamsApproval $card -RequestId 'deploy-42' -CommentLabel 'Comment' | Send-TeamsMessage -Target $channel -Connection $bot
```


## PARAMETERS

### -ApproveText
Text of the Approve button.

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

### -Card
Description of the request, created by New-MessageCard.

```yaml
Type: MessageCard
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: True (ByValue)
Accept wildcard characters: False
```

### -CommentLabel
Adds a comment field with this label.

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

### -RejectText
Text of the Reject button.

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

### -RequestId
Your identifier of the request. The bot receives it with the answer.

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

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `MessageX.Core.MessageCard`

## OUTPUTS

- `MessageX.Teams.TeamsMessageRequest`

## RELATED LINKS

- None
