namespace OniAnime.API.Routes.Catalog
{
    public sealed class CatalogOptions : QueryBuilder
    {
        public string SortBy { get; set; } = "title_asc";

        public int Page { get; set; } = 1;

        public string Status { get; set; } = "Fut";

        public string Season { get; set; } = "Tavasz";

        public string[] Keywords { get; set; } = [];

        public int MinEpisodes { get; set; }

        public int MaxEpisodes { get; set; }

        public CatalogOptions WithPage(int page)
        {
            this.Page = page;
            return this;
        }

        public override string Build()
        {
            base.AddParameter("page", this.Page);

            return base.Build();
        }
    }
}
