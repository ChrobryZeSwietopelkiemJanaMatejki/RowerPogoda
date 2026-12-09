# RowerPogoda – Pogoda dla rowerzysty

Aplikacja mobilna i desktopowa w technologii **.NET MAUI** (.NET 10), która na podstawie aktualnej pogody z darmowego API [Open-Meteo](https://open-meteo.com/) informuje, czy danego dnia warto jechać na rowerze.

Projekt zaliczeniowy nr 6 – Bartłomiej Jankowski, klasa IV tp, TEB Edukacja w Płocku, rok szkolny 2026/2027.

## Funkcje

- Pogoda dla wpisanego miasta: temperatura, opad, wiatr (API Open-Meteo, bez klucza).
- Ocena **„Jazda: TAK / NIE”**: jazda jest zalecana, gdy opad nie przekracza 0,1 mm, wiatr nie przekracza progu z ustawień, a temperatura wynosi co najmniej 0 °C.
- Pogoda dla **bieżącej lokalizacji (GPS)** – przycisk „Moja lokalizacja”.
- **Ulubione miasta**: dodawanie, edycja i usuwanie; zapis w pliku JSON (`FileSystem.AppDataDirectory`).
- Formularz miasta z **walidacją** pól i czytelnymi komunikatami.
- **Ustawienia** w `Preferences`: maksymalna prędkość wiatru (5–60 km/h) i język.
- Trzy wersje językowe (polski, angielski, rosyjski) – pliki `.resx`; zmiana języka działa po restarcie aplikacji.
- Obsługa stanów ekranu: pusta lista, ładowanie, błąd, brak internetu, nieznalezione miasto.
- Komunikaty Snackbar (CommunityToolkit.Maui) i opisy dla czytników ekranu (`SemanticProperties`).
- NOWA WERSJA: Czarny motyw

## Technologie

.NET MAUI (.NET 10), XAML, wzorzec MVVM (CommunityToolkit.Mvvm), CommunityToolkit.Maui, `HttpClient` + `System.Text.Json`, wstrzykiwanie zależności w `MauiProgram.cs`, xUnit.

## Struktura repozytorium

```
RowerPogoda/            projekt aplikacji
  Models/               City, WeatherInfo
  Helpers/              BikeRule, CityValidator
  Services/             FavoritesService (JSON), WeatherService (API)
  ViewModels/           Favorites-, Weather-, CityForm-, SettingsViewModel
  Views/                strony XAML
  Resources/Strings/    AppResources.resx (PL), .en.resx, .ru.resx
RowerPogoda.Tests/      testy jednostkowe xUnit
docs/                   dokumentacja PDF
docs/zrzuty/            zrzuty ekranu wszystkich ekranów
```

## Uruchomienie

### Windows (z kodu źródłowego)

1. Zainstaluj Visual Studio 2022 z obciążeniem **Programowanie aplikacji mobilnych w .NET**.
2. Otwórz plik `RowerPogoda.sln`.
3. Na pasku narzędzi wybierz **Windows Machine** i uruchom aplikację (F5).

Wymagany jest Windows 10 (1809) lub nowszy oraz połączenie z internetem. Dla funkcji GPS włącz usługi lokalizacji w systemie.

### Android (plik APK)

1. W zakładce **[Releases](../../releases)** pobierz plik `RowerPogoda_Release.apk` na telefon.
2. Otwórz plik i zezwól na instalację z nieznanych źródeł.
3. Uruchom aplikację; zgodę na lokalizację wyrażasz dopiero po kliknięciu „Moja lokalizacja”.

## Testy

Projekt `RowerPogoda.Tests` zawiera 10 testów jednostkowych (reguła `BikeRule`, walidator `CityValidator`, serwis `FavoritesService`). Uruchomienie:

```bash
dotnet test
```

Scenariusze testów ręcznych opisano w dokumentacji (`docs/`).

## Dokumentacja i zrzuty ekranu

- Dokumentacja projektu: `docs/Jankowski_Bartlomiej_ProjektMAUI.pdf`
- Zrzuty ekranu: `docs/zrzuty/`

## Źródło danych

Dane pogodowe i geokodowanie: [Open-Meteo](https://open-meteo.com/) (darmowe API, bez klucza).

