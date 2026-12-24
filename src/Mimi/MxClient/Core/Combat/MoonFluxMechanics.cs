using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class MoonFluxMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint M0fE1K1dClo = P_0;

		[CompilerGenerated]
		private byte WFjE1Pp00d7 = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint KuyE1yZ9keG()
		{
			return M0fE1K1dClo;
		}

		[SpecialName]
		[CompilerGenerated]
		public void SisE1g8qJhr(uint P_0)
		{
			M0fE1K1dClo = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte bQxE10tYgyU()
		{
			return WFjE1Pp00d7;
		}

		[SpecialName]
		[CompilerGenerated]
		public void jtDE1E1h4r1(byte P_0)
		{
			WFjE1Pp00d7 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (seaEAzttnIi(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool seaEAzttnIi(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(KuyE1yZ9keG().ToString());
			P_0.Append(", Index = ");
			P_0.Append(bQxE10tYgyU().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(M0fE1K1dClo) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(WFjE1Pp00d7);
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
			if (EqualityComparer<uint>.Default.Equals(M0fE1K1dClo, P_0.M0fE1K1dClo))
			{
				return EqualityComparer<byte>.Default.Equals(WFjE1Pp00d7, P_0.WFjE1Pp00d7);
			}
			return false;
		}

		[CompilerGenerated]
		public void CfTE1brWdGW(out uint P_0, out byte P_1)
		{
			P_0 = KuyE1yZ9keG();
			P_1 = bQxE10tYgyU();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Plan(int P_0, int P_1, int P_2, int P_3, bool P_4, bool P_5) : IEquatable<Plan>
	{
		[CompilerGenerated]
		private int B3JE1nHXiKW = P_0;

		[CompilerGenerated]
		private int wA6E1ao72rJ = P_1;

		[CompilerGenerated]
		private int E1lE13NmGDD = P_2;

		[CompilerGenerated]
		private int dXHE1VKyXyH = P_3;

		[CompilerGenerated]
		private bool gBbE1lydNsL = P_4;

		[CompilerGenerated]
		private bool pGlE1Ia8RI8 = P_5;

		[SpecialName]
		[CompilerGenerated]
		public int AOKE1MHydhi()
		{
			return B3JE1nHXiKW;
		}

		[SpecialName]
		[CompilerGenerated]
		public void DvoE1S4YXK4(int P_0)
		{
			B3JE1nHXiKW = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int T9tE1cTBv23()
		{
			return wA6E1ao72rJ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void LFnE1rLYjif(int P_0)
		{
			wA6E1ao72rJ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int YQ1E1LKMmDY()
		{
			return E1lE13NmGDD;
		}

		[SpecialName]
		[CompilerGenerated]
		public void sE8E18fOShF(int P_0)
		{
			E1lE13NmGDD = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int AXbE1DDtqUS()
		{
			return dXHE1VKyXyH;
		}

		[SpecialName]
		[CompilerGenerated]
		public void USFE1JWZdqd(int P_0)
		{
			dXHE1VKyXyH = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool FkoE1YxwCDu()
		{
			return gBbE1lydNsL;
		}

		[SpecialName]
		[CompilerGenerated]
		public void B9KE14mGvHL(bool P_0)
		{
			gBbE1lydNsL = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool k2HE1igmKer()
		{
			return pGlE1Ia8RI8;
		}

		[SpecialName]
		[CompilerGenerated]
		public void A5dE1FyOeMD(bool P_0)
		{
			pGlE1Ia8RI8 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Plan");
			stringBuilder.Append(" { ");
			if (QsYE16JN9G0(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool QsYE16JN9G0(StringBuilder P_0)
		{
			P_0.Append("Moon = ");
			P_0.Append(AOKE1MHydhi().ToString());
			P_0.Append(", Power = ");
			P_0.Append(T9tE1cTBv23().ToString());
			P_0.Append(", Solid = ");
			P_0.Append(YQ1E1LKMmDY().ToString());
			P_0.Append(", HealDown = ");
			P_0.Append(AXbE1DDtqUS().ToString());
			P_0.Append(", Revived = ");
			P_0.Append(FkoE1YxwCDu().ToString());
			P_0.Append(", Priority = ");
			P_0.Append(k2HE1igmKer().ToString());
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
			return ((((EqualityComparer<int>.Default.GetHashCode(B3JE1nHXiKW) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(wA6E1ao72rJ)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(E1lE13NmGDD)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(dXHE1VKyXyH)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(gBbE1lydNsL)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(pGlE1Ia8RI8);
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
			if (EqualityComparer<int>.Default.Equals(B3JE1nHXiKW, P_0.B3JE1nHXiKW) && EqualityComparer<int>.Default.Equals(wA6E1ao72rJ, P_0.wA6E1ao72rJ) && EqualityComparer<int>.Default.Equals(E1lE13NmGDD, P_0.E1lE13NmGDD) && EqualityComparer<int>.Default.Equals(dXHE1VKyXyH, P_0.dXHE1VKyXyH) && EqualityComparer<bool>.Default.Equals(gBbE1lydNsL, P_0.gBbE1lydNsL))
			{
				return EqualityComparer<bool>.Default.Equals(pGlE1Ia8RI8, P_0.pGlE1Ia8RI8);
			}
			return false;
		}

		[CompilerGenerated]
		public void vNCE1oXqDZK(out int P_0, out int P_1, out int P_2, out int P_3, out bool P_4, out bool P_5)
		{
			P_0 = AOKE1MHydhi();
			P_1 = T9tE1cTBv23();
			P_2 = YQ1E1LKMmDY();
			P_3 = AXbE1DDtqUS();
			P_4 = FkoE1YxwCDu();
			P_5 = k2HE1igmKer();
		}

		static Plan()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class MoonFluxCandidateState
	{
		public HashSet<Plan> oh0E1qRXarH;

		public uint OnhE1vNoxP6;

		public uint rgWE1BGPcZR;

		public uint jThE1j723fD;

		public int? O2PE1Zl6yGt;

		public bool qnUE1UVnb8Q;

		public bool hyRE1mATSrd;

		public MoonFluxCandidateState()
		{
			oh0E1qRXarH = new HashSet<Plan>
			{
				new Plan(0, 0, 0, 0, P_4: false, P_5: false)
			};
		}

		static MoonFluxCandidateState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Reduction : IEquatable<Reduction>
	{

		[CompilerGenerated]
		private Type sJuE1RDj9aQ
		{
			[CompilerGenerated]
			get
			{
				return typeof(Reduction);
			}
		}

		public Pet Source { get; init; }

		public Pet Target { get; init; }

		[CompilerGenerated]
		private uint jm6Efu9EMSC;

		[CompilerGenerated]
		private uint tKdEfK560ea;

		[CompilerGenerated]
		private int YiEEfPiGli5;

		[CompilerGenerated]
		private bool FfXEfGvsQXm;

		public Reduction(Pet P_0, Pet P_1, uint P_2, uint P_3, int P_4, bool P_5)
		{
			this.Source = P_0;
			this.Target = P_1;
			jm6Efu9EMSC = P_2;
			tKdEfK560ea = P_3;
			YiEEfPiGli5 = P_4;
			FfXEfGvsQXm = P_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint ToYE1kVp3DB()
		{
			return jm6Efu9EMSC;
		}

		[SpecialName]
		[CompilerGenerated]
		public void z4LE1pF1Fxe(uint P_0)
		{
			jm6Efu9EMSC = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint IHrE1TTuimR()
		{
			return tKdEfK560ea;
		}

		[SpecialName]
		[CompilerGenerated]
		public void cxOE1AWUc0F(uint P_0)
		{
			tKdEfK560ea = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int zwEE1fD6ixB()
		{
			return YiEEfPiGli5;
		}

		[SpecialName]
		[CompilerGenerated]
		public void aHAE1zEgY69(int P_0)
		{
			YiEEfPiGli5 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool TV7EfyH3jaq()
		{
			return FfXEfGvsQXm;
		}

		[SpecialName]
		[CompilerGenerated]
		public void pLIEfgP2C5X(bool P_0)
		{
			FfXEfGvsQXm = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Reduction");
			stringBuilder.Append(" { ");
			if (PAlE1wnxVkH(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PAlE1wnxVkH(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", Start = ");
			P_0.Append(ToYE1kVp3DB().ToString());
			P_0.Append(", End = ");
			P_0.Append(IHrE1TTuimR().ToString());
			P_0.Append(", Flat = ");
			P_0.Append(zwEE1fD6ixB().ToString());
			P_0.Append(", Certain = ");
			P_0.Append(TV7EfyH3jaq().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Reduction? P_0, Reduction? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Reduction? P_0, Reduction? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(sJuE1RDj9aQ) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Source)) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(jm6Efu9EMSC)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(tKdEfK560ea)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(YiEEfPiGli5)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(FfXEfGvsQXm);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Reduction);
		}

		[CompilerGenerated]
		public bool Equals(Reduction? P_0)
		{
			while ((object)this != P_0)
			{
				while (true)
				{
					IL_000f:
					if ((object)P_0 != null)
					{
						while (true)
						{
							IL_0022:
							int num;
							if (!(sJuE1RDj9aQ == P_0.sJuE1RDj9aQ))
							{
								num = 12;
								goto IL_010b;
							}
							goto IL_00bc;
							IL_0046:
							if (!EqualityComparer<uint>.Default.Equals(jm6Efu9EMSC, P_0.jm6Efu9EMSC) || !EqualityComparer<uint>.Default.Equals(tKdEfK560ea, P_0.tKdEfK560ea) || !EqualityComparer<int>.Default.Equals(YiEEfPiGli5, P_0.YiEEfPiGli5))
							{
								break;
							}
							return EqualityComparer<bool>.Default.Equals(FfXEfGvsQXm, P_0.FfXEfGvsQXm);
							IL_00bc:
							if (!EqualityComparer<Pet>.Default.Equals(this.Source, P_0.Source))
							{
								break;
							}
							if (!EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target))
							{
								num = 3;
								goto IL_010b;
							}
							goto IL_0046;
							IL_010b:
							int num2 = num;
							while (true)
							{
								switch (num2)
								{
								case 5:
									goto IL_0022;
								case 4:
									goto IL_0046;
								case 0:
									goto IL_00bc;
								case 993:
									continue;
								case 3:
								case 12:
									goto end_IL_0022;
								case 2:
									goto end_IL_000f;
								}
								break;
							}
							goto IL_000f;
							end_IL_0022:
							break;
						}
					}
					return false;
					end_IL_000f:
					break;
				}
			}
			return true;
		}

		[CompilerGenerated]
		public Reduction bMSE1CSZ9yO()
		{
			return new Reduction(this);
		}

		[CompilerGenerated]
		private Reduction(Reduction P_0)
		{
			this.Source = P_0.Source;
			this.Target = P_0.Target;
			jm6Efu9EMSC = P_0.jm6Efu9EMSC;
			tKdEfK560ea = P_0.tKdEfK560ea;
			YiEEfPiGli5 = P_0.YiEEfPiGli5;
			FfXEfGvsQXm = P_0.FfXEfGvsQXm;
		}

		[CompilerGenerated]
		public void Pj3E1h1ynV4(out Pet P_0, out Pet P_1, out uint P_2, out uint P_3, out int P_4, out bool P_5)
		{
			P_0 = Source;
			P_1 = Target;
			P_2 = ToYE1kVp3DB();
			P_3 = IHrE1TTuimR();
			P_4 = zwEE1fD6ixB();
			P_5 = TV7EfyH3jaq();
		}

		static Reduction()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope46_0
	{
		public int ntnublqbVpX;

		static CallbackScope46_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope54_0
	{
		public FightResult Gt8ubWnaUYF;

		static CallbackScope54_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope54_1
	{
		public Pet RBWubZL5PYj;

		public Pet KkuubUWa4lj;

		public AttackResInfo rQtubmQq1ZB;

		static CallbackScope54_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope54_3
	{
		public Pet G1cubXgVQqI;

		static CallbackScope54_3()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope56_0
	{
		public uint q2wubQPXw3v;

		static CallbackScope56_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope57_0
	{
		public int A9mub2rj7lW;

		static CallbackScope57_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope60_0
	{
		public Pet JOHubptpt26;

		public int bNhubs9QtF9;

		public AttackAffect[] opDubThPqAm;

		static CallbackScope60_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope68_0
	{
		public uint JyKub17xiAq;

		static CallbackScope68_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint Species = 3219u;

	public const uint Oath = 3378u;

	public const uint Snow = 3379u;

	public const uint Cloud = 3380u;

	public const uint Heal = 3381u;

	public const uint Blossom = 3382u;

	public const ushort Talent = 91;

	private readonly CombatModel miJHyebOhrW;

	private readonly Dictionary<Pet, MoonFluxCandidateState> FQIHyiHxNmR;

	private readonly Dictionary<uint, byte> LI2HyF0Cac4;

	private readonly Dictionary<Pet, int> Tv5Hy7x8HQB;

	private readonly Dictionary<(string, uint), Reduction> w0tHyns6Uvr;

	private readonly HashSet<string> oHvHyaZ5fXS;

	private readonly HashSet<string> S6sHy3QICd4;

	private readonly HashSet<uint> p54HyVbpOeU;

	private readonly HashSet<Pet> XmVHylSXl4N;

	private readonly HashSet<Pet> GpyHyIEHCYY;

	private readonly HashSet<(Pet, int)> aSOHyWuBvg8;

	private readonly Dictionary<uint, byte> aEaHyq8gOlS;

	private readonly Dictionary<(Pet, uint), uint> R8tHyv3LXDb;

	private readonly HashSet<string> I0RHyBn9oxe;

	private readonly Dictionary<Pet, uint> fWCHyjUQvUk;

	private readonly List<ContinuationEffectNotice> tOVHyZg0jK1;

	private CombatCatalog? h53HyU2OnpE;

	private FightSettlementContext? atcHymwJYlI;

	private uint kjUHytKJjn4;

	private uint PTJHywMOOBU;

	private int FraHyCWV2Lm;

	private uint iTJHyhXoaFc;

	private bool asKHyXnRIF5;

	public MoonFluxMechanics(CombatModel model)
	{
		FQIHyiHxNmR = new Dictionary<Pet, MoonFluxCandidateState>();
		LI2HyF0Cac4 = new Dictionary<uint, byte>();
		Tv5Hy7x8HQB = new Dictionary<Pet, int>();
		w0tHyns6Uvr = new Dictionary<(string, uint), Reduction>();
		oHvHyaZ5fXS = new HashSet<string>(StringComparer.Ordinal);
		S6sHy3QICd4 = new HashSet<string>(StringComparer.Ordinal);
		p54HyVbpOeU = new HashSet<uint>();
		XmVHylSXl4N = new HashSet<Pet>();
		GpyHyIEHCYY = new HashSet<Pet>();
		aSOHyWuBvg8 = new HashSet<(Pet, int)>();
		aEaHyq8gOlS = new Dictionary<uint, byte>();
		R8tHyv3LXDb = new Dictionary<(Pet, uint), uint>();
		I0RHyBn9oxe = new HashSet<string>(StringComparer.Ordinal);
		fWCHyjUQvUk = new Dictionary<Pet, uint>();
		tOVHyZg0jK1 = new List<ContinuationEffectNotice>();
		miJHyebOhrW = model;
	}

	private bool OrCHbzvKu2O(uint P_0)
	{
		if (P_0 == 0)
		{
			return false;
		}
		if (P_0 != miJHyebOhrW.MyUin)
		{
			return P_0 == miJHyebOhrW.RivalUin;
		}
		return true;
	}

	private SpiritState? W8gHybO7nCd(Pet P_0)
	{
		if (P_0.KuyE1yZ9keG() != miJHyebOhrW.MyUin)
		{
			if (P_0.KuyE1yZ9keG() != miJHyebOhrW.RivalUin)
			{
				return null;
			}
			return BattleState.Find(miJHyebOhrW.RivalSpirits, P_0.bQxE10tYgyU());
		}
		return BattleState.Find(miJHyebOhrW.MySpirits, P_0.bQxE10tYgyU());
	}

	private bool kXgHyyqV6PD(Pet P_0)
	{
		SpiritState spiritState = W8gHybO7nCd(P_0);
		if (spiritState != null)
		{
			return BloodRules.HasAwakenedTalent(spiritState, 91);
		}
		return false;
	}

	private bool J8EHygQ1Z2w(Pet P_0)
	{
		if (!kXgHyyqV6PD(P_0))
		{
			if (P_0.KuyE1yZ9keG() == miJHyebOhrW.RivalUin)
			{
				SpiritState spiritState = W8gHybO7nCd(P_0);
				if (spiritState != null && spiritState.Id == 3219)
				{
					return spiritState.TalentId == 0;
				}
				return false;
			}
			return false;
		}
		return true;
	}

	private bool RvoHyHRJHKL(Pet P_0)
	{
		SpiritState spiritState = W8gHybO7nCd(P_0);
		if (spiritState != null)
		{
			if (spiritState.Id != 3219 && !BloodRules.HasAwakenedTalent(spiritState, 91))
			{
				return spiritState.SkillIds.Any((ushort x) => (uint)x >= 3378u && (uint)x <= 3382u);
			}
			return true;
		}
		return false;
	}

	private static bool PxmHy0uckOk(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Count > 0;
		}
		return true;
	}

	private MoonFluxCandidateState? zK0HyEryTHC(Pet P_0)
	{
		if (!RvoHyHRJHKL(P_0))
		{
			return null;
		}
		if (!FQIHyiHxNmR.TryGetValue(P_0, out var value))
		{
			value = new MoonFluxCandidateState();
			FQIHyiHxNmR[P_0] = value;
			if (!asKHyXnRIF5)
			{
				value.oh0E1qRXarH = (from n in Enumerable.Range(0, 6)
					from power in Enumerable.Range(0, 4)
					from solid in Enumerable.Range(0, 4)
					from heal in Enumerable.Range(0, 6)
					from revived in new bool[2] { false, true }
					select new Plan(n, power, solid, heal, revived, P_5: false)).ToHashSet();
			}
		}
		return value;
	}

	public void Reset()
	{
		I0RHyBn9oxe.Clear();
		fWCHyjUQvUk.Clear();
		U1jHydYwXVv();
		FQIHyiHxNmR.Clear();
		LI2HyF0Cac4.Clear();
		Tv5Hy7x8HQB.Clear();
		w0tHyns6Uvr.Clear();
		oHvHyaZ5fXS.Clear();
		S6sHy3QICd4.Clear();
		p54HyVbpOeU.Clear();
		XmVHylSXl4N.Clear();
		GpyHyIEHCYY.Clear();
		aEaHyq8gOlS.Clear();
		R8tHyv3LXDb.Clear();
		kjUHytKJjn4 = (PTJHywMOOBU = (iTJHyhXoaFc = 0u));
		tOVHyZg0jK1.Clear();
		aSOHyWuBvg8.Clear();
		FraHyCWV2Lm = 0;
		asKHyXnRIF5 = false;
		h53HyU2OnpE = null;
	}

	public void Begin()
	{
		asKHyXnRIF5 = true;
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(miJHyebOhrW.MyUin, miJHyebOhrW.MySpirits),
			(miJHyebOhrW.RivalUin, miJHyebOhrW.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				Pet pet = new Pet(p_, (byte)item.Index);
				Tv5Hy7x8HQB[pet] = item.Hp;
				zK0HyEryTHC(pet);
			}
		}
		FraHyCWV2Lm = miJHyebOhrW.State.WeatherId;
		iTJHyhXoaFc = miJHyebOhrW.State.WeatherEndRound;
		onXHyup1Qed(miJHyebOhrW.MyUin, (byte)miJHyebOhrW.MyActiveIndex);
		onXHyup1Qed(miJHyebOhrW.RivalUin, (byte)miJHyebOhrW.RivalActiveIndex);
		htRHyYFlyVE();
	}

	private void onXHyup1Qed(uint P_0, byte P_1)
	{
		bool flag = !OrCHbzvKu2O(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = W8gHybO7nCd(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = LI2HyF0Cac4.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		if (valueOrDefault > 0 && FQIHyiHxNmR.TryGetValue(new Pet(P_0, valueOrDefault), out var value))
		{
			CallbackScope46_0 CS_0024_003C_003E8__locals2 = new CallbackScope46_0();
			CS_0024_003C_003E8__locals2.ntnublqbVpX = ((FraHyCWV2Lm == 3 && iTJHyhXoaFc > Math.Max(kjUHytKJjn4, PTJHywMOOBU)) ? 2 : 0);
			value.oh0E1qRXarH = value.oh0E1qRXarH.Select(delegate(Plan p)
			{
				Plan result = p;
				result.DvoE1S4YXK4(CS_0024_003C_003E8__locals2.ntnublqbVpX);
				result.LFnE1rLYjif(0);
				result.sE8E18fOShF(0);
				result.USFE1JWZdqd(0);
				result.A5dE1FyOeMD(P_0: false);
				return result;
			}).ToHashSet();
			value.OnhE1vNoxP6 = 0u;
			value.rgWE1BGPcZR = 0u;
		}
		LI2HyF0Cac4[P_0] = P_1;
		zK0HyEryTHC(new Pet(P_0, P_1));
	}

	private bool F5jHyKp5APn(AttackResInfo P_0)
	{
		if (P_0.SkillType != 2 && fWCHyjUQvUk.ContainsKey(new Pet(P_0.OffenseId, P_0.OffenseIndex)))
		{
			return LI2HyF0Cac4.GetValueOrDefault(P_0.OffenseId) != P_0.OffenseIndex;
		}
		return false;
	}

	private void MIBHyPKDpuf(uint P_0, byte P_1, byte P_2)
	{
		bool flag = !OrCHbzvKu2O(P_0);
		if (!flag)
		{
			bool flag2 = ((P_2 < 1 || P_2 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = W8gHybO7nCd(new Pet(P_0, P_2));
		if (spiritState != null && spiritState.Id != 0)
		{
			if (P_1 != P_2)
			{
				fWCHyjUQvUk[new Pet(P_0, P_1)] = Math.Max(kjUHytKJjn4, miJHyebOhrW.Round) + 1;
			}
			fWCHyjUQvUk.Remove(new Pet(P_0, P_2));
			onXHyup1Qed(P_0, P_2);
		}
	}

	public void OnReplace(ReplaceSpirit cs)
	{
		if (!LI2HyF0Cac4.ContainsKey(cs.Id))
		{
			LI2HyF0Cac4[cs.Id] = cs.OldIndex;
		}
		FraHyCWV2Lm = miJHyebOhrW.State.WeatherId;
		iTJHyhXoaFc = miJHyebOhrW.State.WeatherEndRound;
		MIBHyPKDpuf(cs.Id, cs.OldIndex, cs.NewIndex);
		htRHyYFlyVE();
	}

	internal byte Jx1HyGqqjvH(uint P_0)
	{
		return LI2HyF0Cac4.GetValueOrDefault(P_0);
	}

	public bool BeginDecision(uint round)
	{
		PTJHywMOOBU = Math.Max(PTJHywMOOBU, round);
		return htRHyYFlyVE();
	}

	private void IdIHy6m3Nao(Pet P_0, MoonFluxCandidateState P_1, Func<Plan, Plan> P_2, bool P_3 = false)
	{
		HashSet<Plan> hashSet = P_1.oh0E1qRXarH.Select(P_2).ToHashSet();
		if (P_3 && !kXgHyyqV6PD(P_0))
		{
			if (!J8EHygQ1Z2w(P_0))
			{
				return;
			}
			hashSet.UnionWith(P_1.oh0E1qRXarH);
		}
		P_1.oh0E1qRXarH = hashSet;
	}

	private void GSCHyoL76HK(Pet P_0, Pet P_1, uint P_2, uint P_3, int P_4, bool P_5)
	{
		if (W8gHybO7nCd(P_1) != null)
		{
			string item = $"{"moon/"}healing/{P_0.KuyE1yZ9keG()}/{P_0.bQxE10tYgyU()}/{P_1.KuyE1yZ9keG()}/{P_1.bQxE10tYgyU()}/{P_4}";
			uint item2 = ((P_4 == 100) ? P_2 : 0u);
			w0tHyns6Uvr[(item, item2)] = new Reduction(P_0, P_1, P_2, P_3, P_4, P_5);
		}
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		int value = 0;
		int value2 = 0;
		uint value3 = 0u;
		CallbackScope54_0 CS_0024_003C_003E8__locals145 = new CallbackScope54_0();
		CS_0024_003C_003E8__locals145.Gt8ubWnaUYF = result;
		tOVHyZg0jK1.Clear();
		if (CS_0024_003C_003E8__locals145.Gt8ubWnaUYF.Round < kjUHytKJjn4 || CS_0024_003C_003E8__locals145.Gt8ubWnaUYF.Round < miJHyebOhrW.Round || (FQIHyiHxNmR.Count == 0 && w0tHyns6Uvr.Count == 0 && !miJHyebOhrW.MySpirits.Concat(miJHyebOhrW.RivalSpirits).Any((SpiritState s) => s.TalentId == 91 || s.Id == 3219 || s.SkillIds.Any((ushort id) => (uint)id >= 3378u && (uint)id <= 3382u))))
		{
			return;
		}
		h53HyU2OnpE = cat ?? h53HyU2OnpE;
		if (LI2HyF0Cac4.Count == 0)
		{
			onXHyup1Qed(miJHyebOhrW.MyUin, (byte)miJHyebOhrW.MyActiveIndex);
			onXHyup1Qed(miJHyebOhrW.RivalUin, (byte)miJHyebOhrW.RivalActiveIndex);
		}
		if (CS_0024_003C_003E8__locals145.Gt8ubWnaUYF.Round != kjUHytKJjn4)
		{
			if (kjUHytKJjn4 != 0 && CS_0024_003C_003E8__locals145.Gt8ubWnaUYF.Round != kjUHytKJjn4 + 1)
			{
				foreach (MoonFluxCandidateState value5 in FQIHyiHxNmR.Values)
				{
					value5.rgWE1BGPcZR = 0u;
				}
			}
			I0RHyBn9oxe.Clear();
			Pet[] array = fWCHyjUQvUk.Where(delegate(KeyValuePair<Pet, uint> x)
			{
				KeyValuePair<Pet, uint> keyValuePair = x;
				return keyValuePair.Value < CS_0024_003C_003E8__locals145.Gt8ubWnaUYF.Round;
			}).Select(delegate(KeyValuePair<Pet, uint> x)
			{
				KeyValuePair<Pet, uint> keyValuePair = x;
				return keyValuePair.Key;
			}).ToArray();
			for (int num = 0; num < array.Length; num++)
			{
				Pet key = array[num];
				fWCHyjUQvUk.Remove(key);
			}
			kjUHytKJjn4 = CS_0024_003C_003E8__locals145.Gt8ubWnaUYF.Round;
			p54HyVbpOeU.Clear();
			oHvHyaZ5fXS.Clear();
			S6sHy3QICd4.Clear();
			XmVHylSXl4N.Clear();
			GpyHyIEHCYY.Clear();
			aEaHyq8gOlS.Clear();
			aSOHyWuBvg8.Clear();
			FraHyCWV2Lm = ((miJHyebOhrW.State.WeatherEndRound > kjUHytKJjn4) ? miJHyebOhrW.State.WeatherId : 0);
			iTJHyhXoaFc = miJHyebOhrW.State.WeatherEndRound;
			(uint, List<SpiritState>)[] array2 = new(uint, List<SpiritState>)[2]
			{
				(miJHyebOhrW.MyUin, miJHyebOhrW.MySpirits),
				(miJHyebOhrW.RivalUin, miJHyebOhrW.RivalSpirits)
			};
			for (int num = 0; num < array2.Length; num++)
			{
				(uint, List<SpiritState>) tuple = array2[num];
				var (p_, _) = tuple;
				foreach (SpiritState item2 in tuple.Item2)
				{
					Tv5Hy7x8HQB[new Pet(p_, (byte)item2.Index)] = item2.Hp;
				}
			}
		}
		atcHymwJYlI = CS_0024_003C_003E8__locals145.Gt8ubWnaUYF.wi2gqyHa9Yj;
		yDwHyMhLpQM(CS_0024_003C_003E8__locals145.Gt8ubWnaUYF);
		int p_2 = 0;
		foreach (FightBlock block in CS_0024_003C_003E8__locals145.Gt8ubWnaUYF.Blocks)
		{
			CallbackScope54_1 CS_0024_003C_003E8__locals152 = new CallbackScope54_1();
			MoonFluxCandidateState moonFluxCandidateState;
			CombatSkill combatSkill;
			int num2;
			byte skillType;
			if (!(block.Value is BuffAffect buffAffect))
			{
				object value4 = block.Value;
				CS_0024_003C_003E8__locals152.rQtubmQq1ZB = value4 as AttackResInfo;
				if (CS_0024_003C_003E8__locals152.rQtubmQq1ZB == null)
				{
					continue;
				}
				p_2++;
				if (!OrCHbzvKu2O(CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseId) || !oHvHyaZ5fXS.Add(JsonSerializer.Serialize(CS_0024_003C_003E8__locals152.rQtubmQq1ZB)))
				{
					continue;
				}
				if (CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillType != 5 && I0RHyBn9oxe.Add(JsonSerializer.Serialize(new
				{
					CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseId,
					CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseIndex,
					CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillType,
					CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId,
					CS_0024_003C_003E8__locals152.rQtubmQq1ZB.DefenseId,
					CS_0024_003C_003E8__locals152.rQtubmQq1ZB.DefenseIndex
				})))
				{
					if (CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillType == 2)
					{
						uint skillId = CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId;
						if (skillId >= 1 && skillId <= 6)
						{
							MIBHyPKDpuf(CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseId, CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseIndex, (byte)CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId);
						}
					}
					else if (!fWCHyjUQvUk.ContainsKey(new Pet(CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseId, CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseIndex)))
					{
						onXHyup1Qed(CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseId, CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseIndex);
					}
					if (!fWCHyjUQvUk.ContainsKey(new Pet(CS_0024_003C_003E8__locals152.rQtubmQq1ZB.DefenseId, CS_0024_003C_003E8__locals152.rQtubmQq1ZB.DefenseIndex)))
					{
						onXHyup1Qed(CS_0024_003C_003E8__locals152.rQtubmQq1ZB.DefenseId, CS_0024_003C_003E8__locals152.rQtubmQq1ZB.DefenseIndex);
					}
				}
				CS_0024_003C_003E8__locals152.KkuubUWa4lj = new Pet(CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseId, CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseIndex);
				CS_0024_003C_003E8__locals152.RBWubZL5PYj = new Pet(CS_0024_003C_003E8__locals152.rQtubmQq1ZB.DefenseId, CS_0024_003C_003E8__locals152.rQtubmQq1ZB.DefenseIndex);
				moonFluxCandidateState = zK0HyEryTHC(CS_0024_003C_003E8__locals152.KkuubUWa4lj);
				object obj = h53HyU2OnpE?.Skill(CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId);
				combatSkill = (CombatSkill)obj;
				bool flag = CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillType == 1 && R8tHyv3LXDb.TryGetValue((CS_0024_003C_003E8__locals152.KkuubUWa4lj, CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId), out value3) && value3 >= kjUHytKJjn4;
				if (!F5jHyKp5APn(CS_0024_003C_003E8__locals152.rQtubmQq1ZB) && !flag)
				{
					skillType = CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillType;
					if (skillType >= 1 && skillType <= 4 && (CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillType != 1 || PxmHy0uckOk(CS_0024_003C_003E8__locals152.rQtubmQq1ZB)))
					{
						num2 = (p54HyVbpOeU.Add(CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseId) ? 1 : 0);
						if (num2 != 0 && CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillType == 1)
						{
							int num3 = GDLHy83q6LB(CS_0024_003C_003E8__locals152.rQtubmQq1ZB);
							if (num3 > 1)
							{
								R8tHyv3LXDb[(CS_0024_003C_003E8__locals152.KkuubUWa4lj, CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId)] = (uint)((int)kjUHytKJjn4 + num3 - 1);
							}
						}
						goto IL_0887;
					}
				}
				num2 = 0;
				goto IL_0887;
			}
			DAhHyOeR3kg(new Pet(buffAffect.Id, buffAffect.Index), buffAffect.HpVar, buffAffect);
			BuffAffect other = buffAffect.Other;
			if (other != null)
			{
				DAhHyOeR3kg(new Pet(other.Id, other.Index), other.HpVar, other);
			}
			continue;
			IL_1c8e:
			int? num5;
			int? num4 = num5;
			AttackAffect[] array3;
			if (CS_0024_003C_003E8__locals152.rQtubmQq1ZB.Weather == 3 && array3.Length == 1 && Math.Max(1, (int)array3[0].HpVar.HpV) == CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillBgFlag)
			{
				num4 = array3[0].HpVar.HpV;
			}
			HashSet<Plan> oh0E1qRXarH;
			bool flag2;
			bool p_3;
			if (num4.HasValue)
			{
				int LWrubClSZEL = num4.GetValueOrDefault();
				HashSet<Plan> hashSet = moonFluxCandidateState.oh0E1qRXarH.Where((Plan x) => x.AOKE1MHydhi() == LWrubClSZEL).ToHashSet();
				if (hashSet.Count > 0)
				{
					moonFluxCandidateState.oh0E1qRXarH = hashSet;
					moonFluxCandidateState.hyRE1mATSrd = false;
					Plan[] source = oh0E1qRXarH.Where((Plan x) => Math.Max(0, x.AOKE1MHydhi() - 1) == LWrubClSZEL).ToArray();
					flag2 = source.Any(delegate(Plan x)
					{
						int num14 = x.AOKE1MHydhi();
						return (uint)(num14 - 1) <= 1u;
					});
					p_3 = source.All(delegate(Plan x)
					{
						int num14 = x.AOKE1MHydhi();
						return (uint)(num14 - 1) <= 1u;
					});
				}
			}
			if (flag2)
			{
				GSCHyoL76HK(CS_0024_003C_003E8__locals152.KkuubUWa4lj, CS_0024_003C_003E8__locals152.RBWubZL5PYj, kjUHytKJjn4 + 1, kjUHytKJjn4 + 2, 100, p_3);
			}
			goto IL_1f66;
			IL_0887:
			if (num2 != 0)
			{
				aEaHyq8gOlS[CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseId] = (byte)(aEaHyq8gOlS.Count + 1);
			}
			int num6 = ((num2 != 0 && CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillType == 1) ? 1 : 0);
			bool flag3 = (byte)num6 != 0;
			if (!flag3 || moonFluxCandidateState == null)
			{
				goto IL_17af;
			}
			if (RLHHyLYrA3H(CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId))
			{
				IdIHy6m3Nao(CS_0024_003C_003E8__locals152.KkuubUWa4lj, moonFluxCandidateState, delegate(Plan x)
				{
					Plan result2 = x;
					result2.A5dE1FyOeMD(P_0: false);
					return result2;
				});
			}
			if (CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId == 3378)
			{
				IdIHy6m3Nao(CS_0024_003C_003E8__locals152.KkuubUWa4lj, moonFluxCandidateState, delegate(Plan x)
				{
					Plan result2 = x;
					result2.DvoE1S4YXK4(5);
					return result2;
				});
				moonFluxCandidateState.OnhE1vNoxP6 = kjUHytKJjn4 + 7;
				FraHyCWV2Lm = 3;
				iTJHyhXoaFc = kjUHytKJjn4 + 7;
				moonFluxCandidateState.rgWE1BGPcZR = ((CS_0024_003C_003E8__locals152.rQtubmQq1ZB != null && CS_0024_003C_003E8__locals152.rQtubmQq1ZB.IsHurt && !CS_0024_003C_003E8__locals152.rQtubmQq1ZB.IsMiss && CS_0024_003C_003E8__locals152.rQtubmQq1ZB.Weather == 3 && CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillBgFlag == 7) ? kjUHytKJjn4 : 0u);
				moonFluxCandidateState.O2PE1Zl6yGt = 0;
			}
			if (CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId != 3379)
			{
				goto IL_1f66;
			}
			int num7 = ((Tv5Hy7x8HQB.TryGetValue(CS_0024_003C_003E8__locals152.KkuubUWa4lj, out value) && (value > 0 || W8gHybO7nCd(CS_0024_003C_003E8__locals152.KkuubUWa4lj)?.MaxHp > 0) && Tv5Hy7x8HQB.TryGetValue(CS_0024_003C_003E8__locals152.RBWubZL5PYj, out value2) && (value2 > 0 || W8gHybO7nCd(CS_0024_003C_003E8__locals152.RBWubZL5PYj)?.MaxHp > 0)) ? 1 : 0);
			bool flag4 = (byte)num7 != 0;
			if (!flag4 || value < Tv5Hy7x8HQB.GetValueOrDefault(CS_0024_003C_003E8__locals152.RBWubZL5PYj))
			{
				GSCHyoL76HK(CS_0024_003C_003E8__locals152.KkuubUWa4lj, CS_0024_003C_003E8__locals152.RBWubZL5PYj, kjUHytKJjn4 + 1, kjUHytKJjn4 + 4, 50, flag4);
			}
			oh0E1qRXarH = moonFluxCandidateState.oh0E1qRXarH;
			flag2 = oh0E1qRXarH.Any(delegate(Plan x)
			{
				int num14 = x.AOKE1MHydhi();
				return (uint)(num14 - 1) <= 1u;
			});
			p_3 = oh0E1qRXarH.All(delegate(Plan x)
			{
				int num14 = x.AOKE1MHydhi();
				return (uint)(num14 - 1) <= 1u;
			});
			IdIHy6m3Nao(CS_0024_003C_003E8__locals152.KkuubUWa4lj, moonFluxCandidateState, delegate(Plan x)
			{
				Plan result2 = x;
				result2.DvoE1S4YXK4(Math.Max(0, x.AOKE1MHydhi() - 1));
				return result2;
			});
			array3 = CS_0024_003C_003E8__locals152.rQtubmQq1ZB.AttackAffects.TakeWhile((AttackAffect f) => f.Id != CS_0024_003C_003E8__locals152.RBWubZL5PYj.KuyE1yZ9keG() || f.Index != CS_0024_003C_003E8__locals152.RBWubZL5PYj.bQxE10tYgyU() || f.HpVar.HitTimes <= 0 || f.HpVar.HpV >= 0).Where(delegate(AttackAffect f)
			{
				if (f.Id == CS_0024_003C_003E8__locals152.KkuubUWa4lj.KuyE1yZ9keG() && f.Index == CS_0024_003C_003E8__locals152.KkuubUWa4lj.bQxE10tYgyU() && f.HpVar.HitTimes == 1)
				{
					short hpV = f.HpVar.HpV;
					if (hpV >= 0)
					{
						return hpV <= 4;
					}
					return false;
				}
				return false;
			}).ToArray();
			if (CS_0024_003C_003E8__locals152.rQtubmQq1ZB.Weather == 3)
			{
				skillType = CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillBgFlag;
				if (skillType >= 2 && skillType <= 4)
				{
					num5 = CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillBgFlag;
					goto IL_1c8e;
				}
			}
			num5 = null;
			goto IL_1c8e;
			IL_17af:
			bool flag6;
			for (int num8 = 0; num8 < CS_0024_003C_003E8__locals152.rQtubmQq1ZB.AttackAffects.Count; num8++)
			{
				CallbackScope54_3 CS_0024_003C_003E8__locals153 = new CallbackScope54_3();
				AttackAffect attackAffect = CS_0024_003C_003E8__locals152.rQtubmQq1ZB.AttackAffects[num8];
				string item = JsonSerializer.Serialize(new
				{
					CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseId,
					CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseIndex,
					CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillType,
					CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId,
					attackAffect.Id,
					attackAffect.Index,
					attackAffect.IsPp,
					attackAffect.HpVar,
					attackAffect.BuffVars,
					attackAffect.HasAllHp,
					attackAffect.AllSpiritsHp
				});
				if (!S6sHy3QICd4.Add(item))
				{
					continue;
				}
				CS_0024_003C_003E8__locals153.G1cubXgVQqI = new Pet(attackAffect.Id, attackAffect.Index);
				MoonFluxCandidateState moonFluxCandidateState2 = zK0HyEryTHC(CS_0024_003C_003E8__locals153.G1cubXgVQqI);
				int num9 = ((moonFluxCandidateState2 != null && attackAffect.Id != CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseId) ? ((moonFluxCandidateState2.OnhE1vNoxP6 > kjUHytKJjn4) ? 1 : 0) : 0);
				bool flag5 = (byte)num9 != 0;
				if (flag5)
				{
					skillType = CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillType;
					flag6 = ((skillType == 1 || skillType == 5) ? true : false);
					flag5 = flag6;
				}
				if (flag5)
				{
					int? num10 = combatSkill?.DamageType;
					int? num11 = num10;
					if (num11.HasValue)
					{
						int num = num11.GetValueOrDefault();
						if ((uint)(num - 1) <= 1u)
						{
							flag5 = true;
							goto IL_1168;
						}
					}
					flag5 = false;
					goto IL_1168;
				}
				goto IL_11b0;
				IL_110a:
				bool flag7;
				flag6 = flag7;
				goto IL_10da;
				IL_0de3:
				if (attackAffect.BuffVars.Any(delegate(BuffInfo x)
				{
					bool flag12 = x.BuffType == 1;
					if (flag12)
					{
						bool flag13;
						switch (x.Id)
						{
						case 1:
						case 2:
						case 4:
						case 7:
						case 8:
						case 11:
						case 13:
							flag13 = true;
							break;
						default:
							flag13 = false;
							break;
						}
						flag12 = flag13;
					}
					return flag12;
				}) && GpyHyIEHCYY.Add(CS_0024_003C_003E8__locals153.G1cubXgVQqI))
				{
					MXHHycThMaV(CS_0024_003C_003E8__locals153.G1cubXgVQqI, moonFluxCandidateState2, p_2, P_3: false);
					IdIHy6m3Nao(CS_0024_003C_003E8__locals153.G1cubXgVQqI, moonFluxCandidateState2, delegate(Plan x)
					{
						Plan result2 = x;
						result2.DvoE1S4YXK4(Math.Max(0, x.AOKE1MHydhi() - 1));
						return result2;
					});
				}
				else if (attackAffect.BuffVars.Any(delegate(BuffInfo x)
				{
					bool flag12 = x.BuffType == 1;
					if (flag12)
					{
						byte id = x.Id;
						bool flag13 = ((id == 3 || (uint)(id - 5) <= 1u || id == 10) ? true : false);
						flag12 = flag13;
					}
					return flag12;
				}) && GpyHyIEHCYY.Add(CS_0024_003C_003E8__locals153.G1cubXgVQqI))
				{
					bool flag8 = CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId == 2798 && attackAffect.BuffVars.Any((BuffInfo status) => (object)status != null && status.Id == 10 && status.BuffType == 1 && status.Cause == 1) && xPpHyxuJFFH(CS_0024_003C_003E8__locals152.rQtubmQq1ZB, CS_0024_003C_003E8__locals153.G1cubXgVQqI, moonFluxCandidateState2, num8 + 1);
					MXHHycThMaV(CS_0024_003C_003E8__locals153.G1cubXgVQqI, moonFluxCandidateState2, p_2, flag8);
					HashSet<Plan> oh0E1qRXarH2 = moonFluxCandidateState2.oh0E1qRXarH;
					IdIHy6m3Nao(CS_0024_003C_003E8__locals153.G1cubXgVQqI, moonFluxCandidateState2, delegate(Plan x)
					{
						Plan result2 = x;
						result2.DvoE1S4YXK4(Math.Max(0, x.AOKE1MHydhi() - 1));
						return result2;
					});
					if (!flag8 && !cLBHyrkth4d(CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId, combatSkill?.Description ?? "") && (CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseType != 2 || CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId != 1002 || !CS_0024_003C_003E8__locals152.rQtubmQq1ZB.AttackAffects.Any(delegate(AttackAffect f)
					{
						if (f.Id == CS_0024_003C_003E8__locals153.G1cubXgVQqI.KuyE1yZ9keG() && f.Index == CS_0024_003C_003E8__locals153.G1cubXgVQqI.bQxE10tYgyU() && f.HpVar.HitTimes == 1)
						{
							short hpV = f.HpVar.HpV;
							if (hpV >= 0)
							{
								return hpV <= 4;
							}
							return false;
						}
						return false;
					})))
					{
						moonFluxCandidateState2.oh0E1qRXarH.UnionWith(oh0E1qRXarH2);
						moonFluxCandidateState2.hyRE1mATSrd = true;
					}
				}
				goto IL_11b0;
				IL_10da:
				if (!flag6 || (attackAffect.HpVar.HitTimes <= 0 && attackAffect.IsPp) || attackAffect.HpVar.HpV >= 0 || !XmVHylSXl4N.Add(CS_0024_003C_003E8__locals153.G1cubXgVQqI))
				{
					goto IL_0de3;
				}
				flag6 = CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId == 3667;
				if (flag6)
				{
					sbyte restrainType = attackAffect.RestrainType;
					flag5 = (((uint)(restrainType - -3) <= 1u || (uint)(restrainType - 1) <= 2u) ? true : false);
					flag6 = flag5;
				}
				int num12;
				if (flag6)
				{
					HpVar hpVar = attackAffect.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes == 1)
					{
						num12 = ((hpVar.HpLeft > 0) ? (xPpHyxuJFFH(CS_0024_003C_003E8__locals152.rQtubmQq1ZB, CS_0024_003C_003E8__locals153.G1cubXgVQqI, moonFluxCandidateState2, num8 + 1) ? 1 : 0) : 0);
						goto IL_0c72;
					}
				}
				num12 = 0;
				goto IL_0c72;
				IL_0c72:
				bool p_4 = (byte)num12 != 0;
				MXHHycThMaV(CS_0024_003C_003E8__locals153.G1cubXgVQqI, moonFluxCandidateState2, p_2, p_4);
				HashSet<Plan> oh0E1qRXarH3 = moonFluxCandidateState2.oh0E1qRXarH;
				IdIHy6m3Nao(CS_0024_003C_003E8__locals153.G1cubXgVQqI, moonFluxCandidateState2, delegate(Plan x)
				{
					Plan result2 = x;
					result2.DvoE1S4YXK4(Math.Max(0, x.AOKE1MHydhi() - 1));
					return result2;
				});
				if (attackAffect.RestrainType == 0)
				{
					moonFluxCandidateState2.oh0E1qRXarH.UnionWith(oh0E1qRXarH3);
				}
				goto IL_0de3;
				IL_115b:
				flag7 = false;
				goto IL_110a;
				IL_11b0:
				DAhHyOeR3kg(CS_0024_003C_003E8__locals153.G1cubXgVQqI, attackAffect.HpVar, attackAffect, attackAffect.IsPp);
				if (attackAffect.HasAllHp)
				{
					for (int num13 = 0; num13 < Math.Min(6, attackAffect.AllSpiritsHp.Count); num13++)
					{
						DAhHyOeR3kg(new Pet(attackAffect.Id, (byte)(num13 + 1)), new HpVar(1, 0, attackAffect.AllSpiritsHp[num13]), attackAffect, P_3: false, P_4: true);
					}
				}
				continue;
				IL_1168:
				flag6 = flag5;
				if (!flag6)
				{
					goto IL_10da;
				}
				int property = combatSkill.Property;
				if (property != 2)
				{
					switch (property)
					{
					case 7:
					case 13:
					case 17:
					case 19:
					case 20:
					case 21:
						break;
					default:
						goto IL_115b;
					}
				}
				flag7 = true;
				goto IL_110a;
			}
			skillType = CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillType;
			flag6 = ((skillType == 1 || skillType == 5) ? true : false);
			if (flag6 && PxmHy0uckOk(CS_0024_003C_003E8__locals152.rQtubmQq1ZB) && CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseId != CS_0024_003C_003E8__locals152.rQtubmQq1ZB.DefenseId)
			{
				MoonFluxCandidateState moonFluxCandidateState3 = zK0HyEryTHC(CS_0024_003C_003E8__locals152.RBWubZL5PYj);
				if (moonFluxCandidateState3 != null && moonFluxCandidateState3.OnhE1vNoxP6 > kjUHytKJjn4 && !GpyHyIEHCYY.Contains(CS_0024_003C_003E8__locals152.RBWubZL5PYj) && (cLBHyrkth4d(CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId, combatSkill?.Description ?? "") || HLDHy5eBdAm(CS_0024_003C_003E8__locals152.rQtubmQq1ZB, CS_0024_003C_003E8__locals152.RBWubZL5PYj, moonFluxCandidateState3)))
				{
					bool flag9 = HLDHy5eBdAm(CS_0024_003C_003E8__locals152.rQtubmQq1ZB, CS_0024_003C_003E8__locals152.RBWubZL5PYj, moonFluxCandidateState3);
					MXHHycThMaV(CS_0024_003C_003E8__locals152.RBWubZL5PYj, moonFluxCandidateState3, p_2, flag9);
					GpyHyIEHCYY.Add(CS_0024_003C_003E8__locals152.RBWubZL5PYj);
					HashSet<Plan> oh0E1qRXarH4 = moonFluxCandidateState3.oh0E1qRXarH;
					IdIHy6m3Nao(CS_0024_003C_003E8__locals152.RBWubZL5PYj, moonFluxCandidateState3, delegate(Plan x)
					{
						Plan result2 = x;
						result2.DvoE1S4YXK4(Math.Max(0, x.AOKE1MHydhi() - 1));
						return result2;
					});
					if (!flag9)
					{
						moonFluxCandidateState3.oh0E1qRXarH.UnionWith(oh0E1qRXarH4);
						moonFluxCandidateState3.hyRE1mATSrd = true;
					}
				}
			}
			if (flag3 && moonFluxCandidateState != null)
			{
				if (RLHHyLYrA3H(CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId))
				{
					IdIHy6m3Nao(CS_0024_003C_003E8__locals152.KkuubUWa4lj, moonFluxCandidateState, delegate(Plan x)
					{
						Plan result2 = x;
						result2.LFnE1rLYjif((x.AOKE1MHydhi() == 0) ? Math.Min(3, x.T9tE1cTBv23() + 1) : x.T9tE1cTBv23());
						return result2;
					}, P_3: true);
					bool flag10 = !CS_0024_003C_003E8__locals152.rQtubmQq1ZB.IsMiss && CS_0024_003C_003E8__locals152.rQtubmQq1ZB.AttackAffects.Any(delegate(AttackAffect af)
					{
						int num14 = ((af.Id != CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseId && (af.HpVar.HitTimes > 0 || !af.IsPp)) ? 1 : 0);
						bool flag12 = (byte)num14 != 0;
						if (flag12)
						{
							sbyte restrainType2 = af.RestrainType;
							bool flag13 = (((uint)(restrainType2 - -3) <= 1u || (uint)(restrainType2 - 1) <= 2u) ? true : false);
							flag12 = flag13;
						}
						return flag12 && af.HpVar.HpV < 0;
					});
					if (!CS_0024_003C_003E8__locals152.rQtubmQq1ZB.IsMiss)
					{
						HashSet<Plan> oh0E1qRXarH5 = moonFluxCandidateState.oh0E1qRXarH;
						IdIHy6m3Nao(CS_0024_003C_003E8__locals152.KkuubUWa4lj, moonFluxCandidateState, delegate(Plan x)
						{
							Plan result2 = x;
							result2.sE8E18fOShF(Math.Min(3, x.YQ1E1LKMmDY() + 1));
							result2.USFE1JWZdqd(Math.Min(5, x.AXbE1DDtqUS() + 1));
							return result2;
						}, P_3: true);
						if (!flag10)
						{
							moonFluxCandidateState.oh0E1qRXarH.UnionWith(oh0E1qRXarH5);
						}
					}
					if (CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId == 3382 && aEaHyq8gOlS.GetValueOrDefault(CS_0024_003C_003E8__locals152.rQtubmQq1ZB.OffenseId) == 2)
					{
						IdIHy6m3Nao(CS_0024_003C_003E8__locals152.KkuubUWa4lj, moonFluxCandidateState, delegate(Plan x)
						{
							Plan result2 = x;
							result2.USFE1JWZdqd(Math.Min(5, x.AXbE1DDtqUS() + 1));
							return result2;
						}, P_3: true);
					}
				}
				if (CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId == 3381)
				{
					IdIHy6m3Nao(CS_0024_003C_003E8__locals152.KkuubUWa4lj, moonFluxCandidateState, delegate(Plan x)
					{
						Plan result2 = x;
						result2.USFE1JWZdqd(0);
						return result2;
					});
				}
			}
			if (CS_0024_003C_003E8__locals152.rQtubmQq1ZB.Weather != 0)
			{
				FraHyCWV2Lm = CS_0024_003C_003E8__locals152.rQtubmQq1ZB.Weather;
				iTJHyhXoaFc = kjUHytKJjn4 + CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillBgFlag;
			}
			continue;
			IL_1f66:
			if (CS_0024_003C_003E8__locals152.rQtubmQq1ZB.SkillId == 3382)
			{
				if (FraHyCWV2Lm != 0 && FraHyCWV2Lm != 3 && iTJHyhXoaFc > kjUHytKJjn4)
				{
					bool flag11 = moonFluxCandidateState.oh0E1qRXarH.Any((Plan x) => x.AOKE1MHydhi() > 0);
					IdIHy6m3Nao(CS_0024_003C_003E8__locals152.KkuubUWa4lj, moonFluxCandidateState, delegate(Plan x)
					{
						Plan result2 = x;
						result2.DvoE1S4YXK4(Math.Max(0, x.AOKE1MHydhi() - 1));
						return result2;
					});
					if (flag11)
					{
						FraHyCWV2Lm = 0;
						iTJHyhXoaFc = 0u;
					}
				}
				IdIHy6m3Nao(CS_0024_003C_003E8__locals152.KkuubUWa4lj, moonFluxCandidateState, delegate(Plan x)
				{
					Plan result2 = x;
					result2.A5dE1FyOeMD(P_0: true);
					return result2;
				});
			}
			goto IL_17af;
		}
		htRHyYFlyVE();
		trace?.Invoke($"moon-flux round={kjUHytKJjn4} sources={FQIHyiHxNmR.Count}");
	}

	private void yDwHyMhLpQM(FightResult P_0)
	{
		CombatResultInfo combatResInfo = P_0.CombatResInfo;
		if ((combatResInfo == null || combatResInfo.Finished != 0) && !P_0.Blocks.Any(delegate(FightBlock block)
		{
			object value = block.Value;
			return (value is AttackResInfo || value is BuffAffect) ? true : false;
		}))
		{
			return;
		}
		foreach (IGrouping<Pet, Reduction> item in from r in w0tHyns6Uvr.Values
			where r.TV7EfyH3jaq() && r.ToYE1kVp3DB() <= kjUHytKJjn4 && kjUHytKJjn4 < r.IHrE1TTuimR()
			group r by r.Source)
		{
			ContinuationEffectNotice continuationEffectNotice = null;
			foreach (Reduction item2 in from r in item
				orderby r.zwEE1fD6ixB(), r.ToYE1kVp3DB() descending
				select r)
			{
				SpiritState spiritState = W8gHybO7nCd(item2.Target);
				if (spiritState != null && spiritState.Id != 0 && !spiritState.Died)
				{
					ContinuationEffectNotice continuationEffectNotice2 = new ContinuationEffectNotice(kjUHytKJjn4, 0, item2.Source.KuyE1yZ9keG(), item2.Source.bQxE10tYgyU(), 3379u, (int)(kjUHytKJjn4 - item2.ToYE1kVp3DB() + 1));
					FightSettlementContext fightSettlementContext = atcHymwJYlI;
					if ((fightSettlementContext == null || fightSettlementContext.KI5gUvN5i5W(continuationEffectNotice2)) && aSOHyWuBvg8.Add((item2.Source, item2.zwEE1fD6ixB())) && (object)continuationEffectNotice == null)
					{
						continuationEffectNotice = continuationEffectNotice2;
					}
				}
			}
			if ((object)continuationEffectNotice != null)
			{
				tOVHyZg0jK1.Add(continuationEffectNotice);
			}
		}
	}

	internal IEnumerable<ContinuationEffectNotice> qrQHySJdIyM(uint P_0)
	{
		CallbackScope56_0 CS_0024_003C_003E8__locals2 = new CallbackScope56_0();
		CS_0024_003C_003E8__locals2.q2wubQPXw3v = P_0;
		return tOVHyZg0jK1.Where((ContinuationEffectNotice notice) => notice.Round == CS_0024_003C_003E8__locals2.q2wubQPXw3v);
	}

	private static bool xPpHyxuJFFH(AttackResInfo P_0, Pet P_1, MoonFluxCandidateState P_2, int P_3)
	{
		CallbackScope57_0 CS_0024_003C_003E8__locals4 = new CallbackScope57_0();
		if (!P_0.IsMiss && P_1.KuyE1yZ9keG() == P_0.DefenseId && P_1.bQxE10tYgyU() == P_0.DefenseIndex && P_3 < P_0.AttackAffects.Count && P_2.oh0E1qRXarH.Count != 0)
		{
			CS_0024_003C_003E8__locals4.A9mub2rj7lW = P_2.oh0E1qRXarH.First().AOKE1MHydhi();
			if (CS_0024_003C_003E8__locals4.A9mub2rj7lW > 1 && !P_2.oh0E1qRXarH.Any((Plan plan) => plan.AOKE1MHydhi() != CS_0024_003C_003E8__locals4.A9mub2rj7lW))
			{
				int num = (CS_0024_003C_003E8__locals4.A9mub2rj7lW - 1) * ((P_0.OtherDetreat == 0) ? 100 : P_0.OtherDetreat) / 100;
				AttackAffect attackAffect = P_0.AttackAffects[P_3];
				if (num > 0 && attackAffect.Id == P_1.KuyE1yZ9keG() && attackAffect.Index == P_1.bQxE10tYgyU() && !attackAffect.IsPp)
				{
					HpVar hpVar = attackAffect.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes == 1 && hpVar.HpLeft > 0)
					{
						return attackAffect.HpVar.HpV == num;
					}
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private void MXHHycThMaV(Pet P_0, MoonFluxCandidateState P_1, int P_2, bool P_3)
	{
		FightSettlementContext fightSettlementContext = atcHymwJYlI;
		if ((fightSettlementContext == null || fightSettlementContext.xrRgUqoOviR(P_2, P_0.KuyE1yZ9keG(), P_0.bQxE10tYgyU(), 3378u)) && P_1.rgWE1BGPcZR != 0 && LI2HyF0Cac4.GetValueOrDefault(P_0.KuyE1yZ9keG()) == P_0.bQxE10tYgyU() && Tv5Hy7x8HQB.GetValueOrDefault(P_0) > 0 && !P_1.oh0E1qRXarH.All((Plan plan) => plan.AOKE1MHydhi() == 0))
		{
			if (!P_3)
			{
				P_1.O2PE1Zl6yGt = null;
			}
			else if (P_1.jThE1j723fD != kjUHytKJjn4)
			{
				P_1.jThE1j723fD = kjUHytKJjn4;
				P_1.O2PE1Zl6yGt++;
				tOVHyZg0jK1.Add(new ContinuationEffectNotice(kjUHytKJjn4, P_2, P_0.KuyE1yZ9keG(), P_0.bQxE10tYgyU(), 3378u, P_1.O2PE1Zl6yGt.GetValueOrDefault(), Permanent: false, IsGuard: false, IsExpiry: false, OnDeath: false, BroadcastContinuationKind.ConditionalSettlement));
			}
		}
	}

	private static bool cLBHyrkth4d(uint P_0, string P_1)
	{
		if (P_0 != 3379)
		{
			return Regex.IsMatch(P_1, "(?:睡眠|麻醉|冰冻|混乱|恐惧|迷惑|束缚)对手|(?:令|使|让)对手.{0,8}(?:睡眠|麻醉|冰冻|混乱|恐惧|迷惑|束缚)");
		}
		return true;
	}

	private static bool HLDHy5eBdAm(AttackResInfo P_0, Pet P_1, MoonFluxCandidateState P_2)
	{
		CallbackScope60_0 CS_0024_003C_003E8__locals8 = new CallbackScope60_0();
		CS_0024_003C_003E8__locals8.JOHubptpt26 = P_1;
		if (P_0.OffenseType != 2 || P_0.SkillId != 1002 || P_0.IsMiss)
		{
			return false;
		}
		CS_0024_003C_003E8__locals8.opDubThPqAm = P_0.AttackAffects.Where(delegate(AttackAffect f)
		{
			if (f.Id == CS_0024_003C_003E8__locals8.JOHubptpt26.KuyE1yZ9keG() && f.Index == CS_0024_003C_003E8__locals8.JOHubptpt26.bQxE10tYgyU() && f.HpVar.HitTimes == 1)
			{
				short hpV = f.HpVar.HpV;
				if (hpV >= 0)
				{
					return hpV <= 4;
				}
				return false;
			}
			return false;
		}).ToArray();
		if (CS_0024_003C_003E8__locals8.opDubThPqAm.Length != 1)
		{
			return false;
		}
		CS_0024_003C_003E8__locals8.bNhubs9QtF9 = ((P_0.OtherDetreat == 0) ? 100 : P_0.OtherDetreat);
		if (P_2.oh0E1qRXarH.Count > 0)
		{
			return P_2.oh0E1qRXarH.All((Plan p) => p.AOKE1MHydhi() > 0 && Math.Max(0, p.AOKE1MHydhi() - 1) * CS_0024_003C_003E8__locals8.bNhubs9QtF9 / 100 == CS_0024_003C_003E8__locals8.opDubThPqAm[0].HpVar.HpV);
		}
		return false;
	}

	private bool RLHHyLYrA3H(uint P_0)
	{
		int? num = h53HyU2OnpE?.Skill(P_0)?.DamageType;
		int? num2 = num;
		bool flag;
		if (num2.HasValue)
		{
			int valueOrDefault = num2.GetValueOrDefault();
			if ((uint)(valueOrDefault - 1) <= 1u)
			{
				flag = true;
				goto IL_008d;
			}
		}
		flag = false;
		goto IL_008d;
		IL_008d:
		bool flag2 = flag;
		if (!flag2)
		{
			bool flag3 = ((P_0 - 3379 <= 1 || P_0 == 3382) ? true : false);
			flag2 = flag3;
		}
		return flag2;
	}

	private int GDLHy83q6LB(AttackResInfo P_0)
	{
		if (P_0.SkillId == 2434)
		{
			return 4;
		}
		uint skillId = P_0.SkillId;
		if (skillId == 3491 || skillId == 3911)
		{
			return 3;
		}
		if (P_0.SkillId == 3268)
		{
			return Math.Clamp(2 + ((P_0.OffenseId == miJHyebOhrW.MyUin) ? miJHyebOhrW.RivalSpirits : miJHyebOhrW.MySpirits).Sum((SpiritState s) => s.GangB), 2, 5);
		}
		object obj = h53HyU2OnpE?.Skill(P_0.SkillId)?.Description;
		if (obj == null)
		{
			obj = "";
		}
		Match match = Regex.Match((string)obj, "连续\\s*([2-9二三四五六七八九])\\s*回合发动");
		if (match.Success)
		{
			char c = match.Groups[1].Value[0];
			if (!char.IsAsciiDigit(c))
			{
				return "〇一二三四五六七八九".IndexOf(c);
			}
			return c - 48;
		}
		return 0;
	}

	private void DAhHyOeR3kg(Pet P_0, HpVar P_1, object P_2, bool P_3 = false, bool P_4 = false)
	{
		if (P_1.HitTimes == 0 && (P_3 || P_1.HpV == 0))
		{
			return;
		}
		Tv5Hy7x8HQB[P_0] = P_1.HpLeft;
		if (!FQIHyiHxNmR.TryGetValue(P_0, out var value))
		{
			return;
		}
		if (P_1.HpLeft == 0)
		{
			FightSettlementContext fightSettlementContext = atcHymwJYlI;
			if (fightSettlementContext == null || !fightSettlementContext.zd7gUWanvpd(P_2, P_0.bQxE10tYgyU(), P_4))
			{
				value.rgWE1BGPcZR = 0u;
			}
		}
		if (!J8EHygQ1Z2w(P_0))
		{
			return;
		}
		if (P_1.HpLeft == 0)
		{
			value.qnUE1UVnb8Q = true;
		}
		if (P_1.HpLeft > 0 && value.qnUE1UVnb8Q)
		{
			HashSet<Plan> oh0E1qRXarH = value.oh0E1qRXarH;
			IdIHy6m3Nao(P_0, value, delegate(Plan x)
			{
				Plan result = x;
				result.B9KE14mGvHL(P_0: true);
				return result;
			}, P_3: true);
			value.oh0E1qRXarH.UnionWith(oh0E1qRXarH);
			value.qnUE1UVnb8Q = false;
		}
	}

	private static string YMFHyDByYpn(IEnumerable<int> P_0)
	{
		int[] array = P_0.Distinct().Order().ToArray();
		if (array.Length != 1)
		{
			return $"{array[0]}～{array[^1]}（待确认）";
		}
		return array[0].ToString();
	}

	private static string a7GHyJjHNle(IEnumerable<int> P_0)
	{
		int[] array = P_0.Distinct().Order().ToArray();
		if (array.Length != 1)
		{
			return $"{array[0]}–{array[^1]}";
		}
		return array[0].ToString();
	}

	public (int MoonMin, int MoonMax, int PowerMin, int PowerMax, int SolidMin, int SolidMax, int HealMin, int HealMax)? Read(uint uid, byte index)
	{
		if (!FQIHyiHxNmR.TryGetValue(new Pet(uid, index), out var value))
		{
			return null;
		}
		return (value.oh0E1qRXarH.Min((Plan x) => x.AOKE1MHydhi()), value.oh0E1qRXarH.Max((Plan x) => x.AOKE1MHydhi()), value.oh0E1qRXarH.Min((Plan x) => x.T9tE1cTBv23()), value.oh0E1qRXarH.Max((Plan x) => x.T9tE1cTBv23()), value.oh0E1qRXarH.Min((Plan x) => x.YQ1E1LKMmDY()), value.oh0E1qRXarH.Max((Plan x) => x.YQ1E1LKMmDY()), value.oh0E1qRXarH.Min((Plan x) => x.AXbE1DDtqUS()), value.oh0E1qRXarH.Max((Plan x) => x.AXbE1DDtqUS()));
	}

	private void U1jHydYwXVv()
	{
		foreach (SpiritState item in miJHyebOhrW.MySpirits.Concat(miJHyebOhrW.RivalSpirits))
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("moon/", StringComparison.Ordinal)).ToArray();
			foreach (string key in array)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
	}

	private bool htRHyYFlyVE()
	{
		CallbackScope68_0 CS_0024_003C_003E8__locals6 = new CallbackScope68_0();
		string text = string.Join('|', miJHyebOhrW.MySpirits.Concat(miJHyebOhrW.RivalSpirits).SelectMany((SpiritState s) => s.TalentDisplayMarks.Where((KeyValuePair<string, TalentDisplayMark> x) => x.Key.StartsWith("moon/", StringComparison.Ordinal))).Select(delegate(KeyValuePair<string, TalentDisplayMark> x)
		{
			KeyValuePair<string, TalentDisplayMark> keyValuePair = x;
			return keyValuePair.Value.Tip;
		}));
		U1jHydYwXVv();
		CS_0024_003C_003E8__locals6.JyKub17xiAq = Math.Max(kjUHytKJjn4, PTJHywMOOBU);
		foreach (KeyValuePair<Pet, MoonFluxCandidateState> item in FQIHyiHxNmR)
		{
			item.Deconstruct(out var key, out var value);
			Pet p_ = key;
			MoonFluxCandidateState moonFluxCandidateState = value;
			SpiritState spiritState = W8gHybO7nCd(p_);
			if (spiritState == null)
			{
				continue;
			}
			string text2 = "望月：" + YMFHyDByYpn(moonFluxCandidateState.oh0E1qRXarH.Select((Plan x) => x.AOKE1MHydhi())) + "层（换下清空，冰雹下重置为2层）";
			if (J8EHygQ1Z2w(p_))
			{
				text2 += $"\n无望月累计增幅：{YMFHyDByYpn(moonFluxCandidateState.oh0E1qRXarH.Select((Plan x) => x.T9tE1cTBv23()))} / 3次；威力+{YMFHyDByYpn(moonFluxCandidateState.oh0E1qRXarH.Select((Plan x) => 40 * x.T9tE1cTBv23()))}点。";
				text2 += $"\n血脉固伤：{YMFHyDByYpn(moonFluxCandidateState.oh0E1qRXarH.Select((Plan x) => x.YQ1E1LKMmDY()))} / 3层；当前公式档位{YMFHyDByYpn(moonFluxCandidateState.oh0E1qRXarH.Select((Plan x) => 40 + 10 * x.T9tE1cTBv23()))}点（40+10×无望月累计增幅次数）。既有层合计待确认：旧层是否同步更新未公开；首次血脉复起后另+30点。";
				text2 = text2 + "\n血脉自身回复效果：" + YMFHyDByYpn(moonFluxCandidateState.oh0E1qRXarH.Select((Plan x) => 100 - 10 * x.AXbE1DDtqUS())) + "%（最多降低50%；其他来源另算）。";
				text2 = text2 + "\n首次复起：" + (moonFluxCandidateState.oh0E1qRXarH.All((Plan x) => x.FkoE1YxwCDu()) ? "已观察复起；复活额外固伤+30" : (moonFluxCandidateState.oh0E1qRXarH.Any((Plan x) => x.FkoE1YxwCDu()) ? "已观察复起，是否由首次血脉复起触发待确认" : (moonFluxCandidateState.qnUE1UVnb8Q ? "已观察归零，等待后续复起回包" : "尚未观察触发")));
				text2 += "\n累计威力、固伤层数与血脉自身降疗均换下重置；首次血脉复起后的额外30固伤全局保留。";
				text2 += "\n控制免疫：持有望月或异常时生效；烧伤/中毒/剧毒/诅咒掉血转为等额回复。";
				if (!kXgHyyqV6PD(p_))
				{
					text2 += "\n对方血脉未公开：保留携带/未携带候选。";
				}
			}
			else
			{
				text2 += "\n本局未确认觉醒盈亏流转：只跟踪技能望月，不套用血脉累计加成。";
			}
			text2 = text2 + "\n下次主动威力先手+1：" + (moonFluxCandidateState.oh0E1qRXarH.All((Plan x) => x.k2HE1igmKer()) ? "已准备" : (moonFluxCandidateState.oh0E1qRXarH.Any((Plan x) => x.k2HE1igmKer()) ? "待确认" : "无"));
			if (moonFluxCandidateState.OnhE1vNoxP6 > CS_0024_003C_003E8__locals6.JyKub17xiAq)
			{
				text2 += $"\n雪域誓约保护：还剩{moonFluxCandidateState.OnhE1vNoxP6 - CS_0024_003C_003E8__locals6.JyKub17xiAq}回合；威力减伤25%，每回合两项独立消耗望月。";
			}
			if (moonFluxCandidateState.hyRE1mATSrd)
			{
				text2 += "\n部分控制尝试未直接公开，望月保留消耗候选。";
			}
			text2 += "\n云行/素晖的≤80%与≤70%分支需实际回复系数；不由溢出回血反推，不把触发条件画成已生效图标。";
			string text3 = "望月 " + a7GHyJjHNle(moonFluxCandidateState.oh0E1qRXarH.Select((Plan x) => x.AOKE1MHydhi()));
			if (J8EHygQ1Z2w(p_))
			{
				text3 = text3 + " · 增威 " + a7GHyJjHNle(moonFluxCandidateState.oh0E1qRXarH.Select((Plan x) => 40 * x.T9tE1cTBv23())) + "点 · 固伤 " + a7GHyJjHNle(moonFluxCandidateState.oh0E1qRXarH.Select((Plan x) => x.YQ1E1LKMmDY())) + "层";
			}
			spiritState.TalentDisplayMarks["moon/self"] = new TalentDisplayMark("moon_flux", text2, null, HoverOnly: true, text3);
		}
		(string, uint)[] array = w0tHyns6Uvr.Where(delegate(KeyValuePair<(string, uint), Reduction> x)
		{
			KeyValuePair<(string, uint), Reduction> keyValuePair = x;
			return keyValuePair.Value.IHrE1TTuimR() <= CS_0024_003C_003E8__locals6.JyKub17xiAq;
		}).Select(delegate(KeyValuePair<(string, uint), Reduction> x)
		{
			KeyValuePair<(string, uint), Reduction> keyValuePair = x;
			return keyValuePair.Key;
		}).ToArray();
		foreach ((string, uint) key2 in array)
		{
			w0tHyns6Uvr.Remove(key2);
		}
		foreach (IGrouping<string, Reduction> item2 in w0tHyns6Uvr.GroupBy(delegate(KeyValuePair<(string, uint), Reduction> x)
		{
			KeyValuePair<(string, uint), Reduction> keyValuePair = x;
			return keyValuePair.Key.Item1;
		}, delegate(KeyValuePair<(string, uint), Reduction> x)
		{
			KeyValuePair<(string, uint), Reduction> keyValuePair = x;
			return keyValuePair.Value;
		}))
		{
			Reduction reduction = (from x in item2
				orderby x.TV7EfyH3jaq() descending, x.ToYE1kVp3DB()
				select x).First();
			SpiritState spiritState2 = W8gHybO7nCd(reduction.Target);
			if (spiritState2 != null)
			{
				uint value2 = reduction.IHrE1TTuimR() - Math.Max(CS_0024_003C_003E8__locals6.JyKub17xiAq, reduction.ToYE1kVp3DB());
				string value3 = ((reduction.zwEE1fD6ixB() == 100 && reduction.ToYE1kVp3DB() > CS_0024_003C_003E8__locals6.JyKub17xiAq) ? "下回合生效" : $"还剩{value2}回合");
				string tip = $"精力回复量降低{reduction.zwEE1fD6ixB()}点（伊西希斯·擎琼引雪）\n{value3}。" + (reduction.TV7EfyH3jaq() ? "" : "\n条件/剩余望月待确认，可能生效。");
				string count = (reduction.TV7EfyH3jaq() ? value2.ToString() : "?");
				object obj = ((!reduction.TV7EfyH3jaq()) ? "" : $"回复-{reduction.zwEE1fD6ixB()}点·{value2}回合");
				string summary = (string)obj;
				spiritState2.TalentDisplayMarks[item2.Key] = new TalentDisplayMark("healing_down", tip, count, HoverOnly: false, summary)
				{
					FlatHealingReduction = true
				};
			}
		}
		string text4 = string.Join('|', miJHyebOhrW.MySpirits.Concat(miJHyebOhrW.RivalSpirits).SelectMany((SpiritState s) => s.TalentDisplayMarks.Where((KeyValuePair<string, TalentDisplayMark> x) => x.Key.StartsWith("moon/", StringComparison.Ordinal))).Select(delegate(KeyValuePair<string, TalentDisplayMark> x)
		{
			KeyValuePair<string, TalentDisplayMark> keyValuePair = x;
			return keyValuePair.Value.Tip;
		}));
		return text != text4;
	}

	[CompilerGenerated]
	private bool jvLHy4lBbbe(Reduction P_0)
	{
		if (P_0.TV7EfyH3jaq() && P_0.ToYE1kVp3DB() <= kjUHytKJjn4)
		{
			return kjUHytKJjn4 < P_0.IHrE1TTuimR();
		}
		return false;
	}

	static MoonFluxMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
