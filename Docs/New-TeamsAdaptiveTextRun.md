---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsAdaptiveTextRun
## SYNOPSIS
Creates one formatted part of a rich text block.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsAdaptiveTextRun [-Text] <string> [-Size <TeamsTextSize>] [-Weight <TeamsTextWeight>] [-Color <TeamsTextColor>] [-FontType <TeamsFontType>] [-Subtle] [-Italic] [-StrikeThrough] [-Highlight] [-Underline] [<CommonParameters>]
```

## DESCRIPTION
New-TeamsAdaptiveTextRun [-Text] <string> [-Color <TeamsTextColor>] [-Subtle <Boolean>] [-Size <TeamsTextSize>] [-Weight <TeamsTextWeight>] [-Highlight <Boolean>] [-Italic <Boolean>] [-StrikeThrough <Boolean>] [-FontType <TeamsFontType>] [<CommonParameters>]

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsAdaptiveTextRun 'failed' -Weight Bolder -Color Attention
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

### -Highlight
Highlighted text.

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

### -Italic
Italic text.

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

### -StrikeThrough
Struck-through text.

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

### -Underline
Underlined text.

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

- `MessageX.Teams.TeamsAdaptiveTextRun`

## RELATED LINKS

- None
