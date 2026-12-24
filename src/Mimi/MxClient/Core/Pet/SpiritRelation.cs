using Mimi.Deobfuscation;


namespace MxClient.Core.Pet;

public static class SpiritRelation
{
	public const int None = 0;

	public const int Friendly = 5;

	private static readonly string[] Odpyfnnatgb;

	public static string NameOf(int type)
	{
		if (type < 0 || type >= Odpyfnnatgb.Length)
		{
			return "未知(" + type + ")";
		}
		return Odpyfnnatgb[type];
	}

	public static int FromUiIndex(int index)
	{
		if (index >= 0)
		{
			return index + 1;
		}
		return 1;
	}

	public static string UiName(int index)
	{
		return NameOf(FromUiIndex(index));
	}

	static SpiritRelation()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Odpyfnnatgb = new string[6] { "无", "亲密", "不弃", "形影", "灵犀", "友好" };
	}
}
