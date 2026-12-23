using SainiFix.Core.Models;

namespace SainiFix.Core.Validation;

/// <summary>Normalizes settings so invalid stored values can never produce an unusable window.</summary>
public static class SettingsValidator
{
    public const double MinOpacity = 0.65, MaxOpacity = 1.0;
    public const double MinWidth = 340, MaxWidth = 720;
    public const double MinHeight = 420, MaxHeight = 900;

    private static readonly string[] ValidThemes = ["System", "Dark", "Light"];

    public static AppSettings Normalize(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var theme = ValidThemes.FirstOrDefault(
            t => string.Equals(t, settings.Theme, StringComparison.OrdinalIgnoreCase)) ?? "Dark";

        return settings with
        {
            Theme = theme,
            Shortcut = string.IsNullOrWhiteSpace(settings.Shortcut) ? AppSettings.DefaultShortcut : settings.Shortcut.Trim(),
            Opacity = Clamp(settings.Opacity, MinOpacity, MaxOpacity, 1.0),
            WindowWidth = Clamp(settings.WindowWidth, MinWidth, MaxWidth, 420),
            WindowHeight = Clamp(settings.WindowHeight, MinHeight, MaxHeight, 560),
            WindowX = IsFinite(settings.WindowX) ? settings.WindowX : null,
            WindowY = IsFinite(settings.WindowY) ? settings.WindowY : null,
        };
    }

    private static bool IsFinite(double? value) => value is { } v && double.IsFinite(v);

    private static double Clamp(double value, double min, double max, double fallback) =>
        double.IsFinite(value) ? Math.Clamp(value, min, max) : fallback;
}
