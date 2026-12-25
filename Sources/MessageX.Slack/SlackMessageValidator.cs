using System.Globalization;

namespace MessageX.Slack;

internal static class SlackMessageValidator {
    public static void Validate(SlackMessageRequest message) {
        if (message is null) {
            throw new ArgumentNullException(nameof(message));
        }
        if (string.IsNullOrWhiteSpace(message.Text) && message.Blocks.Count == 0) {
            throw new ArgumentException("A Slack message requires text, Block Kit blocks, or both.", nameof(message));
        }
        if (message.Text?.Length > 40000) {
            throw new ArgumentException("Slack message text cannot exceed 40000 characters.", nameof(message));
        }
        if (message.Blocks.Count > 50) {
            throw new ArgumentException("Slack messages cannot contain more than 50 Block Kit blocks.", nameof(message));
        }
        if (!string.IsNullOrWhiteSpace(message.ThreadTimestamp) && !IsTimestamp(message.ThreadTimestamp!)) {
            throw new ArgumentException("Slack thread timestamps must use Slack's numeric timestamp format.", nameof(message));
        }
        if (message.ReplyBroadcast && string.IsNullOrWhiteSpace(message.ThreadTimestamp)) {
            throw new ArgumentException("Slack reply broadcasts require a parent thread timestamp.", nameof(message));
        }

        foreach (var block in message.Blocks) {
            ValidateBlock(block, allowInput: false);
        }
        ValidateSharedLimits(message.Blocks);
    }

    internal static void ValidateModal(SlackModalView view) {
        if (view is null) {
            throw new ArgumentNullException(nameof(view));
        }
        ValidateIdentifier(view.CallbackId, 255, "Slack modal callback identifiers");
        ValidatePlainText(view.Title, 24, "Slack modal titles");
        if (view.Submit is not null) {
            ValidatePlainText(view.Submit, 24, "Slack modal submit labels");
        }
        if (view.Close is not null) {
            ValidatePlainText(view.Close, 24, "Slack modal close labels");
        }
        if (view.Blocks.Count is < 1 or > 100) {
            throw new ArgumentException("Slack modal views require one to one hundred blocks.", nameof(view));
        }
        if (view.Submit is null && view.Blocks.Any(static block => block is SlackInputBlock)) {
            throw new ArgumentException("Slack modal views containing input blocks require a submit label.", nameof(view));
        }
        foreach (var block in view.Blocks) {
            ValidateBlock(block, allowInput: true);
        }
        ValidateSharedLimits(view.Blocks);
    }

    public static DateTimeOffset? ParseTimestamp(string? timestamp) {
        if (!IsTimestamp(timestamp) ||
            !decimal.TryParse(timestamp, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var seconds)) {
            return null;
        }

        try {
            var ticks = checked((long)(seconds * TimeSpan.TicksPerSecond));
            return DateTimeOffset.FromUnixTimeSeconds(0).AddTicks(ticks);
        } catch (Exception exception) when (exception is ArgumentOutOfRangeException or OverflowException) {
            return null;
        }
    }

    private static void ValidateBlock(SlackBlock block, bool allowInput) {
        if (block is null) {
            throw new ArgumentException("Slack Block Kit collections cannot contain null blocks.", nameof(block));
        }
        if (block.BlockId?.Length > 255 || block.BlockId?.Any(char.IsControl) == true) {
            throw new ArgumentException("Slack block identifiers cannot exceed 255 non-control characters.", nameof(block));
        }

        if (block is SlackSectionBlock section) {
            if (section.Text is null && section.Fields.Count == 0) {
                throw new ArgumentException("A Slack section requires text or fields.", nameof(block));
            }
            if (section.Text is not null) {
                ValidateText(section.Text, 3000, "Slack section text");
            }
            if (section.Fields.Count > 10) {
                throw new ArgumentException("A Slack section cannot contain more than 10 fields.", nameof(block));
            }
            foreach (var field in section.Fields) {
                ValidateText(field, 2000, "Slack section field text");
            }
            if (section.Accessory is not null) {
                ValidateElement(section.Accessory, ElementPlace.Section);
            }
            return;
        }
        if (block is SlackActionsBlock actions) {
            if (actions.Elements.Count is < 1 or > 25) {
                throw new ArgumentException("Slack action blocks require one to twenty-five elements.", nameof(block));
            }
            foreach (var element in actions.Elements) {
                ValidateElement(element, ElementPlace.Actions);
            }
            return;
        }
        if (block is SlackImageBlock image) {
            if (image.ImageUrl is null || !image.ImageUrl.IsAbsoluteUri ||
                !string.Equals(image.ImageUrl.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) ||
                image.ImageUrl.AbsoluteUri.Length > 3000) {
                throw new ArgumentException("Slack image URLs must be absolute HTTPS URIs of at most 3000 characters.", nameof(block));
            }
            if (string.IsNullOrWhiteSpace(image.AltText) || image.AltText.Length > 2000) {
                throw new ArgumentException("Slack image alternative text must contain between 1 and 2000 characters.", nameof(block));
            }
            return;
        }
        if (block is SlackHeaderBlock header) {
            ValidatePlainText(header.Text, 150, "Slack header text");
            return;
        }
        if (block is SlackContextBlock context) {
            if (context.Elements.Count is < 1 or > 10) {
                throw new ArgumentException("Slack context blocks require one to ten elements.", nameof(block));
            }
            foreach (var text in context.Elements) {
                ValidateText(text, 2000, "Slack context text");
            }
            return;
        }
        if (block is SlackTableBlock table) {
            ValidateTable(table);
            return;
        }
        if (block is SlackMarkdownBlock markdown) {
            if (string.IsNullOrWhiteSpace(markdown.Text)) {
                throw new ArgumentException("A Slack Markdown block requires text.", nameof(block));
            }
            return;
        }
        if (block is SlackChartBlock chart) {
            if (allowInput) {
                throw new ArgumentException("Slack modal views cannot contain charts.", nameof(block));
            }
            ValidateChart(chart);
            return;
        }
        if (block is SlackInputBlock input) {
            if (!allowInput) {
                throw new ArgumentException("Slack input blocks are supported only inside modal views.", nameof(block));
            }
            ValidatePlainText(input.Label, 2000, "Slack input labels");
            if (input.Hint is not null) {
                ValidatePlainText(input.Hint, 2000, "Slack input hints");
            }
            ValidateElement(input.Element, ElementPlace.Input);
            return;
        }
        if (block is not SlackDividerBlock) {
            throw new ArgumentException($"Unsupported Slack block type '{block.GetType().Name}'.", nameof(block));
        }
    }

    private static void ValidateTable(SlackTableBlock table) {
        if (table.Rows.Count is < 1 or > 100 || table.Rows.Any(static row => row is null)) {
            throw new ArgumentException("Slack tables require one to one hundred rows.", nameof(table));
        }
        var columns = table.Rows[0].Count;
        if (columns is < 1 or > 20 || table.Rows.Any(row => row.Count != columns)) {
            throw new ArgumentException("Slack table rows require the same number of cells, from one to twenty.", nameof(table));
        }
        if (table.Rows.Any(static row => row.Any(string.IsNullOrEmpty))) {
            throw new ArgumentException("Slack table cells cannot be empty.", nameof(table));
        }
    }

    private static void ValidateSharedLimits(IList<SlackBlock> blocks) {
        if (blocks.OfType<SlackMarkdownBlock>().Sum(static markdown => markdown.Text.Length) > 12000) {
            throw new ArgumentException(
                "Slack Markdown blocks cannot contain more than 12000 characters in total.", nameof(blocks));
        }
        if (blocks.OfType<SlackChartBlock>().Count() > 2) {
            throw new ArgumentException("Slack messages cannot contain more than two charts.", nameof(blocks));
        }
        if (blocks.OfType<SlackTableBlock>().Sum(static table =>
            table.Rows.Sum(static row => row.Sum(static cell => cell.Length))) > 10000) {
            throw new ArgumentException("Slack tables cannot contain more than 10000 characters in total.", nameof(blocks));
        }
    }

    private static void ValidateChart(SlackChartBlock chart) {
        ValidateLabel(chart.Title, 50, "Slack chart titles");
        if (chart.Series.Count is < 1 or > 12 || chart.Series.Any(static series => series is null) ||
            chart.Kind == SlackChartKind.Pie && chart.Series.Count != 1) {
            throw new ArgumentException("Slack charts require one to twelve series, and a pie chart exactly one.", nameof(chart));
        }
        var maximumPoints = chart.Kind == SlackChartKind.Pie ? 12 : 20;
        foreach (var series in chart.Series) {
            if (series.Points.Count < 1 || series.Points.Count > maximumPoints ||
                series.Points.Any(static point => point is null)) {
                throw new ArgumentException(
                    $"This Slack chart requires one to {maximumPoints} values in every series.", nameof(chart));
            }
            foreach (var point in series.Points) {
                ValidateLabel(point.Label, 20, "Slack chart labels");
                if (double.IsNaN(point.Value) || double.IsInfinity(point.Value) ||
                    chart.Kind == SlackChartKind.Pie && point.Value <= 0) {
                    throw new ArgumentException(
                        "Slack chart values must be finite, and pie slices larger than zero.", nameof(chart));
                }
            }
        }
        if (chart.Kind == SlackChartKind.Pie) {
            if (chart.XAxisTitle is not null || chart.YAxisTitle is not null) {
                throw new ArgumentException("Slack pie charts have no axis titles.", nameof(chart));
            }
            return;
        }
        if (chart.XAxisTitle is not null) {
            ValidateLabel(chart.XAxisTitle, 50, "Slack chart axis titles");
        }
        if (chart.YAxisTitle is not null) {
            ValidateLabel(chart.YAxisTitle, 50, "Slack chart axis titles");
        }
        foreach (var series in chart.Series) {
            ValidateLabel(series.Name, 20, "Slack chart series names");
        }
        if (chart.Series.Select(static series => series.Name).Distinct(StringComparer.Ordinal).Count() != chart.Series.Count) {
            throw new ArgumentException("Slack chart series names must be unique.", nameof(chart));
        }
        var categories = new HashSet<string>(
            chart.Series[0].Points.Select(static point => point.Label), StringComparer.Ordinal);
        if (chart.Series.Any(series => series.Points.Count != categories.Count ||
            !categories.SetEquals(series.Points.Select(static point => point.Label)))) {
            throw new ArgumentException("Every Slack chart series requires the same labels, each used once.", nameof(chart));
        }
    }

    private static void ValidateOptions(IList<SlackOption> options, int maximum, bool allowUrl, string label) {
        if (options.Count < 1 || options.Count > maximum || options.Any(static option => option is null)) {
            throw new ArgumentException($"{label} require one to {maximum} options.", nameof(options));
        }
        foreach (var option in options) {
            ValidateLabel(option.Text, 75, "Slack option texts");
            ValidateLabel(option.Value, 150, "Slack option values");
            if (option.Description is not null) {
                ValidateLabel(option.Description, 75, "Slack option descriptions");
            }
            if (option.Url is not null && (!allowUrl || !option.Url.IsAbsoluteUri ||
                option.Url.Scheme != Uri.UriSchemeHttps || option.Url.AbsoluteUri.Length > 3000)) {
                throw new ArgumentException(
                    "Slack option addresses work only in overflow menus and must be absolute HTTPS URIs of at most 3000 characters.",
                    nameof(options));
            }
        }
        if (options.Select(static option => option.Value).Distinct(StringComparer.Ordinal).Count() != options.Count) {
            throw new ArgumentException("Slack option values must be unique.", nameof(options));
        }
    }

    private static void ValidateInitialValues(IList<string> values, IList<SlackOption>? options, bool multiple) {
        if (!multiple && values.Count > 1) {
            throw new ArgumentException("This Slack element accepts one initial value.", nameof(values));
        }
        if (values.Any(string.IsNullOrWhiteSpace) ||
            options is not null && values.Any(value => options.All(option => option.Value != value))) {
            throw new ArgumentException("Slack initial values must match the value of an option.", nameof(values));
        }
    }

    private static void ValidateInteractive(SlackInteractiveElement element, string? placeholder = null) {
        ValidateIdentifier(element.ActionId, 255, "Slack action identifiers");
        if (placeholder is not null) {
            ValidateLabel(placeholder, 150, "Slack placeholders");
        }
        if (element.Confirm is { } dialog) {
            ValidateLabel(dialog.Title, 100, "Slack confirmation titles");
            ValidateLabel(dialog.Text, 300, "Slack confirmation texts");
            ValidateLabel(dialog.Confirm, 30, "Slack confirmation buttons");
            ValidateLabel(dialog.Deny, 30, "Slack confirmation buttons");
        }
    }

    private static void ValidateLabel(string? value, int maximumLength, string label) {
        if (string.IsNullOrWhiteSpace(value) || value!.Length > maximumLength) {
            throw new ArgumentException($"{label} must contain between 1 and {maximumLength} characters.", nameof(value));
        }
    }

    private enum ElementPlace {
        Section,
        Actions,
        Input
    }

    private static void ValidateElement(SlackBlockElement element, ElementPlace place) {
        if (element is null) {
            throw new ArgumentException("Slack element collections cannot contain null values.", nameof(element));
        }
        if (element is SlackSelectElement select) {
            ValidateInteractive(select, select.Placeholder);
            var isStatic = select.Source == SlackSelectSource.Options;
            if (isStatic) {
                ValidateOptions(select.Options, 100, allowUrl: false, "Slack select menus");
            } else if (select.Options.Count > 0) {
                throw new ArgumentException("Slack menus for people and channels cannot list options.", nameof(element));
            }
            ValidateInitialValues(select.InitialValues, isStatic ? select.Options : null, select.Multiple);
            if (select.MaximumSelected is not null && (!select.Multiple || select.MaximumSelected < 1)) {
                throw new ArgumentException(
                    "A Slack selection limit must be positive and requires a menu with multiple choices.", nameof(element));
            }
            return;
        }
        if (element is SlackOverflowElement overflow && place != ElementPlace.Input) {
            ValidateInteractive(overflow);
            ValidateOptions(overflow.Options, 5, allowUrl: true, "Slack overflow menus");
            return;
        }
        if (element is SlackChoicesElement choices) {
            ValidateInteractive(choices);
            ValidateOptions(choices.Options, 10, allowUrl: false, "Slack checkbox and radio button lists");
            ValidateInitialValues(choices.InitialValues, choices.Options, choices.Multiple);
            return;
        }
        if (element is SlackDatePickerElement picker) {
            ValidateInteractive(picker, picker.Placeholder);
            if (picker.Kind == SlackDatePickerKind.DateTime && (place == ElementPlace.Section || picker.Placeholder is not null)) {
                throw new ArgumentException(
                    "Slack date and time pickers cannot stand next to a section and have no placeholder.", nameof(element));
            }
            return;
        }
        if (element is SlackButtonElement button) {
            ValidateInteractive(button);
            if (place == ElementPlace.Input) {
                throw new ArgumentException("Slack input blocks require an input-capable element.", nameof(element));
            }
            ValidatePlainText(button.Text, 75, "Slack button text");
            if (button.Value?.Length > 2000 || button.Value?.Any(char.IsControl) == true ||
                button.AccessibilityLabel?.Length > 75 || button.AccessibilityLabel?.Any(char.IsControl) == true) {
                throw new ArgumentException("Slack button value or accessibility label exceeds provider limits.", nameof(element));
            }
            if (button.Url is not null && (!button.Url.IsAbsoluteUri ||
                !string.Equals(button.Url.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) ||
                button.Url.AbsoluteUri.Length > 3000)) {
                throw new ArgumentException("Slack button URLs must be absolute HTTPS URIs of at most 3000 characters.", nameof(element));
            }
            if (button.Style is < SlackButtonStyle.Default or > SlackButtonStyle.Danger) {
                throw new ArgumentException("Slack button style is invalid.", nameof(element));
            }
            return;
        }
        if (element is SlackPlainTextInputElement input && place == ElementPlace.Input) {
            ValidateIdentifier(input.ActionId, 255, "Slack input action identifiers");
            if (input.InitialValue?.Length > 3000 || input.MinimumLength is < 0 or > 3000 ||
                input.MaximumLength is < 1 or > 3000 || input.MinimumLength is not null &&
                input.MaximumLength is not null && input.MinimumLength > input.MaximumLength) {
                throw new ArgumentException("Slack plain-text input length settings are invalid.", nameof(element));
            }
            if (input.Placeholder is not null) {
                ValidatePlainText(input.Placeholder, 150, "Slack input placeholders");
            }
            return;
        }
        throw new ArgumentException($"Slack does not support '{element.GetType().Name}' in this place.", nameof(element));
    }

    private static void ValidatePlainText(SlackTextObject text, int maximumLength, string label) {
        if (text is null || text.Style != SlackTextStyle.PlainText) {
            throw new ArgumentException($"{label} must use a plain-text object.", nameof(text));
        }
        ValidateText(text, maximumLength, label);
    }

    private static void ValidateIdentifier(string? value, int maximumLength, string label) {
        if (string.IsNullOrWhiteSpace(value) || value!.Length > maximumLength || value.Any(char.IsControl)) {
            throw new ArgumentException($"{label} must contain bounded non-control text.", nameof(value));
        }
    }

    private static void ValidateText(SlackTextObject text, int maximumLength, string label) {
        if (text.Style is not SlackTextStyle.PlainText and not SlackTextStyle.Markdown) {
            throw new ArgumentException("Slack text objects must use a supported text style.", nameof(text));
        }
        if (string.IsNullOrEmpty(text.Text) || text.Text.Length > maximumLength) {
            throw new ArgumentException($"{label} must contain between 1 and {maximumLength} characters.", nameof(text));
        }
        if (text.Style == SlackTextStyle.Markdown && text.Emoji is not null) {
            throw new ArgumentException("Slack mrkdwn text cannot set the plain-text emoji option.", nameof(text));
        }
        if (text.Style == SlackTextStyle.PlainText && text.Verbatim is not null) {
            throw new ArgumentException("Slack plain text cannot set the mrkdwn verbatim option.", nameof(text));
        }
    }

    private static bool IsTimestamp(string? timestamp) {
        if (string.IsNullOrWhiteSpace(timestamp) || timestamp!.Length > 32) {
            return false;
        }

        var decimalPointSeen = false;
        foreach (var character in timestamp) {
            if (character == '.' && !decimalPointSeen) {
                decimalPointSeen = true;
                continue;
            }
            if (character is < '0' or > '9') {
                return false;
            }
        }
        return decimalPointSeen && timestamp[0] != '.' && timestamp[timestamp.Length - 1] != '.';
    }
}
