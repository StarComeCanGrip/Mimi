using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;


namespace MxClient.Core.Combat.Recovered;

internal static class SkillHitCountPolicy
{
	[CompilerGenerated]
	private sealed class CallbackScope2_0
	{
		public uint Mw1ETrYpSPB;

		public int UMLET5sUmJ2;

		public int K45ETLXtIaq;

		public CallbackScope2_0()
		{
		}

		static CallbackScope2_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public static bool edZHbcmeEGf(int P_0, ushort P_1)
	{
		if (P_0 == 3285)
		{
			return P_1 == 3615;
		}
		return false;
	}

	public static int lD4HbrBercn(int P_0, ushort P_1, int P_2)
	{
		if (P_2 != 0)
		{
			if (!edZHbcmeEGf(P_0, P_1))
			{
				if (P_2 >= 0)
				{
					return P_2;
				}
				return 10;
			}
			return 3;
		}
		return 1;
	}

	public static int? UKXHb5lM8hd(FightResult? P_0, uint P_1, int P_2, int P_3)
	{
		CallbackScope2_0 CS_0024_003C_003E8__locals8 = new CallbackScope2_0();
		CS_0024_003C_003E8__locals8.Mw1ETrYpSPB = P_1;
		CS_0024_003C_003E8__locals8.UMLET5sUmJ2 = P_2;
		CS_0024_003C_003E8__locals8.K45ETLXtIaq = P_3;
		if (P_0 != null && CS_0024_003C_003E8__locals8.K45ETLXtIaq >= 0)
		{
			AttackAffect? attackAffect = P_0.Blocks.Select((FightBlock block) => block.Value).OfType<AttackResInfo>().SelectMany((AttackResInfo attack) => attack.AttackAffects)
				.LastOrDefault(delegate(AttackAffect affect)
				{
					return affect.IsPp && affect.Id == CS_0024_003C_003E8__locals8.Mw1ETrYpSPB && affect.Index == CS_0024_003C_003E8__locals8.UMLET5sUmJ2 && CS_0024_003C_003E8__locals8.K45ETLXtIaq < affect.PpVar.Length;
				});
			byte? b = ((attackAffect != null) ? new byte?(attackAffect.PpVar[CS_0024_003C_003E8__locals8.K45ETLXtIaq]) : ((byte?)null));
			return b;
		}
		return null;
	}

	static SkillHitCountPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
