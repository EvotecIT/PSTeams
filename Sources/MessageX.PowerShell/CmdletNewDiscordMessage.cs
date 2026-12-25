using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a provider-native Discord message.</summary>
/// <example>
/// <summary>Create a message with an embed</summary>
/// <code>New-DiscordMessage 'Build finished' -Embeds (New-DiscordEmbed 'Release 1.4' 'The deployment finished.')</code>
/// </example>
/// <example>
/// <summary>Create a post in a forum channel</summary>
/// <code>New-DiscordMessage 'Everything that changed.' -PostTitle 'Release 1.4'</code>
/// </example>
[Cmdlet(VerbsCommon.New, "DiscordMessage")]
[OutputType(typeof(DiscordMessageRequest))]
public sealed class CmdletNewDiscordMessage : PSCmdlet {
    /// <summary>Plain or Discord-markdown message content.</summary>
    [Parameter(Mandatory = false, Position = 0)]
    public string? Content { get; set; }

    /// <summary>Rich Discord embeds.</summary>
    [Parameter(Mandatory = false)]
    public DiscordEmbed[] Embeds { get; set; } = Array.Empty<DiscordEmbed>();

    /// <summary>Files uploaded with the message.</summary>
    [Parameter(Mandatory = false)]
    public DiscordAttachment[] Attachments { get; set; } = Array.Empty<DiscordAttachment>();

    /// <summary>Action rows, or a layout of containers, texts, sections, galleries, files, and separators. A layout replaces -Content and -Embeds.</summary>
    [Parameter(Mandatory = false)]
    public DiscordComponent[] Components { get; set; } = Array.Empty<DiscordComponent>();

    /// <summary>A poll from New-DiscordPoll. It cannot be combined with a layout.</summary>
    [Parameter(Mandatory = false)]
    public DiscordPoll? Poll { get; set; }

    /// <summary>Delivers the message without a push or desktop notification.</summary>
    [Parameter(Mandatory = false)]
    public SwitchParameter Silent { get; set; }

    /// <summary>Creates a post with this title in a forum or media channel.</summary>
    [Parameter(Mandatory = false)]
    public string? PostTitle { get; set; }

    /// <summary>Identifiers of up to five forum tags for the post.</summary>
    [Parameter(Mandatory = false)]
    [ValidateCount(1, 5)]
    public string[] PostTagIds { get; set; } = Array.Empty<string>();

    /// <summary>Minutes without activity after which Discord hides the post. Works only with a bot.</summary>
    [Parameter(Mandatory = false)]
    [ValidateSet("60", "1440", "4320", "10080")]
    public int? PostArchiveMinutes { get; set; }

    /// <summary>Explicit mention policy. Defaults to notifying nobody.</summary>
    [Parameter(Mandatory = false)]
    public DiscordAllowedMentions? AllowedMentions { get; set; }

    /// <summary>Existing message identifier when creating a reply.</summary>
    [Parameter(Mandatory = false)]
    public string? ReplyToMessageId { get; set; }

    /// <summary>Allows a reply to proceed if the referenced message no longer exists.</summary>
    [Parameter(Mandatory = false)]
    public SwitchParameter AllowMissingReply { get; set; }

    /// <summary>Optional nonce used for correlation or deduplication.</summary>
    [Parameter(Mandatory = false)]
    public string? Nonce { get; set; }

    /// <summary>Asks Discord to enforce nonce uniqueness for recent messages.</summary>
    [Parameter(Mandatory = false)]
    public SwitchParameter EnforceNonce { get; set; }

    /// <summary>Optional incoming-webhook username override.</summary>
    [Parameter(Mandatory = false)]
    public string? WebhookUsername { get; set; }

    /// <summary>Optional incoming-webhook avatar override.</summary>
    [Parameter(Mandatory = false)]
    public Uri? WebhookAvatarUrl { get; set; }

    /// <summary>Requests text-to-speech output.</summary>
    [Parameter(Mandatory = false)]
    public SwitchParameter TextToSpeech { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var message = new DiscordMessageRequest {
            Content = Content,
            Poll = Poll,
            Silent = Silent,
            AllowedMentions = AllowedMentions ?? DiscordAllowedMentions.None,
            ReplyToMessageId = ReplyToMessageId,
            FailIfReplyMissing = !AllowMissingReply,
            Nonce = Nonce,
            EnforceNonce = EnforceNonce.IsPresent,
            WebhookUsername = WebhookUsername,
            WebhookAvatarUrl = WebhookAvatarUrl,
            TextToSpeech = TextToSpeech.IsPresent
        };
        foreach (var embed in Embeds ?? Array.Empty<DiscordEmbed>()) {
            if (embed is not null) {
                message.Embeds.Add(embed);
            }
        }
        foreach (var attachment in Attachments ?? Array.Empty<DiscordAttachment>()) {
            if (attachment is not null) {
                message.Attachments.Add(attachment);
            }
        }
        foreach (var component in Components ?? Array.Empty<DiscordComponent>()) {
            if (component is not null) {
                message.Components.Add(component);
            }
        }
        if (PostTitle is not null) {
            message.ForumPost = new DiscordForumPost(PostTitle) { AutoArchiveMinutes = PostArchiveMinutes };
            foreach (var tagId in PostTagIds) {
                message.ForumPost.TagIds.Add(tagId);
            }
        } else if (PostTagIds.Length > 0 || PostArchiveMinutes is not null) {
            ThrowTerminatingError(new ErrorRecord(
                new ArgumentException("Forum post options require -PostTitle."),
                "DiscordPostTitleRequired",
                ErrorCategory.InvalidArgument,
                null));
        }
        WriteObject(message);
    }
}
