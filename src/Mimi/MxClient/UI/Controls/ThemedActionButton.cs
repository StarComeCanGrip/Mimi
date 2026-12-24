using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

using MxClient.UI.Rendering;
using MxClient.UI.Recovered;

using MxClient.UI.Theming;

namespace MxClient.UI.Controls;

internal enum ActionButtonKind { Primary, Secondary, Destructive, Quiet }

internal sealed class ThemedActionButton : Button
{

    public ActionButtonKind Kind { get; set; } = ActionButtonKind.Secondary;

    public ThemedActionButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
        base.FlatStyle = FlatStyle.Flat;
        base.FlatAppearance.BorderSize = 0;
        BackColor = Color.Transparent;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics graphics = e.Graphics;
        graphics.Clear(ClientThemeManager.HW2yH1waNlv(base.Parent?.BackColor ?? ClientThemeManager.XH1y0BxwOkV));
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        bool hovered = Enabled && base.ClientRectangle.Contains(PointToClient(System.Windows.Forms.Cursor.Position));
        bool pressed = hovered && (Control.MouseButtons & MouseButtons.Left) != 0;
        Rectangle rectangle = new Rectangle(0, 0, base.Width - 1, base.Height - 1);
        var (fill, border, text) = Kind switch
        {
            ActionButtonKind.Primary => (hovered ? CardColorPalette.d93ybUpAdcg() : CardColorPalette.qGoybjVc78X(),
                hovered ? CardColorPalette.d93ybUpAdcg() : CardColorPalette.qGoybjVc78X(),
                ClientSkinPalette.ActiveBuiltInTheme.HasValue && ClientThemeManager.DGayE0bpXES ? ClientSkinPalette.Background : Color.White),
            ActionButtonKind.Destructive => (hovered ? CardColorPalette.WJsybCYr2Cj() : Color.Transparent,
                hovered ? CardColorPalette.he1ybvfMGQD() : Color.Transparent, CardColorPalette.LAnybQ9GVuU()),
            ActionButtonKind.Quiet => (hovered ? CardColorPalette.pbmybtGPQkY() : Color.Transparent,
                hovered ? CardColorPalette.he1ybvfMGQD() : Color.Transparent, CardColorPalette.FJBybIxeD3I()),
            _ => (hovered ? CardColorPalette.WJsybCYr2Cj() : CardColorPalette.Card,
                hovered ? CardColorPalette.qGoybjVc78X() : CardColorPalette.he1ybvfMGQD(), CardColorPalette.WmrybVUOOT4())
        };
        if (pressed)
        {
            fill = ControlPaint.Dark((fill == Color.Transparent) ? CardColorPalette.pbmybtGPQkY() : fill, 0.03f);
        }
        if (Kind is ActionButtonKind.Primary or ActionButtonKind.Secondary || hovered)
        {
            GeneralSettingsPanel.X7PMoiSkSv(graphics, rectangle, 6, border, fill);
        }
        graphics.SmoothingMode = SmoothingMode.None;
        DpiTextMetrics.erUyMgry6Mk(graphics, Text, Font, rectangle, Enabled ? text : CardColorPalette.FJBybIxeD3I(), TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }

}
