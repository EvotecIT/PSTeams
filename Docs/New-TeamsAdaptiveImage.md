---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsAdaptiveImage
## SYNOPSIS
Creates an image from the web or from a small local file.

## SYNTAX
### Url (Default)
```powershell
New-TeamsAdaptiveImage [-Url] <uri> [-AltText <string>] [-Size <TeamsImageSize>] [-Style <TeamsImageStyle>] [-HorizontalAlignment <TeamsHorizontalAlignment>] [-Width <Int32>] [-PixelHeight <Int32>] [-BackgroundColor <string>] [-SelectAction <TeamsAdaptiveAction>] [-Id <string>] [-Spacing <TeamsSpacing>] [-Separator] [-Height <TeamsElementHeight>] [-Hidden] [<CommonParameters>]
```

### Path
```powershell
New-TeamsAdaptiveImage -Path <string> [-AltText <string>] [-Size <TeamsImageSize>] [-Style <TeamsImageStyle>] [-HorizontalAlignment <TeamsHorizontalAlignment>] [-Width <Int32>] [-PixelHeight <Int32>] [-BackgroundColor <string>] [-SelectAction <TeamsAdaptiveAction>] [-Id <string>] [-Spacing <TeamsSpacing>] [-Separator] [-Height <TeamsElementHeight>] [-Hidden] [<CommonParameters>]
```

## DESCRIPTION
New-TeamsAdaptiveImage [-Url] <string> [-AltText <string>] [-Size <TeamsImageSize>] [<CommonParameters>]

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsAdaptiveImage 'https://example.com/logo.png' -Size Medium -AltText 'Logo'
```


### EXAMPLE 2
```powershell
New-TeamsAdaptiveImage -Path './chart.png' -AltText 'Chart'
```


## PARAMETERS

### -AltText
Description for screen readers.

```yaml
Type: String
Parameter Sets: Url, Path
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -BackgroundColor
Background for a transparent image, such as #FF0000.

```yaml
Type: String
Parameter Sets: Url, Path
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
Parameter Sets: Url, Path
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
Parameter Sets: Url, Path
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
Parameter Sets: Url, Path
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
Parameter Sets: Url, Path
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Path
PNG or JPEG file to embed. A Teams message is limited to about 28 KB.

```yaml
Type: String
Parameter Sets: Path
Aliases: None
Possible values:

Required: True
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -PixelHeight
Exact height in pixels.

```yaml
Type: Int32
Parameter Sets: Url, Path
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -SelectAction
Action that runs when the image is selected.

```yaml
Type: TeamsAdaptiveAction
Parameter Sets: Url, Path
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
Parameter Sets: Url, Path
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Size
Image size.

```yaml
Type: TeamsImageSize
Parameter Sets: Url, Path
Aliases: None
Possible values: Auto, Stretch, Small, Medium, Large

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
Parameter Sets: Url, Path
Aliases: None
Possible values: Default, None, Small, Medium, Large, ExtraLarge, Padding

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Style
Image shape.

```yaml
Type: TeamsImageStyle
Parameter Sets: Url, Path
Aliases: None
Possible values: Default, Person

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Url
HTTPS address of the image.

```yaml
Type: Uri
Parameter Sets: Url
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Width
Exact width in pixels.

```yaml
Type: Int32
Parameter Sets: Url, Path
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

- `MessageX.Teams.TeamsAdaptiveImage`

## RELATED LINKS

- None
