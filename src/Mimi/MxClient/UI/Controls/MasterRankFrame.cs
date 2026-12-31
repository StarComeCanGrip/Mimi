using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MxClient.UI;

internal sealed class MasterRankFrame : Control
{
	private const int EdgeWidth = 4;
	// Logical coordinates measured inward from the corner. The narrow neck
	// beside the title bar leaves room for the icon and window controls.
	private static readonly Point[] CornerOutline =
	[
		new(0, 0), new(80, 0), new(70, 4), new(49, 5), new(41, 7),
		new(29, 5), new(8, 5), new(6, 11), new(7, 25), new(14, 30),
		new(21, 28), new(20, 33), new(29, 42), new(23, 52),
		new(16, 56), new(8, 59), new(7, 73), new(3, 84), new(0, 84)
	];
	private static readonly Point[] GemOutline = [new(14, 30), new(26, 42), new(14, 54), new(2, 42)];
	private const int WmNcHitTest = 0x0084;
	private const int HitTransparent = -1;

	public MasterRankFrame()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw, true);
		SetStyle(ControlStyles.Selectable, false);
		TabStop = false;
		AccessibleRole = AccessibleRole.Graphic;
	}

	private float FrameScale => DeviceDpi / 96f;

	protected override void OnSizeChanged(EventArgs e)
	{
		base.OnSizeChanged(e);
		UpdateFrameRegion();
	}

	protected override void OnDpiChangedAfterParent(EventArgs e)
	{
		base.OnDpiChangedAfterParent(e);
		UpdateFrameRegion();
	}

	private void UpdateFrameRegion()
	{
		// The window region leaves the Flash surface and the title buttons exposed.
		int edge = (int)Math.Ceiling(EdgeWidth * FrameScale);
		var outline = new Region(ClientRectangle);
		if (Width > edge * 2 && Height > edge * 2)
			outline.Exclude(Rectangle.Inflate(ClientRectangle, -edge, -edge));
		AddCorner(0, 0, 1, 1);
		AddCorner(Width, 0, -1, 1);
		AddCorner(0, Height, 1, -1);
		AddCorner(Width, Height, -1, -1);
		outline.Intersect(ClientRectangle);
		Region = outline;
		Invalidate();

		void AddCorner(int x, int y, int directionX, int directionY)
		{
			using var path = new GraphicsPath();
			path.AddPolygon(CornerOutline);
			using var transform = new Matrix(directionX * FrameScale, 0, 0, directionY * FrameScale, x, y);
			path.Transform(transform);
			outline.Union(path);
		}
	}

	protected override void WndProc(ref Message message)
	{
		if (message.Msg == WmNcHitTest)
		{
			message.Result = (IntPtr)HitTransparent;
			return;
		}
		base.WndProc(ref message);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		float scale = FrameScale;
		float width = Width / scale;
		float height = Height / scale;
		if (width <= EdgeWidth * 2 || height <= EdgeWidth * 2)
			return;

		Graphics g = e.Graphics;
		g.ScaleTransform(scale, scale);
		var bounds = new RectangleF(0, 0, width, height);
		using var gold = new LinearGradientBrush(bounds, Color.Goldenrod, Color.DarkGoldenrod, 25f);
		gold.InterpolationColors = new ColorBlend
		{
			Colors = [Color.SaddleBrown, Color.Gold, Color.LemonChiffon, Color.Goldenrod, Color.LightYellow, Color.DarkGoldenrod],
			Positions = [0f, .17f, .34f, .55f, .83f, 1f]
		};
		// Windows clips this fill to the narrow outline.
		g.FillRectangle(gold, bounds);
		using var darkRim = new Pen(Color.FromArgb(119, 62, 17));
		using var highlight = new Pen(Color.FromArgb(255, 239, 162));
		g.DrawRectangle(darkRim, .5f, .5f, width - 1, height - 1);
		g.DrawRectangle(highlight, 1.5f, 1.5f, width - 3, height - 3);
		g.DrawRectangle(darkRim, 3.5f, 3.5f, width - 7, height - 7);

		g.SmoothingMode = SmoothingMode.AntiAlias;
		DrawCorner(g, 0, 0, 1, 1);
		DrawCorner(g, width, 0, -1, 1);
		DrawCorner(g, 0, height, 1, -1);
		DrawCorner(g, width, height, -1, -1);
	}

	private static void DrawCorner(Graphics g, float x, float y, int directionX, int directionY)
	{
		GraphicsState original = g.Save();
		g.TranslateTransform(x, y);
		g.ScaleTransform(directionX, directionY);
		using var setting = new LinearGradientBrush(new Rectangle(0, 0, 30, 56),
			Color.LemonChiffon, Color.DarkGoldenrod, 35f);
		g.FillPolygon(setting, CornerOutline);
		g.DrawPolygon(Pens.SaddleBrown, CornerOutline);
		g.DrawLines(Pens.Cornsilk, new Point[] { new(4, 24), new(3, 3), new(39, 3), new(42, 5), new(69, 2) });
		g.DrawLines(Pens.Gold, new Point[] { new(26, 45), new(18, 53), new(6, 58), new(4, 74) });

		using var jewel = new LinearGradientBrush(new Rectangle(2, 30, 24, 24),
			Color.HotPink, Color.FromArgb(113, 8, 65), 65f);
		g.FillPolygon(jewel, GemOutline);
		g.FillPolygon(Brushes.LightPink, new Point[] { GemOutline[0], new(11, 40), GemOutline[3] });
		g.FillPolygon(Brushes.MediumVioletRed, new Point[] { new(11, 40), GemOutline[1], GemOutline[2] });
		g.DrawPolygon(Pens.Maroon, GemOutline);
		g.DrawLine(Pens.LavenderBlush, 5, 41, 13, 33);
		g.Restore(original);
	}
}
