---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# Remove-Message
## SYNOPSIS
Deletes messages that were sent with Send-Message.

## SYNTAX
### __AllParameterSets
```powershell
Remove-Message [-Message] <MessageDestinationResult[]> [-PassThru] [-WhatIf] [-Confirm] [<CommonParameters>]
```

## DESCRIPTION
Teams and Slack bots and Discord destinations support this. Teams Workflow and Slack webhooks can only send new messages.

## EXAMPLES

### EXAMPLE 1
```powershell
$sent = Send-Message -To Releases -Title 'Test' -PassThru; $sent | Remove-Message
```


## PARAMETERS

### -Message
Results returned by Send-Message -PassThru.

```yaml
Type: MessageDestinationResult[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: True (ByValue)
Accept wildcard characters: False
```

### -PassThru
Returns one result per message.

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

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `MessageX.Core.MessageDestinationResult[]`

## OUTPUTS

- `MessageX.Core.MessageDestinationResult`

## RELATED LINKS

- None
