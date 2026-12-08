using CommunityToolkit.Maui;
using RowerPogoda.Services;
using RowerPogoda.ViewModels;
using RowerPogoda.Views;

namespace RowerPogoda;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit();

        // serwisy
        builder.Services.AddSingleton(new HttpClient { Timeout = TimeSpan.FromSeconds(10) });
        builder.Services.AddSingleton<IFavoritesService>(_ =>
            new FavoritesService(Path.Combine(FileSystem.AppDataDirectory, "favorites.json")));
        builder.Services.AddSingleton<IWeatherService, WeatherService>();

        // ViewModele
        builder.Services.AddTransient<FavoritesViewModel>();
        builder.Services.AddTransient<WeatherViewModel>();
        builder.Services.AddTransient<CityFormViewModel>();
        builder.Services.AddTransient<SettingsViewModel>();

        // widoki
        builder.Services.AddTransient<FavoritesPage>();
        builder.Services.AddTransient<WeatherPage>();
        builder.Services.AddTransient<CityFormPage>();
        builder.Services.AddTransient<SettingsPage>();

        return builder.Build();
    }
}