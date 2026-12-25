---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# Send-TeamsMessage
## SYNOPSIS
Sends text or an Adaptive Card through a Teams Workflow webhook or a bot.

## SYNTAX
### Typed (Default)
```powershell
Send-TeamsMessage [-Message] <TeamsMessageRequest> [-Target] <TeamsMessageTarget> [-Connection <TeamsConnection>] [-PassThru] [-Proxy <uri>] [-TimeoutSeconds <int>] [-UserAgent <string>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

### TypedReply
```powershell
Send-TeamsMessage [-Message] <TeamsMessageRequest> -ReplyTo <MessageReference> -Connection <TeamsConnection> [-PassThru] [-Proxy <uri>] [-TimeoutSeconds <int>] [-UserAgent <string>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

### Text
```powershell
Send-TeamsMessage [-Text] <string> -Target <TeamsMessageTarget> [-Connection <TeamsConnection>] [-PassThru] [-Proxy <uri>] [-TimeoutSeconds <int>] [-UserAgent <string>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

### TextReply
```powershell
Send-TeamsMessage [-Text] <string> -ReplyTo <MessageReference> -Connection <TeamsConnection> [-PassThru] [-Proxy <uri>] [-TimeoutSeconds <int>] [-UserAgent <string>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

### WebhookText
```powershell
Send-TeamsMessage [-Text] <string> [-WebhookUri] <uri> [-PassThru] [-Proxy <uri>] [-TimeoutSeconds <int>] [-UserAgent <string>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

## DESCRIPTION
Sends an Adaptive Card through a Teams Workflow webhook.

## EXAMPLES

### EXAMPLE 1
```powershell
Send-TeamsMessage 'Build finished' $Env:TEAMS_WORKFLOW_URL
```


### EXAMPLE 2
```powershell
$card = New-TeamsAdaptiveCard { New-TeamsAdaptiveTextBlock 'Build failed' -Weight Bolder }; New-TeamsMessage $card -Summary 'Build failed' | Send-TeamsMessage -Target (New-TeamsWebhookTarget $Env:TEAMS_WORKFLOW_URL)
```


### EXAMPLE 3
```powershell
$started = Send-TeamsMessage 'Site updates started' -Target (New-TeamsConversationTarget $channelLink) -Connection $bot -PassThru; Send-TeamsMessage 'Site 1 is ready' -ReplyTo $started.Reference -Connection $bot
```


## PARAMETERS

### -Connection
Bot connection created by New-TeamsConnection. Required for channels, chats, people, and replies.

```yaml
Type: TeamsConnection
Parameter Sets: Typed, TypedReply, Text, TextReply
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Message
Message created by New-TeamsMessage.

```yaml
Type: TeamsMessageRequest
Parameter Sets: Typed, TypedReply
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: True (ByValue)
Accept wildcard characters: False
```

### -PassThru
Returns the delivery result.

```yaml
Type: SwitchParameter
Parameter Sets: Typed, TypedReply, Text, TextReply, WebhookText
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
Parameter Sets: Typed, TypedReply, Text, TextReply, WebhookText
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -ReplyTo
Reference of the message to answer. In a channel, the answer joins its thread. This needs a bot.

```yaml
Type: MessageReference
Parameter Sets: TypedReply, TextReply
Aliases: None
Possible values:

Required: True
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Target
Target created by New-TeamsWebhookTarget or New-TeamsConversationTarget.

```yaml
Type: TeamsMessageTarget
Parameter Sets: Typed, Text
Aliases: None
Possible values:

Required: True
Position: 1
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Text
Simple message text. Teams applies basic Markdown to it.

```yaml
Type: String
Parameter Sets: Text, TextReply, WebhookText
Aliases: None
Possible values:

Required: True
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -TimeoutSeconds
HTTP request timeout in seconds.

```yaml
Type: Int32
Parameter Sets: Typed, TypedReply, Text, TextReply, WebhookText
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
Parameter Sets: Typed, TypedReply, Text, TextReply, WebhookText
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -WebhookUri
Workflow webhook address. Treat it as a secret.

```yaml
Type: Uri
Parameter Sets: WebhookText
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

- `MessageX.Teams.TeamsDeliveryResult`

## RELATED LINKS

- None
