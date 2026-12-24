---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsAdaptiveTextBlock
## SYNOPSIS
Creates a paragraph of text. Teams applies basic Markdown to it.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsAdaptiveTextBlock [-Text] <string> [-Size <TeamsTextSize>] [-Weight <TeamsTextWeight>] [-Color <TeamsTextColor>] [-FontType <TeamsFontType>] [-Subtle] [-HorizontalAlignment <TeamsHorizontalAlignment>] [-MaximumLines <Int32>] [-NoWrap] [-Id <string>] [-Spacing <TeamsSpacing>] [-Separator] [-Height <TeamsElementHeight>] [-Hidden] [<CommonParameters>]
```

## DESCRIPTION
New-TeamsAdaptiveTextBlock [-Text] <string> [-NoWrap] [-Size <TeamsTextSize>] [-Weight <TeamsTextWeight>] [-Color <TeamsTextColor>] [<CommonParameters>]

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsAdaptiveTextBlock 'Build failed' -Size Large -Weight Bolder -Color Attention
```


## PARAMETERS

### -Color
Text color.

```yaml
Type: TeamsTextColor
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Default, Dark, Light, Accent, Good, Warning, Attention

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -FontType
Font family.

```yaml
Type: TeamsFontType
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Default, Monospace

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

### -HorizontalAlignment
Horizontal alignment.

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

### -MaximumLines
Maximum number of lines.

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

### -NoWrap
Cuts long text instead of wrapping it.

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

### -Size
Text size.

```yaml
Type: TeamsTextSize
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Default, Small, Medium, Large, ExtraLarge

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

### -Subtle
Makes the text less prominent.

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

### -Text
Text to show.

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

### -Weight
Text weight.

```yaml
Type: TeamsTextWeight
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Default, Lighter, Bolder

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

- `MessageX.Teams.TeamsAdaptiveTextBlock`

## RELATED LINKS

- None
