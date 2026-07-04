namespace OniAnime.API.Routes.Forum.Posts
{
    using System.Text.Json.Serialization;

    using OniAnime.API.Serializers.Converters;

    public sealed class PostInfo
    {
        public sealed class AuthorInfo
        {
            [JsonPropertyName("name")]
            public required string Name { get; init; }

            [JsonPropertyName("image")]
            public required string Image { get; init; }
        }

        [JsonPropertyName("id")]
        public int ID { get; init; }

        [JsonPropertyName("category")]
        public required string Category { get; init; }

        [JsonPropertyName("content")]
        public required string Content { get; init; }

        [JsonPropertyName("upvotes")]
        public int UpVotes { get; init; }

        [JsonPropertyName("commentsCount")]
        public int CommentsCount { get; init; }

        [JsonPropertyName("createdAt")]
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime CreatedAt { get; init; }

        [JsonPropertyName("author")]
        public required AuthorInfo Author { get; init; }
    }
}
