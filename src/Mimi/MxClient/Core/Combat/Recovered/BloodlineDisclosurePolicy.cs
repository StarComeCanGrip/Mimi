using System.Collections.Generic;
using System.Linq;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal static class BloodlineDisclosurePolicy
{
	internal static SharedNumericEnum BS2HILN0lNG(bool P_0, ushort P_1, ushort P_2, bool P_3)
	{
		if (P_1 != 200)
		{
			if (TalentPolicy.Ch5HOYAwHnn(P_1))
			{
				if (P_2 <= 0)
				{
					return (SharedNumericEnum)3;
				}
				return (SharedNumericEnum)0;
			}
			if (!P_3)
			{
				if (!P_0)
				{
					return (SharedNumericEnum)1;
				}
				return (SharedNumericEnum)2;
			}
			return (SharedNumericEnum)4;
		}
		return (SharedNumericEnum)2;
	}

	internal static ushort tAXHI8S4i4v(SharedNumericEnum P_0, ushort P_1, IReadOnlyList<ushort> P_2)
	{
		ushort result;
		switch (P_0)
		{
		default:
			result = 0;
			break;
		case (SharedNumericEnum)1:
			if (P_2.Count > 0)
			{
				result = P_2[0];
				break;
			}
			goto default;
		case (SharedNumericEnum)0:
		case (SharedNumericEnum)3:
			result = P_1;
			break;
		}
		return result;
	}

	internal static bool bLrHIOHg69R(SharedNumericEnum P_0)
	{
		return P_0 == (SharedNumericEnum)3;
	}

	internal static bool WGeHIDUBy3d(SharedNumericEnum P_0, ushort P_1, IReadOnlyList<ushort> P_2, ushort P_3)
	{
		if (P_0 != 0 || P_1 != P_3)
		{
			if (P_0 == (SharedNumericEnum)1)
			{
				return P_2.Contains(P_3);
			}
			return false;
		}
		return true;
	}

	internal static string f06HIJ7D4x1(SharedNumericEnum P_0)
	{
		return P_0 switch
		{
			(SharedNumericEnum)2 => "本局未携带血脉。", 
			(SharedNumericEnum)1 => "对方血脉未公开。物种记录仅供参考。", 
			(SharedNumericEnum)3 => "本局已携带血脉，尚未觉醒。", 
			(SharedNumericEnum)4 => "", 
			_ => "本局已觉醒并携带。", 
		};
	}

	static BloodlineDisclosurePolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
