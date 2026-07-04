namespace OniAnime.API.Routes.Anime
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public sealed class EpisodeRateInfo
    {
        [JsonPropertyName("episode_number")]
        public int EpisodeNumber { get; init; }

        [JsonPropertyName("rating")]
        public float Rating { get; init; }

        [JsonPropertyName("rating_percent")]
        public int RatingPercent { get; init; }

        [JsonPropertyName("votes")]
        public int Votes { get; init; }

        [JsonPropertyName("air_date")]
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime ReleaseDate { get; init; }
    }
}
