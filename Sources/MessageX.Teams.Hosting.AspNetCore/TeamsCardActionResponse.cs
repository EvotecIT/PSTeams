using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using MessageX.Core;
using MessageX.Hosting;

namespace MessageX.Teams.Hosting.AspNetCore;

/// <summary>Answers for a person who selected a <see cref="TeamsAdaptiveExecuteAction"/>.</summary>
public static class TeamsCardActionResponse {
    /// <summary>
    /// Shows a new card to the person who selected the button. Other people keep the old card until the message
    /// is updated with <see cref="TeamsClient.UpdateAsync"/>.
    /// </summary>
    public static MessageAcknowledgement ShowCard(TeamsAdaptiveCard card) =>
        Create("application/vnd.microsoft.card.adaptive", JsonNode.Parse(TeamsJsonSerializer.SerializeCard(card)));

    /// <summary>
    /// Shows a shared card to the person who selected the button, such as the result of <see cref="MessageCard.ToDecided"/>.
    /// </summary>
    public static MessageAcknowledgement ShowCard(MessageCard card) => ShowCard(card.ToTeamsMessage().AdaptiveCard!);

    /// <summary>Shows a short text to the person who selected the button and keeps the card.</summary>
    public static MessageAcknowledgement ShowMessage(string text) {
        if (string.IsNullOrWhiteSpace(text)) {
            throw new ArgumentException("The text for the person is required.", nameof(text));
        }
        return Create("application/vnd.microsoft.activity.message", JsonValue.Create(text));
    }

    private static MessageAcknowledgement Create(string type, JsonNode? value) => new(
        200,
        "application/json",
        Encoding.UTF8.GetBytes(new JsonObject {
            ["statusCode"] = 200, ["type"] = type, ["value"] = value
        }.ToJsonString(new JsonSerializerOptions(JsonSerializerOptions.Default) {
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        })));
}
