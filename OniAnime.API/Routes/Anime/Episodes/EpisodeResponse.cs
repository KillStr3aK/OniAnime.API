namespace OniAnime.API.Routes.Anime.Episodes
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Routes.Anime;

    public sealed class EpisodeResponse
    {
        [JsonPropertyName("episodes")]
        public List<EpisodeInfo> Episodes { get; init; } = [];

        [JsonPropertyName("totalEpisodes")]
        public int TotalEpisodes { get; init; }

        [JsonPropertyName("meta")]
        public required AnimeMetadata Metadata { get; init; }
    }
}
