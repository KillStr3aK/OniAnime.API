namespace OniAnime.API.Serializers.Converters
{
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public class IntListFromStringConverter : JsonConverter<List<int>>
    {
        private static readonly JsonSerializerOptions InnerOptions = new JsonSerializerOptions
        {
            Converters = { new JsonStringEnumConverter() }
        };

        public override List<int> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                string? value = reader.GetString();

                if (string.IsNullOrEmpty(value))
                {
                    return new List<int>();
                }

                return JsonSerializer.Deserialize<List<int>>(value, InnerOptions) ?? new List<int>();
            }

            if (reader.TokenType == JsonTokenType.StartArray)
            {
                return JsonSerializer.Deserialize<List<int>>(ref reader, options) ?? new List<int>();
            }

            throw new JsonException($"Could not convert to List<int> from token type: {reader.TokenType}");
        }

        public override void Write(Utf8JsonWriter writer, List<int> value, JsonSerializerOptions options)
        {
            string json = JsonSerializer.Serialize(value, InnerOptions);
            writer.WriteStringValue(json);
        }
    }
}