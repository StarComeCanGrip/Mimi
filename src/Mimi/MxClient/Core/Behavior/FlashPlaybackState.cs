using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public readonly record struct FlashPlaybackState(
    int BattleState,
    decimal BaseRate,
    decimal StageRate,
    decimal SceneFactor,
    decimal BattleFactor,
    int LadderPhase = 0)
{

	public bool NativeLadder48 => LadderPhase == 2;

	public decimal EffectiveFactor
	{
		get
		{
			if (!NativeLadder48)
			{
				if (!(BaseRate > 0m))
				{
					return 1m;
				}
				return StageRate / BaseRate;
			}
			return StageRate / 48m;
		}
	}

	public bool BattleSpeedApplied(decimal expected)
	{
		if (BattleState == 1 && Math.Abs(((LadderPhase > 0) ? 1m : BattleFactor) - expected) < 0.001m)
		{
			return Math.Abs(EffectiveFactor - expected) < 0.01m;
		}
		return false;
	}

	public static bool TryParse(string? value, out FlashPlaybackState state)
	{
		state = default(FlashPlaybackState);
		if (value == null || value.Length > 192)
		{
			return false;
		}
		string[] array = value.Split('|');
		int num = array.Length;
		int result = 0;
		bool flag = (uint)(num - 6) <= 1u;
		int num2 = ((!flag || array[0] != "1" || !int.TryParse(array[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out result)) ? 1 : 0);
		bool flag2 = (byte)num2 != 0;
		if (!flag2)
		{
			bool flag3 = ((result < -1 || result > 1) ? true : false);
			flag2 = flag3;
		}
		if (flag2)
		{
			return false;
		}
		decimal[] array2 = new decimal[4];
		int num3 = 0;
		while (true)
		{
			if (num3 >= array2.Length)
			{
				decimal num4 = array2[0];
				flag2 = ((num4 < 1m || num4 > 240m) ? true : false);
				flag = flag2;
				if (!flag)
				{
					decimal num5 = array2[1];
					bool flag4 = ((num5 < 1m || num5 > 960m) ? true : false);
					flag = flag4;
				}
				bool flag3 = flag;
				if (!flag3)
				{
					decimal num5 = array2[2];
					bool flag4 = ((num5 < 1m || num5 > 4m) ? true : false);
					flag3 = flag4;
				}
				bool flag5 = flag3;
				if (!flag5)
				{
					decimal num5 = array2[3];
					bool flag4 = ((num5 < 1m || num5 > 4m) ? true : false);
					flag5 = flag4;
				}
				if (!flag5)
				{
					int result2 = 0;
					flag5 = array.Length == 7;
					if (flag5)
					{
						flag3 = !int.TryParse(array[6], NumberStyles.None, CultureInfo.InvariantCulture, out result2);
						if (!flag3)
						{
							flag = ((result2 < 0 || result2 > 2) ? true : false);
							flag3 = flag;
						}
						int num6 = ((flag3 || (result2 != 0 && result != 1)) ? 1 : 0);
						flag5 = (byte)num6 != 0;
					}
					if (flag5)
					{
						return false;
					}
					state = new FlashPlaybackState(result, array2[0], array2[1], array2[2], array2[3], result2);
					return true;
				}
				return false;
			}
			if (!decimal.TryParse(array[num3 + 2], NumberStyles.Float, CultureInfo.InvariantCulture, out array2[num3]))
			{
				break;
			}
			num3++;
		}
		return false;
	}

	static FlashPlaybackState()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

