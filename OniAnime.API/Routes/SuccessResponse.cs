namespace OniAnime.API.Routes
{
    using System.Text.Json.Serialization;

    public class SuccessResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; init; }
    }
}
