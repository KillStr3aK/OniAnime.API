namespace OniAnime.API.Client.Resolvers.Playwright
{
    using Microsoft.Playwright;

    public abstract class PlaywrightClient : IAsyncDisposable
    {
        public readonly IPlaywright Instance;

        public readonly IBrowser Browser;

        public readonly IBrowserContext Context;

        public readonly IPage Page;

        private bool Disposed;

        internal PlaywrightClient(IPlaywright playwright, IBrowser browser, IBrowserContext context, IPage page)
        {
            this.Instance = playwright;
            this.Browser = browser;
            this.Context = context;
            this.Page = page;
        }

        public async Task LoadPage(string url, LoadState waitFor = LoadState.DOMContentLoaded)
        {
            await this.Page.GotoAsync(url);
            await this.Page.WaitForLoadStateAsync(waitFor);
        }

        public async ValueTask DisposeAsync()
        {
            if (this.Disposed)
                return;

            await this.Page.CloseAsync();
            await this.Context.CloseAsync();
            
            if (this.Browser != null)
            {
                await this.Browser.CloseAsync();
            }

            this.Instance.Dispose();
            this.Disposed = true;
        }
    }
}
