using NewsMobileApp.MVVM.Models;
using NewsMobileApp.MVVM.ViewModels;

namespace NewsMobileApp.MVVM.Views;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
        CategoryView.BindingContext = new CategoryViewModel();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        CallAPI("general");

    }

    private async void CallAPI(string v)
    {
        ArticleList.ItemsSource = await new NewsViewModel().LoadNews(v);
    }

    private async void ArticleList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedItem = e.CurrentSelection.FirstOrDefault() as Article;
        await Navigation.PushAsync(new DetailsPage(selectedItem));
    }

    private void CategoryView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedItem = e.CurrentSelection.FirstOrDefault() as Category;
        if (selectedItem != null)
            CallAPI(selectedItem.Name);
    }
}