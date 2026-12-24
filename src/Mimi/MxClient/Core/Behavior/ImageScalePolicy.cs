using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class ImageScalePolicy
{

	public static ImageFilter Choose(int srcW, int srcH, int dstW, int dstH, float deviceScale)
	{
		if (Math.Abs(deviceScale - 1f) >= 0.001f)
		{
			return ImageFilter.Bicubic;
		}
		if (srcW <= dstW && srcH <= dstH)
		{
			return ImageFilter.Nearest;
		}
		return ImageFilter.Bicubic;
	}

	static ImageScalePolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
