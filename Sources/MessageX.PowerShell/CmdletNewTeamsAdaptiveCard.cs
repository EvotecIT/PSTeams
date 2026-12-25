using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Composes a Teams Adaptive Card from nested PowerShell commands.</summary>
/// <example><summary>Create a card with a report link</summary><code>New-TeamsAdaptiveCard -Body { New-TeamsAdaptiveTextBlock -Text 'Build failed' } -Actions { New-TeamsAdaptiveOpenUrlAction -Title 'Open report' -Url 'https://example.test/report' } -FallbackText 'Build failed. Open https://example.test/report'</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveCard")]
[OutputType(typeof(TeamsAdaptiveCard))]
public sealed class CmdletNewTeamsAdaptiveCard : PSCmdlet {
    /// <summary>Commands that create the content.</summary>
    [Parameter(Position = 0)]
    public ScriptBlock? Body { get; set; }

    /// <summary>Commands that create the buttons at the bottom.</summary>
    [Parameter]
    public ScriptBlock? Actions { get; set; }

    /// <summary>People mentioned in the text.</summary>
    [Parameter]
    public TeamsAdaptiveMention[] Mentions { get; set; } = Array.Empty<TeamsAdaptiveMention>();

    /// <summary>Text for clients that cannot show the card.</summary>
    [Parameter]
    public string? FallbackText { get; set; }

    /// <summary>Uses the full width of the conversation.</summary>
    [Parameter]
    public SwitchParameter FullWidth { get; set; }

    /// <summary>Lets people open images in full size.</summary>
    [Parameter]
    public SwitchParameter AllowImageExpand { get; set; }

    /// <summary>Minimum height in pixels.</summary>
    [Parameter]
    [ValidateRange(1, 10000)]
    public int? MinimumHeight { get; set; }

    /// <summary>Vertical alignment of the content.</summary>
    [Parameter]
    public TeamsVerticalAlignment? VerticalContentAlignment { get; set; }

    /// <summary>HTTPS address of a background image.</summary>
    [Parameter]
    public Uri? BackgroundUrl { get; set; }

    /// <summary>How the background image fills the area.</summary>
    [Parameter]
    public TeamsImageFillMode? BackgroundFillMode { get; set; }

    /// <summary>Horizontal alignment of the background image.</summary>
    [Parameter]
    public TeamsHorizontalAlignment? BackgroundHorizontalAlignment { get; set; }

    /// <summary>Vertical alignment of the background image.</summary>
    [Parameter]
    public TeamsVerticalAlignment? BackgroundVerticalAlignment { get; set; }

    /// <summary>Action that runs when the area is selected.</summary>
    [Parameter]
    public TeamsAdaptiveAction? SelectAction { get; set; }

    /// <summary>Text for screen readers and speech.</summary>
    [Parameter]
    public string? Speak { get; set; }

    /// <summary>Two-letter language used for dates and times.</summary>
    [Parameter]
    public string? Language { get; set; }

    /// <summary>Adaptive Cards schema version. By default, the lowest version that supports the content is used.</summary>
    [Parameter]
    public string? Version { get; set; }

    /// <summary>Lets Teams run this action to get a current card from the bot when a person looks at it.</summary>
    [Parameter]
    public TeamsAdaptiveExecuteAction? RefreshAction { get; set; }

    /// <summary>Teams identifiers of up to 60 people whose card is refreshed automatically.</summary>
    [Parameter]
    public string[] RefreshUserId { get; set; } = Array.Empty<string>();

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var card = new TeamsAdaptiveCard {
            FallbackText = FallbackText, FullWidth = FullWidth, AllowImageExpand = AllowImageExpand,
            MinimumHeight = MinimumHeight, VerticalContentAlignment = VerticalContentAlignment,
            SelectAction = SelectAction, Speak = Speak, Language = Language, Version = Version,
            BackgroundImage = BackgroundUrl is null ? null : new TeamsAdaptiveBackgroundImage {
                Url = BackgroundUrl,
                FillMode = BackgroundFillMode,
                HorizontalAlignment = BackgroundHorizontalAlignment,
                VerticalAlignment = BackgroundVerticalAlignment
            }
        };
        card.Body.AddRange(TeamsAdaptiveScriptBlock.Evaluate<TeamsAdaptiveCardElement>(Body));
        card.Actions.AddRange(TeamsAdaptiveScriptBlock.Evaluate<TeamsAdaptiveAction>(Actions));
        card.Mentions.AddRange(Mentions);
        if (RefreshAction is not null) {
            card.Refresh = new TeamsAdaptiveRefresh(RefreshAction);
            card.Refresh.UserIds.AddRange(RefreshUserId);
        }
        WriteObject(card);
    }
}
