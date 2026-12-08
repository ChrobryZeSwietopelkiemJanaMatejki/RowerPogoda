using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using RowerPogoda.Models;

namespace RowerPogoda.Services;

// Interfejs serwisu zarządzającego listą ulubionych miast
public interface IFavoritesService
{
    // Pobiera wszystkie zapisane ulubione miasta
    Task<List<City>> GetAllAsync();

    // Pobiera miasto na podstawie jego identyfikatora
    Task<City?> GetAsync(string id);

    // Dodaje nowe miasto lub aktualizuje istniejące na liście ulubionych
    Task SaveAsync(City city);

    // Usuwa miasto o podanym identyfikatorze z listy ulubionych
    Task DeleteAsync(string id);
}

// Serwis przechowujący ulubione miasta w lokalnym pliku JSON
public class FavoritesService : IFavoritesService
{
    private readonly string _path;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    // Inicjalizuje serwis ścieżką do pliku przechowującego ulubione miasta
    public FavoritesService(string path) => _path = path;

    // Pobiera wszystkie zapisane miasta z pliku lub zwraca pustą listę, gdy plik nie istnieje
    public async Task<List<City>> GetAllAsync()
    {
        if (!File.Exists(_path)) return new();
        var json = await File.ReadAllTextAsync(_path);
        return JsonSerializer.Deserialize<List<City>>(json) ?? new();
    }

    // Zwraca miasto o wskazanym identyfikatorze lub null, gdy nie zostało znalezione
    public async Task<City?> GetAsync(string id)
        => (await GetAllAsync()).FirstOrDefault(c => c.Id == id);

    // Zapisuje nowe miasto lub nadpisuje istniejące o tym samym identyfikatorze w pliku JSON
    public async Task SaveAsync(City city)
    {
        var list = await GetAllAsync();
        var index = list.FindIndex(c => c.Id == city.Id);
        if (index >= 0) list[index] = city; else list.Add(city);
        await File.WriteAllTextAsync(_path, JsonSerializer.Serialize(list, Options));
    }

    // Usuwa miasto o podanym identyfikatorze i zapisuje zaktualizowaną listę w pliku JSON
    public async Task DeleteAsync(string id)
    {
        var list = await GetAllAsync();
        list.RemoveAll(c => c.Id == id);
        await File.WriteAllTextAsync(_path, JsonSerializer.Serialize(list, Options));
    }
}