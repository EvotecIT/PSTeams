---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsAdaptiveToggleVisibilityAction
## SYNOPSIS
Creates a button that shows or hides card elements.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsAdaptiveToggleVisibilityAction [-Title] <string> [-TargetElementId] <string[]> [-Id <string>] [-Style <TeamsActionStyle>] [-IconUrl <uri>] [<CommonParameters>]
```

## DESCRIPTION
Creates a button that shows or hides card elements.

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsAdaptiveCard -Body { New-TeamsAdaptiveTextBlock 'Full log' -Id 'log' -Hidden } -Actions { New-TeamsAdaptiveToggleVisibilityAction 'Show log' 'log' }
```


## PARAMETERS

### -IconUrl
HTTPS address of a button icon.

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

### -Id
Optional action identifier.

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

### -Style
Button look.

```yaml
Type: TeamsActionStyle
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: Default, Positive, Destructive

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -TargetElementId
Identifiers of the elements to show or hide.

```yaml
Type: String[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 1
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Title
Button text.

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

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `None`

## OUTPUTS

- `MessageX.Teams.TeamsAdaptiveToggleVisibilityAction`

## RELATED LINKS

- None
