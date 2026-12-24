using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class GaruruMissileMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint tIKEmUEkcKn = P_0;

		[CompilerGenerated]
		private byte G2KEmmJaUOi = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint resEmWaBocj()
		{
			return tIKEmUEkcKn;
		}

		[SpecialName]
		[CompilerGenerated]
		public void hNXEmqLrcvX(uint P_0)
		{
			tIKEmUEkcKn = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte KHIEmBP994N()
		{
			return G2KEmmJaUOi;
		}

		[SpecialName]
		[CompilerGenerated]
		public void DgnEmjHXNQU(byte P_0)
		{
			G2KEmmJaUOi = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (uTtEmlOUwCo(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool uTtEmlOUwCo(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(resEmWaBocj().ToString());
			P_0.Append(", Index = ");
			P_0.Append(KHIEmBP994N().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(tIKEmUEkcKn) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(G2KEmmJaUOi);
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
			if (EqualityComparer<uint>.Default.Equals(tIKEmUEkcKn, P_0.tIKEmUEkcKn))
			{
				return EqualityComparer<byte>.Default.Equals(G2KEmmJaUOi, P_0.G2KEmmJaUOi);
			}
			return false;
		}

		[CompilerGenerated]
		public void ilREmI0bOBm(out uint P_0, out byte P_1)
		{
			P_0 = resEmWaBocj();
			P_1 = KHIEmBP994N();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Candidate(int P_0, int P_1, int P_2, int P_3, bool P_4, bool P_5) : IEquatable<Candidate>
	{
		[CompilerGenerated]
		private int jDpEtHhsto1 = P_0;

		[CompilerGenerated]
		private int xXwEt0F8x1c = P_1;

		[CompilerGenerated]
		private int pYKEtE6Yyll = P_2;

		[CompilerGenerated]
		private int MxeEtu7v5EX = P_3;

		[CompilerGenerated]
		private bool LMsEtKm9oP8 = P_4;

		[CompilerGenerated]
		private bool aiPEtPfRDQ3 = P_5;

		[SpecialName]
		[CompilerGenerated]
		public int ApcEmhiH7dh()
		{
			return jDpEtHhsto1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void HY9EmXHpe22(int P_0)
		{
			jDpEtHhsto1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int q3OEmQ9l6kY()
		{
			return xXwEt0F8x1c;
		}

		[SpecialName]
		[CompilerGenerated]
		public void QwQEmNFgFw7(int P_0)
		{
			xXwEt0F8x1c = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int KckEm9Qb5Bq()
		{
			return pYKEtE6Yyll;
		}

		[SpecialName]
		[CompilerGenerated]
		public void OKAEmkWJ3Be(int P_0)
		{
			pYKEtE6Yyll = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int tKyEmsqQoo2()
		{
			return MxeEtu7v5EX;
		}

		[SpecialName]
		[CompilerGenerated]
		public void XrUEmT545Cw(int P_0)
		{
			MxeEtu7v5EX = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool rsZEm1uTEMO()
		{
			return LMsEtKm9oP8;
		}

		[SpecialName]
		[CompilerGenerated]
		public void fk1Emf4nDRj(bool P_0)
		{
			LMsEtKm9oP8 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool qQ9EtbaAhBX()
		{
			return aiPEtPfRDQ3;
		}

		[SpecialName]
		[CompilerGenerated]
		public void GTLEty09oX1(bool P_0)
		{
			aiPEtPfRDQ3 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Candidate");
			stringBuilder.Append(" { ");
			if (DHZEmw43vPJ(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool DHZEmw43vPJ(StringBuilder P_0)
		{
			P_0.Append("Missiles = ");
			P_0.Append(ApcEmhiH7dh().ToString());
			P_0.Append(", Axes = ");
			P_0.Append(q3OEmQ9l6kY().ToString());
			P_0.Append(", Spent = ");
			P_0.Append(KckEm9Qb5Bq().ToString());
			P_0.Append(", ColdPhase = ");
			P_0.Append(tKyEmsqQoo2().ToString());
			P_0.Append(", Entered = ");
			P_0.Append(rsZEm1uTEMO().ToString());
			P_0.Append(", Friendship = ");
			P_0.Append(qQ9EtbaAhBX().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Candidate P_0, Candidate P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Candidate P_0, Candidate P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<int>.Default.GetHashCode(jDpEtHhsto1) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(xXwEt0F8x1c)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(pYKEtE6Yyll)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(MxeEtu7v5EX)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(LMsEtKm9oP8)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(aiPEtPfRDQ3);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Candidate)
			{
				return Equals((Candidate)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Candidate P_0)
		{
			if (EqualityComparer<int>.Default.Equals(jDpEtHhsto1, P_0.jDpEtHhsto1) && EqualityComparer<int>.Default.Equals(xXwEt0F8x1c, P_0.xXwEt0F8x1c) && EqualityComparer<int>.Default.Equals(pYKEtE6Yyll, P_0.pYKEtE6Yyll) && EqualityComparer<int>.Default.Equals(MxeEtu7v5EX, P_0.MxeEtu7v5EX) && EqualityComparer<bool>.Default.Equals(LMsEtKm9oP8, P_0.LMsEtKm9oP8))
			{
				return EqualityComparer<bool>.Default.Equals(aiPEtPfRDQ3, P_0.aiPEtPfRDQ3);
			}
			return false;
		}

		[CompilerGenerated]
		public void Q0sEmC6fjIE(out int P_0, out int P_1, out int P_2, out int P_3, out bool P_4, out bool P_5)
		{
			P_0 = ApcEmhiH7dh();
			P_1 = q3OEmQ9l6kY();
			P_2 = KckEm9Qb5Bq();
			P_3 = tKyEmsqQoo2();
			P_4 = rsZEm1uTEMO();
			P_5 = qQ9EtbaAhBX();
		}

		static Candidate()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class AxeLimit : IEquatable<AxeLimit>
	{

		[CompilerGenerated]
		private Type VEQEtxG5lKj
		{
			[CompilerGenerated]
			get
			{
				return typeof(AxeLimit);
			}
		}

		public Pet Target { get; init; }

		[CompilerGenerated]
		private uint r3oEtYKwt7E;

		[CompilerGenerated]
		private int? i3LEt464H7H;

		public AxeLimit(Pet P_0, uint P_1, int? P_2)
		{
			this.Target = P_0;
			r3oEtYKwt7E = P_1;
			i3LEt464H7H = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint FU6Et5ZhYWi()
		{
			return r3oEtYKwt7E;
		}

		[SpecialName]
		[CompilerGenerated]
		public void p8CEtLdZ5xT(uint P_0)
		{
			r3oEtYKwt7E = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int? TUUEtObX2t6()
		{
			return i3LEt464H7H;
		}

		[SpecialName]
		[CompilerGenerated]
		public void kh5EtD2kZjp(int? P_0)
		{
			i3LEt464H7H = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("AxeLimit");
			stringBuilder.Append(" { ");
			if (vo6Et6IeSBc(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool vo6Et6IeSBc(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", Start = ");
			P_0.Append(FU6Et5ZhYWi().ToString());
			P_0.Append(", Cap = ");
			P_0.Append(TUUEtObX2t6().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(AxeLimit? P_0, AxeLimit? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(AxeLimit? P_0, AxeLimit? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(VEQEtxG5lKj) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(r3oEtYKwt7E)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(i3LEt464H7H);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as AxeLimit);
		}

		[CompilerGenerated]
		public bool Equals(AxeLimit? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && VEQEtxG5lKj == P_0.VEQEtxG5lKj && EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target) && EqualityComparer<uint>.Default.Equals(r3oEtYKwt7E, P_0.r3oEtYKwt7E))
				{
					return EqualityComparer<int?>.Default.Equals(i3LEt464H7H, P_0.i3LEt464H7H);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public AxeLimit hjaEtoxg63o()
		{
			return new AxeLimit(this);
		}

		[CompilerGenerated]
		private AxeLimit(AxeLimit P_0)
		{
			this.Target = P_0.Target;
			r3oEtYKwt7E = P_0.r3oEtYKwt7E;
			i3LEt464H7H = P_0.i3LEt464H7H;
		}

		[CompilerGenerated]
		public void xBKEtM8hiHx(out Pet P_0, out uint P_1, out int? P_2)
		{
			P_0 = Target;
			P_1 = FU6Et5ZhYWi();
			P_2 = TUUEtObX2t6();
		}

		static AxeLimit()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class MissileCandidateState
	{
		public HashSet<Candidate> BSEEtibsecE;

		public AxeLimit? YYHEtFTpm52;

		public uint qCwEt74UWjs;

		public bool e1VEtnWS45Q;

		public bool mquEtaC7Rys;

		public MissileCandidateState()
		{
			BSEEtibsecE = new HashSet<Candidate>();
		}

		static MissileCandidateState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public readonly struct Readout : IEquatable<Readout>
	{
		[CompilerGenerated]
		private readonly int aUoEtVNPL8d;

		[CompilerGenerated]
		private readonly int uCoEtl1G52J;

		[CompilerGenerated]
		private readonly int dxoEtI68HJc;

		[CompilerGenerated]
		private readonly int iTBEtWIOakV;

		[CompilerGenerated]
		private readonly int LrvEtq1pNSi;

		[CompilerGenerated]
		private readonly int TnjEtvX6gC6;

		[CompilerGenerated]
		private readonly bool tVfEtBNpTWk;

		[CompilerGenerated]
		private readonly int TH7Etj9CBiZ;

		[CompilerGenerated]
		private readonly int JX0EtZV5hAT;

		public int Min
		{
			[CompilerGenerated]
			get
			{
				return aUoEtVNPL8d;
			}
			[CompilerGenerated]
			init
			{
				aUoEtVNPL8d = value;
			}
		}

		public int Max
		{
			[CompilerGenerated]
			get
			{
				return uCoEtl1G52J;
			}
			[CompilerGenerated]
			init
			{
				uCoEtl1G52J = value;
			}
		}

		public int AxeMin
		{
			[CompilerGenerated]
			get
			{
				return dxoEtI68HJc;
			}
			[CompilerGenerated]
			init
			{
				dxoEtI68HJc = value;
			}
		}

		public int AxeMax
		{
			[CompilerGenerated]
			get
			{
				return iTBEtWIOakV;
			}
			[CompilerGenerated]
			init
			{
				iTBEtWIOakV = value;
			}
		}

		public int SpentMin
		{
			[CompilerGenerated]
			get
			{
				return LrvEtq1pNSi;
			}
			[CompilerGenerated]
			init
			{
				LrvEtq1pNSi = value;
			}
		}

		public int SpentMax
		{
			[CompilerGenerated]
			get
			{
				return TnjEtvX6gC6;
			}
			[CompilerGenerated]
			init
			{
				TnjEtvX6gC6 = value;
			}
		}

		public bool HistoryComplete
		{
			[CompilerGenerated]
			get
			{
				return tVfEtBNpTWk;
			}
			[CompilerGenerated]
			init
			{
				tVfEtBNpTWk = value;
			}
		}

		public int ColdPhaseMin
		{
			[CompilerGenerated]
			get
			{
				return TH7Etj9CBiZ;
			}
			[CompilerGenerated]
			init
			{
				TH7Etj9CBiZ = value;
			}
		}

		public int ColdPhaseMax
		{
			[CompilerGenerated]
			get
			{
				return JX0EtZV5hAT;
			}
			[CompilerGenerated]
			init
			{
				JX0EtZV5hAT = value;
			}
		}

		public Readout(int Min, int Max, int AxeMin, int AxeMax, int SpentMin, int SpentMax, bool HistoryComplete, int ColdPhaseMin = 0, int ColdPhaseMax = 0)
		{
			aUoEtVNPL8d = Min;
			uCoEtl1G52J = Max;
			dxoEtI68HJc = AxeMin;
			iTBEtWIOakV = AxeMax;
			LrvEtq1pNSi = SpentMin;
			TnjEtvX6gC6 = SpentMax;
			tVfEtBNpTWk = HistoryComplete;
			TH7Etj9CBiZ = ColdPhaseMin;
			JX0EtZV5hAT = ColdPhaseMax;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Readout");
			stringBuilder.Append(" { ");
			if (NZqEt3Xn5vA(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool NZqEt3Xn5vA(StringBuilder P_0)
		{
			P_0.Append("Min = ");
			P_0.Append(Min.ToString());
			P_0.Append(", Max = ");
			P_0.Append(Max.ToString());
			P_0.Append(", AxeMin = ");
			P_0.Append(AxeMin.ToString());
			P_0.Append(", AxeMax = ");
			P_0.Append(AxeMax.ToString());
			P_0.Append(", SpentMin = ");
			P_0.Append(SpentMin.ToString());
			P_0.Append(", SpentMax = ");
			P_0.Append(SpentMax.ToString());
			P_0.Append(", HistoryComplete = ");
			P_0.Append(HistoryComplete.ToString());
			P_0.Append(", ColdPhaseMin = ");
			P_0.Append(ColdPhaseMin.ToString());
			P_0.Append(", ColdPhaseMax = ");
			P_0.Append(ColdPhaseMax.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Readout left, Readout right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Readout left, Readout right)
		{
			return left.Equals(right);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((((((EqualityComparer<int>.Default.GetHashCode(aUoEtVNPL8d) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(uCoEtl1G52J)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(dxoEtI68HJc)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(iTBEtWIOakV)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(LrvEtq1pNSi)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(TnjEtvX6gC6)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(tVfEtBNpTWk)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(TH7Etj9CBiZ)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(JX0EtZV5hAT);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is Readout)
			{
				return Equals((Readout)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Readout other)
		{
			if (EqualityComparer<int>.Default.Equals(aUoEtVNPL8d, other.aUoEtVNPL8d) && EqualityComparer<int>.Default.Equals(uCoEtl1G52J, other.uCoEtl1G52J) && EqualityComparer<int>.Default.Equals(dxoEtI68HJc, other.dxoEtI68HJc) && EqualityComparer<int>.Default.Equals(iTBEtWIOakV, other.iTBEtWIOakV) && EqualityComparer<int>.Default.Equals(LrvEtq1pNSi, other.LrvEtq1pNSi) && EqualityComparer<int>.Default.Equals(TnjEtvX6gC6, other.TnjEtvX6gC6) && EqualityComparer<bool>.Default.Equals(tVfEtBNpTWk, other.tVfEtBNpTWk) && EqualityComparer<int>.Default.Equals(TH7Etj9CBiZ, other.TH7Etj9CBiZ))
			{
				return EqualityComparer<int>.Default.Equals(JX0EtZV5hAT, other.JX0EtZV5hAT);
			}
			return false;
		}

		[CompilerGenerated]
		public void Deconstruct(out int Min, out int Max, out int AxeMin, out int AxeMax, out int SpentMin, out int SpentMax, out bool HistoryComplete, out int ColdPhaseMin, out int ColdPhaseMax)
		{
			Min = this.Min;
			Max = this.Max;
			AxeMin = this.AxeMin;
			AxeMax = this.AxeMax;
			SpentMin = this.SpentMin;
			SpentMax = this.SpentMax;
			HistoryComplete = this.HistoryComplete;
			ColdPhaseMin = this.ColdPhaseMin;
			ColdPhaseMax = this.ColdPhaseMax;
		}

		static Readout()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope48_0
	{
		public int vNLEw4Ng13d;

		static CallbackScope48_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope54_0
	{
		public GuardState TrZEwibICJR;

		public uint mFyEwFh2cE8;

		static CallbackScope54_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope61_0
	{
		public uint B0fEwndWeye;

		static CallbackScope61_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope64_0
	{
		public AttackResInfo lo8Ew3tAJQ8;

		public bool DxTEwVOEOM6;

		static CallbackScope64_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel GjPgpT2cng3;

	public const uint Species = 3116u;

	public const uint Guard = 3112u;

	public const uint Axe = 3113u;

	public const uint Freeze = 3114u;

	public const uint ColdStore = 3115u;

	public const ushort Talent = 50;

	public const string DisplayKey = "garuru/self";

	private readonly Dictionary<Pet, MissileCandidateState> a6egpASwvoj;

	private readonly Dictionary<uint, byte> fNygp16kQox;

	private readonly Dictionary<Pet, uint> VcPgpffKw0Z;

	private readonly Dictionary<Pet, int> Mbygpz0fTcB;

	private readonly HashSet<string> p9BgsbdOaLu;

	private readonly HashSet<string> e7Ngsy3huev;

	private readonly HashSet<Pet> CFjgsgtk0Lw;

	private readonly HashSet<uint> acigsHCNeYs;

	private readonly HashSet<(Pet, uint)> s0Mgs0XXEst;

	private readonly Dictionary<int, int> ThcgsESZAcf;

	private readonly List<ContinuationEffectNotice> PAsgsuBsKPc;

	private uint G9YgsKPanHU;

	private uint F90gsPNInoe;

	private uint QCPgsG0xaSh;

	private FightSettlementContext? U23gs6af8u8;

	private bool f9vgsoxrbSL;

	private bool cjMgsMH7yaA;

	public GaruruMissileMechanics(CombatModel model)
	{
		GjPgpT2cng3 = model;
		a6egpASwvoj = new Dictionary<Pet, MissileCandidateState>();
		fNygp16kQox = new Dictionary<uint, byte>();
		VcPgpffKw0Z = new Dictionary<Pet, uint>();
		Mbygpz0fTcB = new Dictionary<Pet, int>();
		p9BgsbdOaLu = new HashSet<string>(StringComparer.Ordinal);
		e7Ngsy3huev = new HashSet<string>(StringComparer.Ordinal);
		CFjgsgtk0Lw = new HashSet<Pet>();
		acigsHCNeYs = new HashSet<uint>();
		s0Mgs0XXEst = new HashSet<(Pet, uint)>();
		ThcgsESZAcf = new Dictionary<int, int>();
		PAsgsuBsKPc = new List<ContinuationEffectNotice>();
	}

	private bool e6ogpepOK0a(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != GjPgpT2cng3.MyUin)
			{
				return P_0 == GjPgpT2cng3.RivalUin;
			}
			return true;
		}
		return false;
	}

	private bool AJBgpiS8F6y(Pet P_0)
	{
		if (VcPgpffKw0Z.TryGetValue(P_0, out var value))
		{
			return G9YgsKPanHU <= value;
		}
		return false;
	}

	private uint zQ0gpFhfEjY(uint P_0)
	{
		if (P_0 != GjPgpT2cng3.MyUin)
		{
			return GjPgpT2cng3.MyUin;
		}
		return GjPgpT2cng3.RivalUin;
	}

	private List<SpiritState> dhTgp7yMJC7(uint P_0)
	{
		if (P_0 != GjPgpT2cng3.MyUin)
		{
			return GjPgpT2cng3.RivalSpirits;
		}
		return GjPgpT2cng3.MySpirits;
	}

	private SpiritState? k2sgpnMcmlF(Pet P_0)
	{
		if (!e6ogpepOK0a(P_0.resEmWaBocj()))
		{
			return null;
		}
		return BattleState.Find(dhTgp7yMJC7(P_0.resEmWaBocj()), P_0.KHIEmBP994N());
	}

	private static bool HTDgpanEuLF(SpiritState? P_0)
	{
		if (P_0 != null)
		{
			return P_0.Id == 3116;
		}
		return false;
	}

	private bool YDTgp3ngrsP()
	{
		if (!GjPgpT2cng3.MySpirits.Any(HTDgpanEuLF))
		{
			return GjPgpT2cng3.RivalSpirits.Any(HTDgpanEuLF);
		}
		return true;
	}

	private MissileCandidateState? YKIgpVpF3Zf(Pet P_0)
	{
		if (a6egpASwvoj.TryGetValue(P_0, out var value))
		{
			return value;
		}
		SpiritState spiritState = k2sgpnMcmlF(P_0);
		if (!HTDgpanEuLF(spiritState))
		{
			return null;
		}
		bool flag = BloodRules.HasAwakenedTalent(spiritState, 50);
		bool flag2 = spiritState.TalentId == 0 && P_0.resEmWaBocj() != GjPgpT2cng3.MyUin;
		MissileCandidateState missileCandidateState = new MissileCandidateState
		{
			mquEtaC7Rys = cjMgsMH7yaA
		};
		if (flag || flag2)
		{
			missileCandidateState.BSEEtibsecE.Add(new Candidate(0, 0, 0, 0, P_4: false, P_5: true));
		}
		if (!flag)
		{
			missileCandidateState.BSEEtibsecE.Add(new Candidate(0, 0, 0, 0, P_4: false, P_5: false));
		}
		if (!cjMgsMH7yaA)
		{
			uPcgplSfB9O(missileCandidateState);
		}
		a6egpASwvoj.Add(P_0, missileCandidateState);
		return missileCandidateState;
	}

	private static void uPcgplSfB9O(MissileCandidateState P_0)
	{
		bool[] array = P_0.BSEEtibsecE.Select((Candidate value) => value.qQ9EtbaAhBX()).Distinct().ToArray();
		HashSet<Candidate> hashSet = new HashSet<Candidate>();
		bool[] array2 = array;
		bool[] array3 = array2;
		foreach (bool flag in array3)
		{
			for (int num2 = 0; num2 <= 30; num2++)
			{
				for (int num3 = 0; num3 <= 3; num3++)
				{
					for (int num4 = 0; num4 < ((!flag) ? 1 : 7); num4++)
					{
						for (int num5 = 0; num5 < 3; num5++)
						{
							hashSet.Add(new Candidate(num2, num3, num4, num5, P_4: true, flag));
						}
					}
				}
			}
		}
		P_0.BSEEtibsecE = hashSet;
		P_0.mquEtaC7Rys = false;
		P_0.qCwEt74UWjs = 0u;
		P_0.e1VEtnWS45Q = false;
		P_0.YYHEtFTpm52 = null;
	}

	public void Reset()
	{
		a6egpASwvoj.Clear();
		fNygp16kQox.Clear();
		VcPgpffKw0Z.Clear();
		Mbygpz0fTcB.Clear();
		p9BgsbdOaLu.Clear();
		e7Ngsy3huev.Clear();
		CFjgsgtk0Lw.Clear();
		acigsHCNeYs.Clear();
		s0Mgs0XXEst.Clear();
		ThcgsESZAcf.Clear();
		PAsgsuBsKPc.Clear();
		G9YgsKPanHU = (F90gsPNInoe = (QCPgsG0xaSh = 0u));
		f9vgsoxrbSL = (cjMgsMH7yaA = false);
		Bc8gpkPyXcG();
	}

	public void Begin()
	{
		if (f9vgsoxrbSL)
		{
			return;
		}
		f9vgsoxrbSL = true;
		cjMgsMH7yaA = GjPgpT2cng3.Round == 0;
		G9YgsKPanHU = GjPgpT2cng3.Round;
		F90gsPNInoe = GjPgpT2cng3.Round;
		(uint, List<SpiritState>, int)[] array = new(uint, List<SpiritState>, int)[2]
		{
			(GjPgpT2cng3.MyUin, GjPgpT2cng3.MySpirits, GjPgpT2cng3.MyActiveIndex),
			(GjPgpT2cng3.RivalUin, GjPgpT2cng3.RivalSpirits, GjPgpT2cng3.RivalActiveIndex)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (num, list, num2) = array[i];
			fNygp16kQox[num] = (byte)num2;
			foreach (SpiritState item in list)
			{
				Pet pet = new Pet(num, (byte)item.Index);
				if (item.Hp > 0 || item.Died)
				{
					Mbygpz0fTcB[pet] = item.Hp;
				}
				YKIgpVpF3Zf(pet);
			}
			if (num2 >= 1 && num2 <= 6)
			{
				Sp2gpIOBCDA(new Pet(num, (byte)num2));
			}
		}
		l5ugppFU474();
	}

	private void Sp2gpIOBCDA(Pet P_0)
	{
		MissileCandidateState missileCandidateState = YKIgpVpF3Zf(P_0);
		if (missileCandidateState == null)
		{
			return;
		}
		missileCandidateState.BSEEtibsecE = missileCandidateState.BSEEtibsecE.Select(delegate(Candidate value)
		{
			if (!value.rsZEm1uTEMO())
			{
				Candidate result = value;
				result.HY9EmXHpe22(value.qQ9EtbaAhBX() ? 30 : value.ApcEmhiH7dh());
				result.QwQEmNFgFw7(value.qQ9EtbaAhBX() ? Math.Min(3, value.q3OEmQ9l6kY() + 1) : value.q3OEmQ9l6kY());
				result.fk1Emf4nDRj(P_0: true);
				return result;
			}
			return value;
		}).ToHashSet();
	}

	private void GVhgpWi3Tpn(uint P_0, byte P_1)
	{
		bool flag = !e6ogpepOK0a(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = k2sgpnMcmlF(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = fNygp16kQox.GetValueOrDefault(P_0);
		if (valueOrDefault != P_1)
		{
			if (valueOrDefault > 0)
			{
				VcPgpffKw0Z[new Pet(P_0, valueOrDefault)] = Math.Max(G9YgsKPanHU, GjPgpT2cng3.Round);
			}
			VcPgpffKw0Z.Remove(new Pet(P_0, P_1));
			Pet pet = new Pet(P_0, valueOrDefault);
			if (a6egpASwvoj.TryGetValue(pet, out var value))
			{
				value.qCwEt74UWjs = 0u;
				value.e1VEtnWS45Q = true;
			}
			KSPgpqkolfI(pet);
			fNygp16kQox[P_0] = P_1;
			Sp2gpIOBCDA(new Pet(P_0, P_1));
		}
	}

	private void KSPgpqkolfI(Pet P_0)
	{
		foreach (var (pet2, missileCandidateState2) in a6egpASwvoj)
		{
			if (!(pet2 == P_0))
			{
				AxeLimit yYHEtFTpm = missileCandidateState2.YYHEtFTpm52;
				if ((object)yYHEtFTpm == null || !(yYHEtFTpm.Target == P_0))
				{
					continue;
				}
			}
			missileCandidateState2.YYHEtFTpm52 = null;
		}
	}

	public void OnReplace(ReplaceSpirit replace)
	{
		if (!f9vgsoxrbSL)
		{
			Begin();
		}
		bool flag = !e6ogpepOK0a(replace.Id) || replace.OldIndex == replace.NewIndex || fNygp16kQox.GetValueOrDefault(replace.Id) != replace.OldIndex;
		if (!flag)
		{
			byte newIndex = replace.NewIndex;
			bool flag2 = ((newIndex < 1 || newIndex > 6) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			SpiritState spiritState = k2sgpnMcmlF(new Pet(replace.Id, replace.NewIndex));
			if (spiritState != null && spiritState.Id != 0)
			{
				iwhgpvFTKP1(GjPgpT2cng3.Round + 1);
				GVhgpWi3Tpn(replace.Id, replace.NewIndex);
				l5ugppFU474();
			}
		}
	}

	private bool iwhgpvFTKP1(uint P_0)
	{
		if (P_0 != 0 && P_0 - 1 > F90gsPNInoe)
		{
			uint num = P_0 - 1 - F90gsPNInoe;
			bool flag = num > 1;
			foreach (KeyValuePair<Pet, MissileCandidateState> item in a6egpASwvoj)
			{
				item.Deconstruct(out var key, out var value);
				Pet p_ = key;
				MissileCandidateState missileCandidateState = value;
				CallbackScope48_0 CS_0024_003C_003E8__locals2 = new CallbackScope48_0();
				if (!flag)
				{
					SpiritState spiritState = k2sgpnMcmlF(p_);
					if (spiritState == null || spiritState.Hp <= 0 || fNygp16kQox.GetValueOrDefault(p_.resEmWaBocj()) == p_.KHIEmBP994N())
					{
						continue;
					}
					CS_0024_003C_003E8__locals2.vNLEw4Ng13d = (int)Math.Min(30u, (num >= 10) ? 30u : (num * 3));
					missileCandidateState.BSEEtibsecE = missileCandidateState.BSEEtibsecE.SelectMany(delegate(Candidate pJKD9EEmtB8XSpKWvYOr)
					{
						if (!pJKD9EEmtB8XSpKWvYOr.qQ9EtbaAhBX())
						{
							return new Candidate[1] { pJKD9EEmtB8XSpKWvYOr };
						}
						Candidate[] array = new Candidate[1];
						Candidate candidate = pJKD9EEmtB8XSpKWvYOr;
						candidate.HY9EmXHpe22(Math.Min(30, pJKD9EEmtB8XSpKWvYOr.ApcEmhiH7dh() + CS_0024_003C_003E8__locals2.vNLEw4Ng13d));
						array[0] = candidate;
						return array;
					}).ToHashSet();
				}
				else
				{
					uPcgplSfB9O(missileCandidateState);
				}
			}
			F90gsPNInoe = P_0 - 1;
			return true;
		}
		return false;
	}

	public bool BeginDecision(uint round)
	{
		if (!f9vgsoxrbSL)
		{
			Begin();
		}
		if (a6egpASwvoj.Count == 0 && !YDTgp3ngrsP())
		{
			return false;
		}
		bool flag = round > G9YgsKPanHU + 1;
		if (flag)
		{
			foreach (MissileCandidateState value in a6egpASwvoj.Values)
			{
				uPcgplSfB9O(value);
			}
		}
		iwhgpvFTKP1(round);
		QCPgsG0xaSh = Math.Max(QCPgsG0xaSh, round);
		Dictionary<Pet, MissileCandidateState>.ValueCollection.Enumerator enumerator2 = a6egpASwvoj.Values.GetEnumerator();
		bool flag2 = false;
		try
		{
			while (enumerator2.MoveNext())
			{
				MissileCandidateState current = enumerator2.Current;
				AxeLimit yYHEtFTpm = current.YYHEtFTpm52;
				if ((object)yYHEtFTpm != null && QCPgsG0xaSh > yYHEtFTpm.FU6Et5ZhYWi() + 5)
				{
					current.YYHEtFTpm52 = null;
					flag2 = true;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator2).Dispose();
		}
		flag2 = flag2 || flag;
		if (flag2)
		{
			l5ugppFU474();
		}
		return flag2;
	}

	private static bool MtIgpBdHf9m(AttackResInfo P_0)
	{
		if (!P_0.IsMiss && P_0.Weather == 0)
		{
			return P_0.AttackAffects.Any(delegate(AttackAffect af)
			{
				SpiritProps spiritProps = null;
				while (true)
				{
					if (af.HpVar.HitTimes <= 0)
					{
						goto IL_0042;
					}
					int num = 3;
					goto IL_00cb;
					IL_002a:
					if (spiritProps.Ma == 0)
					{
						goto IL_00b0;
					}
					goto IL_01d9;
					IL_0042:
					if (af.IsPp)
					{
						goto IL_005a;
					}
					goto IL_0191;
					IL_005a:
					if (af.HasAllHp)
					{
						break;
					}
					goto IL_006f;
					IL_006f:
					if (af.BuffVars.Count > 0)
					{
						num = 20;
						goto IL_00cb;
					}
					if (af.ImmunityVars.Count > 0)
					{
						break;
					}
					spiritProps = af.ProVars;
					goto IL_01de;
					IL_00b0:
					if (spiritProps.Md == 0)
					{
						goto IL_01b1;
					}
					goto IL_01d9;
					IL_00cb:
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 4:
							break;
						case 11:
							goto IL_002a;
						case 2:
							goto IL_0042;
						case 0:
							goto IL_006f;
						default:
							goto IL_00b0;
						case 1001:
							continue;
						case 13:
							goto IL_0191;
						case 1:
							goto IL_01b1;
						case 8:
							goto IL_01de;
						case 9:
							goto IL_01ee;
						case 12:
							goto IL_0211;
						case 3:
						case 6:
						case 7:
						case 10:
						case 20:
							goto end_IL_000b;
						}
						break;
					}
					continue;
					IL_0185:
					int num3;
					return num3 == 0;
					IL_0191:
					if (af.HpVar.HpV != 0)
					{
						break;
					}
					goto IL_005a;
					IL_01b1:
					if (spiritProps.Ve != 0 || spiritProps.Sp != 0 || spiritProps.Dp != 0)
					{
						goto IL_01d9;
					}
					goto IL_0211;
					IL_01d9:
					num3 = 0;
					goto IL_0185;
					IL_01de:
					if ((object)spiritProps == null)
					{
						goto IL_01d9;
					}
					goto IL_01ee;
					IL_01ee:
					if (spiritProps.Pa == 0 && spiritProps.Pd == 0)
					{
						goto IL_002a;
					}
					goto IL_01d9;
					IL_0211:
					num3 = ((spiritProps.Crit == 0) ? 1 : 0);
					goto IL_0185;
					end_IL_000b:
					break;
				}
				return true;
			});
		}
		return true;
	}

	private static Candidate qICgpjlggHA(Candidate P_0, int P_1, bool P_2)
	{
		int num = Math.Min(P_0.ApcEmhiH7dh(), Math.Max(0, P_1));
		int num2 = P_0.KckEm9Qb5Bq() + ((P_2 && P_0.qQ9EtbaAhBX()) ? num : 0);
		Candidate result = P_0;
		result.HY9EmXHpe22(P_0.ApcEmhiH7dh() - num);
		result.QwQEmNFgFw7(Math.Min(3, P_0.q3OEmQ9l6kY() + num2 / 7));
		result.OKAEmkWJ3Be(num2 % 7);
		return result;
	}

	private static IEnumerable<Candidate> NbMgpZMIuah(Candidate P_0, uint P_1, bool P_2, bool P_3)
	{
		int num = default(int);
		int num2 = default(int);
		while (true)
		{
			switch (num)
			{
			default:
				yield break;
			case 1:
				yield break;
			case 5:
				yield break;
			case 4:
				yield break;
			case 2:
			{
				Candidate p_ = P_0;
				p_.XrUEmT545Cw(num2 % 3);
				yield return p_;
				break;
			}
			case 0:
			{
				Candidate p_;
				if (P_1 == 3113 && P_3)
				{
					p_ = P_0;
					p_.QwQEmNFgFw7(Math.Max(0, P_0.q3OEmQ9l6kY() - 1));
					yield return qICgpjlggHA(p_, 2, P_2);
					break;
				}
				if (P_1 != 3115)
				{
					yield return P_0;
					break;
				}
				num2 = P_0.tKyEmsqQoo2() + 1;
				if (P_0.ApcEmhiH7dh() == 0)
				{
					yield return P_0;
					break;
				}
				P_0 = qICgpjlggHA(P_0, num2 * 2, P_2);
				if (P_0.ApcEmhiH7dh() > 0)
				{
					P_0 = qICgpjlggHA(P_0, 2, P_2);
				}
				p_ = P_0;
				p_.XrUEmT545Cw(num2 % 3);
				yield return p_;
				break;
			}
			case 3:
				yield break;
			}
		}
	}

	private bool? a5LgpUnvef8(Pet P_0, MissileCandidateState P_1, uint P_2)
	{
		if (!P_1.e1VEtnWS45Q)
		{
			GuardState guardState = k2sgpnMcmlF(P_0)?.GuardEffects.GetValueOrDefault(3112u);
			if (guardState != null && guardState.Active)
			{
				if (!guardState.Permanent && (guardState.CountdownUnknown || guardState.LastSettledRound < P_2))
				{
					return null;
				}
				return true;
			}
			if (!P_1.mquEtaC7Rys)
			{
				return null;
			}
			return false;
		}
		return P_1.qCwEt74UWjs >= P_2 && P_1.qCwEt74UWjs != 0;
	}

	private bool pYXgpm0Qyy9(Pet P_0, uint P_1)
	{
		CallbackScope54_0 CS_0024_003C_003E8__locals5 = new CallbackScope54_0();
		CS_0024_003C_003E8__locals5.mFyEwFh2cE8 = P_1;
		a6egpASwvoj.TryGetValue(P_0, out var value);
		if (value != null && value.e1VEtnWS45Q && value.qCwEt74UWjs != 0 && value.qCwEt74UWjs >= CS_0024_003C_003E8__locals5.mFyEwFh2cE8)
		{
			return true;
		}
		SpiritState spiritState = k2sgpnMcmlF(P_0);
		CS_0024_003C_003E8__locals5.TrZEwibICJR = ((value == null || !value.e1VEtnWS45Q) ? null : spiritState?.GuardEffects.GetValueOrDefault(3112u));
		return spiritState?.Guards.Any((GuardState guard) => guard != CS_0024_003C_003E8__locals5.TrZEwibICJR && guard.Active && !guard.CountdownUnknown && guard.Scope == "AllAbnormal" && (guard.Permanent || guard.LastSettledRound >= CS_0024_003C_003E8__locals5.mFyEwFh2cE8)) ?? false;
	}

	private void sCsgptD6hcQ(AttackResInfo P_0, AttackAffect P_1, uint P_2)
	{
		Pet p_ = new Pet(P_1.Id, P_1.Index);
		if (fNygp16kQox.GetValueOrDefault(p_.resEmWaBocj()) != p_.KHIEmBP994N())
		{
			return;
		}
		MissileCandidateState missileCandidateState = YKIgpVpF3Zf(p_);
		if (missileCandidateState == null || pYXgpm0Qyy9(p_, P_2))
		{
			return;
		}
		foreach (ImmunityInfo item2 in P_1.ImmunityVars.Where(delegate(ImmunityInfo immunityInfo)
		{
			ushort typeId = immunityInfo.TypeId;
			return typeId >= 1 && typeId <= 13;
		}))
		{
			string item = $"{P_2}/{P_0.OffenseId}/{P_0.OffenseIndex}/{P_0.SkillId}/{P_0.SkillType}/{p_.KHIEmBP994N()}/{item2.ImmunityType}/{item2.DefiniteId}/{item2.TypeId}";
			if (!e7Ngsy3huev.Add(item))
			{
				continue;
			}
			missileCandidateState.BSEEtibsecE = missileCandidateState.BSEEtibsecE.SelectMany(delegate(Candidate value)
			{
				if (!value.qQ9EtbaAhBX())
				{
					return new Candidate[1] { value };
				}
				Candidate[] array = new Candidate[2]
				{
					value,
					default(Candidate)
				};
				Candidate candidate = value;
				candidate.HY9EmXHpe22(Math.Max(0, value.ApcEmhiH7dh() - 5));
				array[1] = candidate;
				return array;
			}).ToHashSet();
		}
	}

	internal void xm5gpwtv9jD(uint P_0, byte P_1, uint P_2, string P_3, bool P_4)
	{
		if (P_4 || fNygp16kQox.GetValueOrDefault(P_0) != P_1)
		{
			return;
		}
		MissileCandidateState missileCandidateState = YKIgpVpF3Zf(new Pet(P_0, P_1));
		if (missileCandidateState == null || !e7Ngsy3huev.Add($"confirmed/{P_2}/{P_0}/{P_1}/{P_3}"))
		{
			return;
		}
		missileCandidateState.BSEEtibsecE = missileCandidateState.BSEEtibsecE.Select(delegate(Candidate value)
		{
			if (!value.qQ9EtbaAhBX())
			{
				return value;
			}
			Candidate result = value;
			result.HY9EmXHpe22(Math.Max(0, value.ApcEmhiH7dh() - 5));
			return result;
		}).ToHashSet();
		l5ugppFU474();
	}

	private void sflgpCS4U9Z(Pet P_0, int P_1, object? P_2 = null, bool P_3 = false)
	{
		if (P_1 == 0 && P_2 != null)
		{
			FightSettlementContext u23gs6af8u = U23gs6af8u8;
			if (u23gs6af8u != null && u23gs6af8u.zd7gUWanvpd(P_2, P_0.KHIEmBP994N(), P_3))
			{
				return;
			}
		}
		Mbygpz0fTcB[P_0] = P_1;
		if (P_1 == 0)
		{
			KSPgpqkolfI(P_0);
		}
	}

	private void wZXgphH8bZn(BuffAffect P_0)
	{
		if (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpLeft > 0)
		{
			sflgpCS4U9Z(new Pet(P_0.Id, P_0.Index), P_0.HpVar.HpLeft, P_0);
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			wZXgphH8bZn(other);
		}
	}

	private void jargpXwdBEx(AttackAffect P_0)
	{
		Pet p_ = new Pet(P_0.Id, P_0.Index);
		if (P_0.HpVar.HitTimes > 0 || (!P_0.IsPp && P_0.HpVar.HpV != 0))
		{
			sflgpCS4U9Z(p_, P_0.HpVar.HpLeft, P_0);
		}
		if (P_0.HasAllHp)
		{
			for (int i = 0; i < Math.Min(6, P_0.AllSpiritsHp.Count); i++)
			{
				sflgpCS4U9Z(new Pet(P_0.Id, (byte)(i + 1)), P_0.AllSpiritsHp[i], P_0, P_3: true);
			}
		}
	}

	private void B3pgpRUwrMt(MissileCandidateState P_0, Pet P_1)
	{
		if (P_0.BSEEtibsecE.Any((Candidate value) => value.ApcEmhiH7dh() > 0))
		{
			int[] array = P_0.BSEEtibsecE.Select((Candidate value) => (value.ApcEmhiH7dh() != 0) ? (250 - 5 * Math.Max(0, value.ApcEmhiH7dh() - 2)) : 0).Distinct().ToArray();
			P_0.YYHEtFTpm52 = (array.Contains(0) ? null : new AxeLimit(P_1, G9YgsKPanHU, (array.Length == 1) ? new int?(array[0]) : ((int?)null)));
		}
	}

	internal IEnumerable<ContinuationEffectNotice> JWTgpQsVCA5(uint P_0)
	{
		CallbackScope61_0 CS_0024_003C_003E8__locals2 = new CallbackScope61_0();
		CS_0024_003C_003E8__locals2.B0fEwndWeye = P_0;
		return PAsgsuBsKPc.Where((ContinuationEffectNotice notice) => notice.Round == CS_0024_003C_003E8__locals2.B0fEwndWeye);
	}

	private int d5JgpNbihAX(Pet P_0, Pet P_1, AxeLimit P_2)
	{
		if (P_2.Target == P_1 && G9YgsKPanHU > P_2.FU6Et5ZhYWi())
		{
			if (G9YgsKPanHU - P_2.FU6Et5ZhYWi() > 5)
			{
				return 0;
			}
			if (fNygp16kQox.GetValueOrDefault(P_0.resEmWaBocj()) == P_0.KHIEmBP994N() && Mbygpz0fTcB.GetValueOrDefault(P_0) > 0 && fNygp16kQox.GetValueOrDefault(P_1.resEmWaBocj()) == P_1.KHIEmBP994N() && Mbygpz0fTcB.GetValueOrDefault(P_1) > 0)
			{
				return (int)(G9YgsKPanHU - P_2.FU6Et5ZhYWi());
			}
		}
		return 0;
	}

	internal SkillCastEvent mQMgp2pwJbL(SkillCastEvent P_0)
	{
		if (P_0.SkillId != 3113 || P_0.SkillType != 5 || P_0.Round != G9YgsKPanHU)
		{
			return P_0;
		}
		if (!ThcgsESZAcf.TryGetValue(P_0.Order, out var value))
		{
			return P_0 with
			{
				ContinuationPhaseUnknown = true
			};
		}
		return P_0 with
		{
			ImplicitPhase = value,
			ImplicitContinuation = true,
			ContinuationPhaseUnknown = false,
			ContinuationKind = BroadcastContinuationKind.ImplicitSettlement
		};
	}

	public void ObserveRound(FightResult frame, CombatCatalog? catalog, Action<string>? trace = null, Func<AttackResInfo, int, bool>? confirmedImplicit = null)
	{
		(uint, List<SpiritState>)[] array = null;
		int num = 0;
		uint p_ = 0u;
		List<SpiritState>.Enumerator enumerator = default(List<SpiritState>.Enumerator);
		int num2 = 0;
		List<FightBlock>.Enumerator enumerator2 = default(List<FightBlock>.Enumerator);
		int value = 0;
		Pet[] array2 = null;
		Dictionary<Pet, MissileCandidateState>.ValueCollection.Enumerator enumerator3 = default(Dictionary<Pet, MissileCandidateState>.ValueCollection.Enumerator);
		while (true)
		{
			if (f9vgsoxrbSL)
			{
				goto IL_1100;
			}
			goto IL_110a;
			IL_110a:
			Begin();
			goto IL_1100;
			IL_1100:
			while (true)
			{
				IL_1100_2:
				if (frame.Round < G9YgsKPanHU || frame.Round < GjPgpT2cng3.Round)
				{
					return;
				}
				while (true)
				{
					IL_00c5:
					if (a6egpASwvoj.Count == 0)
					{
						goto IL_10de;
					}
					goto IL_00e0;
					IL_00e0:
					ThcgsESZAcf.Clear();
					PAsgsuBsKPc.Clear();
					while (true)
					{
						IL_00fb:
						if (frame.Round == G9YgsKPanHU)
						{
							goto IL_0158;
						}
						if (frame.Round <= G9YgsKPanHU + 1)
						{
							goto IL_0fd0;
						}
						goto IL_0f90;
						IL_0f6c:
						Pet key = array2[num];
						VcPgpffKw0Z.Remove(key);
						num++;
						goto IL_1056;
						IL_0f90:
						enumerator3 = a6egpASwvoj.Values.GetEnumerator();
						goto IL_0fa4;
						IL_0fa4:
						try
						{
							while (enumerator3.MoveNext())
							{
								uPcgplSfB9O(enumerator3.Current);
							}
						}
						finally
						{
							((IDisposable)enumerator3).Dispose();
						}
						goto IL_0fd0;
						IL_0fd0:
						iwhgpvFTKP1(frame.Round);
						goto IL_0fdf;
						IL_0fdf:
						G9YgsKPanHU = frame.Round;
						goto IL_0fed;
						IL_0fed:
						p9BgsbdOaLu.Clear();
						goto IL_0ffa;
						IL_0ffa:
						e7Ngsy3huev.Clear();
						goto IL_1007;
						IL_1007:
						CFjgsgtk0Lw.Clear();
						goto IL_1014;
						IL_1014:
						acigsHCNeYs.Clear();
						s0Mgs0XXEst.Clear();
						goto IL_102c;
						IL_102c:
						array2 = VcPgpffKw0Z.Keys.Where((Pet P_0) => VcPgpffKw0Z[P_0] < G9YgsKPanHU).ToArray();
						num = 0;
						goto IL_1056;
						IL_1056:
						if (num < array2.Length)
						{
							goto IL_0f6c;
						}
						goto IL_106a;
						IL_106a:
						array = new(uint, List<SpiritState>)[2]
						{
							(GjPgpT2cng3.MyUin, GjPgpT2cng3.MySpirits),
							(GjPgpT2cng3.RivalUin, GjPgpT2cng3.RivalSpirits)
						};
						goto IL_10b7;
						IL_10b7:
						num = 0;
						goto IL_10bb;
						IL_10bb:
						if (num >= array.Length)
						{
							goto IL_0158;
						}
						goto IL_0134;
						IL_0158:
						U23gs6af8u8 = frame.wi2gqyHa9Yj;
						goto IL_0166;
						IL_0134:
						(uint, List<SpiritState>) tuple = array[num];
						p_ = tuple.Item1;
						enumerator = tuple.Item2.GetEnumerator();
						int num3 = 2;
						goto IL_017c;
						IL_017c:
						int num4 = num3;
						while (true)
						{
							switch (num4)
							{
							case 16:
								break;
							case 18:
								goto IL_00c5;
							case 13:
								goto IL_00fb;
							case 8:
								goto IL_0134;
							case 9:
								goto IL_0166;
							case 2:
								try
								{
									while (enumerator.MoveNext())
									{
										SpiritState current3 = enumerator.Current;
										if (current3.Hp > 0 || current3.Died)
										{
											sflgpCS4U9Z(new Pet(p_, (byte)current3.Index), current3.Hp);
										}
									}
								}
								finally
								{
									((IDisposable)enumerator).Dispose();
								}
								goto case 3;
							case 0:
							case 6:
								return;
							case 23:
								try
								{
									while (enumerator2.MoveNext())
									{
										FightBlock current = enumerator2.Current;
										CallbackScope64_0 CS_0024_003C_003E8__locals45 = new CallbackScope64_0();
										if (!(current.Value is BuffAffect p_2))
										{
											object value2 = current.Value;
											CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8 = value2 as AttackResInfo;
											if (CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8 == null)
											{
												continue;
											}
											num2++;
											if (!e6ogpepOK0a(CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.OffenseId) || !p9BgsbdOaLu.Add(JsonSerializer.Serialize(CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8)))
											{
												continue;
											}
											Pet pet = new Pet(CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.OffenseId, CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.OffenseIndex);
											Pet pet2 = new Pet(CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.DefenseId, CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.DefenseIndex);
											if (CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillType == 2)
											{
												uint skillId = CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillId;
												if (skillId >= 1 && skillId <= 6)
												{
													GVhgpWi3Tpn(CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.OffenseId, (byte)CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillId);
												}
											}
											byte skillType = CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillType;
											bool flag = ((skillType == 1 || skillType == 5) ? true : false);
											bool flag2 = flag && MtIgpBdHf9m(CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8) && !CombatModel.t4ggvr3bS3v(CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8);
											int num5 = (((confirmedImplicit != null && confirmedImplicit(CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8, num2)) || CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillType == 5) ? 1 : 0);
											bool flag3 = (byte)num5 != 0;
											if (CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillType == 1 && CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillId != 0 && flag2 && !flag3 && !AJBgpiS8F6y(pet))
											{
												skillType = pet.KHIEmBP994N();
												if (skillType >= 1 && skillType <= 6)
												{
													SpiritState spiritState = k2sgpnMcmlF(pet);
													if (spiritState != null && spiritState.Id != 0 && acigsHCNeYs.Add(pet.resEmWaBocj()))
													{
														GVhgpWi3Tpn(pet.resEmWaBocj(), pet.KHIEmBP994N());
														if (e6ogpepOK0a(pet2.resEmWaBocj()) && pet2.resEmWaBocj() == zQ0gpFhfEjY(pet.resEmWaBocj()) && !AJBgpiS8F6y(pet2) && !acigsHCNeYs.Contains(pet2.resEmWaBocj()))
														{
															GVhgpWi3Tpn(pet2.resEmWaBocj(), pet2.KHIEmBP994N());
														}
													}
												}
											}
											int num6 = ((fNygp16kQox.GetValueOrDefault(pet.resEmWaBocj()) == pet.KHIEmBP994N() && !AJBgpiS8F6y(pet) && (!Mbygpz0fTcB.TryGetValue(pet, out value) || value > 0)) ? 1 : 0);
											bool flag4 = (byte)num6 != 0;
											CS_0024_003C_003E8__locals45.DxTEwVOEOM6 = flag2 && !flag3 && flag4 && CFjgsgtk0Lw.Add(pet);
											Pet pet3 = new Pet(zQ0gpFhfEjY(pet.resEmWaBocj()), fNygp16kQox.GetValueOrDefault(zQ0gpFhfEjY(pet.resEmWaBocj())));
											bool flag5 = !flag3 && flag4 && !CFjgsgtk0Lw.Contains(pet) && pet2 == pet3 && CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8 != null && CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillType == 1 && CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillId != 0 && CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.IsHurt && CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.AttackAffects.Count == 0;
											if (CS_0024_003C_003E8__locals45.DxTEwVOEOM6 || flag5)
											{
												AxeLimit axeLimit = a6egpASwvoj.GetValueOrDefault(pet3)?.YYHEtFTpm52;
												if ((object)axeLimit != null)
												{
													int num7 = d5JgpNbihAX(pet3, pet, axeLimit);
													if (num7 > 0)
													{
														PAsgsuBsKPc.Add(new ContinuationEffectNotice(G9YgsKPanHU, num2, pet3.resEmWaBocj(), pet3.KHIEmBP994N(), 3113u, num7));
													}
												}
											}
											MissileCandidateState missileCandidateState = YKIgpVpF3Zf(pet);
											if (CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8 != null && CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillType == 5 && CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillId == 3113 && !CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.IsMiss)
											{
												object obj = missileCandidateState?.YYHEtFTpm52;
												AxeLimit axeLimit2 = (AxeLimit)obj;
												if ((object)axeLimit2 != null)
												{
													int num8 = d5JgpNbihAX(pet, pet2, axeLimit2);
													if (num8 > 0)
													{
														ThcgsESZAcf[num2] = num8;
													}
												}
											}
											int value3;
											bool? flag6 = (Mbygpz0fTcB.TryGetValue(pet3, out value3) ? new bool?(value3 > 0) : ((bool?)null));
											bool? flag7 = flag6;
											int num9 = ((flag2 && flag4 && missileCandidateState != null && ((CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillId != 3113) | CS_0024_003C_003E8__locals45.DxTEwVOEOM6)) ? (s0Mgs0XXEst.Add((pet, CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillId)) ? 1 : 0) : 0);
											bool flag8 = (byte)num9 != 0;
											if (flag8)
											{
												if (((CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillId == 3112) & CS_0024_003C_003E8__locals45.DxTEwVOEOM6) && !CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.IsMiss)
												{
													missileCandidateState.qCwEt74UWjs = frame.Round + 5;
													missileCandidateState.e1VEtnWS45Q = true;
												}
												if (CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillId == 3113 && !CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.IsMiss && flag7 == true && pet3 == pet2)
												{
													B3pgpRUwrMt(missileCandidateState, pet3);
												}
												missileCandidateState.BSEEtibsecE = missileCandidateState.BSEEtibsecE.SelectMany((Candidate pJKD9EEmtB8XSpKWvYOr) => NbMgpZMIuah(pJKD9EEmtB8XSpKWvYOr, CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillId, CS_0024_003C_003E8__locals45.DxTEwVOEOM6, !CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.IsMiss)).ToHashSet();
											}
											foreach (AttackAffect attackAffect in CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.AttackAffects)
											{
												jargpXwdBEx(attackAffect);
												sCsgptD6hcQ(CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8, attackAffect, frame.Round);
											}
											if (!(flag8 & CS_0024_003C_003E8__locals45.DxTEwVOEOM6) || missileCandidateState == null)
											{
												continue;
											}
											bool? xM4EwIWPWtv = a5LgpUnvef8(pet, missileCandidateState, frame.Round);
											int value4;
											bool? oxxEwWcFIbu = ((flag7 == false) ? new bool?(false) : ((!Mbygpz0fTcB.TryGetValue(pet3, out value4)) ? ((bool?)null) : ((value4 > 0) ? new bool?(false) : flag7)));
											if (xM4EwIWPWtv != false && oxxEwWcFIbu != false)
											{
												missileCandidateState.BSEEtibsecE = missileCandidateState.BSEEtibsecE.SelectMany(delegate(Candidate candidate2)
												{
													Candidate candidate = candidate2;
													candidate.HY9EmXHpe22(Math.Min(30, candidate2.ApcEmhiH7dh() + 6));
													candidate.QwQEmNFgFw7(Math.Min(3, candidate2.q3OEmQ9l6kY() + 1));
													Candidate candidate3 = candidate;
													return (xM4EwIWPWtv == true && oxxEwWcFIbu == true) ? new Candidate[1] { candidate3 } : new Candidate[2] { candidate2, candidate3 };
												}).ToHashSet();
											}
											trace?.Invoke($"garuru round={frame.Round} index={pet.KHIEmBP994N()} skill={CS_0024_003C_003E8__locals45.lo8Ew3tAJQ8.SkillId} candidates={missileCandidateState.BSEEtibsecE.Count}");
										}
										else
										{
											wZXgphH8bZn(p_2);
										}
									}
								}
								finally
								{
									((IDisposable)enumerator2).Dispose();
								}
								l5ugppFU474();
								return;
							case 3:
								num++;
								goto IL_10bb;
							case 1013:
								continue;
							case 14:
								goto IL_0f6c;
							case 10:
								goto IL_0f90;
							case 12:
								goto IL_0fa4;
							case 17:
								goto IL_0fd0;
							case 20:
								goto IL_0fdf;
							case 1:
								goto IL_0fed;
							case 5:
								goto IL_0ffa;
							case 21:
								goto IL_1007;
							case 25:
								goto IL_1014;
							case 19:
								goto IL_102c;
							case 22:
							case 32:
								goto IL_1056;
							case 11:
								goto IL_106a;
							case 4:
								goto IL_10b7;
							default:
								goto IL_10de;
							case 24:
								goto IL_1100_2;
							case 15:
								goto IL_110a;
							}
							break;
						}
						break;
						IL_0166:
						num2 = 0;
						enumerator2 = frame.Blocks.GetEnumerator();
						num3 = 23;
						goto IL_017c;
					}
					break;
					IL_10de:
					if (!YDTgp3ngrsP())
					{
						return;
					}
					goto IL_00e0;
				}
				break;
			}
		}
	}

	public Readout? Read(uint uid, byte index)
	{
		if (!a6egpASwvoj.TryGetValue(new Pet(uid, index), out var value) || value.BSEEtibsecE.Count == 0)
		{
			return null;
		}
		return new Readout(value.BSEEtibsecE.Min((Candidate pJKD9EEmtB8XSpKWvYOr) => pJKD9EEmtB8XSpKWvYOr.ApcEmhiH7dh()), value.BSEEtibsecE.Max((Candidate pJKD9EEmtB8XSpKWvYOr) => pJKD9EEmtB8XSpKWvYOr.ApcEmhiH7dh()), value.BSEEtibsecE.Min((Candidate pJKD9EEmtB8XSpKWvYOr) => pJKD9EEmtB8XSpKWvYOr.q3OEmQ9l6kY()), value.BSEEtibsecE.Max((Candidate pJKD9EEmtB8XSpKWvYOr) => pJKD9EEmtB8XSpKWvYOr.q3OEmQ9l6kY()), value.BSEEtibsecE.Min((Candidate pJKD9EEmtB8XSpKWvYOr) => pJKD9EEmtB8XSpKWvYOr.KckEm9Qb5Bq()), value.BSEEtibsecE.Max((Candidate pJKD9EEmtB8XSpKWvYOr) => pJKD9EEmtB8XSpKWvYOr.KckEm9Qb5Bq()), value.mquEtaC7Rys, value.BSEEtibsecE.Min((Candidate pJKD9EEmtB8XSpKWvYOr) => pJKD9EEmtB8XSpKWvYOr.tKyEmsqQoo2()), value.BSEEtibsecE.Max((Candidate pJKD9EEmtB8XSpKWvYOr) => pJKD9EEmtB8XSpKWvYOr.tKyEmsqQoo2()));
	}

	internal int D6Agp9Uj8WS(uint P_0)
	{
		return fNygp16kQox.GetValueOrDefault(P_0);
	}

	private void Bc8gpkPyXcG()
	{
		foreach (SpiritState item in GjPgpT2cng3.MySpirits.Concat(GjPgpT2cng3.RivalSpirits))
		{
			item.TalentDisplayMarks.Remove("garuru/self");
			item.TalentDisplayMarks.Remove("garuru/axe-limit");
		}
	}

	public void RefreshDisplay()
	{
		l5ugppFU474();
	}

	private void l5ugppFU474()
	{
		if (a6egpASwvoj.Count == 0)
		{
			return;
		}
		Bc8gpkPyXcG();
		foreach (KeyValuePair<Pet, MissileCandidateState> item in a6egpASwvoj)
		{
			item.Deconstruct(out var key, out var value);
			Pet p_ = key;
			MissileCandidateState missileCandidateState = value;
			SpiritState spiritState = k2sgpnMcmlF(p_);
			if (spiritState == null || missileCandidateState.BSEEtibsecE.Count == 0)
			{
				continue;
			}
			string text = PetSlotListFormatter.tXVgCTWAK91(missileCandidateState.BSEEtibsecE.Select((Candidate candidate) => candidate.ApcEmhiH7dh()), 30);
			string text2 = PetSlotListFormatter.tXVgCTWAK91(missileCandidateState.BSEEtibsecE.Select((Candidate candidate) => candidate.q3OEmQ9l6kY()), 3);
			string text3 = $"导弹：{text}\n加鲁鲁战斧导弹：{text2}\n按已观察技能与友情规则推断，两类资源全局保留；多值为候选。\n主动使用技能耗弹累计余数：{PetSlotListFormatter.gKtgCpeKWUS(missileCandidateState.BSEEtibsecE.Select((Candidate candidate) => candidate.KckEm9Qb5Bq()))}/7；异常免疫消耗不计入兑换。" + "\n觉醒友情时首次上场30导弹/1战斧，场下每回合补3导弹。战斧命中耗2导弹及已有的1战斧，主动耗弹每累计7层在技能结算后兑换。冷库按2/4/6循环，仍有弹再耗2。\n守护6回合内主动技能结算后对手精力为0才补6导弹/1战斧。异常免疫回合内不耗弹；一般免疫回执不足以确认友情扣5，只保留候选。";
			if (!missileCandidateState.mquEtaC7Rys)
			{
				text3 += "\n历史不完整：不伪造精确资源；零弹时冷库使用次数推进亦保留候选。";
			}
			if (missileCandidateState.BSEEtibsecE.All((Candidate candidate) => !candidate.qQ9EtbaAhBX()))
			{
				text3 += "\n未觉醒友情：不套初始资源、场下补弹、主动兑换或异常扣弹；守护技能授予独立生效。";
			}
			else if (missileCandidateState.BSEEtibsecE.Any((Candidate candidate) => !candidate.qQ9EtbaAhBX()))
			{
				text3 += "\n友情血脉未公开：候选包含未觉醒情况。";
			}
			spiritState.TalentDisplayMarks["garuru/self"] = new TalentDisplayMark("garuru_missiles", text3, null, HoverOnly: true, "导弹" + text + " · 战斧" + text2);
			AxeLimit yYHEtFTpm = missileCandidateState.YYHEtFTpm52;
			if ((object)yYHEtFTpm == null)
			{
				continue;
			}
			int? num = yYHEtFTpm.TUUEtObX2t6();
			if (!num.HasValue)
			{
				continue;
			}
			int valueOrDefault = num.GetValueOrDefault();
			if (Math.Max(G9YgsKPanHU, QCPgsG0xaSh) <= yYHEtFTpm.FU6Et5ZhYWi() + 5 && !spiritState.Died)
			{
				SpiritState spiritState2 = k2sgpnMcmlF(yYHEtFTpm.Target);
				if (spiritState2 != null && !spiritState2.Died)
				{
					spiritState2.TalentDisplayMarks["garuru/axe-limit"] = new TalentDisplayMark("garuru_missiles", $"加鲁鲁战斧：本宠每次造成的威力伤害上限为{valueOrDefault}点，任一方换下即解除。", null, HoverOnly: true, $"限伤：{valueOrDefault}")
					{
						Origin = MarkOrigin.Enemy
					};
				}
			}
		}
	}

	[CompilerGenerated]
	private bool yD9gps4scdj(Pet P_0)
	{
		return VcPgpffKw0Z[P_0] < G9YgsKPanHU;
	}

	static GaruruMissileMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
