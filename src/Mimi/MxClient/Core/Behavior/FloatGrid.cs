using System.Drawing;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class FloatGrid
{
	public const int Columns = 2;

	public const int Rows = 3;

	public const int CardW = 184;

	public const int CardH = 152;

	public const int GapX = 4;

	public const int GapY = 4;

	public const int MarginX = 4;

	public const int HeaderH = 22;

	public const int BottomPad = 4;

	public const int Cards = 6;

	public static Size WindowSize => new Size(380, 490);

	public static Rectangle Header => new Rectangle(0, 0, WindowSize.Width, 22);

	public static Rectangle Cell(int index)
	{
		if (index < 0)
		{
			index = 0;
		}
		if (index >= 6)
		{
			index = 5;
		}
		int num2 = index % 2;
		int num3 = index / 2;
		return new Rectangle(4 + num2 * 188, 22 + num3 * 156, 184, 152);
	}

	static FloatGrid()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
