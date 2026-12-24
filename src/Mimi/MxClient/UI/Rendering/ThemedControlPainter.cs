using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MxClient.UI.Theming;

namespace MxClient.UI.Rendering;

internal static partial class ThemedControlPainter
{
	private static readonly Color DefaultBorderColor = Color.FromArgb(220, 220, 220);
	private static readonly ConditionalWeakTable<Control, object> PaintedControls = new();
	private static readonly ConditionalWeakTable<Control, object> AttachedContainers = new();
	private static readonly object Marker = new();

	public static void AttachTheme(Control control)
	{
		if (ClientThemeManager.pcby0gWErQl(control))
			return;

		ClientSkinPalette.AttachHover(control);
		AttachSpecialPainting(control);
		if (!AttachedContainers.TryGetValue(control, out _))
		{
			AttachedContainers.Add(control, Marker);
			control.ControlAdded += (_, args) =>
			{
				if (ClientSkinPalette.HasSkin && control.IsHandleCreated)
					ClientThemeManager.fmRy0Hce4Ho(args.Control);
				AttachTheme(args.Control);
			};
		}

		foreach (Control child in control.Controls)
			AttachTheme(child);
	}

	private static void AttachSpecialPainting(Control control)
	{
		if (PaintedControls.TryGetValue(control, out _))
			return;

		if (control is GroupBox groupBox)
		{
			PaintedControls.Add(control, Marker);
			groupBox.Paint += PaintGroupBox;
			groupBox.Invalidate();
		}
		else if (control is Button { FlatStyle: FlatStyle.Flat } button)
		{
			PaintedControls.Add(control, Marker);
			button.Paint += PaintFlatButton;
			button.Invalidate();
		}
	}

	internal static Color GetOpaqueParentColor(Control control)
	{
		for (Control? parent = control.Parent; parent != null; parent = parent.Parent)
			if (parent.BackColor.A == byte.MaxValue)
				return parent.BackColor;
		return SystemColors.Control;
	}

	private static void PaintGroupBox(object? sender, PaintEventArgs e)
	{
		if (sender is not GroupBox groupBox)
			return;

		Color backgroundColor = groupBox.BackColor.A == byte.MaxValue ? groupBox.BackColor : GetOpaqueParentColor(groupBox);
		Graphics graphics = e.Graphics;
		graphics.Clear(ClientThemeManager.HW2yH1waNlv(backgroundColor));

		TextFormatFlags textFlags = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
		Size textSize = string.IsNullOrEmpty(groupBox.Text) ? Size.Empty : DpiTextMetrics.MeasureText(graphics, groupBox.Text, groupBox.Font, Size.Empty, textFlags);
		int titleOffset = Math.Max(0, textSize.Height / 2);
		Rectangle borderBounds = new(0, titleOffset, groupBox.Width - 1, groupBox.Height - titleOffset - 1);
		if (ClientSkinPalette.HasSkin)
			ClientSkinPalette.DrawSurface(graphics, borderBounds, ClientSkinPalette.Panel, ClientThemeManager.jxQy0F2LrfL());
		ClientThemeManager.oyPy0LG1BpL(graphics, DefaultBorderColor, borderBounds, ClientThemeManager.jxQy0F2LrfL());
		if (textSize.Width <= 0)
			return;

		Rectangle titleBounds = new(8, 0, textSize.Width + 4, textSize.Height);
		using (SolidBrush brush = new(ClientThemeManager.HW2yH1waNlv(backgroundColor)))
			graphics.FillRectangle(brush, titleBounds);
		DpiTextMetrics.DrawText(graphics, groupBox.Text, groupBox.Font, new Rectangle(titleBounds.X + 2, 0, textSize.Width + 2, textSize.Height), ClientThemeManager.vE9yHfQ4kRh(groupBox.Enabled ? groupBox.ForeColor : SystemColors.GrayText), textFlags);
	}

	private static void PaintFlatButton(object? sender, PaintEventArgs e)
	{
		if (sender is not Button button)
			return;

		Graphics graphics = e.Graphics;
		Rectangle bounds = new(0, 0, button.Width, button.Height);
		Color borderColor = button.FlatAppearance.BorderColor.IsEmpty || button.FlatAppearance.BorderColor.A == 0 ? DefaultBorderColor : button.FlatAppearance.BorderColor;
		SmoothingMode previousSmoothing = graphics.SmoothingMode;
		graphics.SmoothingMode = SmoothingMode.None;
		using (Pen backgroundPen = new(button.BackColor))
			graphics.DrawRectangle(backgroundPen, 0, 0, button.Width - 1, button.Height - 1);
		graphics.SmoothingMode = previousSmoothing;
		using (GraphicsPath roundedPath = ClientThemeManager.VCJy0O4OWI7(new Rectangle(0, 0, button.Width + 1, button.Height + 1), ClientThemeManager.BXGy0nmx8wB()))
		using (Region outsideRegion = new(bounds))
		using (SolidBrush outsideBrush = new(ClientThemeManager.HW2yH1waNlv(GetOpaqueParentColor(button))))
		{
			outsideRegion.Exclude(roundedPath);
			graphics.FillRegion(outsideBrush, outsideRegion);
		}
		ClientThemeManager.oyPy0LG1BpL(graphics, borderColor, bounds, ClientThemeManager.BXGy0nmx8wB());
		if (!ClientSkinPalette.HasSkin || button.Width <= 10 || button.Height <= 8)
			return;
		using Pen highlightPen = new(Color.FromArgb(ClientThemeManager.DGayE0bpXES ? 35 : 160, Color.White));
		graphics.DrawLine(highlightPen, ClientThemeManager.BXGy0nmx8wB(), 2, button.Width - ClientThemeManager.BXGy0nmx8wB() - 1, 2);
	}
}
