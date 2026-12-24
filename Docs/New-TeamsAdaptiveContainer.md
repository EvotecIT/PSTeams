---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsAdaptiveContainer
## SYNOPSIS
Groups elements and can give them a background.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsAdaptiveContainer [[-Items] <scriptblock>] [-Style <TeamsContainerStyle>] [-Bleed] [-MinimumHeight <Int32>] [-VerticalContentAlignment <TeamsVerticalAlignment>] [-BackgroundUrl <uri>] [-BackgroundFillMode <TeamsImageFillMode>] [-BackgroundHorizontalAlignment <TeamsHorizontalAlignment>] [-BackgroundVerticalAlignment <TeamsVerticalAlignment>] [-SelectAction <TeamsAdaptiveAction>] [-Id <string>] [-Spacing <TeamsSpacing>] [-Separator] [-Height <TeamsElementHeight>] [-Hidden] [<CommonParameters>]
```

## DESCRIPTION
New-TeamsAdaptiveContainer [[-Items] <scriptblock>] [-Spacing <TeamsSpacing>] [-Separator] [-HorizontalAlignment <string>] [-Height <TeamsElementHeight>] [-Style <TeamsContainerStyle>] [-MinimumHeight <Int32>] [-Bleed] [-VerticalContentAlignment <TeamsVerticalAlignment>] [-Id <string>] [-Hidden] [-BackgroundUrl <string>] [-BackgroundFillMode <TeamsImageFillMode>] [-BackgroundHorizontalAlignment <TeamsHorizontalAlignment>] [-BackgroundVerticalAlignment <TeamsVerticalAlignment>] [-SelectActionId <string>] [-SelectActionUrl <string>] [-SelectActionTitle <string>] [<CommonParameters>]

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsAdaptiveContainer -Style Warning -Bleed { New-TeamsAdaptiveTextBlock 'Disk is almost full' }
```


## PARAMETERS

### -BackgroundFillMode
How the background image fills the area.

```yaml
Type: TeamsImageFillMode
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Cover, RepeatHorizontally, RepeatVertically, Repeat

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -BackgroundHorizontalAlignment
Horizontal alignment of the background image.

```yaml
Type: TeamsHorizontalAlignment
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Left, Center, Right

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -BackgroundUrl
HTTPS address of a background image.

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

### -BackgroundVerticalAlignment
Vertical alignment of the background image.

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

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `None`

## OUTPUTS

- `MessageX.Teams.TeamsAdaptiveContainer`

## RELATED LINKS

- None
