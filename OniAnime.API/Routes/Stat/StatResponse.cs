namespace OniAnime.API.Routes.Stat
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public sealed class StatResponse
    {
        [JsonPropertyName("mostRated")]
        public List<MostRatedAnimeInfo> MostRatedAnimes { get; init; } = [];

        [JsonPropertyName("topRated")]
        public List<TopRatedAnimeInfo> TopRatedAnimes { get; init; } = [];

        [JsonPropertyName("topCommenters")]
        public List<TopCommenterInfo> TopCommenters { get; init; } = [];

        [JsonPropertyName("lastUpdated")]
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime LastUpdated { get; init; }
    }
}
