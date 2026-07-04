namespace OniAnime.API.Routes.Anime.Parts
{
    public sealed class PartOptions : QueryBuilder
    {
        public int Episode { get; set; } = 1;

        public string? Type { get; set; }

        public string? Server { get; set; }

        public PartOptions ForEpisode(int episode)
        {
            this.Episode = episode;
            return this;
        }

        public PartOptions WithType(string type)
        {
            this.Type = type;
            return this;
        }

        public PartOptions WithServer(string server)
        {
            this.Server = server;
            return this;
        }

        public override string Build()
        {
            base.AddParameter("episode", this.Episode);
            base.AddParameter("type", this.Type);
            base.AddParameter("server", this.Server);

            return base.Build();
        }
    }
}
