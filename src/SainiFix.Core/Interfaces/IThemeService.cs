namespace SainiFix.Core.Interfaces;

/// <summary>Applies the user's theme choice ("System", "Dark" or "Light").</summary>
public interface IThemeService
{
    void Apply(string theme);
}
