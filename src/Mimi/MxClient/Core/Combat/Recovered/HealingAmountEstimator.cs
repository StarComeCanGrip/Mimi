using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal static class HealingAmountEstimator
{
	[CompilerGenerated]
	private sealed class CallbackScope1_0
	{
		public AttackResInfo brtuLZsAH13;

		static CallbackScope1_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope1_1
	{
		public TalentDisplayMark LAMuLtfuR7r;

		public string qC9uLwpZFTk;

		static CallbackScope1_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal static bool HuGHogrRGe5(int P_0, int P_1, HpVar P_2)
	{
		if (P_0 > 0 && P_1 > 0 && P_2.HpV > 0 && P_2.HpLeft == Math.Min(P_1, P_0 + P_2.HpV))
		{
			if (P_2.HpLeft >= P_1)
			{
				return P_0 + P_2.HpV > P_1;
			}
			return true;
		}
		return false;
	}

	internal static int? qhFHoHdKlDT(SpiritState? P_0, FightResult? P_1 = null, AttackResInfo? P_2 = null)
	{
		CallbackScope1_0 CS_0024_003C_003E8__locals25 = new CallbackScope1_0();
		CS_0024_003C_003E8__locals25.brtuLZsAH13 = P_2;
		if (P_0 != null)
		{
			object obj = P_1?.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>().TakeWhile((AttackResInfo a) => a != CS_0024_003C_003E8__locals25.brtuLZsAH13)
				.ToArray();
			if (obj == null)
			{
				obj = Array.Empty<AttackResInfo>();
			}
			AttackResInfo[] source = (AttackResInfo[])obj;
			int num2 = ((CS_0024_003C_003E8__locals25.brtuLZsAH13 != null && source.Any((AttackResInfo a) => a.SkillId == 3911 && a.DefenseId == CS_0024_003C_003E8__locals25.brtuLZsAH13.OffenseId && a.DefenseIndex == CS_0024_003C_003E8__locals25.brtuLZsAH13.OffenseIndex && !a.IsMiss)) ? 1 : 0);
			bool flag = (byte)num2 != 0;
			if (CS_0024_003C_003E8__locals25.brtuLZsAH13 != null && P_1 != null && P_1.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>().Any((AttackResInfo a) => a.SkillId == 3496 && a.DefenseId == CS_0024_003C_003E8__locals25.brtuLZsAH13.OffenseId && a.DefenseIndex == CS_0024_003C_003E8__locals25.brtuLZsAH13.OffenseIndex))
			{
				return null;
			}
			int num3 = 0;
			bool flag2 = false;
			using (Dictionary<string, TalentDisplayMark>.Enumerator enumerator = P_0.TalentDisplayMarks.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CallbackScope1_1 CS_0024_003C_003E8__locals26 = new CallbackScope1_1();
					enumerator.Current.Deconstruct(out var key, out var value);
					CS_0024_003C_003E8__locals26.qC9uLwpZFTk = key;
					CS_0024_003C_003E8__locals26.LAMuLtfuR7r = value;
					bool flag3 = CS_0024_003C_003E8__locals26.LAMuLtfuR7r.Key == "pandora_healing_flat";
					if ((CS_0024_003C_003E8__locals26.LAMuLtfuR7r.FlatHealingReduction && CS_0024_003C_003E8__locals26.LAMuLtfuR7r.HealingSourceIndex > 0 && source.Any(delegate(AttackResInfo a)
					{
						if (a.OffenseId == CS_0024_003C_003E8__locals26.LAMuLtfuR7r.HealingSourceUin && a.SkillType == 2)
						{
							uint skillId = a.SkillId;
							if (skillId >= 1 && skillId <= 6)
							{
								return a.SkillId != CS_0024_003C_003E8__locals26.LAMuLtfuR7r.HealingSourceIndex;
							}
						}
						return false;
					})) || (CS_0024_003C_003E8__locals26.LAMuLtfuR7r.FlatHealingReduction && P_1 != null && CS_0024_003C_003E8__locals26.LAMuLtfuR7r.HealingExpiresAfterSourceAction != 0 && P_1.Round >= CS_0024_003C_003E8__locals26.LAMuLtfuR7r.HealingExpiresAfterSourceAction && source.Any(delegate(AttackResInfo a)
					{
						if (a.OffenseId == CS_0024_003C_003E8__locals26.LAMuLtfuR7r.HealingSourceUin)
						{
							byte skillType = a.SkillType;
							if (skillType >= 1 && skillType <= 4)
							{
								if (a.SkillType == 1 && !a.IsMiss && (!CS_0024_003C_003E8__locals26.qC9uLwpZFTk.StartsWith("crane/healing/", StringComparison.Ordinal) || a.AttackAffects.Count != 0))
								{
									return a.AttackAffects.Any((AttackAffect af) => af.HpVar.HitTimes > 0 || (!af.IsPp && af.HpVar.HpV != 0) || af.HasAllHp || af.BuffVars.Count > 0 || af.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0));
								}
								return true;
							}
						}
						return false;
					})))
					{
						continue;
					}
					flag2 = flag2 || flag3;
					int num4;
					if (!flag3)
					{
						if (!CS_0024_003C_003E8__locals26.qC9uLwpZFTk.StartsWith("crane/healing/", StringComparison.Ordinal))
						{
							if (CS_0024_003C_003E8__locals26.LAMuLtfuR7r.Key == "healing_down" && !CS_0024_003C_003E8__locals26.qC9uLwpZFTk.StartsWith("sea/healing/", StringComparison.Ordinal))
							{
								return null;
							}
							continue;
						}
						num4 = 50;
					}
					else
					{
						num4 = 60;
					}
					if (num3 == 0 && int.TryParse(CS_0024_003C_003E8__locals26.LAMuLtfuR7r.Count, out var result) && result > 0)
					{
						num3 = num4;
						continue;
					}
					return null;
				}
			}
			if (!flag || flag2)
			{
				return num3;
			}
			return null;
		}
		return null;
	}

	internal static int? csRHo0tnRyq(byte P_0, byte? P_1)
	{
		int num = ((P_0 == 0) ? 100 : P_0);
		if (P_1.HasValue)
		{
			byte valueOrDefault = P_1.GetValueOrDefault();
			if (((valueOrDefault == 0) ? 100 : valueOrDefault) != num)
			{
				return null;
			}
		}
		return num;
	}

	internal static (int, int)? uw5HoEeNM5s(int P_0, int P_1, int P_2, int P_3, int P_4, int P_5 = 0)
	{
		if (P_0 > 0 && P_1 > 0 && P_2 > 0 && P_4 > 0)
		{
			if (P_5 < 0 || (P_5 > 0 && P_0 <= 1))
			{
				return null;
			}
			int num = -1;
			int item = -1;
			for (int i = 0; i <= P_1; i++)
			{
				long num2 = ((long)P_3 + (long)(i / P_2)) * P_4 / 100;
				long num3 = ((long)P_3 * (long)P_2 + i) * P_4 / ((long)P_2 * 100L);
				if (P_5 > 0)
				{
					long val = Math.Max(1L, (long)P_3 + (long)(i / P_2) - P_5) * P_4 / 100;
					long val2 = Math.Max(P_2, ((long)P_3 - (long)P_5) * P_2 + i) * P_4 / ((long)P_2 * 100L);
					num2 = Math.Min(Math.Max(1L, num2 - P_5), Math.Min(val, val2));
					num3 = Math.Max(Math.Max(1L, num3 - P_5), Math.Max(val, val2));
				}
				if (P_0 >= num2 && P_0 <= num3)
				{
					if (num < 0)
					{
						num = i;
					}
					item = i;
				}
			}
			if (num < 0)
			{
				return null;
			}
			return (num, item);
		}
		return null;
	}

	static HealingAmountEstimator()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
