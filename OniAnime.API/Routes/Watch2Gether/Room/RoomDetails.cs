namespace OniAnime.API.Routes.Watch2Gether.Room
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public sealed class RoomDetails
    {
        [JsonPropertyName("id")]
        public int ID { get; init; }

        [JsonPropertyName("type")]
        public required string Type { get; init; } // TODO: enum (public/private)

        [JsonPropertyName("party_id")]
        public required string PartyID { get; init; }

        [JsonPropertyName("leader_id")]
        public int LeaderID { get; init; }

        [JsonPropertyName("part")]
        public int Part { get; init; }

        [JsonPropertyName("episode")]
        public int Episode { get; init; }

        [JsonPropertyName("playing")]
        [JsonConverter(typeof(BoolConverter))]
        public bool IsPlaying { get; init; }

        [JsonPropertyName("members")]
        public List<int> Members { get; init; } = [];

        [JsonPropertyName("anime_id")]
        [JsonConverter(typeof(StringToIntConverter))]
        public int AnimeID { get; init; }

        [JsonPropertyName("timeline")]
        public int Timeline { get; init; }

        [JsonPropertyName("last_updated")]
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime LastUpdated { get; init; }

        [JsonPropertyName("last_action")]
        public required string LastAction { get; init; } // TODO: enum? (pause/...)

        [JsonPropertyName("action_timestamp")]
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime ActionTimestamp { get; init; }

        [JsonPropertyName("currentTime")]
        public int CurrentTime { get; init; }
    }
}
