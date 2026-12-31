using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MxClient.Core.Combat;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed partial class BanPickForm
{
    private static Color TextColor => ClientThemeManager.DGayE0bpXES ? Color.FromArgb(238, 238, 238) : Color.FromArgb(34, 34, 34);

    private void DrawOption(object? sender, DrawItemEventArgs args)
    {
        if (args.Index < 0 || args.Index >= _list.Items.Count || _list.Items[args.Index] is not BanPickPetOption pet) return;
        var graphics = args.Graphics;
        var bounds = args.Bounds;
        bool dark = ClientThemeManager.DGayE0bpXES;
        bool skin = ClientSkinPalette.HasSkin;
        var foreground = skin ? ClientSkinPalette.Text : TextColor;
        var muted = skin ? ClientSkinPalette.Muted : Color.FromArgb(153, 153, 153);
        var card = skin ? ClientSkinPalette.Card : dark ? Color.FromArgb(43, 43, 43) : Color.White;
        bool selected = (args.State & DrawItemState.Selected) != 0;
        if (skin)
            ClientSkinPalette.DrawSurface(graphics, bounds, pet.Header ? ClientSkinPalette.Panel : selected ? ClientSkinPalette.Selected : card, 0);
        else
        {
            var header = dark ? Color.FromArgb(58, 58, 58) : Color.FromArgb(240, 240, 240);
            using var background = new SolidBrush(pet.Header ? header : selected ? Color.FromArgb(dark ? 90 : 40, TurnColor) : card);
            graphics.FillRectangle(background, bounds);
        }
        if (pet.Header)
        {
            DpiTextMetrics.erUyMgry6Mk(graphics, pet.Name, _headerFont, new Rectangle(bounds.X + 8, bounds.Y, bounds.Width - 8, bounds.Height),
                foreground, TextFormatFlags.VerticalCenter);
            return;
        }
        bool blocked = Board.Check(Board.TurnIsA, pet.Id) != null;
        var icon = new Rectangle(bounds.X + 6, bounds.Y + 4, 32, 32);
        DrawIcon(graphics, pet.Id, icon);
        if (blocked)
        {
            using var overlay = new SolidBrush(Color.FromArgb(170, card));
            graphics.FillRectangle(overlay, icon);
        }
        int reserve = Board.MagicMode ? (int)Math.Round(102 * DeviceDpi / 96f) : 70;
        DpiTextMetrics.erUyMgry6Mk(graphics, pet.Name, Font, new Rectangle(bounds.X + 46, bounds.Y, Math.Max(40, bounds.Width - 46 - reserve), bounds.Height),
            blocked ? muted : foreground, TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter);
        if (Board.MagicMode) DrawMagic(graphics, bounds, RecruitBoard.Magic(pet.Id), blocked);
        DpiTextMetrics.erUyMgry6Mk(graphics, pet.Id.ToString(), Font, new Rectangle(bounds.Right - 64, bounds.Y, 58, bounds.Height),
            muted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
    }

    private void DrawMagic(Graphics graphics, Rectangle bounds, int cost, bool blocked)
    {
        var color = cost switch
        {
            >= 5 => Color.FromArgb(201, 162, 39),
            4 => Color.FromArgb(166, 124, 0),
            3 => Color.FromArgb(123, 79, 201),
            2 => Blue,
            _ => Color.FromArgb(90, 100, 114)
        };
        float scale = DeviceDpi / 96f;
        int Pixels(int value) => (int)Math.Round(value * scale);
        int width = Pixels(24);
        int height = Pixels(20);
        var badge = new Rectangle(bounds.Right - Pixels(70) - width, bounds.Y + (bounds.Height - height) / 2, width, height);
        int diameter = Pixels(5) * 2;
        using var path = new GraphicsPath();
        path.AddArc(badge.Left, badge.Top, diameter, diameter, 180, 90);
        path.AddArc(badge.Right - diameter, badge.Top, diameter, diameter, 270, 90);
        path.AddArc(badge.Right - diameter, badge.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(badge.Left, badge.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        using var brush = new SolidBrush(Color.FromArgb(blocked ? 90 : 255, color));
        var previous = graphics.SmoothingMode;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        try { graphics.FillPath(brush, path); }
        finally { graphics.SmoothingMode = previous; }
        DpiTextMetrics.erUyMgry6Mk(graphics, cost.ToString(), _magicFont, badge, Color.FromArgb(blocked ? 200 : 255, Color.White),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }

    protected override void OnPaint(PaintEventArgs args)
    {
        base.OnPaint(args);
        var graphics = args.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var accent = Board.Done ? Color.SeaGreen : TurnColor;
        var title = new Rectangle(0, 0, ClientSize.Width, 44);
        if (ClientSkinPalette.HasSkin) ClientSkinPalette.DrawSurface(graphics, title, ClientSkinPalette.Panel, ClientSkinPalette.Radius);
        else
        {
            using var brush = new SolidBrush(Color.FromArgb(ClientThemeManager.DGayE0bpXES ? 70 : 28, accent));
            graphics.FillRectangle(brush, title);
        }
        string status = _message.Length > 0 ? _message : Board.Done ? "BP 完成" : $"{Board.StepText(_sideA, _solo)} · 剩 {Math.Max(0, RemainingSeconds)} 秒";
        DpiTextMetrics.erUyMgry6Mk(graphics, status, _titleFont, title, _message.Length > 0 ? TextColor : accent,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        var muted = Color.FromArgb(136, 136, 136);
        string phase = Board.Done ? "已完成" : Board.IsBanPhase ? "① 禁用（红先）  ② 选择" : "① 禁用  ② 选择（蓝先）";
        DpiTextMetrics.erUyMgry6Mk(graphics, phase, _smallFont, new Rectangle(10, 0, 180, 44), muted, TextFormatFlags.VerticalCenter);
        string rules = Board.MagicMode ? $"魔力赛制 · 每队 ≤ {RecruitBoard.MagicCap}" : "标准赛制";
        DpiTextMetrics.erUyMgry6Mk(graphics, rules, _smallFont, new Rectangle(ClientSize.Width - 190, 0, 180, 44), muted,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        DrawSide(graphics, new Rectangle(16, 56, 180, 400), true);
        DrawSide(graphics, new Rectangle(ClientSize.Width - 196, 56, 180, 400), false);
    }

    private void DrawSide(Graphics graphics, Rectangle bounds, bool sideA)
    {
        var color = sideA ? Red : Blue;
        bool active = !Board.Done && Board.TurnIsA == sideA;
        bool muted = !Board.Done && !active;
        var border = Color.FromArgb(muted ? 90 : 255, color);
        if (ClientSkinPalette.HasSkin)
        {
            ClientSkinPalette.DrawSurface(graphics, bounds, active ? ClientSkinPalette.Selected : ClientSkinPalette.Card, ClientSkinPalette.Radius);
            ClientThemeManager.oyPy0LG1BpL(graphics, border, bounds, ClientSkinPalette.Radius, active ? 2 : 1);
        }
        else
        {
            using var brush = new SolidBrush(Color.FromArgb(active ? 36 : 12, color));
            using var pen = new Pen(border, active ? 3f : 1f);
            graphics.FillRectangle(brush, bounds);
            graphics.DrawRectangle(pen, bounds);
        }
        string label = sideA ? "红方" : "蓝方";
        if (!_solo) label += sideA == _sideA ? "（你）" : "（对方）";
        DpiTextMetrics.erUyMgry6Mk(graphics, label, _sideFont, new Rectangle(bounds.X, bounds.Y + 6, bounds.Width, 24),
            Color.FromArgb(muted ? 140 : 255, color), TextFormatFlags.HorizontalCenter);
        string picks = Board.MagicMode ? $"选择 · 魔力 {Board.TeamMagic(sideA)}/{RecruitBoard.MagicCap}" : "选择";
        DrawSlots(graphics, bounds, bounds.Y + 40, "禁用", sideA ? Board.BanA : Board.BanB, color, muted, true);
        DrawSlots(graphics, bounds, bounds.Y + 212, picks, sideA ? Board.PickA : Board.PickB, color, muted, false);
    }

    private void DrawSlots(Graphics graphics, Rectangle bounds, int top, string label, List<int> pets, Color color, bool muted, bool banned)
    {
        var text = Color.FromArgb(muted ? 140 : 255, TextColor);
        DpiTextMetrics.PqIyMyQDlL7(graphics, label, Font, new Rectangle(bounds.X + 12, top, bounds.Width - 24, 18), text);
        int left = bounds.X + (bounds.Width - 156) / 2;
        for (int slot = 0; slot < RecruitBoard.PerSide; slot++)
        {
            var box = new Rectangle(left + slot % 3 * 54, top + 22 + slot / 3 * 70, 48, 48);
            if (ClientSkinPalette.HasSkin) ClientSkinPalette.DrawSurface(graphics, box, ClientSkinPalette.Panel, 6);
            using var border = new Pen(Color.FromArgb(muted ? 70 : 160, color)) { DashStyle = slot >= pets.Count ? DashStyle.Dash : DashStyle.Solid };
            graphics.DrawRectangle(border, box);
            if (slot >= pets.Count) continue;
            int id = pets[slot];
            DrawIcon(graphics, id, Rectangle.Inflate(box, -3, -3));
            if (banned)
            {
                using var strike = new Pen(Color.FromArgb(200, 85, 85, 85), 3f);
                graphics.DrawLine(strike, box.Left + 4, box.Bottom - 4, box.Right - 4, box.Top + 4);
            }
            string name = _names.TryGetValue(id, out var known) ? known : "#" + id;
            DpiTextMetrics.erUyMgry6Mk(graphics, name, _smallFont, new Rectangle(box.X - 4, box.Bottom + 1, box.Width + 8, 14),
                text, TextFormatFlags.EndEllipsis | TextFormatFlags.HorizontalCenter);
        }
    }

    private void DrawIcon(Graphics graphics, int id, Rectangle bounds)
    {
        string? path = _iconPath(id, OnIconReady);
        Image? image = null;
        if (path != null && !_images.TryGetValue(path, out image))
        {
            try { image = Image.FromFile(path); }
            catch { image = null; }
            _images[path] = image;
        }
        if (image != null)
        {
            PixelAlignedImageRenderer.Jl72jdLPgw(graphics, image, bounds);
            return;
        }
        using var brush = new SolidBrush(Color.FromArgb(48, 136, 136, 136));
        graphics.FillRectangle(brush, bounds);
        DpiTextMetrics.erUyMgry6Mk(graphics, id.ToString(), _numberFont, bounds, Color.Gray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private void OnIconReady()
    {
        if (IsDisposed || Disposing || !IsHandleCreated) return;
        try
        {
            BeginInvoke(() =>
            {
                if (IsDisposed || Disposing || _list.IsDisposed) return;
                _list.Invalidate();
                Invalidate();
            });
        }
        catch (InvalidOperationException) { }
    }
}
