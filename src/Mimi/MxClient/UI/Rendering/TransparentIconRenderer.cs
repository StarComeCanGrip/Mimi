using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace MxClient.UI.Rendering;

internal static partial class TransparentIconRenderer
{
	private static readonly Dictionary<string, Rectangle> VisibleBoundsCache = new();
	private static readonly ColorMatrix GrayscaleMatrix = new(
	[
		[0.299f, 0.299f, 0.299f, 0f, 0f],
		[0.587f, 0.587f, 0.587f, 0f, 0f],
		[0.114f, 0.114f, 0.114f, 0f, 0f],
		[0f, 0f, 0f, 1f, 0f],
		[0f, 0f, 0f, 0f, 1f]
	]);

	public static void DrawIcon(Graphics graphics, Rectangle destination, string cacheKey, Image image, bool grayscale)
	{
		if (!grayscale)
		{
			DrawIconPixels(graphics, destination, cacheKey, image);
			return;
		}

		Rectangle source = GetVisibleBounds(cacheKey, image);
		InterpolationMode previousInterpolation = graphics.InterpolationMode;
		PixelOffsetMode previousPixelOffset = graphics.PixelOffsetMode;
		graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
		graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
		using (ImageAttributes attributes = new())
		{
			attributes.SetColorMatrix(GrayscaleMatrix);
			graphics.DrawImage(image, destination, source.X, source.Y, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
		}
		graphics.InterpolationMode = previousInterpolation;
		graphics.PixelOffsetMode = previousPixelOffset;
	}

	public static void DrawIconPixels(Graphics graphics, Rectangle destination, string cacheKey, Image image)
	{
		Rectangle source = GetVisibleBounds(cacheKey, image);
		InterpolationMode previousInterpolation = graphics.InterpolationMode;
		PixelOffsetMode previousPixelOffset = graphics.PixelOffsetMode;
		graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
		graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
		graphics.DrawImage(image, destination, source, GraphicsUnit.Pixel);
		graphics.InterpolationMode = previousInterpolation;
		graphics.PixelOffsetMode = previousPixelOffset;
	}

	private static Rectangle GetVisibleBounds(string cacheKey, Image image)
	{
		if (VisibleBoundsCache.TryGetValue(cacheKey, out Rectangle cachedBounds))
			return cachedBounds;

		Rectangle fullBounds = new(0, 0, image.Width, image.Height);
		if (image is not Bitmap bitmap)
		{
			VisibleBoundsCache[cacheKey] = fullBounds;
			return fullBounds;
		}

		int left = image.Width, top = image.Height, right = -1, bottom = -1;
		for (int y = 0; y < image.Height; y++)
			for (int x = 0; x < image.Width; x++)
			{
				Color pixel = bitmap.GetPixel(x, y);
				if (pixel.A <= 8 || (pixel.R >= 246 && pixel.G >= 246 && pixel.B >= 246) ||
					(pixel.R >= 220 && pixel.G >= 225 && pixel.B >= 240))
					continue;
				left = Math.Min(left, x);
				right = Math.Max(right, x);
				top = Math.Min(top, y);
				bottom = Math.Max(bottom, y);
			}

		Rectangle visibleBounds = right < 0 ? fullBounds : Rectangle.FromLTRB(left, top, right + 1, bottom + 1);
		VisibleBoundsCache[cacheKey] = visibleBounds;
		return visibleBounds;
	}
}
