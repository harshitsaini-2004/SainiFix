using SainiFix.Core.Models;

namespace SainiFix.Core.Interfaces;

/// <summary>Persistence abstraction for <see cref="AppSettings"/>.</summary>
public interface ISettingsRepository
{
    /// <summary>Creates the database and schema when missing and applies migrations.</summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>Loads the settings, returning defaults when the row is missing.</summary>
    Task<AppSettings> LoadAsync(CancellationToken cancellationToken = default);

    /// <summary>Saves the settings.</summary>
    Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default);
}
