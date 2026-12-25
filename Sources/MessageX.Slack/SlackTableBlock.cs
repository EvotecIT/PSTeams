namespace MessageX.Slack;

/// <summary>A Slack table. The first row is shown as the header.</summary>
public sealed class SlackTableBlock : SlackBlock {
    /// <inheritdoc />
    public override string Type => "table";

    /// <summary>One to 100 rows with the same number of literal text cells, up to 20 per row.</summary>
    public IList<IReadOnlyList<string>> Rows { get; } = new List<IReadOnlyList<string>>();

    /// <summary>Wraps long cell text instead of cutting it off. On by default.</summary>
    public bool WrapText { get; set; } = true;
}
