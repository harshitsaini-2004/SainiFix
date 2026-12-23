using Avalonia.Controls;
using Avalonia.Input;
using SainiFix.App.ViewModels;

namespace SainiFix.App.Views;

public partial class SettingsWindow : Window
{
    private const double NarrowWidth = 560;

    public SettingsWindow()
    {
        InitializeComponent();
        SizeChanged += (_, e) =>
        {
            if (DataContext is SettingsViewModel viewModel)
            {
                viewModel.IsNarrow = e.NewSize.Width < NarrowWidth;
            }
        };
        Closed += (_, _) => (DataContext as SettingsViewModel)?.Detach();
    }

    /// <summary>While the shortcut field is capturing, reads exactly one key combination and nothing else.</summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (DataContext is not SettingsViewModel { IsCapturing: true } viewModel)
        {
            if (e.Key == Key.Escape)
            {
                Close();
                e.Handled = true;
                return;
            }

            base.OnKeyDown(e);
            return;
        }

        e.Handled = true;

        if (e.Key == Key.Escape)
        {
            viewModel.CancelCaptureCommand.Execute(null);
            return;
        }

        if (IsModifierKey(e.Key))
        {
            return;
        }

        var keyName = KeyName(e.Key);
        if (keyName is null)
        {
            viewModel.RejectCapturedKey("That key can't be used. Use a letter, a number, F1–F12 or Space.");
            return;
        }

        var parts = new List<string>();
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control)) parts.Add("Ctrl");
        if (e.KeyModifiers.HasFlag(KeyModifiers.Alt)) parts.Add("Alt");
        if (e.KeyModifiers.HasFlag(KeyModifiers.Shift)) parts.Add("Shift");
        if (e.KeyModifiers.HasFlag(KeyModifiers.Meta)) parts.Add("Win");
        parts.Add(keyName);

        viewModel.ApplyCapturedShortcut(string.Join('+', parts));
    }

    private static bool IsModifierKey(Key key) => key is
        Key.LeftAlt or Key.RightAlt or Key.LeftCtrl or Key.RightCtrl or
        Key.LeftShift or Key.RightShift or Key.LWin or Key.RWin or Key.System;

    private static string? KeyName(Key key)
    {
        if (key is >= Key.A and <= Key.Z)
        {
            return key.ToString();
        }

        if (key is >= Key.D0 and <= Key.D9)
        {
            return ((int)key - (int)Key.D0).ToString();
        }

        if (key is >= Key.F1 and <= Key.F12)
        {
            return key.ToString();
        }

        return key == Key.Space ? "Space" : null;
    }
}
