using RowerPogoda.Views;

namespace RowerPogoda;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("CityFormPage", typeof(CityFormPage));
    }
}