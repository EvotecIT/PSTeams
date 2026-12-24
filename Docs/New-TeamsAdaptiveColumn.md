---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsAdaptiveColumn
## SYNOPSIS
Creates one column of a column set.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsAdaptiveColumn [[-Items] <scriptblock>] [-Width <string>] [-Style <TeamsContainerStyle>] [-Bleed] [-MinimumHeight <Int32>] [-VerticalContentAlignment <TeamsVerticalAlignment>] [-SelectAction <TeamsAdaptiveAction>] [-Id <string>] [-Spacing <TeamsSpacing>] [-Separator] [-Height <TeamsElementHeight>] [-Hidden] [<CommonParameters>]
```

## DESCRIPTION
New-TeamsAdaptiveColumn [[-Items] <scriptblock>] [-Width <string>] [-WidthInWeight <int>] [-WidthInPixels <int>] [-Height <TeamsElementHeight>] [-MinimumHeight <Int32>] [-HorizontalAlignment <string>] [-VerticalContentAlignment <TeamsVerticalAlignment>] [-Spacing <TeamsSpacing>] [-Style <TeamsContainerStyle>] [-Hidden] [-Separator] [-SelectActionId <string>] [-SelectActionUrl <string>] [-SelectActionTitle <string>] [<CommonParameters>]

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsAdaptiveColumn -Width Auto { New-TeamsAdaptiveImage 'https://example.com/icon.png' -Size Small }
```


## PARAMETERS

### -Bleed
Extends the background to the edge of the parent.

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

### -Items
Commands that create the content.

```yaml
Type: ScriptBlock
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -MinimumHeight
Minimum height in pixels.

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

### -SelectAction
Action that runs when the area is selected.

```yaml
Type: TeamsAdaptiveAction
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

### -Style
Background style.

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

### -VerticalContentAlignment
Vertical alignment of the content.

```yaml
Type: TeamsVerticalAlignment
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Top, Center, Bottom

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Width
Auto, Stretch, a relative weight such as 2, or pixels such as 50px.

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

- `None`

## OUTPUTS

- `MessageX.Teams.TeamsAdaptiveColumn`

## RELATED LINKS

- None
