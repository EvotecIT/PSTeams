---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# Send-Message
## SYNOPSIS
Sends one message to any mix of Teams, Slack, and Discord destinations.

## SYNTAX
### Simple (Default)
```powershell
Send-Message [[-Title] <string>] [[-Text] <string>] -To <Object[]> [-Severity <MessageSeverity>] [-Facts <IDictionary>] [-Links <Object>] [-Mentions <MessageCardMention[]>] [-Table <Object[]>] [-Files <Object[]>] [-ImageUrl <uri>] [-ImageDescription <string>] [-Footer <string>] [-Timestamp <DateTimeOffset>] [-PassThru] [-WhatIf] [-Confirm] [<CommonParameters>]
```

### Card
```powershell
Send-Message -To <Object[]> -Card <MessageCard> [-PassThru] [-WhatIf] [-Confirm] [<CommonParameters>]
```

## DESCRIPTION
A failed destination writes an error and does not stop delivery to the others.
Keep the PassThru results to reply to, update, or remove the message later.

## EXAMPLES

### EXAMPLE 1
```powershell
Send-Message -To Ops, DevSlack -Title 'Build 42 failed' -Severity Error -Facts @{ Branch = 'main' } -Links 'https://example.com/build/42'
```


### EXAMPLE 2
```powershell
New-MessageCard -Title 'Backup finished' -Severity Success | Send-Message -To Ops
```


## PARAMETERS

### -Card
Card created by New-MessageCard, New-MessageAlert, New-MessageReport, or New-MessageRelease.

```yaml
Type: MessageCard
Parameter Sets: Card
Aliases: None
Possible values:

Required: True
Position: named
Default value: None
Accept pipeline input: True (ByValue)
Accept wildcard characters: False
```

### -Facts
Labels and values. Use an [ordered] dictionary to control the order.

```yaml
Type: IDictionary
Parameter Sets: Simple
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
Parameter Sets: Simple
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
Parameter Sets: Simple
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
Parameter Sets: Simple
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
Parameter Sets: Simple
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
Parameter Sets: Simple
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
Parameter Sets: Simple
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -PassThru
Returns one result per destination.

```yaml
Type: SwitchParameter
Parameter Sets: Simple, Card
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
Parameter Sets: Simple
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
Parameter Sets: Simple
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
Parameter Sets: Simple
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
Parameter Sets: Simple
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
Parameter Sets: Simple
Aliases: None
Possible values:

Required: False
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -To
Registered destination names, or destinations returned by Get-MessageDestination.

```yaml
Type: Object[]
Parameter Sets: Simple, Card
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

- `MessageX.Core.MessageCard`

## OUTPUTS

- `MessageX.Core.MessageDestinationResult`

## RELATED LINKS

- None
