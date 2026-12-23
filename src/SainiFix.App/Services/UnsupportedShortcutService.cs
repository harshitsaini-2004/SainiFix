using SainiFix.Core.Interfaces;
using SainiFix.Core.Models;

namespace SainiFix.App.Services;

/// <summary>Used where no global-shortcut adapter exists yet (macOS and Linux). Reports the limitation honestly.</summary>
public sealed class UnsupportedShortcutService : IShortcutService
{
    public bool IsSupported => false;

    public event EventHandler? Pressed
    {
        add { }
        remove { }
    }

    public OperationResult Register(ParsedShortcut shortcut) => OperationResult.Fail(
        "Global shortcuts are only implemented for Windows in this version. Use the tray or menu bar icon instead.");

    public void Unregister()
    {
    }
}
