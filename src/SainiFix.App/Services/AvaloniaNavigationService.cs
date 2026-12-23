using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SainiFix.App.ViewModels;
using SainiFix.App.Views;
using SainiFix.Core.Interfaces;
using SainiFix.Core.Models;

namespace SainiFix.App.Services;

/// <summary>Opens the settings window once and re-focuses it on later requests.</summary>
public sealed class AvaloniaNavigationService : INavigationService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<AvaloniaNavigationService> _logger;
    private SettingsWindow? _settingsWindow;

    public AvaloniaNavigationService(IServiceProvider services, ILogger<AvaloniaNavigationService> logger)
    {
        _services = services;
        _logger = logger;
    }

    public void ShowSettings(SettingsSection section)
    {
        _logger.LogInformation("Settings requested: {Section}", section);
        if (_settingsWindow is { DataContext: SettingsViewModel existing })
        {
            existing.SelectedSection = section;
            _settingsWindow.Activate();
            return;
        }

        var viewModel = _services.GetRequiredService<SettingsViewModel>();
        viewModel.SelectedSection = section;

        var window = new SettingsWindow { DataContext = viewModel };
        window.Closed += (_, _) => _settingsWindow = null;
        _settingsWindow = window;
        window.Show();
    }
}
