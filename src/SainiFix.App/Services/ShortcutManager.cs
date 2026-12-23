using Avalonia.Threading;
using Microsoft.Extensions.Logging;
using SainiFix.Core.Interfaces;
using SainiFix.Core.Models;
using SainiFix.Core.Validation;

namespace SainiFix.App.Services;

/// <summary>Connects the saved shortcut setting, the platform shortcut adapter and the window show/hide action.</summary>
public sealed class ShortcutManager : IDisposable
{
    private readonly IShortcutService _service;
    private readonly ISettingsStore _store;
    private readonly IWindowService _windows;
    private readonly ILogger<ShortcutManager> _logger;
    private bool _started;

    public ShortcutManager(
        IShortcutService service,
        ISettingsStore store,
        IWindowService windows,
        ILogger<ShortcutManager> logger)
    {
        _service = service;
        _store = store;
        _windows = windows;
        _logger = logger;
    }

    public bool IsSupported => _service.IsSupported;

    /// <summary>True while a shortcut is registered with the operating system.</summary>
    public bool IsActive { get; private set; }

    /// <summary>Why no shortcut is active, or null.</summary>
    public string? ErrorMessage { get; private set; }

    public event EventHandler? StateChanged;

    /// <summary>Registers the saved shortcut. Failure is reported through <see cref="ErrorMessage"/>, never thrown.</summary>
    public void Start()
    {
        if (_started)
        {
            return;
        }

        _started = true;
        _service.Pressed += OnPressed;

        var result = Register(_store.Current.Shortcut, out _);
        IsActive = result.Success;
        ErrorMessage = result.Success ? null : result.Message;
        _logger.LogInformation("Shortcut registration at startup: {Success} {Message}", result.Success, result.Message);
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Validates, registers and saves a new shortcut. The old one stays active when this fails.</summary>
    public OperationResult Apply(string text)
    {
        var result = Register(text, out var parsed);
        if (result.Success && parsed is not null)
        {
            IsActive = true;
            ErrorMessage = null;
            _store.Update(settings => settings with { Shortcut = parsed.ToText() });
        }
        else if (!IsActive)
        {
            ErrorMessage = result.Message;
        }

        _logger.LogInformation("Shortcut change requested: {Success} {Message}", result.Success, result.Message);
        StateChanged?.Invoke(this, EventArgs.Empty);
        return result;
    }

    public OperationResult ResetToDefault() => Apply(AppSettings.DefaultShortcut);

    public void Dispose()
    {
        _service.Pressed -= OnPressed;
        _service.Unregister();
        (_service as IDisposable)?.Dispose();
    }

    private OperationResult Register(string text, out ParsedShortcut? parsed)
    {
        if (!ShortcutParser.TryParse(text, out parsed, out var error))
        {
            return OperationResult.Fail(error);
        }

        return _service.Register(parsed);
    }

    private void OnPressed(object? sender, EventArgs e)
    {
        _logger.LogInformation("Global shortcut pressed");
        Dispatcher.UIThread.Post(_windows.Toggle);
    }
}
