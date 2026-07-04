namespace OniAnime.API.Routes.Catalog
{
    using System.Text.Json.Serialization;

    public sealed class KeywordInfo
    {
        [JsonPropertyName("id")]
        public int ID { get; init; }

        [JsonPropertyName("keyword")]
        public required string Name { get; init; }
    }
}
