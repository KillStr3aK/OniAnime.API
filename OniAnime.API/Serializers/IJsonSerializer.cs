namespace OniAnime.API.Serializers
{
    public interface IJsonSerializer
    {
        public string Serialize<T>(T obj);

        public T? Deserialize<T>(string json);

        public T? Deserialize<T>(Stream stream);
    }
}
