using System.Globalization;
using RowerPogoda.Resources.Strings;

namespace RowerPogoda;

public partial class App : Application
{
    public App()
    {
        var culture = new CultureInfo(Preferences.Get("lang", "pl"));
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        AppResources.Culture = culture;

        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
        => new Window(new AppShell());
}