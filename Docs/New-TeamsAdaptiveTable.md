---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsAdaptiveTable
## SYNOPSIS
Turns PowerShell objects into a Teams Adaptive Card table.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsAdaptiveTable [[-Property] <string[]>] -InputObject <psobject[]> [-ColumnWidth <int[]>] [-GridStyle <TeamsContainerStyle>] [-HideGridLines] [-Id <string>] [-Spacing <TeamsSpacing>] [-Separator] [-Height <TeamsElementHeight>] [-Hidden] [<CommonParameters>]
```

## DESCRIPTION
Turns PowerShell objects into a Teams Adaptive Card table.

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsAdaptiveCard -FullWidth { Get-Service | Where-Object Status -eq Stopped | Select-Object -First 10 | New-TeamsAdaptiveTable -Property Name, Status }
```


## PARAMETERS

### -ColumnWidth
Relative column widths, such as 3, 1.

```yaml
Type: Int32[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -GridStyle
Color of the grid lines.

```yaml
Type: TeamsContainerStyle
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Default, Emphasis, Accent, Good, Warning, Attention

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

### -HideGridLines
Hides the grid lines.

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
Objects to show, one per row.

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

### -Property
Properties to show as columns. By default, all properties of the first object are used.

```yaml
Type: String[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: 0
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

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `System.Management.Automation.PSObject[]`

## OUTPUTS

- `MessageX.Teams.TeamsAdaptiveTable`

## RELATED LINKS

- None
