namespace OniAnime.API.Routes.Community.Reports
{
    using System.Text.Json.Serialization;

    public sealed class ReportStats
    {
        [JsonPropertyName("total")]
        public int Total { get; init; }

        [JsonPropertyName("pending")]
        public int Pending { get; init; }

        [JsonPropertyName("fixed")]
        public int Fixed { get; init; }

        [JsonPropertyName("good")]
        public int Good { get; init; }

        [JsonPropertyName("false")]
        public int False { get; init; }
    }
}
