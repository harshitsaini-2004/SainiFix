using SainiFix.Core.Models;

namespace SainiFix.Core.Interfaces;

/// <summary>Opens secondary windows.</summary>
public interface INavigationService
{
    /// <summary>Opens the settings window (or focuses it) on the given page.</summary>
    void ShowSettings(SettingsSection section);
}
