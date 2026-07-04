namespace OniAnime.API.Routes.Watch2Gether.Create
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public sealed class CreateRoomBody
    {
        [JsonPropertyName("type")]
        public required string Type { get; init; } // TODO: enum? (private, public)

        [JsonPropertyName("leader_id")]
        public int LeaderID { get; init; }

        [JsonPropertyName("anime_id")]
        [JsonConverter(typeof(StringToIntConverter))]
        public int AnimeID { get; init; }

        [JsonPropertyName("part")]
        [JsonConverter(typeof(StringToIntConverter))]
        public int Part { get; init; }

        [JsonPropertyName("episode")]
        [JsonConverter(typeof(StringToIntConverter))]
        public int Episode { get; init; }
    }
}
