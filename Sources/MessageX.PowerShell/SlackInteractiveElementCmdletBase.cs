using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Options shared by the commands that create Slack menus and pickers.</summary>
public abstract class SlackInteractiveElementCmdletBase : PSCmdlet {
    /// <summary>Application-defined action identifier.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string ActionId { get; set; } = string.Empty;

    /// <summary>Confirmation shown first, such as @{ Title = 'Restart?'; Text = 'Users are disconnected.' }.</summary>
    [Parameter]
    public SlackConfirmDialog? ConfirmDialog { get; set; }

    /// <summary>Applies the shared options and writes the element.</summary>
    protected void WriteElement(SlackInteractiveElement element) {
        element.ActionId = ActionId;
        element.Confirm = ConfirmDialog;
        WriteObject(element);
    }
}
