using NewsMobileApp.MVVM.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewsMobileApp.Services
{
    public static class APIData
    {
        public static async Task<Root> GetNews(string category = "general")
        {
            var httpClient = new HttpClient();
            var jsonData = await httpClient.GetStringAsync($"https://gnews.io/api/v4/top-headlines?category={category}&apikey=92c81f070ba408109c6f7bd4d995cac9&lang=hi&country=in");
            var result = JsonConvert.DeserializeObject<Root>(jsonData);
            return result;
        }
    }
}
