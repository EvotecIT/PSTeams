using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a Discord menu with the people, roles, or channels of the server.</summary>
/// <example><summary>Choose a reviewer</summary><code>New-DiscordActionRow (New-DiscordEntitySelect 'reviewer' User -Placeholder 'Choose a reviewer')</code></example>
[Cmdlet(VerbsCommon.New, "DiscordEntitySelect")]
[OutputType(typeof(DiscordEntitySelect))]
public sealed class CmdletNewDiscordEntitySelect : PSCmdlet {
    /// <summary>Application-defined identifier.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string CustomId { get; set; } = string.Empty;

    /// <summary>What people can choose from.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public DiscordEntitySelectKind Kind { get; set; }

    /// <summary>Placeholder shown before selection.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>Minimum number of values.</summary>
    [Parameter]
    [ValidateRange(0, 25)]
    public int MinimumValues { get; set; } = 1;

    /// <summary>Maximum number of values.</summary>
    [Parameter]
    [ValidateRange(1, 25)]
    public int MaximumValues { get; set; } = 1;

    /// <summary>Creates a disabled menu.</summary>
    [Parameter]
    public SwitchParameter Disabled { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => WriteObject(new DiscordEntitySelect {
        CustomId = CustomId, Kind = Kind, Placeholder = Placeholder,
        MinimumValues = MinimumValues, MaximumValues = MaximumValues, Disabled = Disabled
    });
}
