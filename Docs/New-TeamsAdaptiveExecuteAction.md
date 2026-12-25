---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsAdaptiveExecuteAction
## SYNOPSIS
Creates a button that sends the values of the card to the bot that posted it.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsAdaptiveExecuteAction [-Title] <string> [-Verb] <string> [-Data <IDictionary>] [-IgnoreInputs] [-Id <string>] [-Style <TeamsActionStyle>] [-IconUrl <uri>] [<CommonParameters>]
```

## DESCRIPTION
The application that hosts the bot must handle the answer. Teams Workflow webhooks cannot receive it.

## EXAMPLES

### EXAMPLE 1
```powershell
New-TeamsAdaptiveExecuteAction 'Restart' 'restart-server' -Data @{ Server = 'WEB01' } -Style Destructive
```


## PARAMETERS

### -Data
Hidden values that the bot receives together with the inputs.

```yaml
Type: IDictionary
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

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

### -IgnoreInputs
Leaves the inputs out, so that required inputs do not block the button.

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

### -Verb
Name of the operation. The bot chooses the handler with it.

```yaml
Type: String
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 1
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `None`

## OUTPUTS

- `MessageX.Teams.TeamsAdaptiveExecuteAction`

## RELATED LINKS

- None
