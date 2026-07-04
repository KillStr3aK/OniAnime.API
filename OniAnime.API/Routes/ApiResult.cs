namespace OniAnime.API
{
    public abstract class ApiResult
    {
        public string? Url { get; }
        
        public bool IsSuccess { get; }

        public string? Error { get; }

        public HttpMethod Method { get; }

        protected ApiResult(HttpMethod method, string? url, bool isSuccess, string? error)
        {
            this.Method = method;
            this.Url = url;
            this.IsSuccess = isSuccess;
            this.Error = error;
        }
    }

    public sealed class ApiResult<T> : ApiResult
    {
        public T? Data { get; }

        private ApiResult(HttpMethod method, string? url, bool isSuccess, T? data, string? error) : base(method, url, isSuccess, error)
        {
            this.Data = data;
        }

        public bool HasResponse(out T data)
        {
            if (this.IsSuccess)
            {
                data = this.Data!;
                return true;
            }

            data = default!;
            return false;
        }

        public string GetError()
        {
            if (this.IsSuccess)
            {
                return "Request succeeded.";
            }

            return this.Error ?? "An unknown error occurred.";
        }

        public static ApiResult<T> Success(HttpMethod method, string? url, T? data) => new ApiResult<T>(method, url, true, data, null);

        public static ApiResult<T> Fail(HttpMethod method, string? url, string error) => new ApiResult<T>(method, url, false, default, error);
    }
}
