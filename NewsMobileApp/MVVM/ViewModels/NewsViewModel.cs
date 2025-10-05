using NewsMobileApp.MVVM.Models;
using NewsMobileApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewsMobileApp.MVVM.ViewModels
{
    public class NewsViewModel
    {
        public List<Article> ArticleList { get; set; } = new List<Article>();

        public async Task<List<Article>> LoadNews(string category)
        {
            var rootNews = await APIData.GetNews(category);
            foreach (var article in rootNews.Articles)
            {
                ArticleList.Add(article);
            }
            return ArticleList;
        }
    }
}
