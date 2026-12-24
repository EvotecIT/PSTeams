using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Shows several images as a gallery.</summary>
/// <example><summary>Show two images</summary><code>New-TeamsAdaptiveImageSet -ImageSize Medium -Images { New-TeamsAdaptiveImage 'https://example.com/1.png'; New-TeamsAdaptiveImage 'https://example.com/2.png' }</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveImageSet")]
[OutputType(typeof(TeamsAdaptiveImageSet))]
public sealed class CmdletNewTeamsAdaptiveImageSet : TeamsAdaptiveElementCmdletBase {
    /// <summary>Commands that create the images.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public ScriptBlock Images { get; set; } = null!;

    /// <summary>Size of every image.</summary>
    [Parameter]
    public TeamsImageSize? ImageSize { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var imageSet = new TeamsAdaptiveImageSet { ImageSize = ImageSize };
        imageSet.Images.AddRange(TeamsAdaptiveScriptBlock.Evaluate<TeamsAdaptiveImage>(Images));
        WriteElement(imageSet);
    }
}
