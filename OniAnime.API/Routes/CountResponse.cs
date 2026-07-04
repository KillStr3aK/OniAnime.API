namespace OniAnime.API.Routes
{
    using System.Text.Json.Serialization;

    public sealed class CountResponse
    {
        [JsonPropertyName("count")]
        public int Count { get; init; }
    }
}
