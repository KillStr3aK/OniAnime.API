namespace OniAnime.API.Routes.Anime.Parts
{
    using System.Text.Json.Serialization;

    public sealed class SourceInfo
    {
        public const string WrongUrl = "https://magex1-hu.indavideo.hu/indavideo/003/109/497/HorribleSubs_3D_Kanojo_Real_Girl_-_21_1080p.360.mp4";

        [JsonPropertyName("src")]
        public required string Url { get; init; }

        [JsonPropertyName("label")]
        public required string Label { get; init; }

        [JsonPropertyName("type")]
        public required string Type { get; init; }
    }
}
