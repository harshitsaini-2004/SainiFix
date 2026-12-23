using SainiFix.Core.Validation;

namespace SainiFix.Tests;

public class WindowPlacementTests
{
    private static readonly AreaRect Primary = new(0, 0, 1920, 1040);

    [Fact]
    public void Visible_window_is_kept_unchanged()
    {
        var window = new AreaRect(100, 100, 420, 560);
        Assert.Equal(window, WindowPlacement.Fit(window, [Primary]));
    }

    [Fact]
    public void Window_on_disconnected_monitor_is_centered_on_primary()
    {
        var result = WindowPlacement.Fit(new AreaRect(2500, 100, 420, 560), [Primary]);
        Assert.Equal(new AreaRect(750, 240, 420, 560), result);
    }

    [Fact]
    public void Window_above_the_work_area_is_pulled_down()
    {
        var result = WindowPlacement.Fit(new AreaRect(100, -300, 420, 560), [Primary]);
        Assert.Equal(0, result.Y);
    }

    [Fact]
    public void Window_larger_than_primary_is_shrunk_when_recentered()
    {
        var small = new AreaRect(0, 0, 800, 400);
        var result = WindowPlacement.Fit(new AreaRect(5000, 5000, 900, 600), [small]);
        Assert.Equal(new AreaRect(0, 0, 800, 400), result);
    }

    [Fact]
    public void Window_on_second_monitor_stays_when_that_monitor_exists()
    {
        var second = new AreaRect(1920, 0, 1920, 1040);
        var window = new AreaRect(2200, 200, 420, 560);
        Assert.Equal(window, WindowPlacement.Fit(window, [Primary, second]));
    }
}
