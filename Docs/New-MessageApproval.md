---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-MessageApproval
## SYNOPSIS
Creates Approve and Reject buttons with your own texts or a comment field, for any message card.

## SYNTAX
### __AllParameterSets
```powershell
New-MessageApproval [-RequestId] <string> [-CommentLabel <string>] [-ApproveText <string>] [-RejectText <string>] [<CommonParameters>]
```

## DESCRIPTION
Teams needs a bot. In Slack and Discord, the app or bot that sends the card must receive its interactions.
PowerShell sends the card, but it cannot wait for the answer. The application that hosts the bot receives it with
OnTeamsApproval, OnSlackApproval, or OnDiscordApproval from the hosting packages.

## EXAMPLES

### EXAMPLE 1
```powershell
New-MessageCard 'Deploy version 2.1?' 'All tests passed.' -Approval (New-MessageApproval 'deploy-42' -CommentLabel 'Comment') | Send-Message -To Releases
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

### -CommentLabel
Adds a comment field with this label in Teams and Slack. Discord messages cannot contain fields.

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
Your identifier of the request, with up to 80 characters. It comes back with the answer.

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

- `MessageX.Core.MessageCardApproval`

## RELATED LINKS

- None
