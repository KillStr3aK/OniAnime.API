namespace OniAnime.API.Routes.Patches
{
    using System.Text.Json.Serialization;

    public sealed class PatchesResponse
    {
        [JsonPropertyName("patches")]
        public List<PatchInfo> Patches { get; init; } = [];
    }
}
