using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal sealed class ContinuationClosureTracker
{
	private sealed class PendingContinuation
	{
		internal readonly uint IRquJplWE26;

		internal readonly byte ifWuJselxGm;

		internal readonly uint SaQuJTaB00F;

		internal byte OKEuJAkLuRH;

		internal readonly uint NavuJ1ktwoV;

		internal int AsvuJfGBrvj;

		internal bool KAHuJzihxv1;

		internal uint XpZudbgcgrO;

		public PendingContinuation(uint P_0, byte P_1, uint P_2, byte P_3, uint P_4)
		{
			IRquJplWE26 = P_0;
			ifWuJselxGm = P_1;
			SaQuJTaB00F = P_2;
			OKEuJAkLuRH = P_3;
			NavuJ1ktwoV = P_4;
			AsvuJfGBrvj = 2;
		}

		static PendingContinuation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal struct Status(uint P_0, byte P_1, bool P_2, int P_3) : IEquatable<Status>
	{
		[CompilerGenerated]
		private uint XE3udrDPr0b = P_0;

		[CompilerGenerated]
		private byte vwpud5mErRx = P_1;

		[CompilerGenerated]
		private bool zX8udLXS6rW = P_2;

		[CompilerGenerated]
		private int W6vud8Ki3M2 = P_3;

		[SpecialName]
		[CompilerGenerated]
		public uint Vloud06sNtP()
		{
			return XE3udrDPr0b;
		}

		[SpecialName]
		[CompilerGenerated]
		public void TZOudEfmgJy(uint P_0)
		{
			XE3udrDPr0b = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte IL8udKsnG1d()
		{
			return vwpud5mErRx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void mFhudPyHGom(byte P_0)
		{
			vwpud5mErRx = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool Kglud6ijC2k()
		{
			return zX8udLXS6rW;
		}

		[SpecialName]
		[CompilerGenerated]
		public void SOiudomd7eN(bool P_0)
		{
			zX8udLXS6rW = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int CERudShFulL()
		{
			return W6vud8Ki3M2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R5kudxoA37X(int P_0)
		{
			W6vud8Ki3M2 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Status");
			stringBuilder.Append(" { ");
			if (IpHudglqWPO(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool IpHudglqWPO(StringBuilder P_0)
		{
			P_0.Append("Owner = ");
			P_0.Append(Vloud06sNtP().ToString());
			P_0.Append(", Index = ");
			P_0.Append(IL8udKsnG1d().ToString());
			P_0.Append(", Applied = ");
			P_0.Append(Kglud6ijC2k().ToString());
			P_0.Append(", Remaining = ");
			P_0.Append(CERudShFulL().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Status P_0, Status P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Status P_0, Status P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<uint>.Default.GetHashCode(XE3udrDPr0b) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(vwpud5mErRx)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(zX8udLXS6rW)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(W6vud8Ki3M2);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Status)
			{
				return Equals((Status)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Status P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(XE3udrDPr0b, P_0.XE3udrDPr0b) && EqualityComparer<byte>.Default.Equals(vwpud5mErRx, P_0.vwpud5mErRx) && EqualityComparer<bool>.Default.Equals(zX8udLXS6rW, P_0.zX8udLXS6rW))
			{
				return EqualityComparer<int>.Default.Equals(W6vud8Ki3M2, P_0.W6vud8Ki3M2);
			}
			return false;
		}

		[CompilerGenerated]
		public void QkRudH6C9DN(out uint P_0, out byte P_1, out bool P_2, out int P_3)
		{
			P_0 = Vloud06sNtP();
			P_1 = IL8udKsnG1d();
			P_2 = Kglud6ijC2k();
			P_3 = CERudShFulL();
		}

		static Status()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal sealed class Closure : IEquatable<Closure>
	{
		[CompilerGenerated]
		private List<ContinuationEffectNotice> mvQud3X7tR6;

		[CompilerGenerated]
		private List<Status> AspudVgII8a;

		[CompilerGenerated]
		private Type OhLud4N8fRU
		{
			[CompilerGenerated]
			get
			{
				return typeof(Closure);
			}
		}

		public Closure(List<ContinuationEffectNotice> P_0, List<Status> P_1)
		{
			mvQud3X7tR6 = P_0;
			AspudVgII8a = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public List<ContinuationEffectNotice> NZ4ude0ume1()
		{
			return mvQud3X7tR6;
		}

		[SpecialName]
		[CompilerGenerated]
		public void U2yudi0C0Ks(List<ContinuationEffectNotice> P_0)
		{
			mvQud3X7tR6 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public List<Status> JU1ud7Hy0Dj()
		{
			return AspudVgII8a;
		}

		[SpecialName]
		[CompilerGenerated]
		public void gSrudn8elf5(List<Status> P_0)
		{
			AspudVgII8a = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Closure");
			stringBuilder.Append(" { ");
			if (TChudDP2BCn(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool TChudDP2BCn(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Settlements = ");
			P_0.Append(NZ4ude0ume1());
			P_0.Append(", Statuses = ");
			P_0.Append(JU1ud7Hy0Dj());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Closure? P_0, Closure? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Closure? P_0, Closure? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(OhLud4N8fRU) * -1521134295 + EqualityComparer<List<ContinuationEffectNotice>>.Default.GetHashCode(mvQud3X7tR6)) * -1521134295 + EqualityComparer<List<Status>>.Default.GetHashCode(AspudVgII8a);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Closure);
		}

		[CompilerGenerated]
		public bool Equals(Closure? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && OhLud4N8fRU == P_0.OhLud4N8fRU && EqualityComparer<List<ContinuationEffectNotice>>.Default.Equals(mvQud3X7tR6, P_0.mvQud3X7tR6))
				{
					return EqualityComparer<List<Status>>.Default.Equals(AspudVgII8a, P_0.AspudVgII8a);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Closure IMxudJmblau()
		{
			return new Closure(this);
		}

		[CompilerGenerated]
		private Closure(Closure P_0)
		{
			mvQud3X7tR6 = P_0.mvQud3X7tR6;
			AspudVgII8a = P_0.AspudVgII8a;
		}

		[CompilerGenerated]
		public void pG6udd192rA(out List<ContinuationEffectNotice> P_0, out List<Status> P_1)
		{
			P_0 = NZ4ude0ume1();
			P_1 = JU1ud7Hy0Dj();
		}

		static Closure()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope23_0
	{
		public uint NkOudjFqGeF;

		public PendingContinuation ntRudZ0eEYa;

		static CallbackScope23_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope24_0
	{
		public AttackResInfo JsqudmyWE6T;

		static CallbackScope24_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope26_0
	{
		public PendingContinuation cjWudwjSoCA;

		static CallbackScope26_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel fmDHx7muEpE;

	private readonly Dictionary<uint, PendingContinuation> f7DHxng8r2g;

	private readonly Dictionary<uint, PendingContinuation> jVWHxa3DPi7;

	private uint JeVHx3UKX9C;

	private uint jlOHxVd0L3B;

	private bool PUwHxlgb8O8;

	private (int, int) d5RHxIJ6Lgs;

	public ContinuationClosureTracker(CombatModel P_0)
	{
		fmDHx7muEpE = P_0;
		f7DHxng8r2g = new Dictionary<uint, PendingContinuation>();
		jVWHxa3DPi7 = new Dictionary<uint, PendingContinuation>();
	}

	private static bool KY3HxLYmm8G(uint P_0)
	{
		if (P_0 != 1654 && P_0 != 2399 && P_0 != 3228)
		{
			return false;
		}
		return true;
	}

	internal void bBnHx8qlata()
	{
		f7DHxng8r2g.Clear();
		jVWHxa3DPi7.Clear();
		JeVHx3UKX9C = (jlOHxVd0L3B = 0u);
		PUwHxlgb8O8 = false;
		d5RHxIJ6Lgs = default((int, int));
	}

	private SpiritState? s87HxOfrDUn(uint P_0, int P_1)
	{
		List<SpiritState> list = fmDHx7muEpE.State.SideOf(P_0);
		if (list == null)
		{
			return null;
		}
		return BattleState.Find(list, P_1);
	}

	private int QUMHxDSPmio(uint P_0)
	{
		if (P_0 != fmDHx7muEpE.MyUin)
		{
			return d5RHxIJ6Lgs.Item2;
		}
		return d5RHxIJ6Lgs.Item1;
	}

	private void MLUHxJCaPaa(uint P_0, PendingContinuation P_1)
	{
		SpiritState spiritState = s87HxOfrDUn(P_1.SaQuJTaB00F, P_1.OKEuJAkLuRH);
		if (spiritState != null && spiritState.SealSourceSkill == P_1.IRquJplWE26 && spiritState.SealSourceUin == P_0 && spiritState.SealSourceIndex == P_1.ifWuJselxGm)
		{
			CombatModel.buUgvZWdxD3(spiritState);
		}
	}

	private static void o32HxdetHyg(uint P_0, PendingContinuation P_1, SpiritState P_2, uint P_3)
	{
		P_2.SealTurns = P_1.AsvuJfGBrvj;
		P_2.SealStartRound = P_3;
		P_2.SealSourceUin = P_0;
		P_2.SealSourceIndex = P_1.ifWuJselxGm;
		P_2.SealSourceSkill = P_1.IRquJplWE26;
		P_2.TcSgi1d3FT3(P_0: true);
	}

	internal void pWcHxYEGBre(ReplaceSpirit P_0)
	{
		if (P_0.OldIndex == P_0.NewIndex)
		{
			return;
		}
		SpiritState spiritState = s87HxOfrDUn(P_0.Id, P_0.OldIndex);
		if (spiritState != null && spiritState.Died)
		{
			if (f7DHxng8r2g.TryGetValue(P_0.Id, out var value) && value.ifWuJselxGm == P_0.OldIndex)
			{
				value.KAHuJzihxv1 = true;
			}
			if (jVWHxa3DPi7.TryGetValue(P_0.Id, out var value2) && value2.ifWuJselxGm == P_0.OldIndex)
			{
				value2.KAHuJzihxv1 = true;
			}
		}
	}

	internal void iVHHx42c4WM(FightResult P_0)
	{
		if (P_0.Round <= jlOHxVd0L3B)
		{
			return;
		}
		CombatResultInfo combatResInfo = P_0.CombatResInfo;
		if ((combatResInfo != null && combatResInfo.Finished != 0) || (f7DHxng8r2g.Count == 0 && jVWHxa3DPi7.Count == 0 && !P_0.Blocks.Any((FightBlock block) => block.Value is AttackResInfo { SkillType: 1 } attackResInfo2 && KY3HxLYmm8G(attackResInfo2.SkillId))))
		{
			return;
		}
		if (P_0.Round != JeVHx3UKX9C)
		{
			JeVHx3UKX9C = P_0.Round;
			jVWHxa3DPi7.Clear();
			PUwHxlgb8O8 = false;
		}
		d5RHxIJ6Lgs = (fmDHx7muEpE.MyActiveIndex, fmDHx7muEpE.RivalActiveIndex);
		int num = 0;
		HashSet<(uint, byte)> hashSet = new HashSet<(uint, byte)>();
		uint key;
		foreach (FightBlock block in P_0.Blocks)
		{
			if (!(block.Value is AttackResInfo attackResInfo))
			{
				continue;
			}
			num++;
			if (attackResInfo.SkillType == 2 && attackResInfo.SkillId == attackResInfo.OffenseIndex)
			{
				key = attackResInfo.SkillId;
				if (key >= 1 && key <= 6)
				{
					hashSet.Add((attackResInfo.OffenseId, attackResInfo.OffenseIndex));
				}
			}
			if (attackResInfo == null || attackResInfo.SkillType != 1 || attackResInfo.IsMiss || !KY3HxLYmm8G(attackResInfo.SkillId) || (attackResInfo.OffenseId != fmDHx7muEpE.MyUin && attackResInfo.OffenseId != fmDHx7muEpE.RivalUin) || attackResInfo.DefenseId != ((attackResInfo.OffenseId == fmDHx7muEpE.MyUin) ? fmDHx7muEpE.RivalUin : fmDHx7muEpE.MyUin))
			{
				continue;
			}
			SpiritState spiritState = s87HxOfrDUn(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
			if (spiritState == null || spiritState.Id == 0)
			{
				continue;
			}
			SpiritState spiritState2 = s87HxOfrDUn(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
			if (spiritState2 == null || spiritState2.Id == 0)
			{
				continue;
			}
			FightSettlementContext wi2gqyHa9Yj = P_0.wi2gqyHa9Yj;
			if (wi2gqyHa9Yj != null && !wi2gqyHa9Yj.xrRgUqoOviR(num, attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.SkillId))
			{
				continue;
			}
			if (attackResInfo.ymmgI5f0ZHu() == false && f7DHxng8r2g.TryGetValue(attackResInfo.OffenseId, out var value) && value.IRquJplWE26 == 3228 && value.ifWuJselxGm == attackResInfo.OffenseIndex && value.OKEuJAkLuRH == attackResInfo.DefenseIndex)
			{
				value.XpZudbgcgrO = P_0.Round;
			}
			if (Y9WHxeMIcy8(attackResInfo))
			{
				jVWHxa3DPi7.TryAdd(attackResInfo.OffenseId, new PendingContinuation(attackResInfo.SkillId, attackResInfo.OffenseIndex, attackResInfo.DefenseId, attackResInfo.DefenseIndex, P_0.Round));
				if (attackResInfo.SkillId == 3228 && spiritState2.SealSourceSkill == 3228)
				{
					spiritState2.TcSgi1d3FT3(P_0: true);
				}
			}
		}
		bool pUwHxlgb8O = PUwHxlgb8O8;
		combatResInfo = P_0.CombatResInfo;
		PUwHxlgb8O8 = pUwHxlgb8O | ((combatResInfo != null && combatResInfo.Finished == 0) || num > 0 || P_0.Blocks.Any((FightBlock block) => block.Value is BuffAffect));
		using IEnumerator<KeyValuePair<uint, PendingContinuation>> enumerator2 = f7DHxng8r2g.Concat(jVWHxa3DPi7).GetEnumerator();
		while (enumerator2.MoveNext())
		{
			CallbackScope23_0 CS_0024_003C_003E8__locals14 = new CallbackScope23_0();
			enumerator2.Current.Deconstruct(out key, out var value2);
			CS_0024_003C_003E8__locals14.NkOudjFqGeF = key;
			CS_0024_003C_003E8__locals14.ntRudZ0eEYa = value2;
			PendingContinuation pendingContinuation = CS_0024_003C_003E8__locals14.ntRudZ0eEYa;
			bool kAHuJzihxv = pendingContinuation.KAHuJzihxv1;
			SpiritState spiritState3 = s87HxOfrDUn(CS_0024_003C_003E8__locals14.NkOudjFqGeF, CS_0024_003C_003E8__locals14.ntRudZ0eEYa.ifWuJselxGm);
			pendingContinuation.KAHuJzihxv1 = kAHuJzihxv | ((spiritState3 != null && spiritState3.Died) || (P_0.wi2gqyHa9Yj?.xmKgUmDnQNx().Any((FightSettlementContext.Death d) => d.iAFEcjNFDrF() == CS_0024_003C_003E8__locals14.NkOudjFqGeF && d.QXPEcmSreBk() == CS_0024_003C_003E8__locals14.ntRudZ0eEYa.ifWuJselxGm) ?? false));
			int num2 = QUMHxDSPmio(CS_0024_003C_003E8__locals14.NkOudjFqGeF);
			if (!CS_0024_003C_003E8__locals14.ntRudZ0eEYa.KAHuJzihxv1 && num2 != CS_0024_003C_003E8__locals14.ntRudZ0eEYa.ifWuJselxGm && hashSet.Contains((CS_0024_003C_003E8__locals14.NkOudjFqGeF, (byte)num2)))
			{
				CS_0024_003C_003E8__locals14.ntRudZ0eEYa.XpZudbgcgrO = P_0.Round;
				MLUHxJCaPaa(CS_0024_003C_003E8__locals14.NkOudjFqGeF, CS_0024_003C_003E8__locals14.ntRudZ0eEYa);
			}
		}
	}

	private static bool Y9WHxeMIcy8(AttackResInfo P_0)
	{
		CallbackScope24_0 CS_0024_003C_003E8__locals10 = new CallbackScope24_0();
		CS_0024_003C_003E8__locals10.JsqudmyWE6T = P_0;
		switch (CS_0024_003C_003E8__locals10.JsqudmyWE6T.SkillId)
		{
		case 1654u:
		{
			int num2 = ((CS_0024_003C_003E8__locals10.JsqudmyWE6T.IsHurt || CS_0024_003C_003E8__locals10.JsqudmyWE6T.AttackAffects.Count > 0) ? 1 : 0);
			return (byte)num2 != 0;
		}
		case 3228u:
			return CS_0024_003C_003E8__locals10.JsqudmyWE6T.ymmgI5f0ZHu() == true;
		case 2399u:
		{
			int num = (((CS_0024_003C_003E8__locals10.JsqudmyWE6T.OtherImbuff & 0x8000) == 0) ? (((CS_0024_003C_003E8__locals10.JsqudmyWE6T.OtherImbuff & 0x89) != 137) ? (CS_0024_003C_003E8__locals10.JsqudmyWE6T.AttackAffects.Any((AttackAffect affect) => affect.Id == CS_0024_003C_003E8__locals10.JsqudmyWE6T.DefenseId && affect.Index == CS_0024_003C_003E8__locals10.JsqudmyWE6T.DefenseIndex && (affect.HpVar.HitTimes > 0 || (!affect.IsPp && affect.HpVar.HpV < 0))) ? 1 : 0) : 0) : 0);
			return (byte)num != 0;
		}
		default:
			return false;
		}
	}

	internal bool HpyHxiMFSIn(uint P_0)
	{
		if (P_0 == JeVHx3UKX9C && P_0 > jlOHxVd0L3B && PUwHxlgb8O8)
		{
			if (f7DHxng8r2g.Count <= 0)
			{
				return jVWHxa3DPi7.Count > 0;
			}
			return true;
		}
		return false;
	}

	internal Closure? XG1HxF4Lfbm(uint P_0)
	{
		if (!HpyHxiMFSIn(P_0))
		{
			return null;
		}
		jlOHxVd0L3B = P_0;
		Closure closure = new Closure(new List<ContinuationEffectNotice>(), new List<Status>());
		KeyValuePair<uint, PendingContinuation>[] array = f7DHxng8r2g.ToArray();
		KeyValuePair<uint, PendingContinuation>[] array2 = array;
		uint key;
		PendingContinuation value;
		foreach (KeyValuePair<uint, PendingContinuation> keyValuePair in array2)
		{
			keyValuePair.Deconstruct(out key, out value);
			uint num = key;
			PendingContinuation pendingContinuation = value;
			if (P_0 <= pendingContinuation.NavuJ1ktwoV)
			{
				continue;
			}
			int num2 = QUMHxDSPmio(pendingContinuation.SaQuJTaB00F);
			bool flag = num2 != pendingContinuation.OKEuJAkLuRH;
			if (pendingContinuation.XpZudbgcgrO == 0 || pendingContinuation.XpZudbgcgrO > P_0)
			{
				if (flag)
				{
					SpiritState spiritState = s87HxOfrDUn(pendingContinuation.SaQuJTaB00F, pendingContinuation.OKEuJAkLuRH);
					if (spiritState == null || !spiritState.Died)
					{
						goto IL_027f;
					}
				}
				if (jVWHxa3DPi7.TryGetValue(num, out var value2) && value2.XpZudbgcgrO == 0 && value2.ifWuJselxGm == pendingContinuation.ifWuJselxGm && value2.IRquJplWE26 == pendingContinuation.IRquJplWE26)
				{
					continue;
				}
				int num3 = --pendingContinuation.AsvuJfGBrvj;
				List<ContinuationEffectNotice> list = closure.NZ4ude0ume1();
				ContinuationEffectNotice continuationEffectNotice = new ContinuationEffectNotice(P_0, 0, num, pendingContinuation.ifWuJselxGm, pendingContinuation.IRquJplWE26, 2 - num3);
				continuationEffectNotice.pAcgN1flHvs(P_0: true);
				list.Add(continuationEffectNotice);
				if (flag)
				{
					MLUHxJCaPaa(num, pendingContinuation);
					pendingContinuation.OKEuJAkLuRH = (byte)num2;
				}
				SpiritState spiritState2 = s87HxOfrDUn(pendingContinuation.SaQuJTaB00F, pendingContinuation.OKEuJAkLuRH);
				if (spiritState2 != null && spiritState2.Id != 0 && !spiritState2.Died)
				{
					if (!flag || num3 > 0)
					{
						closure.JU1ud7Hy0Dj().Add(new Status(pendingContinuation.SaQuJTaB00F, pendingContinuation.OKEuJAkLuRH, flag, num3));
					}
					if (num3 > 0 && pendingContinuation.XpZudbgcgrO == 0)
					{
						o32HxdetHyg(num, pendingContinuation, spiritState2, P_0);
					}
				}
				if (num3 == 0)
				{
					MLUHxJCaPaa(num, pendingContinuation);
					f7DHxng8r2g.Remove(num);
				}
				continue;
			}
			goto IL_027f;
			IL_027f:
			MLUHxJCaPaa(num, pendingContinuation);
			f7DHxng8r2g.Remove(num);
		}
		using (Dictionary<uint, PendingContinuation>.Enumerator enumerator = jVWHxa3DPi7.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				CallbackScope26_0 CS_0024_003C_003E8__locals15 = new CallbackScope26_0();
				enumerator.Current.Deconstruct(out key, out value);
				uint num4 = key;
				CS_0024_003C_003E8__locals15.cjWudwjSoCA = value;
				if (CS_0024_003C_003E8__locals15.cjWudwjSoCA.XpZudbgcgrO != 0 && CS_0024_003C_003E8__locals15.cjWudwjSoCA.XpZudbgcgrO <= P_0)
				{
					continue;
				}
				if (f7DHxng8r2g.TryGetValue(num4, out var value3))
				{
					MLUHxJCaPaa(num4, value3);
				}
				f7DHxng8r2g[num4] = CS_0024_003C_003E8__locals15.cjWudwjSoCA;
				SpiritState spiritState3 = s87HxOfrDUn(CS_0024_003C_003E8__locals15.cjWudwjSoCA.SaQuJTaB00F, CS_0024_003C_003E8__locals15.cjWudwjSoCA.OKEuJAkLuRH);
				if (spiritState3 != null && spiritState3.Id != 0 && !spiritState3.Died && QUMHxDSPmio(CS_0024_003C_003E8__locals15.cjWudwjSoCA.SaQuJTaB00F) == CS_0024_003C_003E8__locals15.cjWudwjSoCA.OKEuJAkLuRH)
				{
					closure.JU1ud7Hy0Dj().RemoveAll((Status status) => status.Vloud06sNtP() == CS_0024_003C_003E8__locals15.cjWudwjSoCA.SaQuJTaB00F && status.IL8udKsnG1d() == CS_0024_003C_003E8__locals15.cjWudwjSoCA.OKEuJAkLuRH);
					closure.JU1ud7Hy0Dj().Add(new Status(CS_0024_003C_003E8__locals15.cjWudwjSoCA.SaQuJTaB00F, CS_0024_003C_003E8__locals15.cjWudwjSoCA.OKEuJAkLuRH, P_2: true, CS_0024_003C_003E8__locals15.cjWudwjSoCA.AsvuJfGBrvj));
					if (CS_0024_003C_003E8__locals15.cjWudwjSoCA.XpZudbgcgrO == 0)
					{
						o32HxdetHyg(num4, CS_0024_003C_003E8__locals15.cjWudwjSoCA, spiritState3, P_0);
					}
				}
			}
		}
		jVWHxa3DPi7.Clear();
		return closure;
	}

	static ContinuationClosureTracker()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
