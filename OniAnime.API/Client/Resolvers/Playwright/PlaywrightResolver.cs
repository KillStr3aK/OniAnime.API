namespace OniAnime.API.Client.Resolvers.Playwright
{
    using Microsoft.Playwright;

    using OniAnime.API.Serializers;

    public sealed class PlaywrightResolver : PlaywrightClient, IRequestResolver
    {
        public event Func<string, Task>? OnChallengeDetected;

        public event Func<Task>? OnChallengeResolved;

        private string BaseUrl { get; }

        private IJsonSerializer Serializer;

        private PlaywrightResolver(string baseUrl, IJsonSerializer serializer, IPlaywright playwright, IBrowser browser, IBrowserContext context, IPage page) : base(playwright, browser, context, page)
        {
            this.BaseUrl = baseUrl;
            this.Serializer = serializer;
        }

        public static async Task<PlaywrightResolver> CreateAsync(string baseUrl, IJsonSerializer serializer, string cpdUrl, BrowserNewContextOptions? contextOptions = null)
        {
            IPlaywright playwright = await Playwright.CreateAsync();
            IBrowser browser = await playwright.Chromium.ConnectOverCDPAsync(cpdUrl);

            IBrowserContext context = browser.Contexts[0];
            IPage page = context.Pages.Count > 0 ? context.Pages[0] : await context.NewPageAsync();

            return new PlaywrightResolver(baseUrl, serializer, playwright, browser, context, page);
        }

        public async Task<string> GetAsync(string endpoint)
        {
            return await this.GetContent(endpoint);
        }

        public async Task<string> PostAsync(string endpoint, object? data = null)
        {
            return await this.SendAsync(HttpMethod.Post, endpoint, data);
        }

        public async Task<string> PutAsync(string endpoint, object? data = null)
        {
            return await this.SendAsync(HttpMethod.Put, endpoint, data);
        }

        public async Task<string> DeleteAsync(string endpoint)
        {
            return await this.SendAsync(HttpMethod.Delete, endpoint);
        }

        private async Task<string> GetContent(string endpoint)
        {
            string finalEndpoint = this.FormatUrl(endpoint);

            await base.LoadPage(finalEndpoint);

            bool isChallenge = await this.IsChallengePresentAsync();

            if (isChallenge)
            {
                if (this.OnChallengeDetected != null)
                {
                    await this.OnChallengeDetected.Invoke(finalEndpoint);
                }

                await this.WaitForChallengeToCompleteAsync();
                await base.LoadPage(finalEndpoint);
            }

            return await base.Page.EvaluateAsync<string>(@"() => {
                const pre = document.querySelector('pre');

                if (pre) {
                    return pre.textContent;
                }

                return document.body.innerText;
            }");
        }

        private async Task<string> SendAsync(HttpMethod method, string endpoint, object? data = null)
        {
            return await this.Page.EvaluateAsync<string>(@"async ({ method, url, body }) => {
                const options = {
                    method: method,
                    headers: {
                        'Content-Type': 'application/json',
                        'Accept': 'application/json, text/plain, */*'
                    },
                    credentials: 'include'
                };
        
                if (body) {
                    options.body = body;
                }
        
                const response = await fetch(url, options);
                return await response.text();
            }", new
            {
                method = method.ToString(),
                url = this.FormatUrl(endpoint),
                body = data != null ? this.Serializer.Serialize(data) : null
            });
        }

        private async Task<bool> IsChallengePresentAsync()
        {
            try
            {
                string content = await base.Page.ContentAsync();

                return content.Contains("Performing security verification") ||
                       content.Contains("Checking your browser") ||
                       content.Contains("Just a moment");
            } catch (PlaywrightException ex) when (ex.Message.Contains("page is navigating") || ex.Message.Contains("Execution context was destroyed"))
            {
                return true;
            } catch (TimeoutException)
            {
                Environment.Exit(2);
                return true;
            }
        }

        private async Task WaitForChallengeToCompleteAsync()
        {
            while (await this.IsChallengePresentAsync())
            {
                await Task.Delay(1000);
            }

            await this.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            
            if (this.OnChallengeResolved != null)
            {
                await this.OnChallengeResolved.Invoke();
            }
        }

        private string FormatUrl(string endpoint)
        {
            return $"{this.GetBaseUrl()}/{endpoint}";
        }

        public string GetBaseUrl()
        {
            return this.BaseUrl;
        }
    }
}
