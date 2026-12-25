using System.Collections;
using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Content that every command creating a card accepts.</summary>
public abstract class NewMessageCardCmdletBase : PSCmdlet {
    /// <summary>Labels and values. Use an [ordered] dictionary to control the order.</summary>
    [Parameter]
    public IDictionary? Facts { get; set; }

    /// <summary>One HTTPS URL, or a dictionary of button titles and HTTPS URLs.</summary>
    [Parameter]
    public object? Links { get; set; }

    /// <summary>People and groups to notify, created with New-MessageMention.</summary>
    [Parameter]
    public MessageCardMention[]? Mentions { get; set; }

    /// <summary>File paths to send with the card. Discord and Slack bots deliver files. Webhooks for Teams and Slack only name them.</summary>
    [Parameter]
    public object[]? Files { get; set; }

    /// <summary>Adds Approve and Reject buttons. Use your identifier of the request, or New-MessageApproval for more options.</summary>
    [Parameter]
    public MessageCardApproval? Approval { get; set; }

    /// <summary>Adds the shared content, checks the card, and writes it.</summary>
    protected void WriteCard(MessageCard card) {
        MessageCardPowerShellSupport.AddFacts(card, Facts);
        MessageCardPowerShellSupport.AddLinks(card, Links);
        MessageCardPowerShellSupport.AddMentions(card, Mentions);
        MessageCardPowerShellSupport.AddFiles(card, Files, SessionState);
        card.Approval = Approval;
        card.Prepare();
        WriteObject(card);
    }
}
