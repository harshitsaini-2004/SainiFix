using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using SainiFix.App.Platforms.Windows;
using SainiFix.App.Services;
using SainiFix.App.ViewModels;
using SainiFix.App.Views;
using SainiFix.Core.Configuration;
using SainiFix.Core.Interfaces;
using SainiFix.Core.Services;
using SainiFix.Infrastructure.Data;

namespace SainiFix.App;

public partial class App : Application
{
    public IServiceProvider? Services { get; private set; }

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Closing the main window exits the app; Hide keeps it running in the tray.
            desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;

            var provider = ConfigureServices(desktop);
            Services = provider;

            var viewModel = provider.GetRequiredService<MainViewModel>();
            var window = new MainWindow { DataContext = viewModel };
            provider.GetRequiredService<AvaloniaWindowService>().Attach(window);

            // Apply the saved theme and window placement before the window is shown, so it does not jump or flash.
            if (Program.InitialSettings is { } initial)
            {
                provider.GetRequiredService<IThemeService>().Apply(initial.Theme);
                window.ApplySavedPlacement(initial);
            }

            desktop.MainWindow = window;

            // Opened is raised again after every Hide/Show, but startup work must run exactly once.
            EventHandler? onFirstOpened = null;
            onFirstOpened = async (_, _) =>
            {
                window.Opened -= onFirstOpened;
                await StartAsync(provider, window, viewModel);
            };
            window.Opened += onFirstOpened;
            desktop.Exit += (_, _) => Shutdown(provider);
        }

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>Startup order: load settings, start saving window geometry, register the shortcut, create the tray icon.</summary>
    private static async Task StartAsync(IServiceProvider provider, MainWindow window, MainViewModel viewModel)
    {
        var logger = provider.GetRequiredService<ILogger<App>>();
        try
        {
            await viewModel.InitializeAsync();
            window.BeginReportingGeometry();
            provider.GetRequiredService<ShortcutManager>().Start();
            provider.GetRequiredService<ITrayService>().Initialize();

            var windows = provider.GetRequiredService<IWindowService>();
            Program.SingleInstance?.StartListening(() =>
            {
                logger.LogInformation("Another launch asked this instance to show its window");
                Dispatcher.UIThread.Post(windows.Show);
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Startup failed");
        }
    }

    /// <summary>Saves settings, releases the global shortcut and tray icon, and disposes services.</summary>
    private static void Shutdown(ServiceProvider provider)
    {
        try
        {
            var store = provider.GetRequiredService<ISettingsStore>();
            Task.Run(store.FlushAsync).Wait(TimeSpan.FromSeconds(2));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error while saving settings on exit");
        }

        provider.Dispose(); // Disposes ShortcutManager (unregisters the hotkey) and the tray service.
    }

    /// <summary>Single composition root for dependency injection. Platform selection happens only here.</summary>
    private static ServiceProvider ConfigureServices(IClassicDesktopStyleApplicationLifetime desktop)
    {
        var services = new ServiceCollection();

        services.AddLogging(builder => builder.AddSerilog(Log.Logger, dispose: false));

        services.AddSingleton<ISettingsRepository>(sp =>
            new SqliteSettingsRepository(AppPaths.DatabasePath, sp.GetRequiredService<ILogger<SqliteSettingsRepository>>()));
        services.AddSingleton<ISettingsStore, SettingsStore>();

        services.AddSingleton<IThemeService, AvaloniaThemeService>();
        services.AddSingleton<IApplicationLifecycleService>(_ => new AvaloniaLifecycleService(desktop));
        services.AddSingleton<AvaloniaWindowService>();
        services.AddSingleton<IWindowService>(sp => sp.GetRequiredService<AvaloniaWindowService>());
        services.AddSingleton<INavigationService, AvaloniaNavigationService>();
        services.AddSingleton<ITrayService, AvaloniaTrayService>();
        services.AddSingleton<IFolderService, ProcessFolderService>();
        services.AddSingleton<ShortcutManager>();

        if (OperatingSystem.IsWindows())
        {
            services.AddSingleton<IShortcutService, WindowsShortcutService>();
            services.AddSingleton<IStartupService, WindowsStartupService>();
        }
        else
        {
            services.AddSingleton<IShortcutService, UnsupportedShortcutService>();
            services.AddSingleton<IStartupService, UnsupportedStartupService>();
        }

        services.AddSingleton<MainViewModel>();
        services.AddTransient<SettingsViewModel>();

        return services.BuildServiceProvider();
    }
}
