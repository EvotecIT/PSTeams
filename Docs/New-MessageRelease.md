---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-MessageRelease
## SYNOPSIS
Creates a card that announces a new product version.

## SYNTAX
### __AllParameterSets
```powershell
New-MessageRelease [-Product] <string> [-Version] <string> [[-Text] <string>] [-BreakingChanges <string[]>] [-Changes <string[]>] [-PublishedAt <DateTimeOffset>] [-ReleaseNotesUrl <uri>] [-DownloadUrl <uri>] [-Facts <IDictionary>] [-Links <Object>] [-Mentions <MessageCardMention[]>] [-Files <Object[]>] [-Approval <MessageCardApproval>] [<CommonParameters>]
```

## DESCRIPTION
Creates a card that announces a new product version.

## EXAMPLES

### EXAMPLE 1
```powershell
New-MessageRelease 'Contoso Agent' '2.1.0' -Changes 'Faster startup', 'New dashboard' -ReleaseNotesUrl 'https://example.com/releases/2.1.0'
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

### -BreakingChanges
Changes that need action from users. They are listed first.

```yaml
Type: String[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Changes
The most important changes.

```yaml
Type: String[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -DownloadUrl
HTTPS download page.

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

### -Product
Product name.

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

### -PublishedAt
When the version was published.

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

### -ReleaseNotesUrl
HTTPS page with the release notes.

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

### -Text
Short introduction.

```yaml
Type: String
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: 2
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Version
Released version.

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

- `None`

## OUTPUTS

- `MessageX.Core.MessageCard`

## RELATED LINKS

- None
