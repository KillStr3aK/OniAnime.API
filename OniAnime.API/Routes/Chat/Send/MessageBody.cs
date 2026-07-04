namespace OniAnime.API.Routes.Chat.Send
{
    using System.Text.Json.Serialization;

    public sealed class MessageBody
    {
        [JsonPropertyName("content")]
        public required string Content { get; init; }
    }
}
