using RowerPogoda.Models;
using RowerPogoda.Tests.Fakes;
using RowerPogoda.ViewModels;

namespace RowerPogoda.Tests;

/// <summary>Testy ViewModelu listy ulubionych miast (stan pusty, ładowanie, usuwanie).</summary>
public class FavoritesViewModelTests
{
    [Fact]
    public async Task LoadAsync_NoCities_SetsEmptyState()
    {
        var vm = new FavoritesViewModel(new InMemoryFavoritesService());

        await vm.LoadAsync();

        Assert.True(vm.IsEmpty);
        Assert.Empty(vm.Cities);
    }

    [Fact]
    public async Task LoadAsync_WithCities_FillsCollectionAndClearsEmptyState()
    {
        var service = new InMemoryFavoritesService();
        await service.SaveAsync(new City { Name = "Warszawa" });
        await service.SaveAsync(new City { Name = "Kraków" });
        var vm = new FavoritesViewModel(service);

        await vm.LoadAsync();

        Assert.False(vm.IsEmpty);
        Assert.Equal(2, vm.Cities.Count);
    }

    [Fact]
    public async Task LoadAsync_CalledTwice_DoesNotDuplicateItems()
    {
        var service = new InMemoryFavoritesService();
        await service.SaveAsync(new City { Name = "Gdańsk" });
        var vm = new FavoritesViewModel(service);

        await vm.LoadAsync();
        await vm.LoadAsync();

        Assert.Single(vm.Cities);
    }

    [Fact]
    public async Task DeleteCommand_RemovesCityAndRefreshesList()
    {
        var service = new InMemoryFavoritesService();
        var city = new City { Name = "Poznań" };
        await service.SaveAsync(city);
        var vm = new FavoritesViewModel(service);
        await vm.LoadAsync();

        await vm.DeleteCommand.ExecuteAsync(city);

        Assert.Empty(vm.Cities);
        Assert.True(vm.IsEmpty);
        Assert.Empty(await service.GetAllAsync());
    }
}
