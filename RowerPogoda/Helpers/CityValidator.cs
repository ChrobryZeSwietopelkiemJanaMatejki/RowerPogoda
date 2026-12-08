using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace RowerPogoda.Helpers;

// Walidacja danych miasta i parsowanie liczb zmiennoprzecinkowych niezależnie od separatora dziesiętnego
public static class CityValidator
{
    // Zamienia tekst (z kropką lub przecinkiem) na double; rzuca wyjątek przy błędnym formacie
    public static double ParseDouble(string text)
        => double.Parse(text.Trim().Replace(',', '.'), CultureInfo.InvariantCulture);

    // Bezpiecznie próbuje sparsować tekst na double, zwracając true/false bez rzucania wyjątku
    private static bool TryParse(string? text, out double value)
    {
        value = 0;
        return !string.IsNullOrWhiteSpace(text) &&
               double.TryParse(text.Trim().Replace(',', '.'), NumberStyles.Float,
                               CultureInfo.InvariantCulture, out value);
    }

    // Sprawdza poprawność nazwy oraz współrzędnych; zwraca komunikat błędu lub null, gdy wszystko jest ok
    public static string? Validate(string? name, string? lat, string? lon)
    {
        if (string.IsNullOrWhiteSpace(name)) return "Podaj nazwę miasta.";
        if (name.Trim().Length < 2) return "Podaj min. 2 znaki.";
        if (!TryParse(lat, out var la) || la < -90 || la > 90)
            return "Szerokość geograficzna: liczba od -90 do 90.";
        if (!TryParse(lon, out var lo) || lo < -180 || lo > 180)
            return "Długość geograficzna: liczba od -180 do 180.";
        return null;
    }
}