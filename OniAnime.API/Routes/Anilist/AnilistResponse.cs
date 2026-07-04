namespace OniAnime.API.Routes.Anilist
{
    using System.Text.Json.Serialization;

    public sealed class AnilistResponse
    {
        [JsonPropertyName("seasonal")]
        public List<AnilistAnimeInfo> Seasonal { get; init; } = [];

        [JsonPropertyName("alltime")]
        public List<AnilistAnimeInfo> AllTime { get; init; } = [];
    }
}
