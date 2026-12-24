using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MxClient.UI.Rendering;

internal static partial class GdiTextRenderer
{
	internal sealed class SavedDeviceContext : IDisposable
	{
		private readonly nint deviceContext;
		private readonly int savedState;
		private readonly int previousRenderDepth;
		private bool disposed;

		internal bool WasSaved { get; }

		internal SavedDeviceContext(nint deviceContext, int savedState, int previousRenderDepth, bool wasSaved)
		{
			this.deviceContext = deviceContext;
			this.savedState = savedState;
			this.previousRenderDepth = previousRenderDepth;
			WasSaved = wasSaved;
		}

		public void Dispose()
		{
			if (disposed) return;
			disposed = true;
			try
			{
				if (savedState != 0) RestoreDeviceContext(deviceContext, savedState);
			}
			finally { renderDepth = previousRenderDepth; }
		}
	}

	private struct BitmapInfoHeader
	{
		public int Size;
		public int Width;
		public int Height;
		public ushort Planes;
		public ushort BitCount;
		public int Compression;
		public int ImageSize;
		public int XPixelsPerMeter;
		public int YPixelsPerMeter;
		public int ColorsUsed;
		public int ImportantColors;
	}

	[ThreadStatic] private static int renderDepth;

	internal static TextFormatFlags GraphicsTextFormatFlags() => UsesGraphicsTextRendering()
		? TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform
		: TextFormatFlags.Default;

	internal static void DrawText(Graphics graphics, string text, Font font, Rectangle bounds, Color color, TextFormatFlags flags)
	{
		if (bounds.Width <= 0 || bounds.Height <= 0 || string.IsNullOrEmpty(text)) return;
		if (!UsesGraphicsTextRendering())
		{
			DpiTextMetrics.DrawText(graphics, text, font, bounds, color, flags);
			return;
		}
		using StringFormat format = new(StringFormat.GenericTypographic)
		{
			Alignment = flags.HasFlag(TextFormatFlags.HorizontalCenter) ? StringAlignment.Center : flags.HasFlag(TextFormatFlags.Right) ? StringAlignment.Far : StringAlignment.Near,
			LineAlignment = flags.HasFlag(TextFormatFlags.VerticalCenter) ? StringAlignment.Center : StringAlignment.Near,
			FormatFlags = StringFormatFlags.NoWrap,
			Trimming = flags.HasFlag(TextFormatFlags.EndEllipsis) ? StringTrimming.EllipsisCharacter : StringTrimming.Character
		};
		using SolidBrush brush = new(color);
		DrawString(graphics, text, font, brush, bounds, format);
	}

	internal static void DrawString(Graphics graphics, string text, Font font, Brush brush, RectangleF bounds, StringFormat format)
	{
		if (bounds.Width <= 0 || bounds.Height <= 0 || text.Length == 0) return;
		GraphicsState state = graphics.Save();
		try
		{
			graphics.SetClip(bounds, CombineMode.Intersect);
			graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
			graphics.DrawString(text, font, brush, bounds, format);
		}
		finally { graphics.Restore(state); }
	}

	internal static int MeasureTextWidth(Graphics graphics, string text, Font font) => UsesGraphicsTextRendering()
		? (int)Math.Ceiling(graphics.MeasureString(text, font, int.MaxValue, StringFormat.GenericTypographic).Width)
		: DpiTextMetrics.MeasureText(text, font, Size.Empty, TextFormatFlags.NoPadding).Width;

	internal static bool UsesGraphicsTextRendering() => renderDepth > 0;
	internal static bool IsTextRenderMessage(int message) => message is 791 or 792;
	internal static bool IsTextRenderMessage(in Message message) => message.Msg == 792 || message.Msg == 791 && (message.LParam.ToInt64() & 4) != 0;

	internal unsafe static bool RenderBitmapToHdc(nint targetHdc, Rectangle bounds, Func<Graphics, bool> draw)
	{
		if (targetHdc == IntPtr.Zero || bounds.Width <= 0 || bounds.Height <= 0 || (long)bounds.Width * bounds.Height > 8388608) return false;
		BitmapInfoHeader header = new() { Size = Marshal.SizeOf<BitmapInfoHeader>(), Width = bounds.Width, Height = -bounds.Height, Planes = 1, BitCount = 32 };
		nint memoryDc = CreateCompatibleDC(IntPtr.Zero);
		if (memoryDc == IntPtr.Zero) return false;
		nint bitmap = IntPtr.Zero, previousBitmap = IntPtr.Zero;
		try
		{
			bitmap = CreateDibSection(memoryDc, ref header, 0, out nint bits, IntPtr.Zero, 0);
			if (bitmap == IntPtr.Zero || bits == IntPtr.Zero) return false;
			previousBitmap = SelectObject(memoryDc, bitmap);
			if (previousBitmap == IntPtr.Zero || previousBitmap == new IntPtr(-1)) return false;
			using Graphics graphics = Graphics.FromHdc(memoryDc);
			graphics.PageUnit = GraphicsUnit.Pixel;
			graphics.SetClip(new Rectangle(Point.Empty, bounds.Size));
			if (!draw(graphics)) return false;
			GdiFlush();
			uint* pixels = (uint*)bits;
			for (int index = 0; index < bounds.Width * bounds.Height; index++) pixels[index] |= 0xFF000000u;
			return BitBlt(targetHdc, bounds.X, bounds.Y, bounds.Width, bounds.Height, memoryDc, 0, 0, 0x00CC0020);
		}
		catch (ExternalException) { return false; }
		finally
		{
			if (previousBitmap != IntPtr.Zero && previousBitmap != new IntPtr(-1)) SelectObject(memoryDc, previousBitmap);
			if (bitmap != IntPtr.Zero) DeleteObject(bitmap);
			DeleteDC(memoryDc);
		}
	}

	internal static bool RenderToGraphics(Graphics graphics, Rectangle bounds, Func<Graphics, bool> draw)
	{
		if (bounds.Width <= 0 || bounds.Height <= 0) return true;
		nint hdc = IntPtr.Zero;
		try { hdc = graphics.GetHdc(); return RenderBitmapToHdc(hdc, bounds, draw); }
		catch (ExternalException) { return false; }
		finally { if (hdc != IntPtr.Zero) graphics.ReleaseHdc(hdc); }
	}

	internal static SavedDeviceContext SaveDeviceContextForMessage(Control control, in Message message)
	{
		nint hdc = message.WParam;
		int savedState = hdc != IntPtr.Zero ? SaveDC(hdc) : 0;
		bool shouldSave = savedState != 0;
		if (shouldSave && message.Msg == 792)
		{
			Rectangle bounds = control.ClientRectangle;
			shouldSave = IntersectClipRect(hdc, bounds.Left, bounds.Top, bounds.Right, bounds.Bottom) != 0;
		}
		if (!shouldSave && savedState != 0) { RestoreDeviceContext(hdc, savedState); savedState = 0; }
		SavedDeviceContext result = new(hdc, savedState, renderDepth, shouldSave);
		if (shouldSave) renderDepth++;
		return result;
	}

	[DllImport("gdi32.dll", EntryPoint = "SaveDC", ExactSpelling = true)] private static extern int SaveDC(nint hdc);
	[DllImport("gdi32.dll", EntryPoint = "RestoreDC", ExactSpelling = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool RestoreDeviceContext(nint hdc, int savedState);
	[DllImport("gdi32.dll", EntryPoint = "IntersectClipRect", ExactSpelling = true)] private static extern int IntersectClipRect(nint hdc, int left, int top, int right, int bottom);
	[DllImport("gdi32.dll", EntryPoint = "CreateCompatibleDC", ExactSpelling = true)] private static extern nint CreateCompatibleDC(nint hdc);
	[DllImport("gdi32.dll", EntryPoint = "CreateDIBSection", ExactSpelling = true)] private static extern nint CreateDibSection(nint hdc, ref BitmapInfoHeader header, uint usage, out nint bits, nint section, uint offset);
	[DllImport("gdi32.dll", EntryPoint = "SelectObject", ExactSpelling = true)] private static extern nint SelectObject(nint hdc, nint objectHandle);
	[DllImport("gdi32.dll", EntryPoint = "DeleteObject", ExactSpelling = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool DeleteObject(nint objectHandle);
	[DllImport("gdi32.dll", EntryPoint = "DeleteDC", ExactSpelling = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool DeleteDC(nint hdc);
	[DllImport("gdi32.dll", EntryPoint = "BitBlt", ExactSpelling = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool BitBlt(nint target, int x, int y, int width, int height, nint source, int sourceX, int sourceY, int operation);
	[DllImport("gdi32.dll", EntryPoint = "GdiFlush", ExactSpelling = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool GdiFlush();
}
