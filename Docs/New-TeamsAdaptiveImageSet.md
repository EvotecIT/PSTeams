---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsAdaptiveImageSet
## SYNOPSIS
Shows several images as a gallery.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsAdaptiveImageSet [-Images] <scriptblock> [-ImageSize <TeamsImageSize>] [-Id <string>] [-Spacing <TeamsSpacing>] [-Separator] [-Height <TeamsElementHeight>] [-Hidden] [<CommonParameters>]
```

## DESCRIPTION
New-TeamsAdaptiveImageSet [-Images] <scriptblock> [-ImageSize <TeamsImageSize>] [<CommonParameters>]

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsAdaptiveImageSet -ImageSize Medium -Images { New-TeamsAdaptiveImage 'https://example.com/1.png'; New-TeamsAdaptiveImage 'https://example.com/2.png' }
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

### -Images
Commands that create the images.

```yaml
Type: ScriptBlock
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -ImageSize
Size of every image.

```yaml
Type: TeamsImageSize
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Auto, Stretch, Small, Medium, Large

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

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `None`

## OUTPUTS

- `MessageX.Teams.TeamsAdaptiveImageSet`

## RELATED LINKS

- None
