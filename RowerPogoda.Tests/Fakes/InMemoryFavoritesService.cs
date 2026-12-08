using RowerPogoda.Models;
using RowerPogoda.Services;

namespace RowerPogoda.Tests.Fakes;

/// <summary>Serwis ulubionych trzymający dane w pamięci - na potrzeby testów ViewModelu.</summary>
public sealed class InMemoryFavoritesService : IFavoritesService
{
    private readonly List<City> _cities = new();

    public Task<List<City>> GetAllAsync() => Task.FromResult(_cities.ToList());

    public Task<City?> GetAsync(string id) => Task.FromResult(_cities.FirstOrDefault(c => c.Id == id));

    public Task SaveAsync(City city)
    {
        var index = _cities.FindIndex(c => c.Id == city.Id);
        if (index >= 0) _cities[index] = city; else _cities.Add(city);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string id)
    {
        _cities.RemoveAll(c => c.Id == id);
        return Task.CompletedTask;
    }
}
