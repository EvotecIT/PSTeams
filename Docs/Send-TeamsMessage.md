---
external help file: MessageX-help.xml
Module Name: MessageX
online version: https://github.com/EvotecIT/MessageX
schema: 2.0.0
---
# Send-TeamsMessage
## SYNOPSIS
Sends text or an Adaptive Card through a Teams Workflow webhook.

## SYNTAX
### Typed (Default)
```powershell
Send-TeamsMessage [-Message] <TeamsMessageRequest> [-Target] <TeamsMessageTarget> [-PassThru] [-Proxy <uri>] [-TimeoutSeconds <int>] [-UserAgent <string>] [-WhatIf] [-Confirm] [<CommonParameters>]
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


## PARAMETERS

### -Message
Message created by New-TeamsMessage.

```yaml
Type: TeamsMessageRequest
Parameter Sets: Typed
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
Parameter Sets: Typed, WebhookText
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
Parameter Sets: Typed, WebhookText
Aliases: None
Possible values:

Required: False
Position: named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

### -Target
Target created by New-TeamsWebhookTarget.

```yaml
Type: TeamsMessageTarget
Parameter Sets: Typed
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
Parameter Sets: WebhookText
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
Parameter Sets: Typed, WebhookText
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
Parameter Sets: Typed, WebhookText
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
