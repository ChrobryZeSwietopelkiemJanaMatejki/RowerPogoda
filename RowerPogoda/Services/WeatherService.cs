using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using RowerPogoda.Models;

namespace RowerPogoda.Services;

// Interfejs serwisu pogodowego do wyszukiwania miast i pobierania aktualnej pogody
public interface IWeatherService
{
    // Wyszukuje miasto po nazwie i zwraca jego dane lub null, gdy nie znaleziono
    Task<City?> FindCityAsync(string name);

    // Pobiera aktualne dane pogodowe dla podanych współrzędnych geograficznych
    Task<WeatherInfo> GetWeatherAsync(double lat, double lon);
}

// Serwis pobierający dane pogodowe i geokodowanie z API Open-Meteo
public class WeatherService : IWeatherService
{
    private readonly HttpClient _http;

    // Inicjalizuje serwis z klientem HTTP używanym do zapytań do API
    public WeatherService(HttpClient http) => _http = http;

    // Szuka pierwszego dopasowanego miasta w API geokodowania i mapuje wynik na model City
    public async Task<City?> FindCityAsync(string name)
    {
        var url = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(name)}&count=1&language=pl";
        var dto = await _http.GetFromJsonAsync<GeoDto>(url);
        var r = dto?.Results?.FirstOrDefault();
        return r == null ? null : new City { Name = r.Name, Latitude = r.Latitude, Longitude = r.Longitude };
    }

    // Pobiera temperaturę, opady i prędkość wiatru dla podanej lokalizacji i zwraca WeatherInfo
    public async Task<WeatherInfo> GetWeatherAsync(double lat, double lon)
    {
        var la = lat.ToString(CultureInfo.InvariantCulture);
        var lo = lon.ToString(CultureInfo.InvariantCulture);
        var url = $"https://api.open-meteo.com/v1/forecast?latitude={la}&longitude={lo}&current=temperature_2m,precipitation,wind_speed_10m";
        var dto = await _http.GetFromJsonAsync<ForecastDto>(url);
        var c = dto!.Current;
        return new WeatherInfo(c.Temperature, c.Precipitation, c.Wind);
    }

    // Modele pomocnicze (DTO) do deserializacji odpowiedzi JSON z API
    private class GeoDto { [JsonPropertyName("results")] public List<GeoItem>? Results { get; set; } }
    private class GeoItem
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("latitude")] public double Latitude { get; set; }
        [JsonPropertyName("longitude")] public double Longitude { get; set; }
    }
    private class ForecastDto { [JsonPropertyName("current")] public CurrentDto Current { get; set; } = new(); }
    private class CurrentDto
    {
        [JsonPropertyName("temperature_2m")] public double Temperature { get; set; }
        [JsonPropertyName("precipitation")] public double Precipitation { get; set; }
        [JsonPropertyName("wind_speed_10m")] public double Wind { get; set; }
    }
}