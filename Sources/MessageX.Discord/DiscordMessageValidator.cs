namespace MessageX.Discord;

internal static class DiscordMessageValidator {
    public const int MaximumRequestBytes = 25 * 1024 * 1024;
    public const int MaximumAttachmentBytes = 20 * 1024 * 1024;

    public static void Validate(DiscordMessageRequest message, DiscordMessageTarget target) {
        if (message is null) {
            throw new ArgumentNullException(nameof(message));
        }
        ValidateTarget(target);
        if (string.IsNullOrWhiteSpace(message.Content) && message.Embeds.Count == 0 &&
            message.Attachments.Count == 0 && message.Components.Count == 0 && message.Poll is null) {
            throw new ArgumentException("A Discord message requires content, an embed, an attachment, components, or a poll.", nameof(message));
        }
        if (message.Content?.Length > 2000) {
            throw new ArgumentException("Discord message content cannot exceed 2000 characters.", nameof(message));
        }
        if (message.Embeds.Count > 10) {
            throw new ArgumentException("Discord messages cannot contain more than 10 embeds.", nameof(message));
        }
        if (message.Attachments.Count > 10) {
            throw new ArgumentException("Discord messages cannot contain more than 10 attachments.", nameof(message));
        }
        var attachmentFileNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var attachment in message.Attachments) {
            if (attachment is null) {
                throw new ArgumentException("Discord attachment collections cannot contain null values.", nameof(message));
            }
            if (!attachmentFileNames.Add(attachment.FileName)) {
                throw new ArgumentException("Discord attachment file names must be unique after spoiler normalization.", nameof(message));
            }
            if (attachment.Length > MaximumAttachmentBytes) {
                throw new ArgumentException(
                    $"Discord attachments cannot exceed the default {MaximumAttachmentBytes} byte per-file limit.",
                    nameof(message));
            }
        }
        if (message.Nonce?.Length > 25) {
            throw new ArgumentException("Discord nonces cannot exceed 25 characters.", nameof(message));
        }
        if (message.EnforceNonce && string.IsNullOrWhiteSpace(message.Nonce)) {
            throw new ArgumentException("Discord nonce enforcement requires a nonce.", nameof(message));
        }
        if (target.DeliveryMethod == DiscordDeliveryMethod.IncomingWebhook &&
            (!string.IsNullOrWhiteSpace(message.Nonce) || message.EnforceNonce)) {
            throw new ArgumentException("Discord nonce options require an authenticated bot target.", nameof(message));
        }
        if (!string.IsNullOrWhiteSpace(message.ReplyToMessageId)) {
            if (target.DeliveryMethod == DiscordDeliveryMethod.IncomingWebhook) {
                throw new ArgumentException("Discord incoming webhooks do not accept message reply references.", nameof(message));
            }
            DiscordSnowflake.Normalize(message.ReplyToMessageId, nameof(message.ReplyToMessageId));
        }
        if (message.WebhookUsername?.Length > 80) {
            throw new ArgumentException("Discord webhook usernames cannot exceed 80 characters.", nameof(message));
        }
        if (target.DeliveryMethod != DiscordDeliveryMethod.IncomingWebhook &&
            (!string.IsNullOrWhiteSpace(message.WebhookUsername) || message.WebhookAvatarUrl is not null)) {
            throw new ArgumentException("Discord webhook identity overrides require an incoming-webhook target.", nameof(message));
        }
        if (message.WebhookAvatarUrl is not null) {
            ValidateHttpsUri(message.WebhookAvatarUrl, "Discord webhook avatar URLs");
        }

        ValidateAllowedMentions(message.AllowedMentions);
        var totalEmbedCharacters = 0;
        foreach (var embed in message.Embeds) {
            totalEmbedCharacters += ValidateEmbed(embed);
        }
        ValidateAttachmentReferences(message);
        ValidateMessageComponents(message);
        ValidatePoll(message, target);
        ValidateForumPost(message, target);
        if (message.UsesLayout && message.Attachments.Count > 0 &&
            target.DeliveryMethod == DiscordDeliveryMethod.IncomingWebhook) {
            // Discord documents files as rejected for webhook messages with a layout.
            throw new ArgumentException(
                "Discord webhooks cannot send files with a layout. Use a bot, HTTPS addresses, or an embed.", nameof(message));
        }
        if (target.DeliveryMethod == DiscordDeliveryMethod.IncomingWebhook &&
            !target.SupportsInteractiveComponents &&
            Flatten(message.Components).OfType<DiscordInteractiveComponent>()
                .Any(component => component is not DiscordButton { Style: DiscordButtonStyle.Link })) {
            throw new ArgumentException(
                "Discord interactive components require a bot target or an application-owned interaction webhook.",
                nameof(message));
        }
        if (totalEmbedCharacters > 6000) {
            throw new ArgumentException("Discord embed text cannot exceed 6000 characters per message.", nameof(message));
        }
    }

    internal static void ValidateModal(DiscordModalRequest modal) {
        if (modal is null) {
            throw new ArgumentNullException(nameof(modal));
        }
        ValidateBoundedText(modal.CustomId, 100, "Discord modal custom identifiers");
        ValidateBoundedText(modal.Title, 45, "Discord modal titles");
        if (modal.Inputs.Count is < 1 or > 5 || modal.Inputs.Any(static input => input is null)) {
            throw new ArgumentException("Discord modals require one to five text inputs.", nameof(modal));
        }
        var customIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var input in modal.Inputs) {
            ValidateTextInput(input, customIds);
        }
    }

    private static void ValidateMessageComponents(DiscordMessageRequest message) {
        var customIds = new HashSet<string>(StringComparer.Ordinal);
        if (!message.UsesLayout) {
            if (message.Components.Count > 5) {
                throw new ArgumentException("Discord component layouts support up to five rows.", nameof(message));
            }
            foreach (var row in message.Components) {
                ValidateActionRow((DiscordActionRow)row, customIds);
            }
            return;
        }

        if (!string.IsNullOrWhiteSpace(message.Content) || message.Embeds.Count > 0) {
            throw new ArgumentException(
                "A Discord layout replaces content and embeds. Put the text into the layout.", nameof(message));
        }
        var usedFiles = new HashSet<DiscordAttachment>();
        foreach (var component in message.Components) {
            ValidateLayoutComponent(component, message, customIds, usedFiles, insideContainer: false);
        }
        var all = Flatten(message.Components).ToArray();
        // A picture next to a section is a component of its own for Discord.
        if (all.Length + all.OfType<DiscordSection>().Count(static section => section.Thumbnail is not null) > 40) {
            throw new ArgumentException("Discord layouts cannot contain more than 40 components.", nameof(message));
        }
        if (all.OfType<DiscordTextDisplay>().Sum(static text => text.Content.Length) > 4000) {
            throw new ArgumentException("Discord layouts cannot contain more than 4000 characters of text.", nameof(message));
        }
        if (message.Attachments.Any(file => !usedFiles.Contains(file))) {
            throw new ArgumentException(
                "Discord hides attachments that the layout does not show. Add a file or media component for each one.",
                nameof(message));
        }
    }

    private static void ValidateLayoutComponent(
        DiscordComponent component,
        DiscordMessageRequest message,
        HashSet<string> customIds,
        HashSet<DiscordAttachment> usedFiles,
        bool insideContainer) {
        switch (component) {
            case DiscordActionRow row:
                ValidateActionRow(row, customIds);
                break;
            case DiscordTextDisplay text:
                ValidateTextDisplay(text);
                break;
            case DiscordSection section:
                if (section.Texts.Count is < 1 or > 3 || (section.Button is null) == (section.Thumbnail is null)) {
                    throw new ArgumentException(
                        "A Discord section requires one to three texts and either a picture or a button.", nameof(component));
                }
                foreach (var text in section.Texts) {
                    ValidateTextDisplay(text);
                }
                if (section.Button is not null) {
                    ValidateButton(section.Button, customIds);
                } else {
                    ValidateMediaItem(section.Thumbnail!, message, usedFiles);
                }
                break;
            case DiscordMediaGallery gallery:
                if (gallery.Items.Count is < 1 or > 10) {
                    throw new ArgumentException("Discord galleries require one to ten items.", nameof(component));
                }
                foreach (var item in gallery.Items) {
                    ValidateMediaItem(item, message, usedFiles);
                }
                break;
            case DiscordFileDisplay display:
                var file = DiscordAttachmentReferenceResolver.Find(display.FileName, message.Attachments) ??
                    throw new ArgumentException("A Discord file component must name an attachment of the message.", nameof(component));
                UseFile(file, usedFiles);
                break;
            case DiscordSeparator:
                break;
            case DiscordContainer container when !insideContainer:
                if (container.Components.Count == 0 || container.AccentColor is < 0 or > 0xFFFFFF) {
                    throw new ArgumentException(
                        "A Discord container requires content, and its color must be a 24-bit RGB value.", nameof(component));
                }
                foreach (var child in container.Components) {
                    ValidateLayoutComponent(child, message, customIds, usedFiles, insideContainer: true);
                }
                break;
            default:
                throw new ArgumentException(component is null
                    ? "Discord layouts cannot contain null components."
                    : $"'{component.GetType().Name}' cannot stand at this place in a Discord layout.", nameof(component));
        }
    }

    private static void ValidateTextDisplay(DiscordTextDisplay text) {
        if (string.IsNullOrWhiteSpace(text?.Content)) {
            throw new ArgumentException("Discord layout text cannot be empty.", nameof(text));
        }
    }

    private static void ValidateMediaItem(
        DiscordMediaItem item,
        DiscordMessageRequest message,
        HashSet<DiscordAttachment> usedFiles) {
        ValidateMediaUri(item?.Url, "Discord layout media URLs");
        if (item!.Description?.Length > 1024) {
            throw new ArgumentException("Discord media descriptions cannot exceed 1024 characters.", nameof(item));
        }
        if (string.Equals(item.Url!.Scheme, "attachment", StringComparison.OrdinalIgnoreCase)) {
            if (!DiscordAttachmentReferenceResolver.TryResolve(item.Url, message.Attachments, out var file)) {
                throw new ArgumentException("Discord attachment URLs must reference a file in the same message.", nameof(item));
            }
            UseFile(file!, usedFiles);
        }
    }

    private static void UseFile(DiscordAttachment file, HashSet<DiscordAttachment> usedFiles) {
        if (!DiscordAttachmentReferenceResolver.IsSafeEmbedFileName(file.FileName)) {
            throw new ArgumentException(
                "Discord attachment URLs require ASCII alphanumeric file names using only underscores, hyphens, and periods.",
                nameof(file));
        }
        usedFiles.Add(file);
    }

    /// <summary>Lists every component, including those inside rows, sections, and containers.</summary>
    private static IEnumerable<DiscordComponent> Flatten(IEnumerable<DiscordComponent> components) {
        foreach (var component in components) {
            yield return component;
            var children = component switch {
                DiscordActionRow row => row.Components,
                DiscordSection section => section.Button is null
                    ? section.Texts
                    : section.Texts.Append<DiscordComponent>(section.Button),
                DiscordContainer container => Flatten(container.Components),
                _ => Enumerable.Empty<DiscordComponent>()
            };
            foreach (var child in children) {
                yield return child;
            }
        }
    }

    private static void ValidatePoll(DiscordMessageRequest message, DiscordMessageTarget target) {
        if (message.Poll is not { } poll) {
            return;
        }
        if (message.UsesLayout ||
            message.ForumPost is not null && target.DeliveryMethod != DiscordDeliveryMethod.IncomingWebhook) {
            throw new ArgumentException("Discord polls cannot be part of a layout or a bot's forum post.", nameof(message));
        }
        ValidateBoundedText(poll.Question, 300, "Discord poll questions");
        if (poll.Answers.Count is < 1 or > 10) {
            throw new ArgumentException("Discord polls require one to ten answers.", nameof(message));
        }
        foreach (var answer in poll.Answers) {
            ValidateBoundedText(answer?.Text, 55, "Discord poll answers");
            if (!string.IsNullOrWhiteSpace(answer!.Emoji)) {
                DiscordReaction.Normalize(answer.Emoji);
            }
        }
        if (poll.DurationHours is < 1 or > 768) {
            throw new ArgumentException("Discord polls stay open for 1 to 768 hours.", nameof(message));
        }
    }

    private static void ValidateForumPost(DiscordMessageRequest message, DiscordMessageTarget target) {
        if (message.ForumPost is not { } post) {
            return;
        }
        ValidateBoundedText(post.Title, 100, "Discord forum post titles");
        if (target.ThreadId is not null || target.SupportsInteractiveComponents ||
            target.DeliveryMethod is not (DiscordDeliveryMethod.IncomingWebhook or DiscordDeliveryMethod.BotChannel)) {
            throw new ArgumentException("A Discord forum post requires a forum channel or its webhook.", nameof(message));
        }
        if (post.TagIds.Count > 5) {
            throw new ArgumentException("Discord forum posts accept up to five tags.", nameof(message));
        }
        foreach (var tagId in post.TagIds) {
            DiscordSnowflake.Normalize(tagId, nameof(post.TagIds));
        }
        if (post.AutoArchiveMinutes is not (null or 60 or 1440 or 4320 or 10080)) {
            throw new ArgumentException("Discord hides inactive posts after 60, 1440, 4320, or 10080 minutes.", nameof(message));
        }
        if (target.DeliveryMethod == DiscordDeliveryMethod.IncomingWebhook) {
            if (post.AutoArchiveMinutes is not null) {
                throw new ArgumentException("Only bots can choose when Discord hides a forum post.", nameof(message));
            }
        } else if (message.TextToSpeech || message.EnforceNonce || !string.IsNullOrWhiteSpace(message.Nonce) ||
            !string.IsNullOrWhiteSpace(message.ReplyToMessageId)) {
            throw new ArgumentException(
                "Discord forum posts do not support replies, nonces, or text-to-speech.", nameof(message));
        }
    }

    private static void ValidateActionRow(DiscordActionRow row, HashSet<string> customIds) {
        if (row is null || row.Components.Count is < 1 or > 5 ||
            row.Components.Any(static component => component is null)) {
            throw new ArgumentException("Discord action rows require one to five components.", nameof(row));
        }
        if (row.Components.All(static component => component is DiscordButton)) {
            foreach (var button in row.Components.Cast<DiscordButton>()) {
                ValidateButton(button, customIds);
            }
            return;
        }
        if (row.Components.Count == 1 && row.Components[0] is DiscordStringSelect select) {
            ValidateStringSelect(select, customIds);
            return;
        }
        if (row.Components.Count == 1 && row.Components[0] is DiscordEntitySelect entity) {
            ValidateEntitySelect(entity, customIds);
            return;
        }
        throw new ArgumentException("Discord message rows must contain only buttons or one select menu.", nameof(row));
    }

    private static void ValidateEntitySelect(DiscordEntitySelect select, HashSet<string> customIds) {
        ValidateUniqueCustomId(select.CustomId, customIds, nameof(select));
        if (select.Placeholder is not null) {
            ValidateBoundedText(select.Placeholder, 150, "Discord select placeholders");
        }
        if (select.Kind is < DiscordEntitySelectKind.User or > DiscordEntitySelectKind.Channel ||
            select.MinimumValues < 0 || select.MaximumValues is < 1 or > 25 ||
            select.MinimumValues > select.MaximumValues) {
            throw new ArgumentException("Discord select kind or minimum and maximum values are invalid.", nameof(select));
        }
    }

    private static void ValidateButton(DiscordButton button, HashSet<string> customIds) {
        ValidateBoundedText(button.Label, 80, "Discord button labels");
        if (button.Style == DiscordButtonStyle.Link) {
            if (button.Url is null || !string.IsNullOrWhiteSpace(button.CustomId)) {
                throw new ArgumentException("Discord link buttons require a URL and cannot set a custom identifier.", nameof(button));
            }
            ValidateHttpsUri(button.Url, "Discord link button URLs", 512);
            return;
        }
        if (button.Style is < DiscordButtonStyle.Primary or > DiscordButtonStyle.Danger || button.Url is not null) {
            throw new ArgumentException("Discord interactive buttons require a supported non-link style.", nameof(button));
        }
        ValidateUniqueCustomId(button.CustomId, customIds, nameof(button));
    }

    private static void ValidateStringSelect(DiscordStringSelect select, HashSet<string> customIds) {
        ValidateUniqueCustomId(select.CustomId, customIds, nameof(select));
        if (select.Options.Count is < 1 or > 25 || select.Options.Any(static option => option is null)) {
            throw new ArgumentException("Discord string selects require one to twenty-five options.", nameof(select));
        }
        if (select.Placeholder is not null) {
            ValidateBoundedText(select.Placeholder, 150, "Discord select placeholders");
        }
        if (select.MinimumValues < 0 || select.MaximumValues < 1 ||
            select.MinimumValues > select.MaximumValues || select.MaximumValues > select.Options.Count) {
            throw new ArgumentException("Discord select minimum and maximum values are inconsistent.", nameof(select));
        }
        if (select.Options.Count(static option => option.Default) > select.MaximumValues) {
            throw new ArgumentException("Discord select defaults cannot exceed the maximum selected values.", nameof(select));
        }

        var values = new HashSet<string>(StringComparer.Ordinal);
        foreach (var option in select.Options) {
            ValidateBoundedText(option.Label, 100, "Discord select option labels");
            ValidateBoundedText(option.Value, 100, "Discord select option values");
            if (!values.Add(option.Value)) {
                throw new ArgumentException("Discord select option values must be unique.", nameof(select));
            }
            if (option.Description is not null) {
                ValidateBoundedText(option.Description, 100, "Discord select option descriptions");
            }
        }
    }

    private static void ValidateTextInput(DiscordTextInput input, HashSet<string> customIds) {
        ValidateUniqueCustomId(input.CustomId, customIds, nameof(input));
        ValidateBoundedText(input.Label, 45, "Discord text input labels");
        if (input.Description is not null) {
            ValidateBoundedText(input.Description, 100, "Discord text input descriptions");
        }
        if (input.Style is not DiscordTextInputStyle.Short and not DiscordTextInputStyle.Paragraph ||
            input.MinimumLength is < 0 or > 4000 || input.MaximumLength is < 1 or > 4000 ||
            input.MinimumLength is not null && input.MaximumLength is not null &&
            input.MinimumLength > input.MaximumLength) {
            throw new ArgumentException("Discord text input length or style settings are invalid.", nameof(input));
        }
        if (input.Value?.Length > 4000 || input.Placeholder?.Length > 100) {
            throw new ArgumentException("Discord text input value or placeholder exceeds provider limits.", nameof(input));
        }
    }

    private static void ValidateUniqueCustomId(string? value, HashSet<string> values, string parameterName) {
        ValidateBoundedText(value, 100, "Discord component custom identifiers");
        if (!values.Add(value!)) {
            throw new ArgumentException("Discord component custom identifiers must be unique within a payload.", parameterName);
        }
    }

    private static void ValidateBoundedText(string? value, int maximumLength, string label) {
        if (string.IsNullOrWhiteSpace(value) || value!.Length > maximumLength || value.Any(char.IsControl)) {
            throw new ArgumentException($"{label} must contain bounded non-control text.", nameof(value));
        }
    }

    private static void ValidateAttachmentReferences(DiscordMessageRequest message) {
        foreach (var embed in message.Embeds) {
            foreach (var uri in new[] {
                embed.Author?.IconUrl,
                embed.Footer?.IconUrl,
                embed.Image?.Url,
                embed.Thumbnail?.Url
            }) {
                if (uri is null || !string.Equals(uri.Scheme, "attachment", StringComparison.OrdinalIgnoreCase)) {
                    continue;
                }
                if (!DiscordAttachmentReferenceResolver.TryResolve(uri, message.Attachments, out var attachment)) {
                    throw new ArgumentException("Discord attachment URLs must reference a file in the same message.", nameof(message));
                }
                if (!DiscordAttachmentReferenceResolver.IsSafeEmbedFileName(attachment!.FileName)) {
                    throw new ArgumentException(
                        "Discord attachment URLs require ASCII alphanumeric file names using only underscores, hyphens, and periods.",
                        nameof(message));
                }
                if (!DiscordAttachmentReferenceResolver.IsSupportedEmbedFileName(attachment.FileName)) {
                    throw new ArgumentException(
                        "Discord embed attachments require a JPG, JPEG, PNG, WebP, or GIF file name.",
                        nameof(message));
                }
            }
        }
    }

    private static void ValidateTarget(DiscordMessageTarget target) {
        if (target is null) {
            throw new ArgumentNullException(nameof(target));
        }
        switch (target.DeliveryMethod) {
            case DiscordDeliveryMethod.IncomingWebhook:
                DiscordMessageTarget.ValidateWebhookUri(target.WebhookUri);
                break;
            case DiscordDeliveryMethod.BotChannel:
                DiscordSnowflake.Normalize(target.ChannelId, nameof(target.ChannelId));
                break;
            case DiscordDeliveryMethod.BotThread:
                DiscordSnowflake.Normalize(target.ChannelId, nameof(target.ChannelId));
                DiscordSnowflake.Normalize(target.ThreadId, nameof(target.ThreadId));
                if (!string.Equals(target.ChannelId, target.ThreadId, StringComparison.Ordinal)) {
                    throw new ArgumentException("Discord bot thread coordinates are inconsistent.", nameof(target));
                }
                break;
            case DiscordDeliveryMethod.BotDirectMessage:
                if (target.UserId is null) {
                    DiscordSnowflake.Normalize(target.ChannelId, nameof(target.ChannelId));
                }
                else {
                    DiscordSnowflake.Normalize(target.UserId, nameof(target.UserId));
                }
                break;
            default:
                throw new ArgumentException("Unsupported Discord delivery method.", nameof(target));
        }
    }

    private static void ValidateAllowedMentions(DiscordAllowedMentions mentions) {
        if (mentions is null) {
            throw new ArgumentException("A Discord allowed-mentions policy is required.", nameof(mentions));
        }
        if (mentions.UserIds.Count > 100 || mentions.RoleIds.Count > 100) {
            throw new ArgumentException("Discord allows at most 100 explicit users and 100 explicit roles in mention policy.", nameof(mentions));
        }
        if (mentions.ParseUsers && mentions.UserIds.Count > 0) {
            throw new ArgumentException("Discord user mention parsing cannot be combined with explicit user identifiers.", nameof(mentions));
        }
        if (mentions.ParseRoles && mentions.RoleIds.Count > 0) {
            throw new ArgumentException("Discord role mention parsing cannot be combined with explicit role identifiers.", nameof(mentions));
        }
        foreach (var userId in mentions.UserIds) {
            DiscordSnowflake.Normalize(userId, nameof(mentions.UserIds));
        }
        foreach (var roleId in mentions.RoleIds) {
            DiscordSnowflake.Normalize(roleId, nameof(mentions.RoleIds));
        }
    }

    private static int ValidateEmbed(DiscordEmbed embed) {
        if (embed is null) {
            throw new ArgumentException("Discord embed collections cannot contain null values.", nameof(embed));
        }
        if (!HasRenderableEmbedProperty(embed)) {
            throw new ArgumentException("Discord embeds require at least one renderable property.", nameof(embed));
        }
        if (embed.Title is not null && string.IsNullOrWhiteSpace(embed.Title)) {
            throw new ArgumentException("Discord embed titles cannot be empty or whitespace.", nameof(embed));
        }
        if (embed.Description is not null && string.IsNullOrWhiteSpace(embed.Description)) {
            throw new ArgumentException("Discord embed descriptions cannot be empty or whitespace.", nameof(embed));
        }
        if (embed.Title?.Length > 256) {
            throw new ArgumentException("Discord embed titles cannot exceed 256 characters.", nameof(embed));
        }
        if (embed.Description?.Length > 4096) {
            throw new ArgumentException("Discord embed descriptions cannot exceed 4096 characters.", nameof(embed));
        }
        if (embed.Color is < 0 or > 0xFFFFFF) {
            throw new ArgumentException("Discord embed colors must be a 24-bit RGB value.", nameof(embed));
        }
        if (embed.Url is not null) {
            ValidateHttpsUri(embed.Url, "Discord embed URLs");
        }
        if (embed.Author is not null) {
            if (string.IsNullOrWhiteSpace(embed.Author.Name) || embed.Author.Name.Length > 256) {
                throw new ArgumentException("Discord embed author names must contain 1 to 256 characters.", nameof(embed));
            }
            if (embed.Author.Url is not null) {
                ValidateHttpsUri(embed.Author.Url, "Discord embed author URLs");
            }
            if (embed.Author.IconUrl is not null) {
                ValidateMediaUri(embed.Author.IconUrl, "Discord embed author icon URLs");
            }
        }
        if (embed.Footer is not null) {
            if (string.IsNullOrWhiteSpace(embed.Footer.Text) || embed.Footer.Text.Length > 2048) {
                throw new ArgumentException("Discord embed footer text must contain 1 to 2048 characters.", nameof(embed));
            }
            if (embed.Footer.IconUrl is not null) {
                ValidateMediaUri(embed.Footer.IconUrl, "Discord embed footer icon URLs");
            }
        }
        if (embed.Image is not null) {
            ValidateMediaUri(embed.Image.Url, "Discord embed image URLs");
        }
        if (embed.Thumbnail is not null) {
            ValidateMediaUri(embed.Thumbnail.Url, "Discord embed thumbnail URLs");
        }
        if (embed.Fields.Count > 25) {
            throw new ArgumentException("Discord embeds cannot contain more than 25 fields.", nameof(embed));
        }

        var characters = embed.Title?.Length ?? 0;
        characters += embed.Description?.Length ?? 0;
        characters += embed.Author?.Name.Length ?? 0;
        characters += embed.Footer?.Text.Length ?? 0;
        foreach (var field in embed.Fields) {
            if (field is null || string.IsNullOrWhiteSpace(field.Name) || field.Name.Length > 256 ||
                string.IsNullOrWhiteSpace(field.Value) || field.Value.Length > 1024) {
                throw new ArgumentException(
                    "Discord embed fields require a 1-256 character name and 1-1024 character value.",
                    nameof(embed));
            }
            characters += field.Name.Length + field.Value.Length;
        }
        return characters;
    }

    private static bool HasRenderableEmbedProperty(DiscordEmbed embed) =>
        !string.IsNullOrWhiteSpace(embed.Title) ||
        !string.IsNullOrWhiteSpace(embed.Description) ||
        embed.Url is not null ||
        embed.Color is not null ||
        embed.Timestamp is not null ||
        embed.Author is not null ||
        embed.Footer is not null ||
        embed.Image is not null ||
        embed.Thumbnail is not null ||
        embed.Fields.Count > 0;

    private static void ValidateHttpsUri(Uri uri, string label, int? maximumLength = null) {
        if (!uri.IsAbsoluteUri || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) ||
            maximumLength is not null && uri.AbsoluteUri.Length > maximumLength.Value) {
            var lengthRequirement = maximumLength is null ? string.Empty : $" of at most {maximumLength.Value} characters";
            throw new ArgumentException($"{label} must use absolute HTTPS URIs{lengthRequirement}.", nameof(uri));
        }
    }

    private static void ValidateMediaUri(Uri? uri, string label) {
        if (uri is null || !uri.IsAbsoluteUri ||
            (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) &&
             !string.Equals(uri.Scheme, "attachment", StringComparison.OrdinalIgnoreCase))) {
            throw new ArgumentException($"{label} must use HTTPS or attachment URIs.", nameof(uri));
        }
    }
}
