using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class FlightDanceMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint XBhEm5nUUgn = P_0;

		[CompilerGenerated]
		private byte JCpEmLPKFR5 = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint SoFEmoWUAnR()
		{
			return XBhEm5nUUgn;
		}

		[SpecialName]
		[CompilerGenerated]
		public void D2BEmMjyYfG(uint P_0)
		{
			XBhEm5nUUgn = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte pAcEmxNQGIg()
		{
			return JCpEmLPKFR5;
		}

		[SpecialName]
		[CompilerGenerated]
		public void QVoEmcTAOQ0(byte P_0)
		{
			JCpEmLPKFR5 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (KhFEmG4QxcX(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool KhFEmG4QxcX(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(SoFEmoWUAnR().ToString());
			P_0.Append(", Index = ");
			P_0.Append(pAcEmxNQGIg().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Pet P_0, Pet P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Pet P_0, Pet P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<uint>.Default.GetHashCode(XBhEm5nUUgn) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(JCpEmLPKFR5);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Pet)
			{
				return Equals((Pet)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Pet P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(XBhEm5nUUgn, P_0.XBhEm5nUUgn))
			{
				return EqualityComparer<byte>.Default.Equals(JCpEmLPKFR5, P_0.JCpEmLPKFR5);
			}
			return false;
		}

		[CompilerGenerated]
		public void suTEm6Svb3w(out uint P_0, out byte P_1)
		{
			P_0 = SoFEmoWUAnR();
			P_1 = pAcEmxNQGIg();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class DanceObservationState
	{
		public int TrFEmOMvCl2;

		public int i6JEmD41foL;

		public int terEmJ8PTqn;

		public bool WnPEmdeepBR;

		public bool XueEmYZl3Di;

		public bool hYLEm4WLuor;

		public uint v2iEme9C88J;

		static DanceObservationState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope43_0
	{
		public bool Fu4Em34OZnv;
	}

	[CompilerGenerated]
	private CombatModel lWCgpxhtqia;

	[CompilerGenerated]
	private ContinuationMechanics VhRgpcLmjKK;

	public const uint Saint = 2675u;

	public const uint Insect = 3141u;

	public const uint Sky = 2150u;

	public const uint Moon = 2151u;

	public const uint Fire = 2152u;

	public const uint Dance = 3188u;

	public const uint BreakDance = 3189u;

	public const string FlightKey = "flight-dance/flight";

	public const string DanceKey = "flight-dance/dance";

	private readonly Dictionary<Pet, DanceObservationState> dy6gprumnup;

	private readonly Dictionary<uint, byte> Y4Hgp5CV4kg;

	private readonly Dictionary<Pet, int> Ib3gpLxvvh2;

	private readonly HashSet<Pet> ccRgp8yJwax;

	private readonly Dictionary<(Pet, uint), Pet> e4rgpOovtl1;

	private readonly HashSet<(Pet, uint)> CdagpD79926;

	private readonly Dictionary<Pet, bool> H2LgpJIHuK5;

	private uint dbWgpdJDpRa;

	private bool Y3wgpYHeGDj;

	private bool Jylgp4HsZWe;

	public FlightDanceMechanics(CombatModel model, ContinuationMechanics continuations)
	{
		lWCgpxhtqia = model;
		VhRgpcLmjKK = continuations;
		dy6gprumnup = new Dictionary<Pet, DanceObservationState>();
		Y4Hgp5CV4kg = new Dictionary<uint, byte>();
		Ib3gpLxvvh2 = new Dictionary<Pet, int>();
		ccRgp8yJwax = new HashSet<Pet>();
		e4rgpOovtl1 = new Dictionary<(Pet, uint), Pet>();
		CdagpD79926 = new HashSet<(Pet, uint)>();
		H2LgpJIHuK5 = new Dictionary<Pet, bool>();
	}

	private bool Po6gks8ajjU(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != lWCgpxhtqia.MyUin)
			{
				return P_0 == lWCgpxhtqia.RivalUin;
			}
			return true;
		}
		return false;
	}

	private SpiritState? ieOgkT31OLX(Pet P_0)
	{
		if (Po6gks8ajjU(P_0.SoFEmoWUAnR()))
		{
			return BattleState.Find((P_0.SoFEmoWUAnR() == lWCgpxhtqia.MyUin) ? lWCgpxhtqia.MySpirits : lWCgpxhtqia.RivalSpirits, P_0.pAcEmxNQGIg());
		}
		return null;
	}

	private IEnumerable<(Pet, SpiritState)> YjUgkAgFe6y()
	{
		return lWCgpxhtqia.MySpirits.Select((SpiritState P_0) => (new Pet(lWCgpxhtqia.MyUin, (byte)P_0.Index), P_0: P_0)).Concat(lWCgpxhtqia.RivalSpirits.Select((SpiritState P_0) => (new Pet(lWCgpxhtqia.RivalUin, (byte)P_0.Index), P_0: P_0)));
	}

	private static bool A8ngk1a5KBA(SpiritState P_0)
	{
		if (P_0.Id != 2675)
		{
			return P_0.SkillIds.Any((ushort id) => (uint)id >= 2150u && (uint)id <= 2152u);
		}
		return true;
	}

	private static bool CoSgkft1G28(SpiritState P_0)
	{
		if (P_0.Id != 3141)
		{
			return ((IEnumerable<ushort>)P_0.SkillIds).Contains((ushort)3188);
		}
		return true;
	}

	private DanceObservationState kHQgkzobWR1(Pet P_0)
	{
		if (!dy6gprumnup.TryGetValue(P_0, out var value))
		{
			Dictionary<Pet, DanceObservationState> dictionary = dy6gprumnup;
			value = (dictionary[P_0] = new DanceObservationState
			{
				WnPEmdeepBR = Jylgp4HsZWe,
				XueEmYZl3Di = Jylgp4HsZWe
			});
		}
		return value;
	}

	public void Reset()
	{
		foreach (var item2 in YjUgkAgFe6y())
		{
			SpiritState item = item2.Item2;
			item.TalentDisplayMarks.Remove("flight-dance/flight");
			item.TalentDisplayMarks.Remove("flight-dance/dance");
		}
		dy6gprumnup.Clear();
		Y4Hgp5CV4kg.Clear();
		Ib3gpLxvvh2.Clear();
		ccRgp8yJwax.Clear();
		e4rgpOovtl1.Clear();
		CdagpD79926.Clear();
		H2LgpJIHuK5.Clear();
		dbWgpdJDpRa = 0u;
		Y3wgpYHeGDj = (Jylgp4HsZWe = false);
	}

	public void Begin()
	{
		Y3wgpYHeGDj = true;
		Jylgp4HsZWe = lWCgpxhtqia.Round == 0;
		Y4Hgp5CV4kg[lWCgpxhtqia.MyUin] = (byte)lWCgpxhtqia.MyActiveIndex;
		Y4Hgp5CV4kg[lWCgpxhtqia.RivalUin] = (byte)lWCgpxhtqia.RivalActiveIndex;
		foreach (var (pet, spiritState) in YjUgkAgFe6y())
		{
			Ib3gpLxvvh2[pet] = spiritState.Hp;
			if (A8ngk1a5KBA(spiritState) || CoSgkft1G28(spiritState))
			{
				kHQgkzobWR1(pet);
			}
		}
		YwEgpP0niXG();
	}

	private static void AdRgpbbFNjj(DanceObservationState P_0)
	{
		P_0.i6JEmD41foL = (P_0.terEmJ8PTqn = 0);
		P_0.v2iEme9C88J = 0u;
		P_0.XueEmYZl3Di = true;
		P_0.hYLEm4WLuor = false;
	}

	private void orZgpyQPOyx(uint P_0, byte P_1)
	{
		DanceObservationState value = null;
		bool flag = !Po6gks8ajjU(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = ieOgkT31OLX(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = Y4Hgp5CV4kg.GetValueOrDefault(P_0);
		if (valueOrDefault != P_1)
		{
			Pet pet = new Pet(P_0, valueOrDefault);
			if (dy6gprumnup.TryGetValue(pet, out value))
			{
				AdRgpbbFNjj(value);
			}
			if (valueOrDefault > 0)
			{
				ccRgp8yJwax.Add(pet);
			}
			ccRgp8yJwax.Remove(new Pet(P_0, P_1));
			Y4Hgp5CV4kg[P_0] = P_1;
		}
	}

	public void OnReplace(ReplaceSpirit change)
	{
		if (!Y3wgpYHeGDj)
		{
			Begin();
		}
		orZgpyQPOyx(change.Id, change.NewIndex);
		YwEgpP0niXG();
	}

	public bool BeginDecision(uint round)
	{
		foreach (DanceObservationState value in dy6gprumnup.Values)
		{
			if (value.hYLEm4WLuor && round > value.v2iEme9C88J + 3)
			{
				AdRgpbbFNjj(value);
			}
		}
		return YwEgpP0niXG();
	}

	private bool jUwgpgsyyus(Pet P_0)
	{
		SpiritState spiritState = ieOgkT31OLX(P_0);
		if (spiritState != null && spiritState.MaxHp > 0)
		{
			return Ib3gpLxvvh2.GetValueOrDefault(P_0, spiritState.Hp) > 0;
		}
		return true;
	}

	private static bool RFCgpHOUFw3(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any((AttackAffect f) => f.HpVar.HitTimes > 0 || f.HasAllHp || f.BuffVars.Count > 0 || f.ImmunityVars.Count > 0 || f.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0) || (!f.IsPp && f.HpVar.HpV != 0));
		}
		return true;
	}

	private void wFCgp0Efnoa(uint P_0, byte P_1, int P_2)
	{
		if (Po6gks8ajjU(P_0))
		{
			Pet key = new Pet(P_0, P_1);
			Ib3gpLxvvh2[key] = P_2;
			if (P_2 == 0 && dy6gprumnup.TryGetValue(key, out var value))
			{
				AdRgpbbFNjj(value);
			}
		}
	}

	private void La7gpE2gfFN(AttackAffect P_0)
	{
		if (P_0.HpVar.HitTimes > 0 || (!P_0.IsPp && P_0.HpVar.HpV != 0))
		{
			wFCgp0Efnoa(P_0.Id, P_0.Index, P_0.HpVar.HpLeft);
		}
		if (P_0.HasAllHp)
		{
			for (int i = 0; i < Math.Min(6, P_0.AllSpiritsHp.Count); i++)
			{
				wFCgp0Efnoa(P_0.Id, (byte)(i + 1), P_0.AllSpiritsHp[i]);
			}
		}
	}

	private void jlYgpurPkyV(BuffAffect P_0)
	{
		if (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpV != 0)
		{
			wFCgp0Efnoa(P_0.Id, P_0.Index, P_0.HpVar.HpLeft);
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			jlYgpurPkyV(other);
		}
	}

	public void ObserveRound(FightResult result, Action<string>? trace = null)
	{
		if (result.Round < dbWgpdJDpRa || result.Round < lWCgpxhtqia.Round)
		{
			return;
		}
		if (!Y3wgpYHeGDj)
		{
			Begin();
		}
		if (result.Round != dbWgpdJDpRa)
		{
			if (result.Round > dbWgpdJDpRa + 1)
			{
				Jylgp4HsZWe = false;
				foreach (DanceObservationState value3 in dy6gprumnup.Values)
				{
					value3.WnPEmdeepBR = false;
					value3.XueEmYZl3Di = false;
				}
			}
			dbWgpdJDpRa = result.Round;
			e4rgpOovtl1.Clear();
			CdagpD79926.Clear();
			H2LgpJIHuK5.Clear();
			foreach (var (key, spiritState) in YjUgkAgFe6y())
			{
				Ib3gpLxvvh2[key] = spiritState.Hp;
			}
		}
		int num = 0;
		foreach (FightBlock block in result.Blocks)
		{
			AttackResInfo? attackResInfo;
			if (!(block.Value is BuffAffect p_))
			{
				if ((attackResInfo = block.Value as AttackResInfo) is null)
				{
					continue;
				}
				num++;
				if (!Po6gks8ajjU(attackResInfo.OffenseId))
				{
					continue;
				}
				Pet pet = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				if (attackResInfo.SkillType == 2)
				{
					uint skillId = attackResInfo.SkillId;
					if (skillId >= 1 && skillId <= 6)
					{
						if (lWCgpxhtqia.pgCgvcQMYPb(attackResInfo, pet.SoFEmoWUAnR(), Y4Hgp5CV4kg.GetValueOrDefault(pet.SoFEmoWUAnR())) == attackResInfo.SkillId)
						{
							orZgpyQPOyx(pet.SoFEmoWUAnR(), (byte)attackResInfo.SkillId);
						}
						goto IL_025f;
					}
				}
				if (attackResInfo.SkillType == 4)
				{
					CombatResultInfo combatResInfo = result.CombatResInfo;
					if (combatResInfo != null && combatResInfo.Finished != 0)
					{
						break;
					}
				}
				byte skillType = attackResInfo.SkillType;
				if ((skillType == 1 || skillType == 5) ? true : false)
				{
					SpiritState spiritState2 = ieOgkT31OLX(pet);
					if (spiritState2 != null)
					{
						if (attackResInfo.SkillType == 1 && !ccRgp8yJwax.Contains(pet) && RFCgpHOUFw3(attackResInfo))
						{
							orZgpyQPOyx(pet.SoFEmoWUAnR(), pet.pAcEmxNQGIg());
						}
						int num2 = ((Y4Hgp5CV4kg.GetValueOrDefault(pet.SoFEmoWUAnR()) == pet.pAcEmxNQGIg() && jUwgpgsyyus(pet)) ? (jUwgpgsyyus(new Pet((pet.SoFEmoWUAnR() == lWCgpxhtqia.MyUin) ? lWCgpxhtqia.RivalUin : lWCgpxhtqia.MyUin, Y4Hgp5CV4kg.GetValueOrDefault((pet.SoFEmoWUAnR() == lWCgpxhtqia.MyUin) ? lWCgpxhtqia.RivalUin : lWCgpxhtqia.MyUin))) ? 1 : 0) : 0);
						Pet pet2 = new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
						if (num2 != 0 && attackResInfo.SkillType == 1)
						{
							e4rgpOovtl1.TryAdd((pet, attackResInfo.SkillId), pet2);
						}
						if (A8ngk1a5KBA(spiritState2))
						{
							uint skillId = attackResInfo.SkillId;
							if (skillId >= 2150 && skillId <= 2152 && RFCgpHOUFw3(attackResInfo) && !CombatModel.t4ggvr3bS3v(attackResInfo) && e4rgpOovtl1.TryGetValue((pet, attackResInfo.SkillId), out var value) && pet2 == value && CdagpD79926.Add((pet, attackResInfo.SkillId)))
							{
								DanceObservationState danceObservationState = kHQgkzobWR1(pet);
								danceObservationState.TrFEmOMvCl2 = (int)Math.Min(9L, (long)danceObservationState.TrFEmOMvCl2 + (long)((attackResInfo.SkillId == 2150) ? 1 : 2));
							}
						}
						if (num2 != 0 && CoSgkft1G28(spiritState2) && attackResInfo.SkillId == 3189 && RFCgpHOUFw3(attackResInfo) && !CombatModel.t4ggvr3bS3v(attackResInfo) && CdagpD79926.Add((pet, 3189u)) && dy6gprumnup.TryGetValue(pet, out var value2) && value2.hYLEm4WLuor)
						{
							AdRgpbbFNjj(value2);
						}
						if (num2 != 0 && CoSgkft1G28(spiritState2) && attackResInfo.SkillId == 3188)
						{
							tBDgpKBdbbW(pet, attackResInfo, num);
						}
					}
				}
				goto IL_025f;
			}
			jlYgpurPkyV(p_);
			continue;
			IL_025f:
			foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
			{
				La7gpE2gfFN(attackAffect);
			}
		}
		YwEgpP0niXG();
		trace?.Invoke($"flight-dance round={dbWgpdJDpRa} holders={dy6gprumnup.Count}");
	}

	private void tBDgpKBdbbW(Pet P_0, AttackResInfo P_1, int P_2)
	{
		DanceObservationState danceObservationState = kHQgkzobWR1(P_0);
		SkillCastEvent skillCastEvent = VhRgpcLmjKK.WithReadout(new SkillCastEvent(dbWgpdJDpRa, P_2, P_1.OffenseId, P_1.OffenseType, P_1.OffenseIndex, P_1.SkillId, P_1.SkillType, P_1.DefenseId, P_1.DefenseIndex, P_1.IsMiss, P_1.IsShaut, P_1.IsHurt, P_1.Weather, P_1.SuperformType, 0));
		if (skillCastEvent.IsImplicitExpiry)
		{
			AdRgpbbFNjj(danceObservationState);
			return;
		}
		if ((object)skillCastEvent != null && skillCastEvent.ImplicitContinuation)
		{
			int? implicitPhase = skillCastEvent.ImplicitPhase;
			if (implicitPhase.HasValue && implicitPhase == 4 && !skillCastEvent.ContinuationPhaseUnknown && danceObservationState.hYLEm4WLuor && danceObservationState.v2iEme9C88J + 3 == dbWgpdJDpRa && P_1.AttackAffects.Count == 0)
			{
				AdRgpbbFNjj(danceObservationState);
				CdagpD79926.Add((P_0, 3188u));
				return;
			}
		}
		if (!RFCgpHOUFw3(P_1) || CombatModel.t4ggvr3bS3v(P_1) || CdagpD79926.Contains((P_0, 3188u)))
		{
			return;
		}
		if (!skillCastEvent.ContinuationPhaseUnknown)
		{
			int? implicitPhase2 = skillCastEvent.ImplicitPhase;
			if (implicitPhase2.HasValue && implicitPhase2.GetValueOrDefault() > 0)
			{
				goto IL_01ee;
			}
		}
		if (P_1.SkillType == 5 && danceObservationState.hYLEm4WLuor && dbWgpdJDpRa >= danceObservationState.v2iEme9C88J && dbWgpdJDpRa <= danceObservationState.v2iEme9C88J + 3)
		{
			skillCastEvent = skillCastEvent with
			{
				ImplicitPhase = (int)(dbWgpdJDpRa - danceObservationState.v2iEme9C88J + 1),
				ContinuationPhaseUnknown = false
			};
		}
		goto IL_01ee;
		IL_01ee:
		H2LgpJIHuK5.TryAdd(P_0, danceObservationState.XueEmYZl3Di);
		if (!skillCastEvent.ContinuationPhaseUnknown)
		{
			int? implicitPhase3 = skillCastEvent.ImplicitPhase;
			if (implicitPhase3.HasValue)
			{
				int valueOrDefault = implicitPhase3.GetValueOrDefault();
				if (valueOrDefault > 0 && valueOrDefault <= 4)
				{
					int value = skillCastEvent.ImplicitPhase.Value;
					if (value == 1)
					{
						danceObservationState.i6JEmD41foL = 1;
						danceObservationState.XueEmYZl3Di = true;
						danceObservationState.hYLEm4WLuor = true;
						danceObservationState.v2iEme9C88J = dbWgpdJDpRa;
						danceObservationState.terEmJ8PTqn = 1;
					}
					else if (!danceObservationState.hYLEm4WLuor || value != 4)
					{
						if (!danceObservationState.hYLEm4WLuor)
						{
							return;
						}
						danceObservationState.i6JEmD41foL = Math.Min(3, danceObservationState.i6JEmD41foL + 1);
						danceObservationState.XueEmYZl3Di = H2LgpJIHuK5[P_0] && value == danceObservationState.terEmJ8PTqn + 1;
						danceObservationState.terEmJ8PTqn = value;
					}
					else
					{
						AdRgpbbFNjj(danceObservationState);
					}
					CdagpD79926.Add((P_0, 3188u));
					return;
				}
			}
		}
		if (danceObservationState.hYLEm4WLuor)
		{
			danceObservationState.XueEmYZl3Di = false;
		}
	}

	private bool YwEgpP0niXG()
	{
		CallbackScope43_0 P_ = new CallbackScope43_0
		{
			Fu4Em34OZnv = false
		};
		foreach (var (p_, p_2) in YjUgkAgFe6y())
		{
			if (A8ngk1a5KBA(p_2) || CoSgkft1G28(p_2))
			{
				DanceObservationState danceObservationState = kHQgkzobWR1(p_);
				if (A8ngk1a5KBA(p_2))
				{
					string count = danceObservationState.TrFEmOMvCl2 + (danceObservationState.WnPEmdeepBR ? "" : "+");
					string value = ((danceObservationState.TrFEmOMvCl2 >= 9) ? "已达到9层增益阈值。" : (danceObservationState.WnPEmdeepBR ? $"距9层还差{9 - danceObservationState.TrFEmOMvCl2}层。" : "记录有缺失，9层阈值尚不能确认。"));
					tftgpSXJ92T(p_2, "flight-dance/flight", new TalentDisplayMark("feitian", $"飞天层数：{(danceObservationState.WnPEmdeepBR ? "" : "至少")}{danceObservationState.TrFEmOMvCl2}\n{value}\n" + "九天揽月结算后＋1；幻火月象、月影圣火结算后各＋2。本招加成先读取加层前数值。\n9层时：九天额外一段50%伤害；幻火队友攻击威力150并取消后手闪避；月影威力＋30。\n双方换宠不清除飞天；9层封顶（9层之后不再增加）。", count, HoverOnly: true, "飞天" + (danceObservationState.WnPEmdeepBR ? "" : "≥") + danceObservationState.TrFEmOMvCl2), ref P_);
				}
				if (CoSgkft1G28(p_2))
				{
					string text = (danceObservationState.XueEmYZl3Di ? (danceObservationState.i6JEmD41foL + "/3") : "?");
					tftgpSXJ92T(p_2, "flight-dance/dance", new TalentDisplayMark("qiwu", "起舞层数：" + text + "\n凌波弄影首段先清旧标记再获得1层；前三段各＋1，上限3；第4段清除。\n自身换下清除；跳珠撼玉终止凌波时清除。虹裳蜉羽、应律和鸣读取层数，不另加层。" + (danceObservationState.XueEmYZl3Di ? "" : "\n当前连续段或历史不完整，不能显示假确定层数。"), text, HoverOnly: true, "起舞" + text), ref P_);
				}
			}
		}
		return P_.Fu4Em34OZnv;
	}

	internal (int, bool)? JMGgpGGWlyd(uint P_0, byte P_1)
	{
		if (dy6gprumnup.TryGetValue(new Pet(P_0, P_1), out var value))
		{
			return (value.TrFEmOMvCl2, value.WnPEmdeepBR);
		}
		return null;
	}

	internal (int, bool)? fmJgp62E7nn(uint P_0, byte P_1)
	{
		if (!dy6gprumnup.TryGetValue(new Pet(P_0, P_1), out var value))
		{
			return null;
		}
		return (value.i6JEmD41foL, value.XueEmYZl3Di);
	}

	[CompilerGenerated]
	private (Pet, SpiritState) Ij3gpoQ8Lb0(SpiritState P_0)
	{
		return (new Pet(lWCgpxhtqia.MyUin, (byte)P_0.Index), P_0);
	}

	[CompilerGenerated]
	private (Pet, SpiritState) LUPgpMm6BAH(SpiritState P_0)
	{
		return (new Pet(lWCgpxhtqia.RivalUin, (byte)P_0.Index), P_0);
	}

	[CompilerGenerated]
	internal static void tftgpSXJ92T(SpiritState P_0, string P_1, TalentDisplayMark P_2, ref CallbackScope43_0 P_3)
	{
		P_3.Fu4Em34OZnv |= P_0.TalentDisplayMarks.GetValueOrDefault(P_1) != P_2;
		P_0.TalentDisplayMarks[P_1] = P_2;
	}

	static FlightDanceMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
