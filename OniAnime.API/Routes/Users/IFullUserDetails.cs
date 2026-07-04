namespace OniAnime.API.Routes.Users
{
    public interface IFullUserDetails : IUserDetails
    {
        public int ID { get; }

        public string Email { get; }

        public string Bio { get; }

        public string Nickname { get; }

        public bool IsBanned { get; }

        public int Feedbacks { get; }
    }
}
