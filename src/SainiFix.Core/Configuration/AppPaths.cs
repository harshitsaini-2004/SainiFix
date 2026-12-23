
namespace SainiFix.Core.Configuration;

/// <summary>
/// Per-user application data locations.
/// Uses native locations on Windows, macOS and Linux.
/// </summary>
public static class AppPaths
{
    public static string DataDirectory { get; } = GetDataDirectory();

    public static string DatabasePath =>
        Path.Combine(DataDirectory, "sainifix.db");

    public static string LogDirectory =>
        Path.Combine(DataDirectory, "logs");

    private static string GetDataDirectory()
    {
        if (OperatingSystem.IsMacOS())
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Library",
                "Application Support",
                "SainiFix");
        }

        if (OperatingSystem.IsWindows())
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "SainiFix");
        }

        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SainiFix");
    }
}
