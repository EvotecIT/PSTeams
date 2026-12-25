---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsAdaptiveChart
## SYNOPSIS
Turns PowerShell objects into a chart in a Teams Adaptive Card.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsAdaptiveChart [[-Title] <string>] -InputObject <psobject[]> [-Kind <TeamsChartKind>] [-Label <string>] [-Value <string[]>] [-Color <TeamsChartColor[]>] [-ColorSet <TeamsChartColorSet>] [-XAxisTitle <string>] [-YAxisTitle <string>] [-ShowValues] [-Id <string>] [-Spacing <TeamsSpacing>] [-Separator] [-Height <TeamsElementHeight>] [-Hidden] [<CommonParameters>]
```

## DESCRIPTION
Turns PowerShell objects into a chart in a Teams Adaptive Card.

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsAdaptiveCard { Get-Service | Group-Object Status | New-TeamsAdaptiveChart 'Services' -Kind Donut }
```


### EXAMPLE 2
```powershell
$months | New-TeamsAdaptiveChart 'Builds' -Kind Line -Label Month -Value Passed, Failed
```


## PARAMETERS

### -Color
Colors of the series, or of the bars or slices when there is one series.

```yaml
Type: TeamsChartColor[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Good, Warning, Attention, Neutral, CategoricalRed, CategoricalPurple, CategoricalLavender, CategoricalBlue, CategoricalLightBlue, CategoricalTeal, CategoricalGreen, CategoricalLime, CategoricalMarigold

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -ColorSet
Palette for parts without their own color.

```yaml
Type: TeamsChartColorSet
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Categorical, Sequential, Diverging

Required: False
Position: named
Default value: None
Accept pipeline input: False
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
Shape of the chart. By default, vertical bars are used, grouped when there are several values.

```yaml
Type: TeamsChartKind
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: VerticalBar, HorizontalBar, Line, Pie, Donut, GroupedVerticalBar, StackedVerticalBar, StackedHorizontalBar

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Label
Property that names each bar, slice, or position. Name by default.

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

### -ShowValues
Shows the value on each vertical bar.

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

### -Title
Title above the chart.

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

- `MessageX.Teams.TeamsAdaptiveChart`

## RELATED LINKS

- None
