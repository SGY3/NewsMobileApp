using NewsMobileApp.MVVM.Models;

namespace NewsMobileApp.MVVM.Views;

public partial class DetailsPage : ContentPage
{
    public DetailsPage(Article article)
    {
        InitializeComponent();
        ImageNews.Source = article.Image;
        lblTitle.Text = article.Title;
        lblDescription.Text = article.Description;
    }
}