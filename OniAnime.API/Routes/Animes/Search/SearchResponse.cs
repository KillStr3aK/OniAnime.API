namespace OniAnime.API.Routes.Animes.Search
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Routes.Catalog;

    public sealed class SearchResponse
    {
        [JsonPropertyName("animes")]
        public List<AnimeSearchInfo> Animes { get; init; } = [];

        [JsonPropertyName("tags")]
        public List<TagInfo> Tags { get; init; } = [];

        [JsonPropertyName("totalPages")]
        public int TotalPages { get; init; }
    }
}
