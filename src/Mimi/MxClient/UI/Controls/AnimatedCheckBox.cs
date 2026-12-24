using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Theming;

using MxClient.UI.Rendering;



namespace MxClient.UI.Controls;

internal sealed class AnimatedCheckBox : CheckBox
{
	private bool Wq2yenaflrk;

	public AnimatedCheckBox()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		base.Appearance = Appearance.Normal;
		base.FlatStyle = FlatStyle.Flat;
		AutoSize = false;
		base.Height = 24;
		BackColor = ParchmentDrawingTheme.Jney4YKvJHR;
		ForeColor = ParchmentDrawingTheme.GKFy47RELxd;
		Font = ParchmentDrawingTheme.RJ0y4oqIicL(11f);
		Cursor = Cursors.Hand;
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		graphics.Clear(ClientSkinPalette.HasSkin ? ClientSkinPalette.Panel : BackColor);
		if (ClientSkinPalette.HasSkin)
		{
			ClientSkinPalette.DrawSurface(graphics, base.ClientRectangle, ClientSkinPalette.Panel, ClientThemeManager.BXGy0nmx8wB());
		}
		graphics.SmoothingMode = SmoothingMode.None;
		Rectangle rectangle = new Rectangle(0, (base.Height - 14) / 2, 14, 14);
		using (Pen pen = new Pen((!ClientSkinPalette.HasSkin) ? ((base.Checked || Wq2yenaflrk) ? ParchmentDrawingTheme.GKFy47RELxd : ParchmentDrawingTheme.LJoy4V2YhsO) : ((base.Checked || Wq2yenaflrk) ? ClientSkinPalette.Accent : ClientSkinPalette.Edge), 1f))
		{
			graphics.DrawRectangle(pen, (float)rectangle.X + 0.5f, (float)rectangle.Y + 0.5f, rectangle.Width - 1, rectangle.Height - 1);
		}
		if (base.Checked)
		{
			Color color;
			if (ClientSkinPalette.HasSkin)
			{
				color = ClientSkinPalette.Text;
			}
			else
			{
				color = ParchmentDrawingTheme.GKFy47RELxd;
			}
			using Pen pen2 = new Pen(color, 1.6f);
			graphics.DrawLine(pen2, rectangle.X + 3, rectangle.Y + 7, rectangle.X + 6, rectangle.Y + 10);
			graphics.DrawLine(pen2, rectangle.X + 6, rectangle.Y + 10, rectangle.X + 11, rectangle.Y + 3);
		}
		DpiTextMetrics.erUyMgry6Mk(graphics, Text, Font, new Rectangle(22, 0, base.Width - 22, base.Height), ClientSkinPalette.HasSkin ? ClientSkinPalette.Text : ForeColor, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
	}

	protected override void OnMouseEnter(EventArgs P_0)
	{
		Wq2yenaflrk = true;
		Invalidate();
		base.OnMouseEnter(P_0);
	}

	protected override void OnMouseLeave(EventArgs P_0)
	{
		Wq2yenaflrk = false;
		Invalidate();
		base.OnMouseLeave(P_0);
	}

	static AnimatedCheckBox()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
