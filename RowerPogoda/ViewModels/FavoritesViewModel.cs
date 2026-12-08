using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RowerPogoda.Models;
using RowerPogoda.Services;

namespace RowerPogoda.ViewModels;

// ViewModel zarządzający listą ulubionych miast i akcjami na niej wykonywanymi
public partial class FavoritesViewModel : ObservableObject
{
    private readonly IFavoritesService _favorites;

    // Kolekcja ulubionych miast wyświetlana w widoku
    public ObservableCollection<City> Cities { get; } = new();

    // Informuje widok, czy lista ulubionych miast jest pusta
    [ObservableProperty] private bool isEmpty;

    // Inicjalizuje ViewModel serwisem ulubionych miast
    public FavoritesViewModel(IFavoritesService favorites) => _favorites = favorites;

    // Wczytuje listę ulubionych miast z pliku JSON i aktualizuje stan pustej listy
    public async Task LoadAsync()
    {
        Cities.Clear();
        foreach (var c in await _favorites.GetAllAsync()) Cities.Add(c);
        IsEmpty = Cities.Count == 0;
    }

    // Przechodzi do formularza dodawania nowego miasta
    [RelayCommand]
    private Task AddAsync() => Shell.Current.GoToAsync("CityFormPage");

    // Przechodzi do formularza edycji wybranego miasta
    [RelayCommand]
    private Task EditAsync(City city) => Shell.Current.GoToAsync($"CityFormPage?cityId={city.Id}");

    // Przechodzi na stronę pogody dla wybranego miasta
    [RelayCommand]
    private Task OpenAsync(City city) => Shell.Current.GoToAsync($"//WeatherPage?cityId={city.Id}");

    // Usuwa wybrane miasto z ulubionych i odświeża listę
    [RelayCommand]
    private async Task DeleteAsync(City city)
    {
        await _favorites.DeleteAsync(city.Id);
        await LoadAsync();
    }
}