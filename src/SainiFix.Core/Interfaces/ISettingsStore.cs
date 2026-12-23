using SainiFix.Core.Models;

namespace SainiFix.Core.Interfaces;

/// <summary>Single in-memory source of truth for settings, with debounced persistence.</summary>
public interface ISettingsStore
{
    AppSettings Current { get; }

    /// <summary>True when the last load failed and defaults are in use.</summary>
    bool LoadFailed { get; }

    /// <summary>Raised after every change (on the caller's thread).</summary>
    event EventHandler<AppSettings>? Changed;

    /// <summary>Raised with a user-facing message when saving fails.</summary>
    event EventHandler<string>? SaveFailed;

    Task LoadAsync(CancellationToken cancellationToken = default);

    /// <summary>Applies a validated change and schedules a save.</summary>
    void Update(Func<AppSettings, AppSettings> change);

    /// <summary>Writes the latest settings now, cancelling any pending debounced save.</summary>
    Task FlushAsync();
}
