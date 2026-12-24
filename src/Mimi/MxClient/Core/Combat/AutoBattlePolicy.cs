using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class AutoBattlePolicy
{
	[CompilerGenerated]
	private sealed class CallbackScope16_0
	{
		public SpiritState XQBEbElhnVW;

		static CallbackScope16_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public CombatCatalog? Catalog { get; init; }

	public int HpPotionPercent { get; init; }

	public uint HpPotionItemId { get; init; }

	public uint EscapeAfterRound { get; init; }

	public CombatAction? Decide(CombatModel model)
	{
		CallbackScope16_0 CS_0024_003C_003E8__locals15 = new CallbackScope16_0();
		CombatBar bar = model.Bar;
		CS_0024_003C_003E8__locals15.XQBEbElhnVW = model.MyActive;
		if (CS_0024_003C_003E8__locals15.XQBEbElhnVW != null)
		{
			if (!CS_0024_003C_003E8__locals15.XQBEbElhnVW.Died)
			{
				if (EscapeAfterRound == 0 || model.Round < EscapeAfterRound || !bar.CanEscape)
				{
					if (bar.CanUseItem && HpPotionPercent > 0 && HpPotionItemId != 0 && CS_0024_003C_003E8__locals15.XQBEbElhnVW.HpPercent <= HpPotionPercent)
					{
						return new CombatAction(3, (byte)CS_0024_003C_003E8__locals15.XQBEbElhnVW.Index, HpPotionItemId, $"hp {CS_0024_003C_003E8__locals15.XQBEbElhnVW.Hp}% <= {HpPotionPercent}%");
					}
					if (bar.CanAttack)
					{
						(ushort, string)? tuple = I01gDdZ88kO(CS_0024_003C_003E8__locals15.XQBEbElhnVW);
						if (tuple.HasValue)
						{
							return new CombatAction(1, (byte)CS_0024_003C_003E8__locals15.XQBEbElhnVW.Index, tuple.Value.Item1, tuple.Value.Item2);
						}
					}
					SpiritState spiritState = model.AliveMine.FirstOrDefault((SpiritState s) => s.Index != CS_0024_003C_003E8__locals15.XQBEbElhnVW.Index);
					if (spiritState != null && bar.CanChangeSpirit)
					{
						return nRBgDDUbVTx(CS_0024_003C_003E8__locals15.XQBEbElhnVW, spiritState, $"no usable action, switch to {spiritState.Index}");
					}
					if (!bar.CanEscape)
					{
						return null;
					}
					return bbOgDJ5Axjx(CS_0024_003C_003E8__locals15.XQBEbElhnVW.Index, "no usable action, escape");
				}
				return bbOgDJ5Axjx(CS_0024_003C_003E8__locals15.XQBEbElhnVW.Index, $"round {model.Round} >= {EscapeAfterRound}");
			}
			SpiritState spiritState2 = model.AliveMine.FirstOrDefault();
			if (spiritState2 != null && bar.CanChangeSpirit)
			{
				return nRBgDDUbVTx(CS_0024_003C_003E8__locals15.XQBEbElhnVW, spiritState2, $"active {CS_0024_003C_003E8__locals15.XQBEbElhnVW.Index} dead, switch to {spiritState2.Index} ({spiritState2.Hp}/{spiritState2.MaxHp})");
			}
			if (bar.CanEscape)
			{
				return bbOgDJ5Axjx(CS_0024_003C_003E8__locals15.XQBEbElhnVW.Index, "all spirits dead");
			}
			return null;
		}
		if (!bar.CanEscape)
		{
			return null;
		}
		return bbOgDJ5Axjx(1, "no active spirit");
	}

	private static CombatAction nRBgDDUbVTx(SpiritState P_0, SpiritState P_1, string P_2)
	{
		return new CombatAction(2, (byte)P_0.Index, (uint)P_1.Index, P_2);
	}

	private static CombatAction bbOgDJ5Axjx(int P_0, string P_1)
	{
		return new CombatAction(4, (byte)P_0, 0u, P_1);
	}

	private (ushort, string)? I01gDdZ88kO(SpiritState P_0)
	{
		(ushort, int, string)? tuple = null;
		int num = 0;
		do
		{
			ushort num2 = P_0.SkillIds[num];
			if (num2 != 0 && P_0.Pps[num] != 0)
			{
				CombatSkill combatSkill = Catalog?.Skill(num2);
				int num3 = combatSkill?.PowerValue ?? 0;
				int num4 = combatSkill?.Speed ?? 0;
				int num5 = num3 * 100 + num4;
				if (!tuple.HasValue || num5 > tuple.Value.Item2)
				{
					object obj = ((combatSkill != null) ? $"slot {num} {combatSkill.Name} power={num3} speed={num4} pp={P_0.Pps[num]}" : $"slot {num} id={num2} (no catalog)");
					string item = (string)obj;
					tuple = (num2, num5, item);
				}
			}
			num++;
		}
		while (num < 4);
		if (tuple.HasValue)
		{
			return (tuple.Value.Item1, tuple.Value.Item3);
		}
		return null;
	}

	public AutoBattlePolicy()
	{
		this.HpPotionPercent = 25;
		this.HpPotionItemId = 16842754u;
	}

	static AutoBattlePolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
