namespace OniAnime.API.Routes.Catalog
{
    using System.Text.Json.Serialization;

    public sealed class CatalogResponse
    {
        [JsonPropertyName("animes")]
        public List<AnimeInfo> Animes { get; init; } = [];

        [JsonPropertyName("tags")]
        public List<TagInfo> Tags { get; init; } = [];

        [JsonPropertyName("keywords")]
        public List<KeywordInfo> Keywords { get; init; } = [];

        [JsonPropertyName("studios")]
        public List<string> Studios { get; init; } = [];

        [JsonPropertyName("totalPages")]
        public int TotalPages { get; init; }
    }
}
