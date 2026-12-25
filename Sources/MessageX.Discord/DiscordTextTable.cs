using System.Text;

namespace MessageX.Discord;

/// <summary>Draws a table as aligned text, because Discord has no table of its own.</summary>
internal static class DiscordTextTable {
    // Wider lines wrap inside an embed and break the columns.
    private const int MaximumWidth = 56;
    private const int MinimumColumnWidth = 5;
    private const string Gap = "  ";

    /// <summary>Returns null when not even one row fits into the available length.</summary>
    public static string? Render(MessageCardTable table, int maximumLength) {
        for (var count = table.Rows.Count; count > 0; count--) {
            var text = Render(table.Take(count));
            if (text.Length <= maximumLength) {
                return text;
            }
        }
        return null;
    }

    private static string Render(MessageCardTable table) {
        var widths = Widths(table);
        var builder = new StringBuilder("```\n");
        AppendRow(builder, table.Columns, widths);
        AppendRow(builder, widths.Select(static width => new string('-', width)).ToArray(), widths);
        foreach (var row in table.Rows) {
            AppendRow(builder, row, widths);
        }
        builder.Append("```");
        if (table.OmittedRowsNotice is { } notice) {
            builder.Append('\n').Append(notice);
        }
        return builder.ToString();
    }

    private static int[] Widths(MessageCardTable table) {
        var widths = table.Columns
            .Select((column, index) => Math.Max(column.Length, table.Rows.Max(row => row[index].Length)))
            .ToArray();
        while (widths.Sum() + Gap.Length * (widths.Length - 1) > MaximumWidth && widths.Max() > MinimumColumnWidth) {
            widths[Array.IndexOf(widths, widths.Max())]--;
        }
        return widths;
    }

    private static void AppendRow(StringBuilder builder, IReadOnlyList<string> cells, int[] widths) {
        var line = cells.Select((cell, index) => MessageCard.Shorten(cell, widths[index])!.PadRight(widths[index]));
        // A backtick in a cell could end the code block early.
        builder.Append(string.Join(Gap, line).Replace('`', '\'').TrimEnd()).Append('\n');
    }
}
