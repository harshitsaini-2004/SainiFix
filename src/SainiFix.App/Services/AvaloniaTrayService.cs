using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using Microsoft.Extensions.Logging;
using SainiFix.Core.Interfaces;
using SainiFix.Core.Models;

namespace SainiFix.App.Services;

/// <summary>Tray icon (menu bar on macOS) with Show, Hide, Settings, About and Exit.</summary>
public sealed class AvaloniaTrayService : ITrayService
{
    private readonly IWindowService _windows;
    private readonly INavigationService _navigation;
    private readonly IApplicationLifecycleService _lifecycle;
    private readonly ILogger<AvaloniaTrayService> _logger;
    private TrayIcon? _trayIcon;

    public AvaloniaTrayService(
        IWindowService windows,
        INavigationService navigation,
        IApplicationLifecycleService lifecycle,
        ILogger<AvaloniaTrayService> logger)
    {
        _windows = windows;
        _navigation = navigation;
        _lifecycle = lifecycle;
        _logger = logger;
    }

    public void Initialize()
    {
        if (_trayIcon is not null || Application.Current is null)
        {
            return;
        }

        try
        {
            var menu = new NativeMenu();
            menu.Add(CreateItem("Show SainiFix", _windows.Show));
            menu.Add(CreateItem("Hide SainiFix", _windows.Hide));
            menu.Add(new NativeMenuItemSeparator());
            menu.Add(CreateItem("Settings", () => _navigation.ShowSettings(SettingsSection.General)));
            menu.Add(CreateItem("About", () => _navigation.ShowSettings(SettingsSection.About)));
            menu.Add(new NativeMenuItemSeparator());
            menu.Add(CreateItem("Exit", _lifecycle.RequestExit));

            _trayIcon = new TrayIcon
            {
                Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://SainiFix/Assets/sainifix.png"))),
                ToolTipText = "SainiFix",
                Menu = menu,
                IsVisible = true,
            };
            _trayIcon.Clicked += (_, _) =>
            {
                _logger.LogInformation("Tray icon clicked");
                _windows.Toggle();
            };

            TrayIcon.SetIcons(Application.Current, new TrayIcons { _trayIcon });
            _logger.LogInformation("Tray icon created");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tray icon could not be created; the app stays usable without it");
        }
    }

    public void Dispose()
    {
        if (_trayIcon is not null)
        {
            _trayIcon.IsVisible = false;
            _trayIcon.Dispose();
            _trayIcon = null;
        }
    }

    private NativeMenuItem CreateItem(string header, Action action)
    {
        var item = new NativeMenuItem(header);
        item.Click += (_, _) =>
        {
            _logger.LogInformation("Tray menu: {Item}", header);
            action();
        };
        return item;
    }
}
