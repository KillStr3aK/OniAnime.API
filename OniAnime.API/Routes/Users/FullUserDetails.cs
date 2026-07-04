namespace OniAnime.API.Routes.Users
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public sealed class FullUserDetails : PublicUserDetails, IFullUserDetails
    {
        [JsonPropertyName("id")]
        public int ID { get; init; }

        [JsonPropertyName("email")]
        public required string Email { get; init; }

        [JsonPropertyName("bio")]
        public required string Bio { get; init; }

        [JsonPropertyName("nickname")]
        public required string Nickname { get; init; }

        [JsonPropertyName("banned")]
        [JsonConverter(typeof(BoolConverter))]
        public bool IsBanned { get; init; }

        [JsonPropertyName("feedback")]
        public int Feedbacks { get; init; }
    }
}
