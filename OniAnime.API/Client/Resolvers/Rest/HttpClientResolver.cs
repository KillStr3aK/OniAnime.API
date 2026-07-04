namespace OniAnime.API.Client.Resolvers.Rest
{
    using OniAnime.API.Serializers;

    public sealed class HttpClientResolver : HttpAPI, IRequestResolver
    {
        public event Func<string, Task>? OnChallengeDetected;

        public event Func<Task>? OnChallengeResolved;

        public HttpClientResolver(string baseUrl, IJsonSerializer serializer) : base(baseUrl, serializer)
            { }

        public async Task<string> GetAsync(string endpoint)
        {
            return await base.GetRawAsync(endpoint);
        }

        public async Task<string> PostAsync(string endpoint, object? data = null)
        {
            return await base.PostRawAsync(endpoint, data);
        }

        public async Task<string> PutAsync(string endpoint, object? data = null)
        {
            return await base.PutRawAsync(endpoint, data);
        }

        public async Task<string> DeleteAsync(string endpoint)
        {
            return await base.DeleteRawAsync(endpoint);
        }

        public string GetBaseUrl()
        {
            return base.Client.BaseAddress?.ToString() ?? throw new Exception("Base URL is not set.");
        }
    }
}
