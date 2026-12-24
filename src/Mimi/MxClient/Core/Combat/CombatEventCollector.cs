using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class CombatEventCollector
{
	[CompilerGenerated]
	private sealed class CallbackScope2_0
	{
		public AttackResInfo OnSEEsvfVSV;

		static CallbackScope2_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public static IReadOnlyList<BattleEvent> FromStart(StartResponse start)
	{
		return new BattleEvent[1]
		{
			new BattleStartedEvent(start)
		};
	}

	public static IReadOnlyList<BattleEvent> FromReplace(ReplaceSpirit cs, uint round)
	{
		return new BattleEvent[1]
		{
			new SpiritSwitchedEvent(round, cs)
		};
	}

	public static IReadOnlyList<BattleEvent> FromRound(FightResult result)
	{
		List<BattleEvent> list = new List<BattleEvent>(8 + result.Blocks.Count * 2);
		list.Add(new RoundStartedEvent(result.Round));
		int num = 0;
		bool flag = false;
		foreach (FightBlock block in result.Blocks)
		{
			CallbackScope2_0 CS_0024_003C_003E8__locals24 = new CallbackScope2_0();
			object value = block.Value;
			CS_0024_003C_003E8__locals24.OnSEEsvfVSV = value as AttackResInfo;
			if (CS_0024_003C_003E8__locals24.OnSEEsvfVSV != null)
			{
				num++;
				int num2 = -1;
				List<StatusAppliedEvent> list2 = null;
				byte skillType = CS_0024_003C_003E8__locals24.OnSEEsvfVSV.SkillType;
				if ((skillType == 1 || skillType == 5) ? true : false)
				{
					num2 = list.Count;
					List<BattleEvent> list3 = list;
					SkillCastEvent skillCastEvent = new SkillCastEvent(result.Round, num, CS_0024_003C_003E8__locals24.OnSEEsvfVSV.OffenseId, CS_0024_003C_003E8__locals24.OnSEEsvfVSV.OffenseType, CS_0024_003C_003E8__locals24.OnSEEsvfVSV.OffenseIndex, CS_0024_003C_003E8__locals24.OnSEEsvfVSV.SkillId, CS_0024_003C_003E8__locals24.OnSEEsvfVSV.SkillType, CS_0024_003C_003E8__locals24.OnSEEsvfVSV.DefenseId, CS_0024_003C_003E8__locals24.OnSEEsvfVSV.DefenseIndex, CS_0024_003C_003E8__locals24.OnSEEsvfVSV.IsMiss, CS_0024_003C_003E8__locals24.OnSEEsvfVSV.IsShaut, CS_0024_003C_003E8__locals24.OnSEEsvfVSV.IsHurt, CS_0024_003C_003E8__locals24.OnSEEsvfVSV.Weather, CS_0024_003C_003E8__locals24.OnSEEsvfVSV.SuperformType, HitsOf(CS_0024_003C_003E8__locals24.OnSEEsvfVSV))
					{
						HasAffects = (CS_0024_003C_003E8__locals24.OnSEEsvfVSV.AttackAffects.Count > 0)
					};
					skillCastEvent.VHqgYeEWqcc(CS_0024_003C_003E8__locals24.OnSEEsvfVSV.SkillType == 5 && CS_0024_003C_003E8__locals24.OnSEEsvfVSV.AttackAffects.Any(delegate(AttackAffect af)
					{
						if (af.Id == CS_0024_003C_003E8__locals24.OnSEEsvfVSV.OffenseId)
						{
							byte index = af.Index;
							if (index >= 1 && index <= 6 && !af.IsPp)
							{
								HpVar hpVar = af.HpVar;
								if ((object)hpVar != null && hpVar.HitTimes > 0)
								{
									return hpVar.HpV > 0;
								}
								return false;
							}
						}
						return false;
					}));
					skillCastEvent.CasterLock = CS_0024_003C_003E8__locals24.OnSEEsvfVSV.MyIntensify;
					skillCastEvent.TargetLock = CS_0024_003C_003E8__locals24.OnSEEsvfVSV.prJgId3AQo6();
					skillCastEvent.HolyFieldLock = CombatModel.YWsgv6ovj3f(CS_0024_003C_003E8__locals24.OnSEEsvfVSV);
					list3.Add(skillCastEvent);
				}
				foreach (AttackAffect attackAffect in CS_0024_003C_003E8__locals24.OnSEEsvfVSV.AttackAffects)
				{
					if (attackAffect.HpVar.HitTimes > 0)
					{
						list.Add(new DamageEvent(result.Round, attackAffect.Id, attackAffect.Index, attackAffect.HpVar.HpLeft, attackAffect.HpVar.HpV, attackAffect.HpVar.HitTimes, attackAffect.HasAllHp, attackAffect.AllSpiritsHp.ToArray()));
					}
					if (attackAffect.IsPp)
					{
						list.Add(new PpChangedEvent(result.Round, attackAffect.Id, attackAffect.Index, (byte[])attackAffect.PpVar.Clone()));
					}
					foreach (BuffInfo buffVar in attackAffect.BuffVars)
					{
						StatusAppliedEvent item = new StatusAppliedEvent(result.Round, attackAffect.Id, attackAffect.Index, buffVar.Id, buffVar.BuffType, buffVar.Cause, buffVar.BuffType == 2, FromRoundBlock: false);
						list.Add(item);
						if (num2 >= 0 && buffVar.BuffType == 1)
						{
							List<StatusAppliedEvent> list4 = list2;
							if (list4 == null)
							{
								list4 = (list2 = new List<StatusAppliedEvent>());
							}
							list4.Add(item);
						}
					}
				}
				if (list2 != null && list[num2] is SkillCastEvent skillCastEvent2)
				{
					list[num2] = skillCastEvent2 with
					{
						AppliedStatuses = list2
					};
				}
			}
			else if (!(value is BuffAffect buffAffect))
			{
				if (value is CombatResultInfo result2)
				{
					flag = true;
					list.Add(new RoundEndedEvent(result.Round, result2));
				}
			}
			else
			{
				list.Add(new StatusAppliedEvent(result.Round, buffAffect.Id, buffAffect.Index, buffAffect.BuffId, 1, 0, buffAffect.IsRemove != 0, FromRoundBlock: true));
				BuffAffect other = buffAffect.Other;
				if (other != null)
				{
					list.Add(new StatusAppliedEvent(result.Round, other.Id, other.Index, other.BuffId, 1, 0, other.IsRemove != 0, FromRoundBlock: false));
				}
			}
		}
		if (!flag)
		{
			CombatResultInfo combatResInfo = result.CombatResInfo;
			if (combatResInfo != null && combatResInfo.Finished != 0)
			{
				list.Add(new RoundEndedEvent(result.Round, combatResInfo));
			}
		}
		return list;
	}

	public static byte HitsOf(AttackResInfo atk)
	{
		byte b = 0;
		foreach (AttackAffect attackAffect in atk.AttackAffects)
		{
			if (attackAffect.Id == atk.DefenseId && attackAffect.Index == atk.DefenseIndex && attackAffect.HpVar.HitTimes > 0)
			{
				return attackAffect.HpVar.HitTimes;
			}
			if (attackAffect.Id != atk.OffenseId && attackAffect.HpVar.HitTimes > b)
			{
				b = attackAffect.HpVar.HitTimes;
			}
		}
		return b;
	}

	static CombatEventCollector()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
