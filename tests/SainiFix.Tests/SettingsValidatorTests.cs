using SainiFix.Core.Models;
using SainiFix.Core.Validation;

namespace SainiFix.Tests;

public class SettingsValidatorTests
{
    [Fact]
    public void Invalid_theme_falls_back_to_dark() =>
        Assert.Equal("Dark", SettingsValidator.Normalize(new AppSettings { Theme = "Neon" }).Theme);

    [Fact]
    public void Opacity_is_clamped_to_supported_range()
    {
        Assert.Equal(0.65, SettingsValidator.Normalize(new AppSettings { Opacity = 0.1 }).Opacity);
        Assert.Equal(1.0, SettingsValidator.Normalize(new AppSettings { Opacity = 5 }).Opacity);
    }

    [Fact]
    public void Window_size_is_clamped()
    {
        var result = SettingsValidator.Normalize(new AppSettings { WindowWidth = 10, WindowHeight = 5000 });
        Assert.Equal(340, result.WindowWidth);
        Assert.Equal(900, result.WindowHeight);
    }

    [Fact]
    public void Blank_shortcut_resets_to_default() =>
        Assert.Equal("Alt+X", SettingsValidator.Normalize(new AppSettings { Shortcut = "  " }).Shortcut);
}
