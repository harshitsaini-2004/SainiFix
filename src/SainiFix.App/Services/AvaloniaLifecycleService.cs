using Avalonia.Controls.ApplicationLifetimes;
using SainiFix.Core.Interfaces;

namespace SainiFix.App.Services;

/// <summary>Shuts the desktop application down cleanly.</summary>
public sealed class AvaloniaLifecycleService : IApplicationLifecycleService
{
    private readonly IClassicDesktopStyleApplicationLifetime _lifetime;

    public AvaloniaLifecycleService(IClassicDesktopStyleApplicationLifetime lifetime) =>
        _lifetime = lifetime ?? throw new ArgumentNullException(nameof(lifetime));

    public void RequestExit() => _lifetime.Shutdown();
}
