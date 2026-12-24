using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class FlatHealingMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint gxCEZJtU6bS = P_0;

		[CompilerGenerated]
		private byte R4ZEZdvsMXG = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint sCMEZrwJeOD()
		{
			return gxCEZJtU6bS;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v3fEZ5D6DgN(uint P_0)
		{
			gxCEZJtU6bS = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte GcvEZ8ZTLwm()
		{
			return R4ZEZdvsMXG;
		}

		[SpecialName]
		[CompilerGenerated]
		public void gnBEZOKjmMt(byte P_0)
		{
			R4ZEZdvsMXG = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (pCyEZxZcl0M(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool pCyEZxZcl0M(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(sCMEZrwJeOD().ToString());
			P_0.Append(", Index = ");
			P_0.Append(GcvEZ8ZTLwm().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(gxCEZJtU6bS) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(R4ZEZdvsMXG);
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
			if (EqualityComparer<uint>.Default.Equals(gxCEZJtU6bS, P_0.gxCEZJtU6bS))
			{
				return EqualityComparer<byte>.Default.Equals(R4ZEZdvsMXG, P_0.R4ZEZdvsMXG);
			}
			return false;
		}

		[CompilerGenerated]
		public void T4BEZcQnJ4h(out uint P_0, out byte P_1)
		{
			P_0 = sCMEZrwJeOD();
			P_1 = GcvEZ8ZTLwm();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Reduction : IEquatable<Reduction>
	{

		[CompilerGenerated]
		private Type nnJEZ7jK7Pf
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
		private uint H5IEUykx37F;

		[CompilerGenerated]
		private int WwZEUg16Wwm;

		[CompilerGenerated]
		private uint Tx4EUHjMWjQ;

		[CompilerGenerated]
		private bool SXpEU06oyoi;

		[CompilerGenerated]
		private bool mqmEUEBDd1U;

		[CompilerGenerated]
		private bool xBqEUuPYHoI;

		[CompilerGenerated]
		private bool z8KEUKWDgq1;

		[CompilerGenerated]
		private bool pLBEUP3G2pq;

		[CompilerGenerated]
		private int? AZCEUGcbbFM;

		public Reduction(Pet P_0, Pet P_1, uint P_2, int P_3, uint P_4, bool P_5 = false, bool P_6 = false, bool P_7 = true, bool P_8 = false, bool P_9 = false, int? P_10 = null)
		{
			this.Source = P_0;
			this.Target = P_1;
			H5IEUykx37F = P_2;
			WwZEUg16Wwm = P_3;
			Tx4EUHjMWjQ = P_4;
			SXpEU06oyoi = P_5;
			mqmEUEBDd1U = P_6;
			xBqEUuPYHoI = P_7;
			z8KEUKWDgq1 = P_8;
			pLBEUP3G2pq = P_9;
			AZCEUGcbbFM = P_10;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint V4lEZlPCNxS()
		{
			return H5IEUykx37F;
		}

		[SpecialName]
		[CompilerGenerated]
		public void heWEZICnvqp(uint P_0)
		{
			H5IEUykx37F = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int XsNEZqeHJf6()
		{
			return WwZEUg16Wwm;
		}

		[SpecialName]
		[CompilerGenerated]
		public void xbTEZvq5go4(int P_0)
		{
			WwZEUg16Wwm = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint DaOEZjqOfbT()
		{
			return Tx4EUHjMWjQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Po4EZZU4YLr(uint P_0)
		{
			Tx4EUHjMWjQ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool OKVEZmdB6B4()
		{
			return SXpEU06oyoi;
		}

		[SpecialName]
		[CompilerGenerated]
		public void A2uEZtXUmHn(bool P_0)
		{
			SXpEU06oyoi = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool WR9EZC5BdOu()
		{
			return mqmEUEBDd1U;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bkEEZheiHrk(bool P_0)
		{
			mqmEUEBDd1U = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool KSGEZR8T1op()
		{
			return xBqEUuPYHoI;
		}

		[SpecialName]
		[CompilerGenerated]
		public void GQdEZQAN10a(bool P_0)
		{
			xBqEUuPYHoI = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool CeFEZ23uniR()
		{
			return z8KEUKWDgq1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void KQ3EZ972SJH(bool P_0)
		{
			z8KEUKWDgq1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool dX4EZpNdMED()
		{
			return pLBEUP3G2pq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void dS5EZsptOt8(bool P_0)
		{
			pLBEUP3G2pq = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int? iavEZAbmPR5()
		{
			return AZCEUGcbbFM;
		}

		[SpecialName]
		[CompilerGenerated]
		public void C9hEZ1J0d1d(int? P_0)
		{
			AZCEUGcbbFM = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Reduction");
			stringBuilder.Append(" { ");
			if (XZVEZ4M98Qk(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool XZVEZ4M98Qk(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(V4lEZlPCNxS().ToString());
			P_0.Append(", Amount = ");
			P_0.Append(XsNEZqeHJf6().ToString());
			P_0.Append(", End = ");
			P_0.Append(DaOEZjqOfbT().ToString());
			P_0.Append(", NextHeal = ");
			P_0.Append(OKVEZmdB6B4().ToString());
			P_0.Append(", BothLeave = ");
			P_0.Append(WR9EZC5BdOu().ToString());
			P_0.Append(", Certain = ");
			P_0.Append(KSGEZR8T1op().ToString());
			P_0.Append(", ActionWindow = ");
			P_0.Append(CeFEZ23uniR().ToString());
			P_0.Append(", PreviewHidden = ");
			P_0.Append(dX4EZpNdMED().ToString());
			P_0.Append(", FinalPenPhase = ");
			P_0.Append(iavEZAbmPR5().ToString());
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
			if ((object)P_0 == P_1)
			{
				return true;
			}
			return P_0?.Equals(P_1) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((((((((EqualityComparer<Type>.Default.GetHashCode(nnJEZ7jK7Pf) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Source)) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(H5IEUykx37F)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(WwZEUg16Wwm)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Tx4EUHjMWjQ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(SXpEU06oyoi)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(mqmEUEBDd1U)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(xBqEUuPYHoI)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(z8KEUKWDgq1)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(pLBEUP3G2pq)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(AZCEUGcbbFM);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Reduction);
		}

		[CompilerGenerated]
		public bool Equals(Reduction? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && nnJEZ7jK7Pf == P_0.nnJEZ7jK7Pf && EqualityComparer<Pet>.Default.Equals(this.Source, P_0.Source) && EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target) && EqualityComparer<uint>.Default.Equals(H5IEUykx37F, P_0.H5IEUykx37F) && EqualityComparer<int>.Default.Equals(WwZEUg16Wwm, P_0.WwZEUg16Wwm) && EqualityComparer<uint>.Default.Equals(Tx4EUHjMWjQ, P_0.Tx4EUHjMWjQ) && EqualityComparer<bool>.Default.Equals(SXpEU06oyoi, P_0.SXpEU06oyoi) && EqualityComparer<bool>.Default.Equals(mqmEUEBDd1U, P_0.mqmEUEBDd1U) && EqualityComparer<bool>.Default.Equals(xBqEUuPYHoI, P_0.xBqEUuPYHoI) && EqualityComparer<bool>.Default.Equals(z8KEUKWDgq1, P_0.z8KEUKWDgq1) && EqualityComparer<bool>.Default.Equals(pLBEUP3G2pq, P_0.pLBEUP3G2pq))
				{
					return EqualityComparer<int?>.Default.Equals(AZCEUGcbbFM, P_0.AZCEUGcbbFM);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Reduction XONEZekW2ek()
		{
			return new Reduction(this);
		}

		[CompilerGenerated]
		private Reduction(Reduction P_0)
		{
			this.Source = P_0.Source;
			this.Target = P_0.Target;
			H5IEUykx37F = P_0.H5IEUykx37F;
			WwZEUg16Wwm = P_0.WwZEUg16Wwm;
			Tx4EUHjMWjQ = P_0.Tx4EUHjMWjQ;
			SXpEU06oyoi = P_0.SXpEU06oyoi;
			mqmEUEBDd1U = P_0.mqmEUEBDd1U;
			xBqEUuPYHoI = P_0.xBqEUuPYHoI;
			z8KEUKWDgq1 = P_0.z8KEUKWDgq1;
			pLBEUP3G2pq = P_0.pLBEUP3G2pq;
			AZCEUGcbbFM = P_0.AZCEUGcbbFM;
		}

		[CompilerGenerated]
		public void d87EZiCReJ6(out Pet P_0, out Pet P_1, out uint P_2, out int P_3, out uint P_4, out bool P_5, out bool P_6, out bool P_7, out bool P_8, out bool P_9, out int? P_10)
		{
			P_0 = Source;
			P_1 = Target;
			P_2 = V4lEZlPCNxS();
			P_3 = XsNEZqeHJf6();
			P_4 = DaOEZjqOfbT();
			P_5 = OKVEZmdB6B4();
			P_6 = WR9EZC5BdOu();
			P_7 = KSGEZR8T1op();
			P_8 = CeFEZ23uniR();
			P_9 = dX4EZpNdMED();
			P_10 = iavEZAbmPR5();
		}

		static Reduction()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope30_0
	{
		public AttackResInfo s9XEUh9UtmX;

		static CallbackScope30_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope30_1
	{
		public AttackResInfo X3lEUQp7mLE;

		static CallbackScope30_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope39_0
	{
		public Pet K9dEU20etsV;

		static CallbackScope39_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope45_0
	{
		public Pet UskEUpUwq7P;

		public FlatHealingMechanics zr3EUsncSq8;

		static CallbackScope45_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope47_0
	{
		public Pet L14EUf3um6x;

		static CallbackScope47_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope48_0
	{
		public Pet VGhEmbhrufU;

		static CallbackScope48_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope49_0
	{
		public Pet kP5EmHjKvAT;

		static CallbackScope49_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope52_0
	{
		public uint v6iEmuo9doo;

		static CallbackScope52_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel L6igk3mb5wV;

	[CompilerGenerated]
	private BudMechanics UZEgkVmg5hv;

	internal Func<uint, byte, uint, uint, int?>? yX9gka3tBk1 { get; set; }

	private FightSettlementContext? GG6gkITnqvU;

	private readonly Dictionary<string, Reduction> IGUgkWOqi6e;

	private readonly Dictionary<uint, byte> Vv6gkqSkXHw;

	private readonly Dictionary<Pet, uint> bMHgkvTUWX1;

	private readonly Dictionary<Pet, uint> dL3gkBLtvrw;

	private readonly Dictionary<Pet, int[]> ag1gkjap3ZJ;

	private readonly Dictionary<Pet, int> wjFgkZQulgU;

	private readonly HashSet<string> yHKgkU2Auxg;

	private readonly HashSet<string> BqPgkmpFFtC;

	private readonly HashSet<uint> R7ngktDsw97;

	private readonly HashSet<uint> cSIgkwYhtKn;

	private readonly HashSet<(Pet, uint, Pet)> yRIgkCcTpOY;

	private readonly HashSet<(Pet, Pet, byte)> t6QgkhkeNlb;

	private readonly HashSet<Pet> CVcgkXDHcMr;

	private readonly Dictionary<Pet, ContinuationEffectNotice> fZTgkROU7pi;

	private readonly Dictionary<(Pet, Pet), int> LAQgkQuwTiN;

	private uint n30gkNwQ0Fm;

	private uint g9pgk2NpwYd;

	private int mcZgk9sq3k3;

	private uint iR0gkkCLSxr;

	private CombatCatalog? xZugkpfTk1N;

	public FlatHealingMechanics(CombatModel model, BudMechanics buds)
	{
		L6igk3mb5wV = model;
		UZEgkVmg5hv = buds;
		IGUgkWOqi6e = new Dictionary<string, Reduction>(StringComparer.Ordinal);
		Vv6gkqSkXHw = new Dictionary<uint, byte>();
		bMHgkvTUWX1 = new Dictionary<Pet, uint>();
		dL3gkBLtvrw = new Dictionary<Pet, uint>();
		ag1gkjap3ZJ = new Dictionary<Pet, int[]>();
		wjFgkZQulgU = new Dictionary<Pet, int>();
		yHKgkU2Auxg = new HashSet<string>(StringComparer.Ordinal);
		BqPgkmpFFtC = new HashSet<string>(StringComparer.Ordinal);
		R7ngktDsw97 = new HashSet<uint>();
		cSIgkwYhtKn = new HashSet<uint>();
		yRIgkCcTpOY = new HashSet<(Pet, uint, Pet)>();
		t6QgkhkeNlb = new HashSet<(Pet, Pet, byte)>();
		CVcgkXDHcMr = new HashSet<Pet>();
		fZTgkROU7pi = new Dictionary<Pet, ContinuationEffectNotice>();
		LAQgkQuwTiN = new Dictionary<(Pet, Pet), int>();
	}

	internal static bool ghcgk60Dmwl(CombatModel P_0, FightResult? frame, AttackResInfo P_2)
	{
		CallbackScope30_0 CS_0024_003C_003E8__locals21 = new CallbackScope30_0();
		CS_0024_003C_003E8__locals21.s9XEUh9UtmX = P_2;
		if (frame != null)
		{
			AttackResInfo[] array = frame.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>().TakeWhile((AttackResInfo a) => a != CS_0024_003C_003E8__locals21.s9XEUh9UtmX)
				.ToArray();
			AttackResInfo[] array2 = array;
			for (int num = 0; num < array2.Length; num++)
			{
				CallbackScope30_1 CS_0024_003C_003E8__locals23 = new CallbackScope30_1();
				CS_0024_003C_003E8__locals23.X3lEUQp7mLE = array2[num];
				int num2 = ((CS_0024_003C_003E8__locals23.X3lEUQp7mLE.DefenseId != CS_0024_003C_003E8__locals21.s9XEUh9UtmX.OffenseId || CS_0024_003C_003E8__locals23.X3lEUQp7mLE.DefenseIndex != CS_0024_003C_003E8__locals21.s9XEUh9UtmX.OffenseIndex || !U8SgkcnvrKE(CS_0024_003C_003E8__locals23.X3lEUQp7mLE)) ? 1 : 0);
				bool flag = (byte)num2 != 0;
				if (!flag)
				{
					byte skillType = CS_0024_003C_003E8__locals23.X3lEUQp7mLE.SkillType;
					bool flag2 = ((skillType == 1 || skillType == 5) ? true : false);
					flag = !flag2;
				}
				if (flag)
				{
					continue;
				}
				if (CS_0024_003C_003E8__locals23.X3lEUQp7mLE.SkillId == 3351)
				{
					return true;
				}
				if (CS_0024_003C_003E8__locals23.X3lEUQp7mLE.IsMiss)
				{
					continue;
				}
				uint skillId = CS_0024_003C_003E8__locals23.X3lEUQp7mLE.SkillId;
				if (skillId <= 3630)
				{
					if (skillId != 3404 && skillId != 3496 && skillId != 3630)
					{
						goto IL_026f;
					}
				}
				else if (skillId != 3732 && skillId != 3755 && skillId != 3949)
				{
					goto IL_026f;
				}
				flag = true;
				goto IL_0279;
				IL_0279:
				if (flag)
				{
					return true;
				}
				object obj = ((CS_0024_003C_003E8__locals23.X3lEUQp7mLE.OffenseId != P_0.MyUin) ? ((CS_0024_003C_003E8__locals23.X3lEUQp7mLE.OffenseId == P_0.RivalUin) ? BattleState.Find(P_0.RivalSpirits, CS_0024_003C_003E8__locals23.X3lEUQp7mLE.OffenseIndex) : null) : BattleState.Find(P_0.MySpirits, CS_0024_003C_003E8__locals23.X3lEUQp7mLE.OffenseIndex));
				SpiritState spiritState = (SpiritState)obj;
				if (spiritState == null)
				{
					continue;
				}
				if (BloodRules.HasAwakenedTalent(spiritState, 99) || BloodRules.HasAwakenedTalent(spiritState, 100))
				{
					Func<uint, bool> isPowerSkill = P_0.IsPowerSkill;
					if (isPowerSkill == null || isPowerSkill(CS_0024_003C_003E8__locals23.X3lEUQp7mLE.SkillId))
					{
						return true;
					}
				}
				if ((((IEnumerable<ushort>)spiritState.SkillIds).Contains((ushort)3931) || spiritState.Guards.Any((GuardState g) => g.SkillId == 3931 && g.Active) || array.Any((AttackResInfo p) => p.OffenseId == CS_0024_003C_003E8__locals23.X3lEUQp7mLE.OffenseId && p.OffenseIndex == CS_0024_003C_003E8__locals23.X3lEUQp7mLE.OffenseIndex && p.SkillId == 3931 && !p.IsMiss && U8SgkcnvrKE(p))) && CS_0024_003C_003E8__locals23.X3lEUQp7mLE.AttackAffects.Any(delegate(AttackAffect f)
				{
					int num3 = ((f.Id == CS_0024_003C_003E8__locals21.s9XEUh9UtmX.OffenseId && f.Index == CS_0024_003C_003E8__locals21.s9XEUh9UtmX.OffenseIndex && mF4gkxWYD8n(f) && f.HpVar.HpV < 0) ? 1 : 0);
					bool flag3 = (byte)num3 != 0;
					if (flag3)
					{
						sbyte restrainType = f.RestrainType;
						bool flag4 = (uint)(restrainType - 2) <= 1u;
						flag3 = flag4;
					}
					return flag3;
				}))
				{
					return true;
				}
				continue;
				IL_026f:
				flag = false;
				goto IL_0279;
			}
			return false;
		}
		return false;
	}

	private bool RMqgkoQM0Hp(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != L6igk3mb5wV.MyUin)
			{
				return P_0 == L6igk3mb5wV.RivalUin;
			}
			return true;
		}
		return false;
	}

	private SpiritState? BONgkMgLY0U(Pet P_0)
	{
		if (RMqgkoQM0Hp(P_0.sCMEZrwJeOD()))
		{
			return BattleState.Find((P_0.sCMEZrwJeOD() == L6igk3mb5wV.MyUin) ? L6igk3mb5wV.MySpirits : L6igk3mb5wV.RivalSpirits, P_0.GcvEZ8ZTLwm());
		}
		return null;
	}

	private bool NqEgkS5bK5x(Pet P_0)
	{
		if (bMHgkvTUWX1.GetValueOrDefault(P_0) >= n30gkNwQ0Fm && bMHgkvTUWX1.ContainsKey(P_0))
		{
			return Vv6gkqSkXHw.GetValueOrDefault(P_0.sCMEZrwJeOD()) != P_0.GcvEZ8ZTLwm();
		}
		return false;
	}

	private static bool mF4gkxWYD8n(AttackAffect P_0)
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

	private static bool U8SgkcnvrKE(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any((AttackAffect af) => !af.IsPp || mF4gkxWYD8n(af) || af.HasAllHp || af.BuffVars.Count > 0 || af.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0));
		}
		return true;
	}

	public void Reset()
	{
		O1dgk4giVrW();
		IGUgkWOqi6e.Clear();
		Vv6gkqSkXHw.Clear();
		bMHgkvTUWX1.Clear();
		dL3gkBLtvrw.Clear();
		ag1gkjap3ZJ.Clear();
		wjFgkZQulgU.Clear();
		fZTgkROU7pi.Clear();
		yHKgkU2Auxg.Clear();
		BqPgkmpFFtC.Clear();
		R7ngktDsw97.Clear();
		cSIgkwYhtKn.Clear();
		yRIgkCcTpOY.Clear();
		t6QgkhkeNlb.Clear();
		CVcgkXDHcMr.Clear();
		LAQgkQuwTiN.Clear();
		n30gkNwQ0Fm = (g9pgk2NpwYd = 0u);
		xZugkpfTk1N = null;
	}

	public void Begin()
	{
		Vv6gkqSkXHw[L6igk3mb5wV.MyUin] = (byte)L6igk3mb5wV.MyActiveIndex;
		Vv6gkqSkXHw[L6igk3mb5wV.RivalUin] = (byte)L6igk3mb5wV.RivalActiveIndex;
		mcZgk9sq3k3 = L6igk3mb5wV.State.WeatherId;
		iR0gkkCLSxr = L6igk3mb5wV.State.WeatherEndRound;
		Snapshot();
	}

	private void Snapshot()
	{
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(L6igk3mb5wV.MyUin, L6igk3mb5wV.MySpirits),
			(L6igk3mb5wV.RivalUin, L6igk3mb5wV.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				Pet key = new Pet(p_, (byte)item.Index);
				wjFgkZQulgU[key] = item.Hp;
				ag1gkjap3ZJ[key] = (int[])item.Stages.Clone();
			}
		}
	}

	private void R8Bgkr5L2Kk(uint P_0, byte P_1, bool P_2 = false)
	{
		CallbackScope39_0 CS_0024_003C_003E8__locals8 = new CallbackScope39_0();
		bool flag = !RMqgkoQM0Hp(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = BONgkMgLY0U(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = Vv6gkqSkXHw.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		CS_0024_003C_003E8__locals8.K9dEU20etsV = new Pet(P_0, valueOrDefault);
		if (P_2)
		{
			bMHgkvTUWX1[CS_0024_003C_003E8__locals8.K9dEU20etsV] = Math.Max(n30gkNwQ0Fm, L6igk3mb5wV.Round) + 1;
			bMHgkvTUWX1.Remove(new Pet(P_0, P_1));
		}
		dL3gkBLtvrw.Remove(CS_0024_003C_003E8__locals8.K9dEU20etsV);
		t6QgkhkeNlb.RemoveWhere(((Pet Source, Pet Target, byte SkillType) p) => p.Source == CS_0024_003C_003E8__locals8.K9dEU20etsV || p.Target == CS_0024_003C_003E8__locals8.K9dEU20etsV);
		string[] array = IGUgkWOqi6e.Keys.ToArray();
		string[] array2 = array;
		foreach (string key in array2)
		{
			Reduction reduction = IGUgkWOqi6e[key];
			if (!(reduction.Source != CS_0024_003C_003E8__locals8.K9dEU20etsV) || !(reduction.Target != CS_0024_003C_003E8__locals8.K9dEU20etsV))
			{
				if (reduction.WR9EZC5BdOu() || (reduction.CeFEZ23uniR() && reduction.Source == CS_0024_003C_003E8__locals8.K9dEU20etsV))
				{
					IGUgkWOqi6e.Remove(key);
					continue;
				}
				Dictionary<string, Reduction> iGUgkWOqi6e = IGUgkWOqi6e;
				Reduction reduction2 = reduction.XONEZekW2ek();
				reduction2.GQdEZQAN10a(P_0: false);
				iGUgkWOqi6e[key] = reduction2;
			}
		}
		Vv6gkqSkXHw[P_0] = P_1;
	}

	public void OnReplace(ReplaceSpirit c)
	{
		if (Vv6gkqSkXHw.Count == 0)
		{
			Begin();
		}
		R8Bgkr5L2Kk(c.Id, c.NewIndex, P_2: true);
		tsygke8sUQe();
	}

	private void Kjvgk5JhY3p(Pet P_0, Pet P_1, uint P_2, int P_3, uint P_4 = 0u, bool P_5 = false, bool P_6 = false, bool P_7 = true, bool P_8 = false, int? P_9 = null)
	{
		if (P_3 > 0)
		{
			SpiritState spiritState = BONgkMgLY0U(P_1);
			if (spiritState != null && spiritState.Id != 0 && wjFgkZQulgU.GetValueOrDefault(P_1) > 0 && !NqEgkS5bK5x(P_1))
			{
				string key = ek2gkLJaQx9(P_0, P_2, P_1);
				IGUgkWOqi6e[key] = new Reduction(P_0, P_1, P_2, P_3, P_4, P_5, P_6, P_7, P_8, P_9: false, P_9);
			}
		}
	}

	private static string ek2gkLJaQx9(Pet P_0, uint P_1, Pet P_2)
	{
		return $"flat-healing/{P_0.sCMEZrwJeOD()}/{P_0.GcvEZ8ZTLwm()}/{P_1}/{P_2.sCMEZrwJeOD()}/{P_2.GcvEZ8ZTLwm()}";
	}

	public bool BeginDecision(uint round)
	{
		g9pgk2NpwYd = Math.Max(g9pgk2NpwYd, round);
		return tsygke8sUQe();
	}

	private bool KJ2gk8UMdJg(uint P_0)
	{
		object obj = xZugkpfTk1N?.Skill(P_0);
		CombatSkill combatSkill = (CombatSkill)obj;
		if (combatSkill != null && combatSkill.PowerValue > 0)
		{
			int damageType = combatSkill.DamageType;
			if ((uint)(damageType - 1) <= 1u)
			{
				return true;
			}
		}
		return false;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null, Func<AttackResInfo, int, bool>? observedImplicit = null, Func<AttackResInfo, int, bool>? startsImplicit = null, Func<AttackResInfo, int, int?>? finalPenPhase = null)
	{
		if (result.Round < n30gkNwQ0Fm || result.Round < L6igk3mb5wV.Round)
		{
			return;
		}
		if (Vv6gkqSkXHw.Count == 0)
		{
			Begin();
		}
		xZugkpfTk1N = cat ?? xZugkpfTk1N;
		if (result.Round != n30gkNwQ0Fm)
		{
			n30gkNwQ0Fm = result.Round;
			yHKgkU2Auxg.Clear();
			BqPgkmpFFtC.Clear();
			R7ngktDsw97.Clear();
			cSIgkwYhtKn.Clear();
			yRIgkCcTpOY.Clear();
			t6QgkhkeNlb.Clear();
			CVcgkXDHcMr.Clear();
			LAQgkQuwTiN.Clear();
			Snapshot();
			fZTgkROU7pi.Clear();
			mcZgk9sq3k3 = L6igk3mb5wV.State.WeatherId;
			iR0gkkCLSxr = L6igk3mb5wV.State.WeatherEndRound;
		}
		GG6gkITnqvU = result.wi2gqyHa9Yj;
		int num = 0;
		string[] array;
		using (List<FightBlock>.Enumerator enumerator = result.Blocks.GetEnumerator())
		{
			int[] value = null;
			Reduction value2 = null;
			int phase = 0;
			while (enumerator.MoveNext())
			{
				FightBlock current = enumerator.Current;
				CallbackScope45_0 CS_0024_003C_003E8__locals45 = new CallbackScope45_0();
				CS_0024_003C_003E8__locals45.zr3EUsncSq8 = this;
				Pet pet;
				bool flag;
				bool flag2;
				AttackResInfo? attackResInfo;
				if (!(current.Value is BuffAffect p_))
				{
					if ((attackResInfo = current.Value as AttackResInfo) is null)
					{
						continue;
					}
					num++;
					if (!RMqgkoQM0Hp(attackResInfo.OffenseId))
					{
						continue;
					}
					CS_0024_003C_003E8__locals45.UskEUpUwq7P = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
					pet = new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
					if (NqEgkS5bK5x(CS_0024_003C_003E8__locals45.UskEUpUwq7P))
					{
						continue;
					}
					int num2 = (U8SgkcnvrKE(attackResInfo) ? 1 : ((observedImplicit != null) ? (observedImplicit(attackResInfo, num) ? 1 : 0) : 0));
					flag = (byte)num2 != 0;
					string item = $"{CS_0024_003C_003E8__locals45.UskEUpUwq7P}/{attackResInfo.SkillType}/{attackResInfo.SkillId}/{pet}";
					byte skillType = attackResInfo.SkillType;
					int num3 = ((skillType >= 1 && skillType <= 4 && !CombatModel.t4ggvr3bS3v(attackResInfo)) ? 1 : 0);
					flag2 = (byte)num3 != 0;
					if (flag2 && yHKgkU2Auxg.Add(item))
					{
						if (!NqEgkS5bK5x(pet))
						{
							R8Bgkr5L2Kk(pet.sCMEZrwJeOD(), pet.GcvEZ8ZTLwm());
						}
						if (attackResInfo.SkillType == 2)
						{
							uint skillId = attackResInfo.SkillId;
							if (skillId >= 1 && skillId <= 6)
							{
								R8Bgkr5L2Kk(CS_0024_003C_003E8__locals45.UskEUpUwq7P.sCMEZrwJeOD(), (byte)attackResInfo.SkillId, P_2: true);
								goto IL_162a;
							}
						}
						R8Bgkr5L2Kk(CS_0024_003C_003E8__locals45.UskEUpUwq7P.sCMEZrwJeOD(), CS_0024_003C_003E8__locals45.UskEUpUwq7P.GcvEZ8ZTLwm());
					}
					goto IL_162a;
				}
				uWGgkYW9QrR(p_);
				continue;
				IL_162a:
				bool flag3 = !R7ngktDsw97.Contains(pet.sCMEZrwJeOD());
				bool flag4 = flag2;
				if (!flag4)
				{
					int num4 = ((flag && attackResInfo.SkillType == 5) ? 1 : 0);
					bool flag5 = (byte)num4 != 0;
					if (flag5)
					{
						uint skillId = attackResInfo.SkillId;
						bool flag6 = ((skillId == 2436 || skillId == 3351 || skillId == 3496) ? true : false);
						flag5 = flag6;
					}
					flag4 = flag5;
				}
				bool flag7 = flag4;
				if (flag7)
				{
					array = IGUgkWOqi6e.Where((KeyValuePair<string, Reduction> x) => x.Value.V4lEZlPCNxS() == 3351 && x.Value.Target == CS_0024_003C_003E8__locals45.UskEUpUwq7P && x.Value.DaOEZjqOfbT() <= CS_0024_003C_003E8__locals45.zr3EUsncSq8.n30gkNwQ0Fm && !CS_0024_003C_003E8__locals45.zr3EUsncSq8.R7ngktDsw97.Contains(x.Value.Source.sCMEZrwJeOD())).Select(delegate(KeyValuePair<string, Reduction> x)
					{
						KeyValuePair<string, Reduction> keyValuePair = x;
						return keyValuePair.Key;
					}).ToArray();
					for (int num5 = 0; num5 < array.Length; num5++)
					{
						string text = array[num5];
						Dictionary<string, Reduction> iGUgkWOqi6e = IGUgkWOqi6e;
						string key = text;
						Reduction reduction = IGUgkWOqi6e[text].XONEZekW2ek();
						reduction.dS5EZsptOt8(P_0: true);
						iGUgkWOqi6e[key] = reduction;
					}
				}
				bool flag8 = attackResInfo.SkillId == 3351 && (startsImplicit?.Invoke(attackResInfo, num) ?? false);
				if (flag7 && (CVcgkXDHcMr.Add(CS_0024_003C_003E8__locals45.UskEUpUwq7P) || (flag2 && !cSIgkwYhtKn.Contains(CS_0024_003C_003E8__locals45.UskEUpUwq7P.sCMEZrwJeOD()) && (attackResInfo.SkillId != 3351 || flag8))))
				{
					array = IGUgkWOqi6e.Where((KeyValuePair<string, Reduction> x) => x.Value.CeFEZ23uniR() && x.Value.Source == CS_0024_003C_003E8__locals45.UskEUpUwq7P).Select(delegate(KeyValuePair<string, Reduction> x)
					{
						KeyValuePair<string, Reduction> keyValuePair = x;
						return keyValuePair.Key;
					}).ToArray();
					int num5 = 0;
					while (num5 < array.Length)
					{
						string key2 = array[num5];
						Reduction reduction2 = IGUgkWOqi6e[key2];
						int num7;
						if ((object)reduction2 != null && reduction2.KSGEZR8T1op())
						{
							int? num6 = reduction2.iavEZAbmPR5();
							if (num6.HasValue)
							{
								phase = num6.GetValueOrDefault();
								num7 = ((reduction2.DaOEZjqOfbT() == n30gkNwQ0Fm) ? 1 : 0);
								goto IL_1409;
							}
						}
						num7 = 0;
						goto IL_1409;
						IL_1409:
						flag4 = (byte)num7 != 0;
						if (flag4)
						{
							byte skillType = attackResInfo.SkillType;
							bool flag5 = ((skillType == 1 || skillType == 3) ? true : false);
							flag4 = flag5;
						}
						if (flag4 && (flag || attackResInfo.SkillType == 3) && Vv6gkqSkXHw.GetValueOrDefault(reduction2.Target.sCMEZrwJeOD()) == reduction2.Target.GcvEZ8ZTLwm() && wjFgkZQulgU.GetValueOrDefault(CS_0024_003C_003E8__locals45.UskEUpUwq7P) > 0 && wjFgkZQulgU.GetValueOrDefault(reduction2.Target) > 0)
						{
							fZTgkROU7pi[CS_0024_003C_003E8__locals45.UskEUpUwq7P] = new ContinuationEffectNotice(n30gkNwQ0Fm, num, CS_0024_003C_003E8__locals45.UskEUpUwq7P.sCMEZrwJeOD(), CS_0024_003C_003E8__locals45.UskEUpUwq7P.GcvEZ8ZTLwm(), reduction2.V4lEZlPCNxS(), phase, Permanent: false, IsGuard: false, IsExpiry: true);
						}
						IGUgkWOqi6e.Remove(key2);
						num5++;
					}
				}
				if (attackResInfo.SkillId == 3351 && observedImplicit != null && observedImplicit(attackResInfo, num) && !flag8)
				{
					fZTgkROU7pi.Remove(CS_0024_003C_003E8__locals45.UskEUpUwq7P);
				}
				bool flag9 = flag2 && cSIgkwYhtKn.Add(CS_0024_003C_003E8__locals45.UskEUpUwq7P.sCMEZrwJeOD()) && attackResInfo.SkillType == 1;
				if (flag2)
				{
					R7ngktDsw97.Add(CS_0024_003C_003E8__locals45.UskEUpUwq7P.sCMEZrwJeOD());
				}
				int num8 = ((flag && attackResInfo.SkillType == 5) ? 1 : 0);
				flag4 = (byte)num8 != 0;
				if (flag4)
				{
					uint skillId = attackResInfo.SkillId;
					bool flag5 = ((skillId == 2436 || skillId == 3351 || skillId == 3496) ? true : false);
					flag4 = flag5;
				}
				if (flag4)
				{
					R7ngktDsw97.Add(CS_0024_003C_003E8__locals45.UskEUpUwq7P.sCMEZrwJeOD());
				}
				if (Vv6gkqSkXHw.GetValueOrDefault(CS_0024_003C_003E8__locals45.UskEUpUwq7P.sCMEZrwJeOD()) != CS_0024_003C_003E8__locals45.UskEUpUwq7P.GcvEZ8ZTLwm() || (NqEgkS5bK5x(pet) && attackResInfo.SkillType != 2))
				{
					continue;
				}
				int num9 = 0;
				if (attackResInfo.SkillId == 3404 && flag3 && ag1gkjap3ZJ.TryGetValue(CS_0024_003C_003E8__locals45.UskEUpUwq7P, out value))
				{
					num9 = Math.Min(90, 30 * Math.Max(zNBgkih9NqF(value[0]) / 2, zNBgkih9NqF(value[2]) / 2));
				}
				if (flag9 && KJ2gk8UMdJg(attackResInfo.SkillId))
				{
					SpiritState spiritState = BONgkMgLY0U(CS_0024_003C_003E8__locals45.UskEUpUwq7P);
					if (spiritState != null && (BloodRules.HasAwakenedTalent(spiritState, 99) || BloodRules.HasAwakenedTalent(spiritState, 100)) && UZEgkVmg5hv.Of(pet.sCMEZrwJeOD() == L6igk3mb5wV.MyUin, pet.GcvEZ8ZTLwm()).Harvested)
					{
						Pet p_2 = CS_0024_003C_003E8__locals45.UskEUpUwq7P;
						Pet p_3 = pet;
						Kjvgk5JhY3p(p_2, p_3, 3490u, 50, 0u, P_5: false, P_6: true);
					}
				}
				flag4 = flag;
				if (flag4)
				{
					byte skillType = attackResInfo.SkillType;
					bool flag5 = ((skillType == 1 || skillType == 5) ? true : false);
					flag4 = flag5;
				}
				if (flag4 && (yRIgkCcTpOY.Add((CS_0024_003C_003E8__locals45.UskEUpUwq7P, attackResInfo.SkillId, pet)) || (flag9 && flag8)))
				{
					if (attackResInfo.SkillId == 3351 && flag3)
					{
						Pet p_4 = CS_0024_003C_003E8__locals45.UskEUpUwq7P;
						Pet p_5 = pet;
						uint p_6 = n30gkNwQ0Fm + 1;
						int? p_7 = finalPenPhase?.Invoke(attackResInfo, num);
						Kjvgk5JhY3p(p_4, p_5, 3351u, 40, p_6, P_5: false, P_6: false, P_7: true, P_8: true, p_7);
					}
					if (!attackResInfo.IsMiss)
					{
						if (attackResInfo.SkillId == 3931 && flag9)
						{
							dL3gkBLtvrw[CS_0024_003C_003E8__locals45.UskEUpUwq7P] = n30gkNwQ0Fm + 6;
						}
						if (attackResInfo.SkillId == 3630 && iR0gkkCLSxr > n30gkNwQ0Fm)
						{
							object obj = xZugkpfTk1N?.Weather(mcZgk9sq3k3)?.Tooltip;
							if (obj == null)
							{
								obj = "";
							}
							if (((string)obj).Split('：')[0].EndsWith("环境", StringComparison.Ordinal))
							{
								Pet p_8 = CS_0024_003C_003E8__locals45.UskEUpUwq7P;
								Pet p_9 = pet;
								uint p_10 = iR0gkkCLSxr;
								Kjvgk5JhY3p(p_8, p_9, 3630u, 40, p_10);
							}
						}
						if (attackResInfo.SkillId == 3949)
						{
							int? num10 = EpNgkDvTJFA(CS_0024_003C_003E8__locals45.UskEUpUwq7P, attackResInfo);
							if (!num10.HasValue || num10.Value < 6)
							{
								Pet p_11 = CS_0024_003C_003E8__locals45.UskEUpUwq7P;
								Pet p_12 = pet;
								bool hasValue = num10.HasValue;
								Kjvgk5JhY3p(p_11, p_12, 3949u, 80, 0u, P_5: true, P_6: false, hasValue);
							}
							if (!num10.HasValue && IGUgkWOqi6e.ContainsKey(ek2gkLJaQx9(CS_0024_003C_003E8__locals45.UskEUpUwq7P, 3949u, pet)))
							{
								t6QgkhkeNlb.Add((CS_0024_003C_003E8__locals45.UskEUpUwq7P, pet, attackResInfo.SkillType));
							}
						}
						if (attackResInfo.SkillId == 3755)
						{
							Pet p_13 = CS_0024_003C_003E8__locals45.UskEUpUwq7P;
							Pet p_14 = pet;
							uint p_15 = n30gkNwQ0Fm + 1;
							Kjvgk5JhY3p(p_13, p_14, 3755u, 80, p_15, P_5: false, P_6: false, P_7: false);
						}
					}
				}
				if (attackResInfo.SkillId == 3949 && !attackResInfo.IsMiss && t6QgkhkeNlb.Contains((CS_0024_003C_003E8__locals45.UskEUpUwq7P, pet, attackResInfo.SkillType)))
				{
					int? num6 = EpNgkDvTJFA(CS_0024_003C_003E8__locals45.UskEUpUwq7P, attackResInfo);
					if (num6.HasValue)
					{
						int valueOrDefault = num6.GetValueOrDefault();
						t6QgkhkeNlb.Remove((CS_0024_003C_003E8__locals45.UskEUpUwq7P, pet, attackResInfo.SkillType));
						string text2 = ek2gkLJaQx9(CS_0024_003C_003E8__locals45.UskEUpUwq7P, 3949u, pet);
						if (IGUgkWOqi6e.TryGetValue(text2, out value2))
						{
							if (valueOrDefault >= 6)
							{
								IGUgkWOqi6e.Remove(text2);
							}
							else
							{
								Dictionary<string, Reduction> iGUgkWOqi6e2 = IGUgkWOqi6e;
								string key3 = text2;
								Reduction reduction3 = value2.XONEZekW2ek();
								reduction3.GQdEZQAN10a(P_0: true);
								iGUgkWOqi6e2[key3] = reduction3;
							}
						}
					}
				}
				Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
				foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
				{
					string text3 = JsonSerializer.Serialize(new { attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.SkillId, attackAffect.Id, attackAffect.Index, attackAffect.IsPp, attackAffect.HpVar, attackAffect.ProVars, attackAffect.HasAllHp, attackAffect.AllSpiritsHp });
					int valueOrDefault2 = dictionary.GetValueOrDefault(text3);
					dictionary[text3] = valueOrDefault2 + 1;
					if (!BqPgkmpFFtC.Add(text3 + "/" + valueOrDefault2))
					{
						continue;
					}
					Pet pet2 = new Pet(attackAffect.Id, attackAffect.Index);
					if (!attackResInfo.IsMiss && pet2 == pet && ag1gkjap3ZJ.TryGetValue(pet2, out var value3) && attackResInfo.SkillId == 3732)
					{
						int num11 = ((value3[0] > 0 && value3[0] + attackAffect.ProVars.Pa <= 0) ? value3[0] : 0) + ((value3[2] > 0 && value3[2] + attackAffect.ProVars.Ma <= 0) ? value3[2] : 0);
						if (num11 > 0)
						{
							int num12 = LAQgkQuwTiN.GetValueOrDefault((CS_0024_003C_003E8__locals45.UskEUpUwq7P, pet)) + num11;
							LAQgkQuwTiN[(CS_0024_003C_003E8__locals45.UskEUpUwq7P, pet)] = num12;
							Pet p_16 = CS_0024_003C_003E8__locals45.UskEUpUwq7P;
							Pet p_17 = pet;
							int p_18 = Math.Min(90, num12 * 30);
							int p_19 = (int)(n30gkNwQ0Fm + 1) + num12;
							Kjvgk5JhY3p(p_16, p_17, 3732u, p_18, (uint)p_19);
						}
					}
					if (mF4gkxWYD8n(attackAffect))
					{
						if (attackAffect.HpVar.HpV > 0)
						{
							jJ3gkJUeCuy(pet2);
						}
						if (!attackResInfo.IsMiss && pet2 == pet && attackAffect.HpVar.HpV < 0)
						{
							flag4 = dL3gkBLtvrw.GetValueOrDefault(CS_0024_003C_003E8__locals45.UskEUpUwq7P) > n30gkNwQ0Fm;
							if (flag4)
							{
								sbyte restrainType = attackAffect.RestrainType;
								bool flag5 = (uint)(restrainType - 2) <= 1u;
								flag4 = flag5;
							}
							if (flag4)
							{
								Pet p_20 = CS_0024_003C_003E8__locals45.UskEUpUwq7P;
								Pet p_21 = pet;
								Kjvgk5JhY3p(p_20, p_21, 3931u, 100, 0u, P_5: true);
							}
							if (num9 > 0)
							{
								Pet p_22 = CS_0024_003C_003E8__locals45.UskEUpUwq7P;
								Pet p_23 = pet;
								int p_24 = num9;
								uint p_25 = n30gkNwQ0Fm + 1;
								Kjvgk5JhY3p(p_22, p_23, 3404u, p_24, p_25);
							}
						}
						mb4gkdHKwkf(pet2, attackAffect.HpVar.HpLeft, attackAffect);
					}
					if (ag1gkjap3ZJ.TryGetValue(pet2, out var value4))
					{
						short[] array2 = new short[8]
						{
							attackAffect.ProVars.Pa,
							attackAffect.ProVars.Pd,
							attackAffect.ProVars.Ma,
							attackAffect.ProVars.Md,
							attackAffect.ProVars.Ve,
							attackAffect.ProVars.Sp,
							attackAffect.ProVars.Dp,
							attackAffect.ProVars.Crit
						};
						int num13 = 0;
						do
						{
							value4[num13] = Math.Clamp(value4[num13] + array2[num13], -6, 6);
							num13++;
						}
						while (num13 < 8);
					}
					if (attackAffect.HasAllHp)
					{
						for (int num14 = 0; num14 < Math.Min(6, attackAffect.AllSpiritsHp.Count); num14++)
						{
							mb4gkdHKwkf(new Pet(attackAffect.Id, (byte)(num14 + 1)), attackAffect.AllSpiritsHp[num14], attackAffect, P_3: true);
						}
					}
				}
				if (attackResInfo.Weather != 0)
				{
					mcZgk9sq3k3 = attackResInfo.Weather;
					iR0gkkCLSxr = n30gkNwQ0Fm + attackResInfo.SkillBgFlag;
				}
			}
		}
		array = IGUgkWOqi6e.Where(delegate(KeyValuePair<string, Reduction> x)
		{
			KeyValuePair<string, Reduction> keyValuePair = x;
			int result2;
			if (keyValuePair.Value.CeFEZ23uniR())
			{
				Dictionary<Pet, int> dictionary2 = wjFgkZQulgU;
				keyValuePair = x;
				result2 = ((dictionary2.GetValueOrDefault(keyValuePair.Value.Source) <= 0) ? 1 : 0);
			}
			else
			{
				result2 = 0;
			}
			return (byte)result2 != 0;
		}).Select(delegate(KeyValuePair<string, Reduction> x)
		{
			KeyValuePair<string, Reduction> keyValuePair = x;
			return keyValuePair.Key;
		}).ToArray();
		string[] array3 = array;
		foreach (string key4 in array3)
		{
			IGUgkWOqi6e.Remove(key4);
		}
		tsygke8sUQe();
		trace?.Invoke($"flat-healing round={n30gkNwQ0Fm} effects={IGUgkWOqi6e.Count}");
	}

	internal IEnumerable<ContinuationEffectNotice> sEFgkOtqRjh(FightResult P_0)
	{
		if (P_0.Round == n30gkNwQ0Fm)
		{
			CombatResultInfo combatResInfo = P_0.CombatResInfo;
			if (combatResInfo != null && combatResInfo.Finished == 0)
			{
				return fZTgkROU7pi.Values;
			}
		}
		return Array.Empty<ContinuationEffectNotice>();
	}

	private int? EpNgkDvTJFA(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope47_0 CS_0024_003C_003E8__locals4 = new CallbackScope47_0();
		CS_0024_003C_003E8__locals4.L14EUf3um6x = P_0;
		SpiritState spiritState = BONgkMgLY0U(CS_0024_003C_003E8__locals4.L14EUf3um6x);
		if (spiritState == null)
		{
			return null;
		}
		int num = Array.IndexOf(spiritState.SkillIds, (ushort)P_1.SkillId);
		if (num < 0)
		{
			return null;
		}
		byte[] array = P_1.AttackAffects.LastOrDefault((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals4.L14EUf3um6x.sCMEZrwJeOD() && af.Index == CS_0024_003C_003E8__locals4.L14EUf3um6x.GcvEZ8ZTLwm() && af.IsPp)?.PpVar;
		if (array == null || array.Length < 4 || (!spiritState.PpKnown && !array.Any((byte n) => n > 0)))
		{
			return null;
		}
		return array[num];
	}

	private void jJ3gkJUeCuy(Pet P_0)
	{
		CallbackScope48_0 CS_0024_003C_003E8__locals2 = new CallbackScope48_0();
		CS_0024_003C_003E8__locals2.VGhEmbhrufU = P_0;
		string[] array = IGUgkWOqi6e.Where(delegate(KeyValuePair<string, Reduction> x)
		{
			KeyValuePair<string, Reduction> keyValuePair = x;
			int result;
			if (keyValuePair.Value.Target == CS_0024_003C_003E8__locals2.VGhEmbhrufU)
			{
				keyValuePair = x;
				result = (keyValuePair.Value.OKVEZmdB6B4() ? 1 : 0);
			}
			else
			{
				result = 0;
			}
			return (byte)result != 0;
		}).Select(delegate(KeyValuePair<string, Reduction> x)
		{
			KeyValuePair<string, Reduction> keyValuePair = x;
			return keyValuePair.Key;
		}).ToArray();
		foreach (string key in array)
		{
			IGUgkWOqi6e.Remove(key);
		}
	}

	private void mb4gkdHKwkf(Pet P_0, int P_1, object P_2, bool P_3 = false)
	{
		CallbackScope49_0 CS_0024_003C_003E8__locals6 = new CallbackScope49_0();
		CS_0024_003C_003E8__locals6.kP5EmHjKvAT = P_0;
		if (P_1 == 0)
		{
			FightSettlementContext gG6gkITnqvU = GG6gkITnqvU;
			if (gG6gkITnqvU != null && gG6gkITnqvU.zd7gUWanvpd(P_2, CS_0024_003C_003E8__locals6.kP5EmHjKvAT.GcvEZ8ZTLwm(), P_3))
			{
				return;
			}
		}
		wjFgkZQulgU[CS_0024_003C_003E8__locals6.kP5EmHjKvAT] = P_1;
		if (P_1 != 0)
		{
			return;
		}
		dL3gkBLtvrw.Remove(CS_0024_003C_003E8__locals6.kP5EmHjKvAT);
		string[] array = IGUgkWOqi6e.Where(delegate(KeyValuePair<string, Reduction> x)
		{
			KeyValuePair<string, Reduction> keyValuePair = x;
			int result;
			if (!(keyValuePair.Value.Target == CS_0024_003C_003E8__locals6.kP5EmHjKvAT))
			{
				keyValuePair = x;
				if (keyValuePair.Value.Source == CS_0024_003C_003E8__locals6.kP5EmHjKvAT)
				{
					keyValuePair = x;
					result = (keyValuePair.Value.WR9EZC5BdOu() ? 1 : 0);
				}
				else
				{
					result = 0;
				}
			}
			else
			{
				result = 1;
			}
			return (byte)result != 0;
		}).Select(delegate(KeyValuePair<string, Reduction> x)
		{
			KeyValuePair<string, Reduction> keyValuePair = x;
			return keyValuePair.Key;
		}).ToArray();
		foreach (string key in array)
		{
			IGUgkWOqi6e.Remove(key);
		}
	}

	private void uWGgkYW9QrR(BuffAffect P_0)
	{
		if (BqPgkmpFFtC.Add("buff/" + JsonSerializer.Serialize(new { P_0.Id, P_0.Index, P_0.BuffId, P_0.IsRemove, P_0.HpVar })) && (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpLeft > 0))
		{
			Pet p_ = new Pet(P_0.Id, P_0.Index);
			if (P_0.HpVar.HpV > 0)
			{
				jJ3gkJUeCuy(p_);
			}
			mb4gkdHKwkf(p_, P_0.HpVar.HpLeft, P_0);
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			uWGgkYW9QrR(other);
		}
	}

	private void O1dgk4giVrW()
	{
		foreach (SpiritState item in L6igk3mb5wV.MySpirits.Concat(L6igk3mb5wV.RivalSpirits))
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("flat-healing/", StringComparison.Ordinal)).ToArray();
			foreach (string key in array)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
	}

	private bool tsygke8sUQe()
	{
		CallbackScope52_0 CS_0024_003C_003E8__locals4 = new CallbackScope52_0();
		CS_0024_003C_003E8__locals4.v6iEmuo9doo = Math.Max(n30gkNwQ0Fm, g9pgk2NpwYd);
		string[] array = IGUgkWOqi6e.Where((KeyValuePair<string, Reduction> x) => !x.Value.CeFEZ23uniR() && x.Value.DaOEZjqOfbT() != 0 && x.Value.DaOEZjqOfbT() <= CS_0024_003C_003E8__locals4.v6iEmuo9doo).Select(delegate(KeyValuePair<string, Reduction> x)
		{
			KeyValuePair<string, Reduction> keyValuePair = x;
			return keyValuePair.Key;
		}).ToArray();
		string[] array2 = array;
		foreach (string key in array2)
		{
			IGUgkWOqi6e.Remove(key);
		}
		string text = string.Join('|', L6igk3mb5wV.MySpirits.Concat(L6igk3mb5wV.RivalSpirits).SelectMany((SpiritState s) => s.TalentDisplayMarks.Where((KeyValuePair<string, TalentDisplayMark> x) => x.Key.StartsWith("flat-healing/", StringComparison.Ordinal))).Select(delegate(KeyValuePair<string, TalentDisplayMark> x)
		{
			KeyValuePair<string, TalentDisplayMark> keyValuePair = x;
			return keyValuePair.Value.ToString();
		}));
		O1dgk4giVrW();
		foreach (KeyValuePair<string, Reduction> item in IGUgkWOqi6e)
		{
			item.Deconstruct(out var key2, out var value);
			string key3 = key2;
			Reduction reduction = value;
			SpiritState spiritState = BONgkMgLY0U(reduction.Target);
			if (spiritState == null)
			{
				continue;
			}
			object obj = (reduction.CeFEZ23uniR() ? "持续1回合；至施放方下次实际行动结算，先手续段续上" : (reduction.OKVEZmdB6B4() ? "下一次回复" : (reduction.WR9EZC5BdOu() ? "任一方换下失效" : $"剩余{reduction.DaOEZjqOfbT() - CS_0024_003C_003E8__locals4.v6iEmuo9doo}回合")));
			string text2 = (string)obj;
			object obj2;
			if (reduction.V4lEZlPCNxS() != 3490)
			{
				obj2 = xZugkpfTk1N?.Skill(reduction.V4lEZlPCNxS())?.Name;
				if (obj2 == null)
				{
					obj2 = reduction.V4lEZlPCNxS().ToString();
				}
			}
			else
			{
				obj2 = "生息/采撷·已采花";
			}
			string value2 = (string)obj2;
			string tip = $"定额减疗：回复精力减少{reduction.XsNEZqeHJf6()}点\n{text2}\n来源：{value2}" + (reduction.KSGEZR8T1op() ? "" : "\n条件或退场存续未确认，保留候选。");
			Dictionary<string, TalentDisplayMark> talentDisplayMarks = spiritState.TalentDisplayMarks;
			TalentDisplayMark talentDisplayMark = new TalentDisplayMark("healing_down", tip, (!reduction.KSGEZR8T1op()) ? "?" : (reduction.CeFEZ23uniR() ? "1" : ((reduction.DaOEZjqOfbT() != 0) ? (reduction.DaOEZjqOfbT() - CS_0024_003C_003E8__locals4.v6iEmuo9doo).ToString() : (reduction.OKVEZmdB6B4() ? "1" : null))), HoverOnly: false, $"回复-{reduction.XsNEZqeHJf6()}点·{((!reduction.KSGEZR8T1op()) ? "?" : (reduction.CeFEZ23uniR() ? "1回合" : text2))}")
			{
				FlatHealingReduction = true,
				HealingSourceUin = reduction.Source.sCMEZrwJeOD(),
				HealingSourceIndex = reduction.Source.GcvEZ8ZTLwm(),
				HealingExpiresAfterSourceAction = (reduction.CeFEZ23uniR() ? reduction.DaOEZjqOfbT() : 0u),
				HealingPreviewHidden = reduction.dX4EZpNdMED(),
				HealingPreviewName = ((reduction.V4lEZlPCNxS() == 3351) ? "刻笔鸣弦" : null)
			};
			object obj3;
			if (reduction.V4lEZlPCNxS() != 3351)
			{
				obj3 = null;
			}
			else
			{
				int? num2 = yX9gka3tBk1?.Invoke(reduction.Source.sCMEZrwJeOD(), reduction.Source.GcvEZ8ZTLwm(), reduction.V4lEZlPCNxS(), reduction.DaOEZjqOfbT() - 1);
				if (num2.HasValue)
				{
					int valueOrDefault = num2.GetValueOrDefault();
					obj3 = (valueOrDefault + 1).ToString();
				}
				else
				{
					obj3 = "?";
				}
			}
			talentDisplayMark.HealingPreviewCount = (string)obj3;
			talentDisplayMarks[key3] = talentDisplayMark;
		}
		string text3 = string.Join('|', L6igk3mb5wV.MySpirits.Concat(L6igk3mb5wV.RivalSpirits).SelectMany((SpiritState s) => s.TalentDisplayMarks.Where((KeyValuePair<string, TalentDisplayMark> x) => x.Key.StartsWith("flat-healing/", StringComparison.Ordinal))).Select(delegate(KeyValuePair<string, TalentDisplayMark> x)
		{
			KeyValuePair<string, TalentDisplayMark> keyValuePair = x;
			return keyValuePair.Value.ToString();
		}));
		return text != text3;
	}

	[CompilerGenerated]
	internal static int zNBgkih9NqF(int P_0)
	{
		if (P_0 >= 0)
		{
			return P_0;
		}
		return Math.Min(6, 1 - P_0);
	}

	[CompilerGenerated]
	private bool WZagkFBGbSU(KeyValuePair<string, Reduction> P_0)
	{
		if (P_0.Value.CeFEZ23uniR())
		{
			return wjFgkZQulgU.GetValueOrDefault(P_0.Value.Source) <= 0;
		}
		return false;
	}

	static FlatHealingMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
