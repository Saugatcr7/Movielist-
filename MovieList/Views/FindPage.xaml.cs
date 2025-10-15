using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieList.Models;
namespace MovieList.Views;

public partial class FindPage : ContentPage
{
    public FindPage()
    {
        InitializeComponent();
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        var movieTemplate = new DataTemplate(typeof(TextCell));
        movieTemplate.SetBinding(TextCell.TextProperty, "Title");
        movieTemplate.SetBinding(TextCell.DetailProperty, "Rating");
        
        lstMovies.ItemTemplate=movieTemplate;
        lstMovies.ItemsSource=App.MovieList;
    }
}