namespace OniAnime.API.Routes.Stat
{
    using System.Text.Json.Serialization;

    public sealed class TopCommenterInfo
    {
        [JsonPropertyName("id")]
        public int ID { get; init; }

        [JsonPropertyName("username")]
        public required string Username { get; init; }

        [JsonPropertyName("avatar")]
        public required string Avatar { get; init; }

        [JsonPropertyName("banner")]
        public required string Banner { get; init; }

        [JsonPropertyName("comments")]
        public int Comments { get; init; }
    }
}
