using Newtonsoft.Json;

namespace NewsMobileApp.MVVM.Models
{
    public class RealTimeArticles
    {
        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
