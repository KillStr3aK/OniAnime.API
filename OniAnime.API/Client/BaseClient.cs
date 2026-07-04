namespace OniAnime.API.Client
{
    using System.Text.Json;

    using OniAnime.API.Routes;
    using OniAnime.API.Serializers;

    using OniAnime.API.Client.Resolvers;
    using OniAnime.API.Client.Resolvers.Playwright;
    using OniAnime.API.Client.Resolvers.Rest;

    public abstract class BaseClient
    {
        public IRequestResolver? RequestResolver = null;

        public IJsonSerializer Serializer { get; }

        public event Func<string, Task>? OnChallengeDetected
        {
            add => this.RequestResolver?.OnChallengeDetected += value;
            remove => this.RequestResolver?.OnChallengeDetected -= value;
        }

        public event Func<Task>? OnChallengeResolved
        {
            add => this.RequestResolver?.OnChallengeResolved += value;
            remove => this.RequestResolver?.OnChallengeResolved -= value;
        }

        internal BaseClient(IJsonSerializer jsonSerializer)
        {
            this.Serializer = jsonSerializer;
        }

        public async Task<PlaywrightResolver> WithPlaywrightAsync(string baseUrl, string cpdUrl)
        {
            if (this.RequestResolver != null)
            {
                throw new InvalidOperationException("Only one request resolver is supported per session");
            }

            PlaywrightResolver resolver = await PlaywrightResolver.CreateAsync(baseUrl, this.Serializer, cpdUrl);
            this.RequestResolver = resolver;
            return resolver;
        }

        public void WithHttpClient(string baseUrl)
        {
            if (this.RequestResolver != null)
            {
                throw new InvalidOperationException("Only one request resolver is supported per session");
            }

            this.RequestResolver = new HttpClientResolver(baseUrl, this.Serializer);
        }

        protected async Task<ApiResult<TResponse>> GetAsync<TResponse>(string endpoint, QueryBuilder? queryBuilder = null)
        {
            return await this.SendRequestAsync<TResponse>(HttpMethod.Get, endpoint, null, queryBuilder);
        }

        protected async Task<ApiResult<TResponse>> PostAsync<TResponse>(string endpoint, object? data = null, QueryBuilder? queryBuilder = null)
        {
            return await this.SendRequestAsync<TResponse>(HttpMethod.Post, endpoint, data, queryBuilder);
        }

        protected async Task<ApiResult<TResponse>> PutAsync<TResponse>(string endpoint, object? data = null, QueryBuilder? queryBuilder = null)
        {
            return await this.SendRequestAsync<TResponse>(HttpMethod.Put, endpoint, data, queryBuilder);
        }

        protected async Task<ApiResult<TResponse>> DeleteAsync<TResponse>(string endpoint, QueryBuilder? queryBuilder = null)
        {
            return await this.SendRequestAsync<TResponse>(HttpMethod.Delete, endpoint, null, queryBuilder);
        }

        private async Task<ApiResult<TResponse>> SendRequestAsync<TResponse>(HttpMethod method, string endpoint, object? data = null, QueryBuilder? queryBuilder = null)
        {
            if (this.RequestResolver == null)
            {
                return ApiResult<TResponse>.Fail(method, null, "Request resolver not configured.");
            }

            string fullEndpoint = endpoint + queryBuilder?.Build();

            try
            {
                string content;

                if (method == HttpMethod.Get)
                {
                    content = await this.RequestResolver.GetAsync(fullEndpoint);
                } else if (method == HttpMethod.Post)
                {
                    content = await this.RequestResolver.PostAsync(fullEndpoint, data);
                } else if (method == HttpMethod.Put)
                {
                    content = await this.RequestResolver.PutAsync(fullEndpoint, data);
                } else if (method == HttpMethod.Delete)
                {
                    content = await this.RequestResolver.DeleteAsync(fullEndpoint);
                } else
                {
                    return ApiResult<TResponse>.Fail(method, fullEndpoint, $"Unsupported HTTP method: {method}");
                }

                try
                {
                    return ApiResult<TResponse>.Success(method, fullEndpoint, this.Serializer.Deserialize<TResponse>(content));
                } catch (JsonException ex)
                {
                    ErrorResponse? error = this.Serializer.Deserialize<ErrorResponse>(content);
                    return ApiResult<TResponse>.Fail(method, fullEndpoint, string.IsNullOrWhiteSpace(error?.Error) ? $"Failed to deserialize response ({ex.Message})" : error.Error);
                }
            } catch (Exception ex)
            {
                return ApiResult<TResponse>.Fail(method, fullEndpoint, $"Request failed: {ex.Message}");
            }
        }
    }
}
