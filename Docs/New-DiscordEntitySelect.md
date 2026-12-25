---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-DiscordEntitySelect
## SYNOPSIS
Creates a Discord menu with the people, roles, or channels of the server.

## SYNTAX
### __AllParameterSets
```powershell
New-DiscordEntitySelect [-CustomId] <string> [-Kind] <DiscordEntitySelectKind> [-Placeholder <string>] [-MinimumValues <int>] [-MaximumValues <int>] [-Disabled] [<CommonParameters>]
```

## DESCRIPTION
Creates a Discord menu with the people, roles, or channels of the server.

## EXAMPLES

### EXAMPLE 1
```powershell
New-DiscordActionRow (New-DiscordEntitySelect 'reviewer' User -Placeholder 'Choose a reviewer')
```


## PARAMETERS

### -CustomId
Application-defined identifier.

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

### -Disabled
Creates a disabled menu.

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

### -Kind
What people can choose from.

```yaml
Type: DiscordEntitySelectKind
Parameter Sets: __AllParameterSets
Aliases: None
Possible values: User, Role, Mentionable, Channel

Required: True
Position: 1
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -MaximumValues
Maximum number of values.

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

### -MinimumValues
Minimum number of values.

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

### -Placeholder
Placeholder shown before selection.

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

- `MessageX.Discord.DiscordEntitySelect`

## RELATED LINKS

- None
