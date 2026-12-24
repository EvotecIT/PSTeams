using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates an image from the web or from a small local file.</summary>
/// <example><summary>Show a web image</summary><code>New-TeamsAdaptiveImage 'https://example.com/logo.png' -Size Medium -AltText 'Logo'</code></example>
/// <example><summary>Embed a small local image</summary><code>New-TeamsAdaptiveImage -Path './chart.png' -AltText 'Chart'</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveImage", DefaultParameterSetName = "Url")]
[OutputType(typeof(TeamsAdaptiveImage))]
public sealed class CmdletNewTeamsAdaptiveImage : TeamsAdaptiveElementCmdletBase {
    /// <summary>HTTPS address of the image.</summary>
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "Url")]
    public Uri Url { get; set; } = null!;

    /// <summary>PNG or JPEG file to embed. A Teams message is limited to about 28 KB.</summary>
    [Parameter(Mandatory = true, ParameterSetName = "Path")]
    public string Path { get; set; } = string.Empty;

    /// <summary>Description for screen readers.</summary>
    [Parameter]
    public string? AltText { get; set; }

    /// <summary>Image size.</summary>
    [Parameter]
    public TeamsImageSize? Size { get; set; }

    /// <summary>Image shape.</summary>
    [Parameter]
    public TeamsImageStyle? Style { get; set; }

    /// <summary>Horizontal alignment.</summary>
    [Parameter]
    public TeamsHorizontalAlignment? HorizontalAlignment { get; set; }

    /// <summary>Exact width in pixels.</summary>
    [Parameter]
    [ValidateRange(1, 10000)]
    public int? Width { get; set; }

    /// <summary>Exact height in pixels.</summary>
    [Parameter]
    [ValidateRange(1, 10000)]
    public int? PixelHeight { get; set; }

    /// <summary>Background for a transparent image, such as #FF0000.</summary>
    [Parameter]
    public string? BackgroundColor { get; set; }

    /// <summary>Action that runs when the image is selected.</summary>
    [Parameter]
    public TeamsAdaptiveAction? SelectAction { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var image = ParameterSetName == "Path"
            ? TeamsAdaptiveImage.FromFile(SessionState.Path.GetUnresolvedProviderPathFromPSPath(Path))
            : new TeamsAdaptiveImage { Url = Url };
        image.AltText = AltText;
        image.Size = Size;
        image.Style = Style;
        image.HorizontalAlignment = HorizontalAlignment;
        image.Width = Width;
        image.PixelHeight = PixelHeight;
        image.BackgroundColor = BackgroundColor;
        image.SelectAction = SelectAction;
        WriteElement(image);
    }
}
