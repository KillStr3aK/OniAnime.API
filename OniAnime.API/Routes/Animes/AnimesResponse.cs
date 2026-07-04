namespace OniAnime.API.Routes.Animes
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public sealed class AnimesResponse
    {
        public sealed class Entry
        {
            [JsonPropertyName("id")]
            public int ID { get; init; }

            [JsonPropertyName("eng_name")]
            public required string EnglishName { get; init; }

            [JsonPropertyName("ep")]
            public int EpisodeCount { get; init; }

            [JsonPropertyName("created_at")]
            [JsonConverter(typeof(DateTimeConverter))]
            public DateTime CreatedAt { get; init; }

            [JsonPropertyName("color")]
            public required string Color { get; init; }

            [JsonPropertyName("image")]
            public required string Image { get; init; }
        }
    }
}
