namespace OniAnime.API.Routes.Anime.Episodes
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public sealed class EpisodeInfo
    {
        [JsonPropertyName("ep")]
        public int EpisodeNumber { get; init; }

        [JsonPropertyName("thumbnail")]
        public required string Thumbnail { get; init; }

        [JsonPropertyName("description")]
        public required string Description { get; init; }

        [JsonPropertyName("hasSub")]
        public bool HasSub { get; init; }

        [JsonPropertyName("hasDub")]
        public bool HasDub { get; init; }

        [JsonPropertyName("air_date")]
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime? AirDate { get; init; }

        [JsonPropertyName("createdAt")]
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime CreatedAt { get; init; }

        [JsonPropertyName("animelist")]
        public required string MyAnimeListUrl { get; init; }
    }
}
