namespace SainiFix.Core.Models;

/// <summary>A validated global shortcut: Ctrl/Alt/Shift modifiers plus one key (A-Z, 0-9, F1-F12 or Space).</summary>
public sealed record ParsedShortcut(bool Ctrl, bool Alt, bool Shift, string Key)
{
    /// <summary>Key names in display order, for example ["Ctrl", "Alt", "X"].</summary>
    public IReadOnlyList<string> Parts
    {
        get
        {
            var parts = new List<string>(4);
            if (Ctrl) parts.Add("Ctrl");
            if (Alt) parts.Add("Alt");
            if (Shift) parts.Add("Shift");
            parts.Add(Key);
            return parts;
        }
    }

    /// <summary>Canonical stored form, for example "Ctrl+Alt+X".</summary>
    public string ToText() => string.Join('+', Parts);
}
