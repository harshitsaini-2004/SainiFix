using SainiFix.Core.Models;

namespace SainiFix.Core.Interfaces;

/// <summary>Registers one system-wide show/hide shortcut. Platform adapters implement this; nothing else is captured.</summary>
public interface IShortcutService
{
    /// <summary>False on platforms where no adapter is implemented yet.</summary>
    bool IsSupported { get; }

    /// <summary>
    /// Registers the shortcut. If a shortcut is already registered it stays active when the new one fails,
    /// and is released only after the new one succeeds.
    /// </summary>
    OperationResult Register(ParsedShortcut shortcut);

    /// <summary>Releases the registered shortcut, if any.</summary>
    void Unregister();

    /// <summary>Raised (on a background thread) when the registered shortcut is pressed.</summary>
    event EventHandler? Pressed;
}
