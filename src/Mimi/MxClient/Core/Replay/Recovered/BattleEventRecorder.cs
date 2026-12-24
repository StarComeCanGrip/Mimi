using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior.Recovered;
using MxClient.Core.Combat;
using MxClient.Core.Diagnostics;

namespace MxClient.Core.Replay.Recovered;

internal sealed class BattleEventRecorder
{
	[CompilerGenerated]
	private sealed class CallbackScope20_0
	{
		public byte JgD0saRIAnU;

		public CombatModel Ik50s3obsKc;

		static CallbackScope20_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope23_0
	{
		public ReplaceSpirit NTY0slBX2qP;

		static CallbackScope23_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope28_0
	{
		public CombatModel GiI0sWiPYlR;

		static CallbackScope28_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope28_1
	{
		public int aNx0sBOC5OG;

		public CallbackScope28_0 OLH0sjpi6kS;

		static CallbackScope28_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static int t3GgStLmuTC;

	private int ynfgSwThLNf;

	private int CjMgSC43WZw;

	private long AY6gShbWll6;

	private uint lOegSXQFKCx;

	private long? PGNgSRZMG1c;

	private long? PJ2gSQfmM7q;

	private BattlePlaybackObservation? s4mgSN4oIsE;

	private BattlePlaybackMilestones sVigS2CI59f;

	private bool dY6gS9ydB9Z;

	private bool KRPgSk8Af7N;

	private long UgfgSpv363c;

	[SpecialName]
	public bool TJTgSvvyJnN()
	{
		if (ynfgSwThLNf != 0)
		{
			return ExceptionDiagnostics.XdngxwFs8pH();
		}
		return false;
	}

	[SpecialName]
	public long uadgSjXJS4k()
	{
		return Interlocked.Read(in UgfgSpv363c);
	}

	public void uX4gS5UupNZ(CombatModel P_0, StartResponse P_1)
	{
		PGNgSRZMG1c = (PJ2gSQfmM7q = null);
		s4mgSN4oIsE = null;
		sVigS2CI59f = (BattlePlaybackMilestones)0;
		dY6gS9ydB9Z = false;
		KRPgSk8Af7N = false;
		Interlocked.Exchange(ref UgfgSpv363c, 0L);
		if (ExceptionDiagnostics.XdngxwFs8pH())
		{
			try
			{
				ynfgSwThLNf = Interlocked.Increment(ref t3GgStLmuTC);
				AY6gShbWll6 = Environment.TickCount64;
				CjMgSC43WZw = P_1.CombatType;
				ExceptionDiagnostics.neggxWHy6IB("battle_start", ExceptionDiagnostics.SFPgxqJyY4E(("match", ynfgSwThLNf), ("combatType", P_1.CombatType), ("mine", xOSgS3qTyHF(P_0.MySpirits)), ("rival", xOSgS3qTyHF(P_0.RivalSpirits)), ("mineVisual", BswgSVqQO1K(P_1.MyInfo)), ("rivalVisual", BswgSVqQO1K(P_1.RivalInfo))));
			}
			catch
			{
			}
		}
	}

	public static void n7agSLBl7N8(int P_0)
	{
		if (ExceptionDiagnostics.XdngxwFs8pH())
		{
			try
			{
				ExceptionDiagnostics.neggxWHy6IB("battle_start_refused", ExceptionDiagnostics.SFPgxqJyY4E(("code", P_0)));
			}
			catch
			{
			}
		}
	}

	public static void qL4gS8VNKHY(bool P_0, int P_1)
	{
		if (ExceptionDiagnostics.XdngxwFs8pH())
		{
			ExceptionDiagnostics.neggxWHy6IB("battle_start_empty_ack", ExceptionDiagnostics.SFPgxqJyY4E(("inBattle", P_0), ("bodyLength", P_1)));
		}
	}

	public void BIpgSOgEaWg(CombatModel P_0, byte P_1, uint P_2)
	{
		CallbackScope20_0 CS_0024_003C_003E8__locals8 = new CallbackScope20_0();
		CS_0024_003C_003E8__locals8.JgD0saRIAnU = P_1;
		CS_0024_003C_003E8__locals8.Ik50s3obsKc = P_0;
		bool flag = !TJTgSvvyJnN();
		if (!flag)
		{
			bool flag2 = ((P_2 > 65535 || P_2 == 0) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		try
		{
			SpiritState spiritState = CS_0024_003C_003E8__locals8.Ik50s3obsKc.MySpirits.FirstOrDefault((SpiritState s) => s.Index == ((CS_0024_003C_003E8__locals8.JgD0saRIAnU == 0) ? CS_0024_003C_003E8__locals8.Ik50s3obsKc.MyActiveIndex : CS_0024_003C_003E8__locals8.JgD0saRIAnU));
			ExceptionDiagnostics.neggxWHy6IB("battle_skill", ExceptionDiagnostics.SFPgxqJyY4E(("match", ynfgSwThLNf), ("elapsedMs", fDDgSUU0FXk()), ("round", CS_0024_003C_003E8__locals8.Ik50s3obsKc.Round), ("index", CS_0024_003C_003E8__locals8.JgD0saRIAnU), ("skill", P_2), ("pp", (spiritState == null) ? null : juagSIC419r(spiritState.Pps))));
		}
		catch
		{
		}
	}

	public void AhLgSDL2DLM(CombatModel P_0, Dictionary<string, object?> fields)
	{
		if (!ExceptionDiagnostics.XdngxwFs8pH())
		{
			return;
		}
		try
		{
			fields["match"] = ynfgSwThLNf;
			fields["round"] = P_0.Round;
			fields["elapsedMs"] = ((ynfgSwThLNf == 0) ? null : ((object)fDDgSUU0FXk()));
			ExceptionDiagnostics.neggxWHy6IB("battle_emergency", fields);
		}
		catch
		{
		}
	}

	public void aDKgSJltmO3(CombatModel P_0, int P_1, FightAck? ack, bool P_3)
	{
		if (!TJTgSvvyJnN() || (P_1 == 0 && ack?.ReqType != 1))
		{
			return;
		}
		try
		{
			ExceptionDiagnostics.neggxWHy6IB("battle_action_ack", ExceptionDiagnostics.SFPgxqJyY4E(("match", ynfgSwThLNf), ("elapsedMs", fDDgSUU0FXk()), ("round", P_0.Round), ("code", P_1), ("index", ack?.SpiritIndex), ("skillSlot", ack?.SkillIndex), ("ppLeft", ack?.PpLeft), ("applied", P_3)));
		}
		catch
		{
		}
	}

	public void FIJgSdCg171(CombatModel P_0, ReplaceSpirit P_1)
	{
		CallbackScope23_0 CS_0024_003C_003E8__locals5 = new CallbackScope23_0();
		CS_0024_003C_003E8__locals5.NTY0slBX2qP = P_1;
		if (!TJTgSvvyJnN())
		{
			return;
		}
		try
		{
			int num = KuxgSa2GpWJ(P_0, CS_0024_003C_003E8__locals5.NTY0slBX2qP.Id);
			List<SpiritState> source = ((num == 1) ? P_0.MySpirits : P_0.RivalSpirits);
			ExceptionDiagnostics.neggxWHy6IB("battle_swap", ExceptionDiagnostics.SFPgxqJyY4E(("match", ynfgSwThLNf), ("elapsedMs", fDDgSUU0FXk()), ("round", P_0.Round), ("side", num), ("from", CS_0024_003C_003E8__locals5.NTY0slBX2qP.OldIndex), ("to", CS_0024_003C_003E8__locals5.NTY0slBX2qP.NewIndex), ("spirit", (num == 0) ? null : source.Where((SpiritState s) => s.Index == CS_0024_003C_003E8__locals5.NTY0slBX2qP.NewIndex).Select(hFMgSl6yJsT).FirstOrDefault())));
		}
		catch
		{
		}
	}

	public void OVogSYvYLeA(long P_0)
	{
		long? pGNgSRZMG1c = PGNgSRZMG1c;
		if (pGNgSRZMG1c.HasValue)
		{
			PJ2gSQfmM7q.GetValueOrDefault();
			if (!PJ2gSQfmM7q.HasValue)
			{
				PJ2gSQfmM7q = P_0;
			}
		}
	}

	public void NyPgS4hSI2Z(BattlePlaybackMilestones P_0, long P_1, long? P_2 = null)
	{
		if (!TJTgSvvyJnN() || dY6gS9ydB9Z || (sVigS2CI59f & P_0) != 0)
		{
			return;
		}
		sVigS2CI59f |= P_0;
		if (P_0 == BattlePlaybackMilestones.ResourceSent)
		{
			Interlocked.Exchange(ref UgfgSpv363c, P_1);
		}
		try
		{
			ExceptionDiagnostics.neggxWHy6IB("battle_opening", ExceptionDiagnostics.SFPgxqJyY4E(("match", ynfgSwThLNf), ("elapsedMs", P_1 - AY6gShbWll6), ("step", P_0.ToString()), ("code", P_2)));
		}
		catch
		{
		}
	}

	public BattlePlaybackObservation? pBjgSejgu5t(long P_0)
	{
		long? pGNgSRZMG1c = PGNgSRZMG1c;
		if (pGNgSRZMG1c.HasValue)
		{
			long valueOrDefault = pGNgSRZMG1c.GetValueOrDefault();
			if (P_0 - valueOrDefault >= 15000)
			{
				return new BattlePlaybackObservation(ynfgSwThLNf, lOegSXQFKCx, valueOrDefault, PJ2gSQfmM7q, null);
			}
		}
		BattlePlaybackObservation? battlePlaybackObservation = s4mgSN4oIsE;
		if (battlePlaybackObservation.HasValue)
		{
			pGNgSRZMG1c = battlePlaybackObservation.GetValueOrDefault().IuZgSEAwLGm();
			if (pGNgSRZMG1c.HasValue)
			{
				long valueOrDefault2 = pGNgSRZMG1c.GetValueOrDefault();
				if (P_0 - valueOrDefault2 <= 60000)
				{
					return s4mgSN4oIsE;
				}
			}
		}
		return null;
	}

	public void eUbgSiAFfVl(long P_0)
	{
		long? pGNgSRZMG1c = PGNgSRZMG1c;
		if (!pGNgSRZMG1c.HasValue)
		{
			return;
		}
		long valueOrDefault = pGNgSRZMG1c.GetValueOrDefault();
		PGNgSRZMG1c = null;
		long? pJ2gSQfmM7q = PJ2gSQfmM7q;
		PJ2gSQfmM7q = null;
		long num = P_0 - valueOrDefault;
		if (num < 15000 || !TJTgSvvyJnN())
		{
			return;
		}
		s4mgSN4oIsE = new BattlePlaybackObservation(ynfgSwThLNf, lOegSXQFKCx, valueOrDefault, pJ2gSQfmM7q, P_0);
		try
		{
			ExceptionDiagnostics.neggxWHy6IB("battle_playback_delay", ExceptionDiagnostics.SFPgxqJyY4E(("match", ynfgSwThLNf), ("round", lOegSXQFKCx), ("elapsedMs", P_0 - AY6gShbWll6), ("readyAfterMs", num), ("movieEndObservedAfterMs", pJ2gSQfmM7q - valueOrDefault)));
		}
		catch
		{
		}
	}

	public void EKFgSF4Oonj(CombatModel P_0, FightResult P_1, long P_2)
	{
		CallbackScope28_0 callbackScope28_ = new CallbackScope28_0();
		callbackScope28_.GiI0sWiPYlR = P_0;
		if (!TJTgSvvyJnN())
		{
			return;
		}
		dY6gS9ydB9Z = true;
		CombatResultInfo combatResInfo = P_1.CombatResInfo;
		bool flag = combatResInfo != null && combatResInfo.Finished != 0;
		lOegSXQFKCx = P_1.Round;
		PGNgSRZMG1c = (flag ? ((long?)null) : new long?(P_2));
		PJ2gSQfmM7q = null;
		try
		{
			CallbackScope28_1 CS_0024_003C_003E8__locals13 = new CallbackScope28_1();
			CS_0024_003C_003E8__locals13.OLH0sjpi6kS = callbackScope28_;
			CS_0024_003C_003E8__locals13.aNx0sBOC5OG = 96;
			Dictionary<string, object>[] item = P_1.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>().Take(12)
				.Select(delegate(AttackResInfo a)
				{
					Dictionary<string, object>[] array = a.AttackAffects.Take(CS_0024_003C_003E8__locals13.aNx0sBOC5OG).Select(delegate(AttackAffect f)
					{
						CS_0024_003C_003E8__locals13.aNx0sBOC5OG--;
						return ExceptionDiagnostics.SFPgxqJyY4E(("side", KuxgSa2GpWJ(CS_0024_003C_003E8__locals13.OLH0sjpi6kS.GiI0sWiPYlR, f.Id)), ("index", f.Index), ("pp", f.IsPp ? juagSIC419r(f.PpVar) : null), ("stages", bbcgSWaG1o8(f.ProVars)), ("buffs", f.BuffVars.Take(12).Select((Func<BuffInfo, int>)((BuffInfo b) => b.Id)).ToArray()), ("isPp", f.IsPp), ("hits", f.HpVar.HitTimes), ("hpDelta", f.HpVar.HpV), ("hpLeft", f.HpVar.HpLeft), ("allHp", f.HasAllHp ? f.AllSpiritsHp.Take(6).ToArray() : null), ("restrain", f.RestrainType));
					}).ToArray();
					byte skillType = a.SkillType;
					bool flag2 = ((skillType == 1 || skillType == 5) ? true : false);
					int num = (int)((flag2 && a.SkillId <= 65535) ? a.SkillId : 0);
					uint num2 = (uint)num;
					(string, object)[] array2 = new(string, object)[18]
					{
						("side", KuxgSa2GpWJ(CS_0024_003C_003E8__locals13.OLH0sjpi6kS.GiI0sWiPYlR, a.OffenseId)),
						("index", a.OffenseIndex),
						("type", a.SkillType),
						("skill", num2),
						("extraPp", a.MyUsePp != 0),
						("weather", a.Weather),
						("skillBgFlag", a.SkillBgFlag),
						("miss", a.IsMiss),
						("affected", array),
						("affectCount", a.AttackAffects.Count),
						("affectsTruncated", array.Length < a.AttackAffects.Count),
						("targetSide", KuxgSa2GpWJ(CS_0024_003C_003E8__locals13.OLH0sjpi6kS.GiI0sWiPYlR, a.DefenseId)),
						("targetIndex", a.DefenseIndex),
						("myHealingRate", a.MyDetreat),
						("otherHealingRate", a.OtherDetreat),
						("myShield", a.MyProxy),
						("otherShield", a.OtherProxy),
						default((string, object))
					};
					int num3;
					if (a.SkillType == 2)
					{
						uint skillId = a.SkillId;
						if (skillId >= 1 && skillId <= 6)
						{
							num3 = (int)a.SkillId;
							goto IL_0310;
						}
					}
					num3 = 0;
					goto IL_0310;
					IL_0310:
					array2[17] = ("swapTo", (uint)num3);
					return ExceptionDiagnostics.SFPgxqJyY4E(array2);
				})
				.ToArray();
			Dictionary<string, object>[] item2 = P_1.Blocks.Select((FightBlock b) => b.Value).OfType<BuffAffect>().Take(12)
				.Select(delegate(BuffAffect f)
				{
					(string, object)[] array = new(string, object)[9]
					{
						("side", KuxgSa2GpWJ(CS_0024_003C_003E8__locals13.OLH0sjpi6kS.GiI0sWiPYlR, f.Id)),
						("index", f.Index),
						("id", f.BuffId),
						("removed", f.IsRemove != 0),
						("stages", bbcgSWaG1o8(f.ProVars)),
						("hits", f.HpVar.HitTimes),
						("hpDelta", f.HpVar.HpV),
						("hpLeft", f.HpVar.HpLeft),
						default((string, object))
					};
					BuffAffect other = f.Other;
					array[8] = ("otherHp", (other != null) ? ExceptionDiagnostics.SFPgxqJyY4E(("side", KuxgSa2GpWJ(CS_0024_003C_003E8__locals13.OLH0sjpi6kS.GiI0sWiPYlR, other.Id)), ("index", other.Index), ("hits", other.HpVar.HitTimes), ("hpDelta", other.HpVar.HpV), ("hpLeft", other.HpVar.HpLeft)) : null);
					return ExceptionDiagnostics.SFPgxqJyY4E(array);
				})
				.ToArray();
			ExceptionDiagnostics.neggxWHy6IB("battle_round", ExceptionDiagnostics.SFPgxqJyY4E(("match", ynfgSwThLNf), ("elapsedMs", fDDgSUU0FXk()), ("round", P_1.Round), ("finished", flag), ("mineActive", CS_0024_003C_003E8__locals13.OLH0sjpi6kS.GiI0sWiPYlR.MyActiveIndex), ("rivalActive", CS_0024_003C_003E8__locals13.OLH0sjpi6kS.GiI0sWiPYlR.RivalActiveIndex), ("attacks", item), ("buffs", item2), ("attackCount", P_1.Blocks.Count((FightBlock b) => b.Value is AttackResInfo)), ("buffCount", P_1.Blocks.Count((FightBlock b) => b.Value is BuffAffect)), ("mine", xOSgS3qTyHF(CS_0024_003C_003E8__locals13.OLH0sjpi6kS.GiI0sWiPYlR.MySpirits)), ("rival", xOSgS3qTyHF(CS_0024_003C_003E8__locals13.OLH0sjpi6kS.GiI0sWiPYlR.RivalSpirits))));
		}
		catch
		{
		}
		finally
		{
			if (flag)
			{
				try
				{
					ExceptionDiagnostics.g4kgxIsEKBM(ynfgSwThLNf, CjMgSC43WZw, AY6gShbWll6, P_1.Round, P_4: false);
				}
				catch
				{
				}
				ynfgSwThLNf = 0;
			}
		}
	}

	public void zRugS7j0jrZ(uint P_0)
	{
		try
		{
			if (TJTgSvvyJnN())
			{
				ExceptionDiagnostics.neggxWHy6IB("battle_interrupted", ExceptionDiagnostics.SFPgxqJyY4E(("match", ynfgSwThLNf), ("elapsedMs", fDDgSUU0FXk()), ("round", P_0)));
			}
		}
		catch
		{
		}
		finally
		{
			try
			{
				ExceptionDiagnostics.g4kgxIsEKBM(ynfgSwThLNf, CjMgSC43WZw, AY6gShbWll6, P_0, P_4: true);
			}
			catch
			{
			}
			ynfgSwThLNf = 0;
			PGNgSRZMG1c = (PJ2gSQfmM7q = null);
		}
	}

	public void mXNgSn7iXqt(uint P_0, Exception P_1)
	{
		bool flag = !ExceptionDiagnostics.XdngxwFs8pH();
		if (!flag)
		{
			bool flag2 = ((P_0 - 720897 <= 3 || P_0 - 720903 <= 1) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return;
		}
		try
		{
			ExceptionDiagnostics.neggxWHy6IB("battle_decode_failed", ExceptionDiagnostics.SFPgxqJyY4E(("match", ynfgSwThLNf), ("cmd", P_0)));
			if (P_0 == 720900 && TJTgSvvyJnN() && !KRPgSk8Af7N)
			{
				KRPgSk8Af7N = true;
				ExceptionDiagnostics.mnOgxveYiC5(P_1, "battle_round_apply", P_2: false);
			}
		}
		catch
		{
		}
	}

	[SpecialName]
	private long fDDgSUU0FXk()
	{
		return Environment.TickCount64 - AY6gShbWll6;
	}

	private static int KuxgSa2GpWJ(CombatModel P_0, uint P_1)
	{
		if (P_1 == 0)
		{
			return 0;
		}
		if (P_1 != P_0.MyUin)
		{
			if (P_1 != P_0.RivalUin)
			{
				return 0;
			}
			return 2;
		}
		return 1;
	}

	private static object[] xOSgS3qTyHF(IEnumerable<SpiritState> P_0)
	{
		return P_0.Take(6).Select(hFMgSl6yJsT).ToArray();
	}

	private static object? BswgSVqQO1K(ObjCombatInfo? P_0)
	{
		if (P_0 != null)
		{
			return ExceptionDiagnostics.SFPgxqJyY4E(("petMode", P_0.CombatSpType), ("effectMode", P_0.CombatEfType), ("skins", P_0.Skins.Take(6).ToArray()));
		}
		return null;
	}

	private static object hFMgSl6yJsT(SpiritState P_0)
	{
		return ExceptionDiagnostics.SFPgxqJyY4E(("index", P_0.Index), ("species", (P_0.Id <= 65535) ? P_0.Id : 0u), ("skills", P_0.SkillIds.ToArray()), ("pp", juagSIC419r(P_0.Pps)), ("ppKnown", P_0.PpKnown), ("stages", P_0.Stages.ToArray()), ("talent", P_0.TalentId), ("buffs", (from b in P_0.Buffs.Take(12)
			select ExceptionDiagnostics.SFPgxqJyY4E(("id", b.Id), ("type", b.BuffType), ("cause", b.Cause), ("source", (int)b.Source))).ToArray()), ("intensifyLock", P_0.IntensifyLock), ("immuneStatus", P_0.ImmuneStatus), ("immuneDebuff", P_0.ImmuneDebuff), ("extraPp", P_0.ExtraPp), ("immuneExpel", P_0.ImmuneExpel), ("shield", P_0.Shield), ("hp", P_0.Hp), ("maxHp", P_0.MaxHp), ("healingRate", P_0.HealingRate));
	}

	private static int[] juagSIC419r(byte[] P_0)
	{
		return P_0.Take(4).Select((Func<byte, int>)((byte p) => p)).ToArray();
	}

	private static short[] bbcgSWaG1o8(SpiritProps P_0)
	{
		return new short[8] { P_0.Pa, P_0.Pd, P_0.Ma, P_0.Md, P_0.Ve, P_0.Sp, P_0.Dp, P_0.Crit };
	}

	private static bool R3FgSqdhX8T(SpiritProps P_0)
	{
		if (P_0.Pa == 0 && P_0.Pd == 0 && P_0.Ma == 0 && P_0.Md == 0 && P_0.Ve == 0 && P_0.Sp == 0 && P_0.Dp == 0)
		{
			return P_0.Crit != 0;
		}
		return true;
	}

	static BattleEventRecorder()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
