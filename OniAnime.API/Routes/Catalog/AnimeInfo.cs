namespace OniAnime.API.Routes.Catalog
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public class AnimeInfo
    {
        [JsonPropertyName("id")]
        public int ID { get; init; }

        [JsonPropertyName("name")]
        public required string Name { get; init; }

        [JsonPropertyName("eng_name")]
        public required string EnglishName { get; init; }

        [JsonPropertyName("synonyms")]
        public required string Synonyms { get; init; }

        [JsonPropertyName("image")]
        public required string Image { get; init; }

        [JsonPropertyName("type")]
        public required string Type { get; init; }

        [JsonPropertyName("color")]
        public string? Color { get; init; }

        [JsonPropertyName("theme")]
        public required string Theme { get; init; }

        [JsonPropertyName("origin")]
        public required string Origin { get; init; }

        [JsonPropertyName("description")]
        public required string Description { get; init; }

        [JsonPropertyName("studio")]
        public required string Studio { get; init; }

        [JsonPropertyName("status")]
        public required string Status { get; init; }

        [JsonPropertyName("agerestriction")]
        public int AgeRestriction { get; init; }

        [JsonPropertyName("watched")]
        public int Watched { get; init; }

        [JsonPropertyName("trailer")]
        public required string Trailer { get; init; }

        [JsonPropertyName("anilist")]
        [JsonConverter(typeof(StringToIntConverter))]
        public int AniListID { get; init; }

        [JsonPropertyName("anilistId")]
        [JsonConverter(typeof(StringToIntConverter))]
        public int AniListID2 { get; init; }

        [JsonPropertyName("malId")]
        public int MyAnimeListID { get; init; }

        [JsonPropertyName("release_year")]
        public int ReleaseYear { get; init; }

        [JsonPropertyName("part_count")]
        public int PartCount { get; init; }

        [JsonPropertyName("listStatus")]
        public string? ListStatus { get; init; }
    }
}
