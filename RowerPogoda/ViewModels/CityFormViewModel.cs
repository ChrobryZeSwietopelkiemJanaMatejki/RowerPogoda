using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RowerPogoda.Helpers;
using RowerPogoda.Models;
using RowerPogoda.Services;
using RowerPogoda.Resources.Strings;
using CommunityToolkit.Maui.Alerts;
using System;
using System.Collections.Generic;
using System.Text;

namespace RowerPogoda.ViewModels;

// ViewModel obsługujący formularz dodawania i edycji miasta w ulubionych
public partial class CityFormViewModel : ObservableObject, IQueryAttributable
{
    private readonly IFavoritesService _favorites;
    private City _city = new();

    // Pola formularza zbindowane z widokiem
    [ObservableProperty] private string name = "";
    [ObservableProperty] private string latitude = "";
    [ObservableProperty] private string longitude = "";
    [ObservableProperty] private string error = "";
    [ObservableProperty] private string title = AppResources.TitleNewCity;

    // Inicjalizuje ViewModel serwisem ulubionych miast
    public CityFormViewModel(IFavoritesService favorites) => _favorites = favorites;

    // Wczytuje dane miasta do edycji, jeśli w parametrach nawigacji przekazano cityId
    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("cityId", out var id)) return;
        var city = await _favorites.GetAsync(id.ToString()!);
        if (city == null) return;
        _city = city;
        Title = AppResources.TitleEditCity;
        Name = city.Name;
        Latitude = city.Latitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
        Longitude = city.Longitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    // Waliduje dane, zapisuje miasto do ulubionych, wyświetla powiadomienie i wraca na poprzedni ekran
    [RelayCommand]
    private async Task SaveAsync()
    {
        var err = CityValidator.Validate(Name, Latitude, Longitude);
        if (err != null) { Error = err; return; }

        _city.Name = Name.Trim();
        _city.Latitude = CityValidator.ParseDouble(Latitude);
        _city.Longitude = CityValidator.ParseDouble(Longitude);
        await _favorites.SaveAsync(_city);
        try { await Snackbar.Make(AppResources.ToastSaved, duration: TimeSpan.FromSeconds(2)).Show(); }
        catch (Exception) { }
        await Shell.Current.GoToAsync("..");
    }
}