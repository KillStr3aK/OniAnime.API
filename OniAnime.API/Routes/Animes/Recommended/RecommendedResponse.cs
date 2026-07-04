namespace OniAnime.API.Routes.Animes.Recommended
{
    using System.Text.Json.Serialization;

    public sealed class RecommendedResponse
    {
        public sealed class Entry
        {
            [JsonPropertyName("id")]
            public int ID { get; init; }

            [JsonPropertyName("eng_name")]
            public required string EnglishName { get; init; }

            [JsonPropertyName("trailer")]
            public required string Trailer { get; init; }

            [JsonPropertyName("type")]
            public required string Type { get; init; }

            [JsonPropertyName("theme")]
            public required string Theme { get; init; }

            [JsonPropertyName("studio")]
            public required string Studio { get; init; }

            [JsonPropertyName("statusText")]
            public required string StatusText { get; init; }

            [JsonPropertyName("formattedDate")]
            public required string FormattedDate { get; init; }

            [JsonPropertyName("description")]
            public required string Description { get; init; }

            [JsonPropertyName("background")]
            public required string Background { get; init; }

            [JsonPropertyName("logoEn")]
            public required string LogoEN { get; init; }

            [JsonPropertyName("logoJp")]
            public required string LogoJP { get; init; }

            [JsonPropertyName("color")]
            public required string Color { get; init; }

            [JsonPropertyName("tags")]
            public List<string> Tags { get; init; } = [];

            [JsonPropertyName("partCount")]
            public int EpisodeCount { get; init; }

            [JsonPropertyName("isFavorited")]
            public bool? IsFavorited { get; init; }
        }
    }
}
