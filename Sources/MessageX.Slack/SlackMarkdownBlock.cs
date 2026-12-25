namespace MessageX.Slack;

/// <summary>Standard Markdown with headings, lists, tables, and code blocks, instead of Slack's own mrkdwn.</summary>
public sealed class SlackMarkdownBlock : SlackBlock {
    /// <inheritdoc />
    public override string Type => "markdown";

    /// <summary>Markdown text. All Markdown blocks of one message share a limit of 12,000 characters.</summary>
    public string Text { get; set; } = string.Empty;
}
