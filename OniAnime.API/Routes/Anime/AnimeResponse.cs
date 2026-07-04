namespace OniAnime.API.Routes.Anime
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public sealed class AnimeResponse
    {
        [JsonPropertyName("id")]
        public int ID { get; init; }

        [JsonPropertyName("name")]
        public required string Name { get; init; }

        [JsonPropertyName("eng_name")]
        public required string EnglishName { get; init; }

        [JsonPropertyName("synonyms")]
        public required string Synonyms { get; init; }

        [JsonPropertyName("type")]
        public required string Type { get; init; }

        [JsonPropertyName("color")]
        public required string Color { get; init; }

        [JsonPropertyName("theme")]
        public required string Theme { get; init; }

        [JsonPropertyName("origin")]
        public required string Origin { get; init; }

        [JsonPropertyName("description")]
        public required string Description { get; init; }

        [JsonPropertyName("thetvdb_id")]
        public int TheTVDbID { get; init; }

        [JsonPropertyName("logo")]
        public required string Logo { get; init; }

        [JsonPropertyName("keywords")]
        [JsonConverter(typeof(IntListFromStringConverter))]
        public List<int> Keywords { get; init; } = [];

        [JsonPropertyName("ep")]
        public int EpisodeCount { get; init; }

        [JsonPropertyName("voice_type")]
        public required string VoiceType { get; init; }

        [JsonPropertyName("watched")]
        public int Watched { get; init; }

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; init; }

        [JsonPropertyName("studio")]
        public required string Studio { get; init; }

        [JsonPropertyName("status")]
        public required string Status { get; init; }

        [JsonPropertyName("agerestriction")]
        public int AgeRestriction { get; init; }

        [JsonPropertyName("translator")]
        public required string Translator { get; init; }

        [JsonPropertyName("uploaded_at")]
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime UploadedAt { get; init; }

        [JsonPropertyName("animelist")]
        public required string MyAnimeList { get; init; }

        [JsonPropertyName("anilist")]
        [JsonConverter(typeof(StringToIntConverter))]
        public int AniListID { get; init; }

        [JsonPropertyName("image")]
        public required string Image { get; init; }

        [JsonPropertyName("thumbnail")]
        public string Thumbnail { get; init; } = string.Empty;

        [JsonPropertyName("weekly")]
        public int Weekly { get; init; }

        [JsonPropertyName("rated")]
        public int Rated { get; init; }

        [JsonPropertyName("trailer")]
        public required string Trailer { get; init; }

        [JsonPropertyName("recommended")]
        [JsonConverter(typeof(BoolConverter))]
        public bool IsRecommended { get; init; }

        [JsonPropertyName("comingsoon")]
        [JsonConverter(typeof(BoolConverter))]
        public bool IsComingSoon { get; init; }

        [JsonPropertyName("notified")]
        [JsonConverter(typeof(BoolConverter))]
        public bool IsNotified { get; init; }

        [JsonPropertyName("thumbnail_notified")]
        [JsonConverter(typeof(BoolConverter))]
        public bool IsThumbnailNotified { get; init; }

        [JsonPropertyName("daily_watched")]
        public int DailyWatched { get; init; }

        [JsonPropertyName("own_translation")]
        [JsonConverter(typeof(BoolConverter))]
        public bool IsOwnTranslation { get; init; }

        [JsonPropertyName("ai")]
        [JsonConverter(typeof(BoolConverter))]
        public bool IsAI { get; init; }

        [JsonPropertyName("color_retry_at")]
        public DateTime? ColorRetryAt { get; init; }

        [JsonPropertyName("background")]
        public required string Background { get; init; }

        [JsonPropertyName("tags")]
        public List<string> Tags { get; init; } = [];

        [JsonPropertyName("part_count")]
        public int PartCount { get; init; }

        [JsonPropertyName("average_rating_percent")]
        public int AverageRatingPercent { get; init; }

        [JsonPropertyName("episodes")]
        public List<EpisodeRateInfo> Episodes { get; init; } = [];

        [JsonPropertyName("current_season")]
        public int CurrentSeason { get; init; }
    }
}
