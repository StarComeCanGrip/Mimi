using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MxClient.UI.Rendering;

internal static partial class DpiTextMetrics
{
	private static readonly ConditionalWeakTable<Font, Font> ConvertedFonts = new();
	internal static readonly int SystemDpi = GetSystemDpi();
	internal static readonly bool NeedsDpiFontConversion = DetectPixelFontMismatch();

	[DllImport("user32.dll", EntryPoint = "GetDpiForSystem", ExactSpelling = true)]
	private static extern uint GetDpiForSystemNative();

	[DllImport("gdi32.dll", EntryPoint = "GetDeviceCaps", ExactSpelling = true)]
	private static extern int GetDeviceCapsNative(nint deviceContext, int index);

	internal static Font ConvertPixelFontToPoints(Font font, int dpi) =>
		new(font.FontFamily, font.Size * 72f / dpi, font.Style, GraphicsUnit.Point, font.GdiCharSet, font.GdiVerticalFont);

	internal static void DrawText(IDeviceContext deviceContext, string? text, Font? font, Rectangle bounds, Color color) =>
		TextRenderer.DrawText(deviceContext, text, GetDrawingFont(font), bounds, color);

	internal static void DrawText(IDeviceContext deviceContext, string? text, Font? font, Rectangle bounds, Color color, TextFormatFlags flags) =>
		TextRenderer.DrawText(deviceContext, text, GetDrawingFont(font), bounds, color, flags);

	internal static void DrawTextAt(IDeviceContext deviceContext, string? text, Font? font, Point location, Color color, TextFormatFlags flags) =>
		TextRenderer.DrawText(deviceContext, text, GetDrawingFont(font), location, color, flags);

	internal static Size MeasureText(string? text, Font? font) => TextRenderer.MeasureText(text, GetDrawingFont(font));

	internal static Size MeasureText(string? text, Font? font, Size proposedSize, TextFormatFlags flags) =>
		TextRenderer.MeasureText(text, GetDrawingFont(font), proposedSize, flags);

	internal static Size MeasureText(IDeviceContext deviceContext, string? text, Font? font, Size proposedSize, TextFormatFlags flags) =>
		TextRenderer.MeasureText(deviceContext, text, GetDrawingFont(font), proposedSize, flags);

	private static Font? GetDrawingFont(Font? font)
	{
		if (!NeedsDpiFontConversion || font == null || font.Unit != GraphicsUnit.Pixel)
			return font;
		return ConvertedFonts.GetValue(font, source => ConvertPixelFontToPoints(source, SystemDpi));
	}

	private static int GetSystemDpi()
	{
		if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 14393))
			return (int)GetDpiForSystemNative();

		using Graphics graphics = Graphics.FromHwnd(IntPtr.Zero);
		nint deviceContext = graphics.GetHdc();
		try
		{
			return GetDeviceCapsNative(deviceContext, 88);
		}
		finally
		{
			graphics.ReleaseHdc(deviceContext);
		}
	}

	private static bool DetectPixelFontMismatch()
	{
		if (SystemDpi <= 0)
			return false;
		using Font pixelFont = new("Microsoft YaHei UI", 32f, GraphicsUnit.Pixel);
		using Font pointFont = ConvertPixelFontToPoints(pixelFont, SystemDpi);
		Size pixelSize = TextRenderer.MeasureText("刷新重登", pixelFont, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
		Size pointSize = TextRenderer.MeasureText("刷新重登", pointFont, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
		return Math.Abs(pixelSize.Width - pointSize.Width) > "刷新重登".Length || Math.Abs(pixelSize.Height - pointSize.Height) > 2;
	}
}
