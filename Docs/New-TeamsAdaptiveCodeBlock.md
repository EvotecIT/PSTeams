---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsAdaptiveCodeBlock
## SYNOPSIS
Creates a highlighted code block for a Teams Adaptive Card. Teams shows it on the desktop and in the browser, but not on phones.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsAdaptiveCodeBlock [-Code] <string[]> [-Language <TeamsCodeLanguage>] [-StartLine <int>] [-Id <string>] [-Spacing <TeamsSpacing>] [-Separator] [-Height <TeamsElementHeight>] [-Hidden] [<CommonParameters>]
```

## DESCRIPTION
Creates a highlighted code block for a Teams Adaptive Card. Teams shows it on the desktop and in the browser, but not on phones.

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsAdaptiveCard { Get-Content build.log -Tail 10 | New-TeamsAdaptiveCodeBlock }
```


### EXAMPLE 2
```powershell
New-TeamsAdaptiveCodeBlock 'Restart-Service Spooler' -Language PowerShell -StartLine 12
```


## PARAMETERS

### -Code
Code. Several strings become several lines.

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

### -Height
Height behavior.

```yaml
Type: TeamsElementHeight
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Auto, Stretch

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Hidden
Hides the element until an action shows it.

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

### -Id
Identifier used to show or hide the element.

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

### -Language
Language used for highlighting.

```yaml
Type: TeamsCodeLanguage
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: PlainText, Bash, C, Cpp, CSharp, Css, Dos, Go, Graphql, Html, Java, JavaScript, Json, ObjectiveC, Perl, Php, PowerShell, Python, Sql, TypeScript, VbNet, Verilog, Vhdl, Xml

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Separator
Draws a line above the element.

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

### -Spacing
Space above the element.

```yaml
Type: TeamsSpacing
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Default, None, Small, Medium, Large, ExtraLarge, Padding

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -StartLine
Number of the first line.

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

- `System.String[]`

## OUTPUTS

- `MessageX.Teams.TeamsAdaptiveCodeBlock`

## RELATED LINKS

- None
