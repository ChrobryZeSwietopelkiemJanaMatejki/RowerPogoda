using RowerPogoda.Helpers;

namespace RowerPogoda.Tests;

/// <summary>Testy reguły oceniającej, czy pogoda pozwala na jazdę na rowerze.</summary>
public class BikeRuleTests
{
    [Fact]
    public void CanRide_GoodWeather_ReturnsTrue()
        => Assert.True(BikeRule.CanRide(precipitation: 0, windSpeed: 10, maxWind: 25, temperature: 15));

    [Theory]
    [InlineData(0.2)]
    [InlineData(1.5)]
    [InlineData(10)]
    public void CanRide_Rain_ReturnsFalse(double precipitation)
        => Assert.False(BikeRule.CanRide(precipitation, windSpeed: 5, maxWind: 25, temperature: 15));

    [Fact]
    public void CanRide_WindAboveLimit_ReturnsFalse()
        => Assert.False(BikeRule.CanRide(0, windSpeed: 30, maxWind: 25, temperature: 15));

    [Theory]
    [InlineData(0.1, 25, 0)]   // wartości graniczne są jeszcze akceptowalne
    [InlineData(0.0, 25, 0)]
    [InlineData(0.1, 0, 30)]
    public void CanRide_BoundaryValues_ReturnsTrue(double precipitation, double windSpeed, double temperature)
        => Assert.True(BikeRule.CanRide(precipitation, windSpeed, maxWind: 25, temperature));

    [Fact]
    public void CanRide_BelowFreezing_ReturnsFalse()
        => Assert.False(BikeRule.CanRide(0, windSpeed: 5, maxWind: 25, temperature: -0.5));

    [Fact]
    public void CanRide_RespectsUserMaxWindSetting()
    {
        // ten sam wiatr: za mocny dla ostrożnego użytkownika, ok dla odważniejszego
        Assert.False(BikeRule.CanRide(0, windSpeed: 20, maxWind: 15, temperature: 10));
        Assert.True(BikeRule.CanRide(0, windSpeed: 20, maxWind: 30, temperature: 10));
    }
}
