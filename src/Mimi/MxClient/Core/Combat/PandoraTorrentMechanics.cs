using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class PandoraTorrentMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint uyxuEUd4EZm = P_0;

		[CompilerGenerated]
		private byte IOJuEmkv6Vv = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint G32uEWlGjjP()
		{
			return uyxuEUd4EZm;
		}

		[SpecialName]
		[CompilerGenerated]
		public void EwOuEqjeDCg(uint P_0)
		{
			uyxuEUd4EZm = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte YaQuEBFCTC8()
		{
			return IOJuEmkv6Vv;
		}

		[SpecialName]
		[CompilerGenerated]
		public void uPkuEjQWuiJ(byte P_0)
		{
			IOJuEmkv6Vv = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (GwNuElX3PlJ(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool GwNuElX3PlJ(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(G32uEWlGjjP().ToString());
			P_0.Append(", Index = ");
			P_0.Append(YaQuEBFCTC8().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(uyxuEUd4EZm) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(IOJuEmkv6Vv);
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
			if (EqualityComparer<uint>.Default.Equals(uyxuEUd4EZm, P_0.uyxuEUd4EZm))
			{
				return EqualityComparer<byte>.Default.Equals(IOJuEmkv6Vv, P_0.IOJuEmkv6Vv);
			}
			return false;
		}

		[CompilerGenerated]
		public void xnguEImnXli(out uint P_0, out byte P_1)
		{
			P_0 = G32uEWlGjjP();
			P_1 = YaQuEBFCTC8();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Head : IEquatable<Head>
	{
		[CompilerGenerated]
		private readonly Pet cAAuEsvcwC0;

		[CompilerGenerated]
		private readonly byte gK4uETrZkkA;

		[CompilerGenerated]
		private uint IYTuEAUBYkT;

		[CompilerGenerated]
		private readonly Pet wW3uE1JeFa7;

		public Pet Source
		{
			[CompilerGenerated]
			get
			{
				return cAAuEsvcwC0;
			}
			[CompilerGenerated]
			init
			{
				cAAuEsvcwC0 = value;
			}
		}

		public byte Type
		{
			[CompilerGenerated]
			get
			{
				return gK4uETrZkkA;
			}
			[CompilerGenerated]
			init
			{
				gK4uETrZkkA = value;
			}
		}

		public Pet Target
		{
			[CompilerGenerated]
			get
			{
				return wW3uE1JeFa7;
			}
			[CompilerGenerated]
			init
			{
				wW3uE1JeFa7 = value;
			}
		}

		public Head(Pet P_0, byte P_1, uint P_2, Pet P_3)
		{
			cAAuEsvcwC0 = P_0;
			gK4uETrZkkA = P_1;
			IYTuEAUBYkT = P_2;
			wW3uE1JeFa7 = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint IJKuENBH0Ub()
		{
			return IYTuEAUBYkT;
		}

		[SpecialName]
		[CompilerGenerated]
		public void XxNuE2b6smV(uint P_0)
		{
			IYTuEAUBYkT = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Head");
			stringBuilder.Append(" { ");
			if (de6uEwCGgXF(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool de6uEwCGgXF(StringBuilder P_0)
		{
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Type = ");
			P_0.Append(Type.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(IJKuENBH0Ub().ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Head P_0, Head P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Head P_0, Head P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Pet>.Default.GetHashCode(cAAuEsvcwC0) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(gK4uETrZkkA)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(IYTuEAUBYkT)) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(wW3uE1JeFa7);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Head)
			{
				return Equals((Head)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Head P_0)
		{
			if (EqualityComparer<Pet>.Default.Equals(cAAuEsvcwC0, P_0.cAAuEsvcwC0) && EqualityComparer<byte>.Default.Equals(gK4uETrZkkA, P_0.gK4uETrZkkA) && EqualityComparer<uint>.Default.Equals(IYTuEAUBYkT, P_0.IYTuEAUBYkT))
			{
				return EqualityComparer<Pet>.Default.Equals(wW3uE1JeFa7, P_0.wW3uE1JeFa7);
			}
			return false;
		}

		[CompilerGenerated]
		public void bD5uECc6eTn(out Pet P_0, out byte P_1, out uint P_2, out Pet P_3)
		{
			P_0 = Source;
			P_1 = Type;
			P_2 = IJKuENBH0Ub();
			P_3 = Target;
		}

		static Head()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Chain(uint P_0, int P_1) : IEquatable<Chain>
	{
		[CompilerGenerated]
		private uint WDUuuKvDuTN = P_0;

		[CompilerGenerated]
		private int BWcuuPrvsSk = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint n8MuuyqjKdC()
		{
			return WDUuuKvDuTN;
		}

		[SpecialName]
		[CompilerGenerated]
		public void uAHuugl9G7W(uint P_0)
		{
			WDUuuKvDuTN = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int lYquu04v8tP()
		{
			return BWcuuPrvsSk;
		}

		[SpecialName]
		[CompilerGenerated]
		public void FOCuuEvj3Ao(int P_0)
		{
			BWcuuPrvsSk = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Chain");
			stringBuilder.Append(" { ");
			if (YSMuEzSL0ac(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool YSMuEzSL0ac(StringBuilder P_0)
		{
			P_0.Append("Round = ");
			P_0.Append(n8MuuyqjKdC().ToString());
			P_0.Append(", Phase = ");
			P_0.Append(lYquu04v8tP().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Chain P_0, Chain P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Chain P_0, Chain P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<uint>.Default.GetHashCode(WDUuuKvDuTN) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(BWcuuPrvsSk);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Chain)
			{
				return Equals((Chain)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Chain P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(WDUuuKvDuTN, P_0.WDUuuKvDuTN))
			{
				return EqualityComparer<int>.Default.Equals(BWcuuPrvsSk, P_0.BWcuuPrvsSk);
			}
			return false;
		}

		[CompilerGenerated]
		public void o5muubMD6EP(out uint P_0, out int P_1)
		{
			P_0 = n8MuuyqjKdC();
			P_1 = lYquu04v8tP();
		}

		static Chain()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Effect : IEquatable<Effect>
	{

		[CompilerGenerated]
		private Type nqxuuxnHeh2
		{
			[CompilerGenerated]
			get
			{
				return typeof(Effect);
			}
		}

		public Pet Target { get; init; }

		[CompilerGenerated]
		private uint olcuuFFgn1e;

		public uint Until { get; init; }

		public int Version { get; init; }

		[CompilerGenerated]
		private bool kYduuaevCm1;

		public Effect(Pet P_0, uint P_1, uint P_2, int P_3, bool P_4 = false)
		{
			this.Target = P_0;
			olcuuFFgn1e = P_1;
			this.Until = P_2;
			this.Version = P_3;
			kYduuaevCm1 = P_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint AeCuu5ifM74()
		{
			return olcuuFFgn1e;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bZvuuLU3bFM(uint P_0)
		{
			olcuuFFgn1e = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool zCIuuYGCVvN()
		{
			return kYduuaevCm1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Ssxuu4gJtt3(bool P_0)
		{
			kYduuaevCm1 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Effect");
			stringBuilder.Append(" { ");
			if (yIwuu6N6xU6(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool yIwuu6N6xU6(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", Started = ");
			P_0.Append(AeCuu5ifM74().ToString());
			P_0.Append(", Until = ");
			P_0.Append(Until.ToString());
			P_0.Append(", Version = ");
			P_0.Append(Version.ToString());
			P_0.Append(", Settled = ");
			P_0.Append(zCIuuYGCVvN().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Effect? P_0, Effect? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Effect? P_0, Effect? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(nqxuuxnHeh2) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(olcuuFFgn1e)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.Until)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Version)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(kYduuaevCm1);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Effect);
		}

		[CompilerGenerated]
		public bool Equals(Effect? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && nqxuuxnHeh2 == P_0.nqxuuxnHeh2 && EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target) && EqualityComparer<uint>.Default.Equals(olcuuFFgn1e, P_0.olcuuFFgn1e) && EqualityComparer<uint>.Default.Equals(this.Until, P_0.Until) && EqualityComparer<int>.Default.Equals(this.Version, P_0.Version))
				{
					return EqualityComparer<bool>.Default.Equals(kYduuaevCm1, P_0.kYduuaevCm1);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Effect rUKuuoAJGmp()
		{
			return new Effect(this);
		}

		[CompilerGenerated]
		private Effect(Effect P_0)
		{
			this.Target = P_0.Target;
			olcuuFFgn1e = P_0.olcuuFFgn1e;
			this.Until = P_0.Until;
			this.Version = P_0.Version;
			kYduuaevCm1 = P_0.kYduuaevCm1;
		}

		[CompilerGenerated]
		public void PpyuuM3oxcB(out Pet P_0, out uint P_1, out uint P_2, out int P_3, out bool P_4)
		{
			P_0 = Target;
			P_1 = AeCuu5ifM74();
			P_2 = Until;
			P_3 = Version;
			P_4 = zCIuuYGCVvN();
		}

		static Effect()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class TorrentActionObservation
	{
		public Chain xpBuuVpMfgg;

		public int iQjuul6ZHiS;

		public int MZuuuI5dxLC;

		public bool st6uuWZ5iDG;

		public bool lEPuuq7MRwq;

		public bool QlVuuvfKPAS;

		public bool UuquuBS5g2d;

		public bool rNkuujTHpKR;

		public bool UPXuuZGcTrj;

		public bool PMvuuUOkowP;

		public bool nE7uumrPfqT;

		public bool PHWuut7Igiw;

		public readonly Dictionary<Pet, int> GjpuuwG7DYm;

		public readonly HashSet<string> l6huuCDLTFT;

		public TorrentActionObservation()
		{
			GjpuuwG7DYm = new Dictionary<Pet, int>();
			l6huuCDLTFT = new HashSet<string>(StringComparer.Ordinal);
		}

		static TorrentActionObservation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope43_0
	{
		public Pet pcOuuAVgSYI;

		static CallbackScope43_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope47_0
	{
		public AttackResInfo ebauKb1Leld;

		public Head IZRuKygbaxW;

		static CallbackScope47_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope48_0
	{
		public uint voQuK0YcNHR;

		static CallbackScope48_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope49_0
	{
		public PandoraTorrentMechanics BGMuKuSvNjV;

		public uint qqguKKLoBJP;

		static CallbackScope49_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope49_1
	{
		public Pet lsIuKoyhJTh;

		public Dictionary<string, TalentDisplayMark> j4MuKMfyFRs;

		static CallbackScope49_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint Skill = 3911u;

	public const string TargetMark = "pandora_healing_flat";

	private readonly CombatModel DWpH0r3kjMK;

	private readonly ContinuationMechanics uc8H05yuEdJ;

	private readonly Dictionary<uint, byte> GnjH0LBpaoI;

	private readonly Dictionary<Pet, int> yoNH08sQtl7;

	private readonly Dictionary<Pet, int> o9PH0OjjBIx;

	private readonly Dictionary<Pet, uint> vYuH0Dn5CVM;

	private readonly Dictionary<(uint, byte, byte), uint> EqgH0JCTMUs;

	private readonly Dictionary<Pet, Chain> gWVH0dTcBSX;

	private readonly Dictionary<Pet, Effect> itpH0YkFlGL;

	private readonly Dictionary<Head, TorrentActionObservation> xEXH040sIGe;

	private readonly Dictionary<uint, Head> aaPH0eLQFSY;

	private readonly HashSet<Head> XMSH0i6vlbQ;

	private readonly HashSet<uint> ooQH0F5YB1o;

	private readonly HashSet<(string, bool)> AFoH07HQaWu;

	private readonly List<ContinuationEffectNotice> ztxH0nHwaS2;

	private uint sHBH0aJuTPN;

	private uint aEjH035rgLj;

	private FightSettlementContext? KKKH0VyAAVh;

	public PandoraTorrentMechanics(CombatModel model, ContinuationMechanics continuations)
	{
		GnjH0LBpaoI = new Dictionary<uint, byte>();
		yoNH08sQtl7 = new Dictionary<Pet, int>();
		o9PH0OjjBIx = new Dictionary<Pet, int>();
		vYuH0Dn5CVM = new Dictionary<Pet, uint>();
		EqgH0JCTMUs = new Dictionary<(uint, byte, byte), uint>();
		gWVH0dTcBSX = new Dictionary<Pet, Chain>();
		itpH0YkFlGL = new Dictionary<Pet, Effect>();
		xEXH040sIGe = new Dictionary<Head, TorrentActionObservation>();
		aaPH0eLQFSY = new Dictionary<uint, Head>();
		XMSH0i6vlbQ = new HashSet<Head>();
		ooQH0F5YB1o = new HashSet<uint>();
		AFoH07HQaWu = new HashSet<(string, bool)>();
		ztxH0nHwaS2 = new List<ContinuationEffectNotice>();
		DWpH0r3kjMK = model;
		uc8H05yuEdJ = continuations;
	}

	private bool sxBHHzT31A3(uint P_0)
	{
		if (P_0 == 0)
		{
			return false;
		}
		if (P_0 != DWpH0r3kjMK.MyUin)
		{
			return P_0 == DWpH0r3kjMK.RivalUin;
		}
		return true;
	}

	private SpiritState? qeZH0bjEXpi(Pet P_0)
	{
		if (P_0.G32uEWlGjjP() != DWpH0r3kjMK.MyUin)
		{
			if (P_0.G32uEWlGjjP() != DWpH0r3kjMK.RivalUin)
			{
				return null;
			}
			return BattleState.Find(DWpH0r3kjMK.RivalSpirits, P_0.YaQuEBFCTC8());
		}
		return BattleState.Find(DWpH0r3kjMK.MySpirits, P_0.YaQuEBFCTC8());
	}

	private int Version(Pet p)
	{
		return yoNH08sQtl7.GetValueOrDefault(p);
	}

	private bool nXnH0yRA9pX(Pet P_0)
	{
		SpiritState spiritState = qeZH0bjEXpi(P_0);
		if (spiritState != null && spiritState.Id != 0)
		{
			return o9PH0OjjBIx.GetValueOrDefault(P_0) > 0;
		}
		return false;
	}

	private bool UVuH0ghWKfj(Pet P_0)
	{
		if (vYuH0Dn5CVM.TryGetValue(P_0, out var value))
		{
			return value >= sHBH0aJuTPN;
		}
		return false;
	}

	private static Head SS7H0HPKi7a(AttackResInfo P_0)
	{
		return new Head(new Pet(P_0.OffenseId, P_0.OffenseIndex), P_0.SkillType, P_0.SkillId, new Pet(P_0.DefenseId, P_0.DefenseIndex));
	}

	private static bool aLmH00OpGdG(AttackAffect P_0)
	{
		if (P_0.HpVar.HitTimes <= 0)
		{
			if (!P_0.IsPp)
			{
				return P_0.HpVar.HpV != 0;
			}
			return false;
		}
		return true;
	}

	private static bool vmgH0EiOZO3(AttackAffect P_0)
	{
		if (!aLmH00OpGdG(P_0) && !P_0.HasAllHp && P_0.BuffVars.Count <= 0)
		{
			return P_0.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0);
		}
		return true;
	}

	private static bool Pending(Chain c, uint round)
	{
		int num = c.lYquu04v8tP();
		if ((uint)(num - 1) <= 1u)
		{
			return c.n8MuuyqjKdC() + 1 == round;
		}
		return false;
	}

	public void Reset()
	{
		GnjH0LBpaoI.Clear();
		yoNH08sQtl7.Clear();
		o9PH0OjjBIx.Clear();
		vYuH0Dn5CVM.Clear();
		EqgH0JCTMUs.Clear();
		gWVH0dTcBSX.Clear();
		itpH0YkFlGL.Clear();
		xEXH040sIGe.Clear();
		aaPH0eLQFSY.Clear();
		XMSH0i6vlbQ.Clear();
		ooQH0F5YB1o.Clear();
		AFoH07HQaWu.Clear();
		ztxH0nHwaS2.Clear();
		sHBH0aJuTPN = (aEjH035rgLj = 0u);
		KKKH0VyAAVh = null;
		K4SH0SrOcTh();
	}

	public void Begin()
	{
		foreach (SpiritState mySpirit in DWpH0r3kjMK.MySpirits)
		{
			o9PH0OjjBIx[new Pet(DWpH0r3kjMK.MyUin, (byte)mySpirit.Index)] = mySpirit.Hp;
		}
		foreach (SpiritState rivalSpirit in DWpH0r3kjMK.RivalSpirits)
		{
			o9PH0OjjBIx[new Pet(DWpH0r3kjMK.RivalUin, (byte)rivalSpirit.Index)] = rivalSpirit.Hp;
		}
		GnjH0LBpaoI[DWpH0r3kjMK.MyUin] = (byte)DWpH0r3kjMK.MyActiveIndex;
		GnjH0LBpaoI[DWpH0r3kjMK.RivalUin] = (byte)DWpH0r3kjMK.RivalActiveIndex;
	}

	private void f6YH0u7c7NU(uint P_0, byte P_1)
	{
		bool flag = !sxBHHzT31A3(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = qeZH0bjEXpi(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = GnjH0LBpaoI.GetValueOrDefault(P_0);
		if (valueOrDefault != P_1)
		{
			if (valueOrDefault > 0)
			{
				Pet pet = new Pet(P_0, valueOrDefault);
				yoNH08sQtl7[pet] = Version(pet) + 1;
				gWVH0dTcBSX.Remove(pet);
				itpH0YkFlGL.Remove(pet);
				jnWH0PKv0sO(pet);
			}
			GnjH0LBpaoI[P_0] = P_1;
		}
	}

	private void uDAH0K5vJZv(uint P_0, byte P_1, byte P_2)
	{
		bool flag = !sxBHHzT31A3(P_0);
		if (!flag)
		{
			bool flag2 = ((P_2 < 1 || P_2 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = qeZH0bjEXpi(new Pet(P_0, P_2));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = GnjH0LBpaoI.GetValueOrDefault(P_0, P_1);
		if (valueOrDefault != P_2)
		{
			if (valueOrDefault > 0)
			{
				vYuH0Dn5CVM[new Pet(P_0, valueOrDefault)] = Math.Max(sHBH0aJuTPN, DWpH0r3kjMK.Round) + 1;
			}
			vYuH0Dn5CVM.Remove(new Pet(P_0, P_2));
			f6YH0u7c7NU(P_0, P_2);
		}
	}

	public void OnReplace(ReplaceSpirit cs)
	{
		if (cs.OldIndex != cs.NewIndex && sxBHHzT31A3(cs.Id))
		{
			EqgH0JCTMUs[(cs.Id, cs.OldIndex, cs.NewIndex)] = Math.Max(sHBH0aJuTPN, DWpH0r3kjMK.Round) + 1;
			EqgH0JCTMUs[(cs.Id, cs.NewIndex, cs.NewIndex)] = Math.Max(sHBH0aJuTPN, DWpH0r3kjMK.Round) + 1;
		}
		uDAH0K5vJZv(cs.Id, cs.OldIndex, cs.NewIndex);
		K4SH0SrOcTh();
	}

	public bool BeginDecision(uint round)
	{
		aEjH035rgLj = Math.Max(aEjH035rgLj, round);
		return K4SH0SrOcTh();
	}

	private void jnWH0PKv0sO(Pet P_0)
	{
		CallbackScope43_0 CS_0024_003C_003E8__locals2 = new CallbackScope43_0();
		CS_0024_003C_003E8__locals2.pcOuuAVgSYI = P_0;
		Pet[] array = itpH0YkFlGL.Where(delegate(KeyValuePair<Pet, Effect> p)
		{
			KeyValuePair<Pet, Effect> keyValuePair = p;
			return keyValuePair.Value.Target == CS_0024_003C_003E8__locals2.pcOuuAVgSYI;
		}).Select(delegate(KeyValuePair<Pet, Effect> p)
		{
			KeyValuePair<Pet, Effect> keyValuePair = p;
			return keyValuePair.Key;
		}).ToArray();
		foreach (Pet key in array)
		{
			itpH0YkFlGL.Remove(key);
		}
	}

	private void YHDH0Gq3ngL(Pet P_0, int P_1, object P_2, bool P_3 = false)
	{
		bool flag = !sxBHHzT31A3(P_0.G32uEWlGjjP());
		if (!flag)
		{
			byte b = P_0.YaQuEBFCTC8();
			bool flag2 = ((b < 1 || b > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		if (P_1 == 0)
		{
			FightSettlementContext kKKH0VyAAVh = KKKH0VyAAVh;
			if (kKKH0VyAAVh != null && kKKH0VyAAVh.zd7gUWanvpd(P_2, P_0.YaQuEBFCTC8(), P_3))
			{
				return;
			}
		}
		if (P_1 == 0 && o9PH0OjjBIx.GetValueOrDefault(P_0) > 0)
		{
			yoNH08sQtl7[P_0] = Version(P_0) + 1;
			gWVH0dTcBSX.Remove(P_0);
			jnWH0PKv0sO(P_0);
		}
		o9PH0OjjBIx[P_0] = P_1;
	}

	private void iyuH066k8w4(AttackAffect P_0)
	{
		if (aLmH00OpGdG(P_0))
		{
			YHDH0Gq3ngL(new Pet(P_0.Id, P_0.Index), P_0.HpVar.HpLeft, P_0);
		}
		if (P_0.HasAllHp)
		{
			for (int i = 0; i < Math.Min(6, P_0.AllSpiritsHp.Count); i++)
			{
				YHDH0Gq3ngL(new Pet(P_0.Id, (byte)(i + 1)), P_0.AllSpiritsHp[i], P_0, P_3: true);
			}
		}
	}

	private void CY2H0ofSRwP(BuffAffect P_0)
	{
		if (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpLeft > 0)
		{
			YHDH0Gq3ngL(new Pet(P_0.Id, P_0.Index), P_0.HpVar.HpLeft, P_0);
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			CY2H0ofSRwP(other);
		}
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		ztxH0nHwaS2.Clear();
		if (result.Round < sHBH0aJuTPN || result.Round < DWpH0r3kjMK.Round)
		{
			return;
		}
		if (GnjH0LBpaoI.Count == 0)
		{
			Begin();
		}
		Pet key;
		if (result.Round > sHBH0aJuTPN)
		{
			FightSettlementContext kKKH0VyAAVh = KKKH0VyAAVh;
			if (kKKH0VyAAVh != null && kKKH0VyAAVh.ghFgUQqgkFF() && result.Round == sHBH0aJuTPN + 1)
			{
				KeyValuePair<Pet, Chain>[] array = gWVH0dTcBSX.ToArray();
				KeyValuePair<Pet, Chain>[] array2 = array;
				foreach (KeyValuePair<Pet, Chain> keyValuePair in array2)
				{
					keyValuePair.Deconstruct(out key, out var value);
					Pet key2 = key;
					Chain chain = value;
					if (Pending(chain, sHBH0aJuTPN))
					{
						Dictionary<Pet, Chain> dictionary = gWVH0dTcBSX;
						value = chain;
						value.uAHuugl9G7W(sHBH0aJuTPN);
						dictionary[key2] = value;
					}
				}
			}
			sHBH0aJuTPN = result.Round;
			xEXH040sIGe.Clear();
			aaPH0eLQFSY.Clear();
			XMSH0i6vlbQ.Clear();
			ooQH0F5YB1o.Clear();
			AFoH07HQaWu.Clear();
			Pet[] array3 = vYuH0Dn5CVM.Where(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair3 = p;
				return keyValuePair3.Value < sHBH0aJuTPN;
			}).Select(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair3 = p;
				return keyValuePair3.Key;
			}).ToArray();
			foreach (Pet key3 in array3)
			{
				vYuH0Dn5CVM.Remove(key3);
			}
			(uint, byte, byte)[] array4 = EqgH0JCTMUs.Where(delegate(KeyValuePair<(uint, byte, byte), uint> p)
			{
				KeyValuePair<(uint, byte, byte), uint> keyValuePair3 = p;
				return keyValuePair3.Value < sHBH0aJuTPN;
			}).Select(delegate(KeyValuePair<(uint, byte, byte), uint> p)
			{
				KeyValuePair<(uint, byte, byte), uint> keyValuePair3 = p;
				return keyValuePair3.Key;
			}).ToArray();
			(uint, byte, byte)[] array5 = array4;
			foreach ((uint, byte, byte) key4 in array5)
			{
				EqgH0JCTMUs.Remove(key4);
			}
		}
		KKKH0VyAAVh = result.wi2gqyHa9Yj;
		int num3 = 0;
		foreach (FightBlock block in result.Blocks)
		{
			CallbackScope47_0 CS_0024_003C_003E8__locals83 = new CallbackScope47_0();
			if (block.Value is AttackResInfo)
			{
				num3++;
			}
			bool flag = block.Value is AttackResInfo { SkillId: 3911u, SkillType: 1, IsMiss: false } attackResInfo && (attackResInfo.AttackAffects.Count == 0 || CombatModel.t4ggvr3bS3v(attackResInfo)) && uc8H05yuEdJ.KX8gwRO20Jt(attackResInfo, num3);
			if (!AFoH07HQaWu.Add((JsonSerializer.Serialize(block.Value), flag)))
			{
				continue;
			}
			if (block.Value is BuffAffect p_)
			{
				CY2H0ofSRwP(p_);
				continue;
			}
			object value2 = block.Value;
			CS_0024_003C_003E8__locals83.ebauKb1Leld = value2 as AttackResInfo;
			if (CS_0024_003C_003E8__locals83.ebauKb1Leld == null || !sxBHHzT31A3(CS_0024_003C_003E8__locals83.ebauKb1Leld.OffenseId))
			{
				continue;
			}
			CS_0024_003C_003E8__locals83.IZRuKygbaxW = SS7H0HPKi7a(CS_0024_003C_003E8__locals83.ebauKb1Leld);
			bool flag2 = UVuH0ghWKfj(CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source) && GnjH0LBpaoI.GetValueOrDefault(CS_0024_003C_003E8__locals83.ebauKb1Leld.OffenseId) != CS_0024_003C_003E8__locals83.ebauKb1Leld.OffenseIndex;
			bool flag3 = CS_0024_003C_003E8__locals83.ebauKb1Leld.AttackAffects.Any(vmgH0EiOZO3);
			byte skillType = CS_0024_003C_003E8__locals83.ebauKb1Leld.SkillType;
			if (skillType >= 1 && skillType <= 4 && XMSH0i6vlbQ.Add(CS_0024_003C_003E8__locals83.IZRuKygbaxW))
			{
				if (CS_0024_003C_003E8__locals83.ebauKb1Leld.SkillType == 2)
				{
					uint skillId = CS_0024_003C_003E8__locals83.ebauKb1Leld.SkillId;
					if (skillId >= 1 && skillId <= 6)
					{
						if (!EqgH0JCTMUs.TryGetValue((CS_0024_003C_003E8__locals83.ebauKb1Leld.OffenseId, CS_0024_003C_003E8__locals83.ebauKb1Leld.OffenseIndex, (byte)CS_0024_003C_003E8__locals83.ebauKb1Leld.SkillId), out var value3) || value3 < sHBH0aJuTPN)
						{
							uDAH0K5vJZv(CS_0024_003C_003E8__locals83.ebauKb1Leld.OffenseId, CS_0024_003C_003E8__locals83.ebauKb1Leld.OffenseIndex, (byte)CS_0024_003C_003E8__locals83.ebauKb1Leld.SkillId);
						}
						goto IL_05e2;
					}
				}
				if (flag3 && !flag2)
				{
					f6YH0u7c7NU(CS_0024_003C_003E8__locals83.ebauKb1Leld.OffenseId, CS_0024_003C_003E8__locals83.ebauKb1Leld.OffenseIndex);
				}
				goto IL_05e2;
			}
			goto IL_0637;
			IL_05e2:
			if (flag3 && !UVuH0ghWKfj(CS_0024_003C_003E8__locals83.IZRuKygbaxW.Target))
			{
				f6YH0u7c7NU(CS_0024_003C_003E8__locals83.ebauKb1Leld.DefenseId, CS_0024_003C_003E8__locals83.ebauKb1Leld.DefenseIndex);
			}
			goto IL_0637;
			IL_0637:
			if (!flag2)
			{
				skillType = CS_0024_003C_003E8__locals83.ebauKb1Leld.SkillType;
				if (skillType >= 1 && skillType <= 4)
				{
					aaPH0eLQFSY.TryAdd(CS_0024_003C_003E8__locals83.ebauKb1Leld.OffenseId, CS_0024_003C_003E8__locals83.IZRuKygbaxW);
				}
			}
			ContinuationEffectNotice continuationEffectNotice = null;
			bool flag4;
			if (!flag2)
			{
				skillType = CS_0024_003C_003E8__locals83.ebauKb1Leld.SkillType;
				if (skillType >= 1 && skillType <= 4)
				{
					int num4 = ((CS_0024_003C_003E8__locals83.ebauKb1Leld.SkillType != 1 || flag3) ? 1 : (CS_0024_003C_003E8__locals83.ebauKb1Leld.IsMiss ? 1 : 0));
					if ((num4 | (flag ? 1 : 0)) != 0 && ooQH0F5YB1o.Add(CS_0024_003C_003E8__locals83.ebauKb1Leld.OffenseId))
					{
						KeyValuePair<Pet, Effect>[] array6 = itpH0YkFlGL.Where((KeyValuePair<Pet, Effect> p) => p.Key.G32uEWlGjjP() == CS_0024_003C_003E8__locals83.ebauKb1Leld.OffenseId).ToArray();
						KeyValuePair<Pet, Effect>[] array7 = array6;
						foreach (KeyValuePair<Pet, Effect> keyValuePair2 in array7)
						{
							keyValuePair2.Deconstruct(out key, out var value4);
							Pet pet = key;
							Effect effect = value4;
							if (effect.Until <= sHBH0aJuTPN)
							{
								itpH0YkFlGL.Remove(pet);
							}
							flag4 = pet != CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source;
							if (!flag4)
							{
								skillType = CS_0024_003C_003E8__locals83.ebauKb1Leld.SkillType;
								bool flag5 = ((skillType == 1 || skillType == 3) ? true : false);
								flag4 = !flag5;
							}
							if (flag4 || sHBH0aJuTPN <= effect.AeCuu5ifM74() || sHBH0aJuTPN > effect.Until || (CS_0024_003C_003E8__locals83.ebauKb1Leld.SkillType == 1 && CS_0024_003C_003E8__locals83.ebauKb1Leld.SkillId == 3911))
							{
								continue;
							}
							ContinuationEffectNotice continuationEffectNotice2 = new ContinuationEffectNotice(sHBH0aJuTPN, num3, pet.G32uEWlGjjP(), pet.YaQuEBFCTC8(), 3911u, (int)(sHBH0aJuTPN - effect.AeCuu5ifM74()));
							continuationEffectNotice2.P66g2uGGp8c(CS_0024_003C_003E8__locals83.ebauKb1Leld);
							uint item = effect.Target.G32uEWlGjjP();
							key = effect.Target;
							continuationEffectNotice2.iHwg260V8wQ = (item, key.YaQuEBFCTC8());
							ContinuationEffectNotice continuationEffectNotice3 = continuationEffectNotice2;
							if (sHBH0aJuTPN < effect.Until)
							{
								ztxH0nHwaS2.Add(continuationEffectNotice3);
								continue;
							}
							FightSettlementContext kKKH0VyAAVh2 = KKKH0VyAAVh;
							if (kKKH0VyAAVh2 == null || kKKH0VyAAVh2.KI5gUvN5i5W(continuationEffectNotice3))
							{
								Dictionary<Pet, Effect> dictionary2 = itpH0YkFlGL;
								Pet key5 = pet;
								Effect effect2 = effect.rUKuuoAJGmp();
								effect2.Ssxuu4gJtt3(P_0: true);
								dictionary2[key5] = effect2;
								continuationEffectNotice = continuationEffectNotice3;
							}
						}
					}
				}
			}
			flag4 = CS_0024_003C_003E8__locals83.ebauKb1Leld.SkillId != 3911;
			if (!flag4)
			{
				skillType = CS_0024_003C_003E8__locals83.ebauKb1Leld.SkillType;
				bool flag6 = ((skillType == 1 || skillType == 5) ? true : false);
				flag4 = !flag6;
			}
			if (flag4)
			{
				foreach (AttackAffect attackAffect in CS_0024_003C_003E8__locals83.ebauKb1Leld.AttackAffects)
				{
					iyuH066k8w4(attackAffect);
				}
				if ((object)continuationEffectNotice != null && itpH0YkFlGL.ContainsKey(CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source))
				{
					ztxH0nHwaS2.Add(continuationEffectNotice);
				}
				continue;
			}
			if (!xEXH040sIGe.TryGetValue(CS_0024_003C_003E8__locals83.IZRuKygbaxW, out var value5))
			{
				value5 = new TorrentActionObservation
				{
					xpBuuVpMfgg = gWVH0dTcBSX.GetValueOrDefault(CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source),
					iQjuul6ZHiS = Version(CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source),
					MZuuuI5dxLC = Version(CS_0024_003C_003E8__locals83.IZRuKygbaxW.Target),
					st6uuWZ5iDG = (!flag2 && CS_0024_003C_003E8__locals83.ebauKb1Leld.SkillType == 1 && aaPH0eLQFSY.GetValueOrDefault(CS_0024_003C_003E8__locals83.ebauKb1Leld.OffenseId) == CS_0024_003C_003E8__locals83.IZRuKygbaxW),
					lEPuuq7MRwq = (sxBHHzT31A3(CS_0024_003C_003E8__locals83.ebauKb1Leld.DefenseId) && CS_0024_003C_003E8__locals83.ebauKb1Leld.DefenseId != CS_0024_003C_003E8__locals83.ebauKb1Leld.OffenseId && GnjH0LBpaoI.GetValueOrDefault(CS_0024_003C_003E8__locals83.ebauKb1Leld.DefenseId) == CS_0024_003C_003E8__locals83.ebauKb1Leld.DefenseIndex)
				};
				foreach (KeyValuePair<Pet, int> item2 in o9PH0OjjBIx)
				{
					value5.GjpuuwG7DYm[item2.Key] = item2.Value;
				}
				xEXH040sIGe.Add(CS_0024_003C_003E8__locals83.IZRuKygbaxW, value5);
			}
			value5.PHWuut7Igiw |= CS_0024_003C_003E8__locals83.ebauKb1Leld.IsMiss;
			value5.QlVuuvfKPAS |= flag;
			foreach (AttackAffect attackAffect2 in CS_0024_003C_003E8__locals83.ebauKb1Leld.AttackAffects)
			{
				if (!value5.l6huuCDLTFT.Add(JsonSerializer.Serialize(attackAffect2)))
				{
					continue;
				}
				value5.QlVuuvfKPAS |= vmgH0EiOZO3(attackAffect2);
				if (aLmH00OpGdG(attackAffect2))
				{
					Pet pet2 = new Pet(attackAffect2.Id, attackAffect2.Index);
					int valueOrDefault = value5.GjpuuwG7DYm.GetValueOrDefault(pet2);
					int hpLeft = attackAffect2.HpVar.HpLeft;
					if (pet2 == CS_0024_003C_003E8__locals83.IZRuKygbaxW.Target)
					{
						value5.rNkuujTHpKR |= attackAffect2.HpVar.HpV > 0;
						value5.UPXuuZGcTrj |= attackAffect2.HpVar.HpV < 0 || hpLeft < valueOrDefault;
					}
					if (pet2 == CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source)
					{
						value5.PMvuuUOkowP |= attackAffect2.HpVar.HpV > 0;
					}
					uint num6 = pet2.G32uEWlGjjP();
					key = CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source;
					if (num6 == key.G32uEWlGjjP())
					{
						byte b = pet2.YaQuEBFCTC8();
						key = CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source;
						if (Math.Abs(b - key.YaQuEBFCTC8()) == 1)
						{
							TorrentActionObservation torrentActionObservation = value5;
							bool uuquuBS5g2d = torrentActionObservation.UuquuBS5g2d;
							int num8;
							if (hpLeft > 0)
							{
								int num7 = valueOrDefault - hpLeft;
								if (num7 <= 0 || num7 > 40)
								{
									short hpV = attackAffect2.HpVar.HpV;
									num8 = ((hpV >= -40 && hpV < 0) ? 1 : 0);
								}
								else
								{
									num8 = 1;
								}
							}
							else
							{
								num8 = 0;
							}
							torrentActionObservation.UuquuBS5g2d = (byte)((uuquuBS5g2d ? 1 : 0) | num8) != 0;
						}
					}
					value5.GjpuuwG7DYm[pet2] = hpLeft;
				}
				uint id = attackAffect2.Id;
				key = CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source;
				if (id == key.G32uEWlGjjP())
				{
					byte index = attackAffect2.Index;
					key = CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source;
					if (Math.Abs(index - key.YaQuEBFCTC8()) == 1 && attackAffect2.ProVars.Dp < 0)
					{
						value5.nE7uumrPfqT = true;
					}
				}
				if (attackAffect2.HasAllHp)
				{
					for (int num9 = 0; num9 < Math.Min(6, attackAffect2.AllSpiritsHp.Count); num9++)
					{
						Pet key6 = new Pet(attackAffect2.Id, (byte)(num9 + 1));
						int num10 = attackAffect2.AllSpiritsHp[num9];
						uint id2 = attackAffect2.Id;
						key = CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source;
						if (id2 == key.G32uEWlGjjP())
						{
							byte b2 = key6.YaQuEBFCTC8();
							key = CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source;
							if (Math.Abs(b2 - key.YaQuEBFCTC8()) == 1)
							{
								TorrentActionObservation torrentActionObservation2 = value5;
								bool uuquuBS5g2d2 = torrentActionObservation2.UuquuBS5g2d;
								int num12;
								if (num10 > 0)
								{
									int num11 = value5.GjpuuwG7DYm.GetValueOrDefault(key6) - num10;
									num12 = ((num11 > 0 && num11 <= 40) ? 1 : 0);
								}
								else
								{
									num12 = 0;
								}
								torrentActionObservation2.UuquuBS5g2d = (byte)((uuquuBS5g2d2 ? 1 : 0) | num12) != 0;
							}
						}
						value5.GjpuuwG7DYm[key6] = num10;
					}
				}
				iyuH066k8w4(attackAffect2);
			}
			if (flag2 || !nXnH0yRA9pX(CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source) || Version(CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source) != value5.iQjuul6ZHiS)
			{
				continue;
			}
			bool flag7 = Pending(value5.xpBuuVpMfgg, sHBH0aJuTPN);
			bool flag8 = value5.UuquuBS5g2d || (value5.rNkuujTHpKR && !value5.UPXuuZGcTrj);
			int num13 = ((value5.UPXuuZGcTrj && value5.PMvuuUOkowP) ? 1 : ((value5.xpBuuVpMfgg.lYquu04v8tP() == 2) ? (value5.nE7uumrPfqT ? 1 : 0) : 0));
			bool flag9 = (byte)num13 != 0;
			if (value5.QlVuuvfKPAS)
			{
				if (value5.PHWuut7Igiw && itpH0YkFlGL.TryGetValue(CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source, out var value6) && value6.AeCuu5ifM74() == sHBH0aJuTPN)
				{
					itpH0YkFlGL.Remove(CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source);
				}
				if (flag || (value5.st6uuWZ5iDG && (flag8 || (!flag7 && !flag9))))
				{
					gWVH0dTcBSX[CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source] = new Chain(sHBH0aJuTPN, 1);
					if (!value5.PHWuut7Igiw && value5.lEPuuq7MRwq && nXnH0yRA9pX(CS_0024_003C_003E8__locals83.IZRuKygbaxW.Target) && Version(CS_0024_003C_003E8__locals83.IZRuKygbaxW.Target) == value5.MZuuuI5dxLC)
					{
						byte valueOrDefault2 = GnjH0LBpaoI.GetValueOrDefault(CS_0024_003C_003E8__locals83.IZRuKygbaxW.Target.G32uEWlGjjP());
						key = CS_0024_003C_003E8__locals83.IZRuKygbaxW.Target;
						if (valueOrDefault2 == key.YaQuEBFCTC8())
						{
							itpH0YkFlGL[CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source] = new Effect(CS_0024_003C_003E8__locals83.IZRuKygbaxW.Target, sHBH0aJuTPN, sHBH0aJuTPN + 3, value5.MZuuuI5dxLC);
						}
					}
				}
				else if (flag7 && (flag9 || !value5.st6uuWZ5iDG))
				{
					gWVH0dTcBSX[CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source] = new Chain(sHBH0aJuTPN, value5.xpBuuVpMfgg.lYquu04v8tP() + 1);
					if (itpH0YkFlGL.TryGetValue(CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source, out var value7) && value7.Target == CS_0024_003C_003E8__locals83.IZRuKygbaxW.Target && value7.AeCuu5ifM74() < sHBH0aJuTPN && sHBH0aJuTPN < value7.Until && !ztxH0nHwaS2.Any((ContinuationEffectNotice n) => n.OwnerUin == CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source.G32uEWlGjjP() && n.SourceIndex == CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source.YaQuEBFCTC8()))
					{
						List<ContinuationEffectNotice> list = ztxH0nHwaS2;
						uint round = sHBH0aJuTPN;
						int afterOrder = num3;
						uint ownerUin = CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source.G32uEWlGjjP();
						key = CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source;
						list.Add(new ContinuationEffectNotice(round, afterOrder, ownerUin, key.YaQuEBFCTC8(), 3911u, (int)(sHBH0aJuTPN - value7.AeCuu5ifM74())));
					}
				}
			}
			else if (value5.st6uuWZ5iDG && !flag7)
			{
				gWVH0dTcBSX[CS_0024_003C_003E8__locals83.IZRuKygbaxW.Source] = new Chain(sHBH0aJuTPN, 1);
			}
		}
		K4SH0SrOcTh();
		trace?.Invoke($"pandora-torrent round={sHBH0aJuTPN} targets={itpH0YkFlGL.Count}");
	}

	internal IEnumerable<ContinuationEffectNotice> TvYH0MAqKgC(uint P_0)
	{
		CallbackScope48_0 CS_0024_003C_003E8__locals2 = new CallbackScope48_0();
		CS_0024_003C_003E8__locals2.voQuK0YcNHR = P_0;
		return ztxH0nHwaS2.Where((ContinuationEffectNotice n) => n.Round == CS_0024_003C_003E8__locals2.voQuK0YcNHR);
	}

	private bool K4SH0SrOcTh()
	{
		CallbackScope49_0 CS_0024_003C_003E8__locals12 = new CallbackScope49_0();
		CS_0024_003C_003E8__locals12.BGMuKuSvNjV = this;
		CS_0024_003C_003E8__locals12.qqguKKLoBJP = Math.Max(sHBH0aJuTPN, aEjH035rgLj);
		Pet[] array = itpH0YkFlGL.Where((KeyValuePair<Pet, Effect> p) => !CS_0024_003C_003E8__locals12.BGMuKuSvNjV.nXnH0yRA9pX(p.Value.Target) || CS_0024_003C_003E8__locals12.BGMuKuSvNjV.Version(p.Value.Target) != p.Value.Version || (p.Value.zCIuuYGCVvN() && CS_0024_003C_003E8__locals12.qqguKKLoBJP > p.Value.Until)).Select(delegate(KeyValuePair<Pet, Effect> p)
		{
			KeyValuePair<Pet, Effect> keyValuePair = p;
			return keyValuePair.Key;
		}).ToArray();
		foreach (Pet key in array)
		{
			itpH0YkFlGL.Remove(key);
		}
		bool flag = false;
		foreach (SpiritState item in DWpH0r3kjMK.MySpirits.Concat(DWpH0r3kjMK.RivalSpirits))
		{
			CallbackScope49_1 CS_0024_003C_003E8__locals14 = new CallbackScope49_1();
			uint p_ = (DWpH0r3kjMK.MySpirits.Contains(item) ? DWpH0r3kjMK.MyUin : DWpH0r3kjMK.RivalUin);
			CS_0024_003C_003E8__locals14.lsIuKoyhJTh = new Pet(p_, (byte)item.Index);
			CS_0024_003C_003E8__locals14.j4MuKMfyFRs = new Dictionary<string, TalentDisplayMark>(StringComparer.Ordinal);
			foreach (KeyValuePair<Pet, Effect> item2 in itpH0YkFlGL.Where((KeyValuePair<Pet, Effect> p) => p.Value.Target == CS_0024_003C_003E8__locals14.lsIuKoyhJTh))
			{
				string key2 = "pandora-torrent/healing/" + item2.Key.G32uEWlGjjP() + "/" + item2.Key.YaQuEBFCTC8();
				if (item2.Value.zCIuuYGCVvN())
				{
					CS_0024_003C_003E8__locals14.j4MuKMfyFRs[key2] = new TalentDisplayMark("pandora_healing_flat_settled", "湮沦暗涌：本回合定额减疗已结算", "1", HoverOnly: false, "回复-60点·1回合");
					continue;
				}
				uint value = ((item2.Value.Until <= sHBH0aJuTPN) ? 1u : (item2.Value.Until - sHBH0aJuTPN));
				string value2 = ((item2.Value.Until > CS_0024_003C_003E8__locals12.qqguKKLoBJP) ? $"剩余{value}回合" : "本回合施放方行动后解除");
				string tip = $"定额减疗：每次回复精力降低60点（最低1点）\n{value2}\n施放方或目标换下后失效\n来源：湮沦暗涌·{((item2.Key.G32uEWlGjjP() == DWpH0r3kjMK.MyUin) ? "我方" : "对方")}第{item2.Key.YaQuEBFCTC8()}位（按首段动作推断）";
				CS_0024_003C_003E8__locals14.j4MuKMfyFRs[key2] = new TalentDisplayMark("pandora_healing_flat", tip, value.ToString(), HoverOnly: false, $"回复-60点·{value}回合")
				{
					FlatHealingReduction = true,
					HealingSourceUin = item2.Key.G32uEWlGjjP(),
					HealingSourceIndex = item2.Key.YaQuEBFCTC8(),
					HealingExpiresAfterSourceAction = item2.Value.Until
				};
			}
			string[] array2 = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("pandora-torrent/healing/", StringComparison.Ordinal) && !CS_0024_003C_003E8__locals14.j4MuKMfyFRs.ContainsKey(k)).ToArray();
			foreach (string key3 in array2)
			{
				flag |= item.TalentDisplayMarks.Remove(key3);
			}
			foreach (KeyValuePair<string, TalentDisplayMark> item3 in CS_0024_003C_003E8__locals14.j4MuKMfyFRs)
			{
				if (!item.TalentDisplayMarks.TryGetValue(item3.Key, out var value3) || value3 != item3.Value)
				{
					item.TalentDisplayMarks[item3.Key] = item3.Value;
					flag = true;
				}
			}
		}
		return flag;
	}

	[CompilerGenerated]
	private bool RNTH0x4ephx(KeyValuePair<Pet, uint> P_0)
	{
		return P_0.Value < sHBH0aJuTPN;
	}

	[CompilerGenerated]
	private bool xDRH0cFWXXN(KeyValuePair<(uint, byte, byte), uint> P_0)
	{
		return P_0.Value < sHBH0aJuTPN;
	}

	static PandoraTorrentMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
