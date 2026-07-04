namespace OniAnime.API.Routes.Anime.Parts
{
    using System.Text.Json.Serialization;

    public sealed class EpisodeSourceResponse
    {
        [JsonPropertyName("sources")]
        public List<SourceInfo> Sources { get; init; } = [];

        [JsonPropertyName("nextEpisode")]
        public bool HasNextEpisode { get; init; }
    }
}
