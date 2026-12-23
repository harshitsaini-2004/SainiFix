namespace SainiFix.Core.Interfaces;

/// <summary>System tray (menu bar) icon with Show, Hide, Settings, About and Exit.</summary>
public interface ITrayService : IDisposable
{
    void Initialize();
}
