namespace SainiFix.Core.Interfaces;

/// <summary>Controls application lifetime so view models never touch UI framework types.</summary>
public interface IApplicationLifecycleService
{
    /// <summary>Requests a clean shutdown of the application.</summary>
    void RequestExit();
}
