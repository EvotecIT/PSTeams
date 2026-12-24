---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# Get-MessageDestination
## SYNOPSIS
Lists the message destinations registered in this PowerShell process.

## SYNTAX
### __AllParameterSets
```powershell
Get-MessageDestination [[-Name] <string[]>] [<CommonParameters>]
```

## DESCRIPTION
Lists the message destinations registered in this PowerShell process.

## EXAMPLES

### EXAMPLE 1
```powershell
Get-MessageDestination
```


## PARAMETERS

### -Name
Destination names. Wildcards are supported.

```yaml
Type: String[]
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: False
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: True
```

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `None`

## OUTPUTS

- `MessageX.Core.IMessageDestination`

## RELATED LINKS

- None
