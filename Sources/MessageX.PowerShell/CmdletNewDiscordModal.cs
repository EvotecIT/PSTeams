using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a Discord modal for an immediate interaction response.</summary>
/// <example>
/// <summary>Create a modal with one reason input</summary>
/// <code>New-DiscordModal -CustomId 'approval' -Title 'Approval' -Inputs (New-DiscordTextInput -CustomId 'reason' -Label 'Reason')</code>
/// </example>
[Cmdlet(VerbsCommon.New, "DiscordModal")]
[OutputType(typeof(DiscordModalRequest))]
public sealed class CmdletNewDiscordModal : PSCmdlet {
    /// <summary>Application-defined modal identifier.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string CustomId { get; set; } = string.Empty;

    /// <summary>User-visible modal title.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string Title { get; set; } = string.Empty;

    /// <summary>One to five text inputs, from top to bottom.</summary>
    [Parameter(Mandatory = true, Position = 2)]
    [ValidateCount(1, 5)]
    public DiscordTextInput[] Inputs { get; set; } = Array.Empty<DiscordTextInput>();

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var modal = new DiscordModalRequest {
            CustomId = CustomId,
            Title = Title
        };
        foreach (var input in Inputs) {
            if (input is not null) {
                modal.Inputs.Add(input);
            }
        }
        WriteObject(modal);
    }
}
