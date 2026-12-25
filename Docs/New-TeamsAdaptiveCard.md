---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsAdaptiveCard
## SYNOPSIS
Composes a Teams Adaptive Card from nested PowerShell commands.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsAdaptiveCard [[-Body] <scriptblock>] [-Actions <scriptblock>] [-Mentions <TeamsAdaptiveMention[]>] [-FallbackText <string>] [-FullWidth] [-AllowImageExpand] [-MinimumHeight <Int32>] [-VerticalContentAlignment <TeamsVerticalAlignment>] [-BackgroundUrl <uri>] [-BackgroundFillMode <TeamsImageFillMode>] [-BackgroundHorizontalAlignment <TeamsHorizontalAlignment>] [-BackgroundVerticalAlignment <TeamsVerticalAlignment>] [-SelectAction <TeamsAdaptiveAction>] [-Speak <string>] [-Language <string>] [-Version <string>] [-RefreshAction <TeamsAdaptiveExecuteAction>] [-RefreshUserId <string[]>] [<CommonParameters>]
```

## DESCRIPTION
Composes a Teams Workflow Adaptive Card from nested PowerShell commands.

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsAdaptiveCard -Body { New-TeamsAdaptiveTextBlock -Text 'Build failed' } -Actions { New-TeamsAdaptiveOpenUrlAction -Title 'Open report' -Url 'https://example.test/report' } -FallbackText 'Build failed. Open https://example.test/report'
```


## PARAMETERS

### -Actions
Commands that create the buttons at the bottom.

```yaml
Type: ScriptBlock
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -AllowImageExpand
Lets people open images in full size.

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

### -Body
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

### -FallbackText
Text for clients that cannot show the card.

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

### -FullWidth
Uses the full width of the conversation.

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

### -Language
Two-letter language used for dates and times.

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

### -Mentions
People mentioned in the text.

```yaml
Type: TeamsAdaptiveMention[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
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

### -RefreshAction
Lets Teams run this action to get a current card from the bot when a person looks at it.

```yaml
Type: TeamsAdaptiveExecuteAction
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -RefreshUserId
Teams identifiers of up to 60 people whose card is refreshed automatically.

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

### -Speak
Text for screen readers and speech.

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

### -Version
Adaptive Cards schema version. By default, the lowest version that supports the content is used.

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

- `MessageX.Teams.TeamsAdaptiveCard`

## RELATED LINKS

- None
