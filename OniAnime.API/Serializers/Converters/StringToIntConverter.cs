namespace OniAnime.API.Serializers.Converters
{
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public class StringToIntConverter : JsonConverter<int>
    {
        public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                string? value = reader.GetString();

                if (string.IsNullOrEmpty(value))
                {
                    return 0;
                }

                if (int.TryParse(value, out int result))
                {
                    return result;
                }

                return 0;
            }

            if (reader.TokenType == JsonTokenType.Number)
            {
                return reader.GetInt32();
            }

            return 0;
        }

        public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
        {
            writer.WriteNumberValue(value);
        }
    }
}
