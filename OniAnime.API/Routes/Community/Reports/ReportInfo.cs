namespace OniAnime.API.Routes.Community.Reports
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public sealed class ReportInfo
    {
        [JsonPropertyName("id")]
        public int ID { get; init; }

        [JsonPropertyName("username")]
        public required string Username { get; init; }

        [JsonPropertyName("description")]
        public required string Description { get; init; }

        [JsonPropertyName("part")]
        public int Part { get; init; }

        [JsonPropertyName("status")]
        public required string Status { get; init; }

        [JsonPropertyName("admin")]
        public required string Admin { get; init; }

        [JsonPropertyName("created_at")]
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime CreatedAt { get; init; }

        [JsonPropertyName("anime_id")]
        public int AnimeID { get; init; }

        [JsonPropertyName("anime_name")]
        public required string AnimeName { get; init; }

        [JsonPropertyName("anime_eng_name")]
        public required string AnimeEnglishName { get; init; }

        [JsonPropertyName("image")]
        public required string AnimeImage { get; init; }

        [JsonPropertyName("user_image")]
        public required string UserImage { get; init; }

        [JsonPropertyName("hasSub")]
        public bool HasSub { get; init; }

        [JsonPropertyName("hasDub")]
        public bool HasDub { get; init; }
    }
}
