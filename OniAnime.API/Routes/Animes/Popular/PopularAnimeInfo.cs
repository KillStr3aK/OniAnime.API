namespace OniAnime.API.Routes.Animes.Popular
{
    using System.Text.Json.Serialization;

    public sealed class PopularAnimeInfo
    {
        [JsonPropertyName("id")]
        public int ID { get; init; }

        [JsonPropertyName("name")]
        public required string Name { get; init; }

        [JsonPropertyName("eng_name")]
        public required string EnglishName { get; init; }

        [JsonPropertyName("description")]
        public required string Description { get; init; }

        [JsonPropertyName("trailer")]
        public required string Trailer { get; init; }

        [JsonPropertyName("status")]
        public required string Status { get; init; }

        [JsonPropertyName("color")]
        public required string Color { get; init; }

        [JsonPropertyName("image")]
        public required string Image { get; init; }

        [JsonPropertyName("type")]
        public required string Type { get; init; }

        [JsonPropertyName("part_count")]
        public int PartCount { get; init; }
    }
}
