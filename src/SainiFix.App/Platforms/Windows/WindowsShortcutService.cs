using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using SainiFix.Core.Interfaces;
using SainiFix.Core.Models;

namespace SainiFix.App.Platforms.Windows;

/// <summary>
/// Global shortcut through the Win32 RegisterHotKey API. Each registration lives on its own message-loop thread.
/// Only the single registered combination is received; no other keystrokes are observed.
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class WindowsShortcutService : IShortcutService, IDisposable
{
    private const uint ModAlt = 0x1, ModControl = 0x2, ModShift = 0x4, ModNoRepeat = 0x4000;
    private const int ErrorHotKeyAlreadyRegistered = 1409;

    private readonly object _gate = new();
    private Worker? _current;

    public bool IsSupported => true;

    public event EventHandler? Pressed;

    public OperationResult Register(ParsedShortcut shortcut)
    {
        ArgumentNullException.ThrowIfNull(shortcut);

        if (!TryGetVirtualKey(shortcut.Key, out var virtualKey))
        {
            return OperationResult.Fail("This key can't be used as a global shortcut.");
        }

        var modifiers = ModNoRepeat
            | (shortcut.Alt ? ModAlt : 0)
            | (shortcut.Ctrl ? ModControl : 0)
            | (shortcut.Shift ? ModShift : 0);

        lock (_gate)
        {
            if (_current is { } existing && existing.Modifiers == modifiers && existing.VirtualKey == virtualKey)
            {
                return OperationResult.Ok();
            }

            var worker = new Worker(modifiers, virtualKey, () => Pressed?.Invoke(this, EventArgs.Empty));
            var result = worker.Start();
            if (!result.Success)
            {
                return result;
            }

            var previous = _current;
            _current = worker;
            previous?.Stop();
            return OperationResult.Ok();
        }
    }

    public void Unregister()
    {
        lock (_gate)
        {
            _current?.Stop();
            _current = null;
        }
    }

    public void Dispose() => Unregister();

    private static bool TryGetVirtualKey(string key, out uint virtualKey)
    {
        virtualKey = 0;
        if (key.Length == 1 && (char.IsAsciiLetterUpper(key[0]) || char.IsAsciiDigit(key[0])))
        {
            virtualKey = key[0];
            return true;
        }

        if (key == "Space")
        {
            virtualKey = 0x20;
            return true;
        }

        if (key.Length is 2 or 3 && key[0] == 'F' && int.TryParse(key.AsSpan(1), out var number) && number is >= 1 and <= 12)
        {
            virtualKey = (uint)(0x70 + number - 1);
            return true;
        }

        return false;
    }

    private sealed class Worker
    {
        private const int HotKeyId = 0x5A1F;
        private const uint WmHotKey = 0x0312, WmQuit = 0x0012, WmUser = 0x0400, PmNoRemove = 0;

        private readonly Action _onPressed;
        private readonly ManualResetEventSlim _ready = new(false);
        private Thread? _thread;
        private uint _threadId;
        private OperationResult _result = OperationResult.Fail("The shortcut was not registered.");

        public Worker(uint modifiers, uint virtualKey, Action onPressed)
        {
            Modifiers = modifiers;
            VirtualKey = virtualKey;
            _onPressed = onPressed;
        }

        public uint Modifiers { get; }

        public uint VirtualKey { get; }

        public OperationResult Start()
        {
            _thread = new Thread(Run) { IsBackground = true, Name = "SainiFix.Hotkey" };
            _thread.Start();
            _ready.Wait();
            return _result;
        }

        public void Stop()
        {
            if (_thread is null)
            {
                return;
            }

            PostThreadMessage(_threadId, WmQuit, UIntPtr.Zero, IntPtr.Zero);
            _thread.Join(TimeSpan.FromSeconds(1));
        }

        private void Run()
        {
            _threadId = GetCurrentThreadId();
            PeekMessage(out _, IntPtr.Zero, WmUser, WmUser, PmNoRemove);

            if (!RegisterHotKey(IntPtr.Zero, HotKeyId, Modifiers, VirtualKey))
            {
                var error = Marshal.GetLastWin32Error();
                _result = OperationResult.Fail(error == ErrorHotKeyAlreadyRegistered
                    ? "This shortcut is already used by another application. Choose a different one."
                    : $"Windows could not register this shortcut (error {error}).");
                _ready.Set();
                return;
            }

            _result = OperationResult.Ok();
            _ready.Set();

            while (GetMessage(out var message, IntPtr.Zero, 0, 0) > 0)
            {
                if (message.Message == WmHotKey)
                {
                    _onPressed();
                }
            }

            UnregisterHotKey(IntPtr.Zero, HotKeyId);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Msg
    {
        public IntPtr Hwnd;
        public uint Message;
        public UIntPtr WParam;
        public IntPtr LParam;
        public uint Time;
        public int X;
        public int Y;
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    [DllImport("user32.dll")]
    private static extern int GetMessage(out Msg message, IntPtr hWnd, uint filterMin, uint filterMax);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PeekMessage(out Msg message, IntPtr hWnd, uint filterMin, uint filterMax, uint removeMessage);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PostThreadMessage(uint threadId, uint message, UIntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll")]
    private static extern uint GetCurrentThreadId();
}
