using Microsoft.Extensions.Logging;
using SainiFix.Core.Interfaces;
using SainiFix.Core.Models;
using SainiFix.Core.Validation;

namespace SainiFix.Core.Services;

/// <summary>Holds the current settings, validates every change and saves 300 ms after the last change.</summary>
public sealed class SettingsStore : ISettingsStore
{
    private static readonly TimeSpan SaveDelay = TimeSpan.FromMilliseconds(300);

    private readonly ISettingsRepository _repository;
    private readonly ILogger<SettingsStore> _logger;
    private CancellationTokenSource? _saveCts;
    private bool _isLoaded;

    public SettingsStore(ISettingsRepository repository, ILogger<SettingsStore> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public AppSettings Current { get; private set; } = new();

    public bool LoadFailed { get; private set; }

    public event EventHandler<AppSettings>? Changed;

    public event EventHandler<string>? SaveFailed;

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _repository.InitializeAsync(cancellationToken);
            Current = SettingsValidator.Normalize(await _repository.LoadAsync(cancellationToken));
            LoadFailed = false;
            _logger.LogInformation("Settings loaded (theme: {Theme})", Current.Theme);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load settings; using defaults");
            Current = new AppSettings();
            LoadFailed = true;
        }

        _isLoaded = true;
        Changed?.Invoke(this, Current);
    }

    public void Update(Func<AppSettings, AppSettings> change)
    {
        ArgumentNullException.ThrowIfNull(change);
        if (!_isLoaded)
        {
            return;
        }

        var next = SettingsValidator.Normalize(change(Current));
        if (next == Current)
        {
            return;
        }

        LogChanges(Current, next);
        Current = next;
        Changed?.Invoke(this, next);

        _saveCts?.Cancel();
        _saveCts?.Dispose();
        var cts = _saveCts = new CancellationTokenSource();
        _ = SaveDebouncedAsync(next, cts.Token);
    }

    public async Task FlushAsync()
    {
        if (!_isLoaded)
        {
            return;
        }

        _saveCts?.Cancel();
        try
        {
            await _repository.SaveAsync(Current);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save settings on exit");
        }
    }

    private void LogChanges(AppSettings before, AppSettings after)
    {
        foreach (var property in typeof(AppSettings).GetProperties())
        {
            if (property.Name is nameof(AppSettings.WindowWidth) or nameof(AppSettings.WindowHeight)
                or nameof(AppSettings.WindowX) or nameof(AppSettings.WindowY))
            {
                continue;
            }

            var oldValue = property.GetValue(before);
            var newValue = property.GetValue(after);
            if (!Equals(oldValue, newValue))
            {
                _logger.LogInformation("Setting changed: {Setting} {Old} -> {New}", property.Name, oldValue, newValue);
            }
        }
    }

    private async Task SaveDebouncedAsync(AppSettings snapshot, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(SaveDelay, cancellationToken);
            await _repository.SaveAsync(snapshot, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            // A newer change replaced this save.
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save settings");
            SaveFailed?.Invoke(this, "Settings could not be saved. See the log folder for details.");
        }
    }
}
