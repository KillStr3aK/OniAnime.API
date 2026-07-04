namespace OniAnime.API.Routes.Catalog
{
    using System.Text.Json.Serialization;

    public sealed class TagInfo
    {
        [JsonPropertyName("id")]
        public int ID { get; init; }

        [JsonPropertyName("tag")]
        public required string Name { get; init; }
    }
}
