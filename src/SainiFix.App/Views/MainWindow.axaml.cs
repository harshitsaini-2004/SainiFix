using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using SainiFix.App.ViewModels;
using SainiFix.Core.Models;
using SainiFix.Core.Validation;

namespace SainiFix.App.Views;

public partial class MainWindow : Window
{
    private bool _placementApplied;

    public MainWindow()
    {
        InitializeComponent();
        PositionChanged += (_, _) => ReportGeometry();
        Resized += (_, _) => ReportGeometry();
    }

    private void OnHeaderPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private void OnResizeGripPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Control { Tag: string tag } &&
            Enum.TryParse<WindowEdge>(tag, out var edge) &&
            e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginResizeDrag(edge, e);
        }
    }

    /// <summary>Restores saved size and position, moving the window back on screen if the monitor layout changed.</summary>
    public void ApplySavedPlacement(AppSettings settings)
    {
        Width = settings.WindowWidth;
        Height = settings.WindowHeight;

        if (settings.WindowX is { } savedX && settings.WindowY is { } savedY)
        {
            WindowStartupLocation = WindowStartupLocation.Manual;
            var workAreas = Screens.All
                .OrderByDescending(screen => screen.IsPrimary)
                .Select(screen => new AreaRect(
                    screen.WorkingArea.X, screen.WorkingArea.Y, screen.WorkingArea.Width, screen.WorkingArea.Height))
                .ToList();

            var scale = RenderScaling;
            var fitted = WindowPlacement.Fit(
                new AreaRect((int)savedX, (int)savedY, (int)(Width * scale), (int)(Height * scale)),
                workAreas);

            Position = new PixelPoint(fitted.X, fitted.Y);
            Width = fitted.Width / scale;
            Height = fitted.Height / scale;
        }
    }

    /// <summary>From now on, moves and resizes are saved. Called once startup placement is done.</summary>
    public void BeginReportingGeometry() => _placementApplied = true;

    /// <summary>Restores the default size and centers the window on the primary screen.</summary>
    public void ResetPlacement()
    {
        var defaults = new AppSettings();
        Width = defaults.WindowWidth;
        Height = defaults.WindowHeight;

        var screen = Screens.Primary ?? Screens.All.FirstOrDefault();
        if (screen is not null)
        {
            var scale = RenderScaling;
            var area = screen.WorkingArea;
            Position = new PixelPoint(
                area.X + (int)((area.Width - Width * scale) / 2),
                area.Y + (int)((area.Height - Height * scale) / 2));
        }

        _placementApplied = true;
    }

    private void ReportGeometry()
    {
        if (_placementApplied && WindowState == WindowState.Normal && DataContext is MainViewModel viewModel)
        {
            viewModel.ReportGeometry(Width, Height, Position.X, Position.Y);
        }
    }
}
