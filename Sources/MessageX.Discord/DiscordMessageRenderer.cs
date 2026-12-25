using System.Text.Encodings.Web;
using System.Text.Json;

namespace MessageX.Discord;

internal static class DiscordMessageRenderer {
    // The default encoder writes every non-Latin letter as six characters, which can double or triple a payload.
    private static readonly JsonSerializerOptions Options = new() {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /// <summary>Discord's IS_COMPONENTS_V2 message flag.</summary>
    private const int LayoutFlag = 1 << 15;

    /// <summary>Discord's SUPPRESS_NOTIFICATIONS message flag.</summary>
    private const int SilentFlag = 1 << 12;

    public static string Render(DiscordMessageRequest message, DiscordMessageTarget target) {
        DiscordMessageValidator.Validate(message, target);
        return JsonSerializer.Serialize(CreatePayload(message, target), Options);
    }

    public static string RenderUpdate(DiscordMessageRequest message, DiscordMessageTarget target) {
        DiscordMessageValidator.Validate(message, target);
        if (message.Attachments.Count > 0) {
            throw new ArgumentException(
                "Discord message updates do not accept attachments until retained attachment ownership is supplied.",
                nameof(message));
        }
        if (message.TextToSpeech || !string.IsNullOrWhiteSpace(message.Nonce) || message.EnforceNonce ||
            !string.IsNullOrWhiteSpace(message.ReplyToMessageId) ||
            !string.IsNullOrWhiteSpace(message.WebhookUsername) || message.WebhookAvatarUrl is not null) {
            throw new ArgumentException(
                "Discord message updates do not accept send-only message options.",
                nameof(message));
        }
        if (message.Silent) {
            throw new ArgumentException("Discord updates never notify people, so they do not accept Silent.", nameof(message));
        }
        if (message.Poll is not null) {
            throw new ArgumentException("Discord does not allow polls in message updates.", nameof(message));
        }
        if (message.ForumPost is not null) {
            throw new ArgumentException("A Discord update changes the message, not the forum post.", nameof(message));
        }

        var payload = CreatePayload(message, target);
        // Discord PATCH retains omitted fields. Emit both mutable fields so
        // lifecycle updates replace prior content instead of merging with it.
        payload["content"] = string.IsNullOrWhiteSpace(message.Content) ? null : message.Content;
        if (!payload.ContainsKey("embeds")) {
            payload["embeds"] = Array.Empty<object>();
        }
        if (!payload.ContainsKey("components")) {
            payload["components"] = Array.Empty<object>();
        }
        payload.Remove("tts");
        payload.Remove("nonce");
        payload.Remove("enforce_nonce");
        payload.Remove("message_reference");
        payload.Remove("username");
        payload.Remove("avatar_url");
        return JsonSerializer.Serialize(payload, Options);
    }

    public static Dictionary<string, object?> CreatePayload(
        DiscordMessageRequest message,
        DiscordMessageTarget target) {
        DiscordMessageValidator.Validate(message, target);
        var payload = new Dictionary<string, object?>();
        AddOptional(payload, "content", string.IsNullOrWhiteSpace(message.Content) ? null : message.Content);
        if (message.TextToSpeech) {
            payload["tts"] = true;
        }
        if (target.DeliveryMethod != DiscordDeliveryMethod.IncomingWebhook) {
            AddOptional(payload, "nonce", string.IsNullOrWhiteSpace(message.Nonce) ? null : message.Nonce);
            if (message.EnforceNonce) {
                payload["enforce_nonce"] = true;
            }
        }
        payload["allowed_mentions"] = RenderAllowedMentions(message.AllowedMentions);
        if (message.Embeds.Count > 0) {
            payload["embeds"] = message.Embeds.Select(embed => RenderEmbed(embed, message.Attachments)).ToArray();
        }
        if (!string.IsNullOrWhiteSpace(message.ReplyToMessageId)) {
            payload["message_reference"] = new Dictionary<string, object?> {
                ["message_id"] = DiscordSnowflake.Normalize(message.ReplyToMessageId, nameof(message.ReplyToMessageId)),
                ["fail_if_not_exists"] = message.FailIfReplyMissing
            };
        }
        if (message.Attachments.Count > 0) {
            payload["attachments"] = message.Attachments.Select((attachment, index) => {
                var item = new Dictionary<string, object?> {
                    ["id"] = index,
                    ["filename"] = attachment.FileName
                };
                AddOptional(item, "description", attachment.Description);
                return item;
            }).ToArray();
        }
        if (message.Components.Count > 0) {
            payload["components"] = message.Components
                .Select(component => RenderComponent(component, message.Attachments)).ToArray();
        }
        if (message.Poll is not null) {
            payload["poll"] = RenderPoll(message.Poll);
        }
        if (message.UsesLayout || message.Silent) {
            payload["flags"] = (message.UsesLayout ? LayoutFlag : 0) | (message.Silent ? SilentFlag : 0);
        }
        if (target.DeliveryMethod == DiscordDeliveryMethod.IncomingWebhook) {
            AddOptional(payload, "username", string.IsNullOrWhiteSpace(message.WebhookUsername) ? null : message.WebhookUsername);
            AddOptional(payload, "avatar_url", message.WebhookAvatarUrl?.AbsoluteUri);
        }
        if (message.ForumPost is not { } post) {
            return payload;
        }
        // Webhooks take the title next to the message. Bots create the thread and put the message inside it.
        var isWebhook = target.DeliveryMethod == DiscordDeliveryMethod.IncomingWebhook;
        var root = isWebhook ? payload : new Dictionary<string, object?> { ["message"] = payload };
        root[isWebhook ? "thread_name" : "name"] = post.Title;
        AddOptional(root, "auto_archive_duration", post.AutoArchiveMinutes);
        if (post.TagIds.Count > 0) {
            root["applied_tags"] = post.TagIds.Select(static id => DiscordSnowflake.Normalize(id, "TagIds")).ToArray();
        }
        return root;
    }

    private static Dictionary<string, object?> RenderPoll(DiscordPoll poll) => new() {
        ["question"] = new Dictionary<string, object?> { ["text"] = poll.Question },
        ["answers"] = poll.Answers.Select(static answer => {
            var media = new Dictionary<string, object?> { ["text"] = answer.Text };
            if (!string.IsNullOrWhiteSpace(answer.Emoji)) {
                var emoji = DiscordReaction.Normalize(answer.Emoji);
                var colon = emoji.LastIndexOf(':');
                media["emoji"] = colon < 0
                    ? new Dictionary<string, object?> { ["name"] = emoji }
                    : new Dictionary<string, object?> { ["id"] = emoji.Substring(colon + 1) };
            }
            return new Dictionary<string, object?> { ["poll_media"] = media };
        }).ToArray(),
        ["duration"] = poll.DurationHours,
        ["allow_multiselect"] = poll.AllowMultiple
    };

    internal static object[] RenderInputs(IEnumerable<DiscordTextInput> inputs) {
        return inputs.Select(input => {
            var label = new Dictionary<string, object?> {
                ["type"] = 18,
                ["label"] = input.Label,
                ["component"] = RenderTextInput(input)
            };
            AddOptional(label, "description", input.Description);
            return (object)label;
        }).ToArray();
    }

    private static Dictionary<string, object?> RenderTextInput(DiscordTextInput textInput) {
        var payload = new Dictionary<string, object?> {
            ["type"] = textInput.Type,
            ["custom_id"] = textInput.CustomId,
            ["style"] = (int)textInput.Style,
            ["required"] = textInput.Required
        };
        AddOptional(payload, "min_length", textInput.MinimumLength);
        AddOptional(payload, "max_length", textInput.MaximumLength);
        AddOptional(payload, "value", textInput.Value);
        AddOptional(payload, "placeholder", textInput.Placeholder);
        return payload;
    }

    private static Dictionary<string, object?> RenderComponent(
        DiscordComponent component,
        IList<DiscordAttachment> attachments) {
        var payload = new Dictionary<string, object?> { ["type"] = component.Type };
        switch (component) {
            case DiscordInteractiveComponent interactive:
                return RenderInteractive(interactive);
            case DiscordActionRow row:
                payload["components"] = row.Components.Select(RenderInteractive).ToArray();
                break;
            case DiscordTextDisplay text:
                payload["content"] = text.Content;
                break;
            case DiscordSection section:
                payload["components"] = section.Texts.Select(text => RenderComponent(text, attachments)).ToArray();
                if (section.Button is not null) {
                    payload["accessory"] = RenderInteractive(section.Button);
                } else {
                    var thumbnail = RenderMediaItem(section.Thumbnail!, attachments);
                    thumbnail["type"] = 11;
                    payload["accessory"] = thumbnail;
                }
                break;
            case DiscordMediaGallery gallery:
                payload["items"] = gallery.Items.Select(item => RenderMediaItem(item, attachments)).ToArray();
                break;
            case DiscordFileDisplay file:
                payload["file"] = new Dictionary<string, object?> {
                    ["url"] = "attachment://" +
                        (DiscordAttachmentReferenceResolver.Find(file.FileName, attachments)?.FileName ?? file.FileName)
                };
                AddOptional(payload, "spoiler", file.Spoiler ? true : null);
                break;
            case DiscordSeparator separator:
                payload["divider"] = !separator.HideLine;
                payload["spacing"] = separator.Large ? 2 : 1;
                break;
            case DiscordContainer container:
                payload["components"] = container.Components.Select(child => RenderComponent(child, attachments)).ToArray();
                AddOptional(payload, "accent_color", container.AccentColor);
                AddOptional(payload, "spoiler", container.Spoiler ? true : null);
                break;
            default:
                throw new ArgumentException(
                    $"Unsupported Discord component type '{component.GetType().Name}'.", nameof(component));
        }
        return payload;
    }

    private static Dictionary<string, object?> RenderMediaItem(
        DiscordMediaItem item,
        IEnumerable<DiscordAttachment> attachments) {
        var payload = new Dictionary<string, object?> {
            ["media"] = new Dictionary<string, object?> { ["url"] = RenderMediaUri(item.Url, attachments) }
        };
        AddOptional(payload, "description", item.Description);
        AddOptional(payload, "spoiler", item.Spoiler ? true : null);
        return payload;
    }

    private static Dictionary<string, object?> RenderInteractive(DiscordInteractiveComponent component) {
        if (component is DiscordButton button) {
            var payload = new Dictionary<string, object?> {
                ["type"] = button.Type,
                ["style"] = (int)button.Style,
                ["disabled"] = button.Disabled
            };
            AddOptional(payload, "custom_id", button.CustomId);
            AddOptional(payload, "label", button.Label);
            AddOptional(payload, "url", button.Url?.AbsoluteUri);
            return payload;
        }
        if (component is DiscordStringSelect select) {
            var payload = new Dictionary<string, object?> {
                ["type"] = select.Type,
                ["custom_id"] = select.CustomId,
                ["options"] = select.Options.Select(option => {
                    var item = new Dictionary<string, object?> {
                        ["label"] = option.Label,
                        ["value"] = option.Value,
                        ["default"] = option.Default
                    };
                    AddOptional(item, "description", option.Description);
                    return item;
                }).ToArray(),
                ["min_values"] = select.MinimumValues,
                ["max_values"] = select.MaximumValues,
                ["disabled"] = select.Disabled
            };
            AddOptional(payload, "placeholder", select.Placeholder);
            return payload;
        }
        if (component is DiscordEntitySelect entity) {
            var payload = new Dictionary<string, object?> {
                ["type"] = entity.Type,
                ["custom_id"] = entity.CustomId,
                ["min_values"] = entity.MinimumValues,
                ["max_values"] = entity.MaximumValues,
                ["disabled"] = entity.Disabled
            };
            AddOptional(payload, "placeholder", entity.Placeholder);
            return payload;
        }
        throw new ArgumentException($"Unsupported Discord component type '{component.GetType().Name}'.", nameof(component));
    }

    private static Dictionary<string, object?> RenderAllowedMentions(DiscordAllowedMentions mentions) {
        var parse = new List<string>();
        if (mentions.ParseUsers) {
            parse.Add("users");
        }
        if (mentions.ParseRoles) {
            parse.Add("roles");
        }
        if (mentions.ParseEveryone) {
            parse.Add("everyone");
        }
        var payload = new Dictionary<string, object?> {
            ["parse"] = parse.ToArray(),
            ["replied_user"] = mentions.RepliedUser
        };
        if (mentions.UserIds.Count > 0) {
            payload["users"] = mentions.UserIds.Select(id => DiscordSnowflake.Normalize(id, nameof(mentions.UserIds))).ToArray();
        }
        if (mentions.RoleIds.Count > 0) {
            payload["roles"] = mentions.RoleIds.Select(id => DiscordSnowflake.Normalize(id, nameof(mentions.RoleIds))).ToArray();
        }
        return payload;
    }

    private static Dictionary<string, object?> RenderEmbed(
        DiscordEmbed embed,
        IEnumerable<DiscordAttachment> attachments) {
        var payload = new Dictionary<string, object?>();
        AddOptional(payload, "title", embed.Title);
        AddOptional(payload, "description", embed.Description);
        AddOptional(payload, "url", embed.Url?.AbsoluteUri);
        AddOptional(payload, "color", embed.Color);
        AddOptional(payload, "timestamp", embed.Timestamp?.ToUniversalTime().ToString("O"));
        if (embed.Author is not null) {
            var author = new Dictionary<string, object?> { ["name"] = embed.Author.Name };
            AddOptional(author, "url", embed.Author.Url?.AbsoluteUri);
            AddOptional(author, "icon_url", RenderMediaUri(embed.Author.IconUrl, attachments));
            payload["author"] = author;
        }
        if (embed.Footer is not null) {
            var footer = new Dictionary<string, object?> { ["text"] = embed.Footer.Text };
            AddOptional(footer, "icon_url", RenderMediaUri(embed.Footer.IconUrl, attachments));
            payload["footer"] = footer;
        }
        if (embed.Image is not null) {
            payload["image"] = new Dictionary<string, object?> { ["url"] = RenderMediaUri(embed.Image.Url, attachments) };
        }
        if (embed.Thumbnail is not null) {
            payload["thumbnail"] = new Dictionary<string, object?> { ["url"] = RenderMediaUri(embed.Thumbnail.Url, attachments) };
        }
        if (embed.Fields.Count > 0) {
            payload["fields"] = embed.Fields.Select(field => new Dictionary<string, object?> {
                ["name"] = field.Name,
                ["value"] = field.Value,
                ["inline"] = field.Inline
            }).ToArray();
        }
        return payload;
    }

    private static string? RenderMediaUri(Uri? uri, IEnumerable<DiscordAttachment> attachments) {
        if (uri is null) {
            return null;
        }
        if (!string.Equals(uri.Scheme, "attachment", StringComparison.OrdinalIgnoreCase)) {
            return uri.AbsoluteUri;
        }

        if (DiscordAttachmentReferenceResolver.TryResolve(uri, attachments, out var attachment)) {
            return "attachment://" + attachment!.FileName;
        }
        return uri.OriginalString;
    }

    private static void AddOptional(Dictionary<string, object?> payload, string name, object? value) {
        if (value is not null) {
            payload[name] = value;
        }
    }
}
