using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SainiFix.App.Services;
using SainiFix.Core.Configuration;
using SainiFix.Core.Interfaces;
using SainiFix.Core.Models;
using SainiFix.Core.Validation;

namespace SainiFix.App.ViewModels;

public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsStore _store;
    private readonly ShortcutManager _shortcuts;
    private readonly IStartupService _startup;
    private readonly IWindowService _windows;
    private readonly IApplicationLifecycleService _lifecycle;
    private readonly IFolderService _folders;
    private bool _syncing;

    public SettingsViewModel(
        ISettingsStore store,
        ShortcutManager shortcuts,
        IStartupService startup,
        IWindowService windows,
        IApplicationLifecycleService lifecycle,
        IFolderService folders)
    {
        _store = store;
        _shortcuts = shortcuts;
        _startup = startup;
        _windows = windows;
        _lifecycle = lifecycle;
        _folders = folders;

        _store.Changed += OnStoreChanged;
        _store.SaveFailed += OnSaveFailed;
        _shortcuts.StateChanged += OnShortcutStateChanged;
        Sync(readStartupState: true);
    }

    public IReadOnlyList<SettingsSection> Sections { get; } = Enum.GetValues<SettingsSection>();
    public IReadOnlyList<string> Themes { get; } = ["System", "Dark", "Light"];
    public ObservableCollection<string> ShortcutKeys { get; } = [];

    public double MinOpacity => SettingsValidator.MinOpacity;
    public double MaxOpacity => SettingsValidator.MaxOpacity;
    public string OpacityText => $"{WindowOpacity:P0}";

    public bool StartupSupported => _startup.IsSupported;
    public string StartupNote => _startup.UnsupportedReason ??
        "SainiFix starts when you sign in. This is off until you turn it on, and you can turn it off here at any time.";

    public string VersionText => $"Version {typeof(SettingsViewModel).Assembly.GetName().Version?.ToString(3) ?? "0.1.0"}";
    public string DataFolder => AppPaths.DataDirectory;
    public string LogFolder => AppPaths.LogDirectory;

    public bool IsGeneral => SelectedSection == SettingsSection.General;
    public bool IsAppearance => SelectedSection == SettingsSection.Appearance;
    public bool IsWindow => SelectedSection == SettingsSection.Window;
    public bool IsShortcut => SelectedSection == SettingsSection.Shortcut;
    public bool IsStartup => SelectedSection == SettingsSection.Startup;
    public bool IsAbout => SelectedSection == SettingsSection.About;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsGeneral), nameof(IsAppearance), nameof(IsWindow), nameof(IsShortcut), nameof(IsStartup), nameof(IsAbout))]
    private SettingsSection _selectedSection = SettingsSection.General;

    [ObservableProperty]
    private bool _isNarrow;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private string _selectedTheme = "Dark";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(OpacityText))]
    private double _windowOpacity = 1.0;

    [ObservableProperty]
    private bool _alwaysOnTop = true;

    [ObservableProperty]
    private bool _reduceMotion;

    [ObservableProperty]
    private string _aboutMessage = string.Empty;

    [ObservableProperty]
    private string _windowSizeText = string.Empty;

    [ObservableProperty]
    private string _windowPositionText = string.Empty;

    [ObservableProperty]
    private bool _isCapturing;

    [ObservableProperty]
    private string _shortcutMessage = string.Empty;

    [ObservableProperty]
    private bool _startWithWindows;

    [ObservableProperty]
    private string _startupMessage = string.Empty;

    [ObservableProperty]
    private bool _isConfirmingReset;

    [ObservableProperty]
    private string _resetMessage = string.Empty;

    /// <summary>Unsubscribes from shared services when the window closes.</summary>
    public void Detach()
    {
        _store.Changed -= OnStoreChanged;
        _store.SaveFailed -= OnSaveFailed;
        _shortcuts.StateChanged -= OnShortcutStateChanged;
    }

    /// <summary>Applies a combination captured by the shortcut field. The old shortcut stays active if this fails.</summary>
    public void ApplyCapturedShortcut(string text)
    {
        IsCapturing = false;
        var result = _shortcuts.Apply(text);
        ShortcutMessage = result.Success
            ? "Saved. The new shortcut is active."
            : $"Not saved: {result.Message}";
    }

    /// <summary>Shows a validation problem for a key press in the capture field without changing anything.</summary>
    public void RejectCapturedKey(string message) => ShortcutMessage = $"Not saved: {message}";

    partial void OnSelectedThemeChanged(string value)
    {
        if (!_syncing)
        {
            _store.Update(s => s with { Theme = value });
            ShowStatus("Saved");
        }
    }

    partial void OnWindowOpacityChanged(double value)
    {
        if (!_syncing)
        {
            _store.Update(s => s with { Opacity = value });
            ShowStatus("Saved");
        }
    }

    partial void OnAlwaysOnTopChanged(bool value)
    {
        if (!_syncing)
        {
            _store.Update(s => s with { AlwaysOnTop = value });
            ShowStatus("Saved");
        }
    }

    partial void OnReduceMotionChanged(bool value)
    {
        if (!_syncing)
        {
            _store.Update(s => s with { ReduceMotion = value });
            ShowStatus("Saved");
        }
    }

    partial void OnStartWithWindowsChanged(bool value)
    {
        if (_syncing)
        {
            return;
        }

        var result = _startup.SetEnabled(value);
        if (result.Success)
        {
            _store.Update(s => s with { StartWithWindows = value });
            StartupMessage = value ? "Saved. SainiFix will start when you sign in." : "Saved. SainiFix will not start automatically.";
        }
        else
        {
            StartupMessage = $"Not changed: {result.Message}";
            _syncing = true;
            StartWithWindows = !value;
            _syncing = false;
        }
    }

    [RelayCommand]
    private void BeginCapture()
    {
        ShortcutMessage = string.Empty;
        IsCapturing = true;
    }

    [RelayCommand]
    private void CancelCapture() => IsCapturing = false;

    [RelayCommand]
    private void ResetShortcut()
    {
        IsCapturing = false;
        var result = _shortcuts.ResetToDefault();
        ShortcutMessage = result.Success
            ? $"Saved. The shortcut is back to {AppSettings.DefaultShortcut}."
            : $"Not saved: {result.Message}";
    }

    [RelayCommand]
    private void RequestReset() => IsConfirmingReset = true;

    [RelayCommand]
    private void CancelReset() => IsConfirmingReset = false;

    [RelayCommand]
    private void ConfirmReset()
    {
        IsConfirmingReset = false;
        var notes = new List<string>();

        var shortcutResult = _shortcuts.ResetToDefault();
        if (!shortcutResult.Success)
        {
            notes.Add($"shortcut kept ({shortcutResult.Message})");
        }

        var startupReset = true;
        if (_startup.IsSupported && _startup.IsEnabled())
        {
            var startupResult = _startup.SetEnabled(false);
            startupReset = startupResult.Success;
            if (!startupReset)
            {
                notes.Add($"launch at login kept ({startupResult.Message})");
            }
        }

        _store.Update(s => new AppSettings
        {
            // Window size and position are not preferences, so they are kept.
            WindowWidth = s.WindowWidth,
            WindowHeight = s.WindowHeight,
            WindowX = s.WindowX,
            WindowY = s.WindowY,
            Shortcut = shortcutResult.Success ? AppSettings.DefaultShortcut : s.Shortcut,
            StartWithWindows = startupReset ? false : s.StartWithWindows,
            WelcomeDismissed = s.WelcomeDismissed,
        });

        ResetMessage = notes.Count == 0
            ? "Preferences were reset to their defaults."
            : $"Preferences were reset, except: {string.Join("; ", notes)}.";
    }

    [RelayCommand]
    private void ResetWindowPlacement() => _windows.ResetPlacement();

    [RelayCommand]
    private void OpenLogFolder()
    {
        var result = _folders.Open(LogFolder);
        AboutMessage = result.Success ? string.Empty : result.Message ?? "The folder could not be opened.";
    }

    [RelayCommand]
    private void Exit() => _lifecycle.RequestExit();

    private CancellationTokenSource? _statusCts;

    /// <summary>Shows a short confirmation that disappears after three seconds.</summary>
    private void ShowStatus(string message)
    {
        StatusMessage = message;
        _statusCts?.Cancel();
        _statusCts?.Dispose();
        var cts = _statusCts = new CancellationTokenSource();
        _ = ClearStatusAsync(message, cts.Token);
    }

    private async Task ClearStatusAsync(string message, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
            if (StatusMessage == message)
            {
                StatusMessage = string.Empty;
            }
        }
        catch (OperationCanceledException)
        {
            // A newer message replaced this one.
        }
    }

    private void OnStoreChanged(object? sender, AppSettings settings) => Sync(readStartupState: false);

    private void OnSaveFailed(object? sender, string message) => StatusMessage = message;

    private void OnShortcutStateChanged(object? sender, EventArgs e) => SyncShortcut();

    private void Sync(bool readStartupState)
    {
        _syncing = true;
        var s = _store.Current;
        SelectedTheme = s.Theme;
        WindowOpacity = s.Opacity;
        AlwaysOnTop = s.AlwaysOnTop;
        ReduceMotion = s.ReduceMotion;
        if (readStartupState)
        {
            StartWithWindows = _startup.IsSupported && _startup.IsEnabled();
        }

        WindowSizeText = $"{s.WindowWidth:0} × {s.WindowHeight:0} logical pixels";
        WindowPositionText = s.WindowX is { } x && s.WindowY is { } y
            ? $"Remembered position: {x:0}, {y:0}"
            : "No position remembered yet. SainiFix opens in the center of the screen.";
        _syncing = false;
        SyncShortcut();
    }

    private void SyncShortcut()
    {
        if (!ShortcutParser.TryParse(_store.Current.Shortcut, out var parsed, out _) ||
            ShortcutKeys.SequenceEqual(parsed.Parts))
        {
            return;
        }

        ShortcutKeys.Clear();
        foreach (var part in parsed.Parts)
        {
            ShortcutKeys.Add(part);
        }
    }
}
