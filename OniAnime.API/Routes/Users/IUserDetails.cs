namespace OniAnime.API.Routes.Users
{
    public interface IUserDetails
    {
        public string Username { get; }

        public string Image { get; }

        public int Banner {  get; }

        public int Frame { get; }

        public bool IsSupporter { get; }

        public bool IsModerator { get; }

        public bool IsPrivate { get; }

        public string? Favorites { get; }
    }
}
