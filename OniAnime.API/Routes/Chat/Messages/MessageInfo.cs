namespace OniAnime.API.Routes.Chat.Messages
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public sealed class MessageInfo
    {
        [JsonPropertyName("id")]
        public int ID { get; init; }

        [JsonPropertyName("username")]
        public required string Username { get; init; }

        [JsonPropertyName("message")]
        public required string Message { get; init; }

        [JsonPropertyName("edited")]
        [JsonConverter(typeof(BoolConverter))]
        public bool IsEdited { get; init; }

        [JsonPropertyName("created_at")]
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime CreatedAt { get; init; }

        [JsonPropertyName("image")]
        public required string Image { get; init; }

        [JsonPropertyName("moderator")]
        [JsonConverter(typeof(BoolConverter))]
        public bool IsModerator { get; init; }

        [JsonPropertyName("frame")]
        public int Frame { get; init; }

        [JsonPropertyName("support")]
        [JsonConverter(typeof(BoolConverter))]
        public bool IsSupporter { get; init; }
    }
}
