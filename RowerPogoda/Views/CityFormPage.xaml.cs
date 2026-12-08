using RowerPogoda.ViewModels;

namespace RowerPogoda.Views;

public partial class CityFormPage : ContentPage
{
    public CityFormPage(CityFormViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}