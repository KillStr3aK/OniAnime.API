namespace OniAnime.API.Routes.Watch2Gether.Get
{
    using System.Text.Json.Serialization;

    public sealed class RoomInfo
    {
        [JsonPropertyName("party_id")]
        public required string PartyID { get; init; }

        [JsonPropertyName("part")]
        public int Episode { get; init; }

        [JsonPropertyName("name")]
        public required string Name { get; init; }

        [JsonPropertyName("eng_name")]
        public required string EnglishName { get; init; }

        [JsonPropertyName("color")]
        public required string Color { get; init; }

        [JsonPropertyName("anime_image")]
        public required string AnimeImage { get; init; }

        [JsonPropertyName("username")]
        public required string Username { get; init; }

        [JsonPropertyName("user_image")]
        public required string UserImage { get; init; }
    }
}
