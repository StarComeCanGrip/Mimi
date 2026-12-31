using System.Drawing;
using System.Drawing.Drawing2D;
using MxClient.Core.Combat;

namespace MxClient.UI.Controls;

internal static class BattleWinBar
{
    // Local coordinates also work inside the duel arena's DPI transform.
    internal static void Draw(Graphics g, BattleWinEstimate estimate, float center, float top, float scale, bool duel)
    {
        if (scale <= 0) return;
        var saved = g.Save();
        try
        {
            g.TranslateTransform(center, top);
            g.ScaleTransform(scale, scale);
            using var back = new SolidBrush(Color.FromArgb(20, 38, 66));
            using var mine = new SolidBrush(Color.FromArgb(97, 214, 255));
            using var rival = new SolidBrush(Color.FromArgb(255, 145, 118));
            using var font = new Font("Microsoft YaHei UI", 12.5f, FontStyle.Bold, GraphicsUnit.Pixel);
            using var format = new StringFormat(StringFormatFlags.NoWrap)
                { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            int half = duel ? 97 : 116;
            int side = duel ? 63 : 74;
            g.FillRectangle(back, -half, 0, 2 * half, 36);
            g.DrawString((duel ? "你 " : "我方 ") + estimate.Percent, font, mine, -side, 12, format);
            g.DrawString(estimate.Uncertain ? "胜率粗估" : "预计胜率", font,
                estimate.Uncertain ? Brushes.Gold : Brushes.White, 0, 12, format);
            g.DrawString(estimate.Opposite.Percent + (duel ? " AI" : " 对方"), font, rival, side, 12, format);
            g.SmoothingMode = SmoothingMode.None;
            int radius = half - 7;
            float split = (float)estimate.Probability * 2 * radius;
            g.FillRectangle(rival, -radius, 24, 2 * radius, 6);
            g.FillRectangle(mine, -radius, 24, split, 6);
            g.FillRectangle(Brushes.White, -1, 22, 2, 10);
        }
        finally { g.Restore(saved); }
    }
}
