using RowerPogoda.Helpers;

namespace RowerPogoda.Tests;

/// <summary>Testy walidatora formularza miasta oraz parsowania liczb.</summary>
public class CityValidatorTests
{
    [Fact]
    public void Validate_CorrectData_ReturnsNull()
        => Assert.Null(CityValidator.Validate("Warszawa", "52.23", "21.01"));

    [Fact]
    public void Validate_CommaAsDecimalSeparator_IsAccepted()
        => Assert.Null(CityValidator.Validate("Kraków", "50,06", "19,94"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_EmptyName_ReturnsError(string? name)
        => Assert.Equal("Podaj nazwę miasta.", CityValidator.Validate(name, "52", "21"));

    [Fact]
    public void Validate_NameTooShort_ReturnsError()
        => Assert.Equal("Podaj min. 2 znaki.", CityValidator.Validate(" A ", "52", "21"));

    [Theory]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("91")]
    [InlineData("-90.1")]
    public void Validate_InvalidLatitude_ReturnsError(string? lat)
        => Assert.Equal("Szerokość geograficzna: liczba od -90 do 90.", CityValidator.Validate("Gdańsk", lat, "18"));

    [Theory]
    [InlineData("x")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("181")]
    [InlineData("-180.5")]
    public void Validate_InvalidLongitude_ReturnsError(string? lon)
        => Assert.Equal("Długość geograficzna: liczba od -180 do 180.", CityValidator.Validate("Gdańsk", "54", lon));

    [Theory]
    [InlineData("90", "180")]
    [InlineData("-90", "-180")]
    [InlineData("0", "0")]
    public void Validate_BoundaryCoordinates_AreAccepted(string lat, string lon)
        => Assert.Null(CityValidator.Validate("Biegun", lat, lon));

    [Theory]
    [InlineData("52.5", 52.5)]
    [InlineData("52,5", 52.5)]
    [InlineData("  -3,25 ", -3.25)]
    public void ParseDouble_AcceptsDotAndComma(string text, double expected)
        => Assert.Equal(expected, CityValidator.ParseDouble(text));

    [Fact]
    public void ParseDouble_InvalidText_ThrowsFormatException()
        => Assert.Throws<FormatException>(() => CityValidator.ParseDouble("abc"));
}
