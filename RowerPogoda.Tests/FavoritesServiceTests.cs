using RowerPogoda.Models;
using RowerPogoda.Services;

namespace RowerPogoda.Tests;

/// <summary>Testy serwisu ulubionych miast zapisującego dane w pliku JSON (CRUD i trwałość danych).</summary>
public sealed class FavoritesServiceTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"favorites-{Guid.NewGuid():N}.json");

    private FavoritesService CreateService() => new(_path);

    private static City NewCity(string name, double lat = 52, double lon = 21)
        => new() { Name = name, Latitude = lat, Longitude = lon };

    public void Dispose()
    {
        if (File.Exists(_path)) File.Delete(_path);
    }

    [Fact]
    public async Task GetAllAsync_NoFile_ReturnsEmptyList()
        => Assert.Empty(await CreateService().GetAllAsync());

    [Fact]
    public async Task SaveAsync_NewCity_IsAddedToList()
    {
        var service = CreateService();
        await service.SaveAsync(NewCity("Poznań", 52.4, 16.9));

        var all = await service.GetAllAsync();

        var city = Assert.Single(all);
        Assert.Equal("Poznań", city.Name);
        Assert.Equal(52.4, city.Latitude);
        Assert.Equal(16.9, city.Longitude);
    }

    [Fact]
    public async Task SaveAsync_ExistingId_UpdatesInsteadOfDuplicating()
    {
        var service = CreateService();
        var city = NewCity("Lodz");
        await service.SaveAsync(city);

        city.Name = "Łódź";
        await service.SaveAsync(city);

        var all = await service.GetAllAsync();
        Assert.Single(all);
        Assert.Equal("Łódź", all[0].Name);
    }

    [Fact]
    public async Task GetAsync_ExistingId_ReturnsCity()
    {
        var service = CreateService();
        var city = NewCity("Wrocław");
        await service.SaveAsync(city);

        var found = await service.GetAsync(city.Id);

        Assert.NotNull(found);
        Assert.Equal("Wrocław", found!.Name);
    }

    [Fact]
    public async Task GetAsync_UnknownId_ReturnsNull()
    {
        var service = CreateService();
        await service.SaveAsync(NewCity("Gdynia"));

        Assert.Null(await service.GetAsync("nie-ma-takiego-id"));
    }

    [Fact]
    public async Task DeleteAsync_RemovesOnlyChosenCity()
    {
        var service = CreateService();
        var a = NewCity("A1");
        var b = NewCity("B2");
        await service.SaveAsync(a);
        await service.SaveAsync(b);

        await service.DeleteAsync(a.Id);

        var all = await service.GetAllAsync();
        Assert.Single(all);
        Assert.Equal(b.Id, all[0].Id);
    }

    [Fact]
    public async Task DeleteAsync_UnknownId_DoesNotChangeList()
    {
        var service = CreateService();
        await service.SaveAsync(NewCity("Szczecin"));

        await service.DeleteAsync("brak");

        Assert.Single(await service.GetAllAsync());
    }

    [Fact]
    public async Task Data_SurvivesCreatingNewServiceInstance()
    {
        // symulacja zamknięcia i ponownego uruchomienia aplikacji
        await CreateService().SaveAsync(NewCity("Lublin", 51.25, 22.57));

        var afterRestart = await CreateService().GetAllAsync();

        var city = Assert.Single(afterRestart);
        Assert.Equal("Lublin", city.Name);
        Assert.Equal(22.57, city.Longitude);
    }
}
