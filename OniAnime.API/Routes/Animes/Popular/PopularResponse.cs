namespace OniAnime.API.Routes.Animes.Popular
{
    using System.Text.Json.Serialization;

    public sealed class PopularResponse
    {
        [JsonPropertyName("newEpisodes")]
        public List<PopularAnimeInfo> NewEpisodes { get; init; } = [];
    }
}
