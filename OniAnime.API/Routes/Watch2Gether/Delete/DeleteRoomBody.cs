namespace OniAnime.API.Routes.Watch2Gether.Delete
{
    using System.Text.Json.Serialization;

    public sealed class DeleteRoomBody
    {
        [JsonPropertyName("partyId")]
        public required string RoomId { get; init; }
    }
}
