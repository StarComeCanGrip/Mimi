using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MxClient.UI.Theming;

internal static class KobeThemeArtwork
{
    internal static void DrawCourt(Graphics graphics, Rectangle bounds)
    {
        var state = graphics.Save();
        graphics.SetClip(bounds, CombineMode.Intersect);
        graphics.TranslateTransform(bounds.X, bounds.Y);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        float width = bounds.Width;
        float height = bounds.Height;
        using var lines = new Pen(Color.FromArgb(32, ClientSkinPalette.Accent), 1.5f);
        var court = new RectangleF(width * .06f, height * .08f, width * .88f, height * .84f);
        graphics.DrawRectangle(lines, court.X, court.Y, court.Width, court.Height);
        graphics.DrawLine(lines, width / 2, court.Top, width / 2, court.Bottom);
        float circle = Math.Min(width * .16f, height * .32f);
        graphics.DrawEllipse(lines, (width - circle) / 2, (height - circle) / 2, circle, circle);
        foreach (float x in new[] { court.Left, court.Right - width * .15f })
        {
            graphics.DrawRectangle(lines, x, height * .34f, width * .15f, height * .32f);
            graphics.DrawEllipse(lines, x + width * .035f, height * .41f, width * .08f, height * .18f);
        }
        graphics.DrawArc(lines, court.Left - width * .22f, height * .18f, width * .44f, height * .64f, -90, 180);
        graphics.DrawArc(lines, court.Right - width * .22f, height * .18f, width * .44f, height * .64f, 90, 180);
        using var numberFont = new Font("Arial", Math.Min(height * .32f, width * .18f), FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Pixel);
        using var watermark = new SolidBrush(Color.FromArgb(24, ClientSkinPalette.Accent));
        using var centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        graphics.DrawString("8", numberFont, watermark, new RectangleF(width * .08f, height * .36f, width * .3f, height * .5f), centered);
        graphics.DrawString("24", numberFont, watermark, new RectangleF(width * .6f, height * .12f, width * .3f, height * .5f), centered);

        // A quiet fadeaway silhouette stays behind controls and readable text.
        graphics.TranslateTransform(width * .17f, height * .14f);
        float scale = Math.Min(width / 600f, height / 270f);
        graphics.ScaleTransform(scale, scale);
        using var player = new SolidBrush(Color.FromArgb(22, ClientSkinPalette.Accent));
        using var limbs = new Pen(Color.FromArgb(22, ClientSkinPalette.Accent), 7f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        graphics.FillEllipse(player, 47, 28, 15, 17);
        graphics.FillPolygon(player, new PointF[] { new(47, 47), new(62, 45), new(68, 84), new(48, 89), new(39, 78) });
        graphics.DrawLines(limbs, new PointF[] { new(47, 51), new(33, 30), new(48, 9) });
        graphics.DrawLines(limbs, new PointF[] { new(61, 50), new(68, 25), new(55, 7) });
        graphics.DrawLines(limbs, new PointF[] { new(48, 86), new(23, 104), new(5, 99) });
        graphics.DrawLines(limbs, new PointF[] { new(62, 85), new(73, 110), new(98, 121) });
        graphics.FillEllipse(player, 43, -7, 18, 18);
        graphics.Restore(state);
    }

    internal static void DrawBanner(Graphics graphics, Rectangle bounds)
    {
        var state = graphics.Save();
        graphics.SetClip(bounds, CombineMode.Intersect);
        graphics.TranslateTransform(bounds.X, bounds.Y);
        graphics.ScaleTransform(bounds.Width / 440f, bounds.Height / 112f);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var jersey = new LinearGradientBrush(new Rectangle(0, 0, 440, 112), ClientSkinPalette.Background, ClientSkinPalette.Panel, 15f);
        graphics.FillRectangle(jersey, 0, 0, 440, 112);
        using var purple = new SolidBrush(ClientSkinPalette.Accent);
        using var text = new SolidBrush(ClientSkinPalette.Text);
        using var faded = new SolidBrush(Color.FromArgb(28, ClientSkinPalette.Accent));
        using var stripe = new Pen(ClientSkinPalette.Accent, 2);
        graphics.DrawLine(stripe, 0, 1, 440, 1);
        graphics.DrawLine(stripe, 0, 108, 440, 108);
        graphics.DrawLine(stripe, 372, 112, 432, 0);
        using var numberFont = new Font("Arial", 82, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Pixel);
        graphics.DrawString("24", numberFont, faded, 304, 8);

        // Six facets form a sheath-inspired Mamba emblem.
        graphics.FillPolygon(purple, new Point[] { new(22, 24), new(42, 34), new(42, 47), new(22, 39) });
        graphics.FillPolygon(purple, new Point[] { new(66, 24), new(46, 34), new(46, 47), new(66, 39) });
        graphics.FillPolygon(purple, new Point[] { new(22, 44), new(42, 53), new(42, 67), new(22, 57) });
        graphics.FillPolygon(purple, new Point[] { new(66, 44), new(46, 53), new(46, 67), new(66, 57) });
        graphics.FillPolygon(purple, new Point[] { new(24, 63), new(42, 73), new(42, 94) });
        graphics.FillPolygon(purple, new Point[] { new(64, 63), new(46, 73), new(46, 94) });
        using var eyebrow = new Font("Arial", 10, FontStyle.Bold, GraphicsUnit.Pixel);
        using var heading = new Font("Microsoft YaHei UI", 23, FontStyle.Bold, GraphicsUnit.Pixel);
        using var detail = new Font("Microsoft YaHei UI", 11, FontStyle.Regular, GraphicsUnit.Pixel);
        graphics.DrawString("BLACK MAMBA", eyebrow, purple, 86, 15);
        graphics.DrawString("曼巴精神", heading, text, 83, 31);
        graphics.DrawString("8 · 24  /  MAMBA MENTALITY", detail, purple, 85, 67);
        for (int star = 0; star < 5; star++)
        {
            var points = new PointF[10];
            for (int point = 0; point < points.Length; point++)
            {
                double angle = -Math.PI / 2 + point * Math.PI / 5;
                float radius = point % 2 == 0 ? 4 : 1.8f;
                points[point] = new PointF(90 + star * 15 + (float)Math.Cos(angle) * radius, 94 + (float)Math.Sin(angle) * radius);
            }
            graphics.FillPolygon(purple, points);
        }
        graphics.Restore(state);
    }
}
