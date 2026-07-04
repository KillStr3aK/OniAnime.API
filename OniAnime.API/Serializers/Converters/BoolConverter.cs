namespace OniAnime.API.Serializers.Converters
{
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public class BoolConverter : JsonConverter<bool>
    {
        public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Number)
            {
                int value = reader.GetInt32();
                return value == 1;
            }

            if (reader.TokenType == JsonTokenType.True)
            {
                return true;
            }

            if (reader.TokenType == JsonTokenType.False)
            {
                return false;
            }

            if (reader.TokenType == JsonTokenType.String)
            {
                string value = reader.GetString() ?? string.Empty;

                if (value == "yes")
                {
                    return true;
                }

                if (value == "no")
                {
                    return false;
                }
            }

            throw new JsonException($"Could not convert to bool from token type: {reader.TokenType}");
        }

        public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
        {
            writer.WriteNumberValue(value ? 1 : 0);
        }
    }
}