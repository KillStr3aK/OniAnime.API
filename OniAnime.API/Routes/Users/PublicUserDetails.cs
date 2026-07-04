namespace OniAnime.API.Routes.Users
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public class PublicUserDetails : IUserDetails
    {
        [JsonPropertyName("username")]
        public required string Username { get; init; }

        [JsonPropertyName("image")]
        public required string Image { get; init; }

        [JsonPropertyName("banner")]
        public int Banner { get; init; }

        [JsonPropertyName("frame")]
        public int Frame { get; init; }

        [JsonPropertyName("support")]
        [JsonConverter(typeof(BoolConverter))]
        public bool IsSupporter { get; init; }

        [JsonPropertyName("moderator")]
        [JsonConverter(typeof(BoolConverter))]
        public bool IsModerator { get; init; }

        [JsonPropertyName("profile_private")]
        [JsonConverter(typeof(BoolConverter))]
        public bool IsPrivate { get; init; }

        [JsonPropertyName("favourites")]
        public string? Favorites { get; init; }
    }
}
