using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RowerPogoda.Helpers;
using RowerPogoda.Models;
using CommunityToolkit.Maui.Alerts;
using RowerPogoda.Resources.Strings;
using RowerPogoda.Services;

namespace RowerPogoda.ViewModels;

// ViewModel obsługujący ekran pogody, wyszukiwanie miast, geolokalizację i ocenę warunków rowerowych
public partial class WeatherViewModel : ObservableObject, IQueryAttributable
{
    private readonly IWeatherService _weather;
    private readonly IFavoritesService _favorites;
    private City? _current;

    // Dane wyświetlane na ekranie pogody
    [ObservableProperty] private string cityName = "";
    [ObservableProperty] private string summary = "";
    [ObservableProperty] private string verdict = "";

    // Stany widoku wpływające na widoczność pustego ekranu, ładowania, błędu i wyniku
    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsEmptyState))]
    private bool isBusy;

    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsEmptyState))]
    private bool hasError;

    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsEmptyState))]
    private bool hasResult;

    // Komunikat błędu wyświetlany użytkownikowi
    [ObservableProperty] private string errorMessage = "";

    // Zwraca true, gdy widok nie ładuje danych, nie ma błędu i nie wyświetla jeszcze wyniku
    public bool IsEmptyState => !IsBusy && !HasError && !HasResult;

    // Inicjalizuje ViewModel serwisami pogody i ulubionych miast
    public WeatherViewModel(IWeatherService weather, IFavoritesService favorites)
    {
        _weather = weather;
        _favorites = favorites;
    }

    // Odbiera parametr cityId z nawigacji i automatycznie ładuje pogodę dla wybranego miasta
    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("cityId", out var id)) return;
        var city = await _favorites.GetAsync(id.ToString()!);
        if (city == null) return;
        CityName = city.Name;
        await ShowWeatherAsync(city);
    }

    // Wyszukuje miasto po nazwie wpisanej przez użytkownika i pobiera jego pogodę
    [RelayCommand]
    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(CityName))
        {
            SetError(AppResources.EnterCity);
            return;
        }
        try
        {
            IsBusy = true; HasError = false; HasResult = false;
            var city = await _weather.FindCityAsync(CityName.Trim());
            if (city == null) { SetError(AppResources.CityNotFound); return; }
            await ShowWeatherAsync(city);
        }
        catch (HttpRequestException) { SetError(AppResources.NoInternet); }
        catch (Exception) { SetError(AppResources.DownloadError); }
        finally { IsBusy = false; }
    }

    // Pobiera bieżącą lokalizację GPS urządzenia i wyświetla pogodę dla tej pozycji
    [RelayCommand]
    private async Task UseLocationAsync()
    {
        try
        {
            IsBusy = true; HasError = false; HasResult = false;
            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var loc = await Geolocation.Default.GetLocationAsync(request);
            if (loc == null) { SetError(AppResources.LocationFailed); return; }

            CityName = AppResources.MyLocation;
            await ShowWeatherAsync(new City
            {
                Name = AppResources.MyLocation,
                Latitude = loc.Latitude,
                Longitude = loc.Longitude
            });
        }
        catch (PermissionException) { SetError(AppResources.LocationNoPermission); }
        catch (FeatureNotEnabledException) { SetError(AppResources.LocationDisabled); }
        catch (Exception) { SetError(AppResources.LocationFailed); }
        finally { IsBusy = false; }
    }

    // Pobiera aktualną pogodę dla miasta, ocenia możliwość jazdy na rowerze i aktualizuje wynik
    private async Task ShowWeatherAsync(City city)
    {
        try
        {
            IsBusy = true; HasError = false; HasResult = false;
            var w = await _weather.GetWeatherAsync(city.Latitude, city.Longitude);
            var maxWind = Preferences.Get("max_wind", 25.0);
            _current = city;
            Summary = string.Format(AppResources.SummaryFormat,
                city.Name, w.Temperature, w.Precipitation, w.WindSpeed);
            Verdict = BikeRule.CanRide(w.Precipitation, w.WindSpeed, maxWind, w.Temperature)
                ? AppResources.RideYes : AppResources.RideNO;
            HasResult = true;
        }
        catch (HttpRequestException) { SetError(AppResources.NoInternet); }
        catch (Exception) { SetError(AppResources.DownloadError); }
        finally { IsBusy = false; }
    }

    // Dodaje aktualnie wyświetlane miasto do ulubionych, jeśli jeszcze tam nie istnieje
    [RelayCommand]
    private async Task AddFavoriteAsync()
    {
        if (_current == null) return;
        var all = await _favorites.GetAllAsync();
        if (all.Any(c => c.Name == _current.Name))
        {
            await ShowMessageAsync(AppResources.ToastExists);
            return;
        }
        await _favorites.SaveAsync(_current);
        await ShowMessageAsync(AppResources.ToastAdded);
    }

    // Wyświetla komunikat w Snackbarze, a w razie błędu w standardowym alercie
    private static async Task ShowMessageAsync(string text)
    {
        try
        {
            await Snackbar.Make(text, duration: TimeSpan.FromSeconds(2)).Show();
        }
        catch (Exception)
        {
            await Shell.Current.DisplayAlert("", text, "OK");
        }
    }

    // Ustawia treść błędu i przełącza widok w stan błędu
    private void SetError(string message)
    {
        ErrorMessage = message;
        HasError = true;
        HasResult = false;
    }
}