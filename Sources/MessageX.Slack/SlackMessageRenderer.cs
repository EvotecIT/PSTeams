using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MessageX.Slack;

internal static class SlackMessageRenderer {
    // The default encoder writes every non-Latin letter as six characters, which can double or triple a payload.
    private static readonly JsonSerializerOptions Options = new() {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static string Render(SlackMessageRequest message, SlackMessageTarget target) =>
        JsonSerializer.Serialize(CreateSendPayload(message, target), Options);

    public static string RenderScheduled(SlackMessageRequest message, SlackMessageTarget target, DateTimeOffset sendAt) {
        var payload = CreateSendPayload(message, target);
        payload["post_at"] = sendAt.ToUnixTimeSeconds();
        return JsonSerializer.Serialize(payload, Options);
    }

    public static string RenderEphemeral(SlackMessageRequest message, SlackMessageTarget target, string userId) {
        if (message is { ReplyBroadcast: true } or { UnfurlLinks: not null } or { UnfurlMedia: not null }) {
            throw new ArgumentException(
                "Slack messages for one person do not accept reply broadcasts or link preview options.", nameof(message));
        }
        var payload = CreateSendPayload(message, target);
        payload["user"] = userId;
        return JsonSerializer.Serialize(payload, Options);
    }

    private static Dictionary<string, object?> CreateSendPayload(SlackMessageRequest message, SlackMessageTarget target) {
        SlackMessageValidator.Validate(message);
        ValidateTarget(target);

        var payload = CreateMessagePayload(message);
        if (target.DeliveryMethod == SlackDeliveryMethod.WebApi) {
            payload["channel"] = target.ConversationId;
        }
        if (!string.IsNullOrWhiteSpace(message.ThreadTimestamp)) {
            payload["thread_ts"] = message.ThreadTimestamp;
            if (message.ReplyBroadcast) {
                payload["reply_broadcast"] = true;
            }
        }
        if (message.UnfurlLinks is not null) {
            payload["unfurl_links"] = message.UnfurlLinks;
        }
        if (message.UnfurlMedia is not null) {
            payload["unfurl_media"] = message.UnfurlMedia;
        }

        return payload;
    }

    public static string RenderUpdate(SlackMessageRequest message, string conversationId, string timestamp) {
        SlackMessageValidator.Validate(message);
        SlackMessageTarget.ValidateConversationId(conversationId);
        if (SlackMessageValidator.ParseTimestamp(timestamp) is null) {
            throw new ArgumentException(
                "Slack message updates require a valid message timestamp.",
                nameof(timestamp));
        }
        if (!string.IsNullOrWhiteSpace(message.ThreadTimestamp) || message.ReplyBroadcast) {
            throw new ArgumentException(
                "Slack message updates use the persisted message reference and cannot change thread placement.",
                nameof(message));
        }
        if (message.UnfurlLinks is not null || message.UnfurlMedia is not null) {
            throw new ArgumentException(
                "Slack message updates do not accept send-only unfurl options.",
                nameof(message));
        }

        var payload = CreateMessagePayload(message);
        // Slack retains omitted fields during chat.update. Emit both mutable
        // fields so the request represents a replacement rather than a merge.
        if (!payload.ContainsKey("text")) {
            payload["text"] = string.Empty;
        }
        if (!payload.ContainsKey("blocks")) {
            payload["blocks"] = Array.Empty<object>();
        }
        payload["channel"] = conversationId;
        payload["ts"] = timestamp;
        return JsonSerializer.Serialize(payload, Options);
    }

    public static string RenderInteractionResponse(SlackInteractionResponseRequest response) {
        if (response is null) {
            throw new ArgumentNullException(nameof(response));
        }
        if (response.DeleteOriginal) {
            if (response.Message is not null || response.ReplaceOriginal) {
                throw new ArgumentException(
                    "Deleting an original Slack interaction response cannot include message content or replacement mode.",
                    nameof(response));
            }
            return JsonSerializer.Serialize(new Dictionary<string, object?> {
                ["delete_original"] = true
            }, Options);
        }
        if (response.Message is null) {
            throw new ArgumentException("A Slack interaction response requires message content.", nameof(response));
        }

        SlackMessageValidator.Validate(response.Message);
        if (!string.IsNullOrWhiteSpace(response.Message.ThreadTimestamp) ||
            response.Message.ReplyBroadcast ||
            response.Message.UnfurlLinks is not null ||
            response.Message.UnfurlMedia is not null) {
            throw new ArgumentException(
                "Slack interaction responses do not accept thread placement or send-only unfurl options.",
                nameof(response));
        }

        var payload = CreateMessagePayload(response.Message);
        if (response.ReplaceOriginal) {
            payload["replace_original"] = true;
        }
        payload["response_type"] = response.Visibility == SlackInteractionResponseVisibility.InChannel
            ? "in_channel"
            : "ephemeral";
        return JsonSerializer.Serialize(payload, Options);
    }

    private static Dictionary<string, object?> CreateMessagePayload(SlackMessageRequest message) {
        var payload = new Dictionary<string, object?>();
        if (!string.IsNullOrWhiteSpace(message.Text)) {
            payload["text"] = message.Text;
        }
        if (message.Blocks.Count > 0) {
            payload["blocks"] = message.Blocks.Select(RenderBlock).ToArray();
        }
        return payload;
    }

    private static void ValidateTarget(SlackMessageTarget target) {
        if (target is null) {
            throw new ArgumentNullException(nameof(target));
        }
        if (target.DeliveryMethod == SlackDeliveryMethod.IncomingWebhook) {
            SlackMessageTarget.ValidateWebhookUri(target.WebhookUri);
        }
        else if (target.DeliveryMethod == SlackDeliveryMethod.WebApi) {
            SlackMessageTarget.ValidateConversationId(target.ConversationId);
        } else {
            throw new ArgumentException("Unsupported Slack delivery method.", nameof(target));
        }
    }

    internal static Dictionary<string, object?> RenderBlock(SlackBlock block) {
        if (block is SlackSectionBlock section) {
            var payload = new Dictionary<string, object?> { ["type"] = section.Type };
            AddOptional(payload, "block_id", section.BlockId);
            AddOptional(payload, "text", section.Text is null ? null : RenderText(section.Text));
            AddOptional(payload, "fields", section.Fields.Count == 0 ? null : section.Fields.Select(RenderText).ToArray());
            AddOptional(payload, "expand", section.Expand);
            AddOptional(payload, "accessory", section.Accessory is null ? null : RenderElement(section.Accessory));
            return payload;
        }
        if (block is SlackDividerBlock divider) {
            var payload = new Dictionary<string, object?> { ["type"] = divider.Type };
            AddOptional(payload, "block_id", divider.BlockId);
            return payload;
        }
        if (block is SlackImageBlock image) {
            var payload = new Dictionary<string, object?> {
                ["type"] = image.Type,
                ["image_url"] = image.ImageUrl.AbsoluteUri,
                ["alt_text"] = image.AltText
            };
            AddOptional(payload, "block_id", image.BlockId);
            return payload;
        }
        if (block is SlackActionsBlock actions) {
            var payload = new Dictionary<string, object?> {
                ["type"] = actions.Type,
                ["elements"] = actions.Elements.Select(RenderElement).ToArray()
            };
            AddOptional(payload, "block_id", actions.BlockId);
            return payload;
        }
        if (block is SlackHeaderBlock header) {
            var payload = new Dictionary<string, object?> {
                ["type"] = header.Type,
                ["text"] = RenderText(header.Text)
            };
            AddOptional(payload, "block_id", header.BlockId);
            return payload;
        }
        if (block is SlackContextBlock context) {
            var payload = new Dictionary<string, object?> {
                ["type"] = context.Type,
                ["elements"] = context.Elements.Select(RenderText).ToArray()
            };
            AddOptional(payload, "block_id", context.BlockId);
            return payload;
        }
        if (block is SlackTableBlock table) {
            var payload = new Dictionary<string, object?> {
                ["type"] = table.Type,
                ["rows"] = table.Rows.Select(static row => row.Select(static cell => new Dictionary<string, object?> {
                    ["type"] = "raw_text",
                    ["text"] = cell
                }).ToArray()).ToArray()
            };
            AddOptional(payload, "block_id", table.BlockId);
            if (table.WrapText) {
                payload["column_settings"] = table.Rows[0]
                    .Select(static _ => new Dictionary<string, object?> { ["is_wrapped"] = true }).ToArray();
            }
            return payload;
        }
        if (block is SlackMarkdownBlock markdown) {
            // Slack ignores block identifiers on Markdown blocks.
            return new Dictionary<string, object?> { ["type"] = markdown.Type, ["text"] = markdown.Text };
        }
        if (block is SlackChartBlock chart) {
            var payload = new Dictionary<string, object?> {
                ["type"] = chart.Type,
                ["title"] = chart.Title,
                ["chart"] = RenderChart(chart)
            };
            AddOptional(payload, "block_id", chart.BlockId);
            return payload;
        }
        if (block is SlackInputBlock input) {
            var payload = new Dictionary<string, object?> {
                ["type"] = input.Type,
                ["label"] = RenderText(input.Label),
                ["element"] = RenderElement(input.Element),
                ["optional"] = input.Optional
            };
            AddOptional(payload, "block_id", input.BlockId);
            AddOptional(payload, "hint", input.Hint is null ? null : RenderText(input.Hint));
            return payload;
        }

        throw new ArgumentException($"Unsupported Slack block type '{block.GetType().Name}'.", nameof(block));
    }

    private static Dictionary<string, object?> RenderChart(SlackChartBlock chart) {
        if (chart.Kind == SlackChartKind.Pie) {
            return new Dictionary<string, object?> {
                ["type"] = "pie",
                ["segments"] = RenderPoints(chart.Series[0])
            };
        }
        var axis = new Dictionary<string, object?> {
            ["categories"] = chart.Series[0].Points.Select(static point => point.Label).ToArray()
        };
        AddOptional(axis, "x_label", chart.XAxisTitle);
        AddOptional(axis, "y_label", chart.YAxisTitle);
        return new Dictionary<string, object?> {
            ["type"] = chart.Kind.ToString().ToLowerInvariant(),
            ["series"] = chart.Series.Select(static series => new Dictionary<string, object?> {
                ["name"] = series.Name,
                ["data"] = RenderPoints(series)
            }).ToArray(),
            ["axis_config"] = axis
        };
    }

    private static Dictionary<string, object?>[] RenderPoints(SlackChartSeries series) =>
        series.Points.Select(static point => new Dictionary<string, object?> {
            ["label"] = point.Label, ["value"] = point.Value
        }).ToArray();

    internal static Dictionary<string, object?> RenderText(SlackTextObject text) {
        var payload = new Dictionary<string, object?> {
            ["type"] = text.Style == SlackTextStyle.Markdown ? "mrkdwn" : "plain_text",
            ["text"] = text.Text
        };
        if (text.Style == SlackTextStyle.PlainText) {
            AddOptional(payload, "emoji", text.Emoji);
        } else {
            AddOptional(payload, "verbatim", text.Verbatim);
        }
        return payload;
    }

    private static Dictionary<string, object?> RenderElement(SlackBlockElement element) {
        if (element is SlackButtonElement button) {
            var payload = new Dictionary<string, object?> {
                ["type"] = button.Type,
                ["text"] = RenderText(button.Text),
                ["action_id"] = button.ActionId
            };
            AddOptional(payload, "value", button.Value);
            AddOptional(payload, "url", button.Url?.AbsoluteUri);
            AddOptional(payload, "style", button.Style switch {
                SlackButtonStyle.Primary => "primary",
                SlackButtonStyle.Danger => "danger",
                _ => null
            });
            AddOptional(payload, "accessibility_label", button.AccessibilityLabel);
            AddOptional(payload, "confirm", RenderConfirm(button.Confirm));
            return payload;
        }
        if (element is SlackSelectElement select) {
            var payload = CreateInteractive(select, select.Placeholder);
            if (select.Source == SlackSelectSource.Options) {
                AddOptions(payload, select.Options, select.InitialValues, select.Multiple);
            } else if (select.InitialValues.Count > 0) {
                var name = select.Source switch {
                    SlackSelectSource.Users => "initial_user",
                    SlackSelectSource.Channels => "initial_channel",
                    _ => "initial_conversation"
                };
                payload[select.Multiple ? name + "s" : name] =
                    select.Multiple ? select.InitialValues.ToArray() : select.InitialValues[0];
            }
            AddOptional(payload, "max_selected_items", select.MaximumSelected);
            return payload;
        }
        if (element is SlackOverflowElement overflow) {
            var payload = CreateInteractive(overflow);
            payload["options"] = overflow.Options.Select(RenderOption).ToArray();
            return payload;
        }
        if (element is SlackChoicesElement choices) {
            var payload = CreateInteractive(choices);
            AddOptions(payload, choices.Options, choices.InitialValues, choices.Multiple);
            return payload;
        }
        if (element is SlackDatePickerElement picker) {
            var payload = CreateInteractive(picker, picker.Placeholder);
            if (picker.InitialValue is { } initial) {
                switch (picker.Kind) {
                    case SlackDatePickerKind.Time:
                        payload["initial_time"] = initial.ToString("HH:mm", CultureInfo.InvariantCulture);
                        break;
                    case SlackDatePickerKind.DateTime:
                        payload["initial_date_time"] = initial.ToUnixTimeSeconds();
                        break;
                    default:
                        payload["initial_date"] = initial.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                        break;
                }
            }
            return payload;
        }
        if (element is SlackPlainTextInputElement input) {
            var payload = new Dictionary<string, object?> {
                ["type"] = input.Type,
                ["action_id"] = input.ActionId,
                ["multiline"] = input.Multiline
            };
            AddOptional(payload, "initial_value", input.InitialValue);
            AddOptional(payload, "min_length", input.MinimumLength);
            AddOptional(payload, "max_length", input.MaximumLength);
            AddOptional(payload, "placeholder", input.Placeholder is null ? null : RenderText(input.Placeholder));
            return payload;
        }
        throw new ArgumentException($"Unsupported Slack element type '{element.GetType().Name}'.", nameof(element));
    }

    private static Dictionary<string, object?> CreateInteractive(
        SlackInteractiveElement element,
        string? placeholder = null) {
        var payload = new Dictionary<string, object?> {
            ["type"] = element.Type,
            ["action_id"] = element.ActionId
        };
        AddOptional(payload, "placeholder", placeholder is null ? null : RenderText(SlackTextObject.Plain(placeholder)));
        AddOptional(payload, "confirm", RenderConfirm(element.Confirm));
        return payload;
    }

    private static void AddOptions(
        Dictionary<string, object?> payload,
        List<SlackOption> options,
        List<string> initialValues,
        bool multiple) {
        payload["options"] = options.Select(RenderOption).ToArray();
        // Slack compares the complete option, so the chosen ones are written out again.
        var initial = options.Where(option => initialValues.Contains(option.Value)).Select(RenderOption).ToArray();
        if (initial.Length > 0) {
            payload[multiple ? "initial_options" : "initial_option"] = multiple ? initial : initial[0];
        }
    }

    private static Dictionary<string, object?> RenderOption(SlackOption option) {
        var payload = new Dictionary<string, object?> {
            ["text"] = RenderText(SlackTextObject.Plain(option.Text)),
            ["value"] = option.Value
        };
        AddOptional(payload, "description",
            option.Description is null ? null : RenderText(SlackTextObject.Plain(option.Description)));
        AddOptional(payload, "url", option.Url?.AbsoluteUri);
        return payload;
    }

    private static Dictionary<string, object?>? RenderConfirm(SlackConfirmDialog? dialog) {
        if (dialog is null) {
            return null;
        }
        var payload = new Dictionary<string, object?> {
            ["title"] = RenderText(SlackTextObject.Plain(dialog.Title)),
            ["text"] = RenderText(SlackTextObject.Plain(dialog.Text)),
            ["confirm"] = RenderText(SlackTextObject.Plain(dialog.Confirm)),
            ["deny"] = RenderText(SlackTextObject.Plain(dialog.Deny))
        };
        AddOptional(payload, "style", dialog.Danger ? "danger" : null);
        return payload;
    }

    private static void AddOptional(Dictionary<string, object?> payload, string name, object? value) {
        if (value is not null) {
            payload[name] = value;
        }
    }
}
