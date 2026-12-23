using Microsoft.Extensions.Logging;
using SainiFix.App.Views;
using SainiFix.Core.Interfaces;

namespace SainiFix.App.Services;

/// <summary>Controls the main overlay window. The window is attached once it has been created.</summary>
public sealed class AvaloniaWindowService : IWindowService
{
    private readonly ILogger<AvaloniaWindowService> _logger;
    private MainWindow? _window;

    public AvaloniaWindowService(ILogger<AvaloniaWindowService> logger) => _logger = logger;

    public void Attach(MainWindow window) => _window = window ?? throw new ArgumentNullException(nameof(window));

    public bool IsVisible => _window?.IsVisible ?? false;

    public void Show()
    {
        if (_window is null)
        {
            return;
        }

        if (!_window.IsVisible)
        {
            _window.Show();
            _logger.LogInformation("Window shown");
        }

        if (_window.WindowState == Avalonia.Controls.WindowState.Minimized)
        {
            _window.WindowState = Avalonia.Controls.WindowState.Normal;
        }

        _window.Activate();
    }

    public void Hide()
    {
        if (_window is { IsVisible: true })
        {
            _window.Hide();
            _logger.LogInformation("Window hidden");
        }
    }

    public void Toggle()
    {
        if (IsVisible)
        {
            Hide();
        }
        else
        {
            Show();
        }
    }

    public void ResetPlacement() => _window?.ResetPlacement();
}
