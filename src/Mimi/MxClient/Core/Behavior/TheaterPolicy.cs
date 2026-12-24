using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class TheaterPolicy
{
	public const long OfficialScene = 10682369L;

	public static long Resolve(int mode, double theaterScene, long officialScene = 10682369L)
	{
		if (mode != 1)
		{
			if (mode != 2)
			{
				if (officialScene <= 0)
				{
					return 10682369L;
				}
				return officialScene;
			}
			long num2 = (long)Math.Round(theaterScene);
			if (num2 <= 0 || num2 > int.MaxValue)
			{
				return 0L;
			}
			return num2;
		}
		return 0L;
	}

	public static string Name(int mode)
	{
		string result;
		switch (mode)
		{
		case 1:
			result = "就地";
			break;
		default:
			result = "默认";
			break;
		case 2:
			result = "自选";
			break;
		case 0:
			result = "默认";
			break;
		}
		return result;
	}

	public static int QualityIndex(int defaultQuality)
	{
		int result;
		switch (defaultQuality)
		{
		case 4:
			result = 2;
			break;
		case 0:
			result = 0;
			break;
		case 3:
			result = 2;
			break;
		case 2:
			result = 1;
			break;
		default:
			result = 1;
			break;
		}
		return result;
	}

	public static int QualityValue(int comboIndex)
	{
		int result;
		switch (comboIndex)
		{
		case 1:
			result = 2;
			break;
		default:
			result = 2;
			break;
		case 2:
			result = 3;
			break;
		case 0:
			result = 0;
			break;
		}
		return result;
	}

	public static int FlashQuality(int defaultQuality)
	{
		return QualityIndex(defaultQuality);
	}

	public static string FlashQuality2(int index)
	{
		string result;
		if (index == 0)
		{
			result = "low";
		}
		else if (index == 1)
		{
			result = "medium";
		}
		else
		{
			result = "high";
		}
		return result;
	}

	public static string BattleQuality2(string normal, bool inBattle, bool lowerInBattle)
	{
		if (!(inBattle && lowerInBattle) || !(normal == "high"))
		{
			return normal;
		}
		return "medium";
	}

	public static int FlashQualityLegacy(int index)
	{
		return (index > 0) ? 1 : 0;
	}

	public static string QualityName(int flashQuality)
	{
		switch (flashQuality)
		{
		case 0:
			return "Low";
		case 3:
			return "Best";
		case 2:
			return "High";
		case 1:
			return "Medium";
		default:
			return "Medium";
		}
	}

	public static int FlashScaleMode(int scale)
	{
		return (scale != 0) ? 1 : 0;
	}

	static TheaterPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
