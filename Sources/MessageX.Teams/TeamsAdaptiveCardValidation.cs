using System.Text.RegularExpressions;

namespace MessageX.Teams;

internal static class TeamsAdaptiveCardValidation {
    private const int MaximumNestingDepth = 32;
    private static readonly Regex ColumnWidth = new(
        "^(auto|stretch|[0-9]+(\\.[0-9]+)?|[0-9]+px)$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    public static void Validate(TeamsAdaptiveCard card) => ValidateCard(card, new HashSet<object>(), 0);

    /// <summary>Tables need schema 1.5. Everything else works on older Teams clients that stop at 1.2.</summary>
    public static string RequiredVersion(TeamsAdaptiveCard card) =>
        card.Body.Any(ContainsTable) || card.Actions.Any(ContainsTable) ? "1.5" : "1.2";

    private static bool ContainsTable(TeamsAdaptiveCardElement element) => element switch {
        TeamsAdaptiveTable => true,
        TeamsAdaptiveContainer container => container.Items.Any(ContainsTable),
        TeamsAdaptiveColumnSet columnSet => columnSet.Columns.Any(ContainsTable),
        TeamsAdaptiveColumn column => column.Items.Any(ContainsTable),
        TeamsAdaptiveActionSet actionSet => actionSet.Actions.Any(ContainsTable),
        _ => false
    };

    private static bool ContainsTable(TeamsAdaptiveAction action) =>
        action is TeamsAdaptiveShowCardAction show && RequiredVersion(show.Card) == "1.5";

    private static void ValidateCard(TeamsAdaptiveCard? card, HashSet<object> active, int depth) {
        if (card is null) {
            throw new ArgumentException("An Adaptive Card is required.", nameof(card));
        }
        Enter(card, active, depth);
        ValidateSelectAction(card.SelectAction, active, depth);
        ValidateBackground(card.BackgroundImage);
        ValidateSize(card.MinimumHeight);
        foreach (var mention in card.Mentions) {
            if (mention is null || string.IsNullOrWhiteSpace(mention.Text) || string.IsNullOrWhiteSpace(mention.UserId)) {
                throw new ArgumentException("A Teams mention requires text and a user identifier.");
            }
        }
        ValidateActions(card.Actions, active, depth);
        ValidateElements(card.Body, active, depth);
        active.Remove(card);
    }

    private static void ValidateElements(IEnumerable<TeamsAdaptiveCardElement> elements, HashSet<object> active, int depth) {
        foreach (var element in elements) {
            ValidateElement(element, active, depth + 1);
        }
    }

    private static void ValidateElement(TeamsAdaptiveCardElement element, HashSet<object> active, int depth) {
        Enter(element, active, depth);
        switch (element) {
            case TeamsAdaptiveImage image:
                if (image.InlineData is null) {
                    RequireHttps(image.Url, "Teams images");
                }
                ValidateSize(image.Width);
                ValidateSize(image.PixelHeight);
                ValidateSelectAction(image.SelectAction, active, depth);
                break;
            case TeamsAdaptiveImageSet imageSet:
                ValidateElements(imageSet.Images, active, depth);
                break;
            case TeamsAdaptiveMedia media:
                if (media.Sources.Count == 0 || media.Sources.Any(static source =>
                    source is null || string.IsNullOrWhiteSpace(source.MimeType))) {
                    throw new ArgumentException("Teams media requires at least one source with a media type.");
                }
                foreach (var source in media.Sources) {
                    RequireHttps(source.Url, "Teams media sources");
                }
                if (media.PosterUrl is not null) {
                    RequireHttps(media.PosterUrl, "Teams media posters");
                }
                break;
            case TeamsAdaptiveActionSet actionSet:
                ValidateActions(actionSet.Actions, active, depth);
                break;
            case TeamsAdaptiveContainer container:
                ValidateSize(container.MinimumHeight);
                ValidateBackground(container.BackgroundImage);
                ValidateSelectAction(container.SelectAction, active, depth);
                ValidateElements(container.Items, active, depth);
                break;
            case TeamsAdaptiveColumnSet columnSet:
                ValidateSize(columnSet.MinimumHeight);
                ValidateSelectAction(columnSet.SelectAction, active, depth);
                ValidateElements(columnSet.Columns, active, depth);
                break;
            case TeamsAdaptiveColumn column:
                if (!string.IsNullOrWhiteSpace(column.Width) && !ColumnWidth.IsMatch(column.Width!)) {
                    throw new ArgumentException("Teams column width must be auto, stretch, a weight such as 2, or pixels such as 50px.");
                }
                ValidateSize(column.MinimumHeight);
                ValidateSelectAction(column.SelectAction, active, depth);
                ValidateElements(column.Items, active, depth);
                break;
            case TeamsAdaptiveTable table:
                ValidateTable(table, active, depth);
                break;
        }
        active.Remove(element);
    }

    private static void ValidateTable(TeamsAdaptiveTable table, HashSet<object> active, int depth) {
        if (table.Rows.Count == 0 || table.Rows.Any(static row => row is null || row.Cells.Count == 0)) {
            throw new ArgumentException("A Teams table requires at least one row, and every row requires a cell.");
        }
        if (table.ColumnWidths.Any(static width => width < 1)) {
            throw new ArgumentException("Teams table column widths must be positive.");
        }
        foreach (var cell in table.Rows.SelectMany(static row => row.Cells)) {
            if (cell is null) {
                throw new ArgumentException("Teams table cells cannot be null.");
            }
            ValidateElements(cell.Items, active, depth);
        }
    }

    private static void ValidateActions(IEnumerable<TeamsAdaptiveAction> actions, HashSet<object> active, int depth) {
        foreach (var action in actions) {
            if (action is null) {
                throw new ArgumentException("Teams card actions cannot be null.");
            }
            if (string.IsNullOrWhiteSpace(action.Title) && action.IconUrl is null) {
                throw new ArgumentException("Teams card buttons require a title or an icon.");
            }
            ValidateAction(action, active, depth);
        }
    }

    private static void ValidateSelectAction(TeamsAdaptiveAction? action, HashSet<object> active, int depth) {
        if (action is TeamsAdaptiveShowCardAction) {
            throw new ArgumentException("A show-card action can only be used as a button.");
        }
        if (action is not null) {
            ValidateAction(action, active, depth);
        }
    }

    private static void ValidateAction(TeamsAdaptiveAction action, HashSet<object> active, int depth) {
        if (action.IconUrl is not null) {
            RequireHttps(action.IconUrl, "Teams button icons");
        }
        switch (action) {
            case TeamsAdaptiveOpenUrlAction open:
                RequireHttps(open.Url, "Teams links");
                break;
            case TeamsAdaptiveToggleVisibilityAction toggle:
                if (toggle.TargetElementIds.Count == 0 || toggle.TargetElementIds.Any(string.IsNullOrWhiteSpace)) {
                    throw new ArgumentException("A toggle action requires the identifiers of the elements to show or hide.");
                }
                break;
            case TeamsAdaptiveShowCardAction show:
                ValidateCard(show.Card, active, depth + 1);
                break;
        }
    }

    private static void ValidateBackground(TeamsAdaptiveBackgroundImage? image) {
        if (image is not null) {
            RequireHttps(image.Url, "Teams background images");
        }
    }

    private static void ValidateSize(int? pixels) {
        if (pixels < 1) {
            throw new ArgumentException("Teams card sizes must be positive pixel values.");
        }
    }

    private static void RequireHttps(Uri? uri, string subject) {
        if (uri is null || !uri.IsAbsoluteUri || uri.Scheme != Uri.UriSchemeHttps) {
            throw new ArgumentException(subject + " require an absolute HTTPS address.");
        }
    }

    private static void Enter(object item, HashSet<object> active, int depth) {
        if (item is null) {
            throw new ArgumentException("Adaptive Card elements cannot be null.");
        }
        if (depth > MaximumNestingDepth || !active.Add(item)) {
            throw new ArgumentException("Adaptive Card elements exceed the nesting limit or contain a cycle.");
        }
    }
}
