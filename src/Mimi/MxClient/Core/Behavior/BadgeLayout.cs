using System;
using System.Drawing;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class BadgeLayout
{
	public const int IconSize = 16;

	public const int GapX = 2;

	public const int GapY = 3;

	public const int Rows = 2;

	public static int Columns(int width, int gapX = 2)
	{
		return Math.Max(1, (Math.Max(0, width) + gapX) / (16 + gapX));
	}

	public static int RowsFor(int height, int gapY = 3)
	{
		return Math.Max(1, (Math.Max(0, height) + gapY) / (16 + gapY));
	}

	public static int Capacity(int width, int height, int gapX = 2, int gapY = 3)
	{
		return Columns(width, gapX) * RowsFor(height, gapY);
	}

	public static Rectangle Slot(Rectangle area, int index, int gapX = 2, int gapY = 3)
	{
		int num = Columns(area.Width, gapX);
		int num2 = index / num;
		int num3 = index % num;
		return new Rectangle(area.X + num3 * (16 + gapX), area.Y + num2 * (16 + gapY), 16, 16);
	}

	static BadgeLayout()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
