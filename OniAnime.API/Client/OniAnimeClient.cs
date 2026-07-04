namespace OniAnime.API.Client
{
    using System.Text.Json;

    using OniAnime.API.Client.Resolvers.Playwright;

    using OniAnime.API.Routes;
    using OniAnime.API.Routes.Anilist;

    using OniAnime.API.Routes.Anime;
    using OniAnime.API.Routes.Anime.Episodes;
    using OniAnime.API.Routes.Anime.Parts;

    using OniAnime.API.Routes.Animes;
    using OniAnime.API.Routes.Animes.Popular;
    using OniAnime.API.Routes.Animes.Recommended;
    using OniAnime.API.Routes.Animes.Search;

    using OniAnime.API.Routes.Catalog;

    using OniAnime.API.Routes.Chat.Messages;
    using OniAnime.API.Routes.Chat.Send;

    using OniAnime.API.Routes.Community.Reports;

    using OniAnime.API.Routes.Forum.Posts;
    using OniAnime.API.Routes.Patches;
    using OniAnime.API.Routes.Report;
    using OniAnime.API.Routes.Stat;

    using OniAnime.API.Routes.Tips;

    using OniAnime.API.Routes.Users;
    using OniAnime.API.Routes.Users.Login.Quick;

    using OniAnime.API.Routes.Watch2Gether.Chat;
    using OniAnime.API.Routes.Watch2Gether.Create;
    using OniAnime.API.Routes.Watch2Gether.Delete;
    using OniAnime.API.Routes.Watch2Gether.Get;
    using OniAnime.API.Routes.Watch2Gether.Room;

    using OniAnime.API.Serializers;
    using OniAnime.API.Serializers.Converters;

    public sealed class OniAnimeClient : BaseClient
    {
        private const string API_URL = "https://onianime.hu/api";

        private static JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = null
        };

        static OniAnimeClient()
        {
            SerializerOptions.Converters.Add(new DateTimeConverter());
            SerializerOptions.Converters.Add(new BoolConverter());
            SerializerOptions.Converters.Add(new StringToIntConverter());
            SerializerOptions.Converters.Add(new IntListFromStringConverter());
        }

        public OniAnimeClient(IJsonSerializer? jsonSerializer = null) : base(jsonSerializer ?? new SystemTextJsonSerializer(SerializerOptions))
            { }

        public async Task<PlaywrightResolver> WithPlaywrightAsync(string cpdUrl)
        {
            return await base.WithPlaywrightAsync(API_URL, cpdUrl);
        }

        public async Task<ApiResult<SuccessResponse>> Login(string quickLoginCode)
        {
            return await base.PostAsync<SuccessResponse>("users/login/quick", new QuickLoginBody { LoginCode = quickLoginCode });
        }

        public async Task<ApiResult<SuccessResponse>> Logout()
        {
            return await base.PostAsync<SuccessResponse>("users/logout");
        }

        public async Task<ApiResult<SuccessResponse>> SendReport(ReportBody report)
        {
            return await base.PostAsync<SuccessResponse>("report", report);
        }

        public async Task<ApiResult<UserResponse<PublicUserDetails>>> GetUserAsync(string username)
        {
            return await base.GetAsync<UserResponse<PublicUserDetails>>($"users/{username}");
        }

        public async Task<ApiResult<UserResponse<FullUserDetails>>> GetCurrentUserAsync()
        {
            return await base.GetAsync<UserResponse<FullUserDetails>>("users/me");
        }

        public async Task<ApiResult<CountResponse>> GetCurrentUserCountAsync()
        {
            return await base.GetAsync<CountResponse>($"users/count");
        }

        public async Task<ApiResult<CountResponse>> GetFriendsCountAsync()
        {
            return await base.GetAsync<CountResponse>($"friends/count");
        }

        public async Task<ApiResult<AnimeResponse>> GetAnimeAsync(int animeId)
        {
            return await base.GetAsync<AnimeResponse>($"anime/{animeId}");
        }

        public async Task<ApiResult<List<AnimesResponse.Entry>>> GetAnimesAsync()
        {
            return await base.GetAsync<List<AnimesResponse.Entry>>("animes");
        }

        public async Task<ApiResult<List<RecommendedResponse.Entry>>> GetRecommendedAnimesAsync()
        {
            return await base.GetAsync<List<RecommendedResponse.Entry>>("animes/recommended");
        }

        public async Task<ApiResult<PopularResponse>> GetPopularAnimesAsync()
        {
            return await base.GetAsync<PopularResponse>("animes/popular");
        }

        public async Task<ApiResult<EpisodeResponse>> GetEpisodesAsync(int animeId, EpisodeOptions? options = null)
        {
            return await base.GetAsync<EpisodeResponse>($"anime/{animeId}/episodes", options);
        }

        public async Task<ApiResult<EpisodeSourceResponse>> GetEpisodeSourcesAsync(int animeId, PartOptions? options = null)
        {
            return await base.GetAsync<EpisodeSourceResponse>($"anime/{animeId}/parts", options);
        }

        public async Task<ApiResult<CatalogResponse>> GetCatalogAsync(CatalogOptions? options = null)
        {
            return await base.GetAsync<CatalogResponse>("catalog", options);
        }

        public async Task<ApiResult<SearchResponse>> SearchAsync(SearchOptions? options = null)
        {
            return await base.GetAsync<SearchResponse>("animes/search", options);
        }

        public async Task<ApiResult<PatchesResponse>> GetPatchesAsync()
        {
            return await base.GetAsync<PatchesResponse>("patches");
        }

        public async Task<ApiResult<TipResponse>> GetTipsAsync()
        {
            return await base.GetAsync<TipResponse>("tips");
        }

        public async Task<ApiResult<StatResponse>> GetStatsAsync()
        {
            return await base.GetAsync<StatResponse>("stat");
        }

        public async Task<ApiResult<AnilistResponse>> GetAnilistAsync()
        {
            return await base.GetAsync<AnilistResponse>("anilist");
        }

        public async Task<ApiResult<MessagesResponse>> GetChatMessagesAsync()
        {
            return await base.GetAsync<MessagesResponse>("chat/messages");
        }

        public async Task<ApiResult<SuccessResponse>> SendChatMessageAsync(string message)
        {
            return await base.PostAsync<SuccessResponse>("chat/send", new MessageBody { Content = message });
        }

        public async Task<ApiResult<PostInfo>> GetForumPostAsync(int postId)
        {
            return await base.PostAsync<PostInfo>($"forum/posts/{postId}");
        }

        public async Task<ApiResult<List<PostInfo>>> GetForumPostsAsync()
        {
            return await base.PostAsync<List<PostInfo>>("forum/posts");
        }

        public async Task<ApiResult<ReportsResponse>> GetCommunityReportsAsync(ReportsOptions? options = null)
        {
            return await base.GetAsync<ReportsResponse>("community/reports", options);
        }

        public async Task<ApiResult<GetResponse>> GetWatch2GetherRoomsAsync()
        {
            return await base.GetAsync<GetResponse>("watch2gether/get");
        }

        public async Task<ApiResult<RoomDetails>> GetWatch2GetherRoomAsync(string roomId)
        {
            return await base.GetAsync<RoomDetails>($"watch2gether/room/{roomId}");
        }

        public async Task<ApiResult<SuccessResponse>> CreateWatch2GetherRoomAsync(CreateRoomBody body)
        {
            return await base.PostAsync<SuccessResponse>("watch2gether/create", body);
        }

        public async Task<ApiResult<SuccessResponse>> DeleteWatch2GetherRoomAsync(string roomId)
        {
            return await base.PostAsync<SuccessResponse>("watch2gether/delete", new DeleteRoomBody { RoomId = roomId });
        }

        public async Task<ApiResult<List<ChatMessage>>> GetWatch2GetherRoomChatHistoryAsync(string roomnId)
        {
            return await base.GetAsync<List<ChatMessage>>($"watch2gether/chat/history/{roomnId}");
        }
    }
}
