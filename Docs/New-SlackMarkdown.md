---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-SlackMarkdown
## SYNOPSIS
Creates a Slack block with standard Markdown, including headings, lists, tables, and code blocks.

## SYNTAX
### __AllParameterSets
```powershell
New-SlackMarkdown [-Text] <string[]> [<CommonParameters>]
```

## DESCRIPTION
Creates a Slack block with standard Markdown, including headings, lists, tables, and code blocks.

## EXAMPLES

### EXAMPLE 1
```powershell
New-SlackMessage 'Release 1.4' -Blocks (Get-Content .\CHANGELOG.md | New-SlackMarkdown)
```


## PARAMETERS

### -Text
Markdown. Several strings become several lines. One message can hold 12,000 characters.

```yaml
Type: String[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: True (ByValue)
Accept wildcard characters: False
```

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `System.String[]`

## OUTPUTS

- `MessageX.Slack.SlackMarkdownBlock`

## RELATED LINKS

- None
