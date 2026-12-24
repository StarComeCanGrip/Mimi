using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed class HealingBlockMechanics
{
	private  struct Pet : IEquatable<Pet>
	{
		[CompilerGenerated]
		private  uint BTQEQk8VK4M;

		[CompilerGenerated]
		private  byte TLNEQptDw5P;

		public Pet(uint P_0, byte P_1)
		{
			BTQEQk8VK4M = P_0;
			TLNEQptDw5P = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint YYfEQXi7VsX()
		{
			return BTQEQk8VK4M;
		}

		[SpecialName]
		[CompilerGenerated]
		public void dsYEQRq7FTo(uint P_0)
		{
			BTQEQk8VK4M = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte KS9EQNwuMrq()
		{
			return TLNEQptDw5P;
		}

		[SpecialName]
		[CompilerGenerated]
		public void DUMEQ2avik5(byte P_0)
		{
			TLNEQptDw5P = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (WdeEQCjgmQW(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool WdeEQCjgmQW(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(YYfEQXi7VsX().ToString());
			P_0.Append(", Index = ");
			P_0.Append(KS9EQNwuMrq().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(BTQEQk8VK4M) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(TLNEQptDw5P);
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
			if (EqualityComparer<uint>.Default.Equals(BTQEQk8VK4M, P_0.BTQEQk8VK4M))
			{
				return EqualityComparer<byte>.Default.Equals(TLNEQptDw5P, P_0.TLNEQptDw5P);
			}
			return false;
		}

		[CompilerGenerated]
		public void LKPEQhhNAHb(out uint P_0, out byte P_1)
		{
			P_0 = YYfEQXi7VsX();
			P_1 = KS9EQNwuMrq();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private enum HealingBlockTimingKind
	{

	}

	private enum HealingBlockTarget
	{
		Both,
		Opponent,
		Unspecified,
		Self
	}

	private sealed class Effect : IEquatable<Effect>
	{

		[CompilerGenerated]
		private Type tjKENyjn6Bl
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.HealingBlockMechanics.Effect).TypeHandle);
			}
		}

		public Pet Source { get; init; }

		public Pet Target { get; init; }

		[CompilerGenerated]
		private  Pet TabEN7goVcn;

		[CompilerGenerated]
		private  uint vugENn4ZjjV;

		[CompilerGenerated]
		private  uint cQLENaljUoy;

		[CompilerGenerated]
		private  HealingBlockTarget dinEN3ZAro2;

		[CompilerGenerated]
		private  string hoFENVA4vDv;

		[CompilerGenerated]
		private  bool vLhENlONkd7;

		[CompilerGenerated]
		private  bool Sl9ENIVJhZd;

		public Effect(Pet P_0, Pet P_1, Pet P_2, uint P_3, uint P_4, HealingBlockTarget P_5, string P_6, bool P_7 = true, bool P_8 = false)
		{
			this.Source = P_0;
			this.Target = P_1;
			TabEN7goVcn = P_2;
			vugENn4ZjjV = P_3;
			cQLENaljUoy = P_4;
			dinEN3ZAro2 = P_5;
			hoFENVA4vDv = P_6;
			vLhENlONkd7 = P_7;
			Sl9ENIVJhZd = P_8;
		}

		[SpecialName]
		[CompilerGenerated]
		public Pet OEHENuqHNCN()
		{
			return TabEN7goVcn;
		}

		[SpecialName]
		[CompilerGenerated]
		public void h7TENK75kWt(Pet P_0)
		{
			TabEN7goVcn = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint NinENGRPufH()
		{
			return vugENn4ZjjV;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ykyEN61GCnW(uint P_0)
		{
			vugENn4ZjjV = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint yXkENMahfNf()
		{
			return cQLENaljUoy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void UBYENSgKbLS(uint P_0)
		{
			cQLENaljUoy = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public HealingBlockTarget vxaENc8tD4W()
		{
			return dinEN3ZAro2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void WHUENrTt4QU(HealingBlockTarget P_0)
		{
			dinEN3ZAro2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string WrDENLI5PJc()
		{
			return hoFENVA4vDv;
		}

		[SpecialName]
		[CompilerGenerated]
		public void xG6EN8m8uN9(string P_0)
		{
			hoFENVA4vDv = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool E4cENDM0H33()
		{
			return vLhENlONkd7;
		}

		[SpecialName]
		[CompilerGenerated]
		public void XaVENJfwhLg(bool P_0)
		{
			vLhENlONkd7 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool ORUENYSshW6()
		{
			return Sl9ENIVJhZd;
		}

		[SpecialName]
		[CompilerGenerated]
		public void oo8EN4npx9Y(bool P_0)
		{
			Sl9ENIVJhZd = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Effect");
			stringBuilder.Append(" { ");
			if (AZfEQ1tqcJW(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool AZfEQ1tqcJW(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", Opponent = ");
			P_0.Append(OEHENuqHNCN().ToString());
			P_0.Append(", Skill = ");
			P_0.Append(NinENGRPufH().ToString());
			P_0.Append(", End = ");
			P_0.Append(yXkENMahfNf().ToString());
			P_0.Append(", Clear = ");
			P_0.Append(vxaENc8tD4W().ToString());
			P_0.Append(", Condition = ");
			P_0.Append((object?)WrDENLI5PJc());
			P_0.Append(", Certain = ");
			P_0.Append(E4cENDM0H33().ToString());
			P_0.Append(", HoverOnly = ");
			P_0.Append(ORUENYSshW6().ToString());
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
			if ((object)P_0 == P_1)
			{
				return true;
			}
			return P_0?.Equals(P_1) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((((((EqualityComparer<Type>.Default.GetHashCode(tjKENyjn6Bl) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Source)) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(TabEN7goVcn)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(vugENn4ZjjV)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(cQLENaljUoy)) * -1521134295 + EqualityComparer<HealingBlockTarget>.Default.GetHashCode(dinEN3ZAro2)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(hoFENVA4vDv)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vLhENlONkd7)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Sl9ENIVJhZd);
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
				if ((object)P_0 != null && tjKENyjn6Bl == P_0.tjKENyjn6Bl && EqualityComparer<Pet>.Default.Equals(this.Source, P_0.Source) && EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target) && EqualityComparer<Pet>.Default.Equals(TabEN7goVcn, P_0.TabEN7goVcn) && EqualityComparer<uint>.Default.Equals(vugENn4ZjjV, P_0.vugENn4ZjjV) && EqualityComparer<uint>.Default.Equals(cQLENaljUoy, P_0.cQLENaljUoy) && EqualityComparer<HealingBlockTarget>.Default.Equals(dinEN3ZAro2, P_0.dinEN3ZAro2))
				{
					if (EqualityComparer<string>.Default.Equals(hoFENVA4vDv, P_0.hoFENVA4vDv) && EqualityComparer<bool>.Default.Equals(vLhENlONkd7, P_0.vLhENlONkd7))
					{
						return EqualityComparer<bool>.Default.Equals(Sl9ENIVJhZd, P_0.Sl9ENIVJhZd);
					}
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Effect yYNEQf9qDLi()
		{
			return new Effect(this);
		}

		[CompilerGenerated]
		private Effect(Effect P_0)
		{
			this.Source = P_0.Source;
			this.Target = P_0.Target;
			TabEN7goVcn = P_0.TabEN7goVcn;
			vugENn4ZjjV = P_0.vugENn4ZjjV;
			cQLENaljUoy = P_0.cQLENaljUoy;
			dinEN3ZAro2 = P_0.dinEN3ZAro2;
			hoFENVA4vDv = P_0.hoFENVA4vDv;
			vLhENlONkd7 = P_0.vLhENlONkd7;
			Sl9ENIVJhZd = P_0.Sl9ENIVJhZd;
		}

		[CompilerGenerated]
		public void oP3EQzpuDGL(out Pet P_0, out Pet P_1, out Pet P_2, out uint P_3, out uint P_4, out HealingBlockTarget P_5, out string P_6, out bool P_7, out bool P_8)
		{
			P_0 = Source;
			P_1 = Target;
			P_2 = OEHENuqHNCN();
			P_3 = NinENGRPufH();
			P_4 = yXkENMahfNf();
			P_5 = vxaENc8tD4W();
			P_6 = WrDENLI5PJc();
			P_7 = E4cENDM0H33();
			P_8 = ORUENYSshW6();
		}

		static Effect()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class HealingBlockObservationState
	{
		public Pet l9eENqwWUOL;

		public int eXXENvd4nb2;

		public int yEyENBqAXER;

		public int jqhENjlDKoF;

		public readonly HashSet<int> GGAENZ8s84F;

		public HealingBlockObservationState()
		{
			GGAENZ8s84F = new HashSet<int>();
		}

		static HealingBlockObservationState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope51_0
	{
		public Pet LWgE2YcN274;

		public CallbackScope51_0()
		{
		}

		static CallbackScope51_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope62_0
	{
		public Pet QdDE2FL1y37;

		public CallbackScope62_0()
		{
		}

		static CallbackScope62_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope67_0
	{
		public Pet m6wE2WwOTYh;

		public byte nwQE2qDhDS1;

		public CallbackScope67_0()
		{
		}

		static CallbackScope67_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope68_0
	{
		public Pet GQVE2ZDvZVg;

		public CallbackScope68_0()
		{
		}

		static CallbackScope68_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope70_0
	{
		public Pet pdHE2Ct4Tgp;

		public HealingBlockMechanics ekXE2h30Ab3;

		public AttackResInfo lecE2X2OK3i;

		public CallbackScope70_0()
		{
		}

		static CallbackScope70_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope70_1
	{
		public SpiritState xuiE2QafhIA;

		public CallbackScope70_0 gUQE2NPZYyG;

		public CallbackScope70_1()
		{
		}

		static CallbackScope70_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope71_0
	{
		public Pet LKoE29DTDqn;

		public HealingBlockMechanics LvSE2kuPkt7;

		public CallbackScope71_0()
		{
		}

		static CallbackScope71_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope72_0
	{
		public Pet Du5E2fQ6bT1;

		public Pet i2vE2zhfKiC;

		public uint GsXE9b94WE0;

		public HealingBlockMechanics TpTE9yp7BTk;

		public CallbackScope72_0()
		{
		}

		static CallbackScope72_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope80_0
	{
		public Pet Dl5E90UEjdC;

		public CallbackScope80_0()
		{
		}

		static CallbackScope80_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope81_0
	{
		public Pet diPE9KumuT4;

		public uint CacE9Ps3MuK;

		public CallbackScope81_0()
		{
		}

		static CallbackScope81_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope83_0
	{
		public uint irME9M1X3O8;

		public HealingBlockMechanics zerE9SH1ydG;

		public CallbackScope83_0()
		{
		}

		internal string HYFE9oExbJp()
		{
			return string.Join('|', from x in zerE9SH1ydG.E81g1pNmFcO.MySpirits.Concat(zerE9SH1ydG.E81g1pNmFcO.RivalSpirits).SelectMany((SpiritState s) => s.TalentDisplayMarks.Where<KeyValuePair<string, TalentDisplayMark>>((KeyValuePair<string, TalentDisplayMark> x) => x.Key.StartsWith("healing-block/", StringComparison.Ordinal)))
				select x.Value.ToString());
		}

		static CallbackScope83_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel E81g1pNmFcO;

	public const string Icon = "healing_block";

	public const string Prefix = "healing-block/";

	private readonly Dictionary<string, Effect> Pf6g1sBKDil;

	private readonly Dictionary<Pet, int> Fktg1TaQ3r9;

	private readonly Dictionary<Pet, int> XaOg1A8Rav1;

	private readonly Dictionary<Pet, int> YHZg11NN67h;

	private readonly Dictionary<Pet, int[]> AdVg1fE0QhI;

	private readonly Dictionary<Pet, byte[]> vuDg1z3pyWM;

	private readonly Dictionary<Pet, uint> Uvegfby4yuq;

	private readonly Dictionary<Pet, uint> lo6gfyOCIMY;

	private readonly Dictionary<Pet, uint> BwtgfgYqUMG;

	private readonly Dictionary<Pet, (uint, uint)> E74gfH00PrT;

	private readonly Dictionary<(Pet, uint), uint> ONwgf0vy5kh;

	private readonly Dictionary<Pet, uint> CCNgfEbpp9X;

	private readonly Dictionary<Pet, uint> pWOgfusvdxv;

	private readonly Dictionary<Pet, HealingBlockObservationState> XJDgfKgcugc;

	private readonly Dictionary<Pet, HealingBlockTimingKind> M5TgfP8cr8p;

	private readonly Dictionary<Pet, HealingBlockTimingKind> krhgfGR83O1;

	private readonly Dictionary<(Pet, Pet), int> pyNgf6HiPtV;

	private readonly Dictionary<(Pet, Pet), int> F4ngfovlP5J;

	private readonly HashSet<(Pet, Pet)> aZ9gfMbAOMs;

	private readonly HashSet<Pet> j5ugfSuOwfE;

	private readonly HashSet<Pet> zhngfxHqBQ4;

	private readonly HashSet<Pet> nnpgfcHFkJW;

	private readonly Dictionary<Pet, uint> ejYgfrLVmuU;

	private readonly Dictionary<uint, byte> tmbgf5UEDAU;

	private readonly Dictionary<uint, int> pwwgfLwlZXT;

	private readonly Dictionary<uint, (Pet, uint, byte)> v5Bgf8T4rqV;

	private readonly Dictionary<Pet, uint> r6vgfOXWwDV;

	private readonly HashSet<Pet> qaWgfDFM963;

	private readonly HashSet<string> CxlgfJGYGK5;

	private readonly HashSet<string> Ylygfd8EjRf;

	private readonly HashSet<string> jOHgfYMsrcy;

	private readonly HashSet<(Pet, uint)> WcNgf47r3BN;

	private readonly HashSet<(Pet, uint)> TVPgfecKlvf;

	private uint iWxgfiBMNyF;

	private uint rpFgfFEuA3Q;

	private int Kxggf7mcSgd;

	private uint hPTgfnbeR9m;

	private CombatCatalog? v2kgfab36OX;

	private bool x5Dgf3SMIcp;

	public HealingBlockMechanics(CombatModel model)
	{
		E81g1pNmFcO = model;
		Pf6g1sBKDil = new Dictionary<string, Effect>(StringComparer.Ordinal);
		Fktg1TaQ3r9 = new Dictionary<Pet, int>();
		XaOg1A8Rav1 = new Dictionary<Pet, int>();
		YHZg11NN67h = new Dictionary<Pet, int>();
		AdVg1fE0QhI = new Dictionary<Pet, int[]>();
		vuDg1z3pyWM = new Dictionary<Pet, byte[]>();
		Uvegfby4yuq = new Dictionary<Pet, uint>();
		lo6gfyOCIMY = new Dictionary<Pet, uint>();
		BwtgfgYqUMG = new Dictionary<Pet, uint>();
		E74gfH00PrT = new Dictionary<Pet, (uint, uint)>();
		ONwgf0vy5kh = new Dictionary<(Pet, uint), uint>();
		CCNgfEbpp9X = new Dictionary<Pet, uint>();
		pWOgfusvdxv = new Dictionary<Pet, uint>();
		XJDgfKgcugc = new Dictionary<Pet, HealingBlockObservationState>();
		M5TgfP8cr8p = new Dictionary<Pet, HealingBlockTimingKind>();
		krhgfGR83O1 = new Dictionary<Pet, HealingBlockTimingKind>();
		pyNgf6HiPtV = new Dictionary<(Pet, Pet), int>();
		F4ngfovlP5J = new Dictionary<(Pet, Pet), int>();
		aZ9gfMbAOMs = new HashSet<(Pet, Pet)>();
		j5ugfSuOwfE = new HashSet<Pet>();
		zhngfxHqBQ4 = new HashSet<Pet>();
		nnpgfcHFkJW = new HashSet<Pet>();
		ejYgfrLVmuU = new Dictionary<Pet, uint>();
		tmbgf5UEDAU = new Dictionary<uint, byte>();
		pwwgfLwlZXT = new Dictionary<uint, int>();
		v5Bgf8T4rqV = new Dictionary<uint, (Pet, uint, byte)>();
		r6vgfOXWwDV = new Dictionary<Pet, uint>();
		qaWgfDFM963 = new HashSet<Pet>();
		CxlgfJGYGK5 = new HashSet<string>(StringComparer.Ordinal);
		Ylygfd8EjRf = new HashSet<string>(StringComparer.Ordinal);
		jOHgfYMsrcy = new HashSet<string>(StringComparer.Ordinal);
		WcNgf47r3BN = new HashSet<(Pet, uint)>();
		TVPgfecKlvf = new HashSet<(Pet, uint)>();
	}

	private bool S4ag14WBYcD(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != E81g1pNmFcO.MyUin)
			{
				return P_0 == E81g1pNmFcO.RivalUin;
			}
			return true;
		}
		return false;
	}

	private uint Sc6g1esKQPA(uint P_0)
	{
		if (P_0 != E81g1pNmFcO.MyUin)
		{
			if (P_0 != E81g1pNmFcO.RivalUin)
			{
				return 0u;
			}
			return E81g1pNmFcO.MyUin;
		}
		return E81g1pNmFcO.RivalUin;
	}

	private IEnumerable<SpiritState> cB1g1im6dMo(uint P_0)
	{
		if (P_0 != E81g1pNmFcO.MyUin)
		{
			if (P_0 != E81g1pNmFcO.RivalUin)
			{
				return Array.Empty<SpiritState>();
			}
			return E81g1pNmFcO.RivalSpirits;
		}
		IEnumerable<SpiritState> mySpirits = E81g1pNmFcO.MySpirits;
		return mySpirits;
	}

	private SpiritState? iwbg1Fqmm6d(Pet P_0)
	{
		CallbackScope51_0 CS_0024_003C_003E8__locals3 = new CallbackScope51_0();
		CS_0024_003C_003E8__locals3.LWgE2YcN274 = P_0;
		return cB1g1im6dMo(CS_0024_003C_003E8__locals3.LWgE2YcN274.YYfEQXi7VsX()).FirstOrDefault((SpiritState s) => s.Index == CS_0024_003C_003E8__locals3.LWgE2YcN274.KS9EQNwuMrq());
	}

	private Pet FEog17HWOY1(Pet P_0)
	{
		return new Pet(Sc6g1esKQPA(P_0.YYfEQXi7VsX()), tmbgf5UEDAU.GetValueOrDefault(Sc6g1esKQPA(P_0.YYfEQXi7VsX())));
	}

	private bool lJkg1n5o1A2(Pet P_0)
	{
		SpiritState spiritState = iwbg1Fqmm6d(P_0);
		if (spiritState != null && spiritState.Id != 0)
		{
			return Fktg1TaQ3r9.GetValueOrDefault(P_0) > 0;
		}
		return false;
	}

	private bool rpyg1aPTIHR(Pet P_0)
	{
		if (CCNgfEbpp9X.TryGetValue(P_0, out var value) && value >= iWxgfiBMNyF)
		{
			return tmbgf5UEDAU.GetValueOrDefault(P_0.YYfEQXi7VsX()) != P_0.KS9EQNwuMrq();
		}
		return false;
	}

	private bool J3cg13Xyr3M(uint P_0)
	{
		CombatCatalog? combatCatalog = v2kgfab36OX;
		object obj;
		if (combatCatalog == null)
		{
			obj = null;
		}
		else
		{
			obj = combatCatalog.Skill(P_0);
		}
		CombatSkill combatSkill = (CombatSkill)obj;
		if (combatSkill != null)
		{
			int damageType = combatSkill.DamageType;
			if ((uint)(damageType - 1) <= 1u && combatSkill.PowerValue > 0)
			{
				return true;
			}
		}
		return false;
	}

	private static bool q1Hg1VvPFEj(AttackAffect P_0)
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

	private static bool F3kg1lylPLJ(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any(delegate(AttackAffect f)
			{
				if (!q1Hg1VvPFEj(f) && !f.HasAllHp)
				{
					if (f.BuffVars.Count <= 0 && f.ImmunityVars.Count <= 0)
					{
						return f.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0);
					}
				}
				return true;
			});
		}
		return true;
	}

	public void Reset()
	{
		MrQg19ZPyhi();
		Pf6g1sBKDil.Clear();
		Fktg1TaQ3r9.Clear();
		vuDg1z3pyWM.Clear();
		AdVg1fE0QhI.Clear();
		XaOg1A8Rav1.Clear();
		YHZg11NN67h.Clear();
		aZ9gfMbAOMs.Clear();
		E74gfH00PrT.Clear();
		ONwgf0vy5kh.Clear();
		qaWgfDFM963.Clear();
		Uvegfby4yuq.Clear();
		lo6gfyOCIMY.Clear();
		BwtgfgYqUMG.Clear();
		CCNgfEbpp9X.Clear();
		pWOgfusvdxv.Clear();
		XJDgfKgcugc.Clear();
		M5TgfP8cr8p.Clear();
		krhgfGR83O1.Clear();
		pyNgf6HiPtV.Clear();
		F4ngfovlP5J.Clear();
		j5ugfSuOwfE.Clear();
		zhngfxHqBQ4.Clear();
		nnpgfcHFkJW.Clear();
		ejYgfrLVmuU.Clear();
		tmbgf5UEDAU.Clear();
		pwwgfLwlZXT.Clear();
		v5Bgf8T4rqV.Clear();
		r6vgfOXWwDV.Clear();
		CxlgfJGYGK5.Clear();
		Ylygfd8EjRf.Clear();
		jOHgfYMsrcy.Clear();
		WcNgf47r3BN.Clear();
		TVPgfecKlvf.Clear();
		iWxgfiBMNyF = (rpFgfFEuA3Q = 0u);
		v2kgfab36OX = null;
		x5Dgf3SMIcp = E81g1pNmFcO.StartedAt != default(DateTime) && E81g1pNmFcO.Round == 0;
	}

	public void Begin()
	{
		tmbgf5UEDAU[E81g1pNmFcO.MyUin] = (byte)E81g1pNmFcO.MyActiveIndex;
		tmbgf5UEDAU[E81g1pNmFcO.RivalUin] = (byte)E81g1pNmFcO.RivalActiveIndex;
		Snapshot();
		Kxggf7mcSgd = E81g1pNmFcO.State.WeatherId;
		hPTgfnbeR9m = E81g1pNmFcO.State.WeatherEndRound;
	}

	private void Snapshot()
	{
		uint[] array = new uint[2] { E81g1pNmFcO.MyUin, E81g1pNmFcO.RivalUin };
		foreach (uint num in array)
		{
			foreach (SpiritState item in cB1g1im6dMo(num))
			{
				Pet key = new Pet(num, (byte)item.Index);
				Fktg1TaQ3r9[key] = item.Hp;
				XaOg1A8Rav1[key] = item.Shield;
				AdVg1fE0QhI[key] = (int[])item.Stages.Clone();
				if (iWxgfiBMNyF == 0 && !vuDg1z3pyWM.ContainsKey(key) && item.PpKnown)
				{
					vuDg1z3pyWM[key] = (byte[])item.Pps.Clone();
				}
			}
		}
	}

	private void LFmg1ILqR7q(uint P_0, byte P_1, bool P_2 = false)
	{
		bool flag = !S4ag14WBYcD(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = iwbg1Fqmm6d(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = tmbgf5UEDAU.GetValueOrDefault(P_0);
		if (valueOrDefault != P_1)
		{
			Pet oR2YROEQwk1LCsMMXPWn2 = new Pet(P_0, valueOrDefault);
			CCNgfEbpp9X[oR2YROEQwk1LCsMMXPWn2] = Math.Max(E81g1pNmFcO.Round, iWxgfiBMNyF) + 1;
			if (P_2)
			{
				CCNgfEbpp9X.Remove(new Pet(P_0, P_1));
			}
			tmbgf5UEDAU[P_0] = P_1;
			dlYg1WcsCGQ(oR2YROEQwk1LCsMMXPWn2);
		}
	}

	private void dlYg1WcsCGQ(Pet P_0)
	{
		CallbackScope62_0 CS_0024_003C_003E8__locals23 = new CallbackScope62_0();
		CS_0024_003C_003E8__locals23.QdDE2FL1y37 = P_0;
		YHZg11NN67h.Remove(CS_0024_003C_003E8__locals23.QdDE2FL1y37);
		M5TgfP8cr8p.Remove(CS_0024_003C_003E8__locals23.QdDE2FL1y37);
		krhgfGR83O1.Remove(CS_0024_003C_003E8__locals23.QdDE2FL1y37);
		Uvegfby4yuq.Remove(CS_0024_003C_003E8__locals23.QdDE2FL1y37);
		ejYgfrLVmuU.Remove(CS_0024_003C_003E8__locals23.QdDE2FL1y37);
		(Pet, uint)[] array = ONwgf0vy5kh.Keys.Where(((Pet, uint) k) => k.Item1 == CS_0024_003C_003E8__locals23.QdDE2FL1y37).ToArray();
		foreach ((Pet, uint) key in array)
		{
			ONwgf0vy5kh.Remove(key);
		}
		lo6gfyOCIMY.Remove(CS_0024_003C_003E8__locals23.QdDE2FL1y37);
		pWOgfusvdxv.Remove(CS_0024_003C_003E8__locals23.QdDE2FL1y37);
		BwtgfgYqUMG.Remove(CS_0024_003C_003E8__locals23.QdDE2FL1y37);
		zhngfxHqBQ4.Remove(CS_0024_003C_003E8__locals23.QdDE2FL1y37);
		nnpgfcHFkJW.Remove(CS_0024_003C_003E8__locals23.QdDE2FL1y37);
		(Pet, Pet)[] array2 = pyNgf6HiPtV.Keys.Where<(Pet, Pet)>(((Pet Source, Pet Target) k) => k.Target == CS_0024_003C_003E8__locals23.QdDE2FL1y37).ToArray();
		foreach ((Pet, Pet) key2 in array2)
		{
			pyNgf6HiPtV.Remove(key2);
		}
		aZ9gfMbAOMs.RemoveWhere(((Pet Source, Pet Target) w) => w.Target == CS_0024_003C_003E8__locals23.QdDE2FL1y37);
		foreach (HealingBlockObservationState value2 in XJDgfKgcugc.Values)
		{
			if (value2.l9eENqwWUOL == CS_0024_003C_003E8__locals23.QdDE2FL1y37)
			{
				value2.l9eENqwWUOL = default(Pet);
				value2.eXXENvd4nb2 = 0;
			}
		}
		if (XJDgfKgcugc.TryGetValue(CS_0024_003C_003E8__locals23.QdDE2FL1y37, out HealingBlockObservationState value))
		{
			value.l9eENqwWUOL = default(Pet);
			value.eXXENvd4nb2 = 0;
		}
		string[] array3 = Pf6g1sBKDil.Keys.ToArray();
		int num2 = 0;
		for (; num2 < array3.Length; num2++)
		{
			string key3 = array3[num2];
			Effect napSlJEQAUe5VOau7Gp10 = Pf6g1sBKDil[key3];
			bool flag;
			switch (napSlJEQAUe5VOau7Gp10.vxaENc8tD4W())
			{
			default:
				flag = false;
				break;
			case HealingBlockTarget.Opponent:
				flag = napSlJEQAUe5VOau7Gp10.OEHENuqHNCN() == CS_0024_003C_003E8__locals23.QdDE2FL1y37;
				break;
			case HealingBlockTarget.Both:
				flag = napSlJEQAUe5VOau7Gp10.Source == CS_0024_003C_003E8__locals23.QdDE2FL1y37 || napSlJEQAUe5VOau7Gp10.Target == CS_0024_003C_003E8__locals23.QdDE2FL1y37 || napSlJEQAUe5VOau7Gp10.OEHENuqHNCN() == CS_0024_003C_003E8__locals23.QdDE2FL1y37;
				break;
			case HealingBlockTarget.Self:
				flag = napSlJEQAUe5VOau7Gp10.Source == CS_0024_003C_003E8__locals23.QdDE2FL1y37;
				break;
			}
			if (flag)
			{
				Pf6g1sBKDil.Remove(key3);
			}
			else if (napSlJEQAUe5VOau7Gp10.vxaENc8tD4W() == HealingBlockTarget.Unspecified && (napSlJEQAUe5VOau7Gp10.Source == CS_0024_003C_003E8__locals23.QdDE2FL1y37 || napSlJEQAUe5VOau7Gp10.Target == CS_0024_003C_003E8__locals23.QdDE2FL1y37))
			{
				Dictionary<string, Effect> pf6g1sBKDil = Pf6g1sBKDil;
				Effect obj = napSlJEQAUe5VOau7Gp10.yYNEQf9qDLi();
				obj.XaVENJfwhLg(false);
				pf6g1sBKDil[key3] = obj;
			}
		}
	}

	public void OnReplace(ReplaceSpirit c)
	{
		if (tmbgf5UEDAU.Count == 0)
		{
			Begin();
		}
		LFmg1ILqR7q(c.Id, c.NewIndex, true);
		h3Tg1kpi0cf();
	}

	public bool BeginDecision(uint round)
	{
		rpFgfFEuA3Q = Math.Max(rpFgfFEuA3Q, round);
		return h3Tg1kpi0cf();
	}

	private void FvSg1qcqe48(Pet P_0, Pet P_1, uint P_2, uint P_3, string P_4, HealingBlockTarget P_5 = HealingBlockTarget.Unspecified, bool P_6 = true, bool P_7 = false, Pet P_8 = default(Pet))
	{
		if (!lJkg1n5o1A2(P_1))
		{
			return;
		}
		if (!rpyg1aPTIHR(P_1))
		{
			string key = $"{"healing-block/"}{P_0.YYfEQXi7VsX()}/{P_0.KS9EQNwuMrq()}/{P_2}/{P_1.YYfEQXi7VsX()}/{P_1.KS9EQNwuMrq()}";
			if (!Pf6g1sBKDil.TryGetValue(key, out Effect value) || !value.E4cENDM0H33() || P_6 || value.yXkENMahfNf() != P_3)
			{
				Pf6g1sBKDil[key] = new Effect(P_0, P_1, (P_8 == default(Pet)) ? FEog17HWOY1(P_0) : P_8, P_2, P_3, P_5, P_4, P_6, P_7);
			}
		}
		else
		{
		}
	}

	private void sGog1vcvxoZ(Pet P_0, Pet P_1, uint P_2, uint P_3, string P_4, HealingBlockTarget P_5 = HealingBlockTarget.Both, bool P_6 = true)
	{
		FvSg1qcqe48(P_0, P_1, P_2, P_3, P_4, P_5, P_6, false, P_1);
		FvSg1qcqe48(P_0, P_0, P_2, P_3, P_4, P_5, P_6, false, P_1);
	}

	private HealingBlockTimingKind Bsjg1B0CwpY(AttackResInfo P_0, Pet P_1, byte P_2)
	{
		int num = 6;
		while (true)
		{
			CallbackScope67_0 CS_0024_003C_003E8__locals9 = new CallbackScope67_0();
			while (true)
			{
				CS_0024_003C_003E8__locals9.m6wE2WwOTYh = P_1;
				while (true)
				{
					IL_0074:
					CS_0024_003C_003E8__locals9.nwQE2qDhDS1 = P_2;
					while (true)
					{
						IL_00c3:
						AttackAffect[] source = P_0.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals9.m6wE2WwOTYh.YYfEQXi7VsX() && f.Index == CS_0024_003C_003E8__locals9.m6wE2WwOTYh.KS9EQNwuMrq()).ToArray();
						if (!source.Any((AttackAffect f) => f.BuffVars.Any((BuffInfo b) => b.Id == CS_0024_003C_003E8__locals9.nwQE2qDhDS1 && b.BuffType == 1)))
						{
							if (source.Any((AttackAffect f) => f.ImmunityVars.Any((ImmunityInfo i) => i.ImmunityType == 2 && i.TypeId == CS_0024_003C_003E8__locals9.nwQE2qDhDS1)))
							{
								return (HealingBlockTimingKind)0;
							}
							while (true)
							{
								IL_0087:
								if (P_0.SkillId == 3600 && P_0.DefenseId == CS_0024_003C_003E8__locals9.m6wE2WwOTYh.YYfEQXi7VsX())
								{
									while (P_0.DefenseIndex == CS_0024_003C_003E8__locals9.m6wE2WwOTYh.KS9EQNwuMrq())
									{
										while ((P_0.OtherImbuff & (0x8000 | (1 << CS_0024_003C_003E8__locals9.nwQE2qDhDS1 - 1))) != 0)
										{
											num = 14;
											while (true)
											{
												switch (num)
												{
												case 995:
													break;
												default:
													goto end_IL_0007;
												case 14:
													return (HealingBlockTimingKind)0;
												case 3:
													goto IL_005f;
												case 1:
													goto IL_0074;
												case 6:
													goto end_IL_0052;
												case 2:
													goto IL_0087;
												case 4:
													goto IL_0096;
												case 7:
													goto IL_00c3;
												case 0:
													goto IL_00e5;
												}
												continue;
												end_IL_0007:
												break;
											}
											goto end_IL_0087;
											IL_00e5:;
										}
										break;
										IL_005f:;
									}
								}
								return (HealingBlockTimingKind)2;
								end_IL_0087:
								break;
							}
							break;
						}
						goto IL_0096;
						IL_0096:
						return (HealingBlockTimingKind)1;
					}
					break;
				}
				continue;
				end_IL_0052:
				break;
			}
		}
	}

	private int? CDag1jZhGQv(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope68_0 CS_0024_003C_003E8__locals5 = new CallbackScope68_0();
		CS_0024_003C_003E8__locals5.GQVE2ZDvZVg = P_0;
		SpiritState spiritState = iwbg1Fqmm6d(CS_0024_003C_003E8__locals5.GQVE2ZDvZVg);
		if (spiritState == null)
		{
			return null;
		}
		int num2 = Array.IndexOf(spiritState.SkillIds, (ushort)P_1.SkillId);
		if (num2 < 0)
		{
			return null;
		}
		byte[] array = P_1.AttackAffects.LastOrDefault((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals5.GQVE2ZDvZVg.YYfEQXi7VsX() && f.Index == CS_0024_003C_003E8__locals5.GQVE2ZDvZVg.KS9EQNwuMrq() && f.IsPp)?.PpVar;
		if (array == null || array.Length < 4 || (!vuDg1z3pyWM.ContainsKey(CS_0024_003C_003E8__locals5.GQVE2ZDvZVg) && !array.Any((byte n) => n > 0)))
		{
			return null;
		}
		return array[num2];
	}

	private HealingBlockTimingKind NKlg1ZcDVJ0(Pet P_0, Pet P_1, AttackResInfo P_2)
	{
		SpiritState spiritState = iwbg1Fqmm6d(P_1);
		if (spiritState == null || spiritState.MaxHp <= 0)
		{
			return (HealingBlockTimingKind)2;
		}
		int num2 = Fktg1TaQ3r9.GetValueOrDefault(P_0);
		int valueOrDefault = Fktg1TaQ3r9.GetValueOrDefault(P_1);
		HealingBlockTimingKind result = (HealingBlockTimingKind)2;
		foreach (AttackAffect attackAffect in P_2.AttackAffects)
		{
			if (!q1Hg1VvPFEj(attackAffect))
			{
				continue;
			}
			if (attackAffect.Id == P_0.YYfEQXi7VsX() && attackAffect.Index == P_0.KS9EQNwuMrq())
			{
				num2 = attackAffect.HpVar.HpLeft;
			}
			if (attackAffect.Id == P_1.YYfEQXi7VsX() && attackAffect.Index == P_1.KS9EQNwuMrq())
			{
				valueOrDefault = attackAffect.HpVar.HpLeft;
				if (attackAffect.HpVar.HpV < 0)
				{
					result = ((num2 > valueOrDefault && valueOrDefault * 5 < spiritState.MaxHp * 3) ? ((HealingBlockTimingKind)1) : ((HealingBlockTimingKind)0));
				}
			}
		}
		return result;
	}

	private HealingBlockTimingKind TQog1UIrsGN(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope70_0 CS_0024_003C_003E8__locals21 = new CallbackScope70_0();
		CS_0024_003C_003E8__locals21.pdHE2Ct4Tgp = P_0;
		CS_0024_003C_003E8__locals21.ekXE2h30Ab3 = this;
		CS_0024_003C_003E8__locals21.lecE2X2OK3i = P_1;
		SpiritState spiritState = iwbg1Fqmm6d(CS_0024_003C_003E8__locals21.pdHE2Ct4Tgp);
		if (spiritState != null)
		{
			if (spiritState.MaxHp > 0)
			{
				if (Fktg1TaQ3r9.GetValueOrDefault(CS_0024_003C_003E8__locals21.pdHE2Ct4Tgp) * 2 > spiritState.MaxHp)
				{
					return (HealingBlockTimingKind)0;
				}
				SpiritState[] source = cB1g1im6dMo(CS_0024_003C_003E8__locals21.pdHE2Ct4Tgp.YYfEQXi7VsX()).Where(delegate(SpiritState s)
				{
					return s.Index != CS_0024_003C_003E8__locals21.pdHE2Ct4Tgp.KS9EQNwuMrq() && s.Id != 0 && CS_0024_003C_003E8__locals21.ekXE2h30Ab3.Fktg1TaQ3r9.GetValueOrDefault(new Pet(CS_0024_003C_003E8__locals21.pdHE2Ct4Tgp.YYfEQXi7VsX(), (byte)s.Index)) > 0;
				}).ToArray();
				if (source.Any((SpiritState s) => CS_0024_003C_003E8__locals21.ekXE2h30Ab3.vuDg1z3pyWM.TryGetValue(new Pet(CS_0024_003C_003E8__locals21.pdHE2Ct4Tgp.YYfEQXi7VsX(), (byte)s.Index), out byte[] value) && value.All((byte n) => n == 0)))
				{
					return (HealingBlockTimingKind)1;
				}
				if (source.Any(delegate(SpiritState s)
				{
					CallbackScope70_1 CS_0024_003C_003E8__locals24 = new CallbackScope70_1();
					CS_0024_003C_003E8__locals24.gUQE2NPZYyG = CS_0024_003C_003E8__locals21;
					CS_0024_003C_003E8__locals24.xuiE2QafhIA = s;
					return CS_0024_003C_003E8__locals21.lecE2X2OK3i.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals24.gUQE2NPZYyG.pdHE2Ct4Tgp.YYfEQXi7VsX() && f.HasAllHp && f.AllSpiritsHp.Count >= CS_0024_003C_003E8__locals24.xuiE2QafhIA.Index && f.AllSpiritsHp[CS_0024_003C_003E8__locals24.xuiE2QafhIA.Index - 1] == 0) && CS_0024_003C_003E8__locals21.ekXE2h30Ab3.vuDg1z3pyWM.ContainsKey(new Pet(CS_0024_003C_003E8__locals21.pdHE2Ct4Tgp.YYfEQXi7VsX(), (byte)CS_0024_003C_003E8__locals24.xuiE2QafhIA.Index));
				}))
				{
					return (HealingBlockTimingKind)2;
				}
				if (!source.Any((SpiritState s) => !CS_0024_003C_003E8__locals21.ekXE2h30Ab3.vuDg1z3pyWM.ContainsKey(new Pet(CS_0024_003C_003E8__locals21.pdHE2Ct4Tgp.YYfEQXi7VsX(), (byte)s.Index))))
				{
					return (HealingBlockTimingKind)0;
				}
				return (HealingBlockTimingKind)2;
			}
		}
		return (HealingBlockTimingKind)2;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null, Func<AttackResInfo, int, bool>? isContinuation = null)
	{
global::MxClient.Core.Combat.AttackResInfo attackResInfo = default;
		if (result.Round < iWxgfiBMNyF || result.Round < E81g1pNmFcO.Round)
		{
			return;
		}
		if (tmbgf5UEDAU.Count == 0)
		{
			Begin();
		}
		v2kgfab36OX = cat ?? v2kgfab36OX;
		if (iWxgfiBMNyF != result.Round)
		{
			foreach (KeyValuePair<Pet, uint> item2 in r6vgfOXWwDV)
			{
				E74gfH00PrT[item2.Key] = (iWxgfiBMNyF, item2.Value);
			}
			iWxgfiBMNyF = result.Round;
			CxlgfJGYGK5.Clear();
			Ylygfd8EjRf.Clear();
			jOHgfYMsrcy.Clear();
			WcNgf47r3BN.Clear();
			TVPgfecKlvf.Clear();
			pwwgfLwlZXT.Clear();
			v5Bgf8T4rqV.Clear();
			r6vgfOXWwDV.Clear();
			j5ugfSuOwfE.Clear();
			F4ngfovlP5J.Clear();
			Snapshot();
			Kxggf7mcSgd = E81g1pNmFcO.State.WeatherId;
			hPTgfnbeR9m = E81g1pNmFcO.State.WeatherEndRound;
		}
		int num2 = 0;
		foreach (FightBlock block in result.Blocks)
		{
			CallbackScope71_0 CS_0024_003C_003E8__locals26 = new CallbackScope71_0();
			CS_0024_003C_003E8__locals26.LvSE2kuPkt7 = this;
			bool flag;
			bool flag2;
			bool flag4;
			bool flag5;
			if (!(block.Value is BuffAffect buffAffect))
			{
				if (!(((attackResInfo = block.Value as global::MxClient.Core.Combat.AttackResInfo) != null)))
				{
					continue;
				}
				num2++;
				if (!S4ag14WBYcD(attackResInfo.OffenseId) || !CxlgfJGYGK5.Add(JsonSerializer.Serialize(attackResInfo)))
				{
					continue;
				}
				CS_0024_003C_003E8__locals26.LKoE29DTDqn = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				int num3;
				if (attackResInfo.SkillType == 2)
				{
					uint skillId = attackResInfo.SkillId;
					num3 = ((skillId >= 1 && skillId <= 6) ? 1 : 0);
				}
				else
				{
					num3 = 0;
				}
				flag = (byte)num3 != 0;
				if (rpyg1aPTIHR(CS_0024_003C_003E8__locals26.LKoE29DTDqn) && !flag)
				{
					continue;
				}
				flag2 = F3kg1lylPLJ(attackResInfo);
				bool flag3 = CombatModel.t4ggvr3bS3v(attackResInfo);
				byte skillType = attackResInfo.SkillType;
				flag4 = skillType >= 1 && skillType <= 4 && !flag3 && !(isContinuation?.Invoke(attackResInfo, num2) ?? false);
				flag5 = flag4;
				if (!flag5)
				{
					skillType = attackResInfo.SkillType;
					bool flag6 = ((skillType == 1 || skillType == 5) ? true : false);
					flag5 = flag6 && flag2 && !flag3;
				}
				if (flag5)
				{
					pwwgfLwlZXT.TryAdd(CS_0024_003C_003E8__locals26.LKoE29DTDqn.YYfEQXi7VsX(), pwwgfLwlZXT.Count + 1);
				}
				if (flag4)
				{
					if (!flag2)
					{
						skillType = attackResInfo.SkillType;
						if (skillType < 2 || skillType > 4)
						{
							goto IL_01eb;
						}
					}
					v5Bgf8T4rqV.TryAdd(CS_0024_003C_003E8__locals26.LKoE29DTDqn.YYfEQXi7VsX(), (CS_0024_003C_003E8__locals26.LKoE29DTDqn, attackResInfo.SkillId, attackResInfo.SkillType));
				}
				goto IL_01eb;
			}
			lA0g1RktxiD(buffAffect);
			continue;
			IL_01eb:
			if (flag)
			{
				LFmg1ILqR7q(CS_0024_003C_003E8__locals26.LKoE29DTDqn.YYfEQXi7VsX(), (byte)attackResInfo.SkillId, true);
				lPwg1XYm0BY(attackResInfo, CS_0024_003C_003E8__locals26.LKoE29DTDqn);
				continue;
			}
			if (flag4)
			{
				LFmg1ILqR7q(CS_0024_003C_003E8__locals26.LKoE29DTDqn.YYfEQXi7VsX(), CS_0024_003C_003E8__locals26.LKoE29DTDqn.KS9EQNwuMrq());
				if (attackResInfo.DefenseId == Sc6g1esKQPA(CS_0024_003C_003E8__locals26.LKoE29DTDqn.YYfEQXi7VsX()) && !rpyg1aPTIHR(new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex)))
				{
					LFmg1ILqR7q(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
				}
			}
			Pet oR2YROEQwk1LCsMMXPWn2 = FEog17HWOY1(CS_0024_003C_003E8__locals26.LKoE29DTDqn);
			bool flag7;
			if (pwwgfLwlZXT.TryGetValue(CS_0024_003C_003E8__locals26.LKoE29DTDqn.YYfEQXi7VsX(), out var value))
			{
				flag7 = !pwwgfLwlZXT.TryGetValue(oR2YROEQwk1LCsMMXPWn2.YYfEQXi7VsX(), out var value2) || value < value2;
			}
			else
			{
				flag7 = false;
			}
			int num5;
			if (flag4 && attackResInfo.SkillType == 1)
			{
				(Pet, uint, byte) valueOrDefault = v5Bgf8T4rqV.GetValueOrDefault(CS_0024_003C_003E8__locals26.LKoE29DTDqn.YYfEQXi7VsX());
				Pet item = valueOrDefault.Item1;
				uint skillId = valueOrDefault.Item2;
				byte skillType = valueOrDefault.Item3;
				Pet oR2YROEQwk1LCsMMXPWn3 = CS_0024_003C_003E8__locals26.LKoE29DTDqn;
				uint skillId2 = attackResInfo.SkillId;
				byte skillType2 = attackResInfo.SkillType;
				num5 = ((item == oR2YROEQwk1LCsMMXPWn3 && skillId == skillId2 && skillType == skillType2) ? 1 : 0);
			}
			else
			{
				num5 = 0;
			}
			bool flag8 = (byte)num5 != 0;
			if (flag8)
			{
				r6vgfOXWwDV[CS_0024_003C_003E8__locals26.LKoE29DTDqn] = attackResInfo.SkillId;
			}
			if (flag4)
			{
				string[] array = (from x in Pf6g1sBKDil.Where<KeyValuePair<string, Effect>>(delegate(KeyValuePair<string, Effect> x)
					{
						return x.Value.NinENGRPufH() == 3243 && x.Value.Target.YYfEQXi7VsX() == CS_0024_003C_003E8__locals26.LKoE29DTDqn.YYfEQXi7VsX() && x.Value.yXkENMahfNf() == CS_0024_003C_003E8__locals26.LvSE2kuPkt7.iWxgfiBMNyF + 1 && !x.Value.E4cENDM0H33();
					})
					select x.Key).ToArray();
				foreach (string key in array)
				{
					if (attackResInfo.SkillType != 1 || !J3cg13Xyr3M(attackResInfo.SkillId))
					{
						Pf6g1sBKDil.Remove(key);
						continue;
					}
					Dictionary<string, Effect> pf6g1sBKDil = Pf6g1sBKDil;
					Effect obj = Pf6g1sBKDil[key].yYNEQf9qDLi();
					obj.XaVENJfwhLg(true);
					pf6g1sBKDil[key] = obj;
				}
			}
			flag5 = flag2;
			if (flag5)
			{
				byte skillType2 = attackResInfo.SkillType;
				bool flag6 = ((skillType2 == 1 || skillType2 == 5) ? true : false);
				flag5 = flag6;
			}
			bool flag9 = flag5 && WcNgf47r3BN.Add((CS_0024_003C_003E8__locals26.LKoE29DTDqn, attackResInfo.SkillId));
			flag5 = tmbgf5UEDAU.GetValueOrDefault(CS_0024_003C_003E8__locals26.LKoE29DTDqn.YYfEQXi7VsX()) == CS_0024_003C_003E8__locals26.LKoE29DTDqn.KS9EQNwuMrq() && lJkg1n5o1A2(CS_0024_003C_003E8__locals26.LKoE29DTDqn) && flag2;
			if (flag5)
			{
				byte skillType2 = attackResInfo.SkillType;
				bool flag6 = ((skillType2 == 1 || skillType2 == 5) ? true : false);
				flag5 = flag6;
			}
			if (flag5)
			{
				qaWgfDFM963.Remove(CS_0024_003C_003E8__locals26.LKoE29DTDqn);
				if (flag9)
				{
					Vgdg1wWc8Bo(CS_0024_003C_003E8__locals26.LKoE29DTDqn, oR2YROEQwk1LCsMMXPWn2, attackResInfo);
				}
				xgBg1muUVLH(CS_0024_003C_003E8__locals26.LKoE29DTDqn, oR2YROEQwk1LCsMMXPWn2, attackResInfo, flag7, flag8, flag9, result);
			}
			lPwg1XYm0BY(attackResInfo, CS_0024_003C_003E8__locals26.LKoE29DTDqn);
			if (attackResInfo.Weather == 0)
			{
				continue;
			}
			Kxggf7mcSgd = attackResInfo.Weather;
			hPTgfnbeR9m = iWxgfiBMNyF + attackResInfo.SkillBgFlag;
		}
		Pet[] array2 = (from x in Fktg1TaQ3r9
			where x.Value == 0
			select x.Key).ToArray();
		foreach (Pet oR2YROEQwk1LCsMMXPWn4 in array2)
		{
			rY3g1NXCHin(oR2YROEQwk1LCsMMXPWn4);
		}
		h3Tg1kpi0cf();
		trace?.Invoke($"healing-block round={iWxgfiBMNyF} marks={Pf6g1sBKDil.Count}");
	}

	private void xgBg1muUVLH(Pet P_0, Pet P_1, AttackResInfo P_2, bool P_3, bool P_4, bool P_5, FightResult P_6)
	{
		CallbackScope72_0 CS_0024_003C_003E8__locals133 = new CallbackScope72_0();
		CS_0024_003C_003E8__locals133.Du5E2fQ6bT1 = P_1;
		bool flag4 = default(bool);
		int num4 = default(int);
		byte b = default(byte);
		string[] array = default(string[]);
		HealingBlockTimingKind cTuEQXEQsFvck3DftjvX2 = default(HealingBlockTimingKind);
		int? num6 = default(int?);
		int num7 = default(int);
		SpiritState spiritState = default(SpiritState);
		HealingBlockTimingKind value2 = default(HealingBlockTimingKind);
		bool? flag6 = default(bool?);
		HealingBlockTimingKind valueOrDefault = default(HealingBlockTimingKind);
		int? num9 = default(int?);
		HealingBlockTimingKind cTuEQXEQsFvck3DftjvX3 = default(HealingBlockTimingKind);
		byte combatType = default(byte);
		bool flag7 = default(bool);
		HealingBlockTimingKind cTuEQXEQsFvck3DftjvX4 = default(HealingBlockTimingKind);
		string key = default(string);
		(uint, uint) value3 = default((uint, uint));
		AttackResInfo attackResInfo = default(AttackResInfo);
		while (true)
		{
			CS_0024_003C_003E8__locals133.i2vE2zhfKiC = P_0;
			CS_0024_003C_003E8__locals133.TpTE9yp7BTk = this;
			while (true)
			{
				if (P_2.IsMiss)
				{
					goto IL_061e;
				}
				CS_0024_003C_003E8__locals133.GsXE9b94WE0 = P_2.SkillId;
				bool flag = ehPg1toMVYW(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, P_2, P_4, P_5);
				uint num = CS_0024_003C_003E8__locals133.GsXE9b94WE0;
				while (true)
				{
					IL_0d58:
					if (num > 2997)
					{
						goto IL_07d1;
					}
					if (num == 2431 || num == 2997)
					{
						goto IL_0be3;
					}
					goto IL_0d7a;
					IL_0d93:
					if (num == 3419)
					{
						goto IL_0be3;
					}
					goto IL_0d7a;
					IL_0d7a:
					bool flag2 = false;
					goto IL_0ae8;
					IL_07d1:
					if (num == 3226)
					{
						goto IL_0be3;
					}
					goto IL_0d93;
					IL_0be3:
					flag2 = true;
					goto IL_0ae8;
					IL_0ae8:
					while (true)
					{
						IL_0ae8_2:
						bool flag3 = flag2;
						if (P_3)
						{
							goto IL_0f15;
						}
						int num2 = 0;
						goto IL_1094;
						IL_1094:
						flag2 = (byte)num2 != 0;
						while (true)
						{
							IL_0937:
							if (flag2)
							{
								goto IL_05ba;
							}
							goto IL_0d4c;
							IL_05ba:
							num = CS_0024_003C_003E8__locals133.GsXE9b94WE0;
							goto IL_0d82;
							IL_0d82:
							if (num <= 2537)
							{
								goto IL_0523;
							}
							goto IL_08b3;
							IL_08b3:
							if (num <= 3226)
							{
								goto IL_097d;
							}
							goto IL_09a6;
							IL_097d:
							if (num != 2997)
							{
								goto IL_039f;
							}
							goto IL_063b;
							IL_063b:
							flag4 = true;
							goto IL_0257;
							IL_0257:
							flag2 = flag4;
							goto IL_0d4c;
							IL_0d4c:
							int num3;
							while (true)
							{
								IL_0d4c_2:
								if (!flag2)
								{
									goto IL_047d;
								}
								goto IL_109b;
								IL_109b:
								FvSg1qcqe48(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, CS_0024_003C_003E8__locals133.GsXE9b94WE0, iWxgfiBMNyF + 1, flag3 ? "首回合先手，禁止对手当回合后手回复精力" : "先手，禁止对手当回合后手回复精力");
								goto IL_047d;
								IL_047d:
								while (true)
								{
									IL_047d_2:
									flag2 = CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3419 && flag && P_3;
									num3 = 147;
									while (true)
									{
										IL_0d01:
										if (!flag2)
										{
											goto IL_0268;
										}
										goto IL_0a8a;
										IL_0a8a:
										num4 = Kxggf7mcSgd;
										goto IL_0421;
										IL_0421:
										if (num4 == 0)
										{
											goto IL_0a97;
										}
										goto IL_0f07;
										IL_0f07:
										if (num4 != 21 && num4 != 100)
										{
											goto IL_0260;
										}
										goto IL_0a97;
										IL_0260:
										flag4 = false;
										goto IL_0b0d;
										IL_0a97:
										flag4 = true;
										goto IL_0b0d;
										IL_0b0d:
										flag2 = !flag4;
										goto IL_0268;
										IL_0268:
										while (true)
										{
											IL_0268_2:
											if (!flag2)
											{
												goto IL_05c8;
											}
											goto IL_0b92;
											IL_05c8:
											if (!(CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3243 && P_3))
											{
												goto IL_0dfa;
											}
											goto IL_10df;
											IL_0dfa:
											while (true)
											{
												IL_0dfa_2:
												if (CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 2971 && P_3)
												{
													goto IL_0381;
												}
												goto IL_0a4a;
												IL_0a4a:
												while (true)
												{
													IL_0a4a_2:
													if (!(CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3600 && flag) && CS_0024_003C_003E8__locals133.GsXE9b94WE0 != 3131)
													{
														goto IL_0643;
													}
													goto IL_0a34;
													IL_0ef3:
													num4 = 0;
													goto IL_0a5e;
													IL_0a34:
													b = (byte)((CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3600) ? 6 : 3);
													goto IL_0e47;
													IL_0a5e:
													if (num4 >= array.Length)
													{
														goto IL_0643;
													}
													goto IL_0a6b;
													IL_0643:
													while (true)
													{
														IL_0643_2:
														if (CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3279)
														{
															goto IL_03b0;
														}
														goto IL_0ab7;
														IL_0ab7:
														if (!(CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 2435 && P_5))
														{
															goto IL_0951;
														}
														goto IL_0cd5;
														IL_0cd5:
														FtCg1C6TYHE(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, P_2);
														goto IL_0951;
														IL_0951:
														while (true)
														{
															IL_0951_2:
															if (CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 2604)
															{
																goto IL_0af0;
															}
															goto IL_0bf6;
															IL_0bf6:
															while (true)
															{
																IL_0bf6_2:
																if (CS_0024_003C_003E8__locals133.GsXE9b94WE0 != 2631)
																{
																	goto IL_02f3;
																}
																num3 = 109;
																goto IL_0b60;
																IL_0c58:
																sGog1vcvxoZ(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, CS_0024_003C_003E8__locals133.GsXE9b94WE0, 0u, "固伤结算后自身精力高于对手，且对手低于60%；任一方换下/阵亡清除", HealingBlockTarget.Both, cTuEQXEQsFvck3DftjvX2 == (HealingBlockTimingKind)1);
																goto IL_02f3;
																IL_02f3:
																if (!(CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 2839 && P_4))
																{
																	goto IL_0ec1;
																}
																goto IL_0f68;
																IL_0ec1:
																while (true)
																{
																	IL_0ec1_2:
																	if (!(CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3029 && P_4))
																	{
																		goto IL_04eb;
																	}
																	goto IL_0b2b;
																	IL_04eb:
																	while (true)
																	{
																		IL_04eb_2:
																		if (P_4 && CS_0024_003C_003E8__locals133.GsXE9b94WE0 != 3029 && !J3cg13Xyr3M(CS_0024_003C_003E8__locals133.GsXE9b94WE0))
																		{
																			goto IL_04f7;
																		}
																		int num5 = 0;
																		goto IL_11f9;
																		IL_0e83:
																		FvSg1qcqe48(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, 3029u, iWxgfiBMNyF + 1, "荣光加冕内主动使用其他变化技能，结算后该技能PP≥7", HealingBlockTarget.Unspecified, num6.HasValue);
																		goto IL_0b7c;
																		IL_0b7c:
																		while (true)
																		{
																			IL_0b7c_2:
																			if (CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3922)
																			{
																				if (j5ugfSuOwfE.Contains(CS_0024_003C_003E8__locals133.i2vE2zhfKiC))
																				{
																					goto IL_1059;
																				}
																				num3 = 136;
																			}
																			goto IL_09ba;
																			IL_09ba:
																			while (true)
																			{
																				IL_09ba_2:
																				if (!P_5 || CS_0024_003C_003E8__locals133.GsXE9b94WE0 != 3715)
																				{
																					goto IL_0d0d;
																				}
																				num7 = Math.Min(3, YHZg11NN67h.GetValueOrDefault(CS_0024_003C_003E8__locals133.i2vE2zhfKiC) + 1);
																				goto IL_0e2e;
																				IL_0f20:
																				aZ9gfMbAOMs.Add((CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1));
																				num7 = 0;
																				goto IL_030e;
																				IL_030e:
																				YHZg11NN67h[CS_0024_003C_003E8__locals133.i2vE2zhfKiC] = num7;
																				goto IL_0d0d;
																				IL_0d0d:
																				while (true)
																				{
																					IL_0d0d_2:
																					if (P_5 && CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3722 && aZ9gfMbAOMs.Contains((CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1)))
																					{
																						goto IL_05e3;
																					}
																					goto IL_0b4a;
																					IL_05e3:
																					if (YHZg11NN67h.GetValueOrDefault(CS_0024_003C_003E8__locals133.i2vE2zhfKiC) != 3)
																					{
																						goto IL_0b4a;
																					}
																					YHZg11NN67h[CS_0024_003C_003E8__locals133.i2vE2zhfKiC] = 0;
																					goto IL_0fa2;
																					IL_0fa2:
																					FvSg1qcqe48(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, CS_0024_003C_003E8__locals133.GsXE9b94WE0, iWxgfiBMNyF + 2, "目标带蛛网且本次消耗3层蛛丝，禁疗2回合");
																					goto IL_0b4a;
																					IL_0b4a:
																					while (true)
																					{
																						IL_0b4a_2:
																						if (CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3722)
																						{
																							spiritState = iwbg1Fqmm6d(CS_0024_003C_003E8__locals133.i2vE2zhfKiC);
																							goto IL_0bd7;
																						}
																						goto IL_0d19;
																						IL_0b19:
																						if (spiritState.MaxHp > 0)
																						{
																							goto IL_03fc;
																						}
																						goto IL_0d19;
																						IL_0d19:
																						if (CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3823 && P_4)
																						{
																							M5TgfP8cr8p[CS_0024_003C_003E8__locals133.i2vE2zhfKiC] = ((!AdVg1fE0QhI.TryGetValue(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, out int[] value)) ? ((HealingBlockTimingKind)2) : (value.Any((int n) => n < 0) ? ((HealingBlockTimingKind)1) : M5TgfP8cr8p.GetValueOrDefault(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, (HealingBlockTimingKind)0)));
																						}
																						while (true)
																						{
																							IL_088a:
																							if (!(CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3824 && P_5))
																							{
																								goto IL_0efb;
																							}
																							goto IL_1274;
																							IL_0efb:
																							if (P_5)
																							{
																								goto IL_0671;
																							}
																							goto IL_1299;
																							IL_1299:
																							int num8 = 0;
																							goto IL_129a;
																							IL_129a:
																							if (((uint)num8 & (P_3 ? 1u : 0u)) == 0)
																							{
																								goto IL_0a9c;
																							}
																							goto IL_0fed;
																							IL_0fed:
																							FvSg1qcqe48(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, 3824u, iWxgfiBMNyF + 1, "踏罡步斗持壶天法宝后，下一次威力技能先手禁疗", HealingBlockTarget.Unspecified, value2 == (HealingBlockTimingKind)1);
																							goto IL_0a9c;
																							IL_0a9c:
																							while (true)
																							{
																								IL_0a9c_2:
																								if (CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3860 && P_5)
																								{
																									while (true)
																									{
																										IL_02b0:
																										if (flag)
																										{
																											while (true)
																											{
																												IL_12a7:
																												CombatCatalog? combatCatalog = v2kgfab36OX;
																												if (combatCatalog == null)
																												{
																													num3 = 82;
																													while (true)
																													{
																														switch (num3)
																														{
																														case 1127:
																															break;
																														case 24:
																														case 56:
																															goto end_IL_0006;
																														case 33:
																															goto IL_0260;
																														case 18:
																															goto IL_0268_2;
																														case 122:
																															goto IL_02a3;
																														case 41:
																															goto IL_02b0;
																														case 126:
																															goto IL_0327;
																														case 64:
																															goto IL_0353;
																														case 86:
																															goto IL_0381;
																														case 69:
																															goto IL_039f;
																														case 30:
																															goto IL_03b0;
																														case 89:
																															goto end_IL_0937;
																														case 34:
																															goto IL_03fc;
																														case 48:
																															goto IL_0421;
																														case 79:
																															goto IL_042d;
																														case 19:
																															goto IL_0439;
																														case 65:
																															goto IL_0460;
																														case 37:
																														case 123:
																															goto IL_047d_2;
																														case 99:
																															goto IL_049d;
																														case 58:
																															goto IL_04be;
																														case 13:
																															goto IL_04d0;
																														case 6:
																															goto IL_04eb_2;
																														case 32:
																															goto IL_04f7;
																														case 3:
																															goto IL_0516;
																														case 12:
																															goto IL_0523;
																														case 29:
																															goto IL_0534;
																														case 62:
																															goto IL_056e;
																														default:
																															goto IL_05ba;
																														case 102:
																															goto IL_05e3;
																														case 103:
																															goto IL_061e;
																														case 54:
																															goto IL_062a;
																														case 27:
																														case 52:
																															goto IL_0643_2;
																														case 26:
																															goto IL_0671;
																														case 23:
																															goto IL_06a0;
																														case 51:
																															goto IL_06c0;
																														case 57:
																														case 128:
																															goto IL_06e8;
																														case 83:
																															goto IL_0713;
																														case 9:
																															goto IL_0769;
																														case 61:
																														case 93:
																															goto IL_078b;
																														case 81:
																														case 82:
																															goto IL_0793;
																														case 67:
																															goto IL_07d1;
																														case 117:
																															goto IL_07e2;
																														case 10:
																															goto IL_0866;
																														case 130:
																															goto IL_087f;
																														case 106:
																															goto IL_088a;
																														case 25:
																															goto IL_08a5;
																														case 1:
																															goto IL_08b3;
																														case 35:
																														case 87:
																															goto IL_090b;
																														case 116:
																															goto IL_0926;
																														case 97:
																															goto IL_0937;
																														case 115:
																															goto IL_0951_2;
																														case 53:
																															goto IL_097d;
																														case 80:
																															goto IL_09a6;
																														case 95:
																														case 136:
																															goto IL_09ba_2;
																														case 16:
																														case 50:
																															goto IL_09c3;
																														case 31:
																															goto IL_09de;
																														case 114:
																															goto IL_0a04;
																														case 22:
																															goto IL_0a0d;
																														case 127:
																															goto IL_0a28;
																														case 108:
																															goto IL_0a34;
																														case 124:
																															goto IL_0a4a_2;
																														case 45:
																														case 121:
																															goto IL_0a5e;
																														case 134:
																															goto IL_0a6b;
																														case 8:
																															goto IL_0a77;
																														case 92:
																															goto IL_0a8a;
																														case 75:
																															goto IL_0a9c_2;
																														case 113:
																															goto IL_0ae8_2;
																														case 118:
																															goto IL_0af0;
																														case 68:
																														case 72:
																															goto IL_0b0d;
																														case 96:
																															goto IL_0b19;
																														case 120:
																															goto IL_0b2b;
																														case 98:
																														case 104:
																															goto IL_0b4a_2;
																														case 109:
																															goto IL_0b60;
																														case 74:
																														case 129:
																														case 138:
																															goto IL_0b7c_2;
																														case 39:
																															goto IL_0b92;
																														case 131:
																															goto IL_0ba8;
																														case 49:
																															goto IL_0bc6;
																														case 42:
																															goto IL_0bd7;
																														case 107:
																															goto IL_0be3;
																														case 5:
																															goto IL_0bf6_2;
																														case 55:
																															return;
																														case 94:
																															goto IL_0c27;
																														case 36:
																															goto IL_0c40;
																														case 2:
																															goto IL_0c58;
																														case 28:
																															goto IL_0c84;
																														case 88:
																															goto IL_0cc9;
																														case 101:
																															goto IL_0cd5;
																														case 85:
																															goto IL_0cef;
																														case 147:
																															goto IL_0d01;
																														case 133:
																															goto IL_0d0d_2;
																														case 7:
																															goto IL_0d34;
																														case 59:
																														case 84:
																															goto IL_0d4c_2;
																														case 11:
																															goto IL_0d58;
																														case 17:
																															goto IL_0d69;
																														case 44:
																														case 100:
																															goto IL_0d7a;
																														case 66:
																															goto IL_0d82;
																														case 4:
																															goto IL_0d93;
																														case 60:
																															goto IL_0da1;
																														case 90:
																															goto IL_0dfa_2;
																														case 14:
																															goto IL_0e15;
																														case 105:
																															goto end_IL_03ec;
																														case 132:
																															goto IL_0e2e;
																														case 38:
																															goto IL_0e3b;
																														case 63:
																															goto IL_0e47;
																														case 43:
																														case 46:
																															goto IL_0e83;
																														case 91:
																															goto IL_0ec1_2;
																														case 112:
																															goto IL_0edc;
																														case 135:
																															goto IL_0ef3;
																														case 111:
																															goto IL_0efb;
																														case 76:
																															goto IL_0f07;
																														case 20:
																															goto IL_0f15;
																														case 70:
																															goto IL_0f20;
																														case 78:
																															goto IL_0f68;
																														case 110:
																															goto IL_0fa2;
																														case 125:
																															goto IL_0fed;
																														case 139:
																															goto IL_1029;
																														case 15:
																															goto IL_1059;
																														case 71:
																															goto IL_109b;
																														case 137:
																															goto IL_10df;
																														case 21:
																															goto IL_1133;
																														case 47:
																															goto IL_1197;
																														case 0:
																															goto IL_1274;
																														case 40:
																															goto IL_12a7;
																														case 73:
																															goto IL_12d1;
																														case 119:
																															goto IL_12ee;
																														}
																														continue;
																														end_IL_0006:
																														break;
																													}
																													break;
																												}
																												CombatWeather? combatWeather = combatCatalog.Weather(Kxggf7mcSgd);
																												if (combatWeather == null)
																												{
																													goto IL_0516;
																												}
																												bool? flag5 = combatWeather.Tooltip.Contains("暴晒", StringComparison.Ordinal);
																												goto IL_12ea;
																												IL_12d1:
																												flag5 = flag6;
																												goto IL_12ea;
																												IL_12ee:
																												if (flag6 != true || hPTgfnbeR9m <= iWxgfiBMNyF)
																												{
																													goto IL_0793;
																												}
																												goto IL_0beb;
																												IL_12ea:
																												flag6 = flag5;
																												goto IL_12ee;
																												IL_0793:
																												ejYgfrLVmuU[CS_0024_003C_003E8__locals133.i2vE2zhfKiC] = iWxgfiBMNyF + 1;
																												goto IL_09c3;
																												IL_0516:
																												flag6 = null;
																												goto IL_12d1;
																											}
																											break;
																										}
																										goto IL_0beb;
																										IL_056e:
																										FvSg1qcqe48(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, CS_0024_003C_003E8__locals133.GsXE9b94WE0, iWxgfiBMNyF + 1, "非暴晒的额外回合，目标精力回到记录值且表现为回复");
																										goto IL_09c3;
																										IL_0beb:
																										if (!flag && ejYgfrLVmuU.GetValueOrDefault(CS_0024_003C_003E8__locals133.i2vE2zhfKiC) == iWxgfiBMNyF && P_2.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals133.Du5E2fQ6bT1.YYfEQXi7VsX() && f.Index == CS_0024_003C_003E8__locals133.Du5E2fQ6bT1.KS9EQNwuMrq() && q1Hg1VvPFEj(f) && f.HpVar.HpV > 0))
																										{
																											goto IL_056e;
																										}
																										goto IL_09c3;
																									}
																									break;
																								}
																								goto IL_09c3;
																								IL_090b:
																								if (CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3754 && P_4)
																								{
																									BwtgfgYqUMG[CS_0024_003C_003E8__locals133.i2vE2zhfKiC] = iWxgfiBMNyF + 6;
																									goto IL_0353;
																								}
																								goto IL_0a0d;
																								IL_09c3:
																								if (CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3863 && P_4)
																								{
																									lo6gfyOCIMY[CS_0024_003C_003E8__locals133.i2vE2zhfKiC] = iWxgfiBMNyF + 6;
																								}
																								goto IL_04d0;
																								IL_0ba8:
																								if (Fktg1TaQ3r9.GetValueOrDefault(CS_0024_003C_003E8__locals133.i2vE2zhfKiC) <= 200)
																								{
																									goto IL_0d34;
																								}
																								return;
																								IL_04d0:
																								if (!(CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3864 && P_4))
																								{
																									goto IL_0327;
																								}
																								goto IL_0460;
																								IL_0460:
																								pWOgfusvdxv[CS_0024_003C_003E8__locals133.i2vE2zhfKiC] = iWxgfiBMNyF;
																								goto IL_0327;
																								IL_0327:
																								if (CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3865 && P_2.SkillType == 5 && P_5)
																								{
																									goto IL_0769;
																								}
																								goto IL_090b;
																								IL_0a0d:
																								if (CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3756 && P_4 && zhngfxHqBQ4.Contains(CS_0024_003C_003E8__locals133.i2vE2zhfKiC))
																								{
																									goto IL_0ba8;
																								}
																								return;
																								IL_0d34:
																								zhngfxHqBQ4.Remove(CS_0024_003C_003E8__locals133.i2vE2zhfKiC);
																								Op3g12APU1y(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, 3754u);
																								return;
																								IL_0353:
																								nnpgfcHFkJW.Remove(CS_0024_003C_003E8__locals133.i2vE2zhfKiC);
																								num3 = 22;
																								goto IL_0a0d;
																								IL_0769:
																								if (!CCNgfEbpp9X.Any(delegate(KeyValuePair<Pet, uint> p)
																								{
																									return p.Key.YYfEQXi7VsX() == CS_0024_003C_003E8__locals133.Du5E2fQ6bT1.YYfEQXi7VsX() && p.Value == CS_0024_003C_003E8__locals133.TpTE9yp7BTk.iWxgfiBMNyF + 1 && CS_0024_003C_003E8__locals133.TpTE9yp7BTk.Fktg1TaQ3r9.GetValueOrDefault(p.Key) > 0;
																								}))
																								{
																									goto IL_090b;
																								}
																								goto IL_1029;
																								IL_1029:
																								zAhg1h6eu2u(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, 4);
																								num3 = 87;
																								goto IL_090b;
																							}
																							break;
																							IL_1274:
																							valueOrDefault = M5TgfP8cr8p.GetValueOrDefault(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, (!x5Dgf3SMIcp) ? ((HealingBlockTimingKind)2) : ((HealingBlockTimingKind)0));
																							goto IL_0e15;
																							IL_0866:
																							num8 = (krhgfGR83O1.Remove(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, out value2) ? 1 : 0);
																							goto IL_129a;
																							IL_0671:
																							if (J3cg13Xyr3M(CS_0024_003C_003E8__locals133.GsXE9b94WE0))
																							{
																								goto IL_0866;
																							}
																							goto IL_1299;
																							IL_0e15:
																							if (valueOrDefault != 0)
																							{
																								krhgfGR83O1[CS_0024_003C_003E8__locals133.i2vE2zhfKiC] = valueOrDefault;
																								goto IL_0a9c;
																							}
																							goto IL_0efb;
																						}
																						break;
																						IL_0bd7:
																						if (spiritState != null)
																						{
																							goto IL_0b19;
																						}
																						goto IL_0d19;
																						IL_03fc:
																						if (Fktg1TaQ3r9.GetValueOrDefault(CS_0024_003C_003E8__locals133.i2vE2zhfKiC) * 2 <= spiritState.MaxHp)
																						{
																							aZ9gfMbAOMs.Remove((CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1));
																						}
																						goto IL_0d19;
																					}
																					break;
																				}
																				break;
																				IL_0e2e:
																				if (num7 != 3)
																				{
																					goto IL_030e;
																				}
																				goto IL_06c0;
																				IL_06c0:
																				if (aZ9gfMbAOMs.Contains((CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1)))
																				{
																					goto IL_030e;
																				}
																				goto IL_0f20;
																			}
																			break;
																			IL_1059:
																			FvSg1qcqe48(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, CS_0024_003C_003E8__locals133.GsXE9b94WE0, iWxgfiBMNyF + 1, "命中且出手前已受伤，目标1回合无法回复精力");
																			goto IL_09ba;
																		}
																		break;
																		IL_06a0:
																		if (!(num9 >= num4))
																		{
																			goto IL_0b7c;
																		}
																		goto IL_0e83;
																		IL_11f9:
																		if (((uint)num5 & (P_3 ? 1u : 0u)) != 0)
																		{
																			num6 = CDag1jZhGQv(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, P_2);
																			goto IL_062a;
																		}
																		goto IL_0b7c;
																		IL_04f7:
																		num5 = ((Uvegfby4yuq.GetValueOrDefault(CS_0024_003C_003E8__locals133.i2vE2zhfKiC) > iWxgfiBMNyF) ? 1 : 0);
																		goto IL_11f9;
																		IL_062a:
																		if (num6.HasValue)
																		{
																			goto IL_0a04;
																		}
																		goto IL_0e83;
																		IL_0a04:
																		num9 = num6;
																		goto IL_049d;
																		IL_049d:
																		num4 = 7;
																		goto IL_06a0;
																	}
																	break;
																	IL_0b2b:
																	Uvegfby4yuq[CS_0024_003C_003E8__locals133.i2vE2zhfKiC] = iWxgfiBMNyF + 5;
																	goto IL_04eb;
																}
																break;
																IL_0f68:
																FvSg1qcqe48(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.GsXE9b94WE0, iWxgfiBMNyF + 7, "心如止水回合内自身精力回复无效", HealingBlockTarget.Self);
																goto IL_0ec1;
																IL_0b60:
																cTuEQXEQsFvck3DftjvX2 = NKlg1ZcDVJ0(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, P_2);
																goto IL_0a28;
																IL_0a28:
																if (cTuEQXEQsFvck3DftjvX2 == (HealingBlockTimingKind)0)
																{
																	goto IL_02f3;
																}
																goto IL_0c58;
															}
															break;
															IL_0af0:
															if (XaOg1A8Rav1.GetValueOrDefault(CS_0024_003C_003E8__locals133.i2vE2zhfKiC) <= 0)
															{
																goto IL_0bf6;
															}
															goto IL_0c84;
															IL_0c84:
															sGog1vcvxoZ(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, CS_0024_003C_003E8__locals133.GsXE9b94WE0, iWxgfiBMNyF + 1, "自身有护盾，双方当回合精力回复无效");
															goto IL_0bf6;
														}
														break;
														IL_03b0:
														cTuEQXEQsFvck3DftjvX3 = TQog1UIrsGN(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, P_2);
														goto IL_04be;
														IL_04be:
														combatType = E81g1pNmFcO.CombatType;
														goto IL_02a3;
														IL_02a3:
														if (combatType == 3)
														{
															goto IL_036e;
														}
														goto IL_08a5;
														IL_08a5:
														if (combatType != 17 && combatType != 21)
														{
															flag2 = false;
															goto IL_0cc9;
														}
														goto IL_036e;
														IL_0cc9:
														flag7 = flag2;
														num3 = 79;
														goto IL_042d;
														IL_042d:
														if (cTuEQXEQsFvck3DftjvX3 != 0)
														{
															sGog1vcvxoZ(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, CS_0024_003C_003E8__locals133.GsXE9b94WE0, 0u, "自身精力≤半血且有零PP存活场下队友；双方禁疗（对Boss无效），至该对手换下", HealingBlockTarget.Opponent, cTuEQXEQsFvck3DftjvX3 == (HealingBlockTimingKind)1 && flag7);
														}
														goto IL_0ab7;
														IL_036e:
														flag2 = true;
														goto IL_0cc9;
													}
													break;
													IL_0e47:
													cTuEQXEQsFvck3DftjvX4 = Bsjg1B0CwpY(P_2, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, b);
													num3 = 94;
													goto IL_0c27;
													IL_0c27:
													if (cTuEQXEQsFvck3DftjvX4 != 0)
													{
														goto IL_1133;
													}
													goto IL_1197;
													IL_1197:
													array = (from x in Pf6g1sBKDil.Where<KeyValuePair<string, Effect>>(delegate(KeyValuePair<string, Effect> x)
														{
															return x.Value.Source == CS_0024_003C_003E8__locals133.i2vE2zhfKiC && x.Value.Target == CS_0024_003C_003E8__locals133.Du5E2fQ6bT1 && x.Value.NinENGRPufH() == CS_0024_003C_003E8__locals133.GsXE9b94WE0 && !x.Value.E4cENDM0H33();
														})
														select x.Key).ToArray();
													goto IL_0ef3;
													IL_087f:
													num4++;
													goto IL_0a5e;
													IL_1133:
													FvSg1qcqe48(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, CS_0024_003C_003E8__locals133.GsXE9b94WE0, iWxgfiBMNyF + (uint)((CS_0024_003C_003E8__locals133.GsXE9b94WE0 != 3600) ? 1 : 2), (CS_0024_003C_003E8__locals133.GsXE9b94WE0 == 3600) ? "本次成功施加剧毒；任一方换下失效" : "本次成功烧伤；任一方换下失效", HealingBlockTarget.Both, cTuEQXEQsFvck3DftjvX4 == (HealingBlockTimingKind)1);
													goto IL_0643;
													IL_09de:
													Pf6g1sBKDil.Remove(key);
													goto IL_087f;
													IL_0a6b:
													key = array[num4];
													goto IL_09de;
												}
												break;
												IL_0381:
												if (!E74gfH00PrT.TryGetValue(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, out value3) || value3.Item1 + 1 != iWxgfiBMNyF)
												{
													goto IL_0a4a;
												}
												goto IL_0a77;
												IL_0713:
												FvSg1qcqe48(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, CS_0024_003C_003E8__locals133.GsXE9b94WE0, iWxgfiBMNyF + 1, "先手且自身上回合使用威力技能");
												goto IL_0a4a;
												IL_0a77:
												if (J3cg13Xyr3M(value3.Item2))
												{
													goto IL_0713;
												}
												goto IL_0a4a;
											}
											break;
											IL_10df:
											attackResInfo = P_6.Blocks.Select((FightBlock fightBlock) => fightBlock.Value).OfType<AttackResInfo>().FirstOrDefault(delegate(AttackResInfo x)
											{
												if (x.OffenseId == CS_0024_003C_003E8__locals133.Du5E2fQ6bT1.YYfEQXi7VsX())
												{
													byte skillType = x.SkillType;
													if (skillType >= 1 && skillType <= 4)
													{
														return !CombatModel.t4ggvr3bS3v(x);
													}
												}
												return false;
											});
											num3 = 38;
											goto IL_0e3b;
											IL_0534:
											FvSg1qcqe48(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, CS_0024_003C_003E8__locals133.GsXE9b94WE0, iWxgfiBMNyF + 1, "先手且对手本回合主动使用威力技能");
											goto IL_0dfa;
											IL_0da1:
											FvSg1qcqe48(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, CS_0024_003C_003E8__locals133.GsXE9b94WE0, iWxgfiBMNyF + 1, "需先手且对手本回合主动使用威力技能", HealingBlockTarget.Unspecified, false);
											goto IL_0dfa;
											IL_0e3b:
											if (attackResInfo == null)
											{
												goto IL_06e8;
											}
											goto IL_0cef;
											IL_0cef:
											if (attackResInfo.SkillType != 1)
											{
												goto IL_06e8;
											}
											goto IL_0edc;
											IL_0edc:
											if (J3cg13Xyr3M(attackResInfo.SkillId))
											{
												goto IL_0534;
											}
											goto IL_06e8;
											IL_0b92:
											if (hPTgfnbeR9m <= iWxgfiBMNyF)
											{
												goto IL_05c8;
											}
											goto IL_07e2;
											IL_07e2:
											FvSg1qcqe48(CS_0024_003C_003E8__locals133.i2vE2zhfKiC, CS_0024_003C_003E8__locals133.Du5E2fQ6bT1, CS_0024_003C_003E8__locals133.GsXE9b94WE0, iWxgfiBMNyF + 1, "首段先手且场上有天气/环境");
											goto IL_05c8;
											IL_06e8:
											if (attackResInfo == null)
											{
												goto IL_0da1;
											}
											goto IL_0dfa;
										}
										break;
									}
									break;
								}
								break;
							}
							goto IL_0257;
							IL_09a6:
							if (num == 3674)
							{
								goto IL_063b;
							}
							num3 = 49;
							goto IL_0bc6;
							IL_039f:
							if (num == 3226)
							{
								goto IL_063b;
							}
							goto IL_078b;
							IL_0bc6:
							if (num == 3759)
							{
								goto IL_063b;
							}
							goto IL_078b;
							IL_0523:
							if (num <= 2413)
							{
								goto IL_0926;
							}
							goto IL_0d69;
							IL_0926:
							if (num == 2035 || num == 2413)
							{
								goto IL_063b;
							}
							goto IL_078b;
							IL_078b:
							flag4 = false;
							goto IL_0257;
							IL_0d69:
							if (num != 2431)
							{
								goto IL_0439;
							}
							goto IL_063b;
							IL_0439:
							if (num == 2537)
							{
								goto IL_063b;
							}
							goto IL_078b;
							end_IL_0937:
							break;
						}
						break;
						IL_0f15:
						num2 = ((!flag3 || flag) ? 1 : 0);
						goto IL_1094;
					}
					break;
				}
				continue;
				IL_061e:
				if (P_5 && J3cg13Xyr3M(P_2.SkillId))
				{
					goto IL_0c40;
				}
				return;
				IL_0c40:
				krhgfGR83O1.Remove(CS_0024_003C_003E8__locals133.i2vE2zhfKiC);
				return;
				end_IL_03ec:
				break;
			}
		}
	}

	private bool ehPg1toMVYW(Pet P_0, AttackResInfo P_1, bool P_2, bool P_3)
	{
		if (P_1.SkillType != 1)
		{
			return false;
		}
		uint skillId = P_1.SkillId;
		int num = 38;
		bool flag = default(bool);
		(Pet, uint) key = default((Pet, uint));
		uint num2 = default(uint);
		bool flag2 = default(bool);
		uint value = default(uint);
		SpiritState spiritState = default(SpiritState);
		byte[] value2 = default(byte[]);
		int num3 = default(int);
		int? num4 = default(int?);
		while (true)
		{
			IL_01c0:
			if (skillId > 3226)
			{
				if (skillId != 3419)
				{
					while (skillId != 3600)
					{
						while (skillId == 3860)
						{
							num = 27;
							while (true)
							{
								switch (num)
								{
								case 1018:
									break;
								case 18:
									goto end_IL_0007;
								case 29:
									goto IL_00bc;
								case 12:
								case 26:
									goto end_IL_0114;
								case 22:
									goto IL_00f8;
								case 17:
									goto IL_0114;
								default:
									goto IL_0124;
								case 23:
									goto IL_0126;
								case 7:
									goto IL_0138;
								case 2:
									goto IL_0140;
								case 21:
									goto IL_0151;
								case 30:
									goto IL_015b;
								case 8:
									goto IL_017a;
								case 15:
									goto IL_0185;
								case 25:
									goto IL_01ab;
								case 38:
									goto IL_01c0;
								case 9:
									goto IL_01ce;
								case 6:
									goto IL_01d4;
								case 19:
									goto IL_01e0;
								case 28:
									goto IL_01eb;
								case 16:
									goto IL_0201;
								case 24:
									goto IL_0212;
								case 14:
									goto IL_0214;
								case 27:
									goto end_IL_00ac;
								case 13:
									goto end_IL_01c0;
								case 1:
									goto IL_024c;
								case 5:
									goto IL_025e;
								case 0:
									goto IL_027b;
								case 10:
									goto IL_0299;
								case 4:
									goto IL_02a5;
								case 3:
								case 11:
									goto IL_02ba;
								}
								continue;
								end_IL_0007:
								break;
							}
							goto IL_00ac;
							end_IL_0114:
							break;
							IL_0114:;
						}
						goto IL_00f0;
						end_IL_00ac:
						break;
						IL_00ac:;
					}
				}
				goto IL_0226;
			}
			goto IL_0140;
			IL_0201:
			if (skillId == 3860)
			{
				goto IL_0138;
			}
			goto IL_017a;
			IL_017a:
			flag = false;
			num = 3;
			goto IL_02ba;
			IL_0140:
			if (skillId == 2431 || skillId == 2997)
			{
				goto IL_0226;
			}
			goto IL_025e;
			IL_0138:
			flag = true;
			goto IL_02ba;
			IL_025e:
			if (skillId != 3226)
			{
				goto IL_00f0;
			}
			goto IL_0226;
			IL_00f0:
			flag = false;
			goto IL_0299;
			IL_0226:
			flag = true;
			goto IL_0299;
			IL_0299:
			if (!flag)
			{
				return true;
			}
			goto IL_00bc;
			IL_00bc:
			key = (P_0, P_1.SkillId);
			goto IL_00f8;
			IL_00f8:
			if (ONwgf0vy5kh.GetValueOrDefault(key) == iWxgfiBMNyF)
			{
				return true;
			}
			if (!P_2)
			{
				break;
			}
			goto IL_01ce;
			IL_0212:
			return true;
			IL_02ba:
			num2 = (flag ? 2u : 3u);
			goto IL_0214;
			IL_01ce:
			if (!P_3)
			{
				break;
			}
			flag2 = false;
			goto IL_0151;
			IL_0214:
			if (!ONwgf0vy5kh.TryGetValue(key, out value))
			{
				goto IL_01ed;
			}
			goto IL_024c;
			IL_0151:
			spiritState = iwbg1Fqmm6d(P_0);
			if (spiritState != null && vuDg1z3pyWM.TryGetValue(P_0, out value2))
			{
				goto IL_0185;
			}
			goto IL_01ab;
			IL_024c:
			if (iWxgfiBMNyF < value + num2)
			{
				goto IL_01d4;
			}
			goto IL_01ed;
			IL_0185:
			num3 = Array.IndexOf(spiritState.SkillIds, (ushort)P_1.SkillId);
			goto IL_02a5;
			IL_02a5:
			if (num3 >= 0)
			{
				num4 = CDag1jZhGQv(P_0, P_1);
				if (num4.HasValue)
				{
					goto IL_01e0;
				}
			}
			flag2 = false;
			goto IL_01ab;
			IL_01eb:
			return false;
			IL_01e0:
			int valueOrDefault = num4.GetValueOrDefault();
			flag2 = valueOrDefault < value2[num3];
			goto IL_01ab;
			IL_01d4:
			if (!flag2)
			{
				goto IL_01eb;
			}
			goto IL_01ed;
			IL_01ab:
			if (P_1.SkillId != 3419 || !ONwgf0vy5kh.ContainsKey(key))
			{
				goto IL_0126;
			}
			goto IL_027b;
			IL_01ed:
			ONwgf0vy5kh[key] = iWxgfiBMNyF;
			goto IL_0212;
			IL_027b:
			if (!flag2)
			{
				goto IL_0124;
			}
			goto IL_0126;
			IL_0124:
			return false;
			IL_0126:
			skillId = P_1.SkillId;
			goto IL_015b;
			IL_015b:
			if (skillId == 3600)
			{
				goto IL_0138;
			}
			goto IL_0201;
			end_IL_01c0:
			break;
		}
		return false;
	}

	private void Vgdg1wWc8Bo(Pet P_0, Pet P_1, AttackResInfo P_2)
	{
		if (BloodRules.TalentOf(iwbg1Fqmm6d(P_0)) != 24)
		{
			return;
		}
		SpiritState spiritState = iwbg1Fqmm6d(P_0);
		if (spiritState != null && spiritState.TalentId == 24)
		{
			if (spiritState.TalentLevel == 0)
			{
				return;
			}
		}
		if (!J3cg13Xyr3M(P_2.SkillId))
		{
			return;
		}
		if (!XJDgfKgcugc.TryGetValue(P_0, out HealingBlockObservationState value))
		{
			value = (XJDgfKgcugc[P_0] = new HealingBlockObservationState());
		}
		if (value.l9eENqwWUOL != P_1)
		{
			value.l9eENqwWUOL = P_1;
			value.eXXENvd4nb2 = 0;
		}
		if (++value.eXXENvd4nb2 < 3)
		{
			return;
		}
		value.eXXENvd4nb2 = 0;
		int[] array = v2kgfab36OX?.Spirit(iwbg1Fqmm6d(P_1)?.Id ?? 0)?.Features ?? Array.Empty<int>();
		foreach (int num2 in array)
		{
			if (num2 > 0 && value.GGAENZ8s84F.Add(num2))
			{
				qaWgfDFM963.Add(P_0);
			}
		}
	}

	private void FtCg1C6TYHE(Pet P_0, Pet P_1, AttackResInfo P_2)
	{
		if (!XJDgfKgcugc.TryGetValue(P_0, out HealingBlockObservationState value) || value.yEyENBqAXER >= 2)
		{
			return;
		}
		int[] array = v2kgfab36OX?.Spirit(iwbg1Fqmm6d(P_1)?.Id ?? 0)?.Features.Where((int n) => n > 0).ToArray() ?? Array.Empty<int>();
		if (array.Length != 0 && array.All(value.GGAENZ8s84F.Contains) && TVPgfecKlvf.Add((P_0, 2435u)))
		{
			SpiritState spiritState = iwbg1Fqmm6d(P_0);
			bool flag = spiritState != null && spiritState.TalentId == 24 && spiritState.TalentLevel > 0 && !qaWgfDFM963.Contains(P_0) && value.yEyENBqAXER + value.jqhENjlDKoF < 2;
			if (!flag)
			{
				value.jqhENjlDKoF++;
			}
			else
			{
				value.yEyENBqAXER++;
			}
			if (P_2.OtherImexpel != 0)
			{
				FvSg1qcqe48(P_0, P_1, 2435u, iWxgfiBMNyF + 2, "主副属性均已被噬元械龙掠夺且免疫驱逐；全局前两次驱逐分支（本次刚掠夺或此前分支次数不明时仅候选）", HealingBlockTarget.Unspecified, flag);
			}
		}
	}

	private void zAhg1h6eu2u(Pet P_0, Pet P_1, int P_2)
	{
		if (lJkg1n5o1A2(P_1))
		{
			(Pet, Pet) key = (P_0, P_1);
			int valueOrDefault = F4ngfovlP5J.GetValueOrDefault(key);
			int num2 = Math.Min(P_2, 3 - valueOrDefault);
			F4ngfovlP5J[key] = valueOrDefault + num2;
			pyNgf6HiPtV[key] = Math.Min(12, pyNgf6HiPtV.GetValueOrDefault(key) + num2);
		}
	}

	private void lPwg1XYm0BY(AttackResInfo P_0, Pet P_1)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.Ordinal);
		Dictionary<string, int> dictionary3 = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			Pet oR2YROEQwk1LCsMMXPWn2 = new Pet(attackAffect.Id, attackAffect.Index);
			if (q1Hg1VvPFEj(attackAffect) && attackAffect.HpVar.HpV < 0)
			{
				string text = "damage/" + JsonSerializer.Serialize(new { P_0.OffenseId, P_0.OffenseIndex, P_0.SkillId, attackAffect.Id, attackAffect.Index, attackAffect.HpVar });
				int valueOrDefault = dictionary3.GetValueOrDefault(text);
				dictionary3[text] = valueOrDefault + 1;
				if (jOHgfYMsrcy.Add(text + "/" + valueOrDefault) && lo6gfyOCIMY.GetValueOrDefault(oR2YROEQwk1LCsMMXPWn2) > iWxgfiBMNyF)
				{
					zAhg1h6eu2u(oR2YROEQwk1LCsMMXPWn2, FEog17HWOY1(oR2YROEQwk1LCsMMXPWn2), 1);
				}
			}
			if (P_1.YYfEQXi7VsX() == Sc6g1esKQPA(oR2YROEQwk1LCsMMXPWn2.YYfEQXi7VsX()) && pWOgfusvdxv.GetValueOrDefault(oR2YROEQwk1LCsMMXPWn2) == iWxgfiBMNyF)
			{
				foreach (ImmunityInfo item in attackAffect.ImmunityVars.Where(delegate(ImmunityInfo i)
				{
					if (i.ImmunityType == 2)
					{
						ushort typeId = i.TypeId;
						if (typeId >= 1)
						{
							return typeId <= 13;
						}
						return false;
					}
					return false;
				}))
				{
					string text2 = JsonSerializer.Serialize(new
					{
						OffenseId = P_0.OffenseId,
						OffenseIndex = P_0.OffenseIndex,
						SkillId = P_0.SkillId,
						Id = attackAffect.Id,
						Index = attackAffect.Index,
						immunity = item
					});
					int valueOrDefault2 = dictionary2.GetValueOrDefault(text2);
					dictionary2[text2] = valueOrDefault2 + 1;
					if (jOHgfYMsrcy.Add(text2 + "/" + valueOrDefault2))
					{
						zAhg1h6eu2u(oR2YROEQwk1LCsMMXPWn2, P_1, 2);
					}
				}
			}
			string text3 = JsonSerializer.Serialize(new
			{
				OffenseId = P_0.OffenseId,
				OffenseIndex = P_0.OffenseIndex,
				SkillId = P_0.SkillId,
				Affect = attackAffect
			});
			int valueOrDefault3 = dictionary.GetValueOrDefault(text3);
			dictionary[text3] = valueOrDefault3 + 1;
			if (!Ylygfd8EjRf.Add(text3 + "/" + valueOrDefault3))
			{
				continue;
			}
			Pet oR2YROEQwk1LCsMMXPWn3 = new Pet(attackAffect.Id, attackAffect.Index);
			if (!S4ag14WBYcD(oR2YROEQwk1LCsMMXPWn3.YYfEQXi7VsX()))
			{
				continue;
			}
			if (attackAffect.IsPp && attackAffect.PpVar.Length >= 4 && (vuDg1z3pyWM.ContainsKey(oR2YROEQwk1LCsMMXPWn3) || attackAffect.PpVar.Any((byte n) => n > 0)))
			{
				vuDg1z3pyWM[oR2YROEQwk1LCsMMXPWn3] = (byte[])attackAffect.PpVar.Clone();
			}
			if (q1Hg1VvPFEj(attackAffect))
			{
				if (attackAffect.HpVar.HpV < 0)
				{
					j5ugfSuOwfE.Add(oR2YROEQwk1LCsMMXPWn3);
				}
				MyAg1QdKdkc(oR2YROEQwk1LCsMMXPWn3, attackAffect.HpVar.HpLeft);
			}
			if (AdVg1fE0QhI.TryGetValue(oR2YROEQwk1LCsMMXPWn3, out int[] value))
			{
				short[] array = new short[8]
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
				for (int num4 = 0; num4 < 8; num4++)
				{
					value[num4] = Math.Clamp(value[num4] + array[num4], -6, 6);
				}
			}
			if (attackAffect.HasAllHp)
			{
				for (int num5 = 0; num5 < Math.Min(6, attackAffect.AllSpiritsHp.Count); num5++)
				{
					MyAg1QdKdkc(new Pet(attackAffect.Id, (byte)(num5 + 1)), attackAffect.AllSpiritsHp[num5]);
				}
			}
		}
		(Pet, int)[] array2 = new(Pet, int)[2]
		{
			(P_1, P_0.MyProxy),
			(FEog17HWOY1(P_1), P_0.OtherProxy)
		};
		for (int num6 = 0; num6 < array2.Length; num6++)
		{
			var (oR2YROEQwk1LCsMMXPWn4, num7) = array2[num6];
			if (BwtgfgYqUMG.GetValueOrDefault(oR2YROEQwk1LCsMMXPWn4) > iWxgfiBMNyF && !nnpgfcHFkJW.Contains(oR2YROEQwk1LCsMMXPWn4) && XaOg1A8Rav1.GetValueOrDefault(oR2YROEQwk1LCsMMXPWn4) > 0 && num7 == 0)
			{
				nnpgfcHFkJW.Add(oR2YROEQwk1LCsMMXPWn4);
				zhngfxHqBQ4.Add(oR2YROEQwk1LCsMMXPWn4);
			}
			XaOg1A8Rav1[oR2YROEQwk1LCsMMXPWn4] = num7;
		}
	}

	private void lA0g1RktxiD(BuffAffect P_0)
	{
		if (Ylygfd8EjRf.Add("buff/" + JsonSerializer.Serialize(P_0)) && (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpV != 0))
		{
			Pet oR2YROEQwk1LCsMMXPWn2 = new Pet(P_0.Id, P_0.Index);
			if (P_0.HpVar.HpV < 0)
			{
				j5ugfSuOwfE.Add(oR2YROEQwk1LCsMMXPWn2);
				if (lo6gfyOCIMY.GetValueOrDefault(oR2YROEQwk1LCsMMXPWn2) > iWxgfiBMNyF)
				{
					zAhg1h6eu2u(oR2YROEQwk1LCsMMXPWn2, FEog17HWOY1(oR2YROEQwk1LCsMMXPWn2), 1);
				}
			}
			MyAg1QdKdkc(oR2YROEQwk1LCsMMXPWn2, P_0.HpVar.HpLeft);
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			lA0g1RktxiD(other);
		}
	}

	private void MyAg1QdKdkc(Pet P_0, int P_1)
	{
		Fktg1TaQ3r9[P_0] = P_1;
	}

	private void rY3g1NXCHin(Pet P_0)
	{
		CallbackScope80_0 CS_0024_003C_003E8__locals4 = new CallbackScope80_0();
		CS_0024_003C_003E8__locals4.Dl5E90UEjdC = P_0;
		dlYg1WcsCGQ(CS_0024_003C_003E8__locals4.Dl5E90UEjdC);
		string[] array = (from x in Pf6g1sBKDil.Where<KeyValuePair<string, Effect>>(delegate(KeyValuePair<string, Effect> x)
			{
				return x.Value.Target == CS_0024_003C_003E8__locals4.Dl5E90UEjdC || (x.Value.Source == CS_0024_003C_003E8__locals4.Dl5E90UEjdC && x.Value.vxaENc8tD4W() != HealingBlockTarget.Opponent);
			})
			select x.Key).ToArray();
		int num = 0;
		while (num < array.Length)
		{
			string key = array[num];
			Pf6g1sBKDil.Remove(key);
			num++;
		}
	}

	private void Op3g12APU1y(Pet P_0, uint P_1)
	{
		CallbackScope81_0 CS_0024_003C_003E8__locals4 = new CallbackScope81_0();
		CS_0024_003C_003E8__locals4.diPE9KumuT4 = P_0;
		CS_0024_003C_003E8__locals4.CacE9Ps3MuK = P_1;
		string[] array = (from x in Pf6g1sBKDil
			where x.Value.Source == CS_0024_003C_003E8__locals4.diPE9KumuT4 && x.Value.NinENGRPufH() == CS_0024_003C_003E8__locals4.CacE9Ps3MuK
			select x.Key).ToArray();
		foreach (string key in array)
		{
			Pf6g1sBKDil.Remove(key);
		}
	}

	private void MrQg19ZPyhi()
	{
		foreach (SpiritState item in E81g1pNmFcO.MySpirits.Concat(E81g1pNmFcO.RivalSpirits))
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("healing-block/", StringComparison.Ordinal)).ToArray();
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				string key = array[num2];
				item.TalentDisplayMarks.Remove(key);
			}
		}
	}

	private bool h3Tg1kpi0cf()
	{
		CallbackScope83_0 CS_0024_003C_003E8__locals9 = new CallbackScope83_0();
		CS_0024_003C_003E8__locals9.zerE9SH1ydG = this;
		CS_0024_003C_003E8__locals9.irME9M1X3O8 = Math.Max(iWxgfiBMNyF, rpFgfFEuA3Q);
		string[] array = (from x in Pf6g1sBKDil
			where x.Value.yXkENMahfNf() != 0 && x.Value.yXkENMahfNf() <= CS_0024_003C_003E8__locals9.irME9M1X3O8
			select x.Key).ToArray();
		int num2 = 0;
		while (num2 < array.Length)
		{
			string key = array[num2];
			Pf6g1sBKDil.Remove(key);
			num2++;
		}
		array = (from x in Pf6g1sBKDil.Where<KeyValuePair<string, Effect>>(delegate(KeyValuePair<string, Effect> x)
			{
				uint num6 = x.Value.NinENGRPufH();
				bool result;
				if (num6 == 3754 || num6 == 3863)
				{
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			})
			select x.Key).ToArray();
		for (num2 = 0; num2 < array.Length; num2++)
		{
			string key2 = array[num2];
			Pf6g1sBKDil.Remove(key2);
		}
		foreach (KeyValuePair<(Pet, Pet), int> item in pyNgf6HiPtV)
		{
			item.Deconstruct(out var key3, out num2);
			var (oR2YROEQwk1LCsMMXPWn2, oR2YROEQwk1LCsMMXPWn3) = key3;
			if (num2 >= 12 && lo6gfyOCIMY.GetValueOrDefault(oR2YROEQwk1LCsMMXPWn2) > CS_0024_003C_003E8__locals9.irME9M1X3O8)
			{
				if (lJkg1n5o1A2(oR2YROEQwk1LCsMMXPWn2) && tmbgf5UEDAU.GetValueOrDefault(oR2YROEQwk1LCsMMXPWn2.YYfEQXi7VsX()) == oR2YROEQwk1LCsMMXPWn2.KS9EQNwuMrq())
				{
					FvSg1qcqe48(oR2YROEQwk1LCsMMXPWn2, oR2YROEQwk1LCsMMXPWn3, 3863u, lo6gfyOCIMY[oR2YROEQwk1LCsMMXPWn2], "重溟掠影回合内，当前对手毒素已达12层；对手换下清除", HealingBlockTarget.Opponent);
				}
			}
		}
		foreach (Pet item2 in zhngfxHqBQ4)
		{
			FvSg1qcqe48(item2, item2, 3754u, 0u, "鸣音瑞禾护盾首次消失后进入演奏，五谷协奏满足条件或自身换下退出", HealingBlockTarget.Self);
		}
		string text = CS_0024_003C_003E8__locals9.HYFE9oExbJp();
		MrQg19ZPyhi();
		foreach (KeyValuePair<string, Effect> item3 in Pf6g1sBKDil)
		{
			var (key4, napSlJEQAUe5VOau7Gp11) = (KeyValuePair<string, Effect>)(item3);
			if (!lJkg1n5o1A2(napSlJEQAUe5VOau7Gp11.Target))
			{
				continue;
			}
			SpiritState spiritState = iwbg1Fqmm6d(napSlJEQAUe5VOau7Gp11.Target);
			if (spiritState != null)
			{
				string text3 = ((napSlJEQAUe5VOau7Gp11.yXkENMahfNf() != 0) ? $"剩余{napSlJEQAUe5VOau7Gp11.yXkENMahfNf() - CS_0024_003C_003E8__locals9.irME9M1X3O8}回合（含生效当回合）" : ((napSlJEQAUe5VOau7Gp11.vxaENc8tD4W() == HealingBlockTarget.Opponent) ? "至施加时的对手换下" : ((napSlJEQAUe5VOau7Gp11.vxaENc8tD4W() != HealingBlockTarget.Self) ? "至任一方换下/阵亡" : "至自身换下或满足技能退出条件")));
				string value = v2kgfab36OX?.Skill(napSlJEQAUe5VOau7Gp11.NinENGRPufH())?.Name ?? napSlJEQAUe5VOau7Gp11.NinENGRPufH().ToString();
				string value2 = ((napSlJEQAUe5VOau7Gp11.Source.YYfEQXi7VsX() == E81g1pNmFcO.MyUin) ? "我方" : "对方") + "#" + napSlJEQAUe5VOau7Gp11.Source.KS9EQNwuMrq() + " " + (v2kgfab36OX?.Spirit(iwbg1Fqmm6d(napSlJEQAUe5VOau7Gp11.Source)?.Id ?? 0)?.Name ?? "宠物");
				string text4 = (napSlJEQAUe5VOau7Gp11.E4cENDM0H33() ? "禁疗：无法回复精力" : "禁疗条件候选：触发尚未证实") + $"\n来源：{value2}·{value}\n条件：{napSlJEQAUe5VOau7Gp11.WrDENLI5PJc()}\n" + text3;
				if (napSlJEQAUe5VOau7Gp11.yXkENMahfNf() == 0)
				{
					text4 += "\n∞表示没有固定回合数，按上述换下/退出条件解除。";
				}
				if (!napSlJEQAUe5VOau7Gp11.E4cENDM0H33())
				{
					text4 += "\n触发条件尚未证实，不代表已经禁疗。";
				}
				spiritState.TalentDisplayMarks[key4] = new TalentDisplayMark("healing_block", text4, (napSlJEQAUe5VOau7Gp11.yXkENMahfNf() == 0) ? "∞" : ((!napSlJEQAUe5VOau7Gp11.E4cENDM0H33()) ? "?" : (napSlJEQAUe5VOau7Gp11.yXkENMahfNf() - CS_0024_003C_003E8__locals9.irME9M1X3O8).ToString()), napSlJEQAUe5VOau7Gp11.ORUENYSshW6(), (!napSlJEQAUe5VOau7Gp11.E4cENDM0H33()) ? ((napSlJEQAUe5VOau7Gp11.yXkENMahfNf() == 0) ? "禁疗∞（触发待确认）" : "禁疗?") : ((napSlJEQAUe5VOau7Gp11.yXkENMahfNf() != 0) ? $"禁疗{napSlJEQAUe5VOau7Gp11.yXkENMahfNf() - CS_0024_003C_003E8__locals9.irME9M1X3O8}回合" : "禁疗∞"));
			}
		}
		return text != CS_0024_003C_003E8__locals9.HYFE9oExbJp();
	}

	static HealingBlockMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
