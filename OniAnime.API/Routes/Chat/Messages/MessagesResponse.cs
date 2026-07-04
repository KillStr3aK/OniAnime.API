namespace OniAnime.API.Routes.Chat.Messages
{
    using System.Text.Json.Serialization;

    public sealed class MessagesResponse
    {
        [JsonPropertyName("messages")]
        public List<MessageInfo> Messages { get; init; } = [];
    }
}
