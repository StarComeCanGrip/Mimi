using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

using MxClient.Core.Combat.Recovered;


namespace MxClient.Core.Combat.Recovered;

internal sealed class JinyaoSleepMechanics
{
	private sealed class SleepObservationState
	{
		internal readonly SpiritState iWpEptrB24t;

		internal bool sjiEpwdMPNf;

		internal int il0EpCU6Blb;

		internal int hBHEph5rnxY;

		internal int? JHYEpXlRsR9;

		internal int? CcuEpRSZbYL;

		internal uint RSKEpQfvLln;

		public SleepObservationState(SpiritState P_0)
		{
			iWpEptrB24t = P_0;
		}

		static SleepObservationState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_0
	{
		public uint Rm6EsEjpOUw;

		public int xaVEsuCJx1q;

		public CallbackScope15_0()
		{
		}

		static CallbackScope15_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel FmpgzisxIB0;

	private readonly FightBlockOccurrenceTracker gMpgzFolEN8;

	private readonly Dictionary<(uint, int), int?> A0lgz7ieM5E;

	private readonly Dictionary<uint, SleepObservationState> JhVgzn4XS1f;

	private bool RnZgzaRI8oL;

	private uint h8Rgz3OynMJ;

	public JinyaoSleepMechanics(CombatModel P_0)
	{
		FmpgzisxIB0 = P_0;
		gMpgzFolEN8 = new FightBlockOccurrenceTracker();
		A0lgz7ieM5E = new Dictionary<(uint, int), int?>();
		JhVgzn4XS1f = new Dictionary<uint, SleepObservationState>();
	}

	internal void EOPgzLy55Bk()
	{
		foreach (SleepObservationState value in JhVgzn4XS1f.Values)
		{
			value.iWpEptrB24t.TalentDisplayMarks.Remove("jinyao_sleep");
		}
		JhVgzn4XS1f.Clear();
		A0lgz7ieM5E.Clear();
		gMpgzFolEN8.EjiHbK1rPca();
		RnZgzaRI8oL = false;
		h8Rgz3OynMJ = 0u;
	}

	internal void b3Kgz89pNR4()
	{
		RnZgzaRI8oL = FmpgzisxIB0.MySpirits.Concat(FmpgzisxIB0.RivalSpirits).Any((SpiritState p) => BloodRules.HasAwakenedTalent(p, 96));
		if (!RnZgzaRI8oL)
		{
			return;
		}
		(uint, List<SpiritState>, int)[] array = new(uint, List<SpiritState>, int)[2]
		{
			(FmpgzisxIB0.MyUin, FmpgzisxIB0.MySpirits, FmpgzisxIB0.MyActiveIndex),
			(FmpgzisxIB0.RivalUin, FmpgzisxIB0.RivalSpirits, FmpgzisxIB0.RivalActiveIndex)
		};
		for (int num = 0; num < array.Length; num++)
		{
			(uint, List<SpiritState>, int) tuple = array[num];
			uint item = tuple.Item1;
			List<SpiritState> item2 = tuple.Item2;
			int item3 = tuple.Item3;
			foreach (SpiritState item4 in item2.Where((SpiritState p) => p.Id != 0))
			{
				A0lgz7ieM5E[(item, item4.Index)] = ((item4.MaxHp > 0) ? new int?(item4.Hp) : ((int?)null));
			}
			MZ0gzOuegRG(item, item3);
		}
	}

	private void MZ0gzOuegRG(uint P_0, int P_1)
	{
		List<SpiritState> list = FmpgzisxIB0.State.SideOf(P_0);
		if (list == null)
		{
			return;
		}
		SpiritState spiritState = BattleState.Find(list, P_1);
		if (spiritState != null && spiritState.Id != 0 && (!JhVgzn4XS1f.TryGetValue(P_0, out SleepObservationState value) || value.iWpEptrB24t != spiritState))
		{
			if (JhVgzn4XS1f.Remove(P_0, out value))
			{
				value.iWpEptrB24t.TalentDisplayMarks.Remove("jinyao_sleep");
			}
			if (BloodRules.HasAwakenedTalent(spiritState, 96))
			{
				JhVgzn4XS1f[P_0] = new SleepObservationState(spiritState);
			}
		}
	}

	internal void ImagzDhh57f(ReplaceSpirit P_0)
	{
		if (RnZgzaRI8oL)
		{
			MZ0gzOuegRG(P_0.Id, P_0.NewIndex);
		}
	}

	internal void dIvgzJiRWEk(FightResult P_0, Func<AttackResInfo, int, bool> P_1)
	{
		if (!RnZgzaRI8oL)
		{
			return;
		}
		if (P_0.Round < h8Rgz3OynMJ)
		{
			return;
		}
		if (P_0.Round > h8Rgz3OynMJ + 1)
		{
			(uint, int)[] array = A0lgz7ieM5E.Keys.ToArray();
			foreach ((uint, int) key in array)
			{
				A0lgz7ieM5E[key] = null;
			}
			foreach (SleepObservationState value2 in JhVgzn4XS1f.Values)
			{
				value2.il0EpCU6Blb = 0;
				value2.hBHEph5rnxY = 5;
				value2.CcuEpRSZbYL = null;
				value2.sjiEpwdMPNf = true;
				value2.JHYEpXlRsR9 = null;
				Y9jgzeLIT5c(value2);
			}
		}
		h8Rgz3OynMJ = P_0.Round;
		using IEnumerator<(FightBlock, int)> enumerator2 = gMpgzFolEN8.jhIHbPSdaYp(P_0).GetEnumerator();
		while (enumerator2.MoveNext())
		{
			var (fightBlock, arg) = enumerator2.Current;
			if (!(fightBlock.Value is BuffAffect buffAffect))
			{
				if (!(fightBlock.Value is AttackResInfo attackResInfo))
				{
					continue;
				}
				if (attackResInfo.SkillType == 2)
				{
					uint skillId = attackResInfo.SkillId;
					if (skillId >= 1 && skillId <= 6)
					{
						MZ0gzOuegRG(attackResInfo.OffenseId, (int)attackResInfo.SkillId);
					}
				}
				JhVgzn4XS1f.TryGetValue(attackResInfo.OffenseId, out SleepObservationState value);
				bool flag = value != null && value.iWpEptrB24t.Index == attackResInfo.OffenseIndex && value.RSKEpQfvLln != h8Rgz3OynMJ && attackResInfo.SkillType == 1 && attackResInfo.SkillId != 0 && !P_1(attackResInfo, arg) && (attackResInfo.IsMiss || (!CombatModel.t4ggvr3bS3v(attackResInfo) && (attackResInfo.IsHurt || attackResInfo.AttackAffects.Count > 0)) || (attackResInfo.OffenseId == FmpgzisxIB0.MyUin && FmpgzisxIB0.GetActionRequestTracker().HasMatchingAck(h8Rgz3OynMJ, attackResInfo.OffenseIndex, attackResInfo.SkillId)));
				if (flag && !value.sjiEpwdMPNf)
				{
					int?[] source = WuugzdtdRY7(attackResInfo.OffenseId, value.iWpEptrB24t.Index);
					int num3 = source.Count(delegate(int? h)
					{
						return h.HasValue && h.GetValueOrDefault() > 0;
					});
					value.il0EpCU6Blb = (num3 + 1) / 2;
					value.hBHEph5rnxY = (num3 + source.Count((int? h) => !h.HasValue) + 1) / 2;
					value.JHYEpXlRsR9 = ((value.il0EpCU6Blb == value.hBHEph5rnxY) ? new int?(value.il0EpCU6Blb) : ((int?)null));
				}
				foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
				{
					if (!attackAffect.IsPp || attackAffect.HpVar.HitTimes > 0)
					{
						BfHgzY1Alle(attackAffect.Id, attackAffect.Index, attackAffect.HpVar);
					}
					if (attackAffect.HasAllHp)
					{
						for (int num5 = 0; num5 < Math.Min(6, attackAffect.AllSpiritsHp.Count); num5++)
						{
							lLrgz4HeqA2(attackAffect.Id, num5 + 1, attackAffect.AllSpiritsHp[num5]);
						}
					}
				}
				if (!flag)
				{
				}
				else if (JhVgzn4XS1f.TryGetValue(attackResInfo.OffenseId, out value))
				{
					int?[] source2 = WuugzdtdRY7(attackResInfo.OffenseId, value.iWpEptrB24t.Index);
					int? num6;
					if (!source2.All((int? h) => h.HasValue))
					{
						num6 = null;
					}
					else
					{
						num6 = source2.Sum((int? h) => h.GetValueOrDefault());
					}
					int? ccuEpRSZbYL = num6;
					if (value.sjiEpwdMPNf)
					{
						int? num7 = ((ccuEpRSZbYL.HasValue && value.CcuEpRSZbYL.HasValue) ? new int?(ccuEpRSZbYL.Value.CompareTo(value.CcuEpRSZbYL.Value)) : ((int?)null));
						value.il0EpCU6Blb = Math.Clamp(value.il0EpCU6Blb + (num7 ?? (-1)), 0, 5);
						value.hBHEph5rnxY = Math.Clamp(value.hBHEph5rnxY + (num7 ?? 1), 0, 5);
					}
					value.sjiEpwdMPNf = true;
					value.CcuEpRSZbYL = ccuEpRSZbYL;
					value.RSKEpQfvLln = h8Rgz3OynMJ;
					Y9jgzeLIT5c(value);
				}
				else
				{
				}
			}
			else
			{
				for (BuffAffect buffAffect2 = buffAffect; buffAffect2 != null; buffAffect2 = buffAffect2.Other)
				{
					BfHgzY1Alle(buffAffect2.Id, buffAffect2.Index, buffAffect2.HpVar);
				}
			}
		}
	}

	private int?[] WuugzdtdRY7(uint P_0, int P_1)
	{
		CallbackScope15_0 CS_0024_003C_003E8__locals4 = new CallbackScope15_0();
		CS_0024_003C_003E8__locals4.Rm6EsEjpOUw = P_0;
		CS_0024_003C_003E8__locals4.xaVEsuCJx1q = P_1;
		return (from pair in A0lgz7ieM5E
			where pair.Key.Item1 == CS_0024_003C_003E8__locals4.Rm6EsEjpOUw && pair.Key.Item2 != CS_0024_003C_003E8__locals4.xaVEsuCJx1q
			select pair.Value).ToArray();
	}

	private void BfHgzY1Alle(uint P_0, int P_1, HpVar P_2)
	{
		if (P_2.HitTimes > 0 || P_2.HpV != 0)
		{
			lLrgz4HeqA2(P_0, P_1, P_2.HpLeft);
		}
	}

	private void lLrgz4HeqA2(uint P_0, int P_1, int P_2)
	{
		if (A0lgz7ieM5E.ContainsKey((P_0, P_1)))
		{
			A0lgz7ieM5E[(P_0, P_1)] = P_2;
			if (P_2 == 0 && JhVgzn4XS1f.TryGetValue(P_0, out SleepObservationState value) && value.iWpEptrB24t.Index == P_1)
			{
				value.iWpEptrB24t.TalentDisplayMarks.Remove("jinyao_sleep");
				JhVgzn4XS1f.Remove(P_0);
			}
		}
	}

	private static void Y9jgzeLIT5c(SleepObservationState P_0)
	{
		List<string> list = new List<string>(2);
		if (P_0.il0EpCU6Blb == P_0.hBHEph5rnxY)
		{
			list.Add($"寐{P_0.il0EpCU6Blb}");
		}
		if (P_0.JHYEpXlRsR9.HasValue)
		{
			list.Add($"寤{P_0.JHYEpXlRsR9}");
		}
		if (list.Count == 0)
		{
			P_0.iWpEptrB24t.TalentDisplayMarks.Remove("jinyao_sleep");
			return;
		}
		string text = string.Join("·", list);
		P_0.iWpEptrB24t.TalentDisplayMarks["jinyao_sleep"] = BloodlineResourceDefinition.y2MHulPaEpt.eKjHuOQIt5J(text, text, null, MarkOrigin.Self);
	}

	static JinyaoSleepMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
