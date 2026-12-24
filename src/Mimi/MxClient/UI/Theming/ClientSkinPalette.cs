using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MxClient.Core;
using MxClient.UI.Controls;
using MxClient.UI.Rendering;

namespace MxClient.UI.Theming;

internal static class ClientSkinPalette
{
    private static ClientUiSkin? activeSkin;
    private static bool darkMode;

    public static bool HasSkin => activeSkin != null;
    public static BuiltInTheme? ActiveBuiltInTheme { get; private set; }
    public static bool IsMilkDragon => ActiveBuiltInTheme == BuiltInTheme.MilkDragon;
    public static bool IsMiku => ActiveBuiltInTheme == BuiltInTheme.HatsuneMiku;
    public static bool IsKobe => ActiveBuiltInTheme == BuiltInTheme.Kobe;
    public static bool UseCardWorkspace { get; private set; }
    public static int Revision { get; private set; }
    public static int Radius => activeSkin?.Radius ?? 4;
    public static int MotionDuration => activeSkin is { ReducedMotion: false } skin ? skin.MotionMs : 0;

    public static Color Accent { get; private set; }
    public static Color Background { get; private set; }
    public static Color Panel { get; private set; }
    public static Color Card { get; private set; }
    public static Color Selected { get; private set; }
    public static Color Text { get; private set; }
    public static Color Muted { get; private set; }
    public static Color Edge { get; private set; }

    public static void Apply(AppConfig config, bool hasArtwork)
    {
        bool dark = config.ThemeDark;
        var skin = config.ClientUiTheme;
        bool imported = config.SelectedBuiltInTheme == null && skin?.IsValid() == true;
        var theme = config.SelectedBuiltInTheme;
        if (theme == null && !imported && !hasArtwork)
            theme = BuiltInTheme.MilkDragon;
        bool workspace = imported && config.ClientUiCardWorkspace;
        if (theme == BuiltInTheme.HatsuneMiku)
        {
            skin = dark ? ClientUiSkin.MikuDark : ClientUiSkin.MikuLight;
        }
        else if (theme == BuiltInTheme.Kobe)
        {
            skin = dark ? ClientUiSkin.KobeDark : ClientUiSkin.KobeLight;
        }
        else if (theme == BuiltInTheme.DreamGalaxy)
        {
            skin = dark ? ClientUiSkin.DreamGalaxyDark : ClientUiSkin.DreamGalaxyLight;
        }
        else if (theme != null)
        {
            skin = dark ? ClientUiSkin.MilkDragonDark : ClientUiSkin.MilkDragonLight;
            skin = skin with
            {
                Card = CardOverride(config.ColorCard, skin.Card),
                Selected = CardOverride(config.ColorCardHover, skin.Selected)
            };
        }
        else if (!imported)
        {
            skin = null;
        }

        if (activeSkin == skin && darkMode == dark && UseCardWorkspace == workspace && ActiveBuiltInTheme == theme)
            return;

        activeSkin = skin;
        darkMode = dark;
        ActiveBuiltInTheme = theme;
        UseCardWorkspace = workspace;
        if (skin != null)
        {
            // Imported skins historically use a fixed dark palette and keep their accent.
            bool useImportedDark = imported && dark;
            Accent = ColorTranslator.FromHtml(skin.Accent);
            Background = ColorTranslator.FromHtml(useImportedDark ? "#171E2B" : skin.Background);
            Panel = ColorTranslator.FromHtml(useImportedDark ? "#202939" : skin.Panel);
            Card = ColorTranslator.FromHtml(useImportedDark ? "#263143" : skin.Card);
            Selected = ColorTranslator.FromHtml(useImportedDark ? "#314462" : skin.Selected);
            Text = ColorTranslator.FromHtml(useImportedDark ? "#E8EFFC" : skin.Text);
            Muted = ColorTranslator.FromHtml(useImportedDark ? "#B5C4DC" : skin.Muted);
            Edge = ColorTranslator.FromHtml(useImportedDark ? "#50637F" : skin.Edge);
        }
        Revision++;
        HoverAnimationPainter.ResetAll();
        ThemedToolTips.SLTDAXJ1Oe();
    }

    private static string CardOverride(string? value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback :
            ClientAppearanceSettings.v036SWNPHa(ClientAppearanceSettings.zCv6M0NDEX(value, ColorTranslator.FromHtml(fallback)));

    private static int ChannelSpread(Color color)
    {
        return Math.Max(color.R, Math.Max(color.G, color.B)) - Math.Min(color.R, Math.Min(color.G, color.B));
    }

    private static int MeanChannel(Color color)
    {
        return (color.R + color.G + color.B) / 3;
    }

    private static bool IsSurfaceColor(int argb) =>
        argb == Background.ToArgb() || argb == Panel.ToArgb() || argb == Card.ToArgb() || argb == Selected.ToArgb();

    private static bool IsPaletteColor(Color color)
    {
        int argb = color.ToArgb();
        return IsSurfaceColor(argb) || argb == Text.ToArgb() || argb == Muted.ToArgb() || argb == Edge.ToArgb();
    }

    public static bool IsSurface(Color color) => color.A == 255 &&
        (IsSurfaceColor(color.ToArgb()) || (MeanChannel(color) >= 144 && ChannelSpread(color) < 60));

    public static Color MapSurface(Color color)
    {
        int brightness = MeanChannel(color);
        int spread = ChannelSpread(color);
        if (color.A == 0 || IsPaletteColor(color) || brightness < 144 || spread >= 60)
            return color;

        Color surface = spread >= 12 ? Selected : brightness switch { >= 248 => Card, >= 243 => Panel, _ => Background };
        return Color.FromArgb(color.A, surface);
    }

    public static Color MapText(Color color)
    {
        if (color.A == 0 || IsPaletteColor(color))
            return color;

        int brightness = MeanChannel(color);
        if (ChannelSpread(color) >= 12)
        {
            // Kobe keeps dark lettering on a dimmed yellow jersey even in dark mode.
            if (!darkMode || IsKobe || brightness >= 128)
                return color;
            return Color.FromArgb(color.A, (color.R + 255) / 2, (color.G + 255) / 2, (color.B + 255) / 2);
        }
        return brightness switch
        {
            < 80 => Color.FromArgb(color.A, Text),
            < 170 => Color.FromArgb(color.A, Muted),
            _ => color
        };
    }

    public static Color MapEdge(Color color) =>
        color.A == 0 || ChannelSpread(color) >= 12 ? color : Color.FromArgb(color.A, Edge);

    public static Color ControlBackground(Control control, Color background)
    {
        if (background.A != 255 || (ActiveBuiltInTheme.HasValue && IsPaletteColor(background)))
            return background;
        if (control is Form)
            return Background;

        bool card = control is BufferedPanel or BufferedFlowLayoutPanel or BufferedTableLayoutPanel or TextBoxBase
            or ListBox or ListView or TreeView or ComboBox or TabControl or UpDownBase or ButtonBase;
        return card && ChannelSpread(background) < 60 ? Card : MapSurface(background);
    }

    public static Color ControlText(Color foreground, Color background)
    {
        int brightness = MeanChannel(foreground);
        if (ChannelSpread(foreground) >= 60 || brightness < 180 || !IsSurface(background))
            return MapText(foreground);
        return brightness < 220 ? Muted : Text;
    }

    public static Color Blend(Color start, Color end, float amount)
    {
        int Mix(int from, int to) => (int)(from + (to - from) * amount);
        return Color.FromArgb(Mix(start.A, end.A), Mix(start.R, end.R), Mix(start.G, end.G), Mix(start.B, end.B));
    }

    public static void DrawSurface(Graphics graphics, Rectangle bounds, Color surface, int radius)
    {
        if (bounds.Width <= 1 || bounds.Height <= 1)
        {
            return;
        }
        if (IsMilkDragon)
        {
            using var fill = new SolidBrush(surface);
            using var border = new Pen(Edge);
            graphics.FillRectangle(fill, bounds);
            graphics.DrawRectangle(border, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            return;
        }

        SmoothingMode smoothingMode = graphics.SmoothingMode;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        radius = Math.Clamp(radius, 0, Math.Min(bounds.Width, bounds.Height) / 2);
        using GraphicsPath path = ClientThemeManager.VCJy0O4OWI7(bounds, radius);
        LinearGradientBrush linearGradientBrush = new LinearGradientBrush(bounds, surface, surface, LinearGradientMode.Vertical);
        linearGradientBrush.InterpolationColors = new ColorBlend(4)
        {
            Positions = new float[4] { 0f, 0.2f, 0.65f, 1f },
            Colors = new Color[4]
            {
                Blend(surface, Color.White, IsKobe ? 0.12f : ClientThemeManager.DGayE0bpXES ? 0.1f : 0.45f),
                Blend(surface, Color.White, IsKobe ? 0.04f : ClientThemeManager.DGayE0bpXES ? 0.035f : 0.16f),
                surface,
                Blend(surface, Accent, ClientThemeManager.DGayE0bpXES ? 0.07f : 0.045f)
            }
        };
        using LinearGradientBrush brush = linearGradientBrush;
        graphics.FillPath(brush, path);
        if (IsKobe && bounds.Width >= 280 && bounds.Height >= 200)
        {
            var state = graphics.Save();
            graphics.SetClip(path, CombineMode.Intersect);
            KobeThemeArtwork.DrawCourt(graphics, bounds);
            graphics.Restore(state);
        }
        using Pen pen = new Pen(Blend(Edge, Color.White, ClientThemeManager.DGayE0bpXES ? 0.12f : 0.55f));
        graphics.DrawPath(pen, path);
        if (bounds.Width > 8 && bounds.Height > 8)
        {
            Rectangle inset = Rectangle.Inflate(bounds, -1, -1);
            int alpha = ((!ClientThemeManager.DGayE0bpXES) ? 150 : 28);
            using Pen pen2 = new Pen(Color.FromArgb(alpha, Color.White));
            using GraphicsPath path2 = ClientThemeManager.VCJy0O4OWI7(inset, Math.Clamp(radius - 1, 0, Math.Min(inset.Width, inset.Height) / 2));
            graphics.DrawPath(pen2, path2);
        }
        graphics.SmoothingMode = smoothingMode;
    }

    public static void DrawBackground(Graphics graphics, Rectangle bounds)
    {
        if (bounds.Width <= 1 || bounds.Height <= 1)
        {
            return;
        }
        if (IsMilkDragon)
        {
            using var fill = new SolidBrush(Background);
            graphics.FillRectangle(fill, bounds);
            return;
        }
        using LinearGradientBrush brush = new LinearGradientBrush(bounds, Blend(Background, Card, 0.55f), Blend(Background, Accent, ClientThemeManager.DGayE0bpXES ? 0.07f : 0.035f), LinearGradientMode.ForwardDiagonal);
        graphics.FillRectangle(brush, bounds);
        if (IsKobe && bounds.Width >= 280 && bounds.Height >= 200)
            KobeThemeArtwork.DrawCourt(graphics, bounds);
    }

    public static void ClearBackground(Graphics graphics, Rectangle bounds, Color background)
    {
        if (HasSkin && IsSurface(background))
        {
            DrawBackground(graphics, bounds);
        }
        else
        {
            graphics.Clear(background);
        }
    }

    public static void DrawAccent(Graphics graphics, Rectangle bounds, Color accent, int radius = 3)
    {
        if (bounds.Width <= 1 || bounds.Height <= 1)
        {
            return;
        }
        SmoothingMode smoothingMode = graphics.SmoothingMode;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using GraphicsPath path = ClientThemeManager.VCJy0O4OWI7(bounds, Math.Min(radius, Math.Min(bounds.Width, bounds.Height) / 2));
        using LinearGradientBrush brush = new LinearGradientBrush(bounds, Blend(accent, Color.White, 0.04f), Blend(accent, Color.Black, 0.08f), LinearGradientMode.Vertical);
        graphics.FillPath(brush, path);
        using Pen pen = new Pen(Color.FromArgb(80, Color.White));
        graphics.DrawPath(pen, path);
        graphics.SmoothingMode = smoothingMode;
    }

    public static void AttachHover(Control control)
    {
        HoverAnimationPainter.Attach(control);
    }

}
