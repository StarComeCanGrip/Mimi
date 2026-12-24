using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using MxClient.Core.Behavior;

namespace MxClient.UI.Rendering;

internal static partial class StrikethroughTextRenderer
{
	internal struct PreparedText : IEquatable<PreparedText>
	{
		public string CleanText { get; private set; }
		public CharacterRange[] StrikeRanges { get; private set; }

		public PreparedText(string cleanText, CharacterRange[] strikeRanges)
		{
			CleanText = cleanText;
			StrikeRanges = strikeRanges;
		}

		public void Deconstruct(out string cleanText, out CharacterRange[] strikeRanges)
		{
			cleanText = CleanText;
			strikeRanges = StrikeRanges;
		}

		public override string ToString() => $"PreparedText {{ CleanText = {CleanText}, StrikeRanges = {StrikeRanges} }}";
		public bool Equals(PreparedText other) => EqualityComparer<string>.Default.Equals(CleanText, other.CleanText) && EqualityComparer<CharacterRange[]>.Default.Equals(StrikeRanges, other.StrikeRanges);
		public override bool Equals(object? obj) => obj is PreparedText other && Equals(other);
		public override int GetHashCode() => EqualityComparer<string>.Default.GetHashCode(CleanText) * -1521134295 + EqualityComparer<CharacterRange[]>.Default.GetHashCode(StrikeRanges);
		public static bool operator ==(PreparedText left, PreparedText right) => left.Equals(right);
		public static bool operator !=(PreparedText left, PreparedText right) => !left.Equals(right);
	}

	internal static PreparedText PrepareText(string text)
	{
		var (cleanText, ranges) = MarkTipParser.Parse(text);
		CharacterRange[] strikeRanges = ranges.Select(range => new CharacterRange(range.Item1, range.Item2)).ToArray();
		return new PreparedText(cleanText, strikeRanges);
	}

	internal static void DrawPreparedText(Graphics graphics, string text, Font font, Color color, RectangleF bounds, CharacterRange[] strikeRanges, CharacterRange[]? redHighlights = null)
	{
		if (bounds.Width <= 0 || bounds.Height <= 0)
			return;

		using StringFormat format = StringFormat.GenericDefault;
		using Region strikeRegion = MeasureCharacterRanges(graphics, text, font, bounds, format, strikeRanges);
		using Region highlightRegion = MeasureCharacterRanges(graphics, text, font, bounds, format, redHighlights ?? Array.Empty<CharacterRange>());
		using Region normalRegion = new(bounds);
		normalRegion.Exclude(highlightRegion);
		normalRegion.Exclude(strikeRegion);
		using Region normalStrikeRegion = strikeRegion.Clone();
		normalStrikeRegion.Exclude(highlightRegion);
		using Region highlightNormalRegion = highlightRegion.Clone();
		highlightNormalRegion.Exclude(strikeRegion);
		using Region highlightStrikeRegion = highlightRegion.Clone();
		highlightStrikeRegion.Intersect(strikeRegion);
		using Font strikeFont = new(font, font.Style | FontStyle.Strikeout);
		using SolidBrush normalBrush = new(color);
		using SolidBrush highlightBrush = new(Color.FromArgb(197, 22, 32));
		DrawTextClipped(graphics, normalRegion, text, font, normalBrush, bounds, format, false);
		DrawTextClipped(graphics, normalStrikeRegion, text, strikeFont, normalBrush, bounds, format, false);
		DrawTextClipped(graphics, highlightNormalRegion, text, font, highlightBrush, bounds, format, true);
		DrawTextClipped(graphics, highlightStrikeRegion, text, strikeFont, highlightBrush, bounds, format, true);
	}

	private static Region MeasureCharacterRanges(Graphics graphics, string text, Font font, RectangleF bounds, StringFormat format, CharacterRange[] ranges)
	{
		Region region = new();
		region.MakeEmpty();
		foreach (CharacterRange[] chunk in ranges.Chunk(32))
		{
			format.SetMeasurableCharacterRanges(chunk);
			foreach (Region measuredRegion in graphics.MeasureCharacterRanges(text, font, bounds, format))
			{
				using (measuredRegion) region.Union(measuredRegion);
			}
		}
		return region;
	}

	private static void DrawTextClipped(Graphics graphics, Region clipRegion, string text, Font font, Brush brush, RectangleF bounds, StringFormat format, bool emphasize)
	{
		GraphicsState state = graphics.Save();
		try
		{
			graphics.SetClip(clipRegion, CombineMode.Intersect);
			graphics.DrawString(text, font, brush, bounds, format);
			if (emphasize)
				graphics.DrawString(text, font, brush, new RectangleF(bounds.X + 0.8f, bounds.Y, bounds.Width, bounds.Height), format);
		}
		finally { graphics.Restore(state); }
	}
}
