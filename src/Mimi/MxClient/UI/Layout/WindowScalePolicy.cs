using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace MxClient.UI.Layout;

internal static class WindowScalePolicy
{
    internal static readonly Size GameSize = new(959, 795);
    internal static readonly Size LauncherSize = new(1080, 680);

    internal static float? FixedScale(bool autoScale, int percent, string? environment, float windowOverride)
    {
        if (!autoScale)
            return percent / 100f;
        if (float.TryParse(environment, NumberStyles.Float, CultureInfo.InvariantCulture, out float requested) && requested > 0.4f)
            return Math.Clamp(requested, 0.5f, 2f);
        return windowOverride > 0.4f ? Math.Clamp(windowOverride, 0.5f, 2f) : null;
    }

    internal static float LayoutDpi(HighDpiMode mode, int systemDpi, float desktopDpi) =>
        mode == HighDpiMode.SystemAware && systemDpi > 0 ? systemDpi : desktopDpi;

    internal static float GameScale(float dpiScale, Size area, int percent)
    {
        float fit = Math.Min((area.Width - 16f) / GameSize.Width, (area.Height - 16f) / GameSize.Height);
        float scale = Math.Clamp(Math.Min(dpiScale, fit), 0.6f, 2f);
        if (scale is > 0.97f and < 1.03f)
            scale = 1f;
        return scale * (percent / 100f);
    }

    internal static float LauncherScale(float dpiScale, Size area, int percent)
    {
        float fit = Math.Min((area.Width - 48f) / LauncherSize.Width, (area.Height - 48f) / LauncherSize.Height);
        return Math.Max(0.72f, Math.Min(dpiScale, fit > 0f ? fit : 1f)) * (percent / 100f);
    }

    internal static Size ScaledSize(Size size, float scale) =>
        new((int)Math.Round(size.Width * scale), (int)Math.Round(size.Height * scale));
}
