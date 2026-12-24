using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class GangQiPolicy
{
	public const int StartA = 6;

	public static int QiYunLength(int opposingLayers)
	{
		return Math.Clamp(2 + opposingLayers, 2, 5);
	}

	public static int CapForTalent(ushort talent)
	{
		if (talent != 79)
		{
			return 2;
		}
		return 1;
	}

	public static bool CanApply(int a, int b, int cap)
	{
		if (a > 0)
		{
			return b < cap;
		}
		return false;
	}

	public static bool SameElement(int skillProperty, int attr)
	{
		if (attr != 0)
		{
			if (skillProperty != attr && (skillProperty != 2 || attr != 19) && (skillProperty != 3 || attr != 21))
			{
				if (skillProperty == 5)
				{
					return attr == 20;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static string Label(int b, int cap)
	{
		if (b > 0)
		{
			return "罡气" + b + "/" + cap;
		}
		return "";
	}

	static GangQiPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
