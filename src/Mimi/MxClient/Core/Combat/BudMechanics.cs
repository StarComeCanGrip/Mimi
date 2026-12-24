using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class BudMechanics
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CallbackScope16_0
	{
		public BudMechanics wVdEKM2y8xK;

		public Dictionary<(bool, int), int> RhSEKSStGLF;
	}

	private readonly CombatModel O35gapZyZu0;

	private readonly Dictionary<(bool, int), BudState> pYLgasK7CTe;

	private readonly HashSet<(bool, int)> mXYgaTaDua8;

	private readonly Dictionary<(bool, int), int> i5tgaA2i62l;

	private int YrIga1CUyRj;

	private int AvCgafJ3anY;

	private uint uM1gazrCKoM;

	public BudMechanics(CombatModel model)
	{
		pYLgasK7CTe = new Dictionary<(bool, int), BudState>();
		mXYgaTaDua8 = new HashSet<(bool, int)>();
		i5tgaA2i62l = new Dictionary<(bool, int), int>();
		O35gapZyZu0 = model;
	}

	public BudState Of(bool mine, int index)
	{
		return pYLgasK7CTe.GetValueOrDefault((mine, index));
	}

	public void Reset()
	{
		pYLgasK7CTe.Clear();
		mXYgaTaDua8.Clear();
		i5tgaA2i62l.Clear();
		YrIga1CUyRj = (AvCgafJ3anY = 0);
		uM1gazrCKoM = 0u;
	}

	private List<SpiritState> ujLgaRYq6BE(bool P_0)
	{
		if (!P_0)
		{
			return O35gapZyZu0.RivalSpirits;
		}
		return O35gapZyZu0.MySpirits;
	}

	private SpiritState? dgdgaQkJyAa(bool P_0, int P_1)
	{
		return BattleState.Find(ujLgaRYq6BE(P_0), P_1);
	}

	private static bool anjgaNLWQxe(SpiritState? P_0)
	{
		if (!BloodRules.HasAwakenedTalent(P_0, 99))
		{
			return BloodRules.HasAwakenedTalent(P_0, 100);
		}
		return true;
	}

	public void SyncActive()
	{
		nPnga2myk29(O35gapZyZu0.MyActiveIndex, O35gapZyZu0.RivalActiveIndex);
	}

	private void nPnga2myk29(int P_0, int P_1)
	{
		int num = 9;
		SpiritState spiritState = default(SpiritState);
		List<SpiritState>.Enumerator enumerator = default(List<SpiritState>.Enumerator);
		bool item = default(bool);
		int num3 = default(int);
		int item2 = default(int);
		(bool, int)[] array = default((bool, int)[]);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 998:
					continue;
				case 6:
					if (spiritState.Died)
					{
						goto case 17;
					}
					num2 = 3;
					goto case 3;
				case 4:
					try
					{
						while (enumerator.MoveNext())
						{
							SpiritState current = enumerator.Current;
							if (current.Id == 0)
							{
								continue;
							}
							BudState value = Of(!item, current.Index);
							value.Present = true;
							pYLgasK7CTe[(!item, current.Index)] = value;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					goto case 17;
				case 8:
					num3 = 0;
					goto case 2;
				case 0:
					return;
				default:
					if (spiritState != null)
					{
						goto case 6;
					}
					num2 = 17;
					goto case 17;
				case 17:
					num3++;
					goto case 2;
				case 10:
					break;
				case 3:
					if (anjgaNLWQxe(spiritState) && mXYgaTaDua8.Add((item, item2)))
					{
						goto end_IL_0006;
					}
					goto case 17;
				case 9:
					array = new(bool, int)[2]
					{
						(true, P_0),
						(false, P_1)
					};
					goto case 8;
				case 2:
					if (num3 < array.Length)
					{
						goto case 1;
					}
					goto case 7;
				case 1:
				{
					(bool, int) tuple = array[num3];
					item = tuple.Item1;
					item2 = tuple.Item2;
					spiritState = dgdgaQkJyAa(item, item2);
					goto default;
				}
				case 7:
					YrIga1CUyRj = P_0;
					break;
				}
				AvCgafJ3anY = P_1;
				return;
				end_IL_0006:
				break;
			}
			enumerator = ujLgaRYq6BE(!item).GetEnumerator();
			num = 4;
		}
	}

	public void ObserveRound(FightResult result, CombatCatalog? catalog)
	{
		CallbackScope16_0 _003C_003Ec__DisplayClass16_1 = default(CallbackScope16_0);
		_003C_003Ec__DisplayClass16_1.wVdEKM2y8xK = this;
		if (result.Round <= uM1gazrCKoM)
		{
			return;
		}
		uM1gazrCKoM = result.Round;
		SyncActive();
		_003C_003Ec__DisplayClass16_1.RhSEKSStGLF = new Dictionary<(bool, int), int>();
		bool[] array = new bool[2] { true, false };
		foreach (bool flag in array)
		{
			foreach (SpiritState item in ujLgaRYq6BE(flag))
			{
				_003C_003Ec__DisplayClass16_1.RhSEKSStGLF[(flag, item.Index)] = item.Hp;
			}
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (FightBlock block in result.Blocks)
		{
			if (!(block.Value is BuffAffect buffAffect))
			{
				if (!(block.Value is AttackResInfo attackResInfo))
				{
					continue;
				}
				bool flag2 = attackResInfo.OffenseId == O35gapZyZu0.MyUin;
				if (flag2 || attackResInfo.OffenseId == O35gapZyZu0.RivalUin)
				{
					nPnga2myk29(O35gapZyZu0.pgCgvcQMYPb(attackResInfo, O35gapZyZu0.MyUin, YrIga1CUyRj), O35gapZyZu0.pgCgvcQMYPb(attackResInfo, O35gapZyZu0.RivalUin, AvCgafJ3anY));
					byte skillType = attackResInfo.SkillType;
					int num3;
					if (skillType >= 1 && skillType <= 5)
					{
						num3 = (hashSet.Add(attackResInfo.OffenseId) ? 1 : 0);
					}
					else
					{
						num3 = 0;
					}
					bool flag3 = (byte)num3 != 0;
					if (attackResInfo.SkillType == 1 && attackResInfo.SkillId != 0 && attackResInfo.DefenseId == (flag2 ? O35gapZyZu0.RivalUin : O35gapZyZu0.MyUin))
					{
						SpiritState spiritState = dgdgaQkJyAa(!flag2, attackResInfo.DefenseIndex);
						if (spiritState != null && spiritState.Id != 0 && anjgaNLWQxe(dgdgaQkJyAa(flag2, attackResInfo.OffenseIndex)))
						{
							QF6ga9Gle0T(flag2, attackResInfo, flag3, catalog, _003C_003Ec__DisplayClass16_1.RhSEKSStGLF);
						}
					}
				}
				foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
				{
					wwegakInJv9(attackAffect.Id, attackAffect.Index, attackAffect.HpVar, ref _003C_003Ec__DisplayClass16_1);
					if (!attackAffect.HasAllHp)
					{
						continue;
					}
					if (attackAffect.Id == O35gapZyZu0.MyUin || attackAffect.Id == O35gapZyZu0.RivalUin)
					{
						for (int j = 0; j < attackAffect.AllSpiritsHp.Count; j++)
						{
							_003C_003Ec__DisplayClass16_1.RhSEKSStGLF[(attackAffect.Id == O35gapZyZu0.MyUin, j + 1)] = attackAffect.AllSpiritsHp[j];
						}
					}
				}
			}
			else
			{
				wwegakInJv9(buffAffect.Id, buffAffect.Index, buffAffect.HpVar, ref _003C_003Ec__DisplayClass16_1);
				BuffAffect other = buffAffect.Other;
				if (other != null)
				{
					wwegakInJv9(other.Id, other.Index, other.HpVar, ref _003C_003Ec__DisplayClass16_1);
				}
			}
		}
	}

	private void QF6ga9Gle0T(bool P_0, AttackResInfo P_1, bool P_2, CombatCatalog? catalog, Dictionary<(bool, int), int> hp)
	{
		bool flag = !P_0;
		int defenseIndex = P_1.DefenseIndex;
		(bool, int) key = (flag, defenseIndex);
		BudState s = Of(flag, defenseIndex);
		(bool, int) key2 = (P_0, P_1.OffenseIndex);
		bool flag2 = P_1.SkillId == 3491;
		if (!P_2)
		{
			int valueOrDefault = i5tgaA2i62l.GetValueOrDefault(key2);
			if (!flag2)
			{
			}
			else if (valueOrDefault < 3)
			{
				valueOrDefault = (i5tgaA2i62l[key2] = valueOrDefault + 1);
				if (valueOrDefault == 3 && s.Nourish < 3 && !s.Harvested)
				{
					pYLgasK7CTe[key] = BudPolicy.Nourish(s);
				}
			}
			return;
		}
		bool flag3 = P_1.SkillId == 3490;
		if (!flag3)
		{
			CombatSkill combatSkill = catalog?.Skill(P_1.SkillId);
			if (combatSkill == null)
			{
				return;
			}
			if (combatSkill.DamageType >= 3)
			{
				return;
			}
		}
		if (flag2)
		{
			i5tgaA2i62l[key2] = 1;
		}
		int num3 = 0;
		if (!s.Harvested)
		{
			if (flag3 && s.Nourish == 0)
			{
				pYLgasK7CTe[key] = BudPolicy.Nourish(s);
			}
			if (!flag3 && s.Nourish == 3)
			{
				pYLgasK7CTe[key] = BudPolicy.Harvest(s);
				num3++;
			}
		}
		foreach (SpiritState item in ujLgaRYq6BE(flag))
		{
			if (item.Index == defenseIndex || item.Id == 0)
			{
				continue;
			}
			(bool, int) key3 = (flag, item.Index);
			BudState budState = Of(flag, item.Index);
			if (!budState.Harvested)
			{
				if (hp.GetValueOrDefault(key3) > 0)
				{
					pYLgasK7CTe[key3] = BudPolicy.Nourish(budState);
				}
				else if (flag3 && budState.Nourish > 0)
				{
					budState.Harvested = true;
					pYLgasK7CTe[key3] = budState;
					num3++;
				}
			}
		}
		if (num3 > 0)
		{
			BudState value = Of(P_0, P_1.OffenseIndex);
			value.Harvests += num3;
			pYLgasK7CTe[key2] = value;
		}
	}

	[CompilerGenerated]
	private void wwegakInJv9(uint P_0, int P_1, HpVar P_2, ref CallbackScope16_0 P_3)
	{
		if (P_2.HitTimes != 0 || P_2.HpV != 0)
		{
			if (P_0 == O35gapZyZu0.MyUin)
			{
				P_3.RhSEKSStGLF[(true, P_1)] = P_2.HpLeft;
			}
			else if (P_0 == O35gapZyZu0.RivalUin)
			{
				P_3.RhSEKSStGLF[(false, P_1)] = P_2.HpLeft;
			}
		}
	}

	static BudMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
