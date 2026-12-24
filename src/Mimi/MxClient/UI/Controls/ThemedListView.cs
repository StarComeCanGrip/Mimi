using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Net;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Controls;

internal sealed class ThemedListView : ListView
{
	private int ckUyyoQDEys;

	public ThemedListView()
	{
		ckUyyoQDEys = -1;
		base.View = View.Details;
		base.FullRowSelect = true;
		base.MultiSelect = false;
		base.HideSelection = false;
		base.BorderStyle = BorderStyle.None;
		base.HeaderStyle = ColumnHeaderStyle.Nonclickable;
		base.OwnerDraw = true;
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		BackColor = CardColorPalette.Card;
		ForeColor = CardColorPalette.WmrybVUOOT4();
		base.SmallImageList = new ImageList
		{
			ImageSize = new Size(1, 24)
		};
		DoubleBuffered = true;
	}

	protected override void OnMouseMove(MouseEventArgs P_0)
	{
		base.OnMouseMove(P_0);
		int num = HitTest(P_0.Location).Item?.Index ?? (-1);
		if (num != ckUyyoQDEys)
		{
			ckUyyoQDEys = num;
			Invalidate();
		}
	}

	protected override void OnMouseLeave(EventArgs P_0)
	{
		base.OnMouseLeave(P_0);
		if (ckUyyoQDEys != -1)
		{
			ckUyyoQDEys = -1;
			Invalidate();
		}
	}

	protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs P_0)
	{
		using SolidBrush brush = new SolidBrush(ClientThemeManager.DGayE0bpXES ? Color.FromArgb(44, 42, 38) : Color.FromArgb(250, 248, 244));
		P_0.Graphics.FillRectangle(brush, P_0.Bounds);
		using (Pen pen = new Pen(CardColorPalette.he1ybvfMGQD()))
		{
			P_0.Graphics.DrawLine(pen, P_0.Bounds.Left, P_0.Bounds.Bottom - 1, P_0.Bounds.Right, P_0.Bounds.Bottom - 1);
		}
		DpiTextMetrics.erUyMgry6Mk(P_0.Graphics, P_0.Header?.Text ?? "", ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f, FontStyle.Bold), new Rectangle(P_0.Bounds.X + 8, P_0.Bounds.Y, P_0.Bounds.Width - 12, P_0.Bounds.Height), CardColorPalette.FJBybIxeD3I(), TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter);
	}

	private static GraphicsPath jF1yy69NZML(Rectangle P_0, int P_1)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		int num = P_1 * 2;
		graphicsPath.AddArc(P_0.X, P_0.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(P_0.Right - num, P_0.Y, num, num, 270f, 90f);
		graphicsPath.AddArc(P_0.Right - num, P_0.Bottom - num, num, num, 0f, 90f);
		graphicsPath.AddArc(P_0.X, P_0.Bottom - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	protected override void OnDrawItem(DrawListViewItemEventArgs P_0)
	{
		P_0.DrawDefault = false;
	}

	protected override void OnDrawSubItem(DrawListViewSubItemEventArgs P_0)
	{
		ListViewItem item = P_0.Item;
		Rectangle rect = new Rectangle(0, item.Bounds.Top, base.ClientSize.Width, item.Bounds.Height);
		bool selected = item.Selected;
		bool flag = item.Index == ckUyyoQDEys;
		Color color = (selected ? CardColorPalette.eOWybXoQGYp() : ((!flag) ? CardColorPalette.Card : CardColorPalette.WJsybCYr2Cj()));
		using SolidBrush brush = new SolidBrush(color);
		if (P_0.ColumnIndex == 0)
		{
			P_0.Graphics.FillRectangle(brush, rect);
		}
		object obj = P_0.SubItem?.Text;
		if (obj == null)
		{
			obj = "";
		}
		string p_ = (string)obj;
		Color color2 = ((!(item.Tag is MorphRule morphRule) || morphRule.Problem.Length == 0 || selected) ? CardColorPalette.WmrybVUOOT4() : CardColorPalette.LAnybQ9GVuU());
		Color p_2 = color2;
		int num = P_0.Bounds.X + 8;
		if (P_0.ColumnIndex == 0)
		{
			Rectangle p_3 = new Rectangle(num, rect.Top + (rect.Height - 14) / 2, 14, 14);
			Graphics graphics = P_0.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			if (!item.Checked)
			{
				Color color3 = ((!ClientThemeManager.DGayE0bpXES) ? Color.FromArgb(201, 195, 182) : Color.FromArgb(90, 85, 76));
				using Pen pen = new Pen(color3);
				using GraphicsPath path = jF1yy69NZML(p_3, 3);
				using SolidBrush brush2 = new SolidBrush(CardColorPalette.Card);
				graphics.FillPath(brush2, path);
				graphics.DrawPath(pen, path);
			}
			else
			{
				using SolidBrush brush3 = new SolidBrush(CardColorPalette.qGoybjVc78X());
				using GraphicsPath path2 = jF1yy69NZML(p_3, 3);
				graphics.FillPath(brush3, path2);
				using Pen pen2 = new Pen(Color.White, 1.8f)
				{
					StartCap = LineCap.Round,
					EndCap = LineCap.Round,
					LineJoin = LineJoin.Round
				};
				graphics.DrawLines(pen2, new PointF[3]
				{
					new PointF((float)p_3.Left + 3.2f, (float)p_3.Top + 7.4f),
					new PointF((float)p_3.Left + 6.1f, (float)p_3.Top + 10.2f),
					new PointF((float)p_3.Left + 11f, (float)p_3.Top + 4.4f)
				});
			}
			graphics.SmoothingMode = SmoothingMode.None;
			num += 22;
		}
		int x = num;
		int y = P_0.Bounds.Y;
		int width = P_0.Bounds.Width - (num - P_0.Bounds.X) - 6;
		DpiTextMetrics.erUyMgry6Mk(P_3: new Rectangle(x, y, width, P_0.Bounds.Height), dc: P_0.Graphics, P_1: p_, P_2: Font, P_4: p_2, P_5: TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
		using Pen pen3 = new Pen(CardColorPalette.he1ybvfMGQD());
		P_0.Graphics.DrawLine(pen3, 0, rect.Bottom - 1, rect.Right, rect.Bottom - 1);
	}

	static ThemedListView()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
