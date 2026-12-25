---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-MessageDigest
## SYNOPSIS
Creates one card from many events. The most serious items are listed first and decide the severity.

## SYNTAX
### __AllParameterSets
```powershell
New-MessageDigest [-Title] <string> [[-Text] <string>] [-Items <Object[]>] [-Period <string>] [-Source <string>] [-CreatedAt <DateTimeOffset>] [-DetailsUrl <uri>] [-Facts <IDictionary>] [-Links <Object>] [-Mentions <MessageCardMention[]>] [-Files <Object[]>] [-Approval <MessageCardApproval>] [<CommonParameters>]
```

## DESCRIPTION
Creates one card from many events. The most serious items are listed first and decide the severity.

## EXAMPLES

### EXAMPLE 1
```powershell
$alerts | New-MessageDigest 'Daily checks' -Period 'Last 24 hours' -Source 'Monitoring' | Send-Message -To Ops
```


### EXAMPLE 2
```powershell
Get-Service | Where-Object Status -eq 'Stopped' | Select-Object @{ n = 'Title'; e = 'DisplayName' }, @{ n = 'Severity'; e = { 'Warning' } }, @{ n = 'Details'; e = 'Name' } | New-MessageDigest 'Stopped services'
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
When the digest was created.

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

### -DetailsUrl
HTTPS page with all items.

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

### -Items
Cards, such as the output of New-MessageAlert, texts, or objects with a Title and optionally Severity and Details.

```yaml
Type: Object[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: True (ByValue)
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

### -Period
Time that the digest covers, such as 'Last 24 hours'.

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

### -Source
Tool that created the digest.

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

### -Text
Short introduction. An empty digest says that there is nothing to report.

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
Digest name.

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

- `System.Object[]`

## OUTPUTS

- `MessageX.Core.MessageCard`

## RELATED LINKS

- None
