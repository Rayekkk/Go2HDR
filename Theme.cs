using System.Windows;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;

namespace Go2HDR;

// WPF-UI's Fluent theme, which follows the Windows accent colour, plus the house styles.
internal static class Theme
{
    // Mica shows through wherever a page leaves its background transparent.
    internal const WindowBackdropType Backdrop = WindowBackdropType.Mica;

    private static readonly Uri SharedStyles = new("pack://application:,,,/Go2HDR;component/Themes/Shared.xaml");

    // theme: "Light", "Dark" or anything else to follow Windows.
    internal static void Load(Application app, string theme)
    {
        // Added after WPF-UI's dictionaries, so the house styles' BasedOn lookups find its styles.
        if (app.Resources.MergedDictionaries.All(d => d.Source != SharedStyles))
        {
            app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = SharedStyles });
        }
        Apply(theme);
    }

    internal static void Apply(string theme)
    {
        switch (theme)
        {
            case "Light":
                ApplicationThemeManager.Apply(ApplicationTheme.Light, Backdrop, updateAccent: true);
                break;
            case "Dark":
                ApplicationThemeManager.Apply(ApplicationTheme.Dark, Backdrop, updateAccent: true);
                break;
            default:
                ApplicationThemeManager.ApplySystemTheme(updateAccent: true);
                break;
        }
    }
}
