namespace OniAnime.API.Routes.Anime.Episodes
{
    public sealed class EpisodeOptions : QueryBuilder
    {
        public int Page { get; set; } = 1;

        public int Limit { get; set; } = 20;

        public EpisodeOptions WithPage(int page)
        {
            this.Page = page;
            return this;
        }

        public EpisodeOptions WithLimit(int limit)
        {
            this.Limit = limit;
            return this;
        }

        public override string Build()
        {
            base.AddParameter("page", this.Page);
            base.AddParameter("limit", this.Limit);

            return base.Build();
        }
    }
}
