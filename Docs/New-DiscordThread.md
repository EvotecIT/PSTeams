---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# New-DiscordThread
## SYNOPSIS
Creates a thread in a Discord channel, or from a message, and returns it as a target for messages.

## SYNTAX
### Channel (Default)
```powershell
New-DiscordThread [-Name] <string> -ChannelId <string> -Connection <DiscordConnection> [-GuildId <string>] [-Private] [-ArchiveMinutes <Int32>] [-Proxy <uri>] [-TimeoutSeconds <int>] [-UserAgent <string>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

### Message
```powershell
New-DiscordThread [-Name] <string> -Reference <MessageReference> -Connection <DiscordConnection> [-ArchiveMinutes <Int32>] [-Proxy <uri>] [-TimeoutSeconds <int>] [-UserAgent <string>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

## DESCRIPTION
Creates a thread in a Discord channel, or from a message, and returns it as a target for messages.

## EXAMPLES

### EXAMPLE 1
```powershell
$thread = New-DiscordThread 'Incident 42' -ChannelId '123456789012345678' -Connection $connection; Send-DiscordMessage (New-DiscordMessage 'Looking into it.') $thread -Connection $connection
```


### EXAMPLE 2
```powershell
$sent = Send-DiscordMessage $message $target -Connection $connection -PassThru; $thread = $sent.Reference | New-DiscordThread 'Questions' -Connection $connection
```


## PARAMETERS

### -ArchiveMinutes
Minutes without activity after which Discord hides the thread.

```yaml
Type: Int32
Parameter Sets: Channel, Message
Aliases: None
Possible values: 60, 1440, 4320, 10080

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -ChannelId
Text channel that receives the thread.

```yaml
Type: String
Parameter Sets: Channel
Aliases: None
Possible values:

Required: True
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Connection
Discord bot connection.

```yaml
Type: DiscordConnection
Parameter Sets: Channel, Message
Aliases: None
Possible values:

Required: True
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -GuildId
Optional server identifier kept in the target.

```yaml
Type: String
Parameter Sets: Channel
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Name
Name, up to 100 characters.

```yaml
Type: String
Parameter Sets: Channel, Message
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Private
Shows the thread only to invited people.

```yaml
Type: SwitchParameter
Parameter Sets: Channel
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Proxy
HTTP proxy used for provider requests.

```yaml
Type: Uri
Parameter Sets: Channel, Message
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Reference
Reference of the message that the thread starts from.

```yaml
Type: MessageReference
Parameter Sets: Message
Aliases: None
Possible values:

Required: True
Position: named
Default value: None
Accept pipeline input: True (ByValue)
Accept wildcard characters: False
```

### -TimeoutSeconds
HTTP request timeout in seconds.

```yaml
Type: Int32
Parameter Sets: Channel, Message
Aliases: None
Possible values:

Required: False
Position: named
Default value: 100 (valid range: 1-3600)
Accept pipeline input: False
Accept wildcard characters: False
```

### -UserAgent
Optional product user-agent sent with provider requests.

```yaml
Type: String
Parameter Sets: Channel, Message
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

- `MessageX.Core.MessageReference`

## OUTPUTS

- `MessageX.Discord.DiscordMessageTarget`

## RELATED LINKS

- None
