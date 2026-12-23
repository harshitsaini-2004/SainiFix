namespace SainiFix.Core.Interfaces;

/// <summary>Shows, hides and repositions the main overlay window.</summary>
public interface IWindowService
{
    bool IsVisible { get; }

    void Show();

    void Hide();

    void Toggle();

    /// <summary>Restores the default size and centers the window on the primary screen.</summary>
    void ResetPlacement();
}
