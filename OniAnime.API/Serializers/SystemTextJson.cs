namespace OniAnime.API.Serializers
{
    using System.Text.Json;

    public class SystemTextJsonSerializer : IJsonSerializer
    {
        private readonly JsonSerializerOptions Options;

        public SystemTextJsonSerializer(JsonSerializerOptions? options = null)
        {
            this.Options = options ?? new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = null
            };
        }

        public string Serialize<T>(T obj) => JsonSerializer.Serialize<T>(obj, this.Options);

        public T? Deserialize<T>(string json) => JsonSerializer.Deserialize<T>(json, this.Options);

        public T? Deserialize<T>(Stream stream) => JsonSerializer.Deserialize<T>(stream, this.Options);
    }
}
