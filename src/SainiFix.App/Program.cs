using Avalonia;
using Microsoft.Extensions.Logging.Abstractions;
using Serilog;
using SainiFix.App.Services;
using SainiFix.Core.Configuration;
using SainiFix.Core.Models;
using SainiFix.Core.Validation;
using SainiFix.Infrastructure.Data;

namespace SainiFix.App;

internal static class Program
{
    /// <summary>The running instance's guard, used to receive "show" requests from later launches.</summary>
    internal static SingleInstanceGuard? SingleInstance { get; private set; }

    /// <summary>
    /// Settings read before the UI starts, used only to place the window and pick the theme before it is shown.
    /// Null when the database could not be read; the normal load later reports that problem.
    /// </summary>
    internal static AppSettings? InitialSettings { get; private set; }

    [STAThread]
    public static int Main(string[] args)
    {
        Directory.CreateDirectory(AppPaths.LogDirectory);
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(
                Path.Combine(AppPaths.LogDirectory, "sainifix-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                fileSizeLimitBytes: 5_000_000,
                rollOnFileSizeLimit: true)
            .CreateLogger();

        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            Log.Fatal(e.ExceptionObject as Exception, "Unhandled exception");

        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            Log.Error(e.Exception, "Unobserved task exception");
            e.SetObserved();
        };

        using var guard = SingleInstanceGuard.Acquire();
        if (!guard.IsFirstInstance)
        {
            Log.Information("SainiFix is already running; asking it to show its window");
            guard.NotifyExistingInstance();
            Log.CloseAndFlush();
            return 0;
        }

        SingleInstance = guard;
        InitialSettings = TryLoadInitialSettings();

        try
        {
            Log.Information("SainiFix starting");
            return BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "SainiFix terminated unexpectedly");
            return 1;
        }
        finally
        {
            Log.Information("SainiFix stopped");
            Log.CloseAndFlush();
        }
    }

    private static AppSettings? TryLoadInitialSettings()
    {
        try
        {
            var repository = new SqliteSettingsRepository(AppPaths.DatabasePath, NullLogger<SqliteSettingsRepository>.Instance);
            repository.InitializeAsync().GetAwaiter().GetResult();
            return SettingsValidator.Normalize(repository.LoadAsync().GetAwaiter().GetResult());
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Initial settings could not be read before startup; the window opens centered");
            return null;
        }
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}
