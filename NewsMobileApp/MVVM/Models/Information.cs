using Newtonsoft.Json;

namespace NewsMobileApp.MVVM.Models
{
    public class Information
    {
        [JsonProperty("realTimeArticles")]
        public RealTimeArticles RealTimeArticles { get; set; }
    }
}
