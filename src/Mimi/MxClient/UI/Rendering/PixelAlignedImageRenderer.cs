using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using MxClient.Core.Behavior;

namespace MxClient.UI.Rendering;

internal static partial class PixelAlignedImageRenderer
{

	public static float GetTransformScale(Graphics graphics)
	{
		try
		{
			using Matrix matrix = graphics.Transform;
			float[] elements = matrix.Elements;
			return Math.Max(Math.Abs(elements[0]), Math.Abs(elements[3]));
		}
		catch
		{
			return 1f;
		}
	}

	public static void DrawImage(Graphics graphics, Image image, Rectangle destination, ImageAttributes? attributes = null)
	{
		ImageFilter imageFilter = ImageScalePolicy.Choose(image.Width, image.Height, destination.Width, destination.Height, GetTransformScale(graphics));
		InterpolationMode previousInterpolation = graphics.InterpolationMode;
		PixelOffsetMode previousPixelOffset = graphics.PixelOffsetMode;
		graphics.InterpolationMode = imageFilter == ImageFilter.Bicubic ? InterpolationMode.HighQualityBicubic : InterpolationMode.NearestNeighbor;
		graphics.PixelOffsetMode = imageFilter == ImageFilter.Bicubic ? PixelOffsetMode.HighQuality : PixelOffsetMode.Half;
		if (attributes != null)
			graphics.DrawImage(image, destination, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
		else
			graphics.DrawImage(image, destination);
		graphics.InterpolationMode = previousInterpolation;
		graphics.PixelOffsetMode = previousPixelOffset;
	}
}
