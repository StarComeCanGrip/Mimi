using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

using MxClient.Core.Combat.Recovered;


namespace MxClient.Core.Combat.Recovered;

internal sealed class XuanwuReversalMechanics
{
	[CompilerGenerated]
	private sealed class CallbackScope14_0
	{
		public AttackResInfo CNcuz5iWfMR;

		public CallbackScope14_0()
		{
		}

		static CallbackScope14_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel x62HFxtcY1m;

	private readonly Dictionary<SpiritState, int> zjUHFcxUVZ1;

	private readonly HashSet<SpiritState> BYWHFr4gStD;

	private uint v5qHF5395en;

	private bool U1hHFLYj3Ru;

	private bool ey9HF8YjoKD;

	public XuanwuReversalMechanics(CombatModel P_0)
	{
		x62HFxtcY1m = P_0;
		zjUHFcxUVZ1 = new Dictionary<SpiritState, int>();
		BYWHFr4gStD = new HashSet<SpiritState>();
	}

	internal void Cj3HFGcGuNg()
	{
		foreach (SpiritState key in zjUHFcxUVZ1.Keys)
		{
			key.TalentDisplayMarks.Remove("xuanwu_reversal");
		}
		zjUHFcxUVZ1.Clear();
		BYWHFr4gStD.Clear();
		v5qHF5395en = 0u;
		U1hHFLYj3Ru = false;
		ey9HF8YjoKD = false;
	}

	internal void h7bHF6RRRNU()
	{
		U1hHFLYj3Ru = x62HFxtcY1m.MySpirits.Any((SpiritState p) => p.Id == 2584) || x62HFxtcY1m.RivalSpirits.Any((SpiritState p) => p.Id == 2584);
		ey9HF8YjoKD = x62HFxtcY1m.Round == 0;
	}

	internal void hpBHFoZHZvd(FightResult P_0)
	{
		if (!U1hHFLYj3Ru)
		{
			return;
		}
		if (P_0.Round < v5qHF5395en)
		{
		}
		else
		{
			if (P_0.Round < x62HFxtcY1m.Round)
			{
				return;
			}
			if (P_0.Round != v5qHF5395en)
			{
				if (ey9HF8YjoKD && P_0.Round - v5qHF5395en > 1)
				{
					ey9HF8YjoKD = false;
					foreach (KeyValuePair<SpiritState, int> item in zjUHFcxUVZ1)
					{
						var (spiritState2, num4) = (KeyValuePair<SpiritState, int>)(item);
						PTJHFSlwjdp(spiritState2, num4);
					}
				}
				v5qHF5395en = P_0.Round;
				BYWHFr4gStD.Clear();
			}
			int num5 = 0;
			foreach (FightBlock block in P_0.Blocks)
			{
				if (!(block.Value is AttackResInfo attackResInfo))
				{
					continue;
				}
				num5++;
				bool flag = attackResInfo.SkillId != 2279;
				if (!flag)
				{
					byte skillType = attackResInfo.SkillType;
					bool flag2 = ((skillType == 1 || skillType == 5) ? true : false);
					flag = !flag2;
				}
				if (flag || attackResInfo.OffenseId == attackResInfo.DefenseId)
				{
					continue;
				}
				FightSettlementContext? bqmDTygUaOsB0QZxvpyC = P_0.wi2gqyHa9Yj;
				if (bqmDTygUaOsB0QZxvpyC != null && !bqmDTygUaOsB0QZxvpyC.xrRgUqoOviR(num5, attackResInfo.OffenseId, attackResInfo.OffenseIndex, 2279u))
				{
					continue;
				}
				List<SpiritState> list = x62HFxtcY1m.State.SideOf(attackResInfo.OffenseId);
				if (list == null)
				{
					continue;
				}
				List<SpiritState> list2 = x62HFxtcY1m.State.SideOf(attackResInfo.DefenseId);
				if (list2 == null)
				{
					continue;
				}
				SpiritState spiritState3 = BattleState.Find(list, attackResInfo.OffenseIndex);
				if (spiritState3 == null || spiritState3.Id != 2584)
				{
					continue;
				}
				SpiritState spiritState4 = BattleState.Find(list2, attackResInfo.DefenseIndex);
				if (spiritState4 != null)
				{
					if (spiritState4.Id != 0 && OhiHFMLA95L(P_0, attackResInfo) && BYWHFr4gStD.Add(spiritState3))
					{
						int num7 = Math.Min(8, zjUHFcxUVZ1.GetValueOrDefault(spiritState4) + 1);
						zjUHFcxUVZ1[spiritState4] = num7;
						PTJHFSlwjdp(spiritState4, num7);
					}
				}
				else
				{
				}
			}
		}
	}

	private bool OhiHFMLA95L(FightResult P_0, AttackResInfo P_1)
	{
		CallbackScope14_0 CS_0024_003C_003E8__locals12 = new CallbackScope14_0();
		CS_0024_003C_003E8__locals12.CNcuz5iWfMR = P_1;
		if (CS_0024_003C_003E8__locals12.CNcuz5iWfMR.AttackAffects.Any((AttackAffect f) => f.HpVar.HitTimes > 0 || (!f.IsPp && f.HpVar.HpV != 0) || f.HasAllHp))
		{
			return true;
		}
		if (CS_0024_003C_003E8__locals12.CNcuz5iWfMR.SkillType != 1)
		{
			return false;
		}
		if (CS_0024_003C_003E8__locals12.CNcuz5iWfMR.IsMiss || (CS_0024_003C_003E8__locals12.CNcuz5iWfMR.IsHurt && CS_0024_003C_003E8__locals12.CNcuz5iWfMR.OffenseId == x62HFxtcY1m.MyUin && x62HFxtcY1m.GetActionRequestTracker().HasMatchingAck(P_0.Round, CS_0024_003C_003E8__locals12.CNcuz5iWfMR.OffenseIndex, 2279u)))
		{
			return true;
		}
		if (CS_0024_003C_003E8__locals12.CNcuz5iWfMR.IsHurt)
		{
			CombatResultInfo combatResInfo = P_0.CombatResInfo;
			if (combatResInfo != null)
			{
				if (combatResInfo.Finished == 0 && CS_0024_003C_003E8__locals12.CNcuz5iWfMR.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals12.CNcuz5iWfMR.OffenseId && f.Index == CS_0024_003C_003E8__locals12.CNcuz5iWfMR.OffenseIndex && f.IsPp))
				{
					return P_0.Blocks.Count(delegate(FightBlock b)
					{
						if (b.Value is AttackResInfo { SkillType: var skillType } attackResInfo)
						{
							if (skillType >= 1 && skillType <= 4)
							{
								return attackResInfo.OffenseId == CS_0024_003C_003E8__locals12.CNcuz5iWfMR.OffenseId;
							}
						}
						return false;
					}) == 1;
				}
			}
		}
		return false;
	}

	private void PTJHFSlwjdp(SpiritState P_0, int P_1)
	{
		string text = ((ey9HF8YjoKD || P_1 == 8) ? P_1.ToString() : null);
		string text2 = ((text == null) ? "逆转" : ("逆转" + text + "层"));
		string text3 = text2 + "（断彖）\n标记穿透斗转，断彖伤害仍受斗转阻挡。换下或阵亡均保留，每只宠物最多8层。\n" + ((P_1 == 8) ? "已达8层，" : "达到8层时，") + "这只宠物对敌使用技能时，威力伤害原数作用于自身，依赖该段威力伤害的吸血失效。";
		P_0.TalentDisplayMarks["xuanwu_reversal"] = BloodlineResourceDefinition.CllHuILeIBo.eKjHuOQIt5J(text3, text2, text, MarkOrigin.Enemy);
	}

	static XuanwuReversalMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
