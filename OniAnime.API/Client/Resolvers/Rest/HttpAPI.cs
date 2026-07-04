namespace OniAnime.API.Client.Resolvers.Rest
{
    using System.Text;
    using System.Net.Http.Headers;

    using OniAnime.API.Serializers;

    public class HttpAPI : IDisposable
    {
        protected HttpClient Client;

        protected IJsonSerializer Serializer;

        private bool Disposed;

        public HttpAPI(string baseUrl, HttpMessageHandler handler, IJsonSerializer? serializer = null)
        {
            this.Client = new HttpClient(handler)
            {
                BaseAddress = new Uri(baseUrl.TrimEnd('/') + '/')
            };

            this.Serializer = serializer ?? new SystemTextJsonSerializer();
        }

        public HttpAPI(string baseUrl, IJsonSerializer? serializer = null) : this(baseUrl, new HttpClientHandler(), serializer)
            { }

        public async Task<T?> GetAsync<T>(string route, CancellationToken ct = default)
        {
            using (HttpResponseMessage response = await this.Client.GetAsync(route, ct))
            {
                response.EnsureSuccessStatusCode();
                string content = await response.Content.ReadAsStringAsync(ct);
                return this.Serializer.Deserialize<T>(content);
            }
        }

        public async Task<string> GetRawAsync(string route, CancellationToken ct = default)
        {
            using (HttpResponseMessage response = await this.Client.GetAsync(route, ct))
            {
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync(ct);
            }
        }

        public async Task<T?> PostAsync<T>(string route, object? body = null, CancellationToken ct = default)
        {
            using (HttpRequestMessage request = this.BuildRequest(route, HttpMethod.Post, body))
            {
                using (HttpResponseMessage response = await this.Client.SendAsync(request, ct))
                {
                    response.EnsureSuccessStatusCode();
                    string content = await response.Content.ReadAsStringAsync(ct);
                    return this.Serializer.Deserialize<T>(content);
                }
            }
        }

        public async Task<string> PostRawAsync(string route, object? body = null, CancellationToken ct = default)
        {
            using (HttpRequestMessage request = this.BuildRequest(route, HttpMethod.Post, body))
            {
                using (HttpResponseMessage response = await this.Client.SendAsync(request, ct))
                {
                    response.EnsureSuccessStatusCode();
                    return await response.Content.ReadAsStringAsync(ct);
                }
            }
        }

        public async Task<T?> PutAsync<T>(string route, object? body = null, CancellationToken ct = default)
        {
            using (HttpRequestMessage request = this.BuildRequest(route, HttpMethod.Put, body))
            {
                using (HttpResponseMessage response = await this.Client.SendAsync(request, ct))
                {
                    response.EnsureSuccessStatusCode();
                    string content = await response.Content.ReadAsStringAsync(ct);
                    return this.Serializer.Deserialize<T>(content);
                }
            }
        }

        public async Task<string> PutRawAsync(string route, object? body = null, CancellationToken ct = default)
        {
            using (HttpRequestMessage request = this.BuildRequest(route, HttpMethod.Put, body))
            {
                using (HttpResponseMessage response = await this.Client.SendAsync(request, ct))
                {
                    response.EnsureSuccessStatusCode();
                    return await response.Content.ReadAsStringAsync(ct);
                }
            }
        }

        public async Task<T?> PatchAsync<T>(string route, object? body = null, CancellationToken ct = default)
        {
            using (HttpRequestMessage request = this.BuildRequest(route, HttpMethod.Patch, body))
            {
                using (HttpResponseMessage response = await this.Client.SendAsync(request, ct))
                {
                    response.EnsureSuccessStatusCode();
                    string content = await response.Content.ReadAsStringAsync(ct);
                    return this.Serializer.Deserialize<T>(content);
                }
            }
        }

        public async Task<string> PatchRawAsync(string route, object? body = null, CancellationToken ct = default)
        {
            using (HttpRequestMessage request = this.BuildRequest(route, HttpMethod.Patch, body))
            {
                using (HttpResponseMessage response = await this.Client.SendAsync(request, ct))
                {
                    response.EnsureSuccessStatusCode();
                    return await response.Content.ReadAsStringAsync(ct);
                }
            }
        }

        public async Task<T?> DeleteAsync<T>(string route, CancellationToken ct = default)
        {
            using (HttpResponseMessage response = await this.Client.DeleteAsync(route, ct))
            {
                response.EnsureSuccessStatusCode();
                string content = await response.Content.ReadAsStringAsync(ct);
                return this.Serializer.Deserialize<T>(content);
            }
        }

        public async Task<string> DeleteRawAsync(string route, CancellationToken ct = default)
        {
            using (HttpResponseMessage response = await this.Client.DeleteAsync(route, ct))
            {
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync(ct);
            }
        }

        private HttpRequestMessage BuildRequest(string route, HttpMethod method, object? body, string contentType = "application/json")
        {
            HttpRequestMessage request = new HttpRequestMessage(method, route);

            if (body != null)
            {
                string contentString = this.Serializer.Serialize(body);

                // TODO: this is hacky here
                if (body is string stringBody)
                {
                    contentString = stringBody;
                } else
                {
                    contentString = this.Serializer.Serialize(body);
                }

                request.Content = new StringContent(contentString, Encoding.UTF8, contentType);
            }

            return request;
        }

        public void SetDefaultHeader(string name, string value)
        {
            this.Client.DefaultRequestHeaders.Add(name, value);
        }

        public void RemoveDefaultHeader(string name)
        {
            this.Client.DefaultRequestHeaders.Remove(name);
        }

        public void SetBearerToken(string token)
        {
            this.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public void SetBasicAuth(string username, string password)
        {
            string encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
            this.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", encoded);
        }

        public void SetTimeout(TimeSpan timeout)
        {
            this.Client.Timeout = timeout;
        }

        public void Dispose()
        {
            if (this.Disposed)
                return;

            this.Client.Dispose();
            this.Disposed = true;
        }
    }
}
