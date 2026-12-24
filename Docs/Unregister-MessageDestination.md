---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# Unregister-MessageDestination
## SYNOPSIS
Removes a registered message destination from this PowerShell process.

## SYNTAX
### __AllParameterSets
```powershell
Unregister-MessageDestination [-Name] <string[]> [<CommonParameters>]
```

## DESCRIPTION
Removes a registered message destination from this PowerShell process.

## EXAMPLES

### EXAMPLE 1
```powershell
Unregister-MessageDestination -Name Ops
```


## PARAMETERS

### -Name
Exact destination names.

```yaml
Type: String[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: True (ByPropertyName)
Accept wildcard characters: False
```

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `System.String[]`

## OUTPUTS

- `None`

## RELATED LINKS

- None
