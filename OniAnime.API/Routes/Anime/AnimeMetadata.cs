namespace OniAnime.API.Routes.Anime
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public sealed class AnimeMetadata
    {
        [JsonPropertyName("name")]
        public required string Name { get; init; }

        [JsonPropertyName("eng_name")]
        public required string EnglishName { get; init; }

        [JsonPropertyName("color")]
        public string? Color { get; init; }

        [JsonPropertyName("image")]
        public string? Image { get; init; }

        [JsonPropertyName("animelist")]
        public required string MyAnimeListUrl { get; init; }

        [JsonPropertyName("anilist")]
        [JsonConverter(typeof(StringToIntConverter))]
        public int AnilistID { get; init; }

        [JsonPropertyName("created_at")]
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime CreatedAt { get; init; }
    }
}
