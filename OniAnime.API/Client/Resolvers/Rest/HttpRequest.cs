namespace OniAnime.API.Client.Resolvers.Rest
{
    using System.Text;

    using OniAnime.API.Serializers;

    public sealed class HttpRequest : IDisposable
    {
        private HttpClient HttpClient;

        private HttpRequestMessage Request;

        private IJsonSerializer Serializer;

        private bool Disposed;

        public HttpRequest(string url, HttpMethod method, IJsonSerializer? serializer = null)
        {
            this.HttpClient = new HttpClient();
            this.Request = new HttpRequestMessage(method, url);
            this.Serializer = serializer ?? new Serializers.SystemTextJsonSerializer();
        }

        public static HttpRequest Get(string url, IJsonSerializer? serializer = null)
        {
            return new HttpRequest(url, HttpMethod.Get, serializer);
        }

        public static HttpRequest Post(string url, IJsonSerializer? serializer = null)
        {
            return new HttpRequest(url, HttpMethod.Post, serializer);
        }

        public static HttpRequest Put(string url, IJsonSerializer? serializer = null)
        {
            return new HttpRequest(url, HttpMethod.Put, serializer);
        }

        public static HttpRequest Patch(string url, IJsonSerializer? serializer = null)
        {
            return new HttpRequest(url, HttpMethod.Patch, serializer);
        }

        public static HttpRequest Delete(string url, IJsonSerializer? serializer = null)
        {
            return new HttpRequest(url, HttpMethod.Delete, serializer);
        }

        public async Task<T?> SendAsync<T>(CancellationToken ct = default)
        {
            using (HttpResponseMessage response = await this.HttpClient.SendAsync(this.Request, ct))
            {
                response.EnsureSuccessStatusCode();
                string content = await response.Content.ReadAsStringAsync(ct);
                return this.Serializer.Deserialize<T>(content);
            }
        }

        public async Task<string> SendRawAsync(CancellationToken ct = default)
        {
            using (HttpResponseMessage response = await this.HttpClient.SendAsync(this.Request, ct))
            {
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync(ct);
            }
        }

        public HttpRequest WithJsonBody<T>(T data)
        {
            string json = this.Serializer.Serialize(data);
            this.Request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return this;
        }

        public HttpRequest WithBody(string body, string contentType = "application/json")
        {
            this.Request.Content = new StringContent(body, Encoding.UTF8, contentType);
            return this;
        }

        public HttpRequest WithFormData(Dictionary<string, string> data)
        {
            FormUrlEncodedContent content = new FormUrlEncodedContent(data);
            this.Request.Content = content;
            return this;
        }

        public HttpRequest WithMultipart(Action<MultipartFormDataContent> builder)
        {
            MultipartFormDataContent content = new MultipartFormDataContent();
            builder(content);
            this.Request.Content = content;
            return this;
        }

        public HttpRequest WithHeader(string name, string value)
        {
            this.Request.Headers.Add(name, value);
            return this;
        }

        public HttpRequest WithHeaders(Dictionary<string, string> headers)
        {
            foreach (KeyValuePair<string, string> header in headers)
            {
                this.Request.Headers.Add(header.Key, header.Value);
            }

            return this;
        }

        public HttpRequest WithBearerToken(string token)
        {
            this.Request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            return this;
        }

        public HttpRequest WithBasicAuth(string username, string password)
        {
            string encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
            this.Request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", encoded);
            return this;
        }

        public HttpRequest WithTimeout(TimeSpan timeout)
        {
            this.HttpClient.Timeout = timeout;
            return this;
        }

        public HttpRequest WithQueryParam(string key, string value)
        {
            string uri = this.Request.RequestUri!.ToString();
            string separator = uri.Contains('?') ? "&" : "?";
            this.Request.RequestUri = new Uri($"{uri}{separator}{Uri.EscapeDataString(key)}={Uri.EscapeDataString(value)}");
            return this;
        }

        public HttpRequest WithQueryParams(Dictionary<string, string> queryParams)
        {
            foreach (KeyValuePair<string, string> param in queryParams)
            {
                this.WithQueryParam(param.Key, param.Value);
            }

            return this;
        }

        public void Dispose()
        {
            if (this.Disposed)
                return;

            this.Request.Dispose();
            this.HttpClient.Dispose();
            this.Disposed = true;
        }
    }
}
