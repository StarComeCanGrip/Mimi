using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class OrpheusMechanics
{
	private sealed class OrpheusActionObservation
	{
		public required SpiritState LUVuHjmQUR4;

		public required AttackResInfo N7ZuHZtBY85;

		public byte R1IuHUGrmEv;

		public int mMEuHmFZwNV;

		public int zJMuHtdMajH;

		public int xfPuHwj8v64;

		public int Hw7uHCISdgA;

		public readonly HashSet<string> zTUuHhVUJOl;

		public OrpheusActionObservation()
		{
			zTUuHhVUJOl = new HashSet<string>(StringComparer.Ordinal);
		}
	}

	public sealed class Readout : IEquatable<Readout>
	{

		[CompilerGenerated]
		private Type HNOuHQ6hsdY
		{
			[CompilerGenerated]
			get
			{
				return typeof(Readout);
			}
		}

		public string Key { get; init; }

		public string Count { get; init; }

		public string Tip { get; init; }

		public bool NearLimit { get; init; }

		public string? Summary { get; init; }

		public Readout(string Key, string Count, string Tip, bool NearLimit, string? Summary = null)
		{
			this.Key = Key;
			this.Count = Count;
			this.Tip = Tip;
			this.NearLimit = NearLimit;
			this.Summary = Summary;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Readout");
			stringBuilder.Append(" { ");
			if (CoWuHXrASSn(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool CoWuHXrASSn(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Key = ");
			P_0.Append((object?)Key);
			P_0.Append(", Count = ");
			P_0.Append((object?)Count);
			P_0.Append(", Tip = ");
			P_0.Append((object?)Tip);
			P_0.Append(", NearLimit = ");
			P_0.Append(NearLimit.ToString());
			P_0.Append(", Summary = ");
			P_0.Append((object?)Summary);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Readout? left, Readout? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Readout? left, Readout? right)
		{
			if ((object)left == right)
			{
				return true;
			}
			return left?.Equals(right) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<Type>.Default.GetHashCode(HNOuHQ6hsdY) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Key)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Count)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Tip)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.NearLimit)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Summary);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Readout);
		}

		[CompilerGenerated]
		public bool Equals(Readout? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && HNOuHQ6hsdY == other.HNOuHQ6hsdY && EqualityComparer<string>.Default.Equals(this.Key, other.Key) && EqualityComparer<string>.Default.Equals(this.Count, other.Count) && EqualityComparer<string>.Default.Equals(this.Tip, other.Tip) && EqualityComparer<bool>.Default.Equals(this.NearLimit, other.NearLimit))
				{
					return EqualityComparer<string>.Default.Equals(this.Summary, other.Summary);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private Readout(Readout original)
		{
			this.Key = original.Key;
			this.Count = original.Count;
			this.Tip = original.Tip;
			this.NearLimit = original.NearLimit;
			this.Summary = original.Summary;
		}

		[CompilerGenerated]
		public void Deconstruct(out string Key, out string Count, out string Tip, out bool NearLimit, out string? Summary)
		{
			Key = this.Key;
			Count = this.Count;
			Tip = this.Tip;
			NearLimit = this.NearLimit;
			Summary = this.Summary;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope22_0
	{
		public Dictionary<(uint, int), int> seNu0HJeqYx;

		public HashSet<(uint, int)> vdLu00TmBbL;

		public Dictionary<(uint, int), int> qJyu0EcWNeU;
	}

	[CompilerGenerated]
	private sealed class CallbackScope23_0
	{
		public AttackResInfo Webu0KnLRLh;
	}

	[CompilerGenerated]
	private sealed class CallbackScope25_0
	{
		public AttackResInfo gB6u06tUJK6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope29_0
	{
		public ushort qifu0o5SO5J;
	}

	[CompilerGenerated]
	private sealed class CallbackScope31_0
	{
		public ushort HZku0S4crBx;
	}

	public const ushort Talent = 95;

	public const uint Species = 3244u;

	public const uint FlowSkill = 3454u;

	public const uint TuneSkill = 3452u;

	public const uint ChordSkill = 3453u;

	public const byte NoMode = 1;

	public const byte ShiftMode = 2;

	public const byte TransposeMode = 4;

	public const ushort ConcertoState = 256;

	private readonly CombatModel LoKHH5ps6Bu;

	private uint OlGHHLVvNIN;

	private int jhoHH8jY3f2;

	private int qciHHO6LMDf;

	private readonly Dictionary<uint, AttackResInfo> CUWHHDhLAGb;

	private readonly Dictionary<(uint, byte, uint), OrpheusActionObservation> YQwHHJkQ40O;

	public OrpheusMechanics(CombatModel model)
	{
		CUWHHDhLAGb = new Dictionary<uint, AttackResInfo>();
		YQwHHJkQ40O = new Dictionary<(uint, byte, uint), OrpheusActionObservation>();
		LoKHH5ps6Bu = model;
	}

	public void Reset()
	{
		OlGHHLVvNIN = 0u;
		jhoHH8jY3f2 = (qciHHO6LMDf = 0);
		CUWHHDhLAGb.Clear();
		YQwHHJkQ40O.Clear();
		foreach (SpiritState item in LoKHH5ps6Bu.MySpirits.Concat(LoKHH5ps6Bu.RivalSpirits))
		{
			item.OrpheusStates = 0;
			item.OrpheusTalentAssumed = false;
			item.OrpheusModeStates = 0;
			item.OrpheusEchoEndRound = 0;
		}
	}

	public void Begin()
	{
		jhoHH8jY3f2 = LoKHH5ps6Bu.MyActiveIndex;
		qciHHO6LMDf = LoKHH5ps6Bu.RivalActiveIndex;
	}

	public void OnReplace()
	{
		JB8HHKf0xqT(LoKHH5ps6Bu.MyActiveIndex, LoKHH5ps6Bu.RivalActiveIndex);
	}

	private void JB8HHKf0xqT(int P_0, int P_1)
	{
		if (jhoHH8jY3f2 > 0 && P_0 != jhoHH8jY3f2)
		{
			SpiritState spiritState = BattleState.Find(LoKHH5ps6Bu.MySpirits, jhoHH8jY3f2);
			if (spiritState != null)
			{
				spiritState.OrpheusModeStates = 0;
				spiritState.OrpheusEchoEndRound = 0;
			}
		}
		if (qciHHO6LMDf > 0 && P_1 != qciHHO6LMDf)
		{
			SpiritState spiritState2 = BattleState.Find(LoKHH5ps6Bu.RivalSpirits, qciHHO6LMDf);
			if (spiritState2 != null)
			{
				spiritState2.OrpheusModeStates = 0;
				spiritState2.OrpheusEchoEndRound = 0;
			}
		}
		if ((jhoHH8jY3f2 > 0 && P_0 != jhoHH8jY3f2) || (qciHHO6LMDf > 0 && P_1 != qciHHO6LMDf))
		{
			foreach (SpiritState item in LoKHH5ps6Bu.MySpirits.Concat(LoKHH5ps6Bu.RivalSpirits))
			{
				ushort orpheusStates = item.OrpheusStates;
				item.OrpheusStates = (ushort)(((orpheusStates & 0x100) != 0) ? ((orpheusStates == 256) ? 256u : 257u) : 0u);
				if (item.OrpheusStates == 0)
				{
					item.OrpheusTalentAssumed = false;
				}
			}
		}
		jhoHH8jY3f2 = P_0;
		qciHHO6LMDf = P_1;
	}

	private void ObserveEcho(AttackResInfo attack, uint round, bool followup)
	{
		var state = LoKHH5ps6Bu.State;
		bool mine = attack.OffenseId == state.MyUin;
		var actor = BattleState.Find(mine ? state.MySpirits : state.RivalSpirits, attack.OffenseIndex);
		if (actor is not { Id: 3244 } || attack.IsMiss) return;
		static bool Impaired(SpiritState? pet) => pet != null &&
			(pet.Stages.Any(stage => stage < 0) || pet.Buffs.Any(buff => BuffNames.Status(buff.Id).Length > 0));
		if (followup)
		{
			if (actor.OrpheusEchoEndRound == round && Impaired(actor)) actor.OrpheusEchoEndRound++;
			return;
		}
		bool movedSecond = CUWHHDhLAGb.TryGetValue(mine ? state.RivalUin : state.MyUin, out var earlier) && earlier.SkillType == 1;
		if (movedSecond || Impaired(actor) || Impaired(state.ActiveOf(!mine))) actor.OrpheusEchoEndRound = round + 2;
	}

	public void ObserveRound(FightResult result, CombatCatalog? catalog, Action<string>? trace = null,
		Func<AttackResInfo, int, bool>? isFollowup = null)
	{
		if (result.Round < OlGHHLVvNIN)
		{
			return;
		}
		bool flag = result.Round == OlGHHLVvNIN;
		if (!flag)
		{
			CUWHHDhLAGb.Clear();
			YQwHHJkQ40O.Clear();
		}
		int order = 0;
		foreach (AttackResInfo item2 in result.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
		{
			order++;
			byte skillType = item2.SkillType;
			if (skillType >= 1 && skillType <= 4 && (item2.OffenseId == LoKHH5ps6Bu.MyUin || item2.OffenseId == LoKHH5ps6Bu.RivalUin))
			{
				bool first = CUWHHDhLAGb.TryAdd(item2.OffenseId, item2);
				if (skillType == 1 && item2.SkillId == 3455)
					ObserveEcho(item2, result.Round, !first || isFollowup?.Invoke(item2, order) == true);
			}
		}
		if (!flag)
		{
			OlGHHLVvNIN = result.Round;
			JB8HHKf0xqT(LoKHH5ps6Bu.MyActiveIndex, LoKHH5ps6Bu.RivalActiveIndex);
			Dictionary<uint, AttackResInfo> dictionary = new Dictionary<uint, AttackResInfo>();
			foreach (FightBlock block in result.Blocks)
			{
				if (block.Value is AttackResInfo { SkillType: var skillType2 } attackResInfo && skillType2 >= 1 && skillType2 <= 4 && (attackResInfo.OffenseId == LoKHH5ps6Bu.MyUin || attackResInfo.OffenseId == LoKHH5ps6Bu.RivalUin))
				{
					dictionary.TryAdd(attackResInfo.OffenseId, attackResInfo);
				}
			}
			CallbackScope22_0 P_ = new CallbackScope22_0
			{
				vdLu00TmBbL = new HashSet<(uint, int)>(),
				qJyu0EcWNeU = new Dictionary<(uint, int), int>()
			};
			Dictionary<(uint, int), int> dictionary2 = new Dictionary<(uint, int), int>();
			P_.seNu0HJeqYx = new Dictionary<(uint, int), int>();
			foreach (SpiritState mySpirit in LoKHH5ps6Bu.MySpirits)
			{
				P_.qJyu0EcWNeU[(LoKHH5ps6Bu.MyUin, mySpirit.Index)] = mySpirit.Hp;
			}
			foreach (SpiritState rivalSpirit in LoKHH5ps6Bu.RivalSpirits)
			{
				P_.qJyu0EcWNeU[(LoKHH5ps6Bu.RivalUin, rivalSpirit.Index)] = rivalSpirit.Hp;
			}
			(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
			{
				(LoKHH5ps6Bu.MyUin, LoKHH5ps6Bu.MySpirits),
				(LoKHH5ps6Bu.RivalUin, LoKHH5ps6Bu.RivalSpirits)
			};
			for (int num = 0; num < array.Length; num++)
			{
				(uint, List<SpiritState>) tuple = array[num];
				var (item, _) = tuple;
				foreach (SpiritState item3 in tuple.Item2)
				{
					dictionary2[(item, item3.Index)] = item3.Shield;
					P_.seNu0HJeqYx[(item, item3.Index)] = item3.Stages[2];
				}
			}
			{
				foreach (FightBlock block2 in result.Blocks)
				{
					if (!(block2.Value is BuffAffect buffAffect))
					{
						if (!(block2.Value is AttackResInfo attackResInfo2))
						{
							continue;
						}
						JB8HHKf0xqT(B43HHoppP8L(attackResInfo2, LoKHH5ps6Bu.MyUin, jhoHH8jY3f2), B43HHoppP8L(attackResInfo2, LoKHH5ps6Bu.RivalUin, qciHHO6LMDf));
						bool flag2 = attackResInfo2.OffenseId == LoKHH5ps6Bu.MyUin;
						bool flag3 = flag2 || attackResInfo2.OffenseId == LoKHH5ps6Bu.RivalUin;
						SpiritState spiritState = ((!flag3) ? null : BattleState.Find(flag2 ? LoKHH5ps6Bu.MySpirits : LoKHH5ps6Bu.RivalSpirits, attackResInfo2.OffenseIndex));
						SpiritState spiritState2 = (flag3 ? BattleState.Find(flag2 ? LoKHH5ps6Bu.RivalSpirits : LoKHH5ps6Bu.MySpirits, flag2 ? qciHHO6LMDf : jhoHH8jY3f2) : null);
						AttackResInfo value;
						bool flag4 = dictionary.TryGetValue(attackResInfo2.OffenseId, out value) && value == attackResInfo2 && attackResInfo2.SkillType == 1;
						bool flag5 = spiritState != null;
						if (flag5)
						{
							byte skillType3 = attackResInfo2.SkillType;
							bool flag6 = ((skillType3 == 1 || skillType3 == 5) ? true : false);
							flag5 = flag6;
						}
						if (flag5 && (flag4 || attackResInfo2.AttackAffects.Count > 0))
						{
							(uint, int) key = (attackResInfo2.OffenseId, attackResInfo2.OffenseIndex);
							dictionary2.TryGetValue(key, out var value2);
							P_.seNu0HJeqYx.TryGetValue(key, out var value3);
							uint key2 = (flag2 ? LoKHH5ps6Bu.RivalUin : LoKHH5ps6Bu.MyUin);
							dictionary.TryGetValue(key2, out var _);
							pIbHHPaLxDL(spiritState, attackResInfo2, catalog, value2, value3, result.Round, trace);
						}
						if (flag3)
						{
							dictionary2[(attackResInfo2.OffenseId, attackResInfo2.OffenseIndex)] = attackResInfo2.MyProxy;
							if (spiritState2 != null)
							{
								dictionary2[(flag2 ? LoKHH5ps6Bu.RivalUin : LoKHH5ps6Bu.MyUin, spiritState2.Index)] = attackResInfo2.OtherProxy;
							}
						}
						bool flag7 = spiritState != null && spiritState.TalentId == 0 && !flag2 && spiritState.Id == 3244;
						bool flag8 = flag4 && (BloodRules.HasAwakenedTalent(spiritState, 95) || flag7);
						bool flag9 = attackResInfo2.SkillId == 3454 && (attackResInfo2.SkillType == 1 || attackResInfo2.SkillType == 5) && (flag4 || attackResInfo2.AttackAffects.Count > 0) && !P_.vdLu00TmBbL.Contains((attackResInfo2.OffenseId, attackResInfo2.OffenseIndex));
						if (spiritState != null && spiritState2 != null && (flag8 || flag9))
						{
							int? num2 = 0;
							if (flag8)
							{
								uint key3 = (flag2 ? LoKHH5ps6Bu.RivalUin : LoKHH5ps6Bu.MyUin);
								CombatSkill combatSkill = catalog?.Skill(attackResInfo2.SkillId);
								AttackResInfo value5;
								bool flag10 = dictionary.TryGetValue(key3, out value5);
								CombatSkill combatSkill2 = ((!flag10 || value5.SkillType != 1) ? null : catalog?.Skill(value5.SkillId));
								int? num3;
								if (flag10 && value5.SkillType != 1)
								{
									num3 = 0;
								}
								else
								{
									int? num4 = ((combatSkill == null || combatSkill2 == null) ? ((int?)null) : new int?(Math.Abs(combatSkill.Speed - combatSkill2.Speed) switch
									{
										0 => 2, 
										1 => 1, 
										_ => 0, 
									}));
									int? num5 = num4;
									num3 = num5;
								}
								num2 = num3;
							}
							ushort orpheusStates = spiritState2.OrpheusStates;
							spiritState2.OrpheusStates = WIQHHSnKjlf(orpheusStates, spiritState2.Index, flag8, num2, flag9, attackResInfo2.IsMiss);
							if (flag8 && flag7)
							{
								spiritState2.OrpheusTalentAssumed = true;
							}
							trace?.Invoke($"orpheus round={result.Round} side={(flag2 ? "my" : "rival")} target={spiritState2.Index} skill={attackResInfo2.SkillId} states={orpheusStates:X3}->{spiritState2.OrpheusStates:X3} bonus={num2?.ToString() ?? "unknown"}");
						}
						foreach (AttackAffect attackAffect in attackResInfo2.AttackAffects)
						{
							i9PHHccEanU(attackAffect.Id, attackAffect.Index, attackAffect.HpVar, ref P_);
							P8bHHxUjf3p(attackAffect.Id, attackAffect.Index, attackAffect.ProVars.Ma, ref P_);
							if (!attackAffect.HasAllHp)
							{
								continue;
							}
							for (int num6 = 0; num6 < attackAffect.AllSpiritsHp.Count && num6 < 6; num6++)
							{
								(uint, int) tuple3 = (attackAffect.Id, num6 + 1);
								if (P_.qJyu0EcWNeU.TryGetValue(tuple3, out var value6) && attackAffect.AllSpiritsHp[num6] < value6)
								{
									P_.vdLu00TmBbL.Add(tuple3);
								}
								P_.qJyu0EcWNeU[tuple3] = attackAffect.AllSpiritsHp[num6];
							}
						}
					}
					else
					{
						i9PHHccEanU(buffAffect.Id, buffAffect.Index, buffAffect.HpVar, ref P_);
						P8bHHxUjf3p(buffAffect.Id, buffAffect.Index, buffAffect.ProVars.Ma, ref P_);
						BuffAffect other = buffAffect.Other;
						if (other != null)
						{
							i9PHHccEanU(other.Id, other.Index, other.HpVar, ref P_);
							P8bHHxUjf3p(other.Id, other.Index, other.ProVars.Ma, ref P_);
						}
					}
				}
				return;
			}
		}
		foreach (AttackResInfo item4 in result.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
		{
			SpiritState spiritState3 = BattleState.Find((item4.OffenseId == LoKHH5ps6Bu.MyUin) ? LoKHH5ps6Bu.MySpirits : LoKHH5ps6Bu.RivalSpirits, item4.OffenseIndex);
			if (spiritState3 != null && YQwHHJkQ40O.ContainsKey((item4.OffenseId, item4.OffenseIndex, item4.SkillId)))
			{
				pIbHHPaLxDL(spiritState3, item4, catalog, spiritState3.Shield, spiritState3.Stages[2], result.Round, trace);
			}
		}
		KITHHG1Wr0W(catalog, result.Round, trace);
	}

	private void pIbHHPaLxDL(SpiritState P_0, AttackResInfo P_1, CombatCatalog? cat, int P_3, int P_4, uint P_5, Action<string>? trace)
	{
		CallbackScope23_0 CS_0024_003C_003E8__locals13 = new CallbackScope23_0();
		CS_0024_003C_003E8__locals13.Webu0KnLRLh = P_1;
		uint skillId = CS_0024_003C_003E8__locals13.Webu0KnLRLh.SkillId;
		bool flag = skillId - 3452 <= 1;
		bool flag2 = !flag;
		if (!flag2)
		{
			byte skillType = CS_0024_003C_003E8__locals13.Webu0KnLRLh.SkillType;
			bool flag3 = ((skillType == 1 || skillType == 5) ? true : false);
			flag2 = !flag3;
		}
		if (flag2 || CS_0024_003C_003E8__locals13.Webu0KnLRLh.OffenseIndex != ((CS_0024_003C_003E8__locals13.Webu0KnLRLh.OffenseId == LoKHH5ps6Bu.MyUin) ? jhoHH8jY3f2 : qciHHO6LMDf))
		{
			return;
		}
		(uint, byte, uint) key = (CS_0024_003C_003E8__locals13.Webu0KnLRLh.OffenseId, CS_0024_003C_003E8__locals13.Webu0KnLRLh.OffenseIndex, CS_0024_003C_003E8__locals13.Webu0KnLRLh.SkillId);
		if (!YQwHHJkQ40O.TryGetValue(key, out var value))
		{
			Dictionary<(uint, byte, uint), OrpheusActionObservation> yQwHHJkQ40O = YQwHHJkQ40O;
			value = (yQwHHJkQ40O[key] = new OrpheusActionObservation
			{
				LUVuHjmQUR4 = P_0,
				N7ZuHZtBY85 = CS_0024_003C_003E8__locals13.Webu0KnLRLh,
				R1IuHUGrmEv = P_0.OrpheusModeStates,
				mMEuHmFZwNV = P_3,
				zJMuHtdMajH = P_4,
				Hw7uHCISdgA = P_3
			});
		}
		value.Hw7uHCISdgA = Math.Max(value.Hw7uHCISdgA, CS_0024_003C_003E8__locals13.Webu0KnLRLh.MyProxy);
		foreach (AttackAffect item in CS_0024_003C_003E8__locals13.Webu0KnLRLh.AttackAffects.Where((AttackAffect a) => a.Id == CS_0024_003C_003E8__locals13.Webu0KnLRLh.OffenseId && a.Index == CS_0024_003C_003E8__locals13.Webu0KnLRLh.OffenseIndex))
		{
			if (value.zTUuHhVUJOl.Add(JsonSerializer.Serialize(new { item.Id, item.Index, item.ProVars })))
			{
				value.xfPuHwj8v64 += item.ProVars.Ma;
			}
		}
		KITHHG1Wr0W(cat, P_5, trace);
	}

	private void KITHHG1Wr0W(CombatCatalog? P_0, uint P_1, Action<string>? trace)
	{
		foreach (OrpheusActionObservation value2 in YQwHHJkQ40O.Values)
		{
			AttackResInfo n7ZuHZtBY = value2.N7ZuHZtBY85;
			if (n7ZuHZtBY.OffenseIndex == ((n7ZuHZtBY.OffenseId == LoKHH5ps6Bu.MyUin) ? jhoHH8jY3f2 : qciHHO6LMDf))
			{
				AttackResInfo attackResInfo = new AttackResInfo
				{
					OffenseId = n7ZuHZtBY.OffenseId,
					OffenseIndex = n7ZuHZtBY.OffenseIndex,
					SkillId = n7ZuHZtBY.SkillId,
					SkillType = n7ZuHZtBY.SkillType,
					MyProxy = (ushort)value2.Hw7uHCISdgA,
					IsMiss = n7ZuHZtBY.IsMiss
				};
				if (value2.zTUuHhVUJOl.Count > 0)
				{
					attackResInfo.AttackAffects.Add(new AttackAffect
					{
						Id = n7ZuHZtBY.OffenseId,
						Index = n7ZuHZtBY.OffenseIndex,
						ProVars = new SpiritProps(0, 0, (sbyte)Math.Clamp(value2.xfPuHwj8v64, -12, 12), 0, 0, 0, 0, 0)
					});
				}
				value2.LUVuHjmQUR4.OrpheusModeStates = value2.R1IuHUGrmEv;
				CUWHHDhLAGb.TryGetValue((n7ZuHZtBY.OffenseId == LoKHH5ps6Bu.MyUin) ? LoKHH5ps6Bu.RivalUin : LoKHH5ps6Bu.MyUin, out var value);
				rAdHH6uc09O(value2.LUVuHjmQUR4, attackResInfo, value, P_0, value2.mMEuHmFZwNV, value2.zJMuHtdMajH, P_1, trace);
			}
		}
	}

	private static void rAdHH6uc09O(SpiritState P_0, AttackResInfo P_1, AttackResInfo? enemy, CombatCatalog? catalog, int P_4, int P_5, uint P_6, Action<string>? trace)
	{
		CallbackScope25_0 CS_0024_003C_003E8__locals12 = new CallbackScope25_0();
		CS_0024_003C_003E8__locals12.gB6u06tUJK6 = P_1;
		uint skillId = CS_0024_003C_003E8__locals12.gB6u06tUJK6.SkillId;
		if (skillId - 3452 > 1)
		{
			return;
		}
		byte b = (byte)(P_0.OrpheusModeStates & 7);
		int num = ((b == 0) ? 1 : b);
		byte b2 = (byte)num;
		byte b4;
		if (CS_0024_003C_003E8__locals12.gB6u06tUJK6.SkillId == 3452)
		{
			int num2 = CS_0024_003C_003E8__locals12.gB6u06tUJK6.AttackAffects.Where((AttackAffect a) => a.Id == CS_0024_003C_003E8__locals12.gB6u06tUJK6.OffenseId && a.Index == CS_0024_003C_003E8__locals12.gB6u06tUJK6.OffenseIndex).Sum((AttackAffect a) => a.ProVars.Ma);
			bool flag = Math.Clamp(P_5 + num2, -6, 6) > Math.Max(0, P_5);
			bool flag2 = CS_0024_003C_003E8__locals12.gB6u06tUJK6.MyProxy - P_4 >= 100;
			byte b3 = (byte)((flag2 && !flag) ? 2 : ((!flag || flag2) ? 6 : 4));
			if (CS_0024_003C_003E8__locals12.gB6u06tUJK6.AttackAffects.Count == 0 && !flag2 && !flag)
			{
				b3 |= 1;
			}
			b4 = (byte)(b2 & 6);
			if ((b2 & 1) != 0)
			{
				b4 |= b3;
			}
		}
		else
		{
			int? num3 = ((enemy != null && enemy.SkillType != 1) ? new int?(0) : ((enemy == null) ? ((int?)null) : catalog?.Skill(enemy.SkillId)?.DamageType));
			int? num4 = num3;
			b4 = (byte)(b2 & 1);
			byte[] array = new byte[2] { 2, 4 };
			foreach (byte b5 in array)
			{
				if ((b2 & b5) != 0)
				{
					if (!num4.HasValue)
					{
						b4 |= (byte)(1 | b5);
						continue;
					}
					bool flag3 = (b5 == 2 && num4 == 2) || (b5 == 4 && num4 == 1);
					b4 = (byte)(b4 | (flag3 ? 1 : b5));
				}
			}
		}
		if (CS_0024_003C_003E8__locals12.gB6u06tUJK6.IsMiss)
		{
			b4 |= b2;
		}
		P_0.OrpheusModeStates = (byte)((b4 != 1) ? b4 : 0);
		int num6 = ((CS_0024_003C_003E8__locals12.gB6u06tUJK6.SkillId == 3453 && !CS_0024_003C_003E8__locals12.gB6u06tUJK6.IsMiss) ? 1 : 0);
		bool flag4 = (byte)num6 != 0;
		if (flag4)
		{
			bool flag5 = ((b == 2 || b == 4) ? true : false);
			flag4 = flag5;
		}
		if (flag4 && P_0.OrpheusModeStates == 0)
		{
			P_0.RemoveGuard(3452u);
			trace?.Invoke($"guard-terminated skill={3452u} by={3453u} round={P_6} caster={P_0.Index}");
		}
		if (P_0.OrpheusModeStates != b)
		{
			trace?.Invoke($"orpheus-mode round={P_6} caster={P_0.Index} skill={CS_0024_003C_003E8__locals12.gB6u06tUJK6.SkillId} states={b}->{P_0.OrpheusModeStates}");
		}
	}

	public static Readout? DescribeMode(SpiritState spirit)
	{
		byte b = (byte)(spirit.OrpheusModeStates & 7);
		if ((uint)b <= 1u)
		{
			return null;
		}
		switch (b)
		{
		case 2:
			return new Readout("yidiao", "", "移调（推算）\n本次在场保持，对手换宠不清除。\n引商和弦对上魔法技能时退出；自身换下也会清除。\n吐羽吟风的6回合物防加成窗口另算，不把形态按6回合自动清除。", NearLimit: false);
		case 4:
			return new Readout("zhuandiao", "", "转调（推算）\n本次在场保持，对手换宠不清除。\n引商和弦对上物理技能时退出；自身换下也会清除。\n吐羽吟风的6回合魔防加成窗口另算，不把形态按6回合自动清除。", NearLimit: false);
		default:
		{
			List<string> list = new List<string>();
			if ((b & 1) != 0)
			{
				list.Add("无形态");
			}
			if ((b & 2) != 0)
			{
				list.Add("移调");
			}
			if ((b & 4) != 0)
			{
				list.Add("转调");
			}
			return new Readout(((b & 2) != 0) ? "yidiao" : "zhuandiao", "?", "移调 / 转调待确认（推算）\n可能为：" + string.Join("、", list) + "。\n形态互斥，结算未能区分时保留可能状态。", NearLimit: false);
		}
		}
	}

	private static int B43HHoppP8L(AttackResInfo P_0, uint P_1, int P_2)
	{
		if (P_0.OffenseId != P_1 || P_0.OffenseIndex <= 0)
		{
			if (P_0.DefenseId != P_1 || P_0.DefenseIndex <= 0)
			{
				return P_2;
			}
			return P_0.DefenseIndex;
		}
		return P_0.OffenseIndex;
	}

	private static int VB9HHMlQwfX(int P_0, int P_1)
	{
		if (P_0 >= 8)
		{
			return 8;
		}
		P_0++;
		if (P_0 > 5 || P_1 > 5)
		{
			return P_0;
		}
		return P_0 + 1;
	}

	private static ushort WIQHHSnKjlf(ushort P_0, int P_1, bool P_2, int? P_3, bool P_4, bool P_5)
	{
		P_0 &= 0x1FF;
		if (P_0 == 0)
		{
			P_0 = 1;
		}
		CallbackScope29_0 P_6 = new CallbackScope29_0
		{
			qifu0o5SO5J = 0
		};
		int num = 0;
		do
		{
			if ((P_0 & (1 << num)) != 0)
			{
				if (num == 8)
				{
					A7iHHrRMiAQ(8, ref P_6);
				}
				else
				{
					for (int i = P_3.GetValueOrDefault(); i <= (P_3 ?? 2); i++)
					{
						int num2 = ((P_2 && num == 0) ? P_1 : 0);
						int num3 = P_2 ? (num == 0 ? num2 : i) : 0;
						if (!P_4 || P_5)
						{
							A7iHHrRMiAQ(num + num3, ref P_6);
						}
						if (P_4)
						{
							A7iHHrRMiAQ(VB9HHMlQwfX(num, num2) + num3, ref P_6);
						}
					}
				}
			}
			num++;
		}
		while (num <= 8);
		if (P_6.qifu0o5SO5J != 1)
		{
			return P_6.qifu0o5SO5J;
		}
		return 0;
	}

	public static Readout? Describe(SpiritState spirit)
	{
		CallbackScope31_0 CS_0024_003C_003E8__locals9 = new CallbackScope31_0();
		CS_0024_003C_003E8__locals9.HZku0S4crBx = (ushort)(spirit.OrpheusStates & 0x1FF);
		ushort num = CS_0024_003C_003E8__locals9.HZku0S4crBx;
		if ((uint)num <= 1u)
		{
			return null;
		}
		string text = (spirit.OrpheusTalentAssumed ? "\n敌方血脉未公开，按羽换宫移已觉醒推算。" : "");
		if (CS_0024_003C_003E8__locals9.HZku0S4crBx == 256)
		{
			return new Readout("orpheus_concerto", "✓", "协奏（推算）\n已由满 8 层音阶转化，本局换宠后仍保留。\n觉醒羽换宫移的俄尔普斯与此目标对战：精力回复效果 +10%，威力伤害 +50%。\n使用对敌主动技能时，删除对手全技能各 1PP，回复自身其他技能各 1PP。" + text, NearLimit: false);
		}
		int[] array = (from n in Enumerable.Range(0, 8)
			where (CS_0024_003C_003E8__locals9.HZku0S4crBx & (1 << n)) != 0
			select n).ToArray();
		if ((CS_0024_003C_003E8__locals9.HZku0S4crBx & 0x100) == 0 && array.Length == 1)
		{
			int num2 = array[0];
			return new Readout("orpheus_scale", num2.ToString(), $"音阶 {num2}/8（推算）\n再叠 {8 - num2} 层转为协奏；任意一方换下会清除音阶。" + "\n双方主动技能基础先手差 0 / 1 时，血脉额外赋予 2 / 1 层；流徵揄袂还可另行加层。" + text, num2 >= 6);
		}
		List<string> list = array.Select((int n) => (n != 0) ? $"音阶 {n} 层" : "无音阶").ToList();
		if ((CS_0024_003C_003E8__locals9.HZku0S4crBx & 0x100) != 0)
		{
			list.Add("协奏");
		}
		object obj = (((CS_0024_003C_003E8__locals9.HZku0S4crBx & 0x100) != 0) ? "音阶 / 协奏待确认" : "音阶层数待确认");
		string text2 = (string)obj;
		string text3 = PetSlotListFormatter.gKtgCpeKWUS(array);
		string summary = ((array.Length == 0) ? "" : ("音阶" + PetSlotListFormatter.tXVgCTWAK91(array, 8))) + (((CS_0024_003C_003E8__locals9.HZku0S4crBx & 0x100) != 0) ? (((array.Length == 0) ? "" : "或") + "协奏") : "");
		return new Readout("orpheus_scale", text3 + (((CS_0024_003C_003E8__locals9.HZku0S4crBx & 0x100) != 0) ? "或协奏" : ""), text2 + "（推算）\n可能为：" + string.Join("、", list) + "。\n结算信息不足时保留可能状态，不显示确定层数。" + text, NearLimit: false, summary);
	}

	[CompilerGenerated]
	internal static void P8bHHxUjf3p(uint P_0, int P_1, int P_2, ref CallbackScope22_0 P_3)
	{
		(uint, int) key = (P_0, P_1);
		P_3.seNu0HJeqYx.TryGetValue(key, out var value);
		P_3.seNu0HJeqYx[key] = Math.Clamp(value + P_2, -6, 6);
	}

	[CompilerGenerated]
	internal static void i9PHHccEanU(uint P_0, int P_1, HpVar P_2, ref CallbackScope22_0 P_3)
	{
		if (P_2.HpV < 0)
		{
			P_3.vdLu00TmBbL.Add((P_0, P_1));
		}
		if (P_2.HitTimes > 0 || P_2.HpV != 0)
		{
			P_3.qJyu0EcWNeU[(P_0, P_1)] = P_2.HpLeft;
		}
	}

	[CompilerGenerated]
	internal static void A7iHHrRMiAQ(int P_0, ref CallbackScope29_0 P_1)
	{
		P_1.qifu0o5SO5J |= (ushort)(1 << Math.Clamp(P_0, 0, 8));
	}
}
