using Avalonia;
using Avalonia.Styling;
using SainiFix.Core.Interfaces;

namespace SainiFix.App.Services;

/// <summary>Maps the stored theme name to an Avalonia theme variant.</summary>
public sealed class AvaloniaThemeService : IThemeService
{
    public void Apply(string theme)
    {
        if (Application.Current is null)
        {
            return;
        }

        Application.Current.RequestedThemeVariant = theme switch
        {
            "Light" => ThemeVariant.Light,
            "System" => ThemeVariant.Default,
            _ => ThemeVariant.Dark,
        };
    }
}
