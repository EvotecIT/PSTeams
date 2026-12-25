---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-SlackChart
## SYNOPSIS
Turns PowerShell objects into a Slack chart. A message can hold two charts.

## SYNTAX
### __AllParameterSets
```powershell
New-SlackChart [-Title] <string> -InputObject <psobject[]> [-Kind <SlackChartKind>] [-Label <string>] [-Value <string[]>] [-XAxisTitle <string>] [-YAxisTitle <string>] [-BlockId <string>] [<CommonParameters>]
```

## DESCRIPTION
Turns PowerShell objects into a Slack chart. A message can hold two charts.

## EXAMPLES

### EXAMPLE 1
```powershell
New-SlackMessage 'Services' -Blocks (Get-Service | Group-Object Status | New-SlackChart 'Services' -Kind Pie)
```


### EXAMPLE 2
```powershell
$months | New-SlackChart 'Builds' -Kind Line -Label Month -Value Passed, Failed
```


## PARAMETERS

### -BlockId
Optional unique block identifier.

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

### -InputObject
Objects with a label and one or more numbers, or one dictionary of labels and numbers.

```yaml
Type: PSObject[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: named
Default value: None
Accept pipeline input: True (ByValue)
Accept wildcard characters: False
```

### -Kind
Shape of the chart.

```yaml
Type: SlackChartKind
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Bar, Line, Area, Pie

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Label
Property that names each category or slice, up to 20 characters. Name by default.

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

### -Title
Title, up to 50 characters.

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

### -Value
Properties with the numbers. Each one becomes a series. Count by default.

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

### -XAxisTitle
Title of the horizontal axis.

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

### -YAxisTitle
Title of the vertical axis.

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

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `System.Management.Automation.PSObject[]`

## OUTPUTS

- `MessageX.Slack.SlackChartBlock`

## RELATED LINKS

- None
