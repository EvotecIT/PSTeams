---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-TeamsConnection
## SYNOPSIS
Creates a Teams bot connection without exposing its client secret.

## SYNTAX
### __AllParameterSets
```powershell
New-TeamsConnection [-AppId] <string> [-ClientSecret] <securestring> [-TenantId] <string> [-ServiceUri <uri>] [<CommonParameters>]
```

## DESCRIPTION
The bot is a single-tenant Azure Bot with the Teams channel. Its Teams app must be installed in the team or chat,
or for the person, that receives messages.

## EXAMPLES

### EXAMPLE 1
```powershell
$bot = New-TeamsConnection -AppId $appId -TenantId $tenantId -ClientSecret (Read-Host 'Client secret' -AsSecureString)
```


## PARAMETERS

### -AppId
Application identifier of the bot.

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

### -ClientSecret
Client secret of the application.

```yaml
Type: SecureString
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 1
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -ServiceUri
Teams service address. It is needed only for government clouds.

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

### -TenantId
Microsoft Entra tenant identifier.

```yaml
Type: String
Parameter Sets: __AllParameterSets
Aliases: None
Possible values:

Required: True
Position: 2
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### CommonParameters
This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable, -InformationAction, -InformationVariable, -OutVariable, -OutBuffer, -PipelineVariable, -Verbose, -WarningAction, and -WarningVariable. For more information, see [about_CommonParameters](http://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

- `None`

## OUTPUTS

- `MessageX.Teams.TeamsConnection`

## RELATED LINKS

- None
