namespace OniAnime.API.Routes.Patches
{
    using System.Text.Json.Serialization;

    public sealed class PatchInfo
    {
        public sealed class Entry
        {
            [JsonPropertyName("type")]
            public required string Type { get; init; }

            [JsonPropertyName("title")]
            public required string Title { get; init; }

            [JsonPropertyName("desc")]
            public required string Description { get; init; }
        }

        [JsonPropertyName("version")]
        public required string Version { get; init; }

        [JsonPropertyName("date")]
        public required string Date { get; init; }

        [JsonPropertyName("type")]
        public required string Type { get; init; }

        [JsonPropertyName("categories")]
        public List<string> Categories { get; init; } = [];

        [JsonPropertyName("items")]
        public List<PatchInfo.Entry> Entries { get; init; } = [];
    }
}
