namespace MessageX.Teams;

/// <summary>Highlighted source code. Teams shows it on the desktop and in the browser, but not on phones.</summary>
public sealed class TeamsAdaptiveCodeBlock : TeamsAdaptiveCardElement {
    /// <inheritdoc />
    public override string Type => "CodeBlock";

    /// <summary>Code. Teams previews the first ten lines and lets people open the rest.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Language used for highlighting.</summary>
    public TeamsCodeLanguage Language { get; set; }

    /// <summary>Number of the first line.</summary>
    public int StartLine { get; set; } = 1;
}
