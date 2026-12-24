using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using Mimi.Huiying;
using MxClient.Core.Combat;

namespace MxClient.Core.Replay.Recovered;

internal sealed class BattleTimelineRecorder
{
	[CompilerGenerated]
	private sealed class CallbackScope14_0
	{
		public bool WAo0ZvE68QJ;

		static CallbackScope14_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope17_0
	{
		public AttackAffect Dih0ZjxjYbl;

		public BattleTimelineRecorder MqO0ZZr0YDJ;

		static CallbackScope17_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope21_0
	{
		public uint BlQ0ZmT8cL6;

		static CallbackScope21_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly uint SKJysrgdew3;

	private readonly uint fTAys5ItVrJ;

	private readonly Dictionary<(uint, int), ArchivePetState> MwGysL0Rbny;

	private int H9Bys8VckiH;

	private int xUsysOFVQea;

	private int sp5ysDX2oop;

	private uint AerysJ9TqY1;

	[CompilerGenerated]
	private readonly List<ArchiveStatePoint> U2jysdaq96X;

	[CompilerGenerated]
	private bool yihysYmEaCF;

	[SpecialName]
	[CompilerGenerated]
	internal List<ArchiveStatePoint> doKyso18drI()
	{
		return U2jysdaq96X;
	}

	[SpecialName]
	[CompilerGenerated]
	internal bool GLBysSmxYh1()
	{
		return yihysYmEaCF;
	}

	[SpecialName]
	[CompilerGenerated]
	private void yyGysxwHCtS(bool P_0)
	{
		yihysYmEaCF = P_0;
	}

	internal BattleTimelineRecorder(StartResponse P_0)
	{
		MwGysL0Rbny = new Dictionary<(uint, int), ArchivePetState>();
		U2jysdaq96X = new List<ArchiveStatePoint>();
		yihysYmEaCF = true;
		SKJysrgdew3 = P_0.MyInfo.Id;
		fTAys5ItVrJ = P_0.RivalInfo.Id;
		H9Bys8VckiH = P_0.MyInfo.CIndex;
		xUsysOFVQea = P_0.RivalInfo.CIndex;
		ObjCombatInfo[] array = new ObjCombatInfo[2] { P_0.MyInfo, P_0.RivalInfo };
		foreach (ObjCombatInfo objCombatInfo in array)
		{
			foreach (SpiritInfo spirit in objCombatInfo.Spirits)
			{
				CallbackScope14_0 CS_0024_003C_003E8__locals2 = new CallbackScope14_0();
				CS_0024_003C_003E8__locals2.WAo0ZvE68QJ = spirit.Skills.Any((SpiritSkillInfo skill) => skill.PpLeft > 0);
				MwGysL0Rbny[(objCombatInfo.Id, spirit.Index)] = new ArchivePetState(spirit.Index, spirit.CurHp, spirit.MaxHp, 0, spirit.Skills.Select((SpiritSkillInfo skill) => new ArchivePp(skill.Id, CS_0024_003C_003E8__locals2.WAo0ZvE68QJ ? new int?(skill.PpLeft) : ((int?)null), 0)).ToArray());
			}
		}
		zZfysGvAPFt(0u, "opening");
	}

	internal void zx2ysHp0bbZ(ReplaceSpirit P_0)
	{
		if (MwGysL0Rbny.ContainsKey((P_0.Id, P_0.NewIndex)) && (P_0.Id != SKJysrgdew3 || H9Bys8VckiH != P_0.NewIndex) && (P_0.Id != fTAys5ItVrJ || xUsysOFVQea != P_0.NewIndex))
		{
			XTQysPeUYjW(P_0.Id, P_0.NewIndex);
			sp5ysDX2oop++;
			zZfysGvAPFt(AerysJ9TqY1, "replace");
		}
	}

	internal void nu6ys0xvjCt()
	{
		yyGysxwHCtS(P_0: false);
		H9Bys8VckiH = 0;
		xUsysOFVQea = 0;
	}

	internal int? zU2ysEVl2vx(FightResult P_0)
	{
		sp5ysDX2oop++;
		AerysJ9TqY1 = P_0.Round;
		foreach (FightBlock block in P_0.Blocks)
		{
			if (block.Value is AttackResInfo attackResInfo)
			{
				uint[] array = new uint[2] { SKJysrgdew3, fTAys5ItVrJ };
				foreach (uint num2 in array)
				{
					int p_;
					byte b;
					if (attackResInfo.OffenseId != num2 || attackResInfo.OffenseIndex <= 0)
					{
						if (attackResInfo.DefenseId != num2)
						{
							p_ = 0;
							goto IL_0308;
						}
						b = attackResInfo.DefenseIndex;
					}
					else
					{
						b = attackResInfo.OffenseIndex;
					}
					p_ = b;
					goto IL_0308;
					IL_0308:
					if (attackResInfo.OffenseId == num2 && attackResInfo.SkillType == 2)
					{
						uint skillId = attackResInfo.SkillId;
						if (skillId >= 1 && skillId <= 6 && MwGysL0Rbny.ContainsKey((num2, (int)attackResInfo.SkillId)))
						{
							p_ = (int)attackResInfo.SkillId;
						}
					}
					XTQysPeUYjW(num2, p_);
				}
				using List<AttackAffect>.Enumerator enumerator2 = attackResInfo.AttackAffects.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					CallbackScope17_0 CS_0024_003C_003E8__locals20 = new CallbackScope17_0();
					CS_0024_003C_003E8__locals20.MqO0ZZr0YDJ = this;
					CS_0024_003C_003E8__locals20.Dih0ZjxjYbl = enumerator2.Current;
					if (CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.HpVar.HitTimes > 0 || (!CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.IsPp && CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.HpVar.HpV != 0))
					{
						CDpysKn44E2(CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.Id, CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.Index, CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.HpVar.HpLeft);
					}
					if (CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.HasAllHp && CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.AllSpiritsHp.Count >= 6)
					{
						int num3 = 0;
						do
						{
							CDpysKn44E2(CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.Id, num3 + 1, CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.AllSpiritsHp[num3]);
							num3++;
						}
						while (num3 < 6);
					}
					if (CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.IsPp && CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.PpVar.Length == 4 && MwGysL0Rbny.TryGetValue((CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.Id, CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.Index), out var value))
					{
						MwGysL0Rbny[(CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.Id, CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.Index)] = value with
						{
							Skills = value.Skills.Select((ArchivePp skill, int i) => skill with
							{
								Pp = CS_0024_003C_003E8__locals20.Dih0ZjxjYbl.PpVar[i],
								ObservedSequence = CS_0024_003C_003E8__locals20.MqO0ZZr0YDJ.sp5ysDX2oop
							}).ToArray()
						};
					}
				}
			}
			else if (block.Value is BuffAffect buffAffect)
			{
				P7Sysuf98V5(buffAffect);
				BuffAffect other = buffAffect.Other;
				if (other != null)
				{
					P7Sysuf98V5(other);
				}
			}
		}
		if (!zZfysGvAPFt(P_0.Round, "settlement"))
		{
			return null;
		}
		return sp5ysDX2oop;
	}

	private void P7Sysuf98V5(BuffAffect P_0)
	{
		if (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpLeft > 0)
		{
			CDpysKn44E2(P_0.Id, P_0.Index, P_0.HpVar.HpLeft);
		}
	}

	private void CDpysKn44E2(uint P_0, int P_1, int P_2)
	{
		if (MwGysL0Rbny.TryGetValue((P_0, P_1), out var value))
		{
			MwGysL0Rbny[(P_0, P_1)] = value with
			{
				Hp = P_2,
				HpObservedSequence = sp5ysDX2oop
			};
		}
	}

	private void XTQysPeUYjW(uint P_0, int P_1)
	{
		if (MwGysL0Rbny.ContainsKey((P_0, P_1)))
		{
			if (P_0 == SKJysrgdew3)
			{
				H9Bys8VckiH = P_1;
			}
			else if (P_0 == fTAys5ItVrJ)
			{
				xUsysOFVQea = P_1;
			}
		}
	}

	private bool zZfysGvAPFt(uint P_0, string P_1)
	{
		if (doKyso18drI().Count >= 512)
		{
			yyGysxwHCtS(P_0: false);
			return false;
		}
		doKyso18drI().Add(new ArchiveStatePoint(sp5ysDX2oop, P_0, P_1, H9Bys8VckiH, xUsysOFVQea, jxXys6Z6w78(SKJysrgdew3), jxXys6Z6w78(fTAys5ItVrJ)));
		return true;
	}

	[CompilerGenerated]
	private ArchivePetState[] jxXys6Z6w78(uint P_0)
	{
		CallbackScope21_0 CS_0024_003C_003E8__locals2 = new CallbackScope21_0();
		CS_0024_003C_003E8__locals2.BlQ0ZmT8cL6 = P_0;
		return MwGysL0Rbny.Where(delegate(KeyValuePair<(uint, int), ArchivePetState> row)
		{
			KeyValuePair<(uint, int), ArchivePetState> keyValuePair = row;
			return keyValuePair.Key.Item1 == CS_0024_003C_003E8__locals2.BlQ0ZmT8cL6;
		}).OrderBy(delegate(KeyValuePair<(uint, int), ArchivePetState> row)
		{
			KeyValuePair<(uint, int), ArchivePetState> keyValuePair = row;
			return keyValuePair.Key.Item2;
		}).Select(delegate(KeyValuePair<(uint, int), ArchivePetState> row)
		{
			KeyValuePair<(uint, int), ArchivePetState> keyValuePair = row;
			return keyValuePair.Value;
		})
			.ToArray();
	}

	static BattleTimelineRecorder()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
