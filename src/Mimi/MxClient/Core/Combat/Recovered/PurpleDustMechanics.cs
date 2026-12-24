using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal sealed class PurpleDustMechanics
{
	private sealed class PurpleDustTargetState
	{
		internal SpiritState? Iejuc9o4X7t;

		internal int? uAEucksEslU;

		internal uint? vqKucpv37Qy;

		internal void lGduc231Y2M(int? P_0)
		{
			uAEucksEslU = P_0;
			if (Iejuc9o4X7t != null)
			{
				if (P_0.HasValue && P_0.GetValueOrDefault() > 0)
				{
					string text = $"幽鳞紫尘 {P_0}/{3}";
					Iejuc9o4X7t.TalentDisplayMarks["purple_dust"] = new TalentDisplayMark("purple_dust", text + "\n同一目标第3次命中触发斩杀并清空标记，施术者全技能回复1 PP。\n受术宠物换下时清除。", P_0.ToString(), HoverOnly: false, text)
					{
						Origin = MarkOrigin.Enemy
					};
				}
				else
				{
					Iejuc9o4X7t.TalentDisplayMarks.Remove("purple_dust");
				}
			}
		}

		static PurpleDustTargetState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope10_0
	{
		public AttackResInfo CYKucfII4Ll;

		static CallbackScope10_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly PurpleDustTargetState UpPHPQbeETS;

	private readonly PurpleDustTargetState aDjHPNVGqUX;

	private uint UDdHP2ZnIJa;

	internal void uuvHPCZDlcA(SpiritState? P_0, SpiritState? P_1)
	{
		UDdHP2ZnIJa = 0u;
		Es6HPXRrcYh(P_0: true, P_0, P_2: true);
		Es6HPXRrcYh(P_0: false, P_1, P_2: true);
		UpPHPQbeETS.vqKucpv37Qy = (aDjHPNVGqUX.vqKucpv37Qy = null);
	}

	internal void voMHPh4OEoL(uint P_0)
	{
		if (P_0 > UDdHP2ZnIJa)
		{
			if (P_0 - UDdHP2ZnIJa > 1)
			{
				UpPHPQbeETS.lGduc231Y2M(null);
				aDjHPNVGqUX.lGduc231Y2M(null);
			}
			UDdHP2ZnIJa = P_0;
		}
	}

	internal void Es6HPXRrcYh(bool P_0, SpiritState? P_1, bool P_2)
	{
		PurpleDustTargetState purpleDustTargetState = ((!P_0) ? aDjHPNVGqUX : UpPHPQbeETS);
		PurpleDustTargetState purpleDustTargetState2 = purpleDustTargetState;
		if (purpleDustTargetState2.Iejuc9o4X7t != P_1)
		{
			int? num = ((P_2 || purpleDustTargetState2.uAEucksEslU.HasValue) ? new int?(0) : ((int?)null));
			int? p_ = num;
			purpleDustTargetState2.Iejuc9o4X7t?.TalentDisplayMarks.Remove("purple_dust");
			purpleDustTargetState2.Iejuc9o4X7t = P_1;
			purpleDustTargetState2.lGduc231Y2M(p_);
		}
	}

	internal void O0hHPRY9BZ0(uint P_0, bool P_1, SpiritState? defender, AttackResInfo P_3)
	{
		CallbackScope10_0 CS_0024_003C_003E8__locals5 = new CallbackScope10_0();
		CS_0024_003C_003E8__locals5.CYKucfII4Ll = P_3;
		PurpleDustTargetState purpleDustTargetState = (P_1 ? aDjHPNVGqUX : UpPHPQbeETS);
		if (P_0 != UDdHP2ZnIJa || purpleDustTargetState.vqKucpv37Qy == P_0)
		{
			return;
		}
		int? uAEucksEslU = purpleDustTargetState.uAEucksEslU;
		if (uAEucksEslU.HasValue)
		{
			int valueOrDefault = uAEucksEslU.GetValueOrDefault();
			if (defender != null && defender.Id != 0 && purpleDustTargetState.Iejuc9o4X7t == defender && !CS_0024_003C_003E8__locals5.CYKucfII4Ll.IsMiss && CS_0024_003C_003E8__locals5.CYKucfII4Ll.AttackAffects.Any((AttackAffect affect) => affect.Id == CS_0024_003C_003E8__locals5.CYKucfII4Ll.DefenseId && affect.Index == CS_0024_003C_003E8__locals5.CYKucfII4Ll.DefenseIndex && (affect.HpVar.HitTimes > 0 || (!affect.IsPp && affect.HpVar.HpV < 0) || affect.BuffVars.Any((BuffInfo buff) => (object)buff != null && buff.Id == 5 && buff.BuffType == 1))))
			{
				purpleDustTargetState.vqKucpv37Qy = P_0;
				purpleDustTargetState.lGduc231Y2M((valueOrDefault + 1) % 3);
			}
		}
	}

	public PurpleDustMechanics()
	{
		UpPHPQbeETS = new PurpleDustTargetState();
		aDjHPNVGqUX = new PurpleDustTargetState();
	}

	static PurpleDustMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
