---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-MessageAlert
## SYNOPSIS
Creates an alert card, or its recovery message, with a consistent layout.

## SYNTAX
### __AllParameterSets
```powershell
New-MessageAlert [-Title] <string> [[-Text] <string>] [-Severity <MessageSeverity>] [-Affected <string>] [-Source <string>] [-StartedAt <DateTimeOffset>] [-ResolvedAt <DateTimeOffset>] [-DetailsUrl <uri>] [-RunbookUrl <uri>] [-Facts <IDictionary>] [-Links <Object>] [-Mentions <MessageCardMention[]>] [-Files <Object[]>] [-Approval <MessageCardApproval>] [<CommonParameters>]
```

## DESCRIPTION
The result is a normal card for Send-Message, Send-MessageReply, Update-Message, and ConvertTo-MessageJson.

## EXAMPLES

### EXAMPLE 1
```powershell
New-MessageAlert 'Disk is almost full' -Severity Critical -Affected 'SQL01' -Source 'Disk check' -StartedAt (Get-Date) -RunbookUrl 'https://example.com/runbooks/disk'
```


### EXAMPLE 2
```powershell
New-MessageAlert 'Disk has free space again' -Affected 'SQL01' -StartedAt (Get-Date).AddMinutes(-42) -ResolvedAt (Get-Date)
```


## PARAMETERS

### -Affected
Server, service, or product with the problem.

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

### -Approval
Adds Approve and Reject buttons. Use your identifier of the request, or New-MessageApproval for more options.

```yaml
Type: MessageCardApproval
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -DetailsUrl
HTTPS page with more information.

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

### -Facts
Labels and values. Use an [ordered] dictionary to control the order.

```yaml
Type: IDictionary
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Files
File paths to send with the card. Discord and Slack bots deliver files. Webhooks for Teams and Slack only name them.

```yaml
Type: Object[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Links
One HTTPS URL, or a dictionary of button titles and HTTPS URLs.

```yaml
Type: Object
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Mentions
People and groups to notify, created with New-MessageMention.

```yaml
Type: MessageCardMention[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -ResolvedAt
When the problem ended. It turns the card into a recovery message.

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

### -RunbookUrl
HTTPS page with instructions.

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

### -Severity
How serious the problem is. The default is Error.

```yaml
Type: MessageSeverity
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: None, Information, Success, Warning, Error, Critical, Resolved

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Source
Tool or check that raised the alert.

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

### -StartedAt
When the problem started.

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

### -Text
Details and what to do next.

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

### -Title
What happened, in a few words.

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

- `MessageX.Core.MessageCard`

## RELATED LINKS

- None
