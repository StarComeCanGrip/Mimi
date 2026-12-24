using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class SoulChainMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint z8vuIyPaG6S = P_0;

		[CompilerGenerated]
		private byte p1LuIgaT6GU = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint dxSulT4jlbw()
		{
			return z8vuIyPaG6S;
		}

		[SpecialName]
		[CompilerGenerated]
		public void HirulAdns9x(uint P_0)
		{
			z8vuIyPaG6S = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte ogkulfULCCO()
		{
			return p1LuIgaT6GU;
		}

		[SpecialName]
		[CompilerGenerated]
		public void D4GulzxpNpb(byte P_0)
		{
			p1LuIgaT6GU = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (pupulplZ4YL(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool pupulplZ4YL(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(dxSulT4jlbw().ToString());
			P_0.Append(", Index = ");
			P_0.Append(ogkulfULCCO().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(z8vuIyPaG6S) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(p1LuIgaT6GU);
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
			if (EqualityComparer<uint>.Default.Equals(z8vuIyPaG6S, P_0.z8vuIyPaG6S))
			{
				return EqualityComparer<byte>.Default.Equals(p1LuIgaT6GU, P_0.p1LuIgaT6GU);
			}
			return false;
		}

		[CompilerGenerated]
		public void Ll1ulsv1GnY(out uint P_0, out byte P_1)
		{
			P_0 = dxSulT4jlbw();
			P_1 = ogkulfULCCO();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private enum ChainStateKind
	{

	}

	private enum ChainEventKind
	{

	}

	private sealed class ChainCounterObservation
	{
		public int HcRuIuYnpiy;

		public int wOEuIK1UGRG;

		public byte[]? KtXuIPXLoWp;

		static ChainCounterObservation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ChainCandidateState
	{
		public readonly HashSet<Pet> SgwuI6GWAFs;

		public ChainStateKind tM9uIoAJ7KF;

		public ChainStateKind B7wuIMXvXPg;

		public ChainStateKind nBHuISkPyOi;

		public bool KjauIxKuxOj;

		public bool SNFuIcKqSk5;

		public bool oP4uIrNCIqO;

		public int? VxhuI5w6Wy1;

		public uint kCsuILhvPSH;

		public uint DZauI8DSEKB;

		public readonly HashSet<int> GDFuIOQpdSD;

		public ChainCandidateState()
		{
			SgwuI6GWAFs = new HashSet<Pet>();
			GDFuIOQpdSD = new HashSet<int>();
		}

		static ChainCandidateState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class TargetEffect : IEquatable<TargetEffect>
	{

		[CompilerGenerated]
		private Type tFnuIeHZedw
		{
			[CompilerGenerated]
			get
			{
				return typeof(TargetEffect);
			}
		}

		public Pet Source { get; init; }

		public Pet Target { get; init; }

		[CompilerGenerated]
		private uint PyquIBjI612;

		[CompilerGenerated]
		private bool vZkuIj093lc;

		public TargetEffect(Pet P_0, Pet P_1, uint P_2, bool P_3)
		{
			this.Source = P_0;
			this.Target = P_1;
			PyquIBjI612 = P_2;
			vZkuIj093lc = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint WequIajlO3i()
		{
			return PyquIBjI612;
		}

		[SpecialName]
		[CompilerGenerated]
		public void i25uI3WZpLG(uint P_0)
		{
			PyquIBjI612 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool Wq3uIl3N44G()
		{
			return vZkuIj093lc;
		}

		[SpecialName]
		[CompilerGenerated]
		public void AjCuIIhK1Fx(bool P_0)
		{
			vZkuIj093lc = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("TargetEffect");
			stringBuilder.Append(" { ");
			if (xpJuIJjnt4l(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool xpJuIJjnt4l(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", End = ");
			P_0.Append(WequIajlO3i().ToString());
			P_0.Append(", Invert = ");
			P_0.Append(Wq3uIl3N44G().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(TargetEffect? P_0, TargetEffect? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(TargetEffect? P_0, TargetEffect? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(tFnuIeHZedw) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Source)) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(PyquIBjI612)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vZkuIj093lc);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as TargetEffect);
		}

		[CompilerGenerated]
		public bool Equals(TargetEffect? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && tFnuIeHZedw == P_0.tFnuIeHZedw && EqualityComparer<Pet>.Default.Equals(this.Source, P_0.Source) && EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target) && EqualityComparer<uint>.Default.Equals(PyquIBjI612, P_0.PyquIBjI612))
				{
					return EqualityComparer<bool>.Default.Equals(vZkuIj093lc, P_0.vZkuIj093lc);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public TargetEffect rtCuIdJW19C()
		{
			return new TargetEffect(this);
		}

		[CompilerGenerated]
		private TargetEffect(TargetEffect P_0)
		{
			this.Source = P_0.Source;
			this.Target = P_0.Target;
			PyquIBjI612 = P_0.PyquIBjI612;
			vZkuIj093lc = P_0.vZkuIj093lc;
		}

		[CompilerGenerated]
		public void UDRuIYrP0wK(out Pet P_0, out Pet P_1, out uint P_2, out bool P_3)
		{
			P_0 = Source;
			P_1 = Target;
			P_2 = WequIajlO3i();
			P_3 = Wq3uIl3N44G();
		}

		static TargetEffect()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope36_0
	{
		public Pet RV2uW7KR0CW;

		static CallbackScope36_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope47_0
	{
		public Pet MYTuW3N9aA1;

		static CallbackScope47_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope52_0
	{
		public Pet W3suWWHdwkB;

		static CallbackScope52_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope53_0
	{
		public SoulChainMechanics vC5uWU4uH4K;

		public Pet PjBuWm1TXmN;

		public Pet[] xLBuWtkwtRT;

		internal int LGLuWB1iEO6(Pet p)
		{
			return vC5uWU4uH4K.k1eHLamESyJ[p].KtXuIPXLoWp?.Sum((byte n) => n) ?? 0;
		}

		internal int Os1uWjA6uUA(Pet p)
		{
			return vC5uWU4uH4K.k1eHLamESyJ[p].KtXuIPXLoWp?.Sum((byte n) => n) ?? 1020;
		}

		static CallbackScope53_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope53_1
	{
		public Pet H6puWCY51VW;

		public CallbackScope53_0 Gd3uWhYJ4l2;

		static CallbackScope53_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope54_0
	{
		public SoulChainMechanics SjiuWQEyBvo;

		public SpiritState APFuWNhuPRp;

		static CallbackScope54_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_0
	{
		public AttackResInfo DoJuW9DrOdU;

		public SoulChainMechanics wZiuWkhPm3I;

		static CallbackScope55_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_1
	{
		public Pet PA5uWsIFD7D;

		static CallbackScope55_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_2
	{
		public Pet SrGuWflLvyJ;

		public CallbackScope55_0 f9fuWzaFOu5;

		static CallbackScope55_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope57_0
	{
		public SoulChainMechanics UituqyVXPFc;

		public Pet iC9uqgPHix6;

		static CallbackScope57_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope58_0
	{
		public Pet CLCuq0NRXtp;

		static CallbackScope58_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope59_0
	{
		public Pet fRhuqKfsgsY;

		static CallbackScope59_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope60_0
	{
		public Pet i8puqGAPUBm;

		static CallbackScope60_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope68_0
	{
		public SoulChainMechanics KyKuqShqYvA;

		public uint cSDuqxpwYqG;

		internal string whDuqo2mZU6()
		{
			return string.Join('|', KyKuqShqYvA.uYvHL7b6r7p.MySpirits.Concat(KyKuqShqYvA.uYvHL7b6r7p.RivalSpirits).SelectMany((SpiritState s) => s.TalentDisplayMarks.Where((KeyValuePair<string, TalentDisplayMark> m) => m.Key.StartsWith("soul-chain/", StringComparison.Ordinal))).Select(delegate(KeyValuePair<string, TalentDisplayMark> m)
			{
				KeyValuePair<string, TalentDisplayMark> keyValuePair = m;
				return keyValuePair.Value.ToString();
			}));
		}

		static CallbackScope68_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel uYvHL7b6r7p;

	public const uint Species = 3355u;

	public const uint Codex = 3790u;

	public const uint Prison = 3791u;

	public const uint Curse = 3792u;

	public const uint Drain = 3793u;

	public const ushort Talent = 117;

	public const string Prefix = "soul-chain/";

	public const string GhostIcon = "soul_ghost";

	public const string InvertIcon = "healing_invert";

	private readonly Dictionary<Pet, ChainCandidateState> m2vHLn1dXOk;

	private readonly Dictionary<Pet, ChainCounterObservation> k1eHLamESyJ;

	private readonly Dictionary<Pet, uint> mH4HL3VrY5Y;

	private readonly Dictionary<uint, byte> G7iHLV6XKK7;

	private readonly Dictionary<string, TargetEffect> w1THLl0vFUI;

	private readonly Dictionary<(Pet, Pet), (int, bool)> XmKHLIWwrFM;

	private readonly HashSet<string> Lv1HLWgIRlH;

	private readonly HashSet<string> xKXHLqDWvlm;

	private readonly HashSet<string> N50HLv91H2f;

	private readonly HashSet<uint> wMxHLB7Hgoa;

	private readonly HashSet<(Pet, uint)> kx5HLjWf8eQ;

	private CombatCatalog? DoZHLZrnlLh;

	private uint W0jHLUF2iEv;

	private uint vMIHLmyscuF;

	private bool oUCHLt5f4yV;

	private bool WIPHLw7quFH;

	public SoulChainMechanics(CombatModel model)
	{
		uYvHL7b6r7p = model;
		m2vHLn1dXOk = new Dictionary<Pet, ChainCandidateState>();
		k1eHLamESyJ = new Dictionary<Pet, ChainCounterObservation>();
		mH4HL3VrY5Y = new Dictionary<Pet, uint>();
		G7iHLV6XKK7 = new Dictionary<uint, byte>();
		w1THLl0vFUI = new Dictionary<string, TargetEffect>(StringComparer.Ordinal);
		XmKHLIWwrFM = new Dictionary<(Pet, Pet), (int, bool)>();
		Lv1HLWgIRlH = new HashSet<string>(StringComparer.Ordinal);
		xKXHLqDWvlm = new HashSet<string>(StringComparer.Ordinal);
		N50HLv91H2f = new HashSet<string>(StringComparer.Ordinal);
		wMxHLB7Hgoa = new HashSet<uint>();
		kx5HLjWf8eQ = new HashSet<(Pet, uint)>();
	}

	private bool JNmHLbUaTOM(uint P_0)
	{
		if (P_0 == 0)
		{
			return false;
		}
		if (P_0 != uYvHL7b6r7p.MyUin)
		{
			return P_0 == uYvHL7b6r7p.RivalUin;
		}
		return true;
	}

	private uint ikeHLyreSZV(uint P_0)
	{
		if (P_0 != uYvHL7b6r7p.MyUin)
		{
			if (P_0 != uYvHL7b6r7p.RivalUin)
			{
				return 0u;
			}
			return uYvHL7b6r7p.MyUin;
		}
		return uYvHL7b6r7p.RivalUin;
	}

	private IEnumerable<SpiritState> r8rHLgdgcPQ(uint P_0)
	{
		if (P_0 != uYvHL7b6r7p.MyUin)
		{
			if (P_0 != uYvHL7b6r7p.RivalUin)
			{
				return Array.Empty<SpiritState>();
			}
			return uYvHL7b6r7p.RivalSpirits;
		}
		return uYvHL7b6r7p.MySpirits;
	}

	private SpiritState? eIyHLHmfTux(Pet P_0)
	{
		CallbackScope36_0 CS_0024_003C_003E8__locals3 = new CallbackScope36_0();
		CS_0024_003C_003E8__locals3.RV2uW7KR0CW = P_0;
		return r8rHLgdgcPQ(CS_0024_003C_003E8__locals3.RV2uW7KR0CW.dxSulT4jlbw()).FirstOrDefault((SpiritState s) => s.Index == CS_0024_003C_003E8__locals3.RV2uW7KR0CW.ogkulfULCCO());
	}

	private Pet bFXHL03Z8aS(Pet P_0)
	{
		return new Pet(ikeHLyreSZV(P_0.dxSulT4jlbw()), G7iHLV6XKK7.GetValueOrDefault(ikeHLyreSZV(P_0.dxSulT4jlbw())));
	}

	private bool xS2HLEtcvQO(Pet P_0)
	{
		if (mH4HL3VrY5Y.TryGetValue(P_0, out var value) && value >= W0jHLUF2iEv)
		{
			return G7iHLV6XKK7.GetValueOrDefault(P_0.dxSulT4jlbw()) != P_0.ogkulfULCCO();
		}
		return false;
	}

	private bool XvPHLu8Tx5R(uint P_0)
	{
		CombatSkill combatSkill = DoZHLZrnlLh?.Skill(P_0);
		if (combatSkill != null && combatSkill.PowerValue > 0 && (uint)(combatSkill.DamageType - 1) <= 1u)
		{
			return true;
		}
		return false;
	}

	private bool NtfHLKYVFJA(uint P_0)
	{
		CombatSkill combatSkill = DoZHLZrnlLh?.Skill(P_0);
		if (combatSkill != null)
		{
			return combatSkill.DamageType == 3;
		}
		return false;
	}

	private static bool xd4HLPYVUaX(AttackAffect P_0)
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

	private static bool smZHLGvIsum(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any((AttackAffect f) => xd4HLPYVUaX(f) || f.HasAllHp || f.BuffVars.Count > 0 || f.ImmunityVars.Count > 0 || f.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0));
		}
		return true;
	}

	private ChainStateKind aNZHL6ykKvN(Pet P_0)
	{
		SpiritState spiritState = eIyHLHmfTux(P_0);
		if (spiritState != null)
		{
			if (spiritState.TalentId != 0)
			{
				if (!BloodRules.HasAwakenedTalent(spiritState, 117))
				{
					return (ChainStateKind)0;
				}
				return (ChainStateKind)1;
			}
			if (P_0.dxSulT4jlbw() != uYvHL7b6r7p.RivalUin || spiritState.Id != 3355)
			{
				return (ChainStateKind)0;
			}
			return (ChainStateKind)2;
		}
		return (ChainStateKind)0;
	}

	private ChainCandidateState? xNrHLotCJZo(Pet P_0)
	{
		if (m2vHLn1dXOk.TryGetValue(P_0, out var value))
		{
			return value;
		}
		SpiritState spiritState = eIyHLHmfTux(P_0);
		if ((spiritState == null || spiritState.Id != 3355) && eIyHLHmfTux(P_0)?.TalentId != 117)
		{
			return null;
		}
		value = new ChainCandidateState
		{
			tM9uIoAJ7KF = ((!WIPHLw7quFH) ? ((ChainStateKind)2) : ((ChainStateKind)0)),
			B7wuIMXvXPg = ((!WIPHLw7quFH) ? ((ChainStateKind)2) : ((ChainStateKind)0)),
			nBHuISkPyOi = ((!WIPHLw7quFH) ? ((ChainStateKind)2) : ((ChainStateKind)0))
		};
		m2vHLn1dXOk[P_0] = value;
		return value;
	}

	public void Reset()
	{
		qlrHLigvs1I();
		m2vHLn1dXOk.Clear();
		k1eHLamESyJ.Clear();
		mH4HL3VrY5Y.Clear();
		G7iHLV6XKK7.Clear();
		w1THLl0vFUI.Clear();
		XmKHLIWwrFM.Clear();
		Lv1HLWgIRlH.Clear();
		xKXHLqDWvlm.Clear();
		N50HLv91H2f.Clear();
		wMxHLB7Hgoa.Clear();
		kx5HLjWf8eQ.Clear();
		W0jHLUF2iEv = (vMIHLmyscuF = 0u);
		oUCHLt5f4yV = (WIPHLw7quFH = false);
		DoZHLZrnlLh = null;
	}

	public void Begin()
	{
		oUCHLt5f4yV = true;
		WIPHLw7quFH = uYvHL7b6r7p.StartedAt != default(DateTime) && uYvHL7b6r7p.Round == 0;
		G7iHLV6XKK7[uYvHL7b6r7p.MyUin] = (byte)uYvHL7b6r7p.MyActiveIndex;
		G7iHLV6XKK7[uYvHL7b6r7p.RivalUin] = (byte)uYvHL7b6r7p.RivalActiveIndex;
		uint[] array = new uint[2] { uYvHL7b6r7p.MyUin, uYvHL7b6r7p.RivalUin };
		foreach (uint p_ in array)
		{
			foreach (SpiritState item in r8rHLgdgcPQ(p_))
			{
				Pet pet = new Pet(p_, (byte)item.Index);
				k1eHLamESyJ[pet] = new ChainCounterObservation
				{
					HcRuIuYnpiy = item.Hp,
					wOEuIK1UGRG = item.MaxHp,
					KtXuIPXLoWp = (item.PpKnown ? ((byte[])item.Pps.Clone()) : null)
				};
				xNrHLotCJZo(pet);
			}
		}
		q2KHLFLvX3d();
	}

	private void FjqHLMeaw1L(uint P_0, byte P_1, bool P_2 = false)
	{
		CallbackScope47_0 CS_0024_003C_003E8__locals7 = new CallbackScope47_0();
		bool flag = !JNmHLbUaTOM(P_0);
		if (!flag)
		{
			flag = ((P_1 < 1 || P_1 > 6) ? true : false);
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = eIyHLHmfTux(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = G7iHLV6XKK7.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		CS_0024_003C_003E8__locals7.MYTuW3N9aA1 = new Pet(P_0, valueOrDefault);
		mH4HL3VrY5Y[CS_0024_003C_003E8__locals7.MYTuW3N9aA1] = Math.Max(W0jHLUF2iEv, uYvHL7b6r7p.Round) + 1;
		if (P_2)
		{
			mH4HL3VrY5Y.Remove(new Pet(P_0, P_1));
		}
		G7iHLV6XKK7[P_0] = P_1;
		if (m2vHLn1dXOk.TryGetValue(CS_0024_003C_003E8__locals7.MYTuW3N9aA1, out var value))
		{
			wYYHLSDAINQ(value);
		}
		string[] array = w1THLl0vFUI.Where(delegate(KeyValuePair<string, TargetEffect> x)
		{
			KeyValuePair<string, TargetEffect> keyValuePair = x;
			if (!(keyValuePair.Value.Source == CS_0024_003C_003E8__locals7.MYTuW3N9aA1))
			{
				keyValuePair = x;
				return keyValuePair.Value.Target == CS_0024_003C_003E8__locals7.MYTuW3N9aA1;
			}
			return true;
		}).Select(delegate(KeyValuePair<string, TargetEffect> x)
		{
			KeyValuePair<string, TargetEffect> keyValuePair = x;
			return keyValuePair.Key;
		}).ToArray();
		foreach (string key in array)
		{
			w1THLl0vFUI.Remove(key);
		}
		(Pet, Pet)[] array2 = XmKHLIWwrFM.Keys.Where<(Pet, Pet)>(((Pet Source, Pet Target) k) => k.Source == CS_0024_003C_003E8__locals7.MYTuW3N9aA1 || k.Target == CS_0024_003C_003E8__locals7.MYTuW3N9aA1).ToArray();
		foreach ((Pet, Pet) key2 in array2)
		{
			XmKHLIWwrFM.Remove(key2);
		}
		ChainCandidateState chainCandidateState = xNrHLotCJZo(new Pet(P_0, P_1));
		if (chainCandidateState != null)
		{
			chainCandidateState.B7wuIMXvXPg = (ChainStateKind)0;
		}
	}

	private static void wYYHLSDAINQ(ChainCandidateState P_0)
	{
		P_0.B7wuIMXvXPg = (ChainStateKind)0;
		P_0.nBHuISkPyOi = (ChainStateKind)0;
		P_0.GDFuIOQpdSD.Clear();
		P_0.oP4uIrNCIqO = false;
		P_0.kCsuILhvPSH = (P_0.DZauI8DSEKB = 0u);
	}

	public void OnReplace(ReplaceSpirit c)
	{
		if (!oUCHLt5f4yV)
		{
			Begin();
		}
		FjqHLMeaw1L(c.Id, c.NewIndex, P_2: true);
		q2KHLFLvX3d();
	}

	public bool BeginDecision(uint round)
	{
		vMIHLmyscuF = Math.Max(vMIHLmyscuF, round);
		return q2KHLFLvX3d();
	}

	private ChainEventKind LVTHLx3daad(ChainCandidateState P_0)
	{
		if (P_0.SgwuI6GWAFs.Count != 0)
		{
			if (P_0.KjauIxKuxOj && P_0.SgwuI6GWAFs.Count == 1 && !P_0.SNFuIcKqSk5)
			{
				Pet key = P_0.SgwuI6GWAFs.Single();
				if (k1eHLamESyJ.TryGetValue(key, out var value))
				{
					if (G7iHLV6XKK7.GetValueOrDefault(key.dxSulT4jlbw()) == key.ogkulfULCCO())
					{
						if (value.HcRuIuYnpiy > 0)
						{
							return (ChainEventKind)1;
						}
						return (ChainEventKind)4;
					}
					if (value.HcRuIuYnpiy <= 0)
					{
						return (ChainEventKind)3;
					}
					return (ChainEventKind)2;
				}
				return (ChainEventKind)4;
			}
			return (ChainEventKind)4;
		}
		if (P_0.tM9uIoAJ7KF == (ChainStateKind)0)
		{
			return (ChainEventKind)0;
		}
		return (ChainEventKind)4;
	}

	private bool X17HLcqhIYD(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope52_0 CS_0024_003C_003E8__locals5 = new CallbackScope52_0();
		CS_0024_003C_003E8__locals5.W3suWWHdwkB = P_0;
		if (P_1.SkillType == 1)
		{
			SpiritState spiritState = eIyHLHmfTux(CS_0024_003C_003E8__locals5.W3suWWHdwkB);
			if (spiritState != null)
			{
				byte[] array = k1eHLamESyJ.GetValueOrDefault(CS_0024_003C_003E8__locals5.W3suWWHdwkB)?.KtXuIPXLoWp;
				if (array != null)
				{
					int num = Array.IndexOf(spiritState.SkillIds, (ushort)P_1.SkillId);
					byte[] array2 = P_1.AttackAffects.LastOrDefault((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals5.W3suWWHdwkB.dxSulT4jlbw() && f.Index == CS_0024_003C_003E8__locals5.W3suWWHdwkB.ogkulfULCCO() && f.IsPp)?.PpVar;
					if (num >= 0 && array2 != null && array2.Length >= 4)
					{
						return array2[num] < array[num];
					}
					return false;
				}
			}
		}
		return false;
	}

	private IEnumerable<Pet> ntQHLrO2K1H(Pet P_0)
	{
		CallbackScope53_0 CS_0024_003C_003E8__locals18 = new CallbackScope53_0();
		CS_0024_003C_003E8__locals18.vC5uWU4uH4K = this;
		CS_0024_003C_003E8__locals18.PjBuWm1TXmN = P_0;
		CS_0024_003C_003E8__locals18.xLBuWtkwtRT = (from s in r8rHLgdgcPQ(ikeHLyreSZV(CS_0024_003C_003E8__locals18.PjBuWm1TXmN.dxSulT4jlbw())).Where(delegate(SpiritState s)
			{
				if (s.Index != CS_0024_003C_003E8__locals18.vC5uWU4uH4K.G7iHLV6XKK7.GetValueOrDefault(CS_0024_003C_003E8__locals18.vC5uWU4uH4K.ikeHLyreSZV(CS_0024_003C_003E8__locals18.PjBuWm1TXmN.dxSulT4jlbw())) && s.Id != 0)
				{
					ChainCounterObservation valueOrDefault = CS_0024_003C_003E8__locals18.vC5uWU4uH4K.k1eHLamESyJ.GetValueOrDefault(new Pet(CS_0024_003C_003E8__locals18.vC5uWU4uH4K.ikeHLyreSZV(CS_0024_003C_003E8__locals18.PjBuWm1TXmN.dxSulT4jlbw()), (byte)s.Index));
					if (valueOrDefault == null)
					{
						return false;
					}
					return valueOrDefault.HcRuIuYnpiy == 0;
				}
				return false;
			})
			select new Pet(CS_0024_003C_003E8__locals18.vC5uWU4uH4K.ikeHLyreSZV(CS_0024_003C_003E8__locals18.PjBuWm1TXmN.dxSulT4jlbw()), (byte)s.Index)).ToArray();
		return CS_0024_003C_003E8__locals18.xLBuWtkwtRT.Where(delegate(Pet p)
		{
			CallbackScope53_1 CS_0024_003C_003E8__locals26 = new CallbackScope53_1();
			CS_0024_003C_003E8__locals26.Gd3uWhYJ4l2 = CS_0024_003C_003E8__locals18;
			CS_0024_003C_003E8__locals26.H6puWCY51VW = p;
			return !CS_0024_003C_003E8__locals18.xLBuWtkwtRT.Any((Pet q) => q != CS_0024_003C_003E8__locals26.H6puWCY51VW && (CS_0024_003C_003E8__locals26.Gd3uWhYJ4l2.Os1uWjA6uUA(q) < CS_0024_003C_003E8__locals26.Gd3uWhYJ4l2.LGLuWB1iEO6(CS_0024_003C_003E8__locals26.H6puWCY51VW) || (CS_0024_003C_003E8__locals26.Gd3uWhYJ4l2.Os1uWjA6uUA(q) == CS_0024_003C_003E8__locals26.Gd3uWhYJ4l2.LGLuWB1iEO6(CS_0024_003C_003E8__locals26.H6puWCY51VW) && q.ogkulfULCCO() < CS_0024_003C_003E8__locals26.H6puWCY51VW.ogkulfULCCO())));
		});
	}

	private int? pNvHL5T8tKo(Pet P_0)
	{
		CallbackScope54_0 CS_0024_003C_003E8__locals8 = new CallbackScope54_0();
		CS_0024_003C_003E8__locals8.SjiuWQEyBvo = this;
		CS_0024_003C_003E8__locals8.APFuWNhuPRp = eIyHLHmfTux(P_0);
		if (CS_0024_003C_003E8__locals8.APFuWNhuPRp != null && !CS_0024_003C_003E8__locals8.APFuWNhuPRp.SkillIds.Any((ushort id) => id == 0) && !CS_0024_003C_003E8__locals8.APFuWNhuPRp.SkillIds.Any((ushort id) => CS_0024_003C_003E8__locals8.SjiuWQEyBvo.DoZHLZrnlLh?.Skill(id) == null))
		{
			return (from i in Enumerable.Range(0, 4)
				orderby CS_0024_003C_003E8__locals8.SjiuWQEyBvo.DoZHLZrnlLh.Skill(CS_0024_003C_003E8__locals8.APFuWNhuPRp.SkillIds[i]).Speed descending, i
				select i).First();
		}
		return null;
	}

	private void NnCHLLgUL05(Pet P_0, ChainCandidateState P_1, AttackResInfo P_2, bool P_3)
	{
		CallbackScope55_0 CS_0024_003C_003E8__locals16 = new CallbackScope55_0();
		CS_0024_003C_003E8__locals16.DoJuW9DrOdU = P_2;
		CS_0024_003C_003E8__locals16.wZiuWkhPm3I = this;
		ChainStateKind chainStateKind = aNZHL6ykKvN(P_0);
		if (chainStateKind == (ChainStateKind)0 || CS_0024_003C_003E8__locals16.DoJuW9DrOdU.SkillId != 3790 || CS_0024_003C_003E8__locals16.DoJuW9DrOdU.IsMiss)
		{
			return;
		}
		if (P_3 && (P_1.tM9uIoAJ7KF == (ChainStateKind)0 || (P_1.tM9uIoAJ7KF == (ChainStateKind)2 && P_1.SgwuI6GWAFs.Count == 0)))
		{
			bool flag = P_1.tM9uIoAJ7KF == (ChainStateKind)0;
			foreach (Pet item in ntQHLrO2K1H(P_0))
			{
				P_1.SgwuI6GWAFs.Add(item);
			}
			if (P_1.SgwuI6GWAFs.Count > 0)
			{
				P_1.tM9uIoAJ7KF = ((flag && chainStateKind == (ChainStateKind)1 && P_1.SgwuI6GWAFs.Count == 1) ? ((ChainStateKind)1) : ((ChainStateKind)2));
				P_1.KjauIxKuxOj = P_1.tM9uIoAJ7KF == (ChainStateKind)1;
				P_1.SNFuIcKqSk5 = true;
				if (P_1.SgwuI6GWAFs.Count == 1)
				{
					P_1.VxhuI5w6Wy1 = pNvHL5T8tKo(P_1.SgwuI6GWAFs.Single());
				}
			}
		}
		if (P_1.SgwuI6GWAFs.Count == 0)
		{
			return;
		}
		Pet[] array = P_1.SgwuI6GWAFs.Where(delegate(Pet p)
		{
			CallbackScope55_1 CS_0024_003C_003E8__locals28 = new CallbackScope55_1();
			CS_0024_003C_003E8__locals28.PA5uWsIFD7D = p;
			return CS_0024_003C_003E8__locals16.DoJuW9DrOdU.AttackAffects.Any(delegate(AttackAffect f)
			{
				if (f.Id == CS_0024_003C_003E8__locals28.PA5uWsIFD7D.dxSulT4jlbw())
				{
					if (f.Index == CS_0024_003C_003E8__locals28.PA5uWsIFD7D.ogkulfULCCO() && xd4HLPYVUaX(f) && f.HpVar.HpLeft > 0)
					{
						return true;
					}
					if (f.HasAllHp && f.AllSpiritsHp.Count >= CS_0024_003C_003E8__locals28.PA5uWsIFD7D.ogkulfULCCO())
					{
						return f.AllSpiritsHp[CS_0024_003C_003E8__locals28.PA5uWsIFD7D.ogkulfULCCO() - 1] > 0;
					}
					return false;
				}
				return false;
			});
		}).ToArray();
		if (!P_1.SNFuIcKqSk5 || array.Length != 1)
		{
			return;
		}
		CallbackScope55_2 CS_0024_003C_003E8__locals24 = new CallbackScope55_2();
		CS_0024_003C_003E8__locals24.f9fuWzaFOu5 = CS_0024_003C_003E8__locals16;
		CS_0024_003C_003E8__locals24.SrGuWflLvyJ = array[0];
		bool flag2 = CS_0024_003C_003E8__locals24.f9fuWzaFOu5.DoJuW9DrOdU.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals24.SrGuWflLvyJ.dxSulT4jlbw() && f.Index == CS_0024_003C_003E8__locals24.SrGuWflLvyJ.ogkulfULCCO()).Sum((AttackAffect f) => f.ProVars.Pa) <= -1 && CS_0024_003C_003E8__locals24.f9fuWzaFOu5.DoJuW9DrOdU.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals24.SrGuWflLvyJ.dxSulT4jlbw() && f.Index == CS_0024_003C_003E8__locals24.SrGuWflLvyJ.ogkulfULCCO()).Sum((AttackAffect f) => f.ProVars.Ma) <= -1;
		bool flag3 = CS_0024_003C_003E8__locals24.f9fuWzaFOu5.DoJuW9DrOdU.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals24.SrGuWflLvyJ.dxSulT4jlbw() && f.Index == CS_0024_003C_003E8__locals24.SrGuWflLvyJ.ogkulfULCCO() && f.IsPp && (CS_0024_003C_003E8__locals24.f9fuWzaFOu5.wZiuWkhPm3I.k1eHLamESyJ.GetValueOrDefault(CS_0024_003C_003E8__locals24.SrGuWflLvyJ)?.KtXuIPXLoWp != null || f.PpVar.Any((byte n) => n > 0)));
		if (chainStateKind == (ChainStateKind)1 || (flag2 && flag3))
		{
			P_1.SgwuI6GWAFs.Clear();
			P_1.SgwuI6GWAFs.Add(CS_0024_003C_003E8__locals24.SrGuWflLvyJ);
			P_1.tM9uIoAJ7KF = (ChainStateKind)1;
			P_1.KjauIxKuxOj = true;
			P_1.VxhuI5w6Wy1 = pNvHL5T8tKo(CS_0024_003C_003E8__locals24.SrGuWflLvyJ);
		}
		P_1.SNFuIcKqSk5 = false;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		if (result.Round < W0jHLUF2iEv || result.Round < uYvHL7b6r7p.Round || (m2vHLn1dXOk.Count == 0 && !uYvHL7b6r7p.MySpirits.Concat(uYvHL7b6r7p.RivalSpirits).Any((SpiritState p) => p.Id == 3355 || p.TalentId == 117)))
		{
			return;
		}
		if (!oUCHLt5f4yV)
		{
			Begin();
		}
		DoZHLZrnlLh = cat ?? DoZHLZrnlLh;
		if (result.Round != W0jHLUF2iEv)
		{
			W0jHLUF2iEv = result.Round;
			Lv1HLWgIRlH.Clear();
			xKXHLqDWvlm.Clear();
			N50HLv91H2f.Clear();
			wMxHLB7Hgoa.Clear();
			kx5HLjWf8eQ.Clear();
			XmKHLIWwrFM.Clear();
		}
		foreach (FightBlock block in result.Blocks)
		{
			if (!(block.Value is BuffAffect p_))
			{
				if (!(block.Value is AttackResInfo attackResInfo) || !JNmHLbUaTOM(attackResInfo.OffenseId) || !Lv1HLWgIRlH.Add(JsonSerializer.Serialize(attackResInfo)))
				{
					continue;
				}
				Pet pet = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				bool flag = smZHLGvIsum(attackResInfo) || X17HLcqhIYD(pet, attackResInfo);
				byte skillType = attackResInfo.SkillType;
				bool flag2 = skillType >= 1 && skillType <= 4 && (attackResInfo.SkillType != 1 || flag);
				if (attackResInfo.SkillType == 2)
				{
					uint skillId = attackResInfo.SkillId;
					if (skillId >= 1 && skillId <= 6)
					{
						wMxHLB7Hgoa.Add(pet.dxSulT4jlbw());
						FjqHLMeaw1L(pet.dxSulT4jlbw(), (byte)attackResInfo.SkillId, P_2: true);
						SOSHLJvbqSw(attackResInfo);
						continue;
					}
				}
				if (xS2HLEtcvQO(pet))
				{
					continue;
				}
				if (flag2 && N50HLv91H2f.Add($"{pet}/{attackResInfo.SkillType}/{attackResInfo.SkillId}"))
				{
					if (attackResInfo.DefenseId == ikeHLyreSZV(pet.dxSulT4jlbw()) && !xS2HLEtcvQO(new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex)))
					{
						FjqHLMeaw1L(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
					}
					FjqHLMeaw1L(pet.dxSulT4jlbw(), pet.ogkulfULCCO());
				}
				bool first = !wMxHLB7Hgoa.Contains(ikeHLyreSZV(pet.dxSulT4jlbw()));
				bool flag3 = flag2 && wMxHLB7Hgoa.Add(pet.dxSulT4jlbw()) && attackResInfo.SkillType == 1;
				bool flag4 = flag;
				if (flag4)
				{
					skillType = attackResInfo.SkillType;
					bool flag5 = ((skillType == 1 || skillType == 5) ? true : false);
					flag4 = flag5;
				}
				bool flag6 = flag4 && kx5HLjWf8eQ.Add((pet, attackResInfo.SkillId));
				ChainCandidateState chainCandidateState = xNrHLotCJZo(pet);
				if (chainCandidateState != null && G7iHLV6XKK7.GetValueOrDefault(pet.dxSulT4jlbw()) == pet.ogkulfULCCO())
				{
					ChainCounterObservation valueOrDefault = k1eHLamESyJ.GetValueOrDefault(pet);
					if (valueOrDefault != null && valueOrDefault.HcRuIuYnpiy > 0)
					{
						int num = ((attackResInfo.SkillId == 3792 && chainCandidateState.DZauI8DSEKB == W0jHLUF2iEv && (!flag3 || attackResInfo.SkillType == 5 || !X17HLcqhIYD(pet, attackResInfo))) ? 1 : 0);
						if (((uint)num & (flag6 ? 1u : 0u)) != 0)
						{
							chainCandidateState.DZauI8DSEKB = 0u;
						}
						if (num != 0)
						{
							flag3 = false;
						}
						NnCHLLgUL05(pet, chainCandidateState, attackResInfo, flag3);
						if (flag3)
						{
							Use(pet, chainCandidateState, attackResInfo, first);
						}
						if (attackResInfo.SkillId == 3791 && attackResInfo.SkillType == 1 && flag && !attackResInfo.IsMiss && attackResInfo.DefenseId == ikeHLyreSZV(pet.dxSulT4jlbw()))
						{
							Pet pet2 = new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
							if (flag3 && pet2 == bFXHL03Z8aS(pet))
							{
								XmKHLIWwrFM.TryAdd((pet, pet2), default((int, bool)));
							}
							jMpHLDBhwLU(pet, pet2, attackResInfo);
						}
						if (flag3 && !attackResInfo.IsMiss && attackResInfo.SkillId == 3793 && LVTHLx3daad(chainCandidateState) == (ChainEventKind)2)
						{
							ixSHLOJkQGD(chainCandidateState, attackResInfo);
						}
					}
				}
				SOSHLJvbqSw(attackResInfo);
			}
			else
			{
				G0DHLdtSTda(p_);
			}
		}
		foreach (KeyValuePair<Pet, ChainCandidateState> item in m2vHLn1dXOk)
		{
			item.Deconstruct(out var key, out var value);
			Pet key2 = key;
			ChainCandidateState p_2 = value;
			ChainCounterObservation valueOrDefault2 = k1eHLamESyJ.GetValueOrDefault(key2);
			if (valueOrDefault2 != null && valueOrDefault2.HcRuIuYnpiy == 0)
			{
				wYYHLSDAINQ(p_2);
			}
		}
		q2KHLFLvX3d();
		trace?.Invoke($"soul-chain round={W0jHLUF2iEv} owners={m2vHLn1dXOk.Count}");
	}

	private void Use(Pet owner, ChainCandidateState s, AttackResInfo a, bool first)
	{
		CallbackScope57_0 CS_0024_003C_003E8__locals9 = new CallbackScope57_0();
		CS_0024_003C_003E8__locals9.UituqyVXPFc = this;
		CS_0024_003C_003E8__locals9.iC9uqgPHix6 = owner;
		ChainEventKind chainEventKind = LVTHLx3daad(s);
		if (XvPHLu8Tx5R(a.SkillId))
		{
			s.nBHuISkPyOi = (ChainStateKind)0;
			if (!a.IsMiss && s.GDFuIOQpdSD.Count > 0 && a.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals9.UituqyVXPFc.ikeHLyreSZV(CS_0024_003C_003E8__locals9.iC9uqgPHix6.dxSulT4jlbw()) && xd4HLPYVUaX(f) && f.HpVar.HpV < 0))
			{
				s.oP4uIrNCIqO = true;
			}
		}
		if (a.IsMiss)
		{
			return;
		}
		switch (a.SkillId)
		{
		case 3792u:
			if (chainEventKind == (ChainEventKind)2 && hNfHL8VFwHI(bFXHL03Z8aS(CS_0024_003C_003E8__locals9.iC9uqgPHix6), a) > 0)
			{
				s.DZauI8DSEKB = W0jHLUF2iEv + 1;
			}
			break;
		case 3790u:
			s.kCsuILhvPSH = W0jHLUF2iEv + 6;
			break;
		case 3791u:
		{
			if (chainEventKind != (ChainEventKind)1 || s.B7wuIMXvXPg != 0)
			{
				if (chainEventKind == (ChainEventKind)4 && s.B7wuIMXvXPg != (ChainStateKind)1)
				{
					s.B7wuIMXvXPg = (ChainStateKind)2;
				}
			}
			else
			{
				s.B7wuIMXvXPg = (ChainStateKind)1;
			}
			switch (chainEventKind)
			{
			case (ChainEventKind)3:
				s.nBHuISkPyOi = (ChainStateKind)1;
				break;
			case (ChainEventKind)4:
				s.nBHuISkPyOi = (ChainStateKind)2;
				break;
			}
			bool flag = first;
			if (flag)
			{
				flag = ((chainEventKind == (ChainEventKind)0 || (uint)(chainEventKind - 2) <= 1u) ? true : false);
			}
			if (flag)
			{
				w1THLl0vFUI[$"{CS_0024_003C_003E8__locals9.iC9uqgPHix6}/invert/{bFXHL03Z8aS(CS_0024_003C_003E8__locals9.iC9uqgPHix6)}"] = new TargetEffect(CS_0024_003C_003E8__locals9.iC9uqgPHix6, bFXHL03Z8aS(CS_0024_003C_003E8__locals9.iC9uqgPHix6), W0jHLUF2iEv + 1, P_3: true);
			}
			break;
		}
		}
	}

	private int hNfHL8VFwHI(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope58_0 CS_0024_003C_003E8__locals6 = new CallbackScope58_0();
		CS_0024_003C_003E8__locals6.CLCuq0NRXtp = P_0;
		int num = k1eHLamESyJ.GetValueOrDefault(CS_0024_003C_003E8__locals6.CLCuq0NRXtp)?.HcRuIuYnpiy ?? 0;
		int result = num;
		foreach (AttackAffect item in P_1.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals6.CLCuq0NRXtp.dxSulT4jlbw()))
		{
			if (item.Index == CS_0024_003C_003E8__locals6.CLCuq0NRXtp.ogkulfULCCO() && xd4HLPYVUaX(item))
			{
				result = item.HpVar.HpLeft;
			}
			if (item.HasAllHp && item.AllSpiritsHp.Count >= CS_0024_003C_003E8__locals6.CLCuq0NRXtp.ogkulfULCCO())
			{
				result = item.AllSpiritsHp[CS_0024_003C_003E8__locals6.CLCuq0NRXtp.ogkulfULCCO() - 1];
			}
		}
		return result;
	}

	private void ixSHLOJkQGD(ChainCandidateState P_0, AttackResInfo P_1)
	{
		CallbackScope59_0 CS_0024_003C_003E8__locals5 = new CallbackScope59_0();
		P_0.GDFuIOQpdSD.Clear();
		P_0.oP4uIrNCIqO = false;
		CS_0024_003C_003E8__locals5.fRhuqKfsgsY = P_0.SgwuI6GWAFs.Single();
		byte[] array = k1eHLamESyJ.GetValueOrDefault(CS_0024_003C_003E8__locals5.fRhuqKfsgsY)?.KtXuIPXLoWp;
		SpiritState spiritState = eIyHLHmfTux(CS_0024_003C_003E8__locals5.fRhuqKfsgsY);
		int[] array2;
		if (spiritState == null || spiritState.SkillIds.Any((ushort id) => id == 0))
		{
			array2 = new int[5] { 10, 20, 30, 40, 50 };
			foreach (int item in array2)
			{
				P_0.GDFuIOQpdSD.Add(item);
			}
			return;
		}
		object obj = P_1.AttackAffects.LastOrDefault((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals5.fRhuqKfsgsY.dxSulT4jlbw() && f.Index == CS_0024_003C_003E8__locals5.fRhuqKfsgsY.ogkulfULCCO() && f.IsPp)?.PpVar;
		byte[] array3 = (byte[])obj;
		if (array3 != null && array3.Length >= 4 && (array != null || array3.Any((byte n) => n > 0)))
		{
			P_0.GDFuIOQpdSD.Add(10 + 10 * array3.Count((byte n) => n == 0));
			return;
		}
		if (array != null && array.Length >= 4)
		{
			int num2 = array.Count((byte n) => n == 0);
			P_0.GDFuIOQpdSD.Add(10 + 10 * num2);
			if (num2 < 4)
			{
				P_0.GDFuIOQpdSD.Add(20 + 10 * num2);
			}
			return;
		}
		array2 = new int[5] { 10, 20, 30, 40, 50 };
		foreach (int item2 in array2)
		{
			P_0.GDFuIOQpdSD.Add(item2);
		}
	}

	private void jMpHLDBhwLU(Pet P_0, Pet P_1, AttackResInfo P_2)
	{
		CallbackScope60_0 CS_0024_003C_003E8__locals6 = new CallbackScope60_0();
		CS_0024_003C_003E8__locals6.i8puqGAPUBm = P_1;
		(Pet, Pet) key = (P_0, CS_0024_003C_003E8__locals6.i8puqGAPUBm);
		if (!XmKHLIWwrFM.TryGetValue(key, out var value) || value.Item2)
		{
			return;
		}
		foreach (AttackAffect item2 in P_2.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals6.i8puqGAPUBm.dxSulT4jlbw() && f.Index == CS_0024_003C_003E8__locals6.i8puqGAPUBm.ogkulfULCCO()))
		{
			value.Item2 |= item2.BuffVars.Any(delegate(BuffInfo b)
			{
				bool flag = b.BuffType == 1;
				if (flag)
				{
					byte id = b.Id;
					bool flag2 = ((id == 1 || id == 5 || id == 13) ? true : false);
					flag = flag2;
				}
				return flag;
			});
			foreach (ImmunityInfo item3 in item2.ImmunityVars.Where((ImmunityInfo i) => i.ImmunityType == 2))
			{
				ref int item = ref value.Item1;
				int num = item;
				item = num | (item3.TypeId switch
				{
					5 => 1, 
					13 => 2, 
					1 => 4, 
					_ => 0, 
				});
			}
		}
		XmKHLIWwrFM[key] = value;
		string key2 = $"{P_0}/reduction/{CS_0024_003C_003E8__locals6.i8puqGAPUBm}";
		TargetEffect value2;
		if (!value.Item2)
		{
			if (value.Item1 == 7)
			{
				w1THLl0vFUI[key2] = new TargetEffect(P_0, CS_0024_003C_003E8__locals6.i8puqGAPUBm, W0jHLUF2iEv + 3, P_3: false);
			}
		}
		else if (w1THLl0vFUI.TryGetValue(key2, out value2) && value2.WequIajlO3i() == W0jHLUF2iEv + 3)
		{
			w1THLl0vFUI.Remove(key2);
		}
	}

	private void SOSHLJvbqSw(AttackResInfo P_0)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			string text = JsonSerializer.Serialize(new
			{
				OffenseId = P_0.OffenseId,
				OffenseIndex = P_0.OffenseIndex,
				SkillId = P_0.SkillId,
				Affect = attackAffect
			});
			int valueOrDefault = dictionary.GetValueOrDefault(text);
			dictionary[text] = valueOrDefault + 1;
			if (!xKXHLqDWvlm.Add(text + "/" + valueOrDefault))
			{
				continue;
			}
			if (k1eHLamESyJ.TryGetValue(new Pet(attackAffect.Id, attackAffect.Index), out var value))
			{
				if (xd4HLPYVUaX(attackAffect))
				{
					value.HcRuIuYnpiy = attackAffect.HpVar.HpLeft;
				}
				if (attackAffect.IsPp && attackAffect.PpVar.Length >= 4 && (value.KtXuIPXLoWp != null || attackAffect.PpVar.Any((byte v) => v > 0)))
				{
					value.KtXuIPXLoWp = (byte[])attackAffect.PpVar.Clone();
				}
			}
			if (!attackAffect.HasAllHp)
			{
				continue;
			}
			for (int num = 0; num < Math.Min(6, attackAffect.AllSpiritsHp.Count); num++)
			{
				if (k1eHLamESyJ.TryGetValue(new Pet(attackAffect.Id, (byte)(num + 1)), out var value2))
				{
					value2.HcRuIuYnpiy = attackAffect.AllSpiritsHp[num];
				}
			}
		}
	}

	private void G0DHLdtSTda(BuffAffect P_0)
	{
		if (xKXHLqDWvlm.Add("buff/" + JsonSerializer.Serialize(P_0)) && (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpV != 0) && k1eHLamESyJ.TryGetValue(new Pet(P_0.Id, P_0.Index), out var value))
		{
			value.HcRuIuYnpiy = P_0.HpVar.HpLeft;
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			G0DHLdtSTda(other);
		}
	}

	private static string M7pHLYXlD6K(ChainStateKind P_0)
	{
		return P_0 switch
		{
			(ChainStateKind)0 => "可用", 
			(ChainStateKind)1 => "已用", 
			_ => "?", 
		};
	}

	private string Name(Pet p)
	{
		return ((p.dxSulT4jlbw() == uYvHL7b6r7p.MyUin) ? "我方" : "对方") + "#" + p.ogkulfULCCO() + " " + (DoZHLZrnlLh?.Spirit(eIyHLHmfTux(p)?.Id ?? 0)?.Name ?? "宠物");
	}

	private static string JJTHL4TtORO(ChainEventKind P_0)
	{
		return P_0 switch
		{
			(ChainEventKind)0 => "未选定", 
			(ChainEventKind)2 => "场下存活", 
			(ChainEventKind)3 => "场下阵亡", 
			(ChainEventKind)1 => "在场", 
			_ => "状态?", 
		};
	}

	private void BJiHLec5ylJ(List<string> P_0, ChainCandidateState P_1)
	{
		if (P_1.tM9uIoAJ7KF == (ChainStateKind)0)
		{
			P_0.Add("幽魂×");
		}
		else
		{
			if (!P_1.KjauIxKuxOj || P_1.SNFuIcKqSk5 || P_1.SgwuI6GWAFs.Count != 1)
			{
				return;
			}
			Pet pet = P_1.SgwuI6GWAFs.Single();
			if (k1eHLamESyJ.TryGetValue(pet, out var value))
			{
				object obj = DoZHLZrnlLh?.Spirit(eIyHLHmfTux(pet)?.Id ?? 0)?.Name;
				string text = (string)obj;
				if (text != null && text.Length > 0)
				{
					P_0.Add("幽魂[" + text + ((value.HcRuIuYnpiy == 0) ? "（幽魂阵亡）" : "") + "]");
				}
				if (value.HcRuIuYnpiy > 0 && P_1.B7wuIMXvXPg != (ChainStateKind)2)
				{
					P_0.Add((P_1.B7wuIMXvXPg == (ChainStateKind)1) ? "驱逐×" : "驱逐√");
				}
			}
		}
	}

	private void qlrHLigvs1I()
	{
		foreach (SpiritState item in uYvHL7b6r7p.MySpirits.Concat(uYvHL7b6r7p.RivalSpirits))
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("soul-chain/", StringComparison.Ordinal)).ToArray();
			foreach (string key in array)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
	}

	private bool q2KHLFLvX3d()
	{
		CallbackScope68_0 CS_0024_003C_003E8__locals11 = new CallbackScope68_0();
		CS_0024_003C_003E8__locals11.KyKuqShqYvA = this;
		string text = CS_0024_003C_003E8__locals11.whDuqo2mZU6();
		qlrHLigvs1I();
		CS_0024_003C_003E8__locals11.cSDuqxpwYqG = Math.Max(W0jHLUF2iEv, vMIHLmyscuF);
		foreach (KeyValuePair<Pet, ChainCandidateState> item in m2vHLn1dXOk)
		{
			item.Deconstruct(out var key, out var value);
			Pet pet = key;
			ChainCandidateState chainCandidateState = value;
			SpiritState spiritState = eIyHLHmfTux(pet);
			if (spiritState == null)
			{
				continue;
			}
			ChainEventKind chainEventKind = LVTHLx3daad(chainCandidateState);
			bool flag;
			if (G7iHLV6XKK7.GetValueOrDefault(pet.dxSulT4jlbw()) == pet.ogkulfULCCO())
			{
				ChainCounterObservation valueOrDefault = k1eHLamESyJ.GetValueOrDefault(pet);
				flag = valueOrDefault != null && valueOrDefault.HcRuIuYnpiy > 0;
			}
			else
			{
				flag = false;
			}
			string text2 = ((chainCandidateState.SgwuI6GWAFs.Count == 0) ? JJTHL4TtORO(chainEventKind) : (string.Join('/', chainCandidateState.SgwuI6GWAFs.OrderBy(delegate(Pet p)
			{
				Pet pet2 = p;
				return pet2.ogkulfULCCO();
			}).Select(delegate(Pet p)
			{
				Pet pet2 = p;
				return "#" + pet2.ogkulfULCCO();
			})) + "·" + JJTHL4TtORO(chainEventKind)));
			List<string> list = new List<string>();
			BJiHLec5ylJ(list, chainCandidateState);
			string text3 = "魂链：" + ((aNZHL6ykKvN(pet) == (ChainStateKind)0) ? "未觉醒或本局未携带；" : "") + "幽魂" + text2 + "；全局只选一次。\n驱逐：本次在场" + M7pHLYXlD6K(chainCandidateState.B7wuIMXvXPg) + "（至多1次）；换下重置。";
			if (chainCandidateState.kCsuILhvPSH > CS_0024_003C_003E8__locals11.cSDuqxpwYqG && flag)
			{
				text3 = text3 + "\n魔典" + (chainCandidateState.kCsuILhvPSH - CS_0024_003C_003E8__locals11.cSDuqxpwYqG) + "回合：每段减伤80（至少受1）；被动免疫诅咒/混乱/迷惑需携带本技能。";
				if (chainEventKind == (ChainEventKind)2)
				{
					text3 += "\n场下幽魂存活：减伤为幽魂最大精力15%（80–100）；转移负面，克制/暴击威力减半并转移降低部分，可致幽魂死亡。";
				}
				if (chainEventKind == (ChainEventKind)3)
				{
					list.Add("伤害+30%·魔攻视作+1");
					text3 += "\n场下幽魂阵亡：任意伤害+30%，主动威力视作额外1级魔攻（最多6级）。";
				}
			}
			if (chainCandidateState.nBHuISkPyOi != 0)
			{
				list.Add((chainCandidateState.nBHuISkPyOi == (ChainStateKind)1) ? "魂击待发120威力" : "魂击?");
				text3 += "\n下一次主动威力后追加魂击：120威力，以幽魂主属性与强化后的优势攻击计算；双攻相等取魔法。不是固定120点伤害。";
			}
			if (chainCandidateState.GDFuIOQpdSD.Count > 0)
			{
				string text4 = PetSlotListFormatter.gKtgCpeKWUS(chainCandidateState.GDFuIOQpdSD) + "%";
				list.Add("汲魂增伤" + text4 + (chainCandidateState.oP4uIrNCIqO ? "（未消费时，可能已消费）" : ""));
				text3 = text3 + "\n下一次主动威力伤害+" + text4 + (chainCandidateState.oP4uIrNCIqO ? "：已见出手和伤害，但威力/附加固伤未独立确认消费。" : "（清空幽魂PP后的空PP技能数；换下清除）。");
			}
			if (chainCandidateState.DZauI8DSEKB >= CS_0024_003C_003E8__locals11.cSDuqxpwYqG && chainCandidateState.DZauI8DSEKB != 0)
			{
				list.Add("魔咒续段1");
			}
			string text5 = text3;
			text3 = text5 + "\n" + chainEventKind switch
			{
				(ChainEventKind)2 => "幽魂场下存活：主动变化供养20%最大精力（≤150）；来源低于半血时主动威力吸魂20%最大精力（≤120、至少留1）。", 
				(ChainEventKind)1 => "幽魂在场：它对来源伤害-60%；来源威力攻击它时全技能+1PP且该次任意伤害+60%。", 
				_ => "", 
			};
			if (flag)
			{
				spiritState.TalentDisplayMarks["soul-chain/self"] = new TalentDisplayMark("soul_chain", text3, null, HoverOnly: true, string.Join("·", list));
			}
			foreach (Pet sgwuI6GWAF in chainCandidateState.SgwuI6GWAFs)
			{
				SpiritState spiritState2 = eIyHLHmfTux(sgwuI6GWAF);
				if (spiritState2 == null)
				{
					continue;
				}
				string text6 = "幽魂（魂链）\n来源：" + Name(pet) + "\n当前：" + JJTHL4TtORO(chainEventKind) + (flag ? "" : "；来源已离场，关系保留") + "\n全局仅选一次；双方换下及幽魂阵亡不抹去身份。";
				if (!chainCandidateState.KjauIxKuxOj)
				{
					text6 += "\nPP或觉醒信息不足，当前为身份候选。";
				}
				else
				{
					int? vxhuI5w6Wy = chainCandidateState.VxhuI5w6Wy1;
					if (vxhuI5w6Wy.HasValue)
					{
						int valueOrDefault2 = vxhuI5w6Wy.GetValueOrDefault();
						text6 = text6 + "\n选中时清空先手值最高的第" + (valueOrDefault2 + 1) + "格技能PP（同先手取靠左），双攻各-1；此项不在每次上场重施。";
					}
				}
				if (flag && chainEventKind == (ChainEventKind)1)
				{
					text6 += "\n只对来源：你的任意伤害-60%；来源威力攻击你时该次伤害+60%且全技能回1PP。";
				}
				if (flag && chainCandidateState.kCsuILhvPSH > CS_0024_003C_003E8__locals11.cSDuqxpwYqG && chainEventKind == (ChainEventKind)2)
				{
					text6 = text6 + "\n魔典余" + (chainCandidateState.kCsuILhvPSH - CS_0024_003C_003E8__locals11.cSDuqxpwYqG) + "回合：承接来源负面强化，以及克制/暴击威力伤害降低的50%部分（可致死）。";
				}
				spiritState2.TalentDisplayMarks[$"{"soul-chain/"}ghost/{pet.dxSulT4jlbw()}/{pet.ogkulfULCCO()}"] = new TalentDisplayMark("soul_ghost", text6, chainCandidateState.KjauIxKuxOj ? null : "?", HoverOnly: false, chainCandidateState.KjauIxKuxOj ? "幽魂" : "幽魂?");
			}
		}
		string[] array = w1THLl0vFUI.Where(delegate(KeyValuePair<string, TargetEffect> p)
		{
			KeyValuePair<string, TargetEffect> keyValuePair = p;
			return keyValuePair.Value.WequIajlO3i() <= CS_0024_003C_003E8__locals11.cSDuqxpwYqG;
		}).Select(delegate(KeyValuePair<string, TargetEffect> p)
		{
			KeyValuePair<string, TargetEffect> keyValuePair = p;
			return keyValuePair.Key;
		}).ToArray();
		foreach (string key2 in array)
		{
			w1THLl0vFUI.Remove(key2);
		}
		foreach (KeyValuePair<string, TargetEffect> item2 in w1THLl0vFUI)
		{
			item2.Deconstruct(out var key3, out var value2);
			string text7 = key3;
			TargetEffect targetEffect = value2;
			SpiritState spiritState3 = eIyHLHmfTux(targetEffect.Target);
			if (spiritState3 != null)
			{
				int? num2 = k1eHLamESyJ.GetValueOrDefault(targetEffect.Target)?.HcRuIuYnpiy;
				if (num2.HasValue && num2.GetValueOrDefault() > 0)
				{
					string text8 = (targetEffect.WequIajlO3i() - CS_0024_003C_003E8__locals11.cSDuqxpwYqG).ToString();
					spiritState3.TalentDisplayMarks["soul-chain/" + text7] = (targetEffect.Wq3uIl3N44G() ? new TalentDisplayMark("healing_invert", "后手回血倒置\n来源：" + Name(targetEffect.Source) + "·囚魂敛雾\n仅当前回合后手回血；倒置成功另删所用技能3PP。不是禁疗。", text8, HoverOnly: false, "回血倒置1回合") : new TalentDisplayMark("healing_down", "囚魂敛雾：中毒、束缚、睡眠均明确失败，回复效果降低35%\n剩余" + text8 + "回合", text8, HoverOnly: false, "减疗"));
				}
			}
		}
		return text != CS_0024_003C_003E8__locals11.whDuqo2mZU6();
	}

	static SoulChainMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
