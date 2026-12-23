namespace SainiFix.Core.Validation;

/// <summary>A rectangle in physical screen pixels.</summary>
public readonly record struct AreaRect(int X, int Y, int Width, int Height)
{
    public int Right => X + Width;
    public int Bottom => Y + Height;
}

/// <summary>Keeps a saved window position reachable when monitors change.</summary>
public static class WindowPlacement
{
    /// <summary>Minimum width/height of the window that must stay visible on a monitor.</summary>
    public const int MinVisible = 120;

    /// <summary>
    /// Returns a placement guaranteed to be reachable. The first work area is treated as the primary monitor.
    /// A window that is sufficiently visible on any monitor is kept (with its top edge pulled into the work area);
    /// otherwise it is shrunk if needed and centered on the primary work area.
    /// </summary>
    public static AreaRect Fit(AreaRect window, IReadOnlyList<AreaRect> workAreas)
    {
        ArgumentNullException.ThrowIfNull(workAreas);
        if (workAreas.Count == 0)
        {
            return window;
        }

        AreaRect? best = null;
        long bestOverlap = 0;
        foreach (var area in workAreas)
        {
            var overlapWidth = Math.Min(window.Right, area.Right) - Math.Max(window.X, area.X);
            var overlapHeight = Math.Min(window.Bottom, area.Bottom) - Math.Max(window.Y, area.Y);
            if (overlapWidth >= Math.Min(MinVisible, window.Width) &&
                overlapHeight >= Math.Min(MinVisible, window.Height))
            {
                var overlap = (long)overlapWidth * overlapHeight;
                if (overlap > bestOverlap)
                {
                    bestOverlap = overlap;
                    best = area;
                }
            }
        }

        if (best is { } visibleArea)
        {
            return window with { Y = Math.Max(window.Y, visibleArea.Y) };
        }

        var target = workAreas[0];
        var width = Math.Min(window.Width, target.Width);
        var height = Math.Min(window.Height, target.Height);
        return new AreaRect(
            target.X + (target.Width - width) / 2,
            target.Y + (target.Height - height) / 2,
            width,
            height);
    }
}
