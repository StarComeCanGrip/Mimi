using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class BudPolicy
{
	public const int MaxNourish = 3;

	public const int StarSkill = 3490;

	public const int SproutSkill = 3491;

	public static BudState Nourish(BudState s)
	{
		s.Present = true;
		if (s.Harvested)
		{
			return s;
		}
		s.Nourish = Math.Min(3, s.Nourish + 1);
		return s;
	}

	public static BudState Harvest(BudState s)
	{
		if (s.Nourish >= 3)
		{
			s.Present = true;
			s.Harvested = true;
		}
		return s;
	}

	public static string Label(BudState s)
	{
		if (!s.Harvested)
		{
			if (!s.Present && s.Nourish <= 0)
			{
				return "";
			}
			return "花蕾" + s.Nourish + "/" + 3;
		}
		return "花蕾已采";
	}

	static BudPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
