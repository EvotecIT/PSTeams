using System.Text.Encodings.Web;
using System.Text.Json;

namespace MessageX.Teams;

internal static class TeamsMessageRenderer {
    // The default encoder writes every non-Latin letter as six characters, which can double or triple a payload.
    private static readonly JsonSerializerOptions Options = new() {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static string Render(TeamsMessageRequest message) {
        if (message is null) {
            throw new ArgumentNullException(nameof(message));
        }
        var card = message.AdaptiveCard ?? CreateSimpleCard(message);
        TeamsAdaptiveCardValidation.Validate(card);
        return JsonSerializer.Serialize(new JsonNodeBuilder {
            ["type"] = "message",
            ["summary"] = message.EffectiveSummary,
            ["attachments"] = new[] {
                new JsonNodeBuilder {
                    ["contentType"] = "application/vnd.microsoft.card.adaptive",
                    ["content"] = RenderCard(card)
                }
            }
        }, Options);
    }

    public static string RenderCardJson(TeamsAdaptiveCard card) {
        TeamsAdaptiveCardValidation.Validate(card);
        return JsonSerializer.Serialize(RenderCard(card), Options);
    }

    private static TeamsAdaptiveCard CreateSimpleCard(TeamsMessageRequest message) {
        var card = new TeamsAdaptiveCard { FallbackText = message.Text ?? message.Title };
        if (!string.IsNullOrWhiteSpace(message.Title)) {
            card.Body.Add(new TeamsAdaptiveTextBlock {
                Text = message.Title!, Size = TeamsTextSize.Large, Weight = TeamsTextWeight.Bolder
            });
        }
        if (!string.IsNullOrWhiteSpace(message.Text)) {
            card.Body.Add(new TeamsAdaptiveTextBlock { Text = message.Text! });
        }
        if (card.Body.Count == 0) {
            throw new ArgumentException("A Teams message requires an Adaptive Card, title, or text.", nameof(message));
        }
        return card;
    }

    private static JsonNodeBuilder RenderCard(TeamsAdaptiveCard card) {
        var teams = new JsonNodeBuilder {
            ["allowExpand"] = Flag(card.AllowImageExpand),
            ["width"] = card.FullWidth ? "Full" : null,
            ["entities"] = card.Mentions.Count == 0 ? null : card.Mentions.Select(RenderMention).ToArray()
        };
        return new JsonNodeBuilder {
            ["$schema"] = "http://adaptivecards.io/schemas/adaptive-card.json",
            ["type"] = "AdaptiveCard",
            ["version"] = string.IsNullOrWhiteSpace(card.Version)
                ? TeamsAdaptiveCardValidation.RequiredVersion(card)
                : card.Version,
            ["fallbackText"] = card.FallbackText,
            ["minHeight"] = Pixels(card.MinimumHeight),
            ["speak"] = card.Speak,
            ["lang"] = card.Language,
            ["verticalContentAlignment"] = Name(card.VerticalContentAlignment),
            ["backgroundImage"] = RenderBackground(card.BackgroundImage),
            ["selectAction"] = RenderAction(card.SelectAction),
            ["body"] = card.Body.Select(RenderElement).ToArray(),
            ["actions"] = card.Actions.Count == 0 ? null : card.Actions.Select(RenderAction).ToArray(),
            ["refresh"] = card.Refresh is null ? null : new JsonNodeBuilder {
                ["action"] = RenderAction(card.Refresh.Action),
                ["userIds"] = card.Refresh.UserIds.Count == 0 ? null : card.Refresh.UserIds.ToArray()
            },
            ["msteams"] = teams.Count == 0 ? null : teams
        };
    }

    private static JsonNodeBuilder RenderMention(TeamsAdaptiveMention mention) => new() {
        ["type"] = "mention",
        ["text"] = mention.Text,
        ["mentioned"] = new JsonNodeBuilder { ["id"] = mention.UserId, ["name"] = mention.Name }
    };

    private static JsonNodeBuilder RenderElement(TeamsAdaptiveCardElement element) {
        var json = new JsonNodeBuilder {
            ["type"] = element.Type,
            ["id"] = element.Id,
            ["spacing"] = Name(element.Spacing),
            ["separator"] = Flag(element.Separator),
            ["height"] = Name(element.Height),
            ["isVisible"] = element.Hidden ? false : null
        };
        if (element is TeamsAdaptiveInput input) {
            json["label"] = input.Label;
            json["isRequired"] = Flag(input.Required);
            json["errorMessage"] = input.ErrorMessage;
        }
        switch (element) {
            case TeamsAdaptiveTextInput textInput:
                json["value"] = textInput.Value;
                json["placeholder"] = textInput.Placeholder;
                json["isMultiline"] = Flag(textInput.Multiline);
                json["maxLength"] = textInput.MaximumLength;
                break;
            case TeamsAdaptiveChoiceInput choiceInput:
                json["value"] = string.Join(",", choiceInput.SelectedValues);
                json["placeholder"] = choiceInput.Placeholder;
                json["isMultiSelect"] = Flag(choiceInput.Multiple);
                json["style"] = choiceInput.Expanded ? "expanded" : "compact";
                json["wrap"] = true;
                json["choices"] = choiceInput.Choices
                    .Select(static choice => new JsonNodeBuilder { ["title"] = choice.Title, ["value"] = choice.Value })
                    .ToArray();
                break;
            case TeamsAdaptiveToggleInput toggleInput:
                json["title"] = toggleInput.Title;
                json["value"] = toggleInput.Checked ? "true" : "false";
                json["wrap"] = true;
                break;
            case TeamsAdaptiveDateInput dateInput:
                json["value"] = Date(dateInput.Value);
                json["min"] = Date(dateInput.Minimum);
                json["max"] = Date(dateInput.Maximum);
                break;
            case TeamsAdaptiveTextBlock text:
                json.Require("text", text.Text);
                json["wrap"] = Flag(text.Wrap);
                json["size"] = Name(text.Size);
                json["weight"] = Name(text.Weight);
                json["color"] = Name(text.Color);
                json["fontType"] = Name(text.FontType);
                json["isSubtle"] = Flag(text.Subtle);
                json["horizontalAlignment"] = Name(text.HorizontalAlignment);
                json["maxLines"] = text.MaximumLines;
                break;
            case TeamsAdaptiveRichTextBlock richText:
                json["horizontalAlignment"] = Name(richText.HorizontalAlignment);
                json["inlines"] = richText.Inlines.Select(RenderTextRun).ToArray();
                break;
            case TeamsAdaptiveFactSet factSet:
                json["facts"] = factSet.Facts
                    .Select(static fact => {
                        var pair = new JsonNodeBuilder();
                        pair.Require("title", fact.Title);
                        pair.Require("value", fact.Value);
                        return pair;
                    })
                    .ToArray();
                break;
            case TeamsAdaptiveImage image:
                json["url"] = image.InlineData ?? image.Url?.AbsoluteUri;
                json["altText"] = image.AltText;
                json["size"] = Name(image.Size);
                json["style"] = Name(image.Style);
                json["horizontalAlignment"] = Name(image.HorizontalAlignment);
                json["width"] = Pixels(image.Width);
                if (image.PixelHeight is not null) {
                    json["height"] = Pixels(image.PixelHeight);
                }
                json["backgroundColor"] = image.BackgroundColor;
                json["selectAction"] = RenderAction(image.SelectAction);
                break;
            case TeamsAdaptiveImageSet imageSet:
                json["imageSize"] = Name(imageSet.ImageSize);
                json["images"] = imageSet.Images.Select(RenderElement).ToArray();
                break;
            case TeamsAdaptiveMedia media:
                json["poster"] = media.PosterUrl?.AbsoluteUri;
                json["altText"] = media.AltText;
                json["sources"] = media.Sources
                    .Select(static source => new JsonNodeBuilder {
                        ["mimeType"] = source.MimeType, ["url"] = source.Url?.AbsoluteUri
                    })
                    .ToArray();
                break;
            case TeamsAdaptiveContainer container:
                json["style"] = Name(container.Style);
                json["bleed"] = Flag(container.Bleed);
                json["minHeight"] = Pixels(container.MinimumHeight);
                json["verticalContentAlignment"] = Name(container.VerticalContentAlignment);
                json["backgroundImage"] = RenderBackground(container.BackgroundImage);
                json["selectAction"] = RenderAction(container.SelectAction);
                json["items"] = container.Items.Select(RenderElement).ToArray();
                break;
            case TeamsAdaptiveColumnSet columnSet:
                json["style"] = Name(columnSet.Style);
                json["bleed"] = Flag(columnSet.Bleed);
                json["minHeight"] = Pixels(columnSet.MinimumHeight);
                json["horizontalAlignment"] = Name(columnSet.HorizontalAlignment);
                json["selectAction"] = RenderAction(columnSet.SelectAction);
                json["columns"] = columnSet.Columns.Select(RenderElement).ToArray();
                break;
            case TeamsAdaptiveColumn column:
                json["width"] = column.Width;
                json["style"] = Name(column.Style);
                json["bleed"] = Flag(column.Bleed);
                json["minHeight"] = Pixels(column.MinimumHeight);
                json["verticalContentAlignment"] = Name(column.VerticalContentAlignment);
                json["selectAction"] = RenderAction(column.SelectAction);
                json["items"] = column.Items.Select(RenderElement).ToArray();
                break;
            case TeamsAdaptiveTable table:
                RenderTable(json, table);
                break;
            case TeamsAdaptiveChart chart:
                RenderChart(json, chart);
                break;
            case TeamsAdaptiveGauge gauge:
                RenderTitle(json, gauge.Title);
                json["subLabel"] = gauge.SubLabel;
                json["value"] = gauge.Value;
                json["min"] = gauge.Minimum;
                json["max"] = gauge.Maximum;
                json["valueFormat"] = gauge.ShowAsFraction ? "Fraction" : null;
                json["segments"] = gauge.Segments.Count == 0 ? null : gauge.Segments
                    .Select(static segment => new JsonNodeBuilder {
                        ["legend"] = segment.Label, ["size"] = segment.Size, ["color"] = Name(segment.Color)
                    })
                    .ToArray();
                break;
            case TeamsAdaptiveCodeBlock code:
                json["codeSnippet"] = code.Code;
                json["language"] = code.Language.ToString();
                json["startLineNumber"] = code.StartLine == 1 ? null : code.StartLine;
                break;
            case TeamsAdaptiveBadge badge:
                json["text"] = badge.Text;
                json["icon"] = badge.Icon;
                json["style"] = badge.Style?.ToString();
                json["size"] = badge.Size?.ToString();
                json["shape"] = badge.Shape?.ToString();
                json["appearance"] = badge.Tint ? "Tint" : null;
                json["tooltip"] = badge.Tooltip;
                break;
            case TeamsAdaptiveActionSet actionSet:
                json["actions"] = actionSet.Actions.Select(RenderAction).ToArray();
                break;
        }
        return json;
    }

    private static JsonNodeBuilder RenderTextRun(TeamsAdaptiveTextRun run) {
        var json = new JsonNodeBuilder { ["type"] = "TextRun" };
        json.Require("text", run.Text);
        json["size"] = Name(run.Size);
        json["weight"] = Name(run.Weight);
        json["color"] = Name(run.Color);
        json["fontType"] = Name(run.FontType);
        json["isSubtle"] = Flag(run.Subtle);
        json["italic"] = Flag(run.Italic);
        json["strikethrough"] = Flag(run.StrikeThrough);
        json["highlight"] = Flag(run.Highlight);
        json["underline"] = Flag(run.Underline);
        return json;
    }

    private static void RenderTable(JsonNodeBuilder json, TeamsAdaptiveTable table) {
        var widths = table.ColumnWidths.Count > 0
            ? table.ColumnWidths
            : Enumerable.Repeat(1, table.Rows.Max(static row => row.Cells.Count));
        json["columns"] = widths.Select(static width => new JsonNodeBuilder { ["width"] = width }).ToArray();
        // Both default to true in Adaptive Cards, so the value is always written.
        json["firstRowAsHeader"] = table.FirstRowAsHeader;
        json["showGridLines"] = table.ShowGridLines;
        json["gridStyle"] = Name(table.GridStyle);
        json["rows"] = table.Rows.Select(static row => new JsonNodeBuilder {
            ["type"] = "TableRow",
            ["style"] = Name(row.Style),
            ["cells"] = row.Cells.Select(static cell => new JsonNodeBuilder {
                ["type"] = "TableCell",
                ["style"] = Name(cell.Style),
                ["verticalContentAlignment"] = Name(cell.VerticalContentAlignment),
                ["items"] = cell.Items.Select(RenderElement).ToArray()
            }).ToArray()
        }).ToArray();
    }

    private static void RenderChart(JsonNodeBuilder json, TeamsAdaptiveChart chart) {
        RenderTitle(json, chart.Title);
        json["xAxisTitle"] = chart.XAxisTitle;
        json["yAxisTitle"] = chart.YAxisTitle;
        json["colorSet"] = Name(chart.ColorSet);
        json["showBarValues"] = Flag(chart.ShowValues);
        json["stacked"] = Flag(chart.Kind == TeamsChartKind.StackedVerticalBar);
        json["data"] = chart.Kind switch {
            TeamsChartKind.Pie or TeamsChartKind.Donut => chart.Series[0].Points
                .Select(point => RenderPoint(point, chart.Series[0].Color, "legend", "value")).ToArray(),
            TeamsChartKind.VerticalBar or TeamsChartKind.HorizontalBar => chart.Series[0].Points
                .Select(point => RenderPoint(point, chart.Series[0].Color, "x", "y")).ToArray(),
            // This chart lists the bars first, and each bar holds one value per series.
            TeamsChartKind.StackedHorizontalBar => chart.Series
                .SelectMany(static series => series.Points, static (series, point) => (series, point))
                .GroupBy(static item => item.point.Label)
                .Select(static bar => new JsonNodeBuilder {
                    ["title"] = bar.Key,
                    ["data"] = bar.Select(static item => new JsonNodeBuilder {
                        ["legend"] = item.series.Name,
                        ["value"] = item.point.Value,
                        ["color"] = Name(item.series.Color)
                    }).ToArray()
                })
                .ToArray(),
            _ => chart.Series
                .Select(static series => new JsonNodeBuilder {
                    ["legend"] = series.Name,
                    ["color"] = Name(series.Color),
                    ["values"] = series.Points.Select(static point => new JsonNodeBuilder {
                        ["x"] = point.Label, ["y"] = point.Value
                    }).ToArray()
                })
                .ToArray()
        };
    }

    private static JsonNodeBuilder RenderPoint(
        TeamsChartPoint point, TeamsChartColor? seriesColor, string label, string value) => new() {
            [label] = point.Label, [value] = point.Value, ["color"] = Name(point.Color ?? seriesColor)
        };

    // Teams keeps the title of some charts hidden unless it is switched on.
    private static void RenderTitle(JsonNodeBuilder json, string? title) {
        json["title"] = title;
        json["showTitle"] = Flag(!string.IsNullOrWhiteSpace(title));
    }

    private static JsonNodeBuilder? RenderAction(TeamsAdaptiveAction? action) {
        if (action is null) {
            return null;
        }
        var json = new JsonNodeBuilder {
            ["type"] = action.Type,
            ["id"] = action.Id,
            ["title"] = action.Title,
            ["style"] = Name(action.Style),
            ["iconUrl"] = action.IconUrl?.AbsoluteUri
        };
        switch (action) {
            case TeamsAdaptiveOpenUrlAction open:
                json["url"] = open.Url?.AbsoluteUri;
                break;
            case TeamsAdaptiveExecuteAction execute:
                json["verb"] = execute.Verb;
                json["data"] = execute.Data.Count == 0 ? null : execute.Data;
                json["associatedInputs"] = execute.IgnoreInputs ? "none" : null;
                break;
            case TeamsAdaptiveToggleVisibilityAction toggle:
                json["targetElements"] = toggle.TargetElementIds.ToArray();
                break;
            case TeamsAdaptiveShowCardAction show:
                json["card"] = RenderCard(show.Card);
                break;
        }
        return json;
    }

    private static JsonNodeBuilder? RenderBackground(TeamsAdaptiveBackgroundImage? image) => image is null
        ? null
        : new JsonNodeBuilder {
            ["url"] = image.Url?.AbsoluteUri,
            ["fillMode"] = Name(image.FillMode),
            ["horizontalAlignment"] = Name(image.HorizontalAlignment),
            ["verticalAlignment"] = Name(image.VerticalAlignment)
        };

    private static object? Flag(bool value) => value ? true : null;

    private static string? Date(DateTime? value) =>
        value?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    private static string? Pixels(int? value) => value is null
        ? null
        : value.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) + "px";

    // The schema spells every option in camel case, such as extraLarge.
    private static string? Name<T>(T? value) where T : struct, Enum {
        if (value is null) {
            return null;
        }
        var name = value.Value.ToString();
        return char.ToLowerInvariant(name[0]) + name.Substring(1);
    }

    /// <summary>A JSON object that leaves out missing values.</summary>
    private sealed class JsonNodeBuilder : Dictionary<string, object> {
        /// <summary>Writes text that the schema requires, even when it is empty.</summary>
        public void Require(string name, string? value) => base[name] = value ?? string.Empty;

        public new object? this[string name] {
            get => TryGetValue(name, out var value) ? value : null;
            set {
                if (value is null || value is string text && string.IsNullOrWhiteSpace(text)) {
                    Remove(name);
                } else {
                    base[name] = value;
                }
            }
        }
    }
}
