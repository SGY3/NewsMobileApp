using Newtonsoft.Json;

namespace NewsMobileApp.MVVM.Models
{
    public class Root
    {
        [JsonProperty("information")]
        public Information Information { get; set; }

        [JsonProperty("totalArticles")]
        public int TotalArticles { get; set; }

        [JsonProperty("articles")]
        public List<Article> Articles { get; set; }
    }

}
