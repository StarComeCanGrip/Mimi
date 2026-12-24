using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public static class CombatRound
{
	private sealed class EntryNotice : IEquatable<EntryNotice>
	{
		[CompilerGenerated]
		private uint CkNEox59yoO;

		[CompilerGenerated]
		private ReplaceSpirit z83EocUxr78;

		[CompilerGenerated]
		private Type tUiEo0bMO3d
		{
			[CompilerGenerated]
			get
			{
				return typeof(EntryNotice);
			}
		}

		public BuffInfo[]? k0kEoSW6xYG { get; init; }

		public bool XWfEo5nUcoM;

		public EntryNotice(uint P_0, ReplaceSpirit P_1, BuffInfo[]? CarriedBuffs)
		{
			CkNEox59yoO = P_0;
			z83EocUxr78 = P_1;
			this.k0kEoSW6xYG = CarriedBuffs;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint h2UEoE8gLnX()
		{
			return CkNEox59yoO;
		}

		[SpecialName]
		[CompilerGenerated]
		public void IDrEouIcMS8(uint P_0)
		{
			CkNEox59yoO = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public ReplaceSpirit pbtEoPbqcVW()
		{
			return z83EocUxr78;
		}

		[SpecialName]
		[CompilerGenerated]
		public void PW4EoGBqXC0(ReplaceSpirit P_0)
		{
			z83EocUxr78 = P_0;
		}

		public bool K9bE6z2rA26(AttackResInfo P_0)
		{
			if (pbtEoPbqcVW().Id == P_0.OffenseId && pbtEoPbqcVW().NewIndex == P_0.SkillId)
			{
				if (pbtEoPbqcVW().OldIndex != P_0.OffenseIndex)
				{
					return pbtEoPbqcVW().NewIndex == P_0.OffenseIndex;
				}
				return true;
			}
			return false;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("EntryNotice");
			stringBuilder.Append(" { ");
			if (hA5EobOquqa(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool hA5EobOquqa(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Round = ");
			P_0.Append(h2UEoE8gLnX().ToString());
			P_0.Append(", Change = ");
			P_0.Append(pbtEoPbqcVW());
			P_0.Append(", CarriedBuffs = ");
			P_0.Append(k0kEoSW6xYG);
			P_0.Append(", Pending = ");
			P_0.Append(XWfEo5nUcoM.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(EntryNotice? P_0, EntryNotice? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(EntryNotice? P_0, EntryNotice? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Type>.Default.GetHashCode(tUiEo0bMO3d) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(CkNEox59yoO)) * -1521134295 + EqualityComparer<ReplaceSpirit>.Default.GetHashCode(z83EocUxr78)) * -1521134295 + EqualityComparer<BuffInfo[]>.Default.GetHashCode(this.k0kEoSW6xYG)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(XWfEo5nUcoM);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as EntryNotice);
		}

		[CompilerGenerated]
		public bool Equals(EntryNotice? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && tUiEo0bMO3d == P_0.tUiEo0bMO3d && EqualityComparer<uint>.Default.Equals(CkNEox59yoO, P_0.CkNEox59yoO) && EqualityComparer<ReplaceSpirit>.Default.Equals(z83EocUxr78, P_0.z83EocUxr78) && EqualityComparer<BuffInfo[]>.Default.Equals(this.k0kEoSW6xYG, P_0.k0kEoSW6xYG))
				{
					return EqualityComparer<bool>.Default.Equals(XWfEo5nUcoM, P_0.XWfEo5nUcoM);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public EntryNotice cOOEoy7OI7f()
		{
			return new EntryNotice(this);
		}

		[CompilerGenerated]
		private EntryNotice(EntryNotice P_0)
		{
			CkNEox59yoO = P_0.CkNEox59yoO;
			z83EocUxr78 = P_0.z83EocUxr78;
			this.k0kEoSW6xYG = P_0.k0kEoSW6xYG;
			XWfEo5nUcoM = P_0.XWfEo5nUcoM;
		}

		[CompilerGenerated]
		public void W0FEogmJj4R(out uint P_0, out ReplaceSpirit P_1, out BuffInfo[]? CarriedBuffs)
		{
			P_0 = h2UEoE8gLnX();
			P_1 = pbtEoPbqcVW();
			CarriedBuffs = k0kEoSW6xYG;
		}

		static EntryNotice()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Entry : IEquatable<Entry>
	{
		[CompilerGenerated]
		private int HqVEowFw2sy;

		[CompilerGenerated]
		private bool t6JEoCNI9Mh;

		[CompilerGenerated]
		private int rnpEoh7nHYJ;

		[CompilerGenerated]
		private int UqKEoXtffsy;

		[CompilerGenerated]
		private IReadOnlyList<BuffInfo>? M2yEoR5KlYh;

		[CompilerGenerated]
		private SkillActivationKind wNMEoQB3uMq;

		[CompilerGenerated]
		private bool Av4EoNVPXtl;

		[CompilerGenerated]
		private bool YwpEo2y6YHx;

		public IReadOnlyList<BuffInfo>? aNMEoI725Bc
		{
			[CompilerGenerated]
			get
			{
				return M2yEoR5KlYh;
			}
			[CompilerGenerated]
			set
			{
				M2yEoR5KlYh = value;
			}
		}

		public Entry(int P_0, bool P_1, int P_2, int P_3, IReadOnlyList<BuffInfo>? Buffs = null, SkillActivationKind P_5 = SkillActivationKind.Unknown, bool P_6 = false, bool P_7 = false)
		{
			HqVEowFw2sy = P_0;
			t6JEoCNI9Mh = P_1;
			rnpEoh7nHYJ = P_2;
			UqKEoXtffsy = P_3;
			M2yEoR5KlYh = Buffs;
			wNMEoQB3uMq = P_5;
			Av4EoNVPXtl = P_6;
			YwpEo2y6YHx = P_7;
		}

		[SpecialName]
		[CompilerGenerated]
		public int uYqEoDYtIf3()
		{
			return HqVEowFw2sy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void pifEoJj8mNt(int P_0)
		{
			HqVEowFw2sy = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool J5rEoYNhFv7()
		{
			return t6JEoCNI9Mh;
		}

		[SpecialName]
		[CompilerGenerated]
		public void PJ9Eo4DpCeh(bool P_0)
		{
			t6JEoCNI9Mh = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int laFEoieB2X8()
		{
			return rnpEoh7nHYJ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void IWtEoFp0k7s(int P_0)
		{
			rnpEoh7nHYJ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int vhREoneVMex()
		{
			return UqKEoXtffsy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void PJfEoaRVA6B(int P_0)
		{
			UqKEoXtffsy = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SkillActivationKind zouEoWjUAt3()
		{
			return wNMEoQB3uMq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void mqaEoq41XSO(SkillActivationKind P_0)
		{
			wNMEoQB3uMq = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool wR5EoBEwhZQ()
		{
			return Av4EoNVPXtl;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tMFEojlpC2E(bool P_0)
		{
			Av4EoNVPXtl = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool hrgEoULDU3F()
		{
			return YwpEo2y6YHx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void zlpEomo4P2X(bool P_0)
		{
			YwpEo2y6YHx = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Entry");
			stringBuilder.Append(" { ");
			if (pj8Eo8Gp9LR(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool pj8Eo8Gp9LR(StringBuilder P_0)
		{
			P_0.Append("Order = ");
			P_0.Append(uYqEoDYtIf3().ToString());
			P_0.Append(", Mine = ");
			P_0.Append(J5rEoYNhFv7().ToString());
			P_0.Append(", OldIndex = ");
			P_0.Append(laFEoieB2X8().ToString());
			P_0.Append(", NewIndex = ");
			P_0.Append(vhREoneVMex().ToString());
			P_0.Append(", Buffs = ");
			P_0.Append(aNMEoI725Bc);
			P_0.Append(", Action = ");
			P_0.Append(zouEoWjUAt3().ToString());
			P_0.Append(", ResetOnly = ");
			P_0.Append(wR5EoBEwhZQ().ToString());
			P_0.Append(", Expelled = ");
			P_0.Append(hrgEoULDU3F().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Entry P_0, Entry P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Entry P_0, Entry P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((((EqualityComparer<int>.Default.GetHashCode(HqVEowFw2sy) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(t6JEoCNI9Mh)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(rnpEoh7nHYJ)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(UqKEoXtffsy)) * -1521134295 + EqualityComparer<IReadOnlyList<BuffInfo>>.Default.GetHashCode(M2yEoR5KlYh)) * -1521134295 + EqualityComparer<SkillActivationKind>.Default.GetHashCode(wNMEoQB3uMq)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Av4EoNVPXtl)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(YwpEo2y6YHx);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Entry)
			{
				return Equals((Entry)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Entry P_0)
		{
			if (EqualityComparer<int>.Default.Equals(HqVEowFw2sy, P_0.HqVEowFw2sy) && EqualityComparer<bool>.Default.Equals(t6JEoCNI9Mh, P_0.t6JEoCNI9Mh) && EqualityComparer<int>.Default.Equals(rnpEoh7nHYJ, P_0.rnpEoh7nHYJ) && EqualityComparer<int>.Default.Equals(UqKEoXtffsy, P_0.UqKEoXtffsy) && EqualityComparer<IReadOnlyList<BuffInfo>>.Default.Equals(M2yEoR5KlYh, P_0.M2yEoR5KlYh) && EqualityComparer<SkillActivationKind>.Default.Equals(wNMEoQB3uMq, P_0.wNMEoQB3uMq) && EqualityComparer<bool>.Default.Equals(Av4EoNVPXtl, P_0.Av4EoNVPXtl))
			{
				return EqualityComparer<bool>.Default.Equals(YwpEo2y6YHx, P_0.YwpEo2y6YHx);
			}
			return false;
		}

		[CompilerGenerated]
		public void cLMEoOqqX3K(out int P_0, out bool P_1, out int P_2, out int P_3, out IReadOnlyList<BuffInfo>? Buffs, out SkillActivationKind P_5, out bool P_6, out bool P_7)
		{
			P_0 = uYqEoDYtIf3();
			P_1 = J5rEoYNhFv7();
			P_2 = laFEoieB2X8();
			P_3 = vhREoneVMex();
			Buffs = aNMEoI725Bc;
			P_5 = zouEoWjUAt3();
			P_6 = wR5EoBEwhZQ();
			P_7 = hrgEoULDU3F();
		}

		static Entry()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class RoundEntryAccumulator
	{
		public int XD8Eok7OoEF;

		public readonly List<EntryNotice> fjrEopBb9vq;

		public readonly HashSet<(uint, uint, byte, byte)> l73EosHpoCI;

		public RoundEntryAccumulator()
		{
			XD8Eok7OoEF = -1;
			fjrEopBb9vq = new List<EntryNotice>();
			l73EosHpoCI = new HashSet<(uint, uint, byte, byte)>();
		}

		static RoundEntryAccumulator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class PendingFight : IEquatable<PendingFight>
	{

		[CompilerGenerated]
		private Type cyhEMbgmLUQ
		{
			[CompilerGenerated]
			get
			{
				return typeof(PendingFight);
			}
		}

		public FightResult Frame { get; set; }

		public Action<string>? vgIEMEgquKN { get; init; }

		[CompilerGenerated]
		private long? yi9EMoqdYPY;

		public PendingFight(FightResult P_0, Action<string>? Trace, long? P_2)
		{
			this.Frame = P_0;
			this.vgIEMEgquKN = Trace;
			yi9EMoqdYPY = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public long? x8pEMu8d7tE()
		{
			return yi9EMoqdYPY;
		}

		[SpecialName]
		[CompilerGenerated]
		public void qnCEMKuDPNy(long? P_0)
		{
			yi9EMoqdYPY = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("PendingFight");
			stringBuilder.Append(" { ");
			if (qVpEoAxApRc(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool qVpEoAxApRc(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Frame = ");
			P_0.Append(Frame);
			P_0.Append(", Trace = ");
			P_0.Append(vgIEMEgquKN);
			P_0.Append(", Time = ");
			P_0.Append(x8pEMu8d7tE().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(PendingFight? P_0, PendingFight? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(PendingFight? P_0, PendingFight? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Type>.Default.GetHashCode(cyhEMbgmLUQ) * -1521134295 + EqualityComparer<FightResult>.Default.GetHashCode(this.Frame)) * -1521134295 + EqualityComparer<Action<string>>.Default.GetHashCode(this.vgIEMEgquKN)) * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(yi9EMoqdYPY);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as PendingFight);
		}

		[CompilerGenerated]
		public bool Equals(PendingFight? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && cyhEMbgmLUQ == P_0.cyhEMbgmLUQ && EqualityComparer<FightResult>.Default.Equals(this.Frame, P_0.Frame) && EqualityComparer<Action<string>>.Default.Equals(this.vgIEMEgquKN, P_0.vgIEMEgquKN))
				{
					return EqualityComparer<long?>.Default.Equals(yi9EMoqdYPY, P_0.yi9EMoqdYPY);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public PendingFight N5dEo1Ua4L4()
		{
			return new PendingFight(this);
		}

		[CompilerGenerated]
		private PendingFight(PendingFight P_0)
		{
			this.Frame = P_0.Frame;
			this.vgIEMEgquKN = P_0.vgIEMEgquKN;
			yi9EMoqdYPY = P_0.yi9EMoqdYPY;
		}

		[CompilerGenerated]
		public void u4REofO3ygY(out FightResult P_0, out Action<string>? Trace, out long? P_2)
		{
			P_0 = Frame;
			Trace = vgIEMEgquKN;
			P_2 = x8pEMu8d7tE();
		}

		static PendingFight()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_0
	{
		public BattleBroadcast eMcESH0er15;

		public CombatModel sufES0RKlw8;

		public CombatCatalog cH7ESEuicLq;

		public FightResult s0SESu7vYJx;

		public CombatRules WvjESKVg24U;

		public FightResult DU6ESP9MWD8;

		public AttackResInfo[] QgiESGywNkv;

		public IReadOnlyList<SkillBlindChangedEvent> i3YES66M1Su;

		public int C9BESoYsmMS;

		public RoundEntryAccumulator kR9ESMMO4Y6;

		public List<Entry> yhSESSBF05q;

		public FightSettlementContext wi0ESx6WYM8;

		public ContinuationEffectNotice[] FlIEScoOyiD;

		public int ohOESrFpniR;

		public IReadOnlyList<FightSettlementContext.Death> DVUES5hgEX8;

		public int BKvESL2gOyp;

		public ILookup<(int, uint, byte), ContinuationEffectNotice> OZEES860P8a;

		public Entry[] BcRESOL79gk;

		public int mUPESDSRG99;

		public HashSet<(int, uint, int)> wnjESJeQsNf;

		internal void MrEEMlBGwsW(EntryNotice notice)
		{
			ReplaceSpirit replaceSpirit = notice.pbtEoPbqcVW();
			eMcESH0er15.QXMgJEawJWW(sufES0RKlw8.State, replaceSpirit.Id == sufES0RKlw8.MyUin, replaceSpirit.OldIndex, replaceSpirit.NewIndex, notice.h2UEoE8gLnX(), cH7ESEuicLq, notice.k0kEoSW6xYG ?? replaceSpirit.BuffVars.ToArray(), SkillActivationKind.Unknown, false);
			notice.XWfEo5nUcoM = false;
		}

		internal bool p02EMXuZCp3(AttackResInfo attack, int order)
		{
			if (!WvjESKVg24U.Continuations.IsConfirmedContinuation(attack, order))
			{
				return eMcESH0er15.MbCgDkBaNy6(s0SESu7vYJx.Round, order, attack);
			}
			return true;
		}

		internal bool VnoEM93mi10(EntryNotice notice)
		{
			CallbackScope15_1 CS_0024_003C_003E8__locals3 = new CallbackScope15_1();
			if (notice.h2UEoE8gLnX() == s0SESu7vYJx.Round)
			{
				CombatResultInfo combatResInfo = s0SESu7vYJx.CombatResInfo;
				if (combatResInfo == null || combatResInfo.Finished == 0)
				{
					CS_0024_003C_003E8__locals3.ytcESiR3T2l = notice.pbtEoPbqcVW();
					return QgiESGywNkv.Select((AttackResInfo a) => htygBTJT63N(a, CS_0024_003C_003E8__locals3.ytcESiR3T2l.Id)).All((int slot) => slot == 0 || slot == CS_0024_003C_003E8__locals3.ytcESiR3T2l.OldIndex);
				}
			}
			return false;
		}

		internal bool tmEEMkwkxSg(EntryNotice notice)
		{
			CallbackScope15_2 CS_0024_003C_003E8__locals3 = new CallbackScope15_2();
			CS_0024_003C_003E8__locals3.okLESIQcCCp = notice;
			return QgiESGywNkv.Any((AttackResInfo a) => a.OffenseId == CS_0024_003C_003E8__locals3.okLESIQcCCp.pbtEoPbqcVW().Id && a.SkillType == 2 && CS_0024_003C_003E8__locals3.okLESIQcCCp.K9bE6z2rA26(a));
		}

		internal bool rTxEMpmhxfY(EntryNotice notice)
		{
			CallbackScope15_3 CS_0024_003C_003E8__locals3 = new CallbackScope15_3();
			CS_0024_003C_003E8__locals3.ffsESq2hMoi = notice;
			return QgiESGywNkv.Any((AttackResInfo a) => htygBTJT63N(a, CS_0024_003C_003E8__locals3.ffsESq2hMoi.pbtEoPbqcVW().Id) == CS_0024_003C_003E8__locals3.ffsESq2hMoi.pbtEoPbqcVW().NewIndex);
		}

		internal void fUQEMThmA8m(int order)
		{
			while (C9BESoYsmMS < i3YES66M1Su.Count && i3YES66M1Su[C9BESoYsmMS].Order <= order)
			{
				eMcESH0er15.Render(i3YES66M1Su[C9BESoYsmMS++], sufES0RKlw8.State, cH7ESEuicLq);
			}
		}

		internal void snbEMAWWlVi(bool mine, uint uin, int oldIndex, int finalIndex)
		{
			CallbackScope15_5 CS_0024_003C_003E8__locals12 = new CallbackScope15_5();
			CS_0024_003C_003E8__locals12.Q3QEStm6Zp5 = this;
			CS_0024_003C_003E8__locals12.JZXESmyWRGy = uin;
			if (CS_0024_003C_003E8__locals12.JZXESmyWRGy == 0 || oldIndex <= 0)
			{
				return;
			}
			List<SpiritState> list = (mine ? sufES0RKlw8.MySpirits : sufES0RKlw8.RivalSpirits);
			RoundEntryAccumulator roundEntryAccumulator = kR9ESMMO4Y6;
			if (roundEntryAccumulator != null && roundEntryAccumulator.fjrEopBb9vq.Any((EntryNotice n) => n.XWfEo5nUcoM && n.pbtEoPbqcVW().Id == CS_0024_003C_003E8__locals12.JZXESmyWRGy && CS_0024_003C_003E8__locals12.Q3QEStm6Zp5.VnoEM93mi10(n)))
			{
				return;
			}
			int num = 0;
			for (int num2 = 0; num2 < QgiESGywNkv.Length; num2++)
			{
				AttackResInfo attackResInfo = QgiESGywNkv[num2];
				if (attackResInfo.OffenseId == CS_0024_003C_003E8__locals12.JZXESmyWRGy && attackResInfo.SkillType == 2)
				{
					EntryNotice entryNotice = rU9EM1m2ynJ(attackResInfo);
					if ((object)entryNotice != null && (attackResInfo.SkillId == oldIndex || entryNotice.XWfEo5nUcoM))
					{
						num = num2 + 1;
					}
				}
			}
			int num3 = oldIndex;
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int num4 = 0; num4 < num; num4++)
			{
				AttackResInfo attackResInfo2 = QgiESGywNkv[num4];
				if (attackResInfo2.OffenseId != CS_0024_003C_003E8__locals12.JZXESmyWRGy || attackResInfo2.SkillType != 2)
				{
					continue;
				}
				uint skillId = attackResInfo2.SkillId;
				if (skillId < 1 || skillId > 6)
				{
					continue;
				}
				SpiritState spiritState = CombatModel.Find(list, (int)attackResInfo2.SkillId);
				if (spiritState != null && spiritState.Id != 0)
				{
					EntryNotice entryNotice2 = rU9EM1m2ynJ(attackResInfo2);
					if ((object)entryNotice2 != null && entryNotice2.XWfEo5nUcoM)
					{
						yhSESSBF05q.Add(new Entry(num4 + 1, mine, entryNotice2.pbtEoPbqcVW().OldIndex, (int)attackResInfo2.SkillId, MXlgjynMAaP(attackResInfo2, entryNotice2.k0kEoSW6xYG ?? entryNotice2.pbtEoPbqcVW().BuffVars.ToArray()), IZAgBso7Ybj(attackResInfo2, entryNotice2.pbtEoPbqcVW().OldIndex)));
						dictionary[num4] = yhSESSBF05q.Count - 1;
						entryNotice2.XWfEo5nUcoM = false;
						kR9ESMMO4Y6.l73EosHpoCI.Add((s0SESu7vYJx.Round, CS_0024_003C_003E8__locals12.JZXESmyWRGy, entryNotice2.pbtEoPbqcVW().OldIndex, entryNotice2.pbtEoPbqcVW().NewIndex));
					}
					else
					{
						yhSESSBF05q.Add(new Entry(num4 + 1, mine, entryNotice2?.pbtEoPbqcVW().OldIndex ?? attackResInfo2.OffenseIndex, (int)attackResInfo2.SkillId, null, SkillActivationKind.Unknown, P_6: true));
					}
				}
			}
			int num5 = -1;
			for (int num6 = num; num6 < QgiESGywNkv.Length; num6++)
			{
				AttackResInfo attackResInfo3 = QgiESGywNkv[num6];
				int num7 = htygBTJT63N(attackResInfo3, CS_0024_003C_003E8__locals12.JZXESmyWRGy);
				if (num7 <= 0)
				{
					continue;
				}
				SpiritState spiritState2 = CombatModel.Find(list, num7);
				if (spiritState2 == null || spiritState2.Id == 0)
				{
					continue;
				}
				if (dictionary.TryGetValue(num6, out var value))
				{
					num3 = num7;
					num5 = value;
					continue;
				}
				BuffInfo[] array = (mine ? attackResInfo3.GvdgIJFTjRo.Item1 : attackResInfo3.GvdgIJFTjRo.Item2);
				BuffInfo[] buffs = array;
				SkillActivationKind skillActivationKind = SkillActivationKind.Unknown;
				if (attackResInfo3.OffenseId == CS_0024_003C_003E8__locals12.JZXESmyWRGy && attackResInfo3.SkillType == 2)
				{
					buffs = MXlgjynMAaP(attackResInfo3, array);
					skillActivationKind = IZAgBso7Ybj(attackResInfo3, num3);
					if (num3 == num7 && num5 >= 0)
					{
						Entry entry = yhSESSBF05q[num5];
						if (entry.zouEoWjUAt3() == SkillActivationKind.Unknown && entry.vhREoneVMex() == num7)
						{
							SkillActivationKind skillActivationKind2 = IZAgBso7Ybj(attackResInfo3, entry.laFEoieB2X8());
							List<Entry> list2 = yhSESSBF05q;
							int index = num5;
							Entry value2 = entry;
							value2.aNMEoI725Bc = MXlgjynMAaP(attackResInfo3, entry.aNMEoI725Bc);
							value2.mqaEoq41XSO(skillActivationKind2);
							value2.zlpEomo4P2X(skillActivationKind2 == SkillActivationKind.Passive && CS_0024_003C_003E8__locals12.x2sESUm2iSV(entry.laFEoieB2X8()));
							list2[index] = value2;
						}
					}
				}
				if (num3 != num7)
				{
					num5 = yhSESSBF05q.Count;
					yhSESSBF05q.Add(new Entry(num6 + 1, mine, num3, num7, buffs, skillActivationKind, P_6: false, skillActivationKind == SkillActivationKind.Passive && CS_0024_003C_003E8__locals12.x2sESUm2iSV(num3)));
					num3 = num7;
				}
			}
			if (finalIndex > 0 && num3 != finalIndex)
			{
				yhSESSBF05q.Add(new Entry(int.MaxValue, mine, num3, finalIndex));
			}
		}

		internal EntryNotice? rU9EM1m2ynJ(AttackResInfo swap)
		{
			CallbackScope15_6 CS_0024_003C_003E8__locals4 = new CallbackScope15_6();
			CS_0024_003C_003E8__locals4.y54EShbLDuX = this;
			CS_0024_003C_003E8__locals4.AdGESCWXTns = swap;
			return kR9ESMMO4Y6?.fjrEopBb9vq.LastOrDefault((EntryNotice n) => n.h2UEoE8gLnX() == CS_0024_003C_003E8__locals4.y54EShbLDuX.s0SESu7vYJx.Round && n.K9bE6z2rA26(CS_0024_003C_003E8__locals4.AdGESCWXTns));
		}

		internal SkillCastEvent IZEEMzWhKyQ(SkillCastEvent cast)
		{
			SkillCastEvent skillCastEvent = WvjESKVg24U.Blindness.WithImplicitReadout(WvjESKVg24U.WuSheng.WithWanxiangReadout(cast));
			bool flag = cast.CasterUin == sufES0RKlw8.MyUin;
			int num;
			if (cast.SkillType != 1 || cast.TargetLock != byte.MaxValue || cast.TargetUin != (flag ? sufES0RKlw8.RivalUin : sufES0RKlw8.MyUin) || (!flag && cast.CasterUin != sufES0RKlw8.RivalUin))
			{
				num = 0;
			}
			else
			{
				List<SpiritState> list = ((!flag) ? sufES0RKlw8.RivalSpirits : sufES0RKlw8.MySpirits);
				num = (BloodRules.HasAwakenedTalent(BattleState.Find(list, cast.CasterIndex), 99) ? 1 : 0);
			}
			bool flag2 = (byte)num != 0;
			bool flag3;
			if (flag2)
			{
				CombatSkill combatSkill = cH7ESEuicLq?.Skill(cast.SkillId);
				if (combatSkill != null)
				{
					int damageType = combatSkill.DamageType;
					if ((uint)(damageType - 1) <= 1u)
					{
						flag3 = true;
						goto IL_00ee;
					}
				}
				flag3 = false;
				goto IL_00ee;
			}
			goto IL_0101;
			IL_00ee:
			flag2 = flag3;
			goto IL_0101;
			IL_0101:
			if (flag2 && WvjESKVg24U.BudOf(!flag, cast.TargetIndex).Harvested)
			{
				SkillCastEvent skillCastEvent2 = skillCastEvent with { };
				skillCastEvent2.EcsgY7DA83h(P_0: true);
				skillCastEvent = skillCastEvent2;
			}
			skillCastEvent = WvjESKVg24U.ExplicitContinuations.WithReadout(WvjESKVg24U.Panlong.WithReadout(skillCastEvent));
			skillCastEvent = WvjESKVg24U.Continuations.WithReadout(sufES0RKlw8.WithHolyReadout(sufES0RKlw8.WithLianYunReadout(skillCastEvent)));
			if ((object)cast != null)
			{
				uint skillId = cast.SkillId;
				if ((skillId == 1654 || skillId == 2399) && cast.SkillType == 5 && !cast.HasAffects)
				{
					flag2 = true;
					goto IL_0145;
				}
			}
			flag2 = false;
			goto IL_0145;
			IL_0145:
			if (!flag2)
			{
				return skillCastEvent;
			}
			return skillCastEvent with
			{
				SuppressContinuationCast = true
			};
		}

		internal void T49ESbAoahj(int order)
		{
			ContinuationEffectNotice continuationEffectNotice;
			bool flag;
			bool afterOwnAction;
			for (AttackResInfo attackResInfo = null; ohOESrFpniR < FlIEScoOyiD.Length && FlIEScoOyiD[ohOESrFpniR].AfterOrder <= order; afterOwnAction = flag && attackResInfo.OffenseId == continuationEffectNotice.OwnerUin && attackResInfo.OffenseIndex == continuationEffectNotice.SourceIndex, eMcESH0er15.RenderContinuationEffect(continuationEffectNotice, sufES0RKlw8.State, cH7ESEuicLq, afterOwnAction))
			{
				continuationEffectNotice = FlIEScoOyiD[ohOESrFpniR++];
				flag = continuationEffectNotice.AfterOrder > 0 && continuationEffectNotice.AfterOrder <= QgiESGywNkv.Length;
				if (!flag)
				{
					continue;
				}
				attackResInfo = QgiESGywNkv[continuationEffectNotice.AfterOrder - 1];
				bool flag2;
				if (attackResInfo != null)
				{
					byte skillType = attackResInfo.SkillType;
					if (skillType == 1 || skillType == 5)
					{
						flag2 = true;
						goto IL_0099;
					}
				}
				flag2 = false;
				goto IL_0099;
				IL_0099:
				flag = flag2;
			}
		}

		internal void rZ2ESy1Ter5(int order)
		{
			while (BKvESL2gOyp < DVUES5hgEX8.Count && DVUES5hgEX8[BKvESL2gOyp].WQTEcabDvPS() <= order && (order == int.MaxValue || !(DVUES5hgEX8[BKvESL2gOyp].WQTEcabDvPS() >= wi0ESx6WYM8.CHvgUwSJQh3())))
			{
				FightSettlementContext.Death p_ = DVUES5hgEX8[BKvESL2gOyp++];
				T49ESbAoahj(p_.WQTEcabDvPS());
				eMcESH0er15.MIogJNDq96k(s0SESu7vYJx.Round, p_, sufES0RKlw8.State, cH7ESEuicLq);
				if (OZEES860P8a == null || OZEES860P8a.Count <= 0)
				{
					continue;
				}
				foreach (ContinuationEffectNotice item in OZEES860P8a[(p_.WQTEcabDvPS(), p_.iAFEcjNFDrF(), p_.QXPEcmSreBk())])
				{
					eMcESH0er15.RenderContinuationEffect(item, sufES0RKlw8.State, cH7ESEuicLq);
				}
			}
		}

		internal void aI7ESgFVLBx(int order)
		{
			while (mUPESDSRG99 < BcRESOL79gk.Length && BcRESOL79gk[mUPESDSRG99].uYqEoDYtIf3() <= order)
			{
				Entry entry = BcRESOL79gk[mUPESDSRG99++];
				if (entry.uYqEoDYtIf3() > wi0ESx6WYM8.CHvgUwSJQh3())
				{
					continue;
				}
				rZ2ESy1Ter5(entry.uYqEoDYtIf3() - 1);
				T49ESbAoahj(entry.uYqEoDYtIf3() - 1);
				if (entry.wR5EoBEwhZQ())
				{
					uint num = (entry.J5rEoYNhFv7() ? sufES0RKlw8.MyUin : sufES0RKlw8.RivalUin);
					(uint, uint, byte, byte) item = (s0SESu7vYJx.Round, num, (byte)entry.laFEoieB2X8(), (byte)entry.vhREoneVMex());
					if (kR9ESMMO4Y6 == null || kR9ESMMO4Y6.l73EosHpoCI.Add(item))
					{
						eMcESH0er15.KcagJ0QUNHn(num);
					}
				}
				else
				{
					eMcESH0er15.QXMgJEawJWW(sufES0RKlw8.State, entry.J5rEoYNhFv7(), entry.laFEoieB2X8(), entry.vhREoneVMex(), s0SESu7vYJx.Round, cH7ESEuicLq, entry.aNMEoI725Bc, entry.zouEoWjUAt3(), (entry.uYqEoDYtIf3() == int.MaxValue) ? ((bool?)null) : new bool?(wnjESJeQsNf.Contains((entry.uYqEoDYtIf3(), entry.J5rEoYNhFv7() ? sufES0RKlw8.MyUin : sufES0RKlw8.RivalUin, entry.laFEoieB2X8()))), entry.hrgEoULDU3F());
				}
			}
		}

		static CallbackScope15_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_1
	{
		public ReplaceSpirit ytcESiR3T2l;

		static CallbackScope15_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_10
	{
		public uint ee8ES7qwZDe;

		public SpiritState uBHESnHbmQu;

		internal bool vIuESFDlBoh(AttackResInfo a)
		{
			bool flag = a.OffenseId == ee8ES7qwZDe && a.OffenseIndex == uBHESnHbmQu.Index;
			if (flag)
			{
				byte skillType = a.SkillType;
				bool flag2 = ((skillType == 1 || skillType == 5) ? true : false);
				flag = flag2;
			}
			return flag;
		}

		static CallbackScope15_10()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_11
	{
		public SkillCastEvent RqeESVANBA8;

		static CallbackScope15_11()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_2
	{
		public EntryNotice okLESIQcCCp;

		static CallbackScope15_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_3
	{
		public EntryNotice ffsESq2hMoi;

		static CallbackScope15_3()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_4
	{
		public EntryNotice DZlESBeeCNZ;

		public CallbackScope15_0 fuOESjCMfsI;

		internal bool qcdESvmeIHZ(Entry e)
		{
			return e.J5rEoYNhFv7() == (DZlESBeeCNZ.pbtEoPbqcVW().Id == fuOESjCMfsI.sufES0RKlw8.MyUin);
		}

		static CallbackScope15_4()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_5
	{
		public uint JZXESmyWRGy;

		public CallbackScope15_0 Q3QEStm6Zp5;

		internal bool x2sESUm2iSV(int slot)
		{
			CallbackScope15_7 CS_0024_003C_003E8__locals8 = new CallbackScope15_7();
			CS_0024_003C_003E8__locals8.XUJESNLrq4V = this;
			CS_0024_003C_003E8__locals8.QYPESQamWAF = slot;
			return Q3QEStm6Zp5.QgiESGywNkv.Any((AttackResInfo x) => x.OffenseId != 0 && x.OffenseId != CS_0024_003C_003E8__locals8.XUJESNLrq4V.JZXESmyWRGy && x.AttackAffects.Any(delegate(AttackAffect f)
			{
				if (f.Id == CS_0024_003C_003E8__locals8.XUJESNLrq4V.JZXESmyWRGy && f.Index == CS_0024_003C_003E8__locals8.QYPESQamWAF && !f.IsPp)
				{
					HpVar hpVar = f.HpVar;
					if ((object)hpVar == null || hpVar.HitTimes <= 0 || hpVar.HpV >= 0 || hpVar.HpLeft != 0)
					{
						if (!f.HasAllHp || CS_0024_003C_003E8__locals8.QYPESQamWAF < 1 || CS_0024_003C_003E8__locals8.QYPESQamWAF > f.AllSpiritsHp.Count)
						{
							return false;
						}
						return f.AllSpiritsHp[CS_0024_003C_003E8__locals8.QYPESQamWAF - 1] == 0;
					}
					return true;
				}
				return false;
			}));
		}

		static CallbackScope15_5()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_6
	{
		public AttackResInfo AdGESCWXTns;

		public CallbackScope15_0 y54EShbLDuX;

		static CallbackScope15_6()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_7
	{
		public int QYPESQamWAF;

		public CallbackScope15_5 XUJESNLrq4V;

		static CallbackScope15_7()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_8
	{
		public AttackResInfo Fs9ESkjeSEK;

		static CallbackScope15_8()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_9
	{
		public ContinuationEffectNotice Gj2ESsdCHnB;

		public CallbackScope15_0 kNmESTdNsKU;

		static CallbackScope15_9()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope9_0
	{
		public CombatModel hDhESz1HqdK;

		public ReplaceSpirit HhLExbnHAUa;

		static CallbackScope9_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly ConditionalWeakTable<BattleBroadcast, RoundEntryAccumulator> XgvgjgFT0nk;

	private static readonly ConditionalWeakTable<BattleBroadcast, PendingFight> HY0gjHciowr;

	private static SkillActivationKind IZAgBso7Ybj(AttackResInfo P_0, int P_1)
	{
		if (P_0.OffenseIndex != P_0.SkillId)
		{
			if (P_0.OffenseIndex != P_1)
			{
				return SkillActivationKind.Unknown;
			}
			return SkillActivationKind.Passive;
		}
		return SkillActivationKind.Active;
	}

	private static int htygBTJT63N(AttackResInfo P_0, uint P_1)
	{
		if (P_0.OffenseId != P_1)
		{
			if (P_0.DefenseId != P_1)
			{
				return 0;
			}
			return P_0.DefenseIndex;
		}
		if (P_0.SkillType != 2)
		{
			return P_0.OffenseIndex;
		}
		uint skillId = P_0.SkillId;
		if (skillId < 1 || skillId > 6)
		{
			return 0;
		}
		return (int)P_0.SkillId;
	}

	public static void Start(CombatModel model, CombatRules rules, BattleBroadcast broadcast, StartResponse start, CombatCatalog? catalog = null)
	{
		HY0gjHciowr.Remove(broadcast);
		XgvgjgFT0nk.Remove(broadcast);
		model.ApplyStart(start);
		broadcast.Begin(start);
		rules.Reset();
		rules.OnBattleStart(catalog);
		rules.GuardFormula.RefreshPrisonFlame();
		rules.Delay.Begin(start.CombatType > 2 && RecordPolicy.IsPlayer(start.CombatType, start.RivalInfo.Id));
		rules.Blood.OnBattleStart(null);
	}

	private static bool aHngBAIXjAe(CombatModel P_0, CombatRules P_1, BattleBroadcast P_2, CombatCatalog? cat)
	{
		SkillBlindMechanics.PendingSkillBlindChanges pendingSkillBlindChanges = new SkillBlindMechanics.PendingSkillBlindChanges();
		foreach (SkillCastEvent item in P_1.Panlong.ConfirmContinuations())
		{
			if (P_2.OZcgJbnsj2L(item))
			{
				P_1.Blindness.qNvHr4SgGJM(pendingSkillBlindChanges, item.Round, item.Order, item.CasterUin, item.CasterIndex, item.SkillId, item.ImplicitPhase.GetValueOrDefault(), cat);
				P_2.Render(item, P_0.State, cat);
			}
		}
		foreach (ContinuationEffectNotice item2 in P_1.Continuations.liLgwB79pfO())
		{
			if (P_2.Ov5gDzZEd8S(item2))
			{
				P_1.Blindness.qNvHr4SgGJM(pendingSkillBlindChanges, item2.Round, item2.AfterOrder, item2.OwnerUin, item2.SourceIndex, item2.SkillId, item2.Phase, cat);
				P_2.RenderContinuationEffect(item2, P_0.State, cat);
			}
		}
		IReadOnlyList<SkillBlindChangedEvent> readOnlyList = pendingSkillBlindChanges.GyIua7EXD6L();
		foreach (SkillBlindChangedEvent item3 in readOnlyList)
		{
			P_2.Render(item3, P_0.State, cat);
		}
		ContinuationClosureTracker.Closure closure = P_1.LAdgj8I7Zf6().XG1HxF4Lfbm(P_0.Round);
		if ((object)closure != null)
		{
			foreach (ContinuationEffectNotice item4 in closure.NZ4ude0ume1())
			{
				P_2.mmLgJTr71sY(item4, P_0.State, cat);
			}
			foreach (ContinuationClosureTracker.Status item5 in closure.JU1ud7Hy0Dj())
			{
				P_2.of9gJRnLBXL(P_0.Round, item5, P_0.State);
			}
		}
		if (readOnlyList.Count <= 0)
		{
			return (object)closure != null;
		}
		return true;
	}

	public static bool Ready(CombatModel model, CombatRules rules, BattleBroadcast broadcast, CombatCatalog? cat, long now)
	{
		bool flag = YgZgB16ouoB(model, rules, broadcast, cat);
		broadcast.zf2gDRIFr24(model.State, cat);
		rules.Delay.Ready(now);
		bool flag2 = aHngBAIXjAe(model, rules, broadcast, cat);
		flag |= broadcast.sxEgJLqgLAt();
		flag |= broadcast.C8ggJ2AQhe6(model.State, cat);
		bool flag3 = RivalTurnDisplay.BeginRound(model.State, model.Round + 1) || flag || flag2;
		bool flag4 = model.BeginDecision(model.Round + 1);
		if (flag4)
		{
			rules.Blood.RefreshDisplay(cat);
		}
		bool result = (flag3 || flag4) | rules.Blood.BeginDecision(model.Round + 1, cat) | rules.Photography.BeginDecision(model.Round + 1) | rules.Computation.BeginDecision(model.Round + 1) | rules.Crane.BeginDecision(model.Round + 1) | rules.Garuru.BeginDecision(model.Round + 1) | rules.Diana.BeginDecision(model.Round + 1) | rules.FlatHealing.BeginDecision(model.Round + 1) | rules.HealingBlock.BeginDecision(model.Round + 1) | rules.TimedTargets.BeginDecision(model.Round + 1, cat) | rules.HealingRateWindow.BeginDecision(model.Round + 1) | rules.PercentageHealing.BeginDecision(model.Round + 1) | rules.SoulChain.BeginDecision(model.Round + 1) | rules.ImmortalSeals.BeginDecision(model.Round + 1) | rules.FlightDance.BeginDecision(model.Round + 1) | rules.PermanentTargets.BeginDecision(model.Round + 1) | rules.Sea.BeginDecision(model.Round + 1) | rules.GuardLifecycle.BeginDecision(model.Round + 1) | rules.TwinIce.BeginDecision(model.Round + 1) | rules.YakRage.BeginDecision(model.Round + 1) | rules.Morpheus.Refresh(cat) | rules.DragonSoul.Refresh(cat) | rules.CrownGuard.BeginDecision(model.Round + 1) | rules.TimeRewind.BeginDecision(model.Round + 1) | rules.ShadowRewind.BeginDecision(model.Round + 1) | rules.SandGold.BeginDecision(model.Round + 1) | rules.ThunderAngel.BeginDecision(model.Round + 1) | rules.Refraction.BeginDecision(model.Round + 1) | rules.MoonFlux.BeginDecision(model.Round + 1) | rules.FieldResources.BeginDecision(model.Round + 1) | rules.Panlong.Refresh() | rules.Satiety.BeginDecision(model.Round + 1) | rules.PandoraTorrent.BeginDecision(model.Round + 1) | rules.NightKing.RefreshDisplay(cat, model.Round + 1);
		rules.a8wgjSXBbyq();
		return result;
	}

	public static void Switch(CombatModel model, CombatRules rules, BattleBroadcast broadcast, ReplaceSpirit cs, CombatCatalog? cat, long? receivedAtMs = null)
	{
		CallbackScope9_0 CS_0024_003C_003E8__locals52 = new CallbackScope9_0();
		CS_0024_003C_003E8__locals52.hDhESz1HqdK = model;
		CS_0024_003C_003E8__locals52.HhLExbnHAUa = cs;
		YgZgB16ouoB(CS_0024_003C_003E8__locals52.hDhESz1HqdK, rules, broadcast, cat);
		if (CS_0024_003C_003E8__locals52.HhLExbnHAUa.OldIndex != CS_0024_003C_003E8__locals52.HhLExbnHAUa.NewIndex && rules.LAdgj8I7Zf6().HpyHxiMFSIn(CS_0024_003C_003E8__locals52.hDhESz1HqdK.Round))
		{
			List<SpiritState> list = CS_0024_003C_003E8__locals52.hDhESz1HqdK.State.SideOf(CS_0024_003C_003E8__locals52.HhLExbnHAUa.Id);
			if (list != null)
			{
				SpiritState spiritState = CombatModel.Find(list, CS_0024_003C_003E8__locals52.HhLExbnHAUa.OldIndex);
				if (spiritState != null && spiritState.Died)
				{
					broadcast.zf2gDRIFr24(CS_0024_003C_003E8__locals52.hDhESz1HqdK.State, cat);
					aHngBAIXjAe(CS_0024_003C_003E8__locals52.hDhESz1HqdK, rules, broadcast, cat);
					broadcast.sxEgJLqgLAt();
					broadcast.C8ggJ2AQhe6(CS_0024_003C_003E8__locals52.hDhESz1HqdK.State, cat);
				}
			}
		}
		if (CS_0024_003C_003E8__locals52.HhLExbnHAUa.Id == CS_0024_003C_003E8__locals52.hDhESz1HqdK.MyUin && rules.Delay.MyReplacement(receivedAtMs ?? Environment.TickCount64))
		{
			broadcast.DelayNotice(CS_0024_003C_003E8__locals52.hDhESz1HqdK.Round + 1, rules.Delay.Count);
		}
		CS_0024_003C_003E8__locals52.hDhESz1HqdK.ApplyReplaceSpirit(CS_0024_003C_003E8__locals52.HhLExbnHAUa);
		rules.OnReplace(CS_0024_003C_003E8__locals52.HhLExbnHAUa);
		rules.Blood.OnReplace(CS_0024_003C_003E8__locals52.HhLExbnHAUa, cat);
		bool flag = false;
		BuffInfo[] carriedBuffs = null;
		byte oldIndex = CS_0024_003C_003E8__locals52.HhLExbnHAUa.OldIndex;
		if (oldIndex >= 1 && oldIndex <= 6)
		{
			oldIndex = CS_0024_003C_003E8__locals52.HhLExbnHAUa.NewIndex;
			if (oldIndex >= 1 && oldIndex <= 6 && CS_0024_003C_003E8__locals52.HhLExbnHAUa.OldIndex != CS_0024_003C_003E8__locals52.HhLExbnHAUa.NewIndex && (CS_0024_003C_003E8__locals52.HhLExbnHAUa.Id == CS_0024_003C_003E8__locals52.hDhESz1HqdK.MyUin || CS_0024_003C_003E8__locals52.HhLExbnHAUa.Id == CS_0024_003C_003E8__locals52.hDhESz1HqdK.RivalUin))
			{
				RoundEntryAccumulator value = XgvgjgFT0nk.GetValue(broadcast, (BattleBroadcast _) => new RoundEntryAccumulator());
				if (value.XD8Eok7OoEF != broadcast.Generation)
				{
					value.fjrEopBb9vq.Clear();
					value.l73EosHpoCI.Clear();
					value.XD8Eok7OoEF = broadcast.Generation;
				}
				List<EntryNotice> fjrEopBb9vq = value.fjrEopBb9vq;
				fjrEopBb9vq.RemoveAll((EntryNotice n) => !n.XWfEo5nUcoM && n.h2UEoE8gLnX() < CS_0024_003C_003E8__locals52.hDhESz1HqdK.Round + 1);
				value.l73EosHpoCI.RemoveWhere(((uint Round, uint Uin, byte OldIndex, byte NewIndex) n) => n.Round < CS_0024_003C_003E8__locals52.hDhESz1HqdK.Round + 1);
				value.l73EosHpoCI.Remove((CS_0024_003C_003E8__locals52.hDhESz1HqdK.Round + 1, CS_0024_003C_003E8__locals52.HhLExbnHAUa.Id, CS_0024_003C_003E8__locals52.HhLExbnHAUa.OldIndex, CS_0024_003C_003E8__locals52.HhLExbnHAUa.NewIndex));
				List<SpiritState> list2 = ((CS_0024_003C_003E8__locals52.HhLExbnHAUa.Id == CS_0024_003C_003E8__locals52.hDhESz1HqdK.MyUin) ? CS_0024_003C_003E8__locals52.hDhESz1HqdK.MySpirits : CS_0024_003C_003E8__locals52.hDhESz1HqdK.RivalSpirits);
				carriedBuffs = CombatModel.Jnygv7rNp0f(CombatModel.Find(list2, CS_0024_003C_003E8__locals52.HhLExbnHAUa.NewIndex));
				SpiritState spiritState2 = CombatModel.Find(list2, CS_0024_003C_003E8__locals52.HhLExbnHAUa.OldIndex);
				int num;
				if (spiritState2 != null && spiritState2.Id != 0 && spiritState2.Hp > 0)
				{
					spiritState2 = CombatModel.Find(list2, CS_0024_003C_003E8__locals52.HhLExbnHAUa.NewIndex);
					num = ((spiritState2 != null && spiritState2.Id != 0) ? 1 : 0);
				}
				else
				{
					num = 0;
				}
				flag = (byte)num != 0;
				fjrEopBb9vq.RemoveAll((EntryNotice n) => n.h2UEoE8gLnX() == CS_0024_003C_003E8__locals52.hDhESz1HqdK.Round + 1 && n.pbtEoPbqcVW().Id == CS_0024_003C_003E8__locals52.HhLExbnHAUa.Id && n.pbtEoPbqcVW().OldIndex == CS_0024_003C_003E8__locals52.HhLExbnHAUa.OldIndex && n.pbtEoPbqcVW().NewIndex == CS_0024_003C_003E8__locals52.HhLExbnHAUa.NewIndex);
				fjrEopBb9vq.Add(new EntryNotice(CS_0024_003C_003E8__locals52.hDhESz1HqdK.Round + 1, CS_0024_003C_003E8__locals52.HhLExbnHAUa, carriedBuffs)
				{
					XWfEo5nUcoM = flag
				});
			}
		}
		broadcast.dJEgJ5BKD3w(new SpiritSwitchedEvent(CS_0024_003C_003E8__locals52.hDhESz1HqdK.Round, CS_0024_003C_003E8__locals52.HhLExbnHAUa), CS_0024_003C_003E8__locals52.hDhESz1HqdK.State, cat, flag, carriedBuffs);
		foreach (SkillBlindChangedEvent item in rules.Blindness.OnReplace(CS_0024_003C_003E8__locals52.HhLExbnHAUa, CS_0024_003C_003E8__locals52.hDhESz1HqdK.Round + 1))
		{
			broadcast.Render(item, CS_0024_003C_003E8__locals52.hDhESz1HqdK.State, cat);
		}
	}

	private static bool YgZgB16ouoB(CombatModel P_0, CombatRules P_1, BattleBroadcast P_2, CombatCatalog? cat)
	{
		if (!HY0gjHciowr.TryGetValue(P_2, out var value))
		{
			return false;
		}
		HY0gjHciowr.Remove(P_2);
		return Settle(P_0, P_1, P_2, value.Frame, cat, value.vgIEMEgquKN, value.x8pEMu8d7tE());
	}

	internal static bool f3hgBfBRxt0(CombatModel P_0, CombatRules P_1, BattleBroadcast P_2, FightResult P_3, CombatCatalog? cat, Action<string>? trace, long? P_6 = null)
	{
		if (P_3.Round < P_0.Round)
		{
			return false;
		}
		if (HY0gjHciowr.TryGetValue(P_2, out var value))
		{
			if (P_3.Round < value.Frame.Round)
			{
				return false;
			}
			if (P_3.Round == value.Frame.Round)
			{
				HY0gjHciowr.Remove(P_2);
				P_3 = odogBzOw9vt(value.Frame, P_3);
				if (P_3.CombatResInfo == null)
				{
					ConditionalWeakTable<BattleBroadcast, PendingFight> hY0gjHciowr = HY0gjHciowr;
					PendingFight pendingFight = value.N5dEo1Ua4L4();
					pendingFight.Frame = P_3;
					hY0gjHciowr.Add(P_2, pendingFight);
					return true;
				}
				return Settle(P_0, P_1, P_2, P_3, cat, trace, value.x8pEMu8d7tE());
			}
			YgZgB16ouoB(P_0, P_1, P_2, cat);
		}
		if (P_3.CombatResInfo == null)
		{
			FightSettlementContext fightSettlementContext = FightSettlementContext.QhagUBJr0RH(P_0.State, P_3, P_0);
			if (fightSettlementContext.ghFgUQqgkFF() || (P_2.ShowExtras && fightSettlementContext.xmKgUmDnQNx().Count != 0))
			{
				HY0gjHciowr.Add(P_2, new PendingFight(P_3, trace, P_6 ?? Environment.TickCount64));
				return true;
			}
		}
		return Settle(P_0, P_1, P_2, P_3, cat, trace, P_6, P_3.CombatResInfo == null);
	}

	private static FightResult odogBzOw9vt(FightResult P_0, FightResult P_1)
	{
		string[] array = P_0.Blocks.Select((FightBlock value) => JsonSerializer.Serialize(value)).ToArray();
		string[] array2 = P_1.Blocks.Select((FightBlock value) => JsonSerializer.Serialize(value)).ToArray();
		int num = Math.Min(array.Length, array2.Length);
		while (num > 0 && !array.AsSpan(array.Length - num).SequenceEqual(array2.AsSpan(0, num)))
		{
			num--;
		}
		FightResult fightResult = P_1.VyBgWfSvfdb();
		fightResult.Blocks.AddRange(P_0.Blocks.Take(array.Length - num));
		fightResult.Blocks.AddRange(P_1.Blocks);
		return fightResult;
	}

	public static bool Settle(CombatModel model, CombatRules rules, BattleBroadcast broadcast, FightResult result, CombatCatalog? cat, Action<string>? trace, long? receivedAtMs = null, bool partialReport = false)
	{
		int num = 0;
		IEnumerator<SkillCastEvent> enumerator = null;
		SkillBlindMechanics.PendingSkillBlindChanges pendingSkillBlindChanges = null;
		SummaryGuardTracker.OpeningField p_ = default(SummaryGuardTracker.OpeningField);
		HashSet<uint> p_2 = null;
		CombatResultInfo combatResultInfo = null;
		bool[] array = null;
		HashSet<uint> interruptedOwners = null;
		SkillEffectEvidenceTracker skillEffectEvidenceTracker = null;
		IReadOnlyList<ContinuationEffectNotice> second = null;
		IReadOnlyList<BattleEvent> readOnlyList = null;
		bool flag = false;
		CallbackScope15_10 callbackScope15_ = null;
		AttackResInfo attackResInfo = null;
		bool flag2 = false;
		EntryNotice[] array2 = null;
		CallbackScope15_4 callbackScope15_2 = null;
		IEnumerator<EntryNotice> enumerator2 = null;
		Dictionary<int, SkillCastEvent> dictionary = null;
		ContinuationEffectNotice[] array3 = null;
		ContinuationEffectNotice continuationEffectNotice = null;
		while (true)
		{
			CallbackScope15_0 CS_0024_003C_003E8__locals497 = new CallbackScope15_0();
			while (true)
			{
				CS_0024_003C_003E8__locals497.eMcESH0er15 = broadcast;
				while (true)
				{
					IL_008c:
					CS_0024_003C_003E8__locals497.sufES0RKlw8 = model;
					while (true)
					{
						IL_300f:
						CS_0024_003C_003E8__locals497.cH7ESEuicLq = cat;
						while (true)
						{
							IL_00b1:
							CS_0024_003C_003E8__locals497.s0SESu7vYJx = result;
							CS_0024_003C_003E8__locals497.WvjESKVg24U = rules;
							while (true)
							{
								IL_00d3:
								if (CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round >= CS_0024_003C_003E8__locals497.sufES0RKlw8.Round)
								{
									while (true)
									{
										IL_0108:
										if (CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round > CS_0024_003C_003E8__locals497.sufES0RKlw8.Round)
										{
											goto IL_2f39;
										}
										goto IL_013e;
										IL_013e:
										while (true)
										{
											IL_013e_2:
											bool flag3 = CS_0024_003C_003E8__locals497.WvjESKVg24U.Delay.Settle(receivedAtMs ?? Environment.TickCount64);
											while (true)
											{
												IL_0176:
												int myActiveIndex = CS_0024_003C_003E8__locals497.sufES0RKlw8.MyActiveIndex;
												int rivalActiveIndex = CS_0024_003C_003E8__locals497.sufES0RKlw8.RivalActiveIndex;
												while (true)
												{
													IL_01a1:
													XgvgjgFT0nk.TryGetValue(CS_0024_003C_003E8__locals497.eMcESH0er15, out CS_0024_003C_003E8__locals497.kR9ESMMO4Y6);
													while (true)
													{
														IL_01cc:
														if (CS_0024_003C_003E8__locals497.kR9ESMMO4Y6 == null || CS_0024_003C_003E8__locals497.kR9ESMMO4Y6.XD8Eok7OoEF == CS_0024_003C_003E8__locals497.eMcESH0er15.Generation)
														{
															goto IL_022d;
														}
														XgvgjgFT0nk.Remove(CS_0024_003C_003E8__locals497.eMcESH0er15);
														goto IL_2efc;
														IL_022d:
														while (true)
														{
															IL_022d_2:
															if (CS_0024_003C_003E8__locals497.kR9ESMMO4Y6 == null)
															{
																goto IL_0249;
															}
															goto IL_1eac;
															IL_1eac:
															enumerator2 = CS_0024_003C_003E8__locals497.kR9ESMMO4Y6.fjrEopBb9vq.Where((EntryNotice n) => n.XWfEo5nUcoM && n.h2UEoE8gLnX() < CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round).GetEnumerator();
															int num2 = 47;
															goto IL_18e8;
															IL_1ef6:
															if (num < array.Length)
															{
																goto IL_2e76;
															}
															goto IL_1fb9;
															IL_157d:
															attackResInfo = CS_0024_003C_003E8__locals497.s0SESu7vYJx.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>().FirstOrDefault(delegate(AttackResInfo a)
															{
																byte skillType = a.SkillType;
																return skillType >= 1 && skillType <= 4;
															});
															goto IL_1e97;
															IL_18e8:
															int num3 = num2;
															while (true)
															{
																switch (num3)
																{
																case 50:
																	break;
																case 67:
																	goto IL_008c;
																case 20:
																	goto IL_00b1;
																case 84:
																	goto IL_00d3;
																case 76:
																	goto IL_0108;
																case 83:
																	goto IL_013e_2;
																case 48:
																	goto IL_0176;
																case 114:
																	goto IL_01a1;
																case 66:
																	goto IL_01cc;
																case 2:
																case 34:
																	goto IL_022d_2;
																case 27:
																	goto IL_0249;
																case 10:
																case 13:
																	goto IL_0299;
																case 15:
																	goto IL_02df;
																case 57:
																	goto IL_03cf;
																case 124:
																	goto IL_0409;
																case 82:
																	goto IL_0445;
																case 85:
																	goto IL_0470;
																case 55:
																	goto IL_0499;
																case 46:
																	goto IL_04f7;
																case 81:
																	goto IL_04fe;
																case 8:
																	goto IL_0518;
																case 22:
																	goto IL_0526;
																case 72:
																	goto IL_054f;
																case 104:
																	goto IL_057a;
																case 87:
																	goto IL_05ac;
																case 62:
																	goto IL_05de;
																case 122:
																	goto IL_0610;
																case 32:
																	goto IL_063d;
																case 120:
																	goto IL_0718;
																case 37:
																	goto IL_0750;
																case 60:
																	goto IL_0782;
																case 49:
																	goto IL_07b4;
																case 111:
																	goto IL_0816;
																case 63:
																	goto IL_0848;
																case 101:
																	goto IL_087a;
																case 126:
																	goto IL_08ac;
																case 11:
																	goto IL_08de;
																case 44:
																	goto IL_0910;
																case 90:
																	goto IL_0942;
																case 61:
																	goto IL_09d4;
																case 16:
																	goto IL_0a06;
																case 42:
																	goto IL_0a68;
																case 43:
																	goto IL_0a9a;
																case 25:
																	goto IL_0b7e;
																case 106:
																	goto IL_0c38;
																case 17:
																	goto IL_0c8e;
																default:
																	goto IL_0ce4;
																case 93:
																	goto IL_0d3a;
																case 121:
																	goto IL_0d9c;
																case 79:
																	goto IL_0dce;
																case 136:
																	goto IL_0e06;
																case 88:
																	goto IL_0e38;
																case 6:
																	goto IL_0e6a;
																case 31:
																	goto IL_0e9a;
																case 23:
																	goto IL_0f5e;
																case 65:
																	goto IL_1000;
																case 89:
																	goto IL_1024;
																case 91:
																	goto IL_1054;
																case 4:
																	goto IL_109c;
																case 41:
																	goto IL_10e7;
																case 78:
																	goto IL_118c;
																case 100:
																	goto IL_11be;
																case 75:
																	goto IL_1244;
																case 94:
																	goto IL_1268;
																case 116:
																	goto IL_1328;
																case 110:
																	goto IL_1362;
																case 14:
																	goto IL_138f;
																case 40:
																	goto IL_13be;
																case 77:
																	goto IL_13d7;
																case 52:
																	goto IL_1406;
																case 123:
																	goto IL_1498;
																case 96:
																	goto IL_14d9;
																case 53:
																	goto IL_14ee;
																case 69:
																	goto IL_1505;
																case 24:
																	goto IL_1563;
																case 95:
																	goto IL_157d;
																case 18:
																	goto IL_15e2;
																case 64:
																	goto IL_1625;
																case 119:
																	goto IL_1812;
																case 7:
																case 74:
																	goto IL_1845;
																case 28:
																	goto IL_1861;
																case 70:
																	goto IL_18a8;
																case 107:
																	goto IL_18c4;
																case 3:
																	callbackScope15_2.fuOESjCMfsI.MrEEMlBGwsW(callbackScope15_2.DZlESBeeCNZ);
																	goto case 56;
																case 58:
																	num = 0;
																	goto case 105;
																case 86:
																	if (callbackScope15_2.fuOESjCMfsI.tmEEMkwkxSg(callbackScope15_2.DZlESBeeCNZ))
																	{
																		goto IL_1e77;
																	}
																	goto case 73;
																case 105:
																case 108:
																	if (num >= array2.Length)
																	{
																		goto IL_1f17;
																	}
																	callbackScope15_2 = new CallbackScope15_4();
																	callbackScope15_2.fuOESjCMfsI = CS_0024_003C_003E8__locals497;
																	callbackScope15_2.DZlESBeeCNZ = array2[num];
																	goto case 86;
																case 73:
																	if (!callbackScope15_2.fuOESjCMfsI.yhSESSBF05q.Any(callbackScope15_2.qcdESvmeIHZ))
																	{
																		goto case 3;
																	}
																	goto IL_1e77;
																case 56:
																	num++;
																	goto case 105;
																case 47:
																	try
																	{
																		while (enumerator2.MoveNext())
																		{
																			EntryNotice current = enumerator2.Current;
																			CS_0024_003C_003E8__locals497.MrEEMlBGwsW(current);
																		}
																	}
																	finally
																	{
																		enumerator2?.Dispose();
																	}
																	goto IL_0249;
																case 1117:
																	continue;
																case 109:
																	goto IL_1e97;
																case 71:
																	goto IL_1eac;
																case 0:
																case 80:
																	goto IL_1f0d;
																case 30:
																	goto IL_1f17;
																case 29:
																	goto IL_1f7b;
																case 102:
																	goto IL_1f8c;
																case 125:
																	goto IL_1f94;
																case 112:
																	goto IL_1fb9;
																case 127:
																	goto IL_1fd0;
																case 129:
																	goto IL_1fdf;
																case 21:
																	goto IL_2021;
																case 113:
																	goto IL_206b;
																case 97:
																	goto IL_2297;
																case 38:
																	goto IL_22a6;
																case 115:
																	goto IL_22ea;
																case 59:
																	goto IL_2a84;
																case 1:
																	goto IL_2af8;
																case 19:
																	goto IL_2b90;
																case 36:
																	goto IL_2baf;
																case 92:
																	goto IL_2bce;
																case 68:
																	goto IL_2bdd;
																case 35:
																	goto IL_2e1d;
																case 33:
																	goto IL_2e2d;
																case 128:
																	goto IL_2e31;
																case 26:
																case 99:
																	goto IL_2e48;
																case 117:
																	goto IL_2e53;
																case 98:
																	goto IL_2e76;
																case 54:
																	goto IL_2e81;
																case 39:
																	goto IL_2e9c;
																case 12:
																	goto IL_2efc;
																case 103:
																	goto IL_2f39;
																case 5:
																	goto IL_2fb1;
																case 9:
																	goto IL_2ff4;
																case 45:
																	goto IL_300f;
																case 51:
																	goto end_IL_007a;
																	IL_1e77:
																	callbackScope15_2.DZlESBeeCNZ.XWfEo5nUcoM = false;
																	goto case 56;
																}
																break;
															}
															break;
															IL_04f7:
															num = 0;
															goto IL_1ef6;
															IL_0249:
															CS_0024_003C_003E8__locals497.kR9ESMMO4Y6?.fjrEopBb9vq.RemoveAll((EntryNotice n) => n.h2UEoE8gLnX() < CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round);
															goto IL_0299;
															IL_2297:
															callbackScope15_ = new CallbackScope15_10();
															goto IL_18c4;
															IL_1e97:
															if (attackResInfo != null)
															{
																goto IL_1f7b;
															}
															goto IL_1f8c;
															IL_2e76:
															flag2 = array[num];
															goto IL_2297;
															IL_0299:
															CS_0024_003C_003E8__locals497.kR9ESMMO4Y6?.l73EosHpoCI.RemoveWhere(((uint Round, uint Uin, byte OldIndex, byte NewIndex) n) => n.Round < CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round);
															goto IL_03cf;
															IL_1f7b:
															flag = attackResInfo.SkillType == 4;
															goto IL_1505;
															IL_1500:
															flag = false;
															goto IL_1505;
															IL_1f8c:
															flag = false;
															goto IL_1505;
															IL_03cf:
															CS_0024_003C_003E8__locals497.DU6ESP9MWD8 = CS_0024_003C_003E8__locals497.eMcESH0er15.KUmgDNSIceO(CS_0024_003C_003E8__locals497.sufES0RKlw8, CS_0024_003C_003E8__locals497.s0SESu7vYJx);
															goto IL_0409;
															IL_0409:
															CS_0024_003C_003E8__locals497.eMcESH0er15.T6QgJwcZUBE(CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
															goto IL_0445;
															IL_0445:
															p_ = SummaryGuardTracker.MEog1D3gbJU(CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round);
															goto IL_0470;
															IL_0470:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations.zIxgwvC2J93(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round);
															goto IL_0499;
															IL_0499:
															HashSet<uint> hashSet;
															if (!CS_0024_003C_003E8__locals497.DU6ESP9MWD8.wi2gqyHa9Yj.ghFgUQqgkFF())
															{
																hashSet = new HashSet<uint>();
															}
															else
															{
																HashSet<uint> hashSet2 = new HashSet<uint>();
																hashSet2.Add(CS_0024_003C_003E8__locals497.sufES0RKlw8.MyUin);
																hashSet2.Add(CS_0024_003C_003E8__locals497.sufES0RKlw8.RivalUin);
																hashSet = hashSet2;
															}
															p_2 = hashSet;
															goto IL_0526;
															IL_1563:
															if (callbackScope15_.uBHESnHbmQu == null)
															{
																goto IL_1f0d;
															}
															goto IL_18a8;
															IL_18c4:
															callbackScope15_.uBHESnHbmQu = CS_0024_003C_003E8__locals497.sufES0RKlw8.State.ActiveOf(flag2);
															goto IL_1563;
															IL_1505:
															CS_0024_003C_003E8__locals497.yhSESSBF05q = new List<Entry>();
															CS_0024_003C_003E8__locals497.QgiESGywNkv = CS_0024_003C_003E8__locals497.s0SESu7vYJx.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>().ToArray();
															goto IL_15e2;
															IL_0526:
															interruptedOwners = ControlGuard.InterruptedOwners(CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.s0SESu7vYJx);
															goto IL_054f;
															IL_054f:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.ObserveGangQiRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
															goto IL_057a;
															IL_057a:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.NightKing.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_05ac;
															IL_05ac:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.A101Guard.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_05de;
															IL_05de:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.GuardFormula.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_0610;
															IL_0610:
															skillEffectEvidenceTracker = CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations.BxbgwkQxXTx();
															skillEffectEvidenceTracker.u0ngCIIVHX4(CS_0024_003C_003E8__locals497.DU6ESP9MWD8);
															goto IL_063d;
															IL_063d:
															CS_0024_003C_003E8__locals497.eMcESH0er15.TqHgD2TEVDa(CS_0024_003C_003E8__locals497.DU6ESP9MWD8, CS_0024_003C_003E8__locals497.sufES0RKlw8, CS_0024_003C_003E8__locals497.cH7ESEuicLq, (AttackResInfo action) => CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations.nCWgw2FZXrQ(action, CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, CS_0024_003C_003E8__locals497.DU6ESP9MWD8), CS_0024_003C_003E8__locals497.WvjESKVg24U.NightKing.ty2Hglt0nY4, p_2, CS_0024_003C_003E8__locals497.WvjESKVg24U.A101Guard.YQ4gOf2WJhM, CS_0024_003C_003E8__locals497.WvjESKVg24U.GuardFormula, skillEffectEvidenceTracker);
															CS_0024_003C_003E8__locals497.eMcESH0er15.SwsgJyCeWJf(CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round);
															goto IL_0718;
															IL_18a8:
															if (callbackScope15_.uBHESnHbmQu.Died)
															{
																goto IL_1f0d;
															}
															goto IL_1625;
															IL_15e2:
															if (flag)
															{
																goto IL_1845;
															}
															CS_0024_003C_003E8__locals497.snbEMAWWlVi(mine: true, CS_0024_003C_003E8__locals497.sufES0RKlw8.MyUin, myActiveIndex, CS_0024_003C_003E8__locals497.sufES0RKlw8.MyActiveIndex);
															goto IL_1812;
															IL_0718:
															pendingSkillBlindChanges = CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.KyKHrD9BNR8(CS_0024_003C_003E8__locals497.DU6ESP9MWD8, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace, skillEffectEvidenceTracker);
															goto IL_0750;
															IL_0750:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Photography.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_0782;
															IL_0782:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Computation.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_07b4;
															IL_07b4:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Sea.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															CS_0024_003C_003E8__locals497.WvjESKVg24U.TwinIce.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_0816;
															IL_0816:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.YakRage.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_0848;
															IL_0848:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Morpheus.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_087a;
															IL_087a:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.DragonSoul.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_08ac;
															IL_08ac:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.DessertGuard.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_08de;
															IL_08de:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.CrownGuard.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_0910;
															IL_0910:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.DawnGuard.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_0942;
															IL_0942:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.GuardLifecycle.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															CS_0024_003C_003E8__locals497.WvjESKVg24U.TimeRewind.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															CS_0024_003C_003E8__locals497.WvjESKVg24U.ShadowRewind.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_09d4;
															IL_09d4:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.SandGold.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_0a06;
															IL_0a06:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.ThunderAngel.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															CS_0024_003C_003E8__locals497.WvjESKVg24U.MoonFlux.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_0a68;
															IL_0a68:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.FieldResources.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_0a9a;
															IL_0a9a:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Panlong.ObserveRound(CS_0024_003C_003E8__locals497.DU6ESP9MWD8, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															CS_0024_003C_003E8__locals497.WvjESKVg24U.ExplicitContinuations.ObserveRound(CS_0024_003C_003E8__locals497.DU6ESP9MWD8);
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations.ObserveRound(CS_0024_003C_003E8__locals497.DU6ESP9MWD8, CS_0024_003C_003E8__locals497.cH7ESEuicLq, (AttackResInfo action, int order) => CS_0024_003C_003E8__locals497.eMcESH0er15.MbCgDkBaNy6(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, action), (AttackResInfo action, int order) => CS_0024_003C_003E8__locals497.eMcESH0er15.yjwgDpqxGkb(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, action), CS_0024_003C_003E8__locals497.WvjESKVg24U.ovDgjuSHh55);
															goto IL_0b7e;
															IL_1845:
															if (CS_0024_003C_003E8__locals497.kR9ESMMO4Y6 != null)
															{
																goto IL_1861;
															}
															goto IL_1f17;
															IL_1812:
															CS_0024_003C_003E8__locals497.snbEMAWWlVi(mine: false, CS_0024_003C_003E8__locals497.sufES0RKlw8.RivalUin, rivalActiveIndex, CS_0024_003C_003E8__locals497.sufES0RKlw8.RivalActiveIndex);
															goto IL_1845;
															IL_22ea:
															using (CS_0024_003C_003E8__locals497.eMcESH0er15.SGPgJ3Tw2ja())
															{
																foreach (BattleEvent item in readOnlyList)
																{
																	if (flag || item is RoundEndedEvent)
																	{
																		continue;
																	}
																	CallbackScope15_11 CS_0024_003C_003E8__locals498 = new CallbackScope15_11();
																	CS_0024_003C_003E8__locals498.RqeESVANBA8 = item as SkillCastEvent;
																	if ((object)CS_0024_003C_003E8__locals498.RqeESVANBA8 == null)
																	{
																		CS_0024_003C_003E8__locals497.eMcESH0er15.Render(item, CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
																		continue;
																	}
																	CS_0024_003C_003E8__locals497.aI7ESgFVLBx(CS_0024_003C_003E8__locals498.RqeESVANBA8.Order);
																	CS_0024_003C_003E8__locals497.rZ2ESy1Ter5(CS_0024_003C_003E8__locals498.RqeESVANBA8.Order - 1);
																	CS_0024_003C_003E8__locals497.T49ESbAoahj(CS_0024_003C_003E8__locals498.RqeESVANBA8.Order - 1);
																	CS_0024_003C_003E8__locals497.fUQEMThmA8m(CS_0024_003C_003E8__locals498.RqeESVANBA8.Order - 1);
																	SkillCastEvent skillCastEvent = dictionary[CS_0024_003C_003E8__locals498.RqeESVANBA8.Order];
																	int num4;
																	if ((object)skillCastEvent != null && skillCastEvent.SkillId == 3229 && skillCastEvent.SkillType == 1)
																	{
																		byte? targetLock = skillCastEvent.TargetLock;
																		if (targetLock.HasValue && targetLock == byte.MaxValue)
																		{
																			num4 = (CS_0024_003C_003E8__locals497.DVUES5hgEX8.Any((FightSettlementContext.Death d) => d.WQTEcabDvPS() == CS_0024_003C_003E8__locals498.RqeESVANBA8.Order && d.iAFEcjNFDrF() == CS_0024_003C_003E8__locals498.RqeESVANBA8.CasterUin && !d.PEfEcC9EoTD() && Math.Abs(d.QXPEcmSreBk() - CS_0024_003C_003E8__locals498.RqeESVANBA8.CasterIndex) == 1) ? 1 : 0);
																			goto IL_24e9;
																		}
																	}
																	num4 = 0;
																	goto IL_24e9;
																	IL_24e9:
																	bool flag4 = (byte)num4 != 0;
																	CS_0024_003C_003E8__locals497.eMcESH0er15.YfAgJomJb8J(CS_0024_003C_003E8__locals497.WvjESKVg24U.Garuru.mQMgp2pwJbL(skillCastEvent), CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.cH7ESEuicLq, flag4 ? ((Action<int>)delegate(int order)
																	{
																		while (CS_0024_003C_003E8__locals497.BKvESL2gOyp < CS_0024_003C_003E8__locals497.DVUES5hgEX8.Count && CS_0024_003C_003E8__locals497.DVUES5hgEX8[CS_0024_003C_003E8__locals497.BKvESL2gOyp].WQTEcabDvPS() <= order && (order == int.MaxValue || !(CS_0024_003C_003E8__locals497.DVUES5hgEX8[CS_0024_003C_003E8__locals497.BKvESL2gOyp].WQTEcabDvPS() >= CS_0024_003C_003E8__locals497.wi0ESx6WYM8.CHvgUwSJQh3())))
																		{
																			FightSettlementContext.Death p_4 = CS_0024_003C_003E8__locals497.DVUES5hgEX8[CS_0024_003C_003E8__locals497.BKvESL2gOyp++];
																			CS_0024_003C_003E8__locals497.T49ESbAoahj(p_4.WQTEcabDvPS());
																			CS_0024_003C_003E8__locals497.eMcESH0er15.MIogJNDq96k(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, p_4, CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
																			if (CS_0024_003C_003E8__locals497.OZEES860P8a != null && CS_0024_003C_003E8__locals497.OZEES860P8a.Count > 0)
																			{
																				foreach (ContinuationEffectNotice item2 in CS_0024_003C_003E8__locals497.OZEES860P8a[(p_4.WQTEcabDvPS(), p_4.iAFEcjNFDrF(), p_4.QXPEcmSreBk())])
																				{
																					CS_0024_003C_003E8__locals497.eMcESH0er15.RenderContinuationEffect(item2, CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
																				}
																			}
																		}
																	}) : null);
																	CS_0024_003C_003E8__locals497.eMcESH0er15.m8PgJCcswt2(CS_0024_003C_003E8__locals498.RqeESVANBA8);
																	foreach (SkillCastEvent item3 in CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.FoldedSettlements(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, CS_0024_003C_003E8__locals498.RqeESVANBA8.Order))
																	{
																		CS_0024_003C_003E8__locals497.eMcESH0er15.Render(item3, CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
																	}
																	CS_0024_003C_003E8__locals497.fUQEMThmA8m(CS_0024_003C_003E8__locals498.RqeESVANBA8.Order);
																}
																if (!flag)
																{
																	CS_0024_003C_003E8__locals497.aI7ESgFVLBx(int.MaxValue);
																}
																if (!flag)
																{
																	CS_0024_003C_003E8__locals497.T49ESbAoahj(int.MaxValue);
																	CS_0024_003C_003E8__locals497.fUQEMThmA8m(int.MaxValue);
																	foreach (SkillCastEvent item4 in CS_0024_003C_003E8__locals497.WvjESKVg24U.Panlong.FoldedSettlements(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round))
																	{
																		CS_0024_003C_003E8__locals497.eMcESH0er15.Render(item4, CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
																	}
																}
																bool flag5 = CS_0024_003C_003E8__locals497.DU6ESP9MWD8.wi2gqyHa9Yj.eXfgUXlYe6X();
																bool flag6 = CS_0024_003C_003E8__locals497.eMcESH0er15.PKWgJXYfmt7(CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.s0SESu7vYJx);
																if (!flag5)
																{
																	CS_0024_003C_003E8__locals497.eMcESH0er15.HSIgJddST6k(CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
																}
																else
																{
																	CS_0024_003C_003E8__locals497.eMcESH0er15.C8ggJ2AQhe6(CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
																}
																CS_0024_003C_003E8__locals497.rZ2ESy1Ter5(int.MaxValue);
																if (flag3 && !flag5)
																{
																	CS_0024_003C_003E8__locals497.eMcESH0er15.DelayNotice(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, CS_0024_003C_003E8__locals497.WvjESKVg24U.Delay.Count);
																}
																if (!flag5 && (!flag || !CS_0024_003C_003E8__locals497.eMcESH0er15.ShowExtras))
																{
																	CS_0024_003C_003E8__locals497.eMcESH0er15.RenderRoundTail(CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.cH7ESEuicLq, immediateConfirmed: true);
																}
																if (flag6 && !flag5)
																{
																	CS_0024_003C_003E8__locals497.eMcESH0er15.C8ggJ2AQhe6(CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
																}
																foreach (BattleEvent item5 in readOnlyList)
																{
																	if (item5 is RoundEndedEvent)
																	{
																		CS_0024_003C_003E8__locals497.eMcESH0er15.Render(item5, CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
																	}
																}
																combatResultInfo = CS_0024_003C_003E8__locals497.s0SESu7vYJx.CombatResInfo;
																if (combatResultInfo != null && combatResultInfo.Finished != 0)
																{
																	if (CS_0024_003C_003E8__locals497.WvjESKVg24U.Delay.Snapshot.Active && CS_0024_003C_003E8__locals497.WvjESKVg24U.Delay.Count > 0)
																	{
																		CS_0024_003C_003E8__locals497.eMcESH0er15.MMbgJaAmacd(CS_0024_003C_003E8__locals497.WvjESKVg24U.Delay.Count);
																	}
																	CS_0024_003C_003E8__locals497.WvjESKVg24U.Delay.Stop();
																}
																return true;
															}
															IL_1861:
															array2 = CS_0024_003C_003E8__locals497.kR9ESMMO4Y6.fjrEopBb9vq.Where((EntryNotice n) => n.XWfEo5nUcoM && n.h2UEoE8gLnX() == CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round && !CS_0024_003C_003E8__locals497.VnoEM93mi10(n) && CS_0024_003C_003E8__locals497.rTxEMpmhxfY(n)).ToArray();
															num2 = 58;
															goto IL_18e8;
															IL_0b7e:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Refraction.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace, CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations.IsConfirmedContinuation);
															CS_0024_003C_003E8__locals497.WvjESKVg24U.FlightDance.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, trace);
															CS_0024_003C_003E8__locals497.WvjESKVg24U.MirrorPhoenix.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, (AttackResInfo a, int order) => CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.HasImplicitUse(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a) && !CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.StartsImplicitCycle(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a), trace);
															goto IL_0c38;
															IL_1f17:
															CS_0024_003C_003E8__locals497.BcRESOL79gk = CS_0024_003C_003E8__locals497.yhSESSBF05q.OrderBy((Entry e) => e.uYqEoDYtIf3()).ToArray();
															CS_0024_003C_003E8__locals497.mUPESDSRG99 = 0;
															CS_0024_003C_003E8__locals497.C9BESoYsmMS = 0;
															dictionary = new Dictionary<int, SkillCastEvent>();
															goto IL_1f94;
															IL_1625:
															callbackScope15_.ee8ES7qwZDe = (flag2 ? CS_0024_003C_003E8__locals497.sufES0RKlw8.MyUin : CS_0024_003C_003E8__locals497.sufES0RKlw8.RivalUin);
															foreach (GuardState guard in callbackScope15_.uBHESnHbmQu.Guards)
															{
																bool flag7 = guard.Permanent;
																if (!flag7)
																{
																	uint skillId = guard.SkillId;
																	bool flag8 = ((skillId == 2997 || skillId == 3268) ? true : false);
																	flag7 = flag8;
																}
																if (!flag7 && guard.StartedAtRound != 0 && guard.StartedAtRound < CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round && guard.LastSettledRound == CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round)
																{
																	int num5 = ImplicitContinuationCatalog.OTFHDqtTUMT(guard);
																	int num6 = Array.FindLastIndex(CS_0024_003C_003E8__locals497.QgiESGywNkv, callbackScope15_.vIuESFDlBoh);
																	int num7 = ((num6 < 0) ? CS_0024_003C_003E8__locals497.QgiESGywNkv.Length : (num6 + 1));
																	if (num5 > 0 && CS_0024_003C_003E8__locals497.DU6ESP9MWD8.wi2gqyHa9Yj.xrRgUqoOviR(num7, callbackScope15_.ee8ES7qwZDe, (byte)callbackScope15_.uBHESnHbmQu.Index, guard.SkillId))
																	{
																		CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.qNvHr4SgGJM(pendingSkillBlindChanges, CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, num7, callbackScope15_.ee8ES7qwZDe, (byte)callbackScope15_.uBHESnHbmQu.Index, guard.SkillId, num5, CS_0024_003C_003E8__locals497.cH7ESEuicLq, P_8: false, P_9: true);
																	}
																}
															}
															goto IL_1f0d;
															IL_0c38:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Crane.ObserveRound(CS_0024_003C_003E8__locals497.DU6ESP9MWD8, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace, (AttackResInfo a, int order) => CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.HasImplicitUse(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a));
															goto IL_0c8e;
															IL_2a84:
															if (CS_0024_003C_003E8__locals497.OZEES860P8a != null && CS_0024_003C_003E8__locals497.OZEES860P8a.Count > 0)
															{
																CS_0024_003C_003E8__locals497.FlIEScoOyiD = CS_0024_003C_003E8__locals497.FlIEScoOyiD.Where((ContinuationEffectNotice n) => !n.OnDeath).ToArray();
															}
															goto IL_22a6;
															IL_2af8:
															CS_0024_003C_003E8__locals497.DVUES5hgEX8 = CS_0024_003C_003E8__locals497.wi0ESx6WYM8.xmKgUmDnQNx();
															CS_0024_003C_003E8__locals497.OZEES860P8a = ((CS_0024_003C_003E8__locals497.DVUES5hgEX8.Count == 0) ? null : CS_0024_003C_003E8__locals497.FlIEScoOyiD.Where((ContinuationEffectNotice n) => n.OnDeath).ToLookup((ContinuationEffectNotice n) => (AfterOrder: n.AfterOrder, OwnerUin: n.OwnerUin, SourceIndex: n.SourceIndex)));
															goto IL_2a84;
															IL_0c8e:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Youling.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace, (AttackResInfo a, int order) => CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.HasImplicitUse(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a) && !CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.StartsImplicitCycle(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a));
															goto IL_0ce4;
															IL_1fd0:
															enumerator = readOnlyList.OfType<SkillCastEvent>().GetEnumerator();
															goto IL_1fdf;
															IL_1f94:
															if (!flag)
															{
																goto IL_1fd0;
															}
															CS_0024_003C_003E8__locals497.eMcESH0er15.zf2gDRIFr24();
															goto IL_206b;
															IL_0ce4:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Garuru.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace, (AttackResInfo a, int order) => CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations.IsConfirmedContinuation(a, order) || CS_0024_003C_003E8__locals497.eMcESH0er15.MbCgDkBaNy6(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a) || (CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.HasImplicitUse(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a) && !CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.StartsImplicitCycle(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a)));
															goto IL_0d3a;
															IL_2021:
															CS_0024_003C_003E8__locals497.eMcESH0er15.bBUgD1qyvou(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.sufES0RKlw8.State, dictionary.Values, partialReport, CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations);
															goto IL_206b;
															IL_1fdf:
															try
															{
																while (enumerator.MoveNext())
																{
																	SkillCastEvent current7 = enumerator.Current;
																	dictionary.Add(current7.Order, CS_0024_003C_003E8__locals497.IZEEMzWhKyQ(current7));
																}
															}
															finally
															{
																enumerator?.Dispose();
															}
															goto IL_2021;
															IL_0d3a:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Diana.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Satiety.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_0d9c;
															IL_0d9c:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.SpiritLure.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_0dce;
															IL_0dce:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.PandoraTorrent.ObserveRound(CS_0024_003C_003E8__locals497.DU6ESP9MWD8, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_0e06;
															IL_0e06:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Lies.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_0e38;
															IL_0e38:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Orpheus.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_0e6a;
															IL_0e6a:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.WuSheng.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
															goto IL_0e9a;
															IL_0e9a:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Buds.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
															CS_0024_003C_003E8__locals497.WvjESKVg24U.FlatHealing.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace, (AttackResInfo a, int order) => CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.HasImplicitUse(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a), (AttackResInfo a, int order) => CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.StartsImplicitCycle(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a), CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.EnsHreXbZ6K);
															goto IL_0f5e;
															IL_206b:
															CS_0024_003C_003E8__locals497.wi0ESx6WYM8 = CS_0024_003C_003E8__locals497.DU6ESP9MWD8.wi2gqyHa9Yj;
															CS_0024_003C_003E8__locals497.FlIEScoOyiD = (flag ? Array.Empty<ContinuationEffectNotice>() : (from n in CS_0024_003C_003E8__locals497.WvjESKVg24U.ExplicitContinuations.EffectNotices(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round).Concat(CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations.ifYgwCnrIvo(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round)).Concat(second)
																	.Concat(CS_0024_003C_003E8__locals497.WvjESKVg24U.FlatHealing.sEFgkOtqRjh(CS_0024_003C_003E8__locals497.s0SESu7vYJx))
																	.Concat(CS_0024_003C_003E8__locals497.WvjESKVg24U.vvqgjMcPwNF(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round))
																	.Concat(CS_0024_003C_003E8__locals497.eMcESH0er15.NvVgDTtteIW(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round))
																	.Concat(CS_0024_003C_003E8__locals497.WvjESKVg24U.PandoraTorrent.TvYH0MAqKgC(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round))
																	.Concat(CS_0024_003C_003E8__locals497.WvjESKVg24U.MoonFlux.qrQHySJdIyM(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round))
																	.Concat(CS_0024_003C_003E8__locals497.WvjESKVg24U.Crane.x19ghcnBNIW(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round))
																	.Concat(CS_0024_003C_003E8__locals497.WvjESKVg24U.Garuru.JWTgpQsVCA5(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round))
																	.Where(CS_0024_003C_003E8__locals497.eMcESH0er15.Ov5gDzZEd8S)
																	.Select(delegate(ContinuationEffectNotice notice)
																	{
																		CallbackScope15_9 CS_0024_003C_003E8__locals501 = new CallbackScope15_9();
																		CS_0024_003C_003E8__locals501.kNmESTdNsKU = CS_0024_003C_003E8__locals497;
																		CS_0024_003C_003E8__locals501.Gj2ESsdCHnB = notice;
																		if (CS_0024_003C_003E8__locals501.Gj2ESsdCHnB.JN2g2g9u46R() == null && (CS_0024_003C_003E8__locals501.Gj2ESsdCHnB.SkillId == 3673 || (CS_0024_003C_003E8__locals501.Gj2ESsdCHnB.SkillId == 2997 && CS_0024_003C_003E8__locals501.Gj2ESsdCHnB.Phase == 3)))
																		{
																			AttackResInfo[] array4 = CS_0024_003C_003E8__locals497.QgiESGywNkv.Where((AttackResInfo a, int i) => a.SkillType == 5 && a.SkillId == CS_0024_003C_003E8__locals501.Gj2ESsdCHnB.SkillId && a.OffenseId == CS_0024_003C_003E8__locals501.Gj2ESsdCHnB.OwnerUin && a.OffenseIndex == CS_0024_003C_003E8__locals501.Gj2ESsdCHnB.SourceIndex && CS_0024_003C_003E8__locals501.kNmESTdNsKU.wi0ESx6WYM8.xrRgUqoOviR(i + 1, a.OffenseId, a.OffenseIndex, a.SkillId)).Take(2).ToArray();
																			if (array4.Length == 1)
																			{
																				ContinuationEffectNotice continuationEffectNotice2 = CS_0024_003C_003E8__locals501.Gj2ESsdCHnB.Clone();
																				continuationEffectNotice2.Mpag2Hfmiqd(array4[0]);
																				return continuationEffectNotice2;
																			}
																			return CS_0024_003C_003E8__locals501.Gj2ESsdCHnB;
																		}
																		return CS_0024_003C_003E8__locals501.Gj2ESsdCHnB;
																	})
																orderby n.AfterOrder
																select n).ToArray());
															goto IL_2b90;
															IL_1f0d:
															num++;
															goto IL_1ef6;
															IL_2e9c:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.qNvHr4SgGJM(pendingSkillBlindChanges, continuationEffectNotice.Round, continuationEffectNotice.AfterOrder, continuationEffectNotice.OwnerUin, continuationEffectNotice.SourceIndex, continuationEffectNotice.SkillId, continuationEffectNotice.Phase, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
															goto IL_028c;
															IL_2e53:
															if (continuationEffectNotice.Permanent)
															{
																goto IL_028c;
															}
															if (continuationEffectNotice.IsGuard)
															{
																goto IL_2e81;
															}
															goto IL_2e9c;
															IL_0f5e:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.HealingBlock.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace, (AttackResInfo a, int order) => CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations.IsConfirmedContinuation(a, order) || (CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.HasImplicitUse(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a) && !CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.StartsImplicitCycle(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a)));
															second = CS_0024_003C_003E8__locals497.WvjESKVg24U.TimedTargets.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations.IsConfirmedContinuation);
															goto IL_1000;
															IL_1fb9:
															CS_0024_003C_003E8__locals497.i3YES66M1Su = pendingSkillBlindChanges.GyIua7EXD6L();
															goto IL_2af8;
															IL_2e81:
															if (continuationEffectNotice.SkillId == 3268)
															{
																goto IL_028c;
															}
															goto IL_2e9c;
															IL_1000:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.AUAgjdj971t().xNAg9yjcbYW(CS_0024_003C_003E8__locals497.s0SESu7vYJx);
															goto IL_1024;
															IL_1024:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.tcvgj4IyNQF().j3ZHeVXL4RZ(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
															goto IL_1054;
															IL_1054:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.KY4gjinaItc().ruIHGVi3H8f(CS_0024_003C_003E8__locals497.s0SESu7vYJx, (AttackResInfo attack, int order) => CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations.IsConfirmedContinuation(attack, order) || CS_0024_003C_003E8__locals497.eMcESH0er15.MbCgDkBaNy6(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, attack));
															goto IL_109c;
															IL_22a6:
															CS_0024_003C_003E8__locals497.FlIEScoOyiD = CS_0024_003C_003E8__locals497.eMcESH0er15.UIPgDAVcMDs(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.FlIEScoOyiD);
															CS_0024_003C_003E8__locals497.BKvESL2gOyp = 0;
															goto IL_22ea;
															IL_028c:
															num++;
															goto IL_2e31;
															IL_109c:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.LpSgj7PHJv7().dIvgzJiRWEk(CS_0024_003C_003E8__locals497.s0SESu7vYJx, (AttackResInfo attack, int order) => CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations.IsConfirmedContinuation(attack, order) || CS_0024_003C_003E8__locals497.eMcESH0er15.MbCgDkBaNy6(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, attack));
															goto IL_10e7;
															IL_2b90:
															CS_0024_003C_003E8__locals497.eMcESH0er15.mgegDfJBMYa(CS_0024_003C_003E8__locals497.FlIEScoOyiD);
															goto IL_2baf;
															IL_2e48:
															continuationEffectNotice = array3[num];
															goto IL_2e53;
															IL_10e7:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.PercentageHealing.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, (AttackResInfo a, int order) => CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations.IsConfirmedContinuation(a, order));
															CS_0024_003C_003E8__locals497.WvjESKVg24U.HealingRateWindow.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, (AttackResInfo a, int order) => CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.HasImplicitUse(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a), CS_0024_003C_003E8__locals497.eMcESH0er15.FWpgD9ryl5F);
															goto IL_118c;
															IL_2bce:
															enumerator = readOnlyList.OfType<SkillCastEvent>().GetEnumerator();
															goto IL_2bdd;
															IL_2baf:
															CS_0024_003C_003E8__locals497.ohOESrFpniR = 0;
															if (!flag)
															{
																goto IL_2bce;
															}
															goto IL_1fb9;
															IL_2e1d:
															array3 = CS_0024_003C_003E8__locals497.FlIEScoOyiD;
															goto IL_2e2d;
															IL_2bdd:
															try
															{
																while (enumerator.MoveNext())
																{
																	SkillCastEvent current8 = enumerator.Current;
																	SkillCastEvent skillCastEvent2 = dictionary[current8.Order];
																	if (!CS_0024_003C_003E8__locals497.DU6ESP9MWD8.wi2gqyHa9Yj.xrRgUqoOviR(current8.Order, current8.CasterUin, current8.CasterIndex, current8.SkillId))
																	{
																		continue;
																	}
																	bool P_;
																	int? num8 = CS_0024_003C_003E8__locals497.eMcESH0er15.aHsgDsWrMWg(skillCastEvent2, CS_0024_003C_003E8__locals497.sufES0RKlw8.State, out P_);
																	if (P_ || (!num8.HasValue && (skillCastEvent2.IsImplicitExpiry || skillCastEvent2.SuppressContinuationCast || ImplicitContinuationCatalog.JGaHDTjZE9m(skillCastEvent2))))
																	{
																		uint skillId2 = current8.SkillId;
																		if ((skillId2 != 2436 && skillId2 != 3351) || 1 == 0)
																		{
																			pendingSkillBlindChanges.n0HuaamFOb4.Add((current8.Order, current8.CasterUin, current8.CasterIndex, current8.SkillId));
																		}
																		continue;
																	}
																	int? num9 = num8;
																	int valueOrDefault;
																	int p_3;
																	if (num9.HasValue)
																	{
																		valueOrDefault = num9.GetValueOrDefault();
																	}
																	else
																	{
																		if (!skillCastEvent2.ImplicitContinuation)
																		{
																			p_3 = 0;
																			goto IL_2c77;
																		}
																		valueOrDefault = skillCastEvent2.ImplicitPhase.GetValueOrDefault();
																	}
																	p_3 = valueOrDefault;
																	goto IL_2c77;
																	IL_2c77:
																	CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.qNvHr4SgGJM(pendingSkillBlindChanges, current8.Round, current8.Order, current8.CasterUin, current8.CasterIndex, current8.SkillId, p_3, CS_0024_003C_003E8__locals497.cH7ESEuicLq, P_8: true);
																}
															}
															finally
															{
																enumerator?.Dispose();
															}
															goto IL_2e1d;
															IL_118c:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.SoulChain.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_11be;
															IL_11be:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.ImmortalSeals.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															CS_0024_003C_003E8__locals497.WvjESKVg24U.PermanentTargets.ObserveRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace, (AttackResInfo a, int order) => CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.HasImplicitUse(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a));
															goto IL_1244;
															IL_2e31:
															if (num >= array3.Length)
															{
																goto IL_02df;
															}
															goto IL_2e48;
															IL_2e2d:
															num = 0;
															goto IL_2e31;
															IL_1244:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.hUJgjDdg2ql().hpBHFoZHZvd(CS_0024_003C_003E8__locals497.s0SESu7vYJx);
															goto IL_1268;
															IL_1268:
															CS_0024_003C_003E8__locals497.wnjESJeQsNf = new HashSet<(int, uint, int)>();
															CS_0024_003C_003E8__locals497.sufES0RKlw8.NLrgq281RVs(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations.wUQgwhvFZnv, CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations.lNSgwNEUCP1, CS_0024_003C_003E8__locals497.WvjESKVg24U.Continuations.IsConfirmedContinuation, CS_0024_003C_003E8__locals497.wnjESJeQsNf, (AttackResInfo a, int order) => CS_0024_003C_003E8__locals497.p02EMXuZCp3(a, order) || (a.OffenseId == CS_0024_003C_003E8__locals497.sufES0RKlw8.MyUin && CS_0024_003C_003E8__locals497.sufES0RKlw8.GetActionRequestTracker().HasDifferentAck(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, a.OffenseIndex, a.SkillId)) || (CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.HasImplicitUse(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a) && !CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.StartsImplicitCycle(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round, order, a)));
															goto IL_1328;
															IL_0518:
															array = new bool[2] { true, false };
															goto IL_04f7;
															IL_02df:
															foreach (SkillCastEvent item6 in CS_0024_003C_003E8__locals497.WvjESKVg24U.Panlong.FoldedSettlements(CS_0024_003C_003E8__locals497.s0SESu7vYJx.Round))
															{
																if (CS_0024_003C_003E8__locals497.wi0ESx6WYM8.xrRgUqoOviR(item6.Order, item6.CasterUin, item6.CasterIndex, item6.SkillId))
																{
																	CS_0024_003C_003E8__locals497.WvjESKVg24U.Blindness.qNvHr4SgGJM(pendingSkillBlindChanges, item6.Round, item6.Order, item6.CasterUin, item6.CasterIndex, item6.SkillId, item6.ImplicitPhase.GetValueOrDefault(), CS_0024_003C_003E8__locals497.cH7ESEuicLq);
																}
															}
															goto IL_0518;
															IL_1328:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.LAdgj8I7Zf6().iVHHx42c4WM(CS_0024_003C_003E8__locals497.s0SESu7vYJx);
															CS_0024_003C_003E8__locals497.WvjESKVg24U.tcvgj4IyNQF().Dy8HeW7i5jQ();
															goto IL_1362;
															IL_1362:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.OnRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace);
															goto IL_138f;
															IL_138f:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Panlong.Refresh();
															CS_0024_003C_003E8__locals497.WvjESKVg24U.GuardFormula.RefreshPrisonFlame();
															goto IL_13be;
															IL_13be:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.HealingRateWindow.Refresh();
															goto IL_13d7;
															IL_13d7:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.NightKing.RefreshDisplay(CS_0024_003C_003E8__locals497.cH7ESEuicLq);
															goto IL_1406;
															IL_1406:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.UpdateGuards(CS_0024_003C_003E8__locals497.DU6ESP9MWD8, CS_0024_003C_003E8__locals497.cH7ESEuicLq, trace, interruptedOwners);
															SummaryGuardTracker.Y3Cg1dqHkBu(CS_0024_003C_003E8__locals497.DU6ESP9MWD8, CS_0024_003C_003E8__locals497.sufES0RKlw8, CS_0024_003C_003E8__locals497.WvjESKVg24U, CS_0024_003C_003E8__locals497.eMcESH0er15, p_);
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Crane.RefreshDisplay();
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Youling.RefreshDisplay();
															goto IL_1498;
															IL_1498:
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Garuru.RefreshDisplay();
															CS_0024_003C_003E8__locals497.WvjESKVg24U.Diana.RefreshDisplay();
															readOnlyList = CombatEventCollector.FromRound(CS_0024_003C_003E8__locals497.s0SESu7vYJx);
															goto IL_14d9;
															IL_14d9:
															combatResultInfo = CS_0024_003C_003E8__locals497.s0SESu7vYJx.CombatResInfo;
															goto IL_14ee;
															IL_14ee:
															if (combatResultInfo != null)
															{
																goto IL_04fe;
															}
															goto IL_1500;
															IL_04fe:
															if (combatResultInfo.Finished != 0)
															{
																goto IL_157d;
															}
															goto IL_1500;
														}
														break;
														IL_2efc:
														CS_0024_003C_003E8__locals497.kR9ESMMO4Y6 = null;
														goto IL_022d;
													}
													break;
												}
												break;
											}
											break;
										}
										break;
										IL_2f39:
										CS_0024_003C_003E8__locals497.eMcESH0er15.zf2gDRIFr24(CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
										aHngBAIXjAe(CS_0024_003C_003E8__locals497.sufES0RKlw8, CS_0024_003C_003E8__locals497.WvjESKVg24U, CS_0024_003C_003E8__locals497.eMcESH0er15, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
										CS_0024_003C_003E8__locals497.eMcESH0er15.sxEgJLqgLAt();
										goto IL_2fb1;
										IL_2fb1:
										CS_0024_003C_003E8__locals497.eMcESH0er15.C8ggJ2AQhe6(CS_0024_003C_003E8__locals497.sufES0RKlw8.State, CS_0024_003C_003E8__locals497.cH7ESEuicLq);
										goto IL_013e;
									}
									break;
								}
								goto IL_2ff4;
								IL_2ff4:
								return false;
							}
							break;
						}
						break;
					}
					break;
				}
				continue;
				end_IL_007a:
				break;
			}
		}
	}

	static CombatRound()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		XgvgjgFT0nk = new ConditionalWeakTable<BattleBroadcast, RoundEntryAccumulator>();
		HY0gjHciowr = new ConditionalWeakTable<BattleBroadcast, PendingFight>();
	}

	[CompilerGenerated]
	internal static string XpmgjbIUhZ4(FightBlock P_0)
	{
		return JsonSerializer.Serialize(P_0);
	}

	[CompilerGenerated]
	internal static BuffInfo[] MXlgjynMAaP(AttackResInfo P_0, IEnumerable<BuffInfo>? notified = null)
	{
		CallbackScope15_8 CS_0024_003C_003E8__locals5 = new CallbackScope15_8();
		CS_0024_003C_003E8__locals5.Fs9ESkjeSEK = P_0;
		return CS_0024_003C_003E8__locals5.Fs9ESkjeSEK.AttackAffects.Where((AttackAffect a) => a.Id == CS_0024_003C_003E8__locals5.Fs9ESkjeSEK.OffenseId && a.Index == CS_0024_003C_003E8__locals5.Fs9ESkjeSEK.SkillId).SelectMany((AttackAffect a) => a.BuffVars).Concat(CS_0024_003C_003E8__locals5.Fs9ESkjeSEK.NccgISR4gRZ())
			.Concat(notified ?? Enumerable.Empty<BuffInfo>())
			.ToArray();
	}
}
