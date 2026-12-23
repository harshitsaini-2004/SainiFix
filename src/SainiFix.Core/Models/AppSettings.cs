namespace SainiFix.Core.Models;

/// <summary>User preferences persisted locally. Defaults follow the master specification (section 35).</summary>
public sealed record AppSettings
{
    public const string DefaultShortcut = "Alt+X";

    public int Id { get; init; } = 1;
    public string Theme { get; init; } = "Dark";
    public string Shortcut { get; init; } = DefaultShortcut;
    public bool AlwaysOnTop { get; init; } = true;
    public double Opacity { get; init; } = 1.0;
    public double WindowWidth { get; init; } = 420;
    public double WindowHeight { get; init; } = 560;
    public double? WindowX { get; init; }
    public double? WindowY { get; init; }
    public bool StartWithWindows { get; init; }
    public bool ReduceMotion { get; init; }
    public bool WelcomeDismissed { get; init; }
}
