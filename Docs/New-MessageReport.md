---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-MessageReport
## SYNOPSIS
Creates a report card with counts, a table, and a link. The counts decide the severity.

## SYNTAX
### __AllParameterSets
```powershell
New-MessageReport [-Title] <string> [[-Text] <string>] [-Failed <Int32>] [-Warnings <Int32>] [-Passed <Int32>] [-Table <Object[]>] [-Source <string>] [-CreatedAt <DateTimeOffset>] [-ReportUrl <uri>] [-Facts <IDictionary>] [-Links <Object>] [-Mentions <MessageCardMention[]>] [-Files <Object[]>] [-Approval <MessageCardApproval>] [<CommonParameters>]
```

## DESCRIPTION
Creates a report card with counts, a table, and a link. The counts decide the severity.

## EXAMPLES

### EXAMPLE 1
```powershell
New-MessageReport 'Nightly backup' -Failed 1 -Passed 41 -Table ([pscustomobject] @{ Server = 'SQL01'; Status = 'Failed' }) -Source 'Backup check' -ReportUrl 'https://example.com/reports/42'
```


## PARAMETERS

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

### -CreatedAt
When the report was created.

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

### -Failed
Number of failed items. Any failure makes the report an error.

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

### -Passed
Number of items without problems.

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

### -ReportUrl
HTTPS page with the full report.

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

### -Source
Tool that created the report.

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

### -Table
Objects to show as a table, with up to 6 properties. Choose them with Select-Object.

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

### -Text
Short summary.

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
Report name.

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

### -Warnings
Number of items that need attention.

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

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `None`

## OUTPUTS

- `MessageX.Core.MessageCard`

## RELATED LINKS

- None
