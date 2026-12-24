using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;
using MxClient.UI.Theming;

namespace MxClient.UI.Rendering;

internal static partial class SkillBlindTextRenderer
{
	private static readonly Color SuffixColor = Color.FromArgb(207, 48, 48);
	private static readonly Font BoldSkillFont = new(ClientThemeManager.xkcyEbAWtZs, ClientThemeManager.xkcyEbAWtZs.Style | FontStyle.Bold);
	private static readonly Dictionary<(Font Font, int Size), Font> FontCache = new();
	private static readonly StringFormat TextFormat = new(StringFormat.GenericTypographic)
	{
		Alignment = StringAlignment.Near,
		LineAlignment = StringAlignment.Center,
		FormatFlags = StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap
	};

	public static void DrawSkillText(Graphics graphics, string text, int uses, Rectangle bounds, Color color, int offsetX = 0, int offsetY = 0, bool bold = false, SkillBlindKind kind = SkillBlindKind.Uses) =>
		DrawSkillTextCore(graphics, text, uses, bounds, color, bold ? BoldSkillFont : ClientThemeManager.xkcyEbAWtZs, offsetX, offsetY + ClientThemeManager.RpryE5Zx0Ic, true, kind);

	public static void DrawSkillTextWithFont(Graphics graphics, string text, int uses, Rectangle bounds, Color color, Font font, SkillBlindKind kind = SkillBlindKind.Uses) =>
		DrawSkillTextCore(graphics, text, uses, bounds, color, font, 0, 0, false, kind);

	private static void DrawSkillTextCore(Graphics graphics, string text, int uses, Rectangle bounds, Color color, Font font, int offsetX, int offsetY, bool scaleToClient, SkillBlindKind kind)
	{
		if (string.IsNullOrEmpty(text) || uses == 0 || bounds.Width <= 0 || bounds.Height <= 0)
			return;

		string suffix = SkillBlindDisplay.Suffix(uses, kind);
		bool useGraphicsText = ClientThemeManager.aTsyEGDDJNF || ClientThemeManager.onhyE6hUXmo || GdiTextRenderer.UsesGraphicsTextRendering();
		float scale = !scaleToClient || useGraphicsText ? 1f : ClientThemeManager.l13yEocK6jZ;
		Rectangle drawBounds = new(
			(int)Math.Round((bounds.X + offsetX) * scale),
			(int)Math.Round((bounds.Y + offsetY) * scale),
			Math.Max(1, (int)Math.Round(Math.Max(1, bounds.Width - Math.Max(0, offsetX)) * scale)),
			Math.Max(1, (int)Math.Round(bounds.Height * scale)));
		float fontHeight = font.Unit == GraphicsUnit.Pixel ? font.Size : font.SizeInPoints * graphics.DpiY / 72f;
		int size = Math.Max(1, (int)Math.Floor(fontHeight * scale * 4f));
		Font mainFont;
		Font suffixFont;
		float mainWidth;
		while (true)
		{
			mainFont = GetScaledFont(font, size);
			suffixFont = GetScaledFont(font, Math.Max(1, size * 5 / 6));
			mainWidth = Measure(graphics, text, mainFont, useGraphicsText);
			float suffixWidth = Measure(graphics, suffix, suffixFont, useGraphicsText);
			float availableWidth = Math.Max(1, drawBounds.Width - 1);
			if (mainWidth + suffixWidth <= availableWidth || size <= 1)
				break;
			size = Math.Max(1, Math.Min(size - 1, (int)Math.Floor(size * availableWidth / (mainWidth + suffixWidth))));
		}

		if (!useGraphicsText)
		{
			int mainPixelWidth = Math.Min(drawBounds.Width, (int)Math.Ceiling(mainWidth));
			DpiTextMetrics.DrawText(graphics, text, mainFont, new Rectangle(drawBounds.X, drawBounds.Y, mainPixelWidth, drawBounds.Height), ClientThemeManager.vE9yHfQ4kRh(color), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPadding);
			int suffixPixelWidth = drawBounds.Width - mainPixelWidth;
			if (suffixPixelWidth > 0)
				DpiTextMetrics.DrawText(graphics, suffix, suffixFont, new Rectangle(drawBounds.X + mainPixelWidth, drawBounds.Y, suffixPixelWidth, drawBounds.Height), ClientThemeManager.vE9yHfQ4kRh(SuffixColor), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPadding);
			return;
		}

		GraphicsState state = graphics.Save();
		try
		{
			graphics.SetClip(drawBounds, CombineMode.Intersect);
			using SolidBrush mainBrush = new(ClientThemeManager.vE9yHfQ4kRh(color));
			using SolidBrush suffixBrush = new(ClientThemeManager.vE9yHfQ4kRh(SuffixColor));
			graphics.DrawString(text, mainFont, mainBrush, new RectangleF(drawBounds.X, drawBounds.Y, mainWidth + 1f, drawBounds.Height), TextFormat);
			graphics.DrawString(suffix, suffixFont, suffixBrush, new RectangleF(drawBounds.X + mainWidth, drawBounds.Y, Math.Max(1f, drawBounds.Width - mainWidth), drawBounds.Height), TextFormat);
		}
		finally { graphics.Restore(state); }
	}

	private static float Measure(Graphics graphics, string text, Font font, bool useGraphicsText) => useGraphicsText
		? graphics.MeasureString(text, font, int.MaxValue, TextFormat).Width
		: DpiTextMetrics.MeasureText(text, font, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPadding).Width;

	private static Font GetScaledFont(Font font, int size)
	{
		if (!FontCache.TryGetValue((font, size), out Font? scaledFont))
			FontCache[(font, size)] = scaledFont = new Font(font.FontFamily, size / 4f, font.Style, GraphicsUnit.Pixel);
		return scaledFont;
	}
}
