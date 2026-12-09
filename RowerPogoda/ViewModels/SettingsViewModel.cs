using CommunityToolkit.Mvvm.ComponentModel;

namespace RowerPogoda.ViewModels;

// ViewModel zarządzający ustawieniami aplikacji (limit wiatru, język i motyw)
public partial class SettingsViewModel : ObservableObject
{
    // Kody języków odpowiadające kolejnym pozycjom na liście Languages
    private static readonly string[] Codes = { "pl", "en", "ru" };

    // Dostępne opcje języka wyświetlane w widoku ustawień
    public List<string> Languages { get; } = new() { "Polski", "English", "Русский" };

    // Maksymalna dopuszczalna prędkość wiatru dla jazdy na rowerze
    [ObservableProperty] private double maxWind = Preferences.Get("max_wind", 25.0);

    // Indeks aktualnie wybranego języka na liście Languages
    [ObservableProperty]
    private int selectedLanguageIndex =
        Math.Max(0, Array.IndexOf(Codes, Preferences.Get("lang", "pl")));

    // Stan trybu ciemnego zapisany w preferencjach aplikacji
    [ObservableProperty]
    private bool isDarkTheme = Preferences.Get("dark_theme", false);

    // Zapisuje nową wartość maksymalnego wiatru w preferencjach aplikacji
    partial void OnMaxWindChanged(double value) => Preferences.Set("max_wind", value);

    // Zapisuje wybrany kod języka w preferencjach, jeśli indeks mieści się w zakresie
    partial void OnSelectedLanguageIndexChanged(int value)
    {
        if (value >= 0 && value < Codes.Length)
            Preferences.Set("lang", Codes[value]);
    }

    // Zapisuje wybór trybu ciemnego i od razu przełącza motyw aplikacji
    partial void OnIsDarkThemeChanged(bool value)
    {
        Preferences.Set("dark_theme", value);
        if (Application.Current is not null)
            Application.Current.UserAppTheme = value ? AppTheme.Dark : AppTheme.Light;
    }
}