namespace OniAnime.API.Routes.Users.Login.Quick
{
    using System.Text.Json.Serialization;

    public class QuickLoginBody
    {
        [JsonPropertyName("quickLoginCode")]
        public required string LoginCode { get; init; }
    }
}
