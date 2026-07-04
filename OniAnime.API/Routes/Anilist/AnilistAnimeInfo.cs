namespace OniAnime.API.Routes.Anilist
{
    using System.Text.Json.Serialization;

    public sealed class AnilistAnimeInfo
    {
        public sealed class TitleInfo
        {
            [JsonPropertyName("english")]
            public required string English { get; init; }

            [JsonPropertyName("userPreferred")]
            public required string UserPreferred { get; init; }

            [JsonPropertyName("romaji")]
            public required string Romaji { get; init; }
        }

        public sealed class CoverImageInfo
        {
            [JsonPropertyName("large")]
            public required string Large { get; init; }

            [JsonPropertyName("color")]
            public required string Color { get; init; }
        }

        [JsonPropertyName("id")]
        public int ID { get; init; }

        [JsonPropertyName("title")]
        public required TitleInfo Title { get; init; }

        [JsonPropertyName("coverImage")]
        public required CoverImageInfo CoverImage { get; init; }

        [JsonPropertyName("format")]
        public required string Format { get; init; }

        [JsonPropertyName("episodes")]
        public int? Episodes { get; init; }

        [JsonPropertyName("averageScore")]
        public int AverageScore { get; init; }

        [JsonPropertyName("seasonYear")]
        public int SeasonYear { get; init; }

        [JsonPropertyName("Season")]
        public required string Season { get; init; }

        [JsonPropertyName("localId")]
        public required int LocalID { get; init; }
    }
}
