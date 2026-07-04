namespace OniAnime.API.Routes
{
    using System.Text;

    public class QueryBuilder
    {
        private readonly List<KeyValuePair<string, string>> Parameters = new List<KeyValuePair<string, string>>();

        public void AddParameter(string key, string? value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                this.Parameters.Add(new KeyValuePair<string, string>(key, Uri.EscapeDataString(value)));
            }
        }

        public void AddParameter(string key, int? value)
        {
            if (value.HasValue)
            {
                this.Parameters.Add(new KeyValuePair<string, string>(key, value.Value.ToString()));
            }
        }

        public void AddParameter(string key, bool? value)
        {
            if (value.HasValue)
            {
                this.Parameters.Add(new KeyValuePair<string, string>(key, value.Value ? "1" : "0"));
            }
        }

        public virtual string Build()
        {
            if (this.Parameters.Count == 0)
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append('?');

            for (int i = 0; i < this.Parameters.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append('&');
                }

                sb.Append(this.Parameters[i].Key);
                sb.Append('=');
                sb.Append(this.Parameters[i].Value);
            }

            return sb.ToString();
        }
    }
}
