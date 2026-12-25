using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a card that announces a new product version.</summary>
/// <example>
/// <summary>Announce a release</summary>
/// <code>New-MessageRelease 'Contoso Agent' '2.1.0' -Changes 'Faster startup', 'New dashboard' -ReleaseNotesUrl 'https://example.com/releases/2.1.0'</code>
/// </example>
[Cmdlet(VerbsCommon.New, "MessageRelease")]
[OutputType(typeof(MessageCard))]
public sealed class CmdletNewMessageRelease : NewMessageCardCmdletBase {
    /// <summary>Product name.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Product { get; set; } = string.Empty;

    /// <summary>Released version.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string Version { get; set; } = string.Empty;

    /// <summary>Short introduction.</summary>
    [Parameter(Position = 2)]
    public string? Text { get; set; }

    /// <summary>Changes that need action from users. They are listed first.</summary>
    [Parameter]
    public string[]? BreakingChanges { get; set; }

    /// <summary>The most important changes.</summary>
    [Parameter]
    public string[]? Changes { get; set; }

    /// <summary>When the version was published.</summary>
    [Parameter]
    public DateTimeOffset? PublishedAt { get; set; }

    /// <summary>HTTPS page with the release notes.</summary>
    [Parameter]
    public Uri? ReleaseNotesUrl { get; set; }

    /// <summary>HTTPS download page.</summary>
    [Parameter]
    public Uri? DownloadUrl { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var release = new MessageRelease {
            Product = Product,
            Version = Version,
            Text = Text,
            PublishedAt = PublishedAt,
            ReleaseNotesUrl = ReleaseNotesUrl,
            DownloadUrl = DownloadUrl
        };
        foreach (var change in BreakingChanges ?? Array.Empty<string>()) {
            release.BreakingChanges.Add(change);
        }
        foreach (var change in Changes ?? Array.Empty<string>()) {
            release.Changes.Add(change);
        }
        WriteCard(release.ToCard());
    }
}
