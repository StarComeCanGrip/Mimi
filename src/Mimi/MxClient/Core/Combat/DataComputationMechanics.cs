using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class DataComputationMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint VQ4EiNirv8i = P_0;

		[CompilerGenerated]
		private byte sqAEi2459PL = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint KlqEiwHGgRF()
		{
			return VQ4EiNirv8i;
		}

		[SpecialName]
		[CompilerGenerated]
		public void dWrEiCZqbp1(uint P_0)
		{
			VQ4EiNirv8i = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte pf8EiXer9sA()
		{
			return sqAEi2459PL;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ApSEiRPk99q(byte P_0)
		{
			sqAEi2459PL = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (qpsEim5iubJ(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool qpsEim5iubJ(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(KlqEiwHGgRF().ToString());
			P_0.Append(", Index = ");
			P_0.Append(pf8EiXer9sA().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(VQ4EiNirv8i) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(sqAEi2459PL);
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
			if (EqualityComparer<uint>.Default.Equals(VQ4EiNirv8i, P_0.VQ4EiNirv8i))
			{
				return EqualityComparer<byte>.Default.Equals(sqAEi2459PL, P_0.sqAEi2459PL);
			}
			return false;
		}

		[CompilerGenerated]
		public void kZ6Eitk6YrS(out uint P_0, out byte P_1)
		{
			P_0 = KlqEiwHGgRF();
			P_1 = pf8EiXer9sA();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Plan(byte P_0, byte P_1, bool P_2, bool P_3, byte P_4, byte P_5, byte P_6) : IEquatable<Plan>
	{
		[CompilerGenerated]
		private byte s4MEFcYkiLE = P_0;

		[CompilerGenerated]
		private byte wnYEFrLuvU7 = P_1;

		[CompilerGenerated]
		private bool t0jEF5Qq1rN = P_2;

		[CompilerGenerated]
		private bool qyyEFLebkam = P_3;

		[CompilerGenerated]
		private byte kTjEF8f6Nb7 = P_4;

		[CompilerGenerated]
		private byte FJJEFOb2YUb = P_5;

		[CompilerGenerated]
		private byte TAcEFDWIeXY = P_6;

		[SpecialName]
		[CompilerGenerated]
		public byte b0YEisPiPaj()
		{
			return s4MEFcYkiLE;
		}

		[SpecialName]
		[CompilerGenerated]
		public void U09EiT1148c(byte P_0)
		{
			s4MEFcYkiLE = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte FZsEi1VbqtV()
		{
			return wnYEFrLuvU7;
		}

		[SpecialName]
		[CompilerGenerated]
		public void DNbEifAeAix(byte P_0)
		{
			wnYEFrLuvU7 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool JtwEFbUVF2j()
		{
			return t0jEF5Qq1rN;
		}

		[SpecialName]
		[CompilerGenerated]
		public void zp8EFy5NKdn(bool P_0)
		{
			t0jEF5Qq1rN = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool cm2EFHq7Qdw()
		{
			return qyyEFLebkam;
		}

		[SpecialName]
		[CompilerGenerated]
		public void VAiEF0iFpBw(bool P_0)
		{
			qyyEFLebkam = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte wGZEFuF0ZpW()
		{
			return kTjEF8f6Nb7;
		}

		[SpecialName]
		[CompilerGenerated]
		public void iDpEFKb1SN7(byte P_0)
		{
			kTjEF8f6Nb7 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte a3pEFGOvh5w()
		{
			return FJJEFOb2YUb;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Vy6EF6wJKdo(byte P_0)
		{
			FJJEFOb2YUb = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte TPHEFMOsWgr()
		{
			return TAcEFDWIeXY;
		}

		[SpecialName]
		[CompilerGenerated]
		public void VuGEFSt9XfT(byte P_0)
		{
			TAcEFDWIeXY = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Plan");
			stringBuilder.Append(" { ");
			if (WewEikKERnv(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool WewEikKERnv(StringBuilder P_0)
		{
			P_0.Append("Mode = ");
			P_0.Append(b0YEisPiPaj().ToString());
			P_0.Append(", Count = ");
			P_0.Append(FZsEi1VbqtV().ToString());
			P_0.Append(", Universal = ");
			P_0.Append(JtwEFbUVF2j().ToString());
			P_0.Append(", Enhanced = ");
			P_0.Append(cm2EFHq7Qdw().ToString());
			P_0.Append(", IterateLeft = ");
			P_0.Append(wGZEFuF0ZpW().ToString());
			P_0.Append(", StructureLeft = ");
			P_0.Append(a3pEFGOvh5w().ToString());
			P_0.Append(", OptimizeLeft = ");
			P_0.Append(TPHEFMOsWgr().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Plan P_0, Plan P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Plan P_0, Plan P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((((EqualityComparer<byte>.Default.GetHashCode(s4MEFcYkiLE) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(wnYEFrLuvU7)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(t0jEF5Qq1rN)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(qyyEFLebkam)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(kTjEF8f6Nb7)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(FJJEFOb2YUb)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(TAcEFDWIeXY);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Plan)
			{
				return Equals((Plan)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Plan P_0)
		{
			if (EqualityComparer<byte>.Default.Equals(s4MEFcYkiLE, P_0.s4MEFcYkiLE) && EqualityComparer<byte>.Default.Equals(wnYEFrLuvU7, P_0.wnYEFrLuvU7) && EqualityComparer<bool>.Default.Equals(t0jEF5Qq1rN, P_0.t0jEF5Qq1rN) && EqualityComparer<bool>.Default.Equals(qyyEFLebkam, P_0.qyyEFLebkam) && EqualityComparer<byte>.Default.Equals(kTjEF8f6Nb7, P_0.kTjEF8f6Nb7) && EqualityComparer<byte>.Default.Equals(FJJEFOb2YUb, P_0.FJJEFOb2YUb))
			{
				return EqualityComparer<byte>.Default.Equals(TAcEFDWIeXY, P_0.TAcEFDWIeXY);
			}
			return false;
		}

		[CompilerGenerated]
		public void XaYEip4Obc0(out byte P_0, out byte P_1, out bool P_2, out bool P_3, out byte P_4, out byte P_5, out byte P_6)
		{
			P_0 = b0YEisPiPaj();
			P_1 = FZsEi1VbqtV();
			P_2 = JtwEFbUVF2j();
			P_3 = cm2EFHq7Qdw();
			P_4 = wGZEFuF0ZpW();
			P_5 = a3pEFGOvh5w();
			P_6 = TPHEFMOsWgr();
		}

		static Plan()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ComputationCandidateState
	{
		public uint qcaEFdpmqh1;

		public HashSet<Plan> Xp0EFYYmpu3;

		public HashSet<int> m7TEF4Jw0iK;

		public int F4hEFeArbaX;

		public bool NxsEFiVn7Mt;

		public bool N0ZEFF7eGjO;

		public bool EATEF7aEBmS;

		public string SRqEFncIR7Z;

		public ComputationCandidateState()
		{
			Xp0EFYYmpu3 = new HashSet<Plan>();
			m7TEF4Jw0iK = new HashSet<int> { 0 };
			SRqEFncIR7Z = "";
		}

		static ComputationCandidateState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class OwnEvidence : IEquatable<OwnEvidence>
	{
		[CompilerGenerated]
		private ushort QDMEFCj07Cf;

		[CompilerGenerated]
		private ushort iTbEFhFsLcJ;

		[CompilerGenerated]
		private byte[] APJEFXNxlx7;

		[CompilerGenerated]
		private Type rhaEFW6pMFX
		{
			[CompilerGenerated]
			get
			{
				return typeof(OwnEvidence);
			}
		}

		public OwnEvidence(ushort P_0, ushort P_1, byte[] P_2)
		{
			QDMEFCj07Cf = P_0;
			iTbEFhFsLcJ = P_1;
			APJEFXNxlx7 = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public ushort hH8EFq1WBBf()
		{
			return QDMEFCj07Cf;
		}

		[SpecialName]
		[CompilerGenerated]
		public void qgVEFvKoIlP(ushort P_0)
		{
			QDMEFCj07Cf = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public ushort YZlEFj9jdoD()
		{
			return iTbEFhFsLcJ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R6dEFZ8Cx00(ushort P_0)
		{
			iTbEFhFsLcJ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte[] rXBEFm6ryqD()
		{
			return APJEFXNxlx7;
		}

		[SpecialName]
		[CompilerGenerated]
		public void P82EFtolyaI(byte[] P_0)
		{
			APJEFXNxlx7 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OwnEvidence");
			stringBuilder.Append(" { ");
			if (HiaEF3gGt8s(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool HiaEF3gGt8s(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Attack = ");
			P_0.Append(hH8EFq1WBBf().ToString());
			P_0.Append(", Magic = ");
			P_0.Append(YZlEFj9jdoD().ToString());
			P_0.Append(", Efforts = ");
			P_0.Append(rXBEFm6ryqD());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(OwnEvidence? P_0, OwnEvidence? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(OwnEvidence? P_0, OwnEvidence? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(rhaEFW6pMFX) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(QDMEFCj07Cf)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(iTbEFhFsLcJ)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(APJEFXNxlx7);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as OwnEvidence);
		}

		[CompilerGenerated]
		public bool Equals(OwnEvidence? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && rhaEFW6pMFX == P_0.rhaEFW6pMFX && EqualityComparer<ushort>.Default.Equals(QDMEFCj07Cf, P_0.QDMEFCj07Cf) && EqualityComparer<ushort>.Default.Equals(iTbEFhFsLcJ, P_0.iTbEFhFsLcJ))
				{
					return EqualityComparer<byte[]>.Default.Equals(APJEFXNxlx7, P_0.APJEFXNxlx7);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public OwnEvidence BklEFVICAAn()
		{
			return new OwnEvidence(this);
		}

		[CompilerGenerated]
		private OwnEvidence(OwnEvidence P_0)
		{
			QDMEFCj07Cf = P_0.QDMEFCj07Cf;
			iTbEFhFsLcJ = P_0.iTbEFhFsLcJ;
			APJEFXNxlx7 = P_0.APJEFXNxlx7;
		}

		[CompilerGenerated]
		public void dIPEFlL6RPj(out ushort P_0, out ushort P_1, out byte[] P_2)
		{
			P_0 = hH8EFq1WBBf();
			P_1 = YZlEFj9jdoD();
			P_2 = rXBEFm6ryqD();
		}

		static OwnEvidence()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ComputationObservation
	{
		public int J5IEFQFlV2b;

		public int WkPEFNItge3;

		public byte? fafEF2q4Wag;

		static ComputationObservation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Healing(int P_0, int P_1, int P_2) : IEquatable<Healing>
	{
		[CompilerGenerated]
		private int NlvE7H4hcrV = P_0;

		[CompilerGenerated]
		private int Rq5E70J9xVB = P_1;

		[CompilerGenerated]
		private int bDOE7EhY285 = P_2;

		[SpecialName]
		[CompilerGenerated]
		public int fPXEFs1wPPD()
		{
			return NlvE7H4hcrV;
		}

		[SpecialName]
		[CompilerGenerated]
		public void aPGEFTWuG5D(int P_0)
		{
			NlvE7H4hcrV = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int aoFEF12w7ug()
		{
			return Rq5E70J9xVB;
		}

		[SpecialName]
		[CompilerGenerated]
		public void qBREFfrYtov(int P_0)
		{
			Rq5E70J9xVB = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int aPtE7bLBKYT()
		{
			return bDOE7EhY285;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Uy9E7yaMfDP(int P_0)
		{
			bDOE7EhY285 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Healing");
			stringBuilder.Append(" { ");
			if (I2REFkOKEe7(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool I2REFkOKEe7(StringBuilder P_0)
		{
			P_0.Append("Amount = ");
			P_0.Append(fPXEFs1wPPD().ToString());
			P_0.Append(", Percent = ");
			P_0.Append(aoFEF12w7ug().ToString());
			P_0.Append(", Flat = ");
			P_0.Append(aPtE7bLBKYT().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Healing P_0, Healing P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Healing P_0, Healing P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<int>.Default.GetHashCode(NlvE7H4hcrV) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Rq5E70J9xVB)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(bDOE7EhY285);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Healing)
			{
				return Equals((Healing)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Healing P_0)
		{
			if (EqualityComparer<int>.Default.Equals(NlvE7H4hcrV, P_0.NlvE7H4hcrV) && EqualityComparer<int>.Default.Equals(Rq5E70J9xVB, P_0.Rq5E70J9xVB))
			{
				return EqualityComparer<int>.Default.Equals(bDOE7EhY285, P_0.bDOE7EhY285);
			}
			return false;
		}

		[CompilerGenerated]
		public void tBtEFpTGY6j(out int P_0, out int P_1, out int P_2)
		{
			P_0 = fPXEFs1wPPD();
			P_1 = aoFEF12w7ug();
			P_2 = aPtE7bLBKYT();
		}

		static Healing()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope35_0
	{
		public SpiritState m3mE71FBMcb;

		static CallbackScope35_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope35_1
	{
		public HashSet<byte> pFEE7zjUSUa;

		static CallbackScope35_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope46_0
	{
		public uint qAvEnyn5EiO;

		static CallbackScope46_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope47_0
	{
		public FightResult m4iEn0ObNvQ;

		static CallbackScope47_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope47_1
	{
		public Plan qJnEnK9fgFo;

		static CallbackScope47_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope47_2
	{
		public AttackResInfo QmTEnG6CId6;

		static CallbackScope47_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope48_0
	{
		public AttackResInfo gDOEnMvfQ6i;

		public int kjZEnSC2Ood;

		public Pet UaGEnxRIGMu;

		static CallbackScope48_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope50_0
	{
		public HashSet<int> mkbEnrDYRYb;

		static CallbackScope50_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_0
	{
		public uint mDFEnLoX9xe;

		static CallbackScope55_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope58_0
	{
		public ComputationCandidateState dx3EnOd0Iog;

		static CallbackScope58_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope65_0
	{
		public string[] KUWEnJwCB6E;

		static CallbackScope65_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint Species = 3409u;

	public const ushort Talent = 128;

	public const uint Thought = 3915u;

	public const uint Load = 3916u;

	public const uint Iterate = 3917u;

	public const uint Structure = 3918u;

	public const uint Optimize = 3919u;

	private readonly CombatModel AkggRSgL27G;

	private readonly Dictionary<Pet, ComputationCandidateState> cs2gRxE1n18;

	private readonly Dictionary<byte, OwnEvidence> NONgRcWEHQt;

	private readonly Dictionary<uint, byte> NBYgRrJJ8St;

	private readonly Dictionary<uint, AttackResInfo> kM4gR5CiWkH;

	private readonly HashSet<uint> AfdgRL4wFJu;

	private readonly HashSet<string> LyOgR877osu;

	private readonly HashSet<(uint, byte, uint, byte, byte, uint)> PIKgROneM0a;

	private readonly Dictionary<uint, (byte, byte, uint)> AqAgRDTpOqe;

	private readonly Dictionary<Pet, uint> Rm5gRJsfgYa;

	private readonly HashSet<(Pet, uint)> OsEgRd8Leh0;

	private readonly HashSet<(Pet, uint)> NbjgRY4Lvp8;

	private readonly HashSet<string> Vi2gR4ODpMM;

	private readonly Dictionary<Pet, ComputationObservation> lbvgRe5bq5j;

	private bool PE2gRiB4UKX;

	private uint gthgRFkQuHn;

	private uint n0qgR7r7JhD;

	public DataComputationMechanics(CombatModel model)
	{
		cs2gRxE1n18 = new Dictionary<Pet, ComputationCandidateState>();
		NONgRcWEHQt = new Dictionary<byte, OwnEvidence>();
		NBYgRrJJ8St = new Dictionary<uint, byte>();
		kM4gR5CiWkH = new Dictionary<uint, AttackResInfo>();
		AfdgRL4wFJu = new HashSet<uint>();
		LyOgR877osu = new HashSet<string>(StringComparer.Ordinal);
		PIKgROneM0a = new HashSet<(uint, byte, uint, byte, byte, uint)>();
		AqAgRDTpOqe = new Dictionary<uint, (byte, byte, uint)>();
		Rm5gRJsfgYa = new Dictionary<Pet, uint>();
		OsEgRd8Leh0 = new HashSet<(Pet, uint)>();
		NbjgRY4Lvp8 = new HashSet<(Pet, uint)>();
		Vi2gR4ODpMM = new HashSet<string>(StringComparer.Ordinal);
		lbvgRe5bq5j = new Dictionary<Pet, ComputationObservation>();
		AkggRSgL27G = model;
	}

	public void Reset()
	{
		foreach (SpiritState item in AkggRSgL27G.MySpirits.Concat(AkggRSgL27G.RivalSpirits))
		{
			item.TalentDisplayMarks.Remove("computation/self");
		}
		cs2gRxE1n18.Clear();
		NONgRcWEHQt.Clear();
		NBYgRrJJ8St.Clear();
		kM4gR5CiWkH.Clear();
		AfdgRL4wFJu.Clear();
		LyOgR877osu.Clear();
		PIKgROneM0a.Clear();
		AqAgRDTpOqe.Clear();
		Rm5gRJsfgYa.Clear();
		OsEgRd8Leh0.Clear();
		NbjgRY4Lvp8.Clear();
		Vi2gR4ODpMM.Clear();
		lbvgRe5bq5j.Clear();
		gthgRFkQuHn = (n0qgR7r7JhD = 0u);
		PE2gRiB4UKX = false;
	}

	public void Begin()
	{
		PE2gRiB4UKX = true;
		NBYgRrJJ8St[AkggRSgL27G.MyUin] = (byte)AkggRSgL27G.MyActiveIndex;
		NBYgRrJJ8St[AkggRSgL27G.RivalUin] = (byte)AkggRSgL27G.RivalActiveIndex;
		Ig4gRuuwtrO();
	}

	public void SetOwnEvidence(uint account, IReadOnlyList<TeamPet> team, long observedAtMs, long nowMs)
	{
		OwnBattlePanelEvidence.Capture(AkggRSgL27G, account, team, observedAtMs, nowMs);
		NONgRcWEHQt.Clear();
		if (account != 0 && account == AkggRSgL27G.MyUin && observedAtMs > 0 && nowMs >= observedAtMs && nowMs - observedAtMs <= 300000)
		{
			using (List<SpiritState>.Enumerator enumerator = AkggRSgL27G.MySpirits.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CallbackScope35_0 CS_0024_003C_003E8__locals14 = new CallbackScope35_0();
					CS_0024_003C_003E8__locals14.m3mE71FBMcb = enumerator.Current;
					bool flag = !DnagXhKBSYh(CS_0024_003C_003E8__locals14.m3mE71FBMcb);
					if (!flag)
					{
						int index = CS_0024_003C_003E8__locals14.m3mE71FBMcb.Index;
						bool flag2 = ((index < 1 || index > 6) ? true : false);
						flag = flag2;
					}
					if (flag || CS_0024_003C_003E8__locals14.m3mE71FBMcb.Level == 0 || CS_0024_003C_003E8__locals14.m3mE71FBMcb.SkillIds.Any((ushort id) => id == 0) || AkggRSgL27G.MySpirits.Count((SpiritState s) => s.Id == CS_0024_003C_003E8__locals14.m3mE71FBMcb.Id) != 1)
					{
						continue;
					}
					TeamPet[] array = team.Where((TeamPet p) => p.Slot == CS_0024_003C_003E8__locals14.m3mE71FBMcb.Index && p.Species == CS_0024_003C_003E8__locals14.m3mE71FBMcb.Id && p.Level == CS_0024_003C_003E8__locals14.m3mE71FBMcb.Level).ToArray();
					if (array.Length != 1 || team.Count((TeamPet p) => p.Species == CS_0024_003C_003E8__locals14.m3mE71FBMcb.Id) != 1)
					{
						continue;
					}
					TeamPet teamPet = array[0];
					if (teamPet.CatchTime == 0 || teamPet.Skills.Count != 4 || !teamPet.Skills.Select((TeamSkill s) => s.Id).SequenceEqual(CS_0024_003C_003E8__locals14.m3mE71FBMcb.SkillIds) || teamPet.Efforts.Count != 6 || teamPet.Efforts.Sum((byte v) => v) > 510)
					{
						continue;
					}
					ushort? panelAttack = teamPet.PanelAttack;
					if (!panelAttack.HasValue)
					{
						continue;
					}
					ushort valueOrDefault = panelAttack.GetValueOrDefault();
					panelAttack = teamPet.PanelMagic;
					if (panelAttack.HasValue)
					{
						ushort valueOrDefault2 = panelAttack.GetValueOrDefault();
						if (valueOrDefault != 0 && valueOrDefault2 != 0)
						{
							NONgRcWEHQt[(byte)CS_0024_003C_003E8__locals14.m3mE71FBMcb.Index] = new OwnEvidence(valueOrDefault, valueOrDefault2, teamPet.Efforts.ToArray());
						}
					}
				}
			}
			foreach (KeyValuePair<Pet, ComputationCandidateState> item in cs2gRxE1n18.Where((KeyValuePair<Pet, ComputationCandidateState> P_0) => P_0.Key.KlqEiwHGgRF() == AkggRSgL27G.MyUin))
			{
				if (NONgRcWEHQt.TryGetValue(item.Key.pf8EiXer9sA(), out var value))
				{
					CallbackScope35_1 CS_0024_003C_003E8__locals15 = new CallbackScope35_1();
					CS_0024_003C_003E8__locals15.pFEE7zjUSUa = WEEgXQDiNL2(item.Key, tfdgXRcpYfh(item.Key), value).ToHashSet();
					HashSet<Plan> hashSet = item.Value.Xp0EFYYmpu3.Where((Plan p) => CS_0024_003C_003E8__locals15.pFEE7zjUSUa.Contains(p.b0YEisPiPaj())).ToHashSet();
					if (hashSet.Count > 0)
					{
						item.Value.Xp0EFYYmpu3 = hashSet;
					}
				}
			}
			Ig4gRuuwtrO();
		}
		else
		{
			Ig4gRuuwtrO();
		}
	}

	public void OnReplace(ReplaceSpirit change)
	{
		if (r9EgXXAOw2K(change.Id) && change.OldIndex != change.NewIndex)
		{
			if (!NBYgRrJJ8St.ContainsKey(change.Id))
			{
				NBYgRrJJ8St[change.Id] = change.OldIndex;
			}
			uint num = AkggRSgL27G.Round + 1;
			neLgX22DMbp(change.Id, change.NewIndex, num);
			AqAgRDTpOqe[change.Id] = (change.OldIndex, change.NewIndex, num);
			Ig4gRuuwtrO();
		}
	}

	public bool BeginDecision(uint round)
	{
		bool result = IpRgXpiBTOp(round);
		Ig4gRuuwtrO();
		return result;
	}

	private static bool DnagXhKBSYh(SpiritState P_0)
	{
		if (P_0.Id != 3409)
		{
			return P_0.TalentId == 128;
		}
		return true;
	}

	private bool r9EgXXAOw2K(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != AkggRSgL27G.MyUin)
			{
				return P_0 == AkggRSgL27G.RivalUin;
			}
			return true;
		}
		return false;
	}

	private SpiritState? tfdgXRcpYfh(Pet P_0)
	{
		if (P_0.KlqEiwHGgRF() != AkggRSgL27G.MyUin)
		{
			if (P_0.KlqEiwHGgRF() != AkggRSgL27G.RivalUin)
			{
				return null;
			}
			return BattleState.Find(AkggRSgL27G.RivalSpirits, P_0.pf8EiXer9sA());
		}
		return BattleState.Find(AkggRSgL27G.MySpirits, P_0.pf8EiXer9sA());
	}

	private IEnumerable<byte> WEEgXQDiNL2(Pet P_0, SpiritState P_1, OwnEvidence? evidence = null)
	{
		if ((P_1.TalentId != 0 && (P_1.TalentId != 128 || P_1.TalentLevel == 0)) || (P_1.TalentId == 0 && P_0.KlqEiwHGgRF() == AkggRSgL27G.MyUin))
		{
			return new byte[1];
		}
		if ((object)evidence == null)
		{
			object obj = ((P_0.KlqEiwHGgRF() == AkggRSgL27G.MyUin) ? NONgRcWEHQt.GetValueOrDefault(P_0.pf8EiXer9sA()) : null);
			evidence = (OwnEvidence)obj;
		}
		if ((object)evidence == null)
		{
			if (P_1.TalentId == 128)
			{
				return new byte[2] { 1, 2 };
			}
			return new byte[3] { 0, 1, 2 };
		}
		return new byte[1] { (byte)((evidence.hH8EFq1WBBf() >= evidence.YZlEFj9jdoD()) ? 1u : 2u) };
	}

	private ComputationCandidateState f91gXNuqfRR(Pet P_0, SpiritState P_1)
	{
		if (cs2gRxE1n18.TryGetValue(P_0, out var value) && value.qcaEFdpmqh1 == P_1.Id)
		{
			return value;
		}
		value = new ComputationCandidateState
		{
			qcaEFdpmqh1 = P_1.Id,
			NxsEFiVn7Mt = !PE2gRiB4UKX
		};
		foreach (byte item in WEEgXQDiNL2(P_0, P_1))
		{
			byte[] array = ((PE2gRiB4UKX || item == 0) ? new byte[1] : new byte[4] { 0, 1, 2, 3 });
			foreach (byte p_ in array)
			{
				value.Xp0EFYYmpu3.Add(new Plan(item, p_, P_2: false, P_3: false, 0, 0, 0));
			}
		}
		cs2gRxE1n18[P_0] = value;
		return value;
	}

	private void neLgX22DMbp(uint P_0, byte P_1, uint P_2)
	{
		bool flag = !r9EgXXAOw2K(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = tfdgXRcpYfh(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = NBYgRrJJ8St.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		if (valueOrDefault != 0)
		{
			Rm5gRJsfgYa[new Pet(P_0, valueOrDefault)] = P_2;
		}
		Rm5gRJsfgYa.Remove(new Pet(P_0, P_1));
		if (valueOrDefault != 0 && valueOrDefault != P_1 && cs2gRxE1n18.TryGetValue(new Pet(P_0, valueOrDefault), out var value))
		{
			HashSet<Plan> hashSet = value.Xp0EFYYmpu3.ToHashSet();
			foreach (Plan item2 in value.Xp0EFYYmpu3)
			{
				Plan item = item2;
				item.zp8EFy5NKdn(P_0: false);
				item.VAiEF0iFpBw(P_0: false);
				item.iDpEFKb1SN7(0);
				item.Vy6EF6wJKdo(0);
				item.VuGEFSt9XfT(0);
				hashSet.Add(item);
			}
			value.Xp0EFYYmpu3 = hashSet;
			value.m7TEF4Jw0iK = new HashSet<int> { 0 };
			value.F4hEFeArbaX = 0;
			value.EATEF7aEBmS = true;
		}
		NBYgRrJJ8St[P_0] = P_1;
	}

	private void atXgX9AMHC4(uint P_0, byte P_1, uint P_2)
	{
		if ((!AqAgRDTpOqe.TryGetValue(P_0, out var value) || value.Item3 < P_2 || NBYgRrJJ8St.GetValueOrDefault(P_0) != value.Item2 || P_1 != value.Item1) && (NBYgRrJJ8St.GetValueOrDefault(P_0) == P_1 || Rm5gRJsfgYa.GetValueOrDefault(new Pet(P_0, P_1)) < P_2))
		{
			neLgX22DMbp(P_0, P_1, P_2);
		}
	}

	private bool ECAgXkNycHW(AttackResInfo P_0, uint P_1)
	{
		if (P_0.SkillType != 2 && NBYgRrJJ8St.GetValueOrDefault(P_0.OffenseId) != P_0.OffenseIndex)
		{
			if (!Rm5gRJsfgYa.TryGetValue(new Pet(P_0.OffenseId, P_0.OffenseIndex), out var value) || value < P_1)
			{
				if (AqAgRDTpOqe.TryGetValue(P_0.OffenseId, out var value2) && value2.Item3 >= P_1)
				{
					return value2.Item1 == P_0.OffenseIndex;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private bool IpRgXpiBTOp(uint P_0)
	{
		CallbackScope46_0 CS_0024_003C_003E8__locals4 = new CallbackScope46_0();
		if (P_0 > n0qgR7r7JhD)
		{
			CS_0024_003C_003E8__locals4.qAvEnyn5EiO = ((n0qgR7r7JhD != 0) ? (P_0 - n0qgR7r7JhD) : 0u);
			n0qgR7r7JhD = P_0;
			bool flag = false;
			if (CS_0024_003C_003E8__locals4.qAvEnyn5EiO == 0)
			{
				return false;
			}
			foreach (ComputationCandidateState value in cs2gRxE1n18.Values)
			{
				HashSet<int> hashSet = value.m7TEF4Jw0iK.Select((int n) => Math.Max(0, n - (int)Math.Min(CS_0024_003C_003E8__locals4.qAvEnyn5EiO, 10u))).ToHashSet();
				flag |= !hashSet.SetEquals(value.m7TEF4Jw0iK);
				value.m7TEF4Jw0iK = hashSet;
				int num = Math.Max(0, value.F4hEFeArbaX - (int)Math.Min(CS_0024_003C_003E8__locals4.qAvEnyn5EiO, 10u));
				flag |= num != value.F4hEFeArbaX;
				value.F4hEFeArbaX = num;
			}
			return flag;
		}
		return false;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		CallbackScope47_0 CS_0024_003C_003E8__locals78 = new CallbackScope47_0();
		CS_0024_003C_003E8__locals78.m4iEn0ObNvQ = result;
		if ((cs2gRxE1n18.Count == 0 && !AkggRSgL27G.MySpirits.Any(DnagXhKBSYh) && !AkggRSgL27G.RivalSpirits.Any(DnagXhKBSYh)) || CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Round < AkggRSgL27G.Round || CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Round < gthgRFkQuHn)
		{
			return;
		}
		IpRgXpiBTOp(CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Round);
		if (CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Round != gthgRFkQuHn)
		{
			if (gthgRFkQuHn != 0 && CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Round > gthgRFkQuHn + 1)
			{
				foreach (ComputationCandidateState value5 in cs2gRxE1n18.Values)
				{
					value5.Xp0EFYYmpu3 = value5.Xp0EFYYmpu3.SelectMany(delegate(Plan p)
					{
						CallbackScope47_1 CS_0024_003C_003E8__locals80 = new CallbackScope47_1();
						CS_0024_003C_003E8__locals80.qJnEnK9fgFo = p;
						return Enumerable.Range(0, (CS_0024_003C_003E8__locals80.qJnEnK9fgFo.b0YEisPiPaj() == 0) ? 1 : 4).Select(delegate(int n)
						{
							Plan result2 = CS_0024_003C_003E8__locals80.qJnEnK9fgFo;
							result2.DNbEifAeAix((byte)n);
							return result2;
						});
					}).ToHashSet();
					value5.NxsEFiVn7Mt = true;
				}
			}
			gthgRFkQuHn = CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Round;
			kM4gR5CiWkH.Clear();
			AfdgRL4wFJu.Clear();
			LyOgR877osu.Clear();
			PIKgROneM0a.Clear();
			OsEgRd8Leh0.Clear();
			NbjgRY4Lvp8.Clear();
			Vi2gR4ODpMM.Clear();
			lbvgRe5bq5j.Clear();
			(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
			{
				(AkggRSgL27G.MyUin, AkggRSgL27G.MySpirits),
				(AkggRSgL27G.RivalUin, AkggRSgL27G.RivalSpirits)
			};
			for (int num = 0; num < array.Length; num++)
			{
				(uint, List<SpiritState>) tuple = array[num];
				var (p_, _) = tuple;
				foreach (SpiritState item in tuple.Item2)
				{
					lbvgRe5bq5j[new Pet(p_, (byte)item.Index)] = new ComputationObservation
					{
						J5IEFQFlV2b = item.Hp,
						WkPEFNItge3 = item.MaxHp,
						fafEF2q4Wag = item.HealingRate
					};
				}
			}
			Pet[] array2 = Rm5gRJsfgYa.Where(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair = p;
				return keyValuePair.Value < CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Round;
			}).Select(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair = p;
				return keyValuePair.Key;
			}).ToArray();
			Pet[] array3 = array2;
			foreach (Pet key in array3)
			{
				Rm5gRJsfgYa.Remove(key);
			}
		}
		Dictionary<AttackResInfo, Healing> dictionary = OM8gXsudSS9(CS_0024_003C_003E8__locals78.m4iEn0ObNvQ);
		foreach (AttackResInfo item2 in CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
		{
			if (!r9EgXXAOw2K(item2.OffenseId))
			{
				continue;
			}
			byte skillType = item2.SkillType;
			if (skillType >= 1 && skillType <= 4 && !ECAgXkNycHW(item2, CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Round) && !kM4gR5CiWkH.TryAdd(item2.OffenseId, item2))
			{
				AttackResInfo p_2 = kM4gR5CiWkH[item2.OffenseId];
				if (mGXgXfOAaS2(p_2, item2) && !XDQgX1FHV5u(p_2) && XDQgX1FHV5u(item2))
				{
					kM4gR5CiWkH[item2.OffenseId] = item2;
				}
			}
		}
		using (IEnumerator<AttackResInfo> enumerator4 = CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>().GetEnumerator())
		{
			Healing value = default(Healing);
			Healing value2 = default(Healing);
			while (enumerator4.MoveNext())
			{
				CallbackScope47_2 CS_0024_003C_003E8__locals79 = new CallbackScope47_2();
				CS_0024_003C_003E8__locals79.QmTEnG6CId6 = enumerator4.Current;
				if (!r9EgXXAOw2K(CS_0024_003C_003E8__locals79.QmTEnG6CId6.OffenseId) || !LyOgR877osu.Add(JsonSerializer.Serialize(CS_0024_003C_003E8__locals79.QmTEnG6CId6)))
				{
					continue;
				}
				byte skillType2 = CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillType;
				if (skillType2 >= 1 && skillType2 <= 4 && PIKgROneM0a.Add((CS_0024_003C_003E8__locals79.QmTEnG6CId6.OffenseId, CS_0024_003C_003E8__locals79.QmTEnG6CId6.OffenseIndex, CS_0024_003C_003E8__locals79.QmTEnG6CId6.DefenseId, CS_0024_003C_003E8__locals79.QmTEnG6CId6.DefenseIndex, CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillType, CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId)))
				{
					if (CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillType == 2)
					{
						uint skillId = CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId;
						if (skillId >= 1 && skillId <= 6)
						{
							neLgX22DMbp(CS_0024_003C_003E8__locals79.QmTEnG6CId6.OffenseId, (byte)CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId, CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Round);
							AqAgRDTpOqe.Remove(CS_0024_003C_003E8__locals79.QmTEnG6CId6.OffenseId);
						}
					}
					else
					{
						atXgX9AMHC4(CS_0024_003C_003E8__locals79.QmTEnG6CId6.OffenseId, CS_0024_003C_003E8__locals79.QmTEnG6CId6.OffenseIndex, CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Round);
					}
					if (r9EgXXAOw2K(CS_0024_003C_003E8__locals79.QmTEnG6CId6.DefenseId) && (CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillType == 2 || NBYgRrJJ8St.GetValueOrDefault(CS_0024_003C_003E8__locals79.QmTEnG6CId6.OffenseId) == CS_0024_003C_003E8__locals79.QmTEnG6CId6.OffenseIndex))
					{
						atXgX9AMHC4(CS_0024_003C_003E8__locals79.QmTEnG6CId6.DefenseId, CS_0024_003C_003E8__locals79.QmTEnG6CId6.DefenseIndex, CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Round);
					}
				}
				Pet pet = new Pet(CS_0024_003C_003E8__locals79.QmTEnG6CId6.OffenseId, CS_0024_003C_003E8__locals79.QmTEnG6CId6.OffenseIndex);
				SpiritState spiritState = tfdgXRcpYfh(pet);
				int num3 = ((spiritState == null || spiritState.Id == 0 || !DnagXhKBSYh(spiritState) || !XDQgX1FHV5u(CS_0024_003C_003E8__locals79.QmTEnG6CId6)) ? 1 : 0);
				bool flag = (byte)num3 != 0;
				if (!flag)
				{
					skillType2 = CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillType;
					bool flag2 = ((skillType2 == 1 || skillType2 == 5) ? true : false);
					flag = !flag2;
				}
				if (flag)
				{
					continue;
				}
				ComputationCandidateState computationCandidateState = f91gXNuqfRR(pet, spiritState);
				if (CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillType == 1 && !ECAgXkNycHW(CS_0024_003C_003E8__locals79.QmTEnG6CId6, CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Round) && kM4gR5CiWkH.TryGetValue(CS_0024_003C_003E8__locals79.QmTEnG6CId6.OffenseId, out var value3) && mGXgXfOAaS2(value3, CS_0024_003C_003E8__locals79.QmTEnG6CId6) && AfdgRL4wFJu.Add(CS_0024_003C_003E8__locals79.QmTEnG6CId6.OffenseId))
				{
					HashSet<Plan> xp0EFYYmpu = computationCandidateState.Xp0EFYYmpu3;
					if ((CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId == 3916 || !computationCandidateState.NxsEFiVn7Mt) && xp0EFYYmpu.All((Plan p) => !NA7gXz4BjAX(p, CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId)))
					{
						NbjgRY4Lvp8.Add((pet, CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId));
					}
					HashSet<Plan> hashSet = new HashSet<Plan>();
					foreach (Plan item3 in xp0EFYYmpu)
					{
						AddActionPlans(hashSet, item3, CS_0024_003C_003E8__locals79.QmTEnG6CId6, cat);
						if (NA7gXz4BjAX(item3, CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId))
						{
							hashSet.Add(qZwgRbU9lOF(item3, CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId));
							computationCandidateState.N0ZEFF7eGjO = true;
						}
					}
					computationCandidateState.Xp0EFYYmpu3 = hashSet;
					if (NbjgRY4Lvp8.Contains((pet, CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId)) && dictionary.TryGetValue(CS_0024_003C_003E8__locals79.QmTEnG6CId6, out value))
					{
						PU4gXAXNi05(pet, computationCandidateState, value);
					}
					if (CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId == 3915 && !CS_0024_003C_003E8__locals79.QmTEnG6CId6.IsMiss)
					{
						computationCandidateState.m7TEF4Jw0iK = A3ygRH3P7kU(pet, computationCandidateState);
						computationCandidateState.F4hEFeArbaX = 0;
					}
					if (CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId == 3916 && !CS_0024_003C_003E8__locals79.QmTEnG6CId6.IsMiss)
					{
						computationCandidateState.m7TEF4Jw0iK = computationCandidateState.m7TEF4Jw0iK.Select((int n) => Math.Max(0, n - 1)).ToHashSet();
					}
					OsEgRd8Leh0.Add((pet, CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId));
					trace?.Invoke($"data-computation round={CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Round} side={((pet.KlqEiwHGgRF() == AkggRSgL27G.MyUin) ? "my" : "rival")} index={pet.pf8EiXer9sA()} skill={CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId} candidates={computationCandidateState.Xp0EFYYmpu3.Count}");
				}
				else
				{
					if (CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillType == 1 && !ECAgXkNycHW(CS_0024_003C_003E8__locals79.QmTEnG6CId6, CS_0024_003C_003E8__locals78.m4iEn0ObNvQ.Round) && NbjgRY4Lvp8.Contains((pet, CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId)) && kM4gR5CiWkH.TryGetValue(CS_0024_003C_003E8__locals79.QmTEnG6CId6.OffenseId, out var value4) && mGXgXfOAaS2(value4, CS_0024_003C_003E8__locals79.QmTEnG6CId6) && dictionary.TryGetValue(CS_0024_003C_003E8__locals79.QmTEnG6CId6, out value2))
					{
						PU4gXAXNi05(pet, computationCandidateState, value2);
					}
					if (CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId == 3915 && !CS_0024_003C_003E8__locals79.QmTEnG6CId6.IsMiss && computationCandidateState.m7TEF4Jw0iK.SetEquals(new int[1] { 1 }) && CS_0024_003C_003E8__locals79.QmTEnG6CId6.AttackAffects.Any(delegate(AttackAffect af)
					{
						if (af.HpVar.HitTimes > 0 || (!af.IsPp && af.HpVar.HpV != 0) || af.BuffVars.Count > 0)
						{
							return true;
						}
						SpiritProps proVars = af.ProVars;
						int num4 = (((object)proVars != null && proVars.Pa == 0 && proVars.Pd == 0 && proVars.Ma == 0 && proVars.Md == 0 && proVars.Ve == 0 && proVars.Sp == 0 && proVars.Dp == 0 && proVars.Crit == 0) ? 1 : 0);
						return num4 == 0;
					}) && OsEgRd8Leh0.Add((pet, 3915u)))
					{
						computationCandidateState.F4hEFeArbaX = 2;
					}
					if (OsEgRd8Leh0.Add((pet, CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId)))
					{
						asxgRyBqxMK(computationCandidateState, CS_0024_003C_003E8__locals79.QmTEnG6CId6.SkillId);
					}
				}
			}
		}
		Ig4gRuuwtrO();
	}

	private Dictionary<AttackResInfo, Healing> OM8gXsudSS9(FightResult P_0)
	{
		Dictionary<AttackResInfo, Healing> dictionary = new Dictionary<AttackResInfo, Healing>();
		foreach (FightBlock block in P_0.Blocks)
		{
			CallbackScope48_0 CS_0024_003C_003E8__locals31 = new CallbackScope48_0();
			if (block.Value is BuffAffect buffAffect)
			{
				hjWgXTRykw9(buffAffect);
				BuffAffect other = buffAffect.Other;
				if (other != null)
				{
					hjWgXTRykw9(other);
				}
				continue;
			}
			object value = block.Value;
			CS_0024_003C_003E8__locals31.gDOEnMvfQ6i = value as AttackResInfo;
			if (CS_0024_003C_003E8__locals31.gDOEnMvfQ6i == null || !Vi2gR4ODpMM.Add("action/" + JsonSerializer.Serialize(CS_0024_003C_003E8__locals31.gDOEnMvfQ6i)))
			{
				continue;
			}
			CS_0024_003C_003E8__locals31.UaGEnxRIGMu = new Pet(CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.OffenseId, CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.OffenseIndex);
			CS_0024_003C_003E8__locals31.kjZEnSC2Ood = CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.AttackAffects.FindLastIndex((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.DefenseId && f.Index == CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.DefenseIndex && f.HpVar.HitTimes > 0 && f.HpVar.HpV < 0);
			(AttackAffect, int)[] array = (from x in CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.AttackAffects.Select((AttackAffect f, int index) => (f: f, index: index))
				where x.index > CS_0024_003C_003E8__locals31.kjZEnSC2Ood && x.f.Id == CS_0024_003C_003E8__locals31.UaGEnxRIGMu.KlqEiwHGgRF() && x.f.Index == CS_0024_003C_003E8__locals31.UaGEnxRIGMu.pf8EiXer9sA() && x.f.HpVar.HpV > 0 && (x.f.HpVar.HitTimes > 0 || !x.f.IsPp)
				select x).ToArray();
			bool flag = CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.SkillType == 1 && !CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.IsMiss;
			if (flag)
			{
				uint skillId = CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.SkillId;
				bool flag2 = skillId - 3916 <= 3;
				flag = flag2;
			}
			int num = ((flag && CS_0024_003C_003E8__locals31.kjZEnSC2Ood >= 0 && array.Length == 1) ? array[0].Item2 : (-1));
			for (int num2 = 0; num2 < CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.AttackAffects.Count; num2++)
			{
				AttackAffect attackAffect = CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.AttackAffects[num2];
				if (lbvgRe5bq5j.TryGetValue(new Pet(attackAffect.Id, attackAffect.Index), out var value2))
				{
					if (num2 == num && HealingAmountEstimator.HuGHogrRGe5(value2.J5IEFQFlV2b, value2.WkPEFNItge3, attackAffect.HpVar))
					{
						int? num3 = HealingAmountEstimator.csRHo0tnRyq(CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.MyDetreat, value2.fafEF2q4Wag);
						if (num3.HasValue)
						{
							int valueOrDefault = num3.GetValueOrDefault();
							if (!FlatHealingMechanics.ghcgk60Dmwl(AkggRSgL27G, P_0, CS_0024_003C_003E8__locals31.gDOEnMvfQ6i))
							{
								num3 = HealingAmountEstimator.qhFHoHdKlDT(tfdgXRcpYfh(CS_0024_003C_003E8__locals31.UaGEnxRIGMu), P_0, CS_0024_003C_003E8__locals31.gDOEnMvfQ6i);
								if (num3.HasValue)
								{
									int valueOrDefault2 = num3.GetValueOrDefault();
									dictionary[CS_0024_003C_003E8__locals31.gDOEnMvfQ6i] = new Healing(attackAffect.HpVar.HpV, valueOrDefault, valueOrDefault2);
								}
							}
						}
					}
					if (attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0))
					{
						value2.J5IEFQFlV2b = attackAffect.HpVar.HpLeft;
					}
				}
				if (!attackAffect.HasAllHp)
				{
					continue;
				}
				for (int num4 = 1; num4 <= Math.Min(6, attackAffect.AllSpiritsHp.Count); num4++)
				{
					if (lbvgRe5bq5j.TryGetValue(new Pet(attackAffect.Id, (byte)num4), out var value3))
					{
						value3.J5IEFQFlV2b = attackAffect.AllSpiritsHp[num4 - 1];
					}
				}
			}
			if (CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.SkillType != 2 && lbvgRe5bq5j.TryGetValue(CS_0024_003C_003E8__locals31.UaGEnxRIGMu, out var value4))
			{
				value4.fafEF2q4Wag = CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.MyDetreat;
			}
			if (lbvgRe5bq5j.TryGetValue(new Pet(CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.DefenseId, CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.DefenseIndex), out var value5))
			{
				value5.fafEF2q4Wag = CS_0024_003C_003E8__locals31.gDOEnMvfQ6i.OtherDetreat;
			}
		}
		return dictionary;
	}

	private void hjWgXTRykw9(BuffAffect P_0)
	{
		if (Vi2gR4ODpMM.Add("buff/" + JsonSerializer.Serialize(P_0)) && (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpV != 0) && lbvgRe5bq5j.TryGetValue(new Pet(P_0.Id, P_0.Index), out var value))
		{
			value.J5IEFQFlV2b = P_0.HpVar.HpLeft;
		}
	}

	private void PU4gXAXNi05(Pet P_0, ComputationCandidateState P_1, Healing P_2)
	{
		CallbackScope50_0 CS_0024_003C_003E8__locals3 = new CallbackScope50_0();
		OwnEvidence value;
		int[] array = ((P_0.KlqEiwHGgRF() == AkggRSgL27G.MyUin && NONgRcWEHQt.TryGetValue(P_0.pf8EiXer9sA(), out value)) ? new int[1] { (value.rXBEFm6ryqD()[5] >= 252) ? 80 : ((value.rXBEFm6ryqD()[5] >= 120) ? 40 : 0) } : new int[3] { 0, 40, 80 });
		CS_0024_003C_003E8__locals3.mkbEnrDYRYb = new HashSet<int>();
		int[] array2 = array;
		foreach (int p_ in array2)
		{
			(int, int)? tuple = HealingAmountEstimator.uw5HoEeNM5s(P_2.fPXEFs1wPPD(), 3, 1, p_, P_2.aoFEF12w7ug(), P_2.aPtE7bLBKYT());
			if (!tuple.HasValue)
			{
				continue;
			}
			(int, int) valueOrDefault = tuple.GetValueOrDefault();
			foreach (int item in Enumerable.Range(valueOrDefault.Item1, valueOrDefault.Item2 - valueOrDefault.Item1 + 1))
			{
				CS_0024_003C_003E8__locals3.mkbEnrDYRYb.Add(item);
			}
		}
		HashSet<Plan> hashSet = P_1.Xp0EFYYmpu3.Where((Plan p) => p.b0YEisPiPaj() != 0 && CS_0024_003C_003E8__locals3.mkbEnrDYRYb.Contains(p.FZsEi1VbqtV())).ToHashSet();
		if (hashSet.Count != 0)
		{
			P_1.Xp0EFYYmpu3 = hashSet;
			P_1.SRqEFncIR7Z = $"第{gthgRFkQuHn}回合威力结算后血脉回复{P_2.fPXEFs1wPPD()}，回复系数{P_2.aoFEF12w7ug()}%，定额减疗{P_2.aPtE7bLBKYT()}点：已按演算层数及精力努力值追加筛选。";
		}
	}

	private static bool XDQgX1FHV5u(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Count > 0;
		}
		return true;
	}

	private static bool mGXgXfOAaS2(AttackResInfo P_0, AttackResInfo P_1)
	{
		if (P_0.OffenseId == P_1.OffenseId && P_0.OffenseIndex == P_1.OffenseIndex && P_0.SkillType == P_1.SkillType)
		{
			return P_0.SkillId == P_1.SkillId;
		}
		return false;
	}

	private static bool NA7gXz4BjAX(Plan P_0, uint P_1)
	{
		if ((P_1 != 3917 || P_0.wGZEFuF0ZpW() <= 0) && (P_1 != 3918 || P_0.a3pEFGOvh5w() <= 0))
		{
			if (P_1 == 3919)
			{
				return P_0.TPHEFMOsWgr() > 0;
			}
			return false;
		}
		return true;
	}

	private static Plan qZwgRbU9lOF(Plan P_0, uint P_1)
	{
		Plan result;
		switch (P_1)
		{
		default:
			result = P_0;
			break;
		case 3918u:
		{
			if (P_0.a3pEFGOvh5w() <= 0)
			{
				goto default;
			}
			Plan plan2 = P_0;
			plan2.Vy6EF6wJKdo((byte)(P_0.a3pEFGOvh5w() - 1));
			plan2.VAiEF0iFpBw(P_0.cm2EFHq7Qdw() || P_0.a3pEFGOvh5w() == 1);
			result = plan2;
			break;
		}
		case 3917u:
			if (P_0.wGZEFuF0ZpW() > 0)
			{
				Plan plan3 = P_0;
				plan3.iDpEFKb1SN7((byte)(P_0.wGZEFuF0ZpW() - 1));
				result = plan3;
				break;
			}
			goto default;
		case 3919u:
			if (P_0.TPHEFMOsWgr() > 0)
			{
				Plan plan = P_0;
				plan.VuGEFSt9XfT((byte)(P_0.TPHEFMOsWgr() - 1));
				result = plan;
				break;
			}
			goto default;
		}
		return result;
	}

	private static void asxgRyBqxMK(ComputationCandidateState P_0, uint P_1)
	{
		CallbackScope55_0 CS_0024_003C_003E8__locals2 = new CallbackScope55_0();
		CS_0024_003C_003E8__locals2.mDFEnLoX9xe = P_1;
		P_0.Xp0EFYYmpu3 = P_0.Xp0EFYYmpu3.Select((Plan p) => qZwgRbU9lOF(p, CS_0024_003C_003E8__locals2.mDFEnLoX9xe)).ToHashSet();
	}

	private static void AddActionPlans(HashSet<Plan> candidates, Plan plan, AttackResInfo attack, CombatCatalog? catalog)
	{
		byte mode = plan.b0YEisPiPaj();
		byte count = plan.FZsEi1VbqtV();
		if (!attack.IsMiss)
		{
			switch (attack.SkillId)
			{
				case Load:
					plan.zp8EFy5NKdn(true);
					if (count >= 2) plan.DNbEifAeAix((byte)(count - 2));
					plan.VAiEF0iFpBw(plan.cm2EFHq7Qdw() || count >= 2);
					break;
				case Iterate:
					plan.iDpEFKb1SN7((byte)(plan.cm2EFHq7Qdw() ? 1 : 0));
					plan.zp8EFy5NKdn(false);
					plan.VAiEF0iFpBw(false);
					break;
				case Structure:
					plan.Vy6EF6wJKdo(count);
					break;
				case Optimize when count == 3:
					plan.DNbEifAeAix(1);
					plan.VuGEFSt9XfT(1);
					break;
			}
		}

		var skill = catalog?.Skill(attack.SkillId);
		int? damageType = skill != null ? (skill.PowerValue > 0 ? skill.DamageType : 3) : attack.SkillId switch
		{
			Thought => 3,
			Load or Optimize => 2,
			Iterate or Structure => 1,
			_ => null
		};
		bool gainsLayer = (mode == 1 && damageType == 2) || (mode == 2 && damageType == 1);
		if (!gainsLayer) candidates.Add(plan);
		if (gainsLayer || (mode != 0 && !damageType.HasValue))
		{
			plan.DNbEifAeAix((byte)Math.Min(3, plan.FZsEi1VbqtV() + 1));
			candidates.Add(plan);
		}
	}

	private HashSet<int> A3ygRH3P7kU(Pet P_0, ComputationCandidateState P_1)
	{
		if (P_0.KlqEiwHGgRF() == AkggRSgL27G.MyUin && NONgRcWEHQt.TryGetValue(P_0.pf8EiXer9sA(), out var value))
		{
			return new HashSet<int> { 2 + value.rXBEFm6ryqD().Count((byte n) => n >= 120) };
		}
		return new HashSet<int> { 2, 3, 4, 5, 6 };
	}

	internal int? yc5gR0U1Obw(uint P_0, byte P_1)
	{
		CallbackScope58_0 CS_0024_003C_003E8__locals3 = new CallbackScope58_0();
		if (cs2gRxE1n18.TryGetValue(new Pet(P_0, P_1), out CS_0024_003C_003E8__locals3.dx3EnOd0Iog))
		{
			int[] array = CS_0024_003C_003E8__locals3.dx3EnOd0Iog.m7TEF4Jw0iK.Select((int n) => Math.Max(n, CS_0024_003C_003E8__locals3.dx3EnOd0Iog.F4hEFeArbaX)).Distinct().ToArray();
			if (array.Length != 1)
			{
				return null;
			}
			return array[0];
		}
		return null;
	}

	internal bool Q9ogRESXq8X(uint P_0, byte P_1)
	{
		if (cs2gRxE1n18.TryGetValue(new Pet(P_0, P_1), out var value))
		{
			if (value.F4hEFeArbaX <= 0)
			{
				if (value.m7TEF4Jw0iK.Count > 0)
				{
					return value.m7TEF4Jw0iK.All((int n) => n > 0);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void Ig4gRuuwtrO()
	{
		int num = 3;
		(uint, List<SpiritState>)[] array = null;
		int num2 = 0;
		List<SpiritState>.Enumerator enumerator = default(List<SpiritState>.Enumerator);
		uint p_ = 0u;
		while (true)
		{
			int num3 = num;
			while (true)
			{
				switch (num3)
				{
				default:
					return;
				case 3:
					array = new(uint, List<SpiritState>)[2]
					{
						(AkggRSgL27G.MyUin, AkggRSgL27G.MySpirits),
						(AkggRSgL27G.RivalUin, AkggRSgL27G.RivalSpirits)
					};
					goto case 2;
				case 2:
					num2 = 0;
					break;
				case 10:
					try
					{
						while (enumerator.MoveNext())
						{
							SpiritState current = enumerator.Current;
							if (DnagXhKBSYh(current))
							{
								Pet p_2 = new Pet(p_, (byte)current.Index);
								ComputationCandidateState computationCandidateState = f91gXNuqfRR(p_2, current);
								int[] array2 = ((IEnumerable<Plan>)computationCandidateState.Xp0EFYYmpu3).Select((Func<Plan, int>)((Plan p) => p.FZsEi1VbqtV())).Distinct().Order()
									.ToArray();
								string text = ((array2.Length == 1) ? array2[0].ToString() : ((array2[^1] - array2[0] + 1 != array2.Length) ? string.Join('或', array2) : $"{array2[0]}–{array2[^1]}"));
								string text2 = text;
								current.TalentDisplayMarks["computation/self"] = new TalentDisplayMark("data_computation", fIugRKvZFCn(p_2, current, computationCandidateState), null, HoverOnly: true, "演算 " + text2 + "/3");
							}
							else
							{
								current.TalentDisplayMarks.Remove("computation/self");
							}
						}
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					num2++;
					break;
				case 991:
					continue;
				case 0:
					break;
				}
				break;
			}
			if (num2 >= array.Length)
			{
				break;
			}
			(uint, List<SpiritState>) tuple = array[num2];
			p_ = tuple.Item1;
			enumerator = tuple.Item2.GetEnumerator();
			num = 10;
		}
	}

	private string fIugRKvZFCn(Pet P_0, SpiritState P_1, ComputationCandidateState P_2)
	{
		StringBuilder stringBuilder = new StringBuilder("数据演算（按已观察动作推断）\n");
		stringBuilder.Append((NBYgRrJJ8St.GetValueOrDefault(P_0.KlqEiwHGgRF()) == P_0.pf8EiXer9sA()) ? "当前：场上\n" : "当前：场下\n");
		int[] p_ = ((IEnumerable<Plan>)P_2.Xp0EFYYmpu3).Select((Func<Plan, int>)((Plan p) => p.FZsEi1VbqtV())).Distinct().Order()
			.ToArray();
		stringBuilder.Append("演算：").Append(DnPgRPxK9ic(p_, 3)).Append("\n演算全局有效，换下保留。");
		stringBuilder.Append("\n主动任意技能后，按演算层数提示回复等额精力。");
		stringBuilder.Append("\n首格电／机械系技能主动使用后回复其他技能1PP（血脉启用时）。");
		if (!P_2.Xp0EFYYmpu3.All((Plan p) => p.b0YEisPiPaj() == 0))
		{
			if (P_1.TalentId == 0)
			{
				stringBuilder.Append("\n对方血脉未公开，保留未携带与已生效候选。");
			}
		}
		else
		{
			stringBuilder.Append("\n本局未携带或未觉醒数据演算，不推算血脉加层及血脉的努力值追加。");
		}
		if (P_0.KlqEiwHGgRF() == AkggRSgL27G.MyUin && NONgRcWEHQt.TryGetValue(P_0.pf8EiXer9sA(), out var value))
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
			handler.AppendLiteral("\n基础双攻：物攻");
			handler.AppendFormatted(value.hH8EFq1WBBf());
			handler.AppendLiteral("／魔攻");
			handler.AppendFormatted(value.YZlEFj9jdoD());
			handler.AppendLiteral("（不计强化）。");
			stringBuilder2.Append(ref handler);
			if (P_2.Xp0EFYYmpu3.Any((Plan p) => p.b0YEisPiPaj() != 0))
			{
				stringBuilder.Append((value.hH8EFq1WBBf() >= value.YZlEFj9jdoD()) ? "\n魔法威力技能主动使用后可获得演算。" : "\n物理威力技能主动使用后可获得演算。");
				Q3jgRo8nETD(stringBuilder, value.rXBEFm6ryqD());
			}
		}
		else
		{
			stringBuilder.Append("\n基础双攻／努力值未确认，不用种族值或默认加点代替。");
		}
		sRKgRGi6vSw(stringBuilder, "下次迭代：努力值追加无条件触发", P_2.Xp0EFYYmpu3.Select((Plan p) => p.JtwEFbUVF2j()));
		sRKgRGi6vSw(stringBuilder, "下次迭代：增强并额外发动1回合", P_2.Xp0EFYYmpu3.Select((Plan p) => p.cm2EFHq7Qdw()));
		CAlgR6JOMFw(stringBuilder, "迭代跃升额外回合", ((IEnumerable<Plan>)P_2.Xp0EFYYmpu3).Select((Func<Plan, int>)((Plan p) => p.wGZEFuF0ZpW())));
		CAlgR6JOMFw(stringBuilder, "结构转换额外回合", ((IEnumerable<Plan>)P_2.Xp0EFYYmpu3).Select((Func<Plan, int>)((Plan p) => p.a3pEFGOvh5w())));
		CAlgR6JOMFw(stringBuilder, "算法优化额外回合", ((IEnumerable<Plan>)P_2.Xp0EFYYmpu3).Select((Func<Plan, int>)((Plan p) => p.TPHEFMOsWgr())));
		if (P_2.m7TEF4Jw0iK.Any((int n) => n > 0))
		{
			stringBuilder.Append("\n思维跳跃基础防控估计剩余：").Append(DnPgRPxK9ic(P_2.m7TEF4Jw0iK.Order().ToArray(), null)).Append("回合（含当前回合，不含末回合额外防控）。");
		}
		if (P_2.F4hEFeArbaX > 0)
		{
			stringBuilder.Append("\n思维末段额外免异常：").Append(P_2.F4hEFeArbaX).Append("回合");
		}
		if (P_2.EATEF7aEBmS && P_2.Xp0EFYYmpu3.Select((Plan p) => (p.JtwEFbUVF2j(), p.cm2EFHq7Qdw(), p.wGZEFuF0ZpW(), p.a3pEFGOvh5w(), p.TPHEFMOsWgr())).Distinct().Count() > 1)
		{
			stringBuilder.Append("\n换下后准备状态是否保留尚未确认，以上保留候选。");
		}
		if (P_2.NxsEFiVn7Mt || P_2.N0ZEFF7eGjO)
		{
			stringBuilder.Append("\n部分动作缺失或续段与主动重开未能区分，保留候选值。");
		}
		if (P_2.SRqEFncIR7Z.Length > 0)
		{
			stringBuilder.Append('\n').Append(P_2.SRqEFncIR7Z);
		}
		stringBuilder.Append("\n仅记录自身资源；删PP、重置强化等即时效果不另挂对手印记。");
		return stringBuilder.ToString();
	}

	private static string DnPgRPxK9ic(int[] P_0, int? P_1)
	{
		string text = ((P_0.Length == 1) ? P_0[0].ToString() : ("可能为" + string.Join('、', P_0)));
		string text2 = text;
		if (!P_1.HasValue)
		{
			return text2;
		}
		return text2 + "/" + P_1.GetValueOrDefault();
	}

	private static void sRKgRGi6vSw(StringBuilder P_0, string P_1, IEnumerable<bool> P_2)
	{
		bool[] array = P_2.Distinct().ToArray();
		if (array.Contains(value: true))
		{
			P_0.Append('\n').Append(P_1).Append((array.Length == 1) ? "：已准备" : "：待确认");
		}
	}

	private static void CAlgR6JOMFw(StringBuilder P_0, string P_1, IEnumerable<int> P_2)
	{
		int[] array = P_2.Distinct().Order().ToArray();
		if (!array.All((int n) => n == 0))
		{
			P_0.Append('\n').Append(P_1).Append('：')
				.Append(DnPgRPxK9ic(array, null))
				.Append("（待观察结算）");
		}
	}

	private static void Q3jgRo8nETD(StringBuilder P_0, byte[] P_1)
	{
		CallbackScope65_0 CS_0024_003C_003E8__locals2 = new CallbackScope65_0();
		CS_0024_003C_003E8__locals2.KUWEnJwCB6E = new string[6] { "物攻", "物防", "魔攻", "魔防", "速度", "精力" };
		P_0.Append("\n已确认努力值：").Append(string.Join('、', P_1.Select((byte n, int i) => CS_0024_003C_003E8__locals2.KUWEnJwCB6E[i] + n)));
		List<string> list = new List<string>();
		for (int num = 0; num < 6; num++)
		{
			if (P_1[num] >= 120)
			{
				bool flag = P_1[num] >= 252;
				List<string> list2 = list;
				list2.Add(num switch
				{
					3 => $"对手魔法技能威力-{(flag ? 30 : 15)}", 
					0 => $"物理技能威力+{(flag ? 50 : 25)}", 
					2 => $"魔法技能威力+{(flag ? 50 : 25)}", 
					4 => $"威力技能先手+{((!flag) ? 1 : 2)}", 
					1 => $"对手物理技能威力-{(flag ? 30 : 15)}", 
					_ => $"每次回复精力+{(flag ? 80 : 40)}", 
				});
			}
		}
		P_0.Append("\n努力值血脉追加：").Append((list.Count == 0) ? "未达到120阈值" : string.Join('；', list));
	}

	[CompilerGenerated]
	private bool dUPgRMdbVFF(KeyValuePair<Pet, ComputationCandidateState> P_0)
	{
		return P_0.Key.KlqEiwHGgRF() == AkggRSgL27G.MyUin;
	}

	static DataComputationMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
