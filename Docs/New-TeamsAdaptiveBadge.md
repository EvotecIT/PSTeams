---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsAdaptiveBadge
## SYNOPSIS
Creates a short colored label for a Teams Adaptive Card.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsAdaptiveBadge [[-Text] <string>] [-Icon <string>] [-Style <TeamsBadgeStyle>] [-Size <TeamsBadgeSize>] [-Shape <TeamsBadgeShape>] [-Tint] [-Tooltip <string>] [-Id <string>] [-Spacing <TeamsSpacing>] [-Separator] [-Height <TeamsElementHeight>] [-Hidden] [<CommonParameters>]
```

## DESCRIPTION
Creates a short colored label for a Teams Adaptive Card.

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsAdaptiveBadge 'Passed' -Style Good -Icon Checkmark
```


## PARAMETERS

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

### -Icon
Name of a Fluent icon, such as Checkmark or 'Calendar,filled'.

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

### -Shape
Shape.

```yaml
Type: TeamsBadgeShape
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Square, Rounded, Circular

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Size
Size.

```yaml
Type: TeamsBadgeSize
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Medium, Large, ExtraLarge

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
Color.

```yaml
Type: TeamsBadgeStyle
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Default, Subtle, Informative, Accent, Good, Warning, Attention

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Text
Text. Required when there is no icon.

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

### -Tint
Uses a light tint instead of a filled background.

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

### -Tooltip
Text shown when the pointer rests on the badge.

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

- `MessageX.Teams.TeamsAdaptiveBadge`

## RELATED LINKS

- None
