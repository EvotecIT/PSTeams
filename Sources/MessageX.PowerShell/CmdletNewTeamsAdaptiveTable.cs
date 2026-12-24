using System.Collections;
using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Turns PowerShell objects into a Teams Adaptive Card table.</summary>
/// <example><summary>Show stopped services</summary><code>New-TeamsAdaptiveCard -FullWidth { Get-Service | Where-Object Status -eq Stopped | Select-Object -First 10 | New-TeamsAdaptiveTable -Property Name, Status }</code></example>
[Cmdlet(VerbsCommon.New, "TeamsAdaptiveTable")]
[OutputType(typeof(TeamsAdaptiveTable))]
public sealed class CmdletNewTeamsAdaptiveTable : TeamsAdaptiveElementCmdletBase {
    private readonly List<PSObject> _items = new();

    /// <summary>Objects to show, one per row.</summary>
    [Parameter(Mandatory = true, ValueFromPipeline = true)]
    public PSObject[] InputObject { get; set; } = Array.Empty<PSObject>();

    /// <summary>Properties to show as columns. By default, all properties of the first object are used.</summary>
    [Parameter(Position = 0)]
    public string[]? Property { get; set; }

    /// <summary>Relative column widths, such as 3, 1.</summary>
    [Parameter]
    [ValidateRange(1, 1000)]
    public int[] ColumnWidth { get; set; } = Array.Empty<int>();

    /// <summary>Color of the grid lines.</summary>
    [Parameter]
    public TeamsContainerStyle? GridStyle { get; set; }

    /// <summary>Hides the grid lines.</summary>
    [Parameter]
    public SwitchParameter HideGridLines { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() => _items.AddRange(InputObject);

    /// <inheritdoc />
    protected override void EndProcessing() {
        if (_items.Count == 0) {
            return;
        }
        var dictionary = _items[0].BaseObject as IDictionary;
        var columns = Property ?? (dictionary is not null
            ? dictionary.Keys.Cast<object>().Select(static key => key.ToString()!).ToArray()
            : _items[0].Properties.Select(static property => property.Name).ToArray());
        var table = new TeamsAdaptiveTable { GridStyle = GridStyle, ShowGridLines = !HideGridLines };
        table.ColumnWidths.AddRange(ColumnWidth);
        table.Rows.Add(CreateRow(columns, header: true));
        foreach (var item in _items) {
            table.Rows.Add(CreateRow(columns.Select(name => MessageCardPowerShellSupport.ToText(
                item.BaseObject is IDictionary values ? values[name] : item.Properties[name]?.Value)), header: false));
        }
        WriteElement(table);
    }

    private static TeamsAdaptiveTableRow CreateRow(IEnumerable<string?> values, bool header) {
        var row = new TeamsAdaptiveTableRow();
        foreach (var value in values) {
            var cell = new TeamsAdaptiveTableCell();
            cell.Items.Add(new TeamsAdaptiveTextBlock {
                Text = TeamsCardRenderer.EscapeText(value ?? string.Empty),
                Weight = header ? TeamsTextWeight.Bolder : null
            });
            row.Cells.Add(cell);
        }
        return row;
    }
}
