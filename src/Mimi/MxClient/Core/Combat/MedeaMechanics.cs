using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class MedeaMechanics
{
	[CompilerGenerated]
	private sealed class CallbackScope7_0
	{
		public int S6KETb4XyEo;

		static CallbackScope7_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope7_1
	{
		public (int, int, int, int?) LfgETghr9Qb;

		static CallbackScope7_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope9_0
	{
		public AttackResInfo bkBETEVDt1R;

		public SpiritState Y4bETu19nth;

		public CombatCatalog LnsETKxw8fK;

		static CallbackScope9_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope9_1
	{
		public AttackAffect Oy9ETGCSdP7;

		static CallbackScope9_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const ushort DrainSkill = 2648;

	public static bool IsMedea(uint species)
	{
		if (species != 2928 && species - 12582 > 1)
		{
			return false;
		}
		return true;
	}

	private static bool lSVHboKPUeT(uint P_0)
	{
		if (!PpImmunity.Contains(P_0))
		{
			return NonDeletableStore.Contains((int)P_0);
		}
		return true;
	}

	private static bool zn6HbMt3jgE(int P_0, int P_1)
	{
		if (P_0 > 0 && P_1 > 0)
		{
			return P_0 >= P_1 / 2;
		}
		return false;
	}

	public static bool Backlash(SpiritState caster, int totalDeaths)
	{
		if (caster.MedeaMarks >= 1)
		{
			if (caster.MedeaMarks < 6)
			{
				return caster.MedeaMarks >= totalDeaths;
			}
			return true;
		}
		return false;
	}

	public static (int Remain, int Max) DrainablePp(SpiritState spirit, CombatCatalog? catalog)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < spirit.SkillIds.Length && i < spirit.Pps.Length; i++)
		{
			CombatSkill combatSkill = catalog?.Skill(spirit.SkillIds[i]);
			if (combatSkill != null && combatSkill.PpMax > 0 && !lSVHboKPUeT(combatSkill.Id))
			{
				num += Math.Min(spirit.Pps[i], combatSkill.PpMax);
				num2 += combatSkill.PpMax;
			}
		}
		return (Remain: num, Max: num2);
	}

	public static int? CorpseDrainPercent(SpiritState spirit, CombatCatalog? catalog)
	{
		if (!spirit.Died)
		{
			return null;
		}
		for (int i = 0; i < spirit.SkillIds.Length; i++)
		{
			ushort num = spirit.SkillIds[i];
			if (num == 0)
			{
				return null;
			}
			if (lSVHboKPUeT(num))
			{
				continue;
			}
			if (spirit.KnownPpAt(i).HasValue)
			{
				CombatSkill combatSkill = catalog?.Skill(num);
				if (combatSkill != null && combatSkill.PpMax > 0)
				{
					continue;
				}
			}
			return null;
		}
		var (num2, num3) = DrainablePp(spirit, catalog);
		return (num3 > 0) ? (100 * num2 / num3) : 0;
	}

	public static int PickConversionCorpse(BattleState state, CombatCatalog? catalog, bool mine = true)
	{
		CallbackScope7_0 CS_0024_003C_003E8__locals7 = new CallbackScope7_0();
		List<SpiritState> list = state.SpiritsOf(mine);
		CS_0024_003C_003E8__locals7.S6KETb4XyEo = state.MySpirits.Count((SpiritState s) => s.Died) + state.RivalSpirits.Count((SpiritState s) => s.Died);
		if (!list.Any((SpiritState s) => IsMedea(s.Id) && !s.Died && !Backlash(s, CS_0024_003C_003E8__locals7.S6KETb4XyEo) && s.KnownPpAt(Array.IndexOf(s.SkillIds, (ushort)2648)) > 0))
		{
			return -1;
		}
		List<(int, int, int, int?)> list2 = new List<(int, int, int, int?)>();
		for (int num = 0; num < list.Count; num++)
		{
			SpiritState spiritState = list[num];
			if (!spiritState.Died || spiritState.Index == state.ActiveIndexOf(mine))
			{
				continue;
			}
			int num2 = 0;
			int num3 = 0;
			int? num4 = 0;
			for (int num5 = 0; num5 < spiritState.SkillIds.Length; num5++)
			{
				ushort num6 = spiritState.SkillIds[num5];
				if (num6 != 0 && lSVHboKPUeT(num6))
				{
					continue;
				}
				byte? b = spiritState.KnownPpAt(num5);
				if (num6 != 0)
				{
					CombatSkill combatSkill = catalog?.Skill(num6);
					if (combatSkill != null && combatSkill.PpMax > 0)
					{
						num2 += Math.Min(b.GetValueOrDefault(), combatSkill.PpMax);
						num3 += Math.Min(b ?? byte.MaxValue, combatSkill.PpMax);
						int? num7 = num4 + combatSkill.PpMax;
						num4 = num7;
						continue;
					}
				}
				num3 += b ?? byte.MaxValue;
				num4 = null;
			}
			if (num3 > 0)
			{
				list2.Add((num, num2, num3, num4));
			}
		}
		using (List<(int, int, int, int?)>.Enumerator enumerator = list2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				CallbackScope7_1 CS_0024_003C_003E8__locals9 = new CallbackScope7_1();
				CS_0024_003C_003E8__locals9.LfgETghr9Qb = enumerator.Current;
				int? item = CS_0024_003C_003E8__locals9.LfgETghr9Qb.Item4;
				if (item.HasValue)
				{
					int valueOrDefault = item.GetValueOrDefault();
					if (zn6HbMt3jgE(CS_0024_003C_003E8__locals9.LfgETghr9Qb.Item2, valueOrDefault) && list2.All<(int, int, int, int?)>(((int Index, int Minimum, int Maximum, int? Capacity) other) => other.Index == CS_0024_003C_003E8__locals9.LfgETghr9Qb.Item1 || CS_0024_003C_003E8__locals9.LfgETghr9Qb.Item2 > other.Maximum))
					{
						return CS_0024_003C_003E8__locals9.LfgETghr9Qb.Item1;
					}
				}
			}
		}
		return -1;
	}

	public static void ObserveDrain(SpiritState? caster, List<SpiritState>? side, AttackResInfo attack)
	{
		int num = ConfirmedDrainGain(caster, side, attack);
		if (caster != null)
		{
			caster.MedeaMarks += num;
		}
	}

	public static int ConfirmedDrainGain(SpiritState? caster, List<SpiritState>? side, AttackResInfo attack, CombatCatalog? catalog = null)
	{
		CallbackScope9_0 CS_0024_003C_003E8__locals24 = new CallbackScope9_0();
		CS_0024_003C_003E8__locals24.bkBETEVDt1R = attack;
		CS_0024_003C_003E8__locals24.Y4bETu19nth = caster;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		SpiritState spiritState = null;
		bool flag = false;
		AttackAffect attackAffect = null;
		while (true)
		{
			CS_0024_003C_003E8__locals24.LnsETKxw8fK = catalog;
			while (true)
			{
				if (CS_0024_003C_003E8__locals24.Y4bETu19nth != null)
				{
					if (side == null)
					{
						goto IL_0117;
					}
					goto IL_00ab;
				}
				int num4 = 26;
				goto IL_031d;
				IL_04ab:
				if (spiritState.SkillIds.Any(delegate(ushort id)
				{
					if (id != 0)
					{
						if (!lSVHboKPUeT(id))
						{
							CombatSkill combatSkill = CS_0024_003C_003E8__locals24.LnsETKxw8fK.Skill(id);
							return combatSkill == null || combatSkill.PpMax <= 0;
						}
						return false;
					}
					return true;
				}))
				{
					goto IL_0082;
				}
				(num2, num3) = DrainablePp(spiritState, CS_0024_003C_003E8__locals24.LnsETKxw8fK);
				if (num2 <= 0)
				{
					return 0;
				}
				goto IL_008b;
				IL_041f:
				num++;
				goto IL_046f;
				IL_031d:
				int num5 = num4;
				while (true)
				{
					switch (num5)
					{
					case 8:
						break;
					case 14:
						goto IL_0082;
					case 1:
						goto IL_008b;
					case 9:
						goto IL_00ab;
					case 12:
						goto IL_00cf;
					case 17:
						goto IL_00f5;
					case 26:
						goto IL_0117;
					case 6:
						goto IL_0120;
					default:
						goto IL_0126;
					case 15:
						goto IL_02c3;
					case 5:
						goto IL_0313;
					case 16:
						return 0;
					case 1006:
						continue;
					case 11:
						goto IL_041f;
					case 18:
						goto IL_0439;
					case 10:
						goto IL_045b;
					case 7:
						goto IL_046f;
					case 0:
						goto IL_0478;
					case 13:
						goto IL_048e;
					case 4:
						goto IL_04ab;
					case 3:
						goto end_IL_0051;
					}
					break;
				}
				continue;
				IL_0426:
				if (zn6HbMt3jgE(num2, num3))
				{
					goto IL_041f;
				}
				goto IL_046f;
				IL_00ab:
				if (!IsMedea(CS_0024_003C_003E8__locals24.Y4bETu19nth.Id))
				{
					goto IL_0117;
				}
				goto IL_00cf;
				IL_00cf:
				if (CS_0024_003C_003E8__locals24.bkBETEVDt1R.SkillId != 2648)
				{
					goto IL_0117;
				}
				goto IL_00f5;
				IL_00f5:
				if (CS_0024_003C_003E8__locals24.bkBETEVDt1R.SkillType == 1)
				{
					spiritState = null;
					goto IL_0120;
				}
				goto IL_0117;
				IL_046f:
				return num;
				IL_0120:
				flag = false;
				goto IL_0126;
				IL_0126:
				using (List<AttackAffect>.Enumerator enumerator = CS_0024_003C_003E8__locals24.bkBETEVDt1R.AttackAffects.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						CallbackScope9_1 CS_0024_003C_003E8__locals25 = new CallbackScope9_1();
						CS_0024_003C_003E8__locals25.Oy9ETGCSdP7 = enumerator.Current;
						if (CS_0024_003C_003E8__locals25.Oy9ETGCSdP7.Id == CS_0024_003C_003E8__locals24.bkBETEVDt1R.OffenseId && CS_0024_003C_003E8__locals25.Oy9ETGCSdP7.Index != CS_0024_003C_003E8__locals24.Y4bETu19nth.Index && CS_0024_003C_003E8__locals25.Oy9ETGCSdP7.IsPp)
						{
							SpiritState spiritState2 = BattleState.Find(side, CS_0024_003C_003E8__locals25.Oy9ETGCSdP7.Index);
							if (spiritState2 != null && spiritState2.Died && spiritState2.SkillIds.Any((ushort id) => id != 0 && !lSVHboKPUeT(id)) && !spiritState2.SkillIds.Select((ushort id, int slot) => (id: id, slot: slot)).Any(((ushort id, int slot) item) => item.id != 0 && !lSVHboKPUeT(item.id) && (item.slot >= CS_0024_003C_003E8__locals25.Oy9ETGCSdP7.PpVar.Length || CS_0024_003C_003E8__locals25.Oy9ETGCSdP7.PpVar[item.slot] != 0)))
							{
								flag = flag || (spiritState != null && spiritState != spiritState2);
								spiritState = spiritState2;
							}
						}
					}
				}
				goto IL_02c3;
				IL_02c3:
				if (spiritState != null)
				{
					attackAffect = CS_0024_003C_003E8__locals24.bkBETEVDt1R.AttackAffects.FirstOrDefault(delegate(AttackAffect affect)
					{
						if (affect.Id == CS_0024_003C_003E8__locals24.bkBETEVDt1R.OffenseId && affect.Index == CS_0024_003C_003E8__locals24.Y4bETu19nth.Index)
						{
							short hpV = affect.HpVar.HpV;
							if (hpV >= 1 && hpV <= 3)
							{
								if (affect.HpVar.HitTimes <= 0)
								{
									return !affect.IsPp;
								}
								return true;
							}
						}
						return false;
					});
					goto IL_0439;
				}
				num4 = 16;
				goto IL_031d;
				IL_0082:
				return 0;
				IL_008b:
				num = 1;
				if (num2 >= num3 / 5)
				{
					goto IL_0313;
				}
				goto IL_0426;
				IL_0117:
				return 0;
				IL_0439:
				if (attackAffect != null)
				{
					goto IL_045b;
				}
				if (!flag)
				{
					goto IL_0478;
				}
				goto IL_0082;
				IL_045b:
				return attackAffect.HpVar.HpV;
				IL_0313:
				num++;
				goto IL_0426;
				IL_0478:
				if (spiritState.PpKnown)
				{
					goto IL_048e;
				}
				goto IL_0082;
				IL_048e:
				if (CS_0024_003C_003E8__locals24.LnsETKxw8fK == null)
				{
					goto IL_0082;
				}
				goto IL_04ab;
				end_IL_0051:
				break;
			}
		}
	}

	static MedeaMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
