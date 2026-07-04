namespace OniAnime.API.Client.Resolvers
{
    public interface IRequestResolver
    {
        public event Func<string, Task>? OnChallengeDetected;

        public event Func<Task>? OnChallengeResolved;

        public Task<string> GetAsync(string endpoint);

        public Task<string> PostAsync(string endpoint, object? data = null);

        public Task<string> PutAsync(string endpoint, object? data = null);

        public Task<string> DeleteAsync(string endpoint);

        public string GetBaseUrl();
    }
}
