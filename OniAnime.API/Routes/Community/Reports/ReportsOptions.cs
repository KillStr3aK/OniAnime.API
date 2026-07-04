namespace OniAnime.API.Routes.Community.Reports
{
    public sealed class ReportsOptions : QueryBuilder
    {
        public int Page { get; set; }

        public int Limit { get; set; } = 10;

        public string? SearchTerm { get; set; } = string.Empty;

        public string Status { get; set; } = "All"; // TODO: enum

        public string Sort { get; set; } = "newest"; // TODO: enum

        public ReportsOptions WithPage(int page)
        {
            this.Page = page;
            return this;
        }

        public override string Build()
        {
            base.AddParameter("page", this.Page);
            base.AddParameter("limit", this.Limit);
            base.AddParameter("search", this.SearchTerm);
            base.AddParameter("status", this.Status);
            base.AddParameter("sort", this.Sort);

            return base.Build();
        }
    }
}
