---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-MessageCard
## SYNOPSIS
Creates a card that looks right in Teams, Slack, and Discord.

## SYNTAX
### __AllParameterSets
```powershell
New-MessageCard [[-Title] <string>] [[-Text] <string>] [-Severity <MessageSeverity>] [-Table <Object[]>] [-ImageUrl <uri>] [-ImageDescription <string>] [-Footer <string>] [-Timestamp <DateTimeOffset>] [-Facts <IDictionary>] [-Links <Object>] [-Mentions <MessageCardMention[]>] [-Files <Object[]>] [-Approval <MessageCardApproval>] [<CommonParameters>]
```

## DESCRIPTION
Creates a card that looks right in Teams, Slack, and Discord.

## EXAMPLES

### EXAMPLE 1
```powershell
New-MessageCard -Title 'Build 42 failed' -Severity Error -Facts ([ordered] @{ Branch = 'main'; Stage = 'Test' }) -Links ([ordered] @{ 'Open build' = 'https://example.com/build/42'; Logs = 'https://example.com/build/42/logs' })
```


### EXAMPLE 2
```powershell
$services = Get-Service | Where-Object Status -eq 'Stopped' | Select-Object Name, Status; $services | Export-Csv ./services.csv; New-MessageCard -Title 'Stopped services' -Severity Warning -Table $services -Files ./services.csv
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

### -Footer
Small print, such as the script or server name.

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

### -ImageDescription
Image description for screen readers.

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

### -ImageUrl
HTTPS image shown below the content.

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

### -Severity
Severity that sets the accent color and title symbol.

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
Main text. It is shown literally, without Markdown.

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

### -Timestamp
Event time, shown in the reader's time zone.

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

### -Title
Card title.

```yaml
Type: String
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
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
