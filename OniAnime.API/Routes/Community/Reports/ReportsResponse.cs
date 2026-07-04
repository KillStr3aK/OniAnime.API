namespace OniAnime.API.Routes.Community.Reports
{
    using System.Text.Json.Serialization;

    public sealed class ReportsResponse
    {
        [JsonPropertyName("reports")]
        public List<ReportInfo> Reports { get; init; } = [];

        [JsonPropertyName("total")]
        public int Total { get; init; }

        [JsonPropertyName("page")]
        public int Page { get; init; }

        [JsonPropertyName("totalPages")]
        public int TotalPages { get; init; }

        [JsonPropertyName("stats")]
        public required ReportStats Stats { get; init; }
    }
}
