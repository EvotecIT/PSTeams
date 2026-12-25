namespace MessageX.Core;

/// <summary>
/// A small table on a <see cref="MessageCard"/>. Teams and Slack show a real table and Discord shows aligned text.
/// Rows that do not fit are left out, and the card says how many.
/// </summary>
public sealed class MessageCardTable {
    /// <summary>Maximum number of columns.</summary>
    public const int MaximumColumns = 6;

    /// <summary>Maximum number of rows shown. A provider may show fewer.</summary>
    public const int MaximumRows = 30;

    private const int MaximumHeaderLength = 40;
    private const int MaximumCellLength = 100;
    private const int MaximumLength = 6000;
    private readonly List<IReadOnlyList<string>> _rows = new();

    /// <summary>Creates a table with one to six column headers.</summary>
    public MessageCardTable(params string[] columns) {
        if (columns is null) {
            throw new ArgumentNullException(nameof(columns));
        }
        if (columns.Length is < 1 or > MaximumColumns) {
            throw new ArgumentException(
                $"A message card table supports 1 to {MaximumColumns} columns, but {columns.Length} were given.", nameof(columns));
        }
        Columns = columns.Select(static column => Clean(column, MaximumHeaderLength)).ToArray();
    }

    /// <summary>Column headers.</summary>
    public IReadOnlyList<string> Columns { get; }

    /// <summary>Rows, from top to bottom.</summary>
    public IReadOnlyList<IReadOnlyList<string>> Rows => _rows;

    /// <summary>Number of rows that were left out to fit the provider.</summary>
    public int OmittedRows { get; private set; }

    /// <summary>Text that tells the reader about rows that were left out.</summary>
    public string? OmittedRowsNotice => OmittedRows switch {
        0 => null,
        1 => "\u2026and 1 more row",
        _ => $"\u2026and {OmittedRows} more rows"
    };

    /// <summary>Adds a row with one value for each column. An empty value is shown as a dash.</summary>
    public MessageCardTable AddRow(params string?[] values) {
        if (values is null) {
            throw new ArgumentNullException(nameof(values));
        }
        if (values.Length != Columns.Count) {
            throw new ArgumentException($"The row has {values.Length} values, but the table has {Columns.Count} columns.", nameof(values));
        }
        _rows.Add(values.Select(static value => Clean(value, MaximumCellLength)).ToArray());
        return this;
    }

    /// <summary>Returns a copy with only the first rows. The others are counted in <see cref="OmittedRows"/>.</summary>
    public MessageCardTable Take(int rows) {
        if (rows < 0) {
            throw new ArgumentOutOfRangeException(nameof(rows));
        }
        var copy = new MessageCardTable(Columns.ToArray());
        copy._rows.AddRange(_rows.Take(rows));
        copy.OmittedRows = OmittedRows + _rows.Count - copy._rows.Count;
        return copy;
    }

    internal MessageCardTable Prepare() {
        var used = Columns.Sum(static column => column.Length);
        var count = 0;
        while (count < _rows.Count && count < MaximumRows) {
            used += _rows[count].Sum(static cell => cell.Length);
            if (used > MaximumLength) {
                break;
            }
            count++;
        }
        return Take(count);
    }

    private static string Clean(string? text, int maximumLength) =>
        MessageCard.Shorten(MessageCard.SingleLine(text), maximumLength) ?? "-";
}
