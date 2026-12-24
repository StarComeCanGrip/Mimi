using System;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Pet.Recovered;

internal static class GuardianSelectionParser
{
	internal static GuardianSelection? MtmgTqUonQy(ReadOnlySpan<byte> P_0)
	{
		if (!P_0.IsEmpty && P_0.Length <= 4096)
		{
			bool? flag = null;
			uint? num = null;
			uint? num2 = null;
			while (true)
			{
				if (P_0.IsEmpty)
				{
					if (flag != true || !num.HasValue || !num2.HasValue)
					{
						return null;
					}
					return new GuardianSelection(num.Value, num2.Value);
				}
				if (!LadderMatchRetryPolicy.TryReadProtoField(ref P_0, out var P_1, out var P_2, out var P_3) || P_1 >> 3 > 536870911)
				{
					break;
				}
				ulong num3 = P_1 >> 3;
				ulong num4 = num3 - 1;
				if (num4 > 2)
				{
					continue;
				}
				switch ((uint)num4)
				{
				case 2u:
					if ((P_1 & 7) != 0L || num2.HasValue || P_2 > uint.MaxValue)
					{
						return null;
					}
					num2 = (uint)P_2;
					break;
				case 0u:
					if ((P_1 & 7) != 2 || flag.HasValue)
					{
						return null;
					}
					flag = iOvgTvqhdR5(P_3);
					break;
				case 1u:
					if ((P_1 & 7) != 0L || num.HasValue || P_2 > uint.MaxValue)
					{
						return null;
					}
					num = (uint)P_2;
					break;
				}
			}
			return null;
		}
		return null;
	}

	private static bool iOvgTvqhdR5(ReadOnlySpan<byte> P_0)
	{
		ulong P_1 = 0uL;
		ulong P_2 = 0uL;
		bool flag = false;
		while (true)
		{
			if (!P_0.IsEmpty)
			{
				if (!LadderMatchRetryPolicy.TryReadProtoField(ref P_0, out P_1, out P_2, out var _) || P_1 >> 3 > 536870911)
				{
					return false;
				}
				if (P_1 >> 3 == 1)
				{
					if ((P_1 & 7) != 0 || flag || P_2 != 0)
					{
						break;
					}
					flag = true;
				}
				continue;
			}
			return flag;
		}
		return false;
	}

	static GuardianSelectionParser()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
