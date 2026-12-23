using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SainiFix.App.Services;
using SainiFix.Core.Interfaces;
using SainiFix.Core.Models;
using SainiFix.Core.Validation;

namespace SainiFix.App.ViewModels;

public sealed partial class MainViewModel : ObservableObject
{
    private readonly ISettingsStore _store;
    private readonly ShortcutManager _shortcuts;
    private readonly INavigationService _navigation;
    private readonly IWindowService _windows;
    private readonly IThemeService _themeService;
    private readonly IApplicationLifecycleService _lifecycle;
    private string? _appliedTheme;

    public MainViewModel(
        ISettingsStore store,
        ShortcutManager shortcuts,
        INavigationService navigation,
        IWindowService windows,
        IThemeService themeService,
        IApplicationLifecycleService lifecycle)
    {
        _store = store;
        _shortcuts = shortcuts;
        _navigation = navigation;
        _windows = windows;
        _themeService = themeService;
        _lifecycle = lifecycle;

        _store.Changed += (_, settings) => Sync(settings);
        _store.SaveFailed += (_, message) =>
        {
            HasError = true;
            StatusMessage = message;
        };
        _shortcuts.StateChanged += (_, _) => RefreshShortcutHint();
    }

    public string Title => "SainiFix";
    public string Tagline => "Your Desktop. Your Control.";
    public string Description =>
        "A compact floating panel that stays under your control. Drag it by the header, " +
        "resize it from its edges, hide it with the Hide button, and quit with Exit.";
    public string VersionText => $"Version {typeof(MainViewModel).Assembly.GetName().Version?.ToString(3) ?? "0.1.0"}";

    public ObservableCollection<string> ShortcutKeys { get; } = [];

    [ObservableProperty]
    private string _shortcutHint = string.Empty;

    [ObservableProperty]
    private bool _shortcutIsActive;

    [ObservableProperty]
    private string _statusMessage = "Loading settings…";

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private bool _alwaysOnTop = true;

    [ObservableProperty]
    private double _windowOpacity = 1.0;

    [ObservableProperty]
    private bool _reduceMotion;

    [ObservableProperty]
    private bool _isWelcomeVisible;

    /// <summary>Loads persisted settings and applies the saved theme. A load failure falls back to defaults and is logged.</summary>
    public async Task InitializeAsync()
    {
        await _store.LoadAsync();
        if (_store.LoadFailed)
        {
            HasError = true;
            StatusMessage = "Settings could not be loaded. Defaults are in use. See the log folder for details.";
        }
        else
        {
            StatusMessage = "Settings loaded";
        }

        RefreshShortcutHint();
    }

    private void Sync(AppSettings settings)
    {
        AlwaysOnTop = settings.AlwaysOnTop;
        WindowOpacity = settings.Opacity;
        ReduceMotion = settings.ReduceMotion;
        IsWelcomeVisible = !settings.WelcomeDismissed;

        if (_appliedTheme != settings.Theme)
        {
            _themeService.Apply(settings.Theme);
            _appliedTheme = settings.Theme;
        }

        RefreshShortcutHint();
    }

    private void RefreshShortcutHint()
    {
        ShortcutKeys.Clear();
        if (ShortcutParser.TryParse(_store.Current.Shortcut, out var parsed, out _))
        {
            foreach (var part in parsed.Parts)
            {
                ShortcutKeys.Add(part);
            }
        }

        ShortcutIsActive = _shortcuts.IsActive;
        ShortcutHint = _shortcuts.IsActive
            ? "Press this shortcut to show or hide SainiFix from anywhere. You can change it in Settings."
            : _shortcuts.IsSupported
                ? $"The shortcut isn't active: {_shortcuts.ErrorMessage ?? "it hasn't been registered yet."} Choose another one in Settings."
                : "Global shortcuts aren't available on this platform yet. Use the tray or menu bar icon to show and hide SainiFix.";
    }

    /// <summary>Records the window geometry (size in DIPs, position in screen pixels) for persistence.</summary>
    public void ReportGeometry(double width, double height, int x, int y) =>
        _store.Update(s => s with { WindowWidth = width, WindowHeight = height, WindowX = x, WindowY = y });

    [RelayCommand]
    private void DismissWelcome() => _store.Update(s => s with { WelcomeDismissed = true });

    [RelayCommand]
    private void OpenSettings() => _navigation.ShowSettings(SettingsSection.General);

    [RelayCommand]
    private void Hide() => _windows.Hide();

    [RelayCommand]
    private void Exit() => _lifecycle.RequestExit();
}
