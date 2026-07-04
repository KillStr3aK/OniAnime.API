namespace OniAnime.API.Routes.Tips
{
    using System.Text.Json.Serialization;

    public sealed class TipResponse
    {
        [JsonPropertyName("id")]
        public int ID { get; init; }

        [JsonPropertyName("message")]
        public required string Message { get; init; }
    }
}
