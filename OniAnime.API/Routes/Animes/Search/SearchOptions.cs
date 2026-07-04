namespace OniAnime.API.Routes.Animes.Search
{
    using OniAnime.API.Routes;

    public sealed class SearchOptions : QueryBuilder
    {
        public int Page { get; set; } = 1;

        public required string SearchTerm { get; set; }

        public SearchOptions WithPage(int page)
        {
            this.Page = page;
            return this;
        }

        public SearchOptions WithTerm(string term)
        {
            this.SearchTerm = term;
            return this;
        }

        public override string Build()
        {
            base.AddParameter("page", this.Page);
            base.AddParameter("search", this.SearchTerm);

            return base.Build();
        }
    }
}
