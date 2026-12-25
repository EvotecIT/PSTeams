namespace MessageX.Slack;

/// <summary>
/// Delivers shared message cards to one Slack target. Conversations also support replies, changes, and
/// deletion, and add files as replies in the thread of the card. Incoming webhooks can only send new messages.
/// </summary>
public sealed class SlackDestination : IMessageDestination {
    private readonly SlackMessageTarget _target;
    private readonly SlackClient _client;

    /// <summary>Creates a destination. The caller keeps ownership of a supplied client.</summary>
    public SlackDestination(SlackMessageTarget target, string? name = null, SlackClient? client = null) {
        _target = target ?? throw new ArgumentNullException(nameof(target));
        _client = client ?? new SlackClient();
        if (!IsWebhook && !_client.IsConnected) {
            throw new ArgumentException("Slack conversation targets require a client with a bot connection.", nameof(client));
        }
        Name = string.IsNullOrWhiteSpace(name) ? target.ToString() : name!.Trim();
    }

    /// <inheritdoc />
    public string Name { get; }

    /// <inheritdoc />
    public string Provider => MessageProviders.Slack;

    /// <inheritdoc />
    public MessageCapabilities Capabilities => IsWebhook
        ? MessageCapabilities.Send
        : MessageCapabilities.Send | MessageCapabilities.Reply | MessageCapabilities.Update |
            MessageCapabilities.Delete | MessageCapabilities.UploadFile;

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> SendAsync(MessageCard card, CancellationToken cancellationToken = default) =>
        await SendAsync(card, _target, threadTimestamp: null, cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> ReplyAsync(
        MessageCard card, MessageReference reference, CancellationToken cancellationToken = default) {
        Require(reference, MessageCapabilities.Reply);
        return await SendAsync(
            card,
            SlackMessageTarget.ForConversation(reference.ConversationId!, Name),
            reference.ThreadId ?? reference.MessageId,
            cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> UpdateAsync(
        MessageCard card, MessageReference reference, CancellationToken cancellationToken = default) {
        Require(reference, MessageCapabilities.Update);
        if (card?.Files.Count > 0) {
            throw new MessageDeliveryException(
                "Files can be added when a message is sent or replied to, but not when it is updated.",
                MessageErrorKind.Unsupported);
        }
        var message = card!.ToSlackMessage();
        // Slack accepts link preview options only when a message is sent.
        message.UnfurlLinks = null;
        message.UnfurlMedia = null;
        return await _client.UpdateAsync(message, reference, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<MessageDeliveryResult> DeleteAsync(
        MessageReference reference, CancellationToken cancellationToken = default) {
        Require(reference, MessageCapabilities.Delete);
        return await _client.DeleteAsync(reference, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public override string ToString() => Name;

    private async Task<MessageDeliveryResult> SendAsync(
        MessageCard card, SlackMessageTarget target, string? threadTimestamp, CancellationToken cancellationToken) {
        var prepared = (card ?? throw new ArgumentNullException(nameof(card))).Prepare();
        var message = SlackCardRenderer.Render(prepared, uploadsFiles: !IsWebhook);
        message.ThreadTimestamp = threadTimestamp;
        var result = await _client.SendAsync(message, target, cancellationToken).ConfigureAwait(false);
        if (IsWebhook || !result.IsSuccess) {
            return result;
        }
        foreach (var file in prepared.Files) {
            var failure = await UploadAsync(file, result, threadTimestamp ?? result.TimestampId, cancellationToken)
                .ConfigureAwait(false);
            if (failure is not null && result.IsSuccess) {
                // The reference stays available, so the caller can still update or delete the delivered card.
                result.IsSuccess = false;
                result.ErrorKind = failure.Value.Kind;
                result.ErrorMessage = $"The message was delivered, but the file '{file.Name}' was not. {failure.Value.Message}";
            }
        }
        return result;
    }

    private async Task<(MessageErrorKind Kind, string? Message)?> UploadAsync(
        MessageCardFile file, SlackDeliveryResult sent, string? threadTimestamp, CancellationToken cancellationToken) {
        using var content = new MemoryStream(file.ToArray(), writable: false);
        try {
            var upload = await _client.UploadFileAsync(new SlackFileUploadRequest {
                Content = content,
                Length = file.Length,
                FileName = file.Name,
                AlternativeText = file.Description,
                ConversationId = sent.ConversationId,
                ThreadTimestamp = threadTimestamp
            }, cancellationToken).ConfigureAwait(false);
            return upload.IsSuccess ? null : (upload.ErrorKind, upload.ErrorMessage);
        } catch (MessageDeliveryException exception) {
            return (exception.Kind, exception.Message);
        }
    }

    private bool IsWebhook => _target.DeliveryMethod == SlackDeliveryMethod.IncomingWebhook;

    private void Require(MessageReference reference, MessageCapabilities capability) {
        if (reference is null) {
            throw new ArgumentNullException(nameof(reference));
        }
        if ((Capabilities & capability) == 0) {
            throw new MessageDeliveryException(
                $"A Slack incoming webhook does not support '{capability}'.", MessageErrorKind.Unsupported);
        }
        if (reference.Provider != MessageProviders.Slack || (reference.Capabilities & capability) == 0 ||
            string.IsNullOrWhiteSpace(reference.ConversationId) || string.IsNullOrWhiteSpace(reference.MessageId)) {
            throw new ArgumentException($"The reference does not identify a Slack message that supports '{capability}'.", nameof(reference));
        }
    }
}
