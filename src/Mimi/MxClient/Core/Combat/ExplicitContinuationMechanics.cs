using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class ExplicitContinuationMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint OVUEWNmsvar = P_0;

		[CompilerGenerated]
		private byte pDxEW2X7niB = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint LwHEWw111e2()
		{
			return OVUEWNmsvar;
		}

		[SpecialName]
		[CompilerGenerated]
		public void RnJEWCA9XaX(uint P_0)
		{
			OVUEWNmsvar = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte XrnEWXSe167()
		{
			return pDxEW2X7niB;
		}

		[SpecialName]
		[CompilerGenerated]
		public void kOEEWR528a8(byte P_0)
		{
			pDxEW2X7niB = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (N2YEWmHlNSS(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool N2YEWmHlNSS(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(LwHEWw111e2().ToString());
			P_0.Append(", Index = ");
			P_0.Append(XrnEWXSe167().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(OVUEWNmsvar) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(pDxEW2X7niB);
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
			if (EqualityComparer<uint>.Default.Equals(OVUEWNmsvar, P_0.OVUEWNmsvar))
			{
				return EqualityComparer<byte>.Default.Equals(pDxEW2X7niB, P_0.pDxEW2X7niB);
			}
			return false;
		}

		[CompilerGenerated]
		public void fnEEWtyoKMk(out uint P_0, out byte P_1)
		{
			P_0 = LwHEWw111e2();
			P_1 = XrnEWXSe167();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Cycle : IEquatable<Cycle>
	{
		[CompilerGenerated]
		private uint WwZEqumhulR;

		[CompilerGenerated]
		private uint eoeEqKpZvMR;

		[CompilerGenerated]
		private int vSeEqPMaQTC;

		[CompilerGenerated]
		private Type mI1EWAhJtMl
		{
			[CompilerGenerated]
			get
			{
				return typeof(Cycle);
			}
		}

		public Cycle(uint P_0, uint P_1, int P_2)
		{
			WwZEqumhulR = P_0;
			eoeEqKpZvMR = P_1;
			vSeEqPMaQTC = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint GcAEW10I288()
		{
			return WwZEqumhulR;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tE1EWfi7pyr(uint P_0)
		{
			WwZEqumhulR = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint YKcEqb0Hrmu()
		{
			return eoeEqKpZvMR;
		}

		[SpecialName]
		[CompilerGenerated]
		public void PsZEqyJFJdI(uint P_0)
		{
			eoeEqKpZvMR = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int gbnEqHjgD52()
		{
			return vSeEqPMaQTC;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tjLEq084Yj9(int P_0)
		{
			vSeEqPMaQTC = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Cycle");
			stringBuilder.Append(" { ");
			if (Ek0EWkGSDl2(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool Ek0EWkGSDl2(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Start = ");
			P_0.Append(GcAEW10I288().ToString());
			P_0.Append(", Last = ");
			P_0.Append(YKcEqb0Hrmu().ToString());
			P_0.Append(", Phase = ");
			P_0.Append(gbnEqHjgD52().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Cycle? P_0, Cycle? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Cycle? P_0, Cycle? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(mI1EWAhJtMl) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(WwZEqumhulR)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(eoeEqKpZvMR)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vSeEqPMaQTC);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Cycle);
		}

		[CompilerGenerated]
		public bool Equals(Cycle? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && mI1EWAhJtMl == P_0.mI1EWAhJtMl && EqualityComparer<uint>.Default.Equals(WwZEqumhulR, P_0.WwZEqumhulR) && EqualityComparer<uint>.Default.Equals(eoeEqKpZvMR, P_0.eoeEqKpZvMR))
				{
					return EqualityComparer<int>.Default.Equals(vSeEqPMaQTC, P_0.vSeEqPMaQTC);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Cycle nQfEWpFYY7t()
		{
			return new Cycle(this);
		}

		[CompilerGenerated]
		private Cycle(Cycle P_0)
		{
			WwZEqumhulR = P_0.WwZEqumhulR;
			eoeEqKpZvMR = P_0.eoeEqKpZvMR;
			vSeEqPMaQTC = P_0.vSeEqPMaQTC;
		}

		[CompilerGenerated]
		public void opdEWsCZmp0(out uint P_0, out uint P_1, out int P_2)
		{
			P_0 = GcAEW10I288();
			P_1 = YKcEqb0Hrmu();
			P_2 = gbnEqHjgD52();
		}

		static Cycle()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class HolyEffect : IEquatable<HolyEffect>
	{
		[CompilerGenerated]
		private uint qxMEq7Lchb2;

		[CompilerGenerated]
		private Type o7UEqxWmaT6
		{
			[CompilerGenerated]
			get
			{
				return typeof(HolyEffect);
			}
		}

		public bool Permanent { get; set; }

		[CompilerGenerated]
		private bool zgwEqapfJEK;

		[CompilerGenerated]
		private int PguEq3IGcZm;

		[CompilerGenerated]
		private bool TxfEqVRpPQq;

		public HolyEffect(uint P_0, bool P_1 = false, bool P_2 = false, int P_3 = 0, bool P_4 = false)
		{
			qxMEq7Lchb2 = P_0;
			this.Permanent = P_1;
			zgwEqapfJEK = P_2;
			PguEq3IGcZm = P_3;
			TxfEqVRpPQq = P_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint oiHEqcFMZar()
		{
			return qxMEq7Lchb2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void K2iEqrINYRD(uint P_0)
		{
			qxMEq7Lchb2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool RbZEqOnBfdt()
		{
			return zgwEqapfJEK;
		}

		[SpecialName]
		[CompilerGenerated]
		public void HliEqDTKqfO(bool P_0)
		{
			zgwEqapfJEK = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int kt6EqdPutpX()
		{
			return PguEq3IGcZm;
		}

		[SpecialName]
		[CompilerGenerated]
		public void nK2EqYgxwkp(int P_0)
		{
			PguEq3IGcZm = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool yWyEqeM2mr2()
		{
			return TxfEqVRpPQq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void uiZEqiEqX0R(bool P_0)
		{
			TxfEqVRpPQq = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("HolyEffect");
			stringBuilder.Append(" { ");
			if (IvdEq6CIpV7(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool IvdEq6CIpV7(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Start = ");
			P_0.Append(oiHEqcFMZar().ToString());
			P_0.Append(", Permanent = ");
			P_0.Append(Permanent.ToString());
			P_0.Append(", Notified = ");
			P_0.Append(RbZEqOnBfdt().ToString());
			P_0.Append(", LeaveOrder = ");
			P_0.Append(kt6EqdPutpX().ToString());
			P_0.Append(", SwitchedOut = ");
			P_0.Append(yWyEqeM2mr2().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(HolyEffect? P_0, HolyEffect? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(HolyEffect? P_0, HolyEffect? P_1)
		{
			if ((object)P_0 == P_1)
			{
				return true;
			}
			return P_0?.Equals(P_1) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<Type>.Default.GetHashCode(o7UEqxWmaT6) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(qxMEq7Lchb2)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Permanent)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(zgwEqapfJEK)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(PguEq3IGcZm)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(TxfEqVRpPQq);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as HolyEffect);
		}

		[CompilerGenerated]
		public bool Equals(HolyEffect? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && o7UEqxWmaT6 == P_0.o7UEqxWmaT6 && EqualityComparer<uint>.Default.Equals(qxMEq7Lchb2, P_0.qxMEq7Lchb2) && EqualityComparer<bool>.Default.Equals(this.Permanent, P_0.Permanent) && EqualityComparer<bool>.Default.Equals(zgwEqapfJEK, P_0.zgwEqapfJEK) && EqualityComparer<int>.Default.Equals(PguEq3IGcZm, P_0.PguEq3IGcZm))
				{
					return EqualityComparer<bool>.Default.Equals(TxfEqVRpPQq, P_0.TxfEqVRpPQq);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public HolyEffect dfsEqoUnnhw()
		{
			return new HolyEffect(this);
		}

		[CompilerGenerated]
		private HolyEffect(HolyEffect P_0)
		{
			qxMEq7Lchb2 = P_0.qxMEq7Lchb2;
			this.Permanent = P_0.Permanent;
			zgwEqapfJEK = P_0.zgwEqapfJEK;
			PguEq3IGcZm = P_0.PguEq3IGcZm;
			TxfEqVRpPQq = P_0.TxfEqVRpPQq;
		}

		[CompilerGenerated]
		public void MLkEqM0TCjQ(out uint P_0, out bool P_1, out bool P_2, out int P_3, out bool P_4)
		{
			P_0 = oiHEqcFMZar();
			P_1 = Permanent;
			P_2 = RbZEqOnBfdt();
			P_3 = kt6EqdPutpX();
			P_4 = yWyEqeM2mr2();
		}

		static HolyEffect()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope23_0
	{
		public Pet OCyEqvukJPb;

		static CallbackScope23_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope29_0
	{
		public uint OmYEqZDILXv;

		static CallbackScope29_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel fwNg2UbQpOK;

	private readonly Dictionary<(Pet, uint), Cycle> lsNg2m4WKBE;

	private FightSettlementContext? h43g2tnMIqK;

	private readonly Dictionary<uint, byte> L8rg2wyGQvx;

	private readonly Dictionary<Pet, int> Tycg2Ck6SN6;

	private readonly HashSet<uint> tk3g2hYZ04p;

	private readonly Dictionary<(int, Pet, uint), (int, bool, bool)> IgIg2XcTZlq;

	private readonly Dictionary<Pet, HolyEffect> cFJg2RkJySa;

	private readonly List<ContinuationEffectNotice> osGg2Qw6p2I;

	private readonly HashSet<(Pet, int)> cOwg2N2F1lO;

	private readonly HashSet<(int, Pet)> JOhg22cBXyp;

	private int jGtg293wEE1;

	private bool oYmg2kkBPbK;

	private uint IC2g2pnIrcM;

	public ExplicitContinuationMechanics(CombatModel model)
	{
		fwNg2UbQpOK = model;
		lsNg2m4WKBE = new Dictionary<(Pet, uint), Cycle>();
		L8rg2wyGQvx = new Dictionary<uint, byte>();
		Tycg2Ck6SN6 = new Dictionary<Pet, int>();
		tk3g2hYZ04p = new HashSet<uint>();
		IgIg2XcTZlq = new Dictionary<(int, Pet, uint), (int, bool, bool)>();
		cFJg2RkJySa = new Dictionary<Pet, HolyEffect>();
		osGg2Qw6p2I = new List<ContinuationEffectNotice>();
		cOwg2N2F1lO = new HashSet<(Pet, int)>();
		JOhg22cBXyp = new HashSet<(int, Pet)>();
	}

	private static bool YgCg2IXpGYI(uint P_0)
	{
		if (P_0 <= 1693)
		{
			if (P_0 == 1097 || P_0 == 1693)
			{
				goto IL_004f;
			}
		}
		else if (P_0 == 1750 || P_0 == 2817)
		{
			goto IL_004f;
		}
		return false;
		IL_004f:
		return true;
	}

	private static int R5Fg2Wgoxvf(uint P_0)
	{
		return P_0 switch
		{
			1750u => 6, 
			1097u => 5, 
			_ => 3, 
		};
	}

	private bool iawg2qQhxOC(uint P_0)
	{
		if (P_0 == 0)
		{
			return false;
		}
		if (P_0 != fwNg2UbQpOK.MyUin)
		{
			return P_0 == fwNg2UbQpOK.RivalUin;
		}
		return true;
	}

	public void Reset()
	{
		lsNg2m4WKBE.Clear();
		L8rg2wyGQvx.Clear();
		Tycg2Ck6SN6.Clear();
		tk3g2hYZ04p.Clear();
		IgIg2XcTZlq.Clear();
		cFJg2RkJySa.Clear();
		osGg2Qw6p2I.Clear();
		cOwg2N2F1lO.Clear();
		JOhg22cBXyp.Clear();
		jGtg293wEE1 = 0;
		IC2g2pnIrcM = 0u;
		oYmg2kkBPbK = false;
		h43g2tnMIqK = null;
	}

	public void Begin()
	{
		L8rg2wyGQvx[fwNg2UbQpOK.MyUin] = (byte)fwNg2UbQpOK.MyActiveIndex;
		L8rg2wyGQvx[fwNg2UbQpOK.RivalUin] = (byte)fwNg2UbQpOK.RivalActiveIndex;
		foreach (SpiritState mySpirit in fwNg2UbQpOK.MySpirits)
		{
			Tycg2Ck6SN6[new Pet(fwNg2UbQpOK.MyUin, (byte)mySpirit.Index)] = mySpirit.Hp;
		}
		foreach (SpiritState rivalSpirit in fwNg2UbQpOK.RivalSpirits)
		{
			Tycg2Ck6SN6[new Pet(fwNg2UbQpOK.RivalUin, (byte)rivalSpirit.Index)] = rivalSpirit.Hp;
		}
	}

	private void iBfg2vyyixG(Pet P_0, bool P_1)
	{
		CallbackScope23_0 CS_0024_003C_003E8__locals5 = new CallbackScope23_0();
		CS_0024_003C_003E8__locals5.OCyEqvukJPb = P_0;
		(Pet, uint)[] array = lsNg2m4WKBE.Keys.Where(((Pet, uint) k) => k.Item1 == CS_0024_003C_003E8__locals5.OCyEqvukJPb).ToArray();
		(Pet, uint)[] array2 = array;
		foreach ((Pet, uint) key in array2)
		{
			lsNg2m4WKBE.Remove(key);
		}
		if (cFJg2RkJySa.TryGetValue(CS_0024_003C_003E8__locals5.OCyEqvukJPb, out var value) && !value.Permanent)
		{
			uint num2 = (oYmg2kkBPbK ? IC2g2pnIrcM : Math.Max(IC2g2pnIrcM, fwNg2UbQpOK.Round + 1));
			if (num2 >= value.oiHEqcFMZar() && num2 - value.oiHEqcFMZar() < 5)
			{
				Dictionary<Pet, HolyEffect> dictionary = cFJg2RkJySa;
				Pet key2 = CS_0024_003C_003E8__locals5.OCyEqvukJPb;
				HolyEffect holyEffect = value.dfsEqoUnnhw();
				holyEffect.Permanent = true;
				holyEffect.nK2EqYgxwkp(jGtg293wEE1);
				holyEffect.uiZEqiEqX0R(P_1);
				dictionary[key2] = holyEffect;
			}
			else
			{
				cFJg2RkJySa.Remove(CS_0024_003C_003E8__locals5.OCyEqvukJPb);
			}
		}
	}

	private void khTg2BXQfK1(uint P_0, byte P_1)
	{
		bool flag = !iawg2qQhxOC(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			byte valueOrDefault = L8rg2wyGQvx.GetValueOrDefault(P_0);
			if (valueOrDefault != P_1)
			{
				iBfg2vyyixG(new Pet(P_0, valueOrDefault), P_1: true);
				L8rg2wyGQvx[P_0] = P_1;
			}
		}
	}

	public void OnReplace(ReplaceSpirit c)
	{
		khTg2BXQfK1(c.Id, c.NewIndex);
	}

	private void SEcg2jPbynm(Pet P_0, int P_1, object P_2, bool P_3 = false)
	{
		if (!iawg2qQhxOC(P_0.LwHEWw111e2()))
		{
			return;
		}
		if (P_1 == 0)
		{
			FightSettlementContext fightSettlementContext = h43g2tnMIqK;
			if (fightSettlementContext != null && fightSettlementContext.zd7gUWanvpd(P_2, P_0.XrnEWXSe167(), P_3))
			{
				return;
			}
		}
		Tycg2Ck6SN6[P_0] = P_1;
		if (P_1 == 0)
		{
			iBfg2vyyixG(P_0, P_1: false);
		}
	}

	private void aslg2ZnEgnB(BuffAffect P_0)
	{
		if (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpLeft > 0)
		{
			SEcg2jPbynm(new Pet(P_0.Id, P_0.Index), P_0.HpVar.HpLeft, P_0);
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			aslg2ZnEgnB(other);
		}
	}

	public void ObserveRound(FightResult result)
	{
		if (result.Round < IC2g2pnIrcM || result.Round < fwNg2UbQpOK.Round)
		{
			return;
		}
		if (L8rg2wyGQvx.Count == 0)
		{
			Begin();
		}
		if (result.Round != IC2g2pnIrcM)
		{
			FightSettlementContext fightSettlementContext = h43g2tnMIqK;
			if (fightSettlementContext != null && fightSettlementContext.ghFgUQqgkFF() && result.Round == IC2g2pnIrcM + 1)
			{
				KeyValuePair<(Pet, uint), Cycle>[] array = lsNg2m4WKBE.ToArray();
				foreach (KeyValuePair<(Pet, uint), Cycle> keyValuePair in array)
				{
					KeyValuePair<(Pet, uint), Cycle> keyValuePair2 = keyValuePair;
					var (tuple2, cycle2) = keyValuePair2;
					if (cycle2.YKcEqb0Hrmu() < IC2g2pnIrcM && IC2g2pnIrcM - cycle2.GcAEW10I288() < R5Fg2Wgoxvf(tuple2.Item2))
					{
						Dictionary<(Pet, uint), Cycle> dictionary = lsNg2m4WKBE;
						(Pet, uint) key = tuple2;
						Cycle cycle3 = cycle2.nQfEWpFYY7t();
						cycle3.tE1EWfi7pyr(cycle2.GcAEW10I288() + 1);
						cycle3.PsZEqyJFJdI(cycle2.YKcEqb0Hrmu() + 1);
						dictionary[key] = cycle3;
						if (tuple2.Item2 == 1750 && cFJg2RkJySa.TryGetValue(tuple2.Item1, out var value) && !value.Permanent)
						{
							Dictionary<Pet, HolyEffect> dictionary2 = cFJg2RkJySa;
							Pet item = tuple2.Item1;
							HolyEffect holyEffect = value.dfsEqoUnnhw();
							holyEffect.K2iEqrINYRD(value.oiHEqcFMZar() + 1);
							dictionary2[item] = holyEffect;
						}
					}
				}
			}
			IC2g2pnIrcM = result.Round;
			tk3g2hYZ04p.Clear();
			cOwg2N2F1lO.Clear();
		}
		h43g2tnMIqK = result.wi2gqyHa9Yj;
		IgIg2XcTZlq.Clear();
		osGg2Qw6p2I.Clear();
		JOhg22cBXyp.Clear();
		jGtg293wEE1 = 0;
		oYmg2kkBPbK = true;
		int num = 0;
		Dictionary<Pet, HolyEffect> dictionary3 = new Dictionary<Pet, HolyEffect>(cFJg2RkJySa);
		Dictionary<Pet, int> dictionary4 = new Dictionary<Pet, int>();
		HashSet<Pet> hashSet = new HashSet<Pet>();
		foreach (FightBlock block in result.Blocks)
		{
			if (block.Value is BuffAffect p_)
			{
				aslg2ZnEgnB(p_);
				continue;
			}
			if (!(block.Value is AttackResInfo attackResInfo))
			{
				continue;
			}
			num = (jGtg293wEE1 = num + 1);
			if (!iawg2qQhxOC(attackResInfo.OffenseId))
			{
				continue;
			}
			FightSettlementContext fightSettlementContext2 = h43g2tnMIqK;
			if (fightSettlementContext2 != null && fightSettlementContext2.B8VgUVEvgv7(num))
			{
				continue;
			}
			Pet pet = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
			bool flag = CombatModel.t4ggvr3bS3v(attackResInfo);
			bool flag2 = L8rg2wyGQvx.GetValueOrDefault(pet.LwHEWw111e2()) == pet.XrnEWXSe167();
			bool flag3 = Tycg2Ck6SN6.GetValueOrDefault(pet, 0) > 0;
			int value2;
			bool flag4 = Tycg2Ck6SN6.TryGetValue(pet, out value2) && value2 == 0;
			byte value3;
			bool flag5 = L8rg2wyGQvx.TryGetValue(pet.LwHEWw111e2(), out value3) && value3 >= 1 && value3 <= 6 && value3 != pet.XrnEWXSe167();
			if (attackResInfo.SkillId == 1750 && attackResInfo.SkillType == 5 && (flag5 || (flag4 && !attackResInfo.IsMiss && attackResInfo.AttackAffects.Count == 0)))
			{
				JOhg22cBXyp.Add((num, pet));
			}
			bool flag6 = flag2 && flag3;
			if (flag6)
			{
				bool flag7;
				switch (attackResInfo.SkillType)
				{
				case 1:
				case 3:
				case 5:
					flag7 = true;
					break;
				default:
					flag7 = false;
					break;
				}
				flag6 = flag7;
			}
			if (flag6)
			{
				dictionary4[pet] = num;
			}
			bool flag8;
			if (!flag)
			{
				byte skillType = attackResInfo.SkillType;
				if (((skillType >= 2 && skillType <= 4) || (attackResInfo.SkillType == 1 && flag2 && flag3)) && tk3g2hYZ04p.Add(attackResInfo.OffenseId))
				{
					flag8 = attackResInfo.SkillType == 1;
					goto IL_04e2;
				}
			}
			flag8 = false;
			goto IL_04e2;
			IL_04e2:
			if (attackResInfo.SkillType == 2)
			{
				uint skillId = attackResInfo.SkillId;
				if (skillId >= 1 && skillId <= 6)
				{
					khTg2BXQfK1(attackResInfo.OffenseId, (byte)attackResInfo.SkillId);
				}
			}
			flag6 = flag2 && flag3 && YgCg2IXpGYI(attackResInfo.SkillId);
			if (flag6)
			{
				byte skillType2 = attackResInfo.SkillType;
				bool flag9 = ((skillType2 == 1 || skillType2 == 5) ? true : false);
				flag6 = flag9;
			}
			if (flag6 && !flag)
			{
				(Pet, uint) key2 = (pet, attackResInfo.SkillId);
				lsNg2m4WKBE.TryGetValue(key2, out var value4);
				bool flag10 = attackResInfo.IsMiss || attackResInfo.AttackAffects.Any((AttackAffect f) => !f.IsPp || f.HpVar.HitTimes > 0);
				flag6 = flag8;
				if (flag6)
				{
					bool flag11 = flag10;
					if (!flag11)
					{
						uint skillId2 = attackResInfo.SkillId;
						bool flag12 = ((skillId2 == 1097 || skillId2 == 1750) ? true : false);
						flag11 = flag12;
					}
					flag6 = flag11;
				}
				if (flag6 && ((object)value4 == null || value4.YKcEqb0Hrmu() != IC2g2pnIrcM))
				{
					value4 = new Cycle(IC2g2pnIrcM, IC2g2pnIrcM, 1);
					lsNg2m4WKBE[key2] = value4;
					if (attackResInfo.SkillId == 1750 && !attackResInfo.IsMiss)
					{
						cFJg2RkJySa[pet] = new HolyEffect(IC2g2pnIrcM);
					}
				}
				else if ((object)value4 != null && IC2g2pnIrcM > value4.YKcEqb0Hrmu())
				{
					int num2 = (int)(IC2g2pnIrcM - value4.GcAEW10I288() + 1);
					if (num2 > R5Fg2Wgoxvf(attackResInfo.SkillId))
					{
						IgIg2XcTZlq[(num, pet, attackResInfo.SkillId)] = (0, true, true);
					}
					else
					{
						flag6 = flag10;
						if (!flag6)
						{
							uint skillId3 = attackResInfo.SkillId;
							bool flag13 = ((skillId3 == 1097 || skillId3 == 1750) ? true : false);
							flag6 = flag13;
						}
						if (flag6)
						{
							Cycle cycle4 = value4.nQfEWpFYY7t();
							cycle4.PsZEqyJFJdI(IC2g2pnIrcM);
							cycle4.tjLEq084Yj9(num2);
							value4 = cycle4;
							lsNg2m4WKBE[key2] = value4;
						}
					}
				}
				if (!IgIg2XcTZlq.ContainsKey((num, pet, attackResInfo.SkillId)) && (object)value4 != null && value4.YKcEqb0Hrmu() == IC2g2pnIrcM)
				{
					IgIg2XcTZlq[(num, pet, attackResInfo.SkillId)] = (value4.gbnEqHjgD52(), value4.gbnEqHjgD52() > 1 || attackResInfo.SkillType == 5, false);
				}
				if (attackResInfo.SkillId == 1750 && IgIg2XcTZlq.ContainsKey((num, pet, attackResInfo.SkillId)))
				{
					hashSet.Add(pet);
				}
			}
			foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
			{
				if (attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0))
				{
					SEcg2jPbynm(new Pet(attackAffect.Id, attackAffect.Index), attackAffect.HpVar.HpLeft, attackAffect);
				}
				if (attackAffect.HasAllHp)
				{
					for (int num3 = 0; num3 < attackAffect.AllSpiritsHp.Count; num3++)
					{
						SEcg2jPbynm(new Pet(attackAffect.Id, (byte)(num3 + 1)), attackAffect.AllSpiritsHp[num3], attackAffect, P_3: true);
					}
				}
			}
		}
		KeyValuePair<Pet, HolyEffect>[] array2 = cFJg2RkJySa.ToArray();
		foreach (KeyValuePair<Pet, HolyEffect> keyValuePair4 in array2)
		{
			keyValuePair4.Deconstruct(out var key3, out var value5);
			Pet pet2 = key3;
			HolyEffect holyEffect2 = value5;
			int num5 = (int)((IC2g2pnIrcM >= holyEffect2.oiHEqcFMZar()) ? (IC2g2pnIrcM - holyEffect2.oiHEqcFMZar()) : 0);
			bool flag14 = dictionary3.GetValueOrDefault(pet2)?.Permanent ?? false;
			bool flag15 = L8rg2wyGQvx.GetValueOrDefault(pet2.LwHEWw111e2()) == pet2.XrnEWXSe167() && Tycg2Ck6SN6.GetValueOrDefault(pet2) > 0;
			int valueOrDefault = dictionary4.GetValueOrDefault(pet2, Math.Max(0, holyEffect2.kt6EqdPutpX() - 1));
			ContinuationEffectNotice continuationEffectNotice = new ContinuationEffectNotice(IC2g2pnIrcM, valueOrDefault, pet2.LwHEWw111e2(), pet2.XrnEWXSe167(), 1750u, num5);
			if (!flag14 && !holyEffect2.yWyEqeM2mr2() && num5 >= 1 && num5 <= 5 && !hashSet.Contains(pet2) && (flag15 || holyEffect2.Permanent))
			{
				FightSettlementContext fightSettlementContext3 = h43g2tnMIqK;
				if ((fightSettlementContext3 == null || fightSettlementContext3.KI5gUvN5i5W(continuationEffectNotice)) && cOwg2N2F1lO.Add((pet2, num5)))
				{
					osGg2Qw6p2I.Add(continuationEffectNotice);
				}
			}
			if (holyEffect2.Permanent && !holyEffect2.RbZEqOnBfdt())
			{
				osGg2Qw6p2I.Add(new ContinuationEffectNotice(IC2g2pnIrcM, holyEffect2.kt6EqdPutpX(), pet2.LwHEWw111e2(), pet2.XrnEWXSe167(), 1750u, 0, Permanent: true));
				Dictionary<Pet, HolyEffect> dictionary5 = cFJg2RkJySa;
				Pet key4 = pet2;
				HolyEffect holyEffect3 = holyEffect2.dfsEqoUnnhw();
				holyEffect3.HliEqDTKqfO(P_0: true);
				dictionary5[key4] = holyEffect3;
			}
			else if (!holyEffect2.Permanent && num5 > 5)
			{
				cFJg2RkJySa.Remove(pet2);
			}
		}
		jGtg293wEE1 = 0;
		oYmg2kkBPbK = false;
	}

	public IEnumerable<ContinuationEffectNotice> EffectNotices(uint round)
	{
		CallbackScope29_0 CS_0024_003C_003E8__locals2 = new CallbackScope29_0();
		CS_0024_003C_003E8__locals2.OmYEqZDILXv = round;
		return osGg2Qw6p2I.Where((ContinuationEffectNotice n) => n.Round == CS_0024_003C_003E8__locals2.OmYEqZDILXv);
	}

	public SkillCastEvent WithReadout(SkillCastEvent cast)
	{
		if (cast.Round != IC2g2pnIrcM)
		{
			return cast;
		}
		Pet item = new Pet(cast.CasterUin, cast.CasterIndex);
		if (JOhg22cBXyp.Contains((cast.Order, item)))
		{
			return cast with
			{
				SuppressContinuationCast = true
			};
		}
		if (IgIg2XcTZlq.TryGetValue((cast.Order, item, cast.SkillId), out var value))
		{
			int num;
			if (cast.SkillId != 1750 || !value.Item2 || value.Item3)
			{
				(num, _, _) = value;
			}
			else
			{
				num = value.Item1 - 1;
			}
			int value2 = num;
			return cast with
			{
				ImplicitPhase = value2,
				ImplicitContinuation = value.Item2,
				IsImplicitExpiry = value.Item3,
				ShowActivePhase = (cast.SkillId == 1097)
			};
		}
		return cast;
	}

	static ExplicitContinuationMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
