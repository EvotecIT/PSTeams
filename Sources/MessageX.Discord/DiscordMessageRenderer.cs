using System.Text.Encodings.Web;
using System.Text.Json;

namespace MessageX.Discord;

internal static class DiscordMessageRenderer {
    // The default encoder writes every non-Latin letter as six characters, which can double or triple a payload.
    private static readonly JsonSerializerOptions Options = new() {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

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
            payload["components"] = RenderComponents(message.Components);
        }
        if (target.DeliveryMethod == DiscordDeliveryMethod.IncomingWebhook) {
            AddOptional(payload, "username", string.IsNullOrWhiteSpace(message.WebhookUsername) ? null : message.WebhookUsername);
            AddOptional(payload, "avatar_url", message.WebhookAvatarUrl?.AbsoluteUri);
        }
        return payload;
    }

    internal static object[] RenderComponents(IEnumerable<DiscordActionRow> rows) {
        return rows.Select(row => (object)new Dictionary<string, object?> {
            ["type"] = row.Type,
            ["components"] = row.Components.Select(RenderComponent).ToArray()
        }).ToArray();
    }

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

    private static Dictionary<string, object?> RenderComponent(DiscordInteractiveComponent component) {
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
