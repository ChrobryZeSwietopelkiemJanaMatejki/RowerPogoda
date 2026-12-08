using System.Globalization;
using RowerPogoda.Services;
using RowerPogoda.Tests.Fakes;

namespace RowerPogoda.Tests;

/// <summary>Testy serwisu pogodowego (Open-Meteo) na podstawionych odpowiedziach HTTP.</summary>
public class WeatherServiceTests
{
    private static WeatherService CreateService(StubHttpMessageHandler handler) => new(new HttpClient(handler));

    [Fact]
    public async Task FindCityAsync_ResultFound_MapsToCity()
    {
        var handler = StubHttpMessageHandler.Json(
            """{"results":[{"name":"Kraków","latitude":50.06143,"longitude":19.93658}]}""");

        var city = await CreateService(handler).FindCityAsync("Kraków");

        Assert.NotNull(city);
        Assert.Equal("Kraków", city!.Name);
        Assert.Equal(50.06143, city.Latitude);
        Assert.Equal(19.93658, city.Longitude);
    }

    [Fact]
    public async Task FindCityAsync_NoResults_ReturnsNull()
    {
        // Open-Meteo przy braku dopasowań zwraca obiekt bez pola "results"
        var handler = StubHttpMessageHandler.Json("""{"generationtime_ms":0.5}""");

        Assert.Null(await CreateService(handler).FindCityAsync("xyzxyz"));
    }

    [Fact]
    public async Task FindCityAsync_EscapesCityNameInUrl()
    {
        var handler = StubHttpMessageHandler.Json("{}");

        await CreateService(handler).FindCityAsync("Nowy Sącz");

        Assert.Contains("name=Nowy%20S%C4%85cz", handler.LastRequestUri!.AbsoluteUri);
    }

    [Fact]
    public async Task GetWeatherAsync_ParsesCurrentWeather()
    {
        var handler = StubHttpMessageHandler.Json(
            """{"current":{"temperature_2m":12.5,"precipitation":0.3,"wind_speed_10m":18.2}}""");

        var weather = await CreateService(handler).GetWeatherAsync(52.23, 21.01);

        Assert.Equal(12.5, weather.Temperature);
        Assert.Equal(0.3, weather.Precipitation);
        Assert.Equal(18.2, weather.WindSpeed);
    }

    [Fact]
    public async Task GetWeatherAsync_UsesDotInCoordinatesRegardlessOfCulture()
    {
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("pl-PL"); // w polskiej kulturze separatorem jest przecinek
        try
        {
            var handler = StubHttpMessageHandler.Json(
                """{"current":{"temperature_2m":1,"precipitation":0,"wind_speed_10m":2}}""");

            await CreateService(handler).GetWeatherAsync(52.23, 21.01);

            var url = handler.LastRequestUri!.AbsoluteUri;
            Assert.Contains("latitude=52.23", url);
            Assert.Contains("longitude=21.01", url);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public async Task GetWeatherAsync_NoInternet_ThrowsHttpRequestException()
    {
        var service = CreateService(StubHttpMessageHandler.NoInternet());

        await Assert.ThrowsAsync<HttpRequestException>(() => service.GetWeatherAsync(52, 21));
    }
}
