namespace OniAnime.API.Routes.Watch2Gether.Chat
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public sealed class ChatMessage
    {
        public sealed class Author
        {
            [JsonPropertyName("id")]
            [JsonConverter(typeof(StringToIntConverter))]
            public int ID { get; init; }

            [JsonPropertyName("username")]
            public required string Username { get; init; }

            [JsonPropertyName("image")]
            public required string Image { get; init; }
        }

        [JsonPropertyName("text")]
        public required string Text { get; init; }

        [JsonPropertyName("user")]
        public required Author User { get; init; }
    }
}
