using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public static class TalentPolicy
{
	[CompilerGenerated]
	private sealed class CallbackScope5_0
	{
		public Func<ushort, string?> l4NuBcfvtiB;

		public CallbackScope5_0()
		{
		}

		static CallbackScope5_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal static bool Ch5HOYAwHnn(ushort P_0)
	{
		bool flag;
		if (P_0 != 0 && P_0 != 200)
		{
			flag = false;
		}
		else
		{
			flag = true;
		}
		return !flag;
	}

	public static ushort Resolve(ushort fromFrame, ushort fromSpecies)
	{
		ushort num2 = ((fromFrame == 0) ? fromSpecies : fromFrame);
		if (!Ch5HOYAwHnn(num2))
		{
			return 0;
		}
		return num2;
	}

	public static ushort[] ResolveCandidates(ushort fromFrame, IReadOnlyList<ushort>? fromSpecies)
	{
		if (fromFrame == 200)
		{
			return Array.Empty<ushort>();
		}
		if (Ch5HOYAwHnn(fromFrame))
		{
			return new ushort[1] { fromFrame };
		}
		if (fromSpecies != null)
		{
			if (fromSpecies.Count != 0)
			{
				return fromSpecies.Where(Ch5HOYAwHnn).ToArray();
			}
		}
		else
		{
		}
		return Array.Empty<ushort>();
	}

	public static ushort[] ResolveForSide(ushort fromFrame, IReadOnlyList<ushort>? fromSpecies, bool ownSide)
	{
		return ResolveCandidates(fromFrame, fromSpecies);
	}

	public static string MultiTip(IReadOnlyList<ushort> ids, Func<ushort, string?> nameOf, bool fromFrame)
	{
		CallbackScope5_0 CS_0024_003C_003E8__locals3 = new CallbackScope5_0();
		CS_0024_003C_003E8__locals3.l4NuBcfvtiB = nameOf;
		if (ids.Count == 0)
		{
			return "";
		}
		if (ids.Count == 1)
		{
			return Tip(ids[0], CS_0024_003C_003E8__locals3.l4NuBcfvtiB(ids[0]), fromFrame);
		}
		IEnumerable<string> values = ids.Select(delegate(ushort id)
		{
			string text = CS_0024_003C_003E8__locals3.l4NuBcfvtiB(id);
			return (!string.IsNullOrWhiteSpace(text)) ? text : ("#" + id);
		});
		return "血脉：" + string.Join(" / ", values) + (fromFrame ? "" : "（可选其一，按物种记录）");
	}

	public static string Tip(ushort talentId, string? name, bool fromFrame)
	{
		if (talentId == 0)
		{
			return "";
		}
		string text = (string.IsNullOrWhiteSpace(name) ? ("#" + talentId) : name);
		return "血脉：" + text + (fromFrame ? "" : "（按物种记录）");
	}

	public static string FallbackChar(string? name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			return name.Substring(0, 1);
		}
		return "血";
	}

	static TalentPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
