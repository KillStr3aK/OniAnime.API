namespace OniAnime.API
{
    using System.Text.Json.Serialization;

    public sealed class ErrorResponse
    {
        [JsonPropertyName("error")]
        public string Error { get; set; } = string.Empty;

        public ErrorResponse()
            { }

        public ErrorResponse(string message)
        {
            this.Error = message;
        }
    }
}
