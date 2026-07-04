namespace OniAnime.API.Routes.Users
{
    using System.Text.Json.Serialization;

    public sealed class UserResponse<TUserDetails>
        where TUserDetails : class, IUserDetails
    {
        [JsonPropertyName("user")]
        public required TUserDetails User { get; init; }

        [JsonPropertyName("image")]
        public string? Image { get; init; }
    }
}
