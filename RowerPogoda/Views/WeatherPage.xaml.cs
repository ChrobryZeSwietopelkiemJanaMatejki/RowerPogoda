using RowerPogoda.ViewModels;

namespace RowerPogoda.Views;

public partial class WeatherPage : ContentPage
{
    public WeatherPage(WeatherViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}