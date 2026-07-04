namespace OniAnime.API.Routes.Report
{
    using System.Text.Json.Serialization;

    public sealed class ReportBody
    {
        [JsonPropertyName("animeTitle")]
        public required string AnimeTitle { get; init; }

        [JsonPropertyName("episode")]
        public required string Episode { get; init; }

        [JsonPropertyName("reason")]
        public required string Reason { get; init; }

        [JsonPropertyName("type")]
        public required string Type { get; init; } // TODO: enum? (video, ...)

        [JsonPropertyName("title")]
        public required string Title { get; init; }
    }
}
