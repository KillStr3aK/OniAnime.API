namespace OniAnime.API.Routes.Stat
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public sealed class MostRatedAnimeInfo
    {
        [JsonPropertyName("id")]
        public int ID { get; init; }

        [JsonPropertyName("name")]
        public required string Name { get; init; }

        [JsonPropertyName("eng_name")]
        public required string EnglishName { get; init; }

        [JsonPropertyName("title")]
        public required string Title { get; init; }

        [JsonPropertyName("anilist")]
        [JsonConverter(typeof(StringToIntConverter))]
        public int AnilistID { get; init; }

        [JsonPropertyName("ratings")]
        public int Ratings { get; init; }

        [JsonPropertyName("score")]
        public float Score { get; init; }

        [JsonPropertyName("banner")]
        public required string Banner { get; init; }

        [JsonPropertyName("cover")]
        public required string Cover { get; init; }
    }
}
