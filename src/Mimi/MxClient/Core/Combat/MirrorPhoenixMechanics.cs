using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed class MirrorPhoenixMechanics
{
	internal  struct Pet : IEquatable<Pet>
	{
		[CompilerGenerated]
		private  uint p5hETFWYpin;

		[CompilerGenerated]
		private  byte W8vET737EGn;

		public Pet(uint P_0, byte P_1)
		{
			p5hETFWYpin = P_0;
			W8vET737EGn = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint CdGETJ6xVJC()
		{
			return p5hETFWYpin;
		}

		[SpecialName]
		[CompilerGenerated]
		public void yniETdsaLZv(uint P_0)
		{
			p5hETFWYpin = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte wNXET4G9NTm()
		{
			return W8vET737EGn;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bGnETeQJ8IO(byte P_0)
		{
			W8vET737EGn = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (VrgETOuZmMc(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool VrgETOuZmMc(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(CdGETJ6xVJC().ToString());
			P_0.Append(", Index = ");
			P_0.Append(wNXET4G9NTm().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(p5hETFWYpin) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(W8vET737EGn);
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
			if (EqualityComparer<uint>.Default.Equals(p5hETFWYpin, P_0.p5hETFWYpin))
			{
				return EqualityComparer<byte>.Default.Equals(W8vET737EGn, P_0.W8vET737EGn);
			}
			return false;
		}

		[CompilerGenerated]
		public void cMMETDNXBx1(out uint P_0, out byte P_1)
		{
			P_0 = CdGETJ6xVJC();
			P_1 = wNXET4G9NTm();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal  struct Head : IEquatable<Head>
	{
		[CompilerGenerated]
		private readonly Pet Sk2ETjtpolh;

		[CompilerGenerated]
		private readonly Pet e4fETZAy9eV;

		[CompilerGenerated]
		private  uint qnUETUBvNvt;

		public Pet Source
		{
			[CompilerGenerated]
			get
			{
				return Sk2ETjtpolh;
			}
			[CompilerGenerated]
			init
			{
				Sk2ETjtpolh = value;
			}
		}

		public Pet Target
		{
			[CompilerGenerated]
			get
			{
				return e4fETZAy9eV;
			}
			[CompilerGenerated]
			init
			{
				e4fETZAy9eV = value;
			}
		}

		public Head(Pet P_0, Pet P_1, uint P_2)
		{
			Sk2ETjtpolh = P_0;
			e4fETZAy9eV = P_1;
			qnUETUBvNvt = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint ClpETqCD3fu()
		{
			return qnUETUBvNvt;
		}

		[SpecialName]
		[CompilerGenerated]
		public void PuMETvoIhQA(uint P_0)
		{
			qnUETUBvNvt = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Head");
			stringBuilder.Append(" { ");
			if (GetETauRNWR(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool GetETauRNWR(StringBuilder P_0)
		{
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(ClpETqCD3fu().ToString());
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
			return (EqualityComparer<Pet>.Default.GetHashCode(Sk2ETjtpolh) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(e4fETZAy9eV)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(qnUETUBvNvt);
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
			if (EqualityComparer<Pet>.Default.Equals(Sk2ETjtpolh, P_0.Sk2ETjtpolh) && EqualityComparer<Pet>.Default.Equals(e4fETZAy9eV, P_0.e4fETZAy9eV))
			{
				return EqualityComparer<uint>.Default.Equals(qnUETUBvNvt, P_0.qnUETUBvNvt);
			}
			return false;
		}

		[CompilerGenerated]
		public void AIiET3p9eNF(out Pet P_0, out Pet P_1, out uint P_2)
		{
			P_0 = Source;
			P_1 = Target;
			P_2 = ClpETqCD3fu();
		}

		static Head()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class HpFact : IEquatable<HpFact>
	{

		[CompilerGenerated]
		private Type xW3ETXliS8n
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.MirrorPhoenixMechanics.HpFact).TypeHandle);
			}
		}

		public Pet Pet { get; init; }

		[CompilerGenerated]
		private  HpVar m7uETpeTfnx;

		public HpFact(Pet P_0, HpVar P_1)
		{
			this.Pet = P_0;
			m7uETpeTfnx = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public HpVar B3PETNLuuc8()
		{
			return m7uETpeTfnx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bvEET2o8RpC(HpVar P_0)
		{
			m7uETpeTfnx = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("HpFact");
			stringBuilder.Append(" { ");
			if (Y8dETtxZimJ(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool Y8dETtxZimJ(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Pet = ");
			P_0.Append(Pet.ToString());
			P_0.Append(", Hp = ");
			P_0.Append(B3PETNLuuc8());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(HpFact? P_0, HpFact? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(HpFact? P_0, HpFact? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(xW3ETXliS8n) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Pet)) * -1521134295 + EqualityComparer<HpVar>.Default.GetHashCode(m7uETpeTfnx);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as HpFact);
		}

		[CompilerGenerated]
		public bool Equals(HpFact? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && xW3ETXliS8n == P_0.xW3ETXliS8n && EqualityComparer<Pet>.Default.Equals(this.Pet, P_0.Pet))
				{
					return EqualityComparer<HpVar>.Default.Equals(m7uETpeTfnx, P_0.m7uETpeTfnx);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public HpFact vk4ETwjkrN4()
		{
			return new HpFact(this);
		}

		[CompilerGenerated]
		private HpFact(HpFact P_0)
		{
			this.Pet = P_0.Pet;
			m7uETpeTfnx = P_0.m7uETpeTfnx;
		}

		[CompilerGenerated]
		public void PZBETCr7tcb(out Pet P_0, out HpVar P_1)
		{
			P_0 = Pet;
			P_1 = B3PETNLuuc8();
		}

		static HpFact()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class PpFact : IEquatable<PpFact>
	{

		[CompilerGenerated]
		private Type iQvETzLU3kT
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.MirrorPhoenixMechanics.PpFact).TypeHandle);
			}
		}

		public Pet Pet { get; init; }

		[CompilerGenerated]
		private  byte[] wK1EAuiUXQ0;

		public PpFact(Pet P_0, byte[] P_1)
		{
			this.Pet = P_0;
			wK1EAuiUXQ0 = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte[] txfEAg73fjc()
		{
			return wK1EAuiUXQ0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tBBEAH4kjYW(byte[] P_0)
		{
			wK1EAuiUXQ0 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("PpFact");
			stringBuilder.Append(" { ");
			if (snyETTLRJAR(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool snyETTLRJAR(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Pet = ");
			P_0.Append(Pet.ToString());
			P_0.Append(", Pps = ");
			P_0.Append(txfEAg73fjc());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(PpFact? P_0, PpFact? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(PpFact? P_0, PpFact? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(iQvETzLU3kT) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Pet)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(wK1EAuiUXQ0);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as PpFact);
		}

		[CompilerGenerated]
		public bool Equals(PpFact? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && iQvETzLU3kT == P_0.iQvETzLU3kT && EqualityComparer<Pet>.Default.Equals(this.Pet, P_0.Pet))
				{
					return EqualityComparer<byte[]>.Default.Equals(wK1EAuiUXQ0, P_0.wK1EAuiUXQ0);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public PpFact xUQETA2Q4an()
		{
			return new PpFact(this);
		}

		[CompilerGenerated]
		private PpFact(PpFact P_0)
		{
			this.Pet = P_0.Pet;
			wK1EAuiUXQ0 = P_0.wK1EAuiUXQ0;
		}

		[CompilerGenerated]
		public void GBTET1MXXlT(out Pet P_0, out byte[] P_1)
		{
			P_0 = Pet;
			P_1 = txfEAg73fjc();
		}

		static PpFact()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class AllFact : IEquatable<AllFact>
	{
		[CompilerGenerated]
		private  uint qceEA8PHluy;

		[CompilerGenerated]
		private  ushort[] BUaEAOAAG30;

		[CompilerGenerated]
		private Type wdvEAMPOlRH
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.MirrorPhoenixMechanics.AllFact).TypeHandle);
			}
		}

		public AllFact(uint P_0, ushort[] P_1)
		{
			qceEA8PHluy = P_0;
			BUaEAOAAG30 = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint LfEEASJp25m()
		{
			return qceEA8PHluy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void iXyEAxjVa03(uint P_0)
		{
			qceEA8PHluy = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public ushort[] j5YEAr881cO()
		{
			return BUaEAOAAG30;
		}

		[SpecialName]
		[CompilerGenerated]
		public void sJpEA5rDa2s(ushort[] P_0)
		{
			BUaEAOAAG30 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("AllFact");
			stringBuilder.Append(" { ");
			if (PwiEAPP9QVT(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PwiEAPP9QVT(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Uin = ");
			P_0.Append(LfEEASJp25m().ToString());
			P_0.Append(", Hp = ");
			P_0.Append(j5YEAr881cO());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(AllFact? P_0, AllFact? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(AllFact? P_0, AllFact? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(wdvEAMPOlRH) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(qceEA8PHluy)) * -1521134295 + EqualityComparer<ushort[]>.Default.GetHashCode(BUaEAOAAG30);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as AllFact);
		}

		[CompilerGenerated]
		public bool Equals(AllFact? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && wdvEAMPOlRH == P_0.wdvEAMPOlRH && EqualityComparer<uint>.Default.Equals(qceEA8PHluy, P_0.qceEA8PHluy))
				{
					return EqualityComparer<ushort[]>.Default.Equals(BUaEAOAAG30, P_0.BUaEAOAAG30);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public AllFact w8SEAG6tEK5()
		{
			return new AllFact(this);
		}

		[CompilerGenerated]
		private AllFact(AllFact P_0)
		{
			qceEA8PHluy = P_0.qceEA8PHluy;
			BUaEAOAAG30 = P_0.BUaEAOAAG30;
		}

		[CompilerGenerated]
		public void nLVEA6foPn4(out uint P_0, out ushort[] P_1)
		{
			P_0 = LfEEASJp25m();
			P_1 = j5YEAr881cO();
		}

		static AllFact()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class PhoenixCounterState
	{
		public int KQQEAdZUmVh;

		public int u5WEAY1Npd0;

		public int iYZEA4qyuSn;

		public int UIjEAeYfgiO;

		public uint LOsEAiaXsfr;

		public Pet okWEAFWtcPG;

		public int u3DEA7xADgt;

		public bool hxyEAnWRsSE;

		public PhoenixCounterState n1pEAJCo3do()
		{
			return (PhoenixCounterState)MemberwiseClone();
		}

		public PhoenixCounterState()
		{
		}

		static PhoenixCounterState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal sealed class PhoenixActionObservation
	{
		public readonly Head mcYEA3h4ymt;

		public bool WyOEAV2yg8e;

		public bool w5FEAllB44f;

		public bool fvAEAIX2aJN;

		public readonly List<object> eDqEAW59PmD;

		public readonly Dictionary<string, int> cjXEAqq47M7;

		public PhoenixActionObservation(Head P_0)
		{
			mcYEA3h4ymt = P_0;
			eDqEAW59PmD = new List<object>();
			cjXEAqq47M7 = new Dictionary<string, int>(StringComparer.Ordinal);
		}

		static PhoenixActionObservation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope49_0
	{
		public Dictionary<string, int> H81EAmGjEON;

		public PhoenixActionObservation JyVEAtDP1Pk;
	}

	[CompilerGenerated]
	private sealed class CallbackScope53_0
	{
		public PpFact YyLEAC4vshL;

		public byte[] X6iEAhjWBkL;

		public int zbhEAXROnQH;

		public CallbackScope53_0()
		{
		}

		static CallbackScope53_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope54_0
	{
		public Dictionary<Pet, bool> NJ4EAQxrmiV;

		public MirrorPhoenixMechanics OSeEANZXdTD;

		public CallbackScope54_0()
		{
		}

		internal void T27EARJua4A()
		{
			foreach (var (vqWJlIET8yeMUuPXLdAD2, flag2) in NJ4EAQxrmiV)
			{
				if (flag2 && OSeEANZXdTD.bbCHbJSwfp9(vqWJlIET8yeMUuPXLdAD2))
				{
					PhoenixCounterState ytyMdOEADqcSUvhi4FLv = OSeEANZXdTD.q3hHbYCh5OB(vqWJlIET8yeMUuPXLdAD2);
					if (ytyMdOEADqcSUvhi4FLv.iYZEA4qyuSn < 3)
					{
						ytyMdOEADqcSUvhi4FLv.KQQEAdZUmVh = 0;
						ytyMdOEADqcSUvhi4FLv.UIjEAeYfgiO = Math.Min(3, ytyMdOEADqcSUvhi4FLv.UIjEAeYfgiO + 1);
					}
				}
			}
			NJ4EAQxrmiV.Clear();
		}

		static CallbackScope54_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope54_1
	{
		public Pet rItEApq7F7F;

		public int tDPEAspFiIR;

		public byte[] hlkEAT7oOV3;

		public Pet Od1EAAyDvYd;

		public CallbackScope54_0 EbnEA1MYAeM;

		public CallbackScope54_1()
		{
		}

		static CallbackScope54_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel InhHbjFWn9n;

	[CompilerGenerated]
	private ContinuationMechanics H3FHbZpocjn;

	public const uint Species = 2030u;

	public const uint Guard = 2564u;

	public const uint Mirror = 2565u;

	public const ushort Talent = 27;

	public const string SelfKey = "mirror-phoenix/self";

	public const string LinkKey = "mirror-phoenix/link";

	private readonly Dictionary<Pet, PhoenixCounterState> I36HbUhuWKE;

	private readonly Dictionary<Pet, PhoenixCounterState> ln7HbmlsP7A;

	private readonly Dictionary<Pet, int> MXqHbtyivXw;

	private readonly Dictionary<Pet, int> vLWHbwpXOnA;

	private readonly Dictionary<Pet, byte[]> yBaHbCIeC9r;

	private readonly Dictionary<Pet, byte[]> wtSHbhsw7PB;

	private readonly Dictionary<uint, byte> VeBHbXZxcKK;

	private readonly Dictionary<uint, byte> rEUHbRnLQRO;

	private readonly Dictionary<uint, int> XEcHbQluc6u;

	private readonly Dictionary<uint, int> xahHbNi8Tn2;

	private readonly Dictionary<Head, PhoenixActionObservation> vuGHb23PMwY;

	private readonly List<object> zJLHb9u2fK6;

	private readonly HashSet<string> iK4HbkAgrgq;

	private readonly HashSet<(uint, byte, byte)> KYYHbpoUL90;

	private (Pet, Pet)? ofjHbsJPfWI;

	private (Pet, Pet)? Mf4HbTXQvqx;

	private uint tv7HbAyxdvY;

	private bool OsuHb1ByfO3;

	private bool YMAHbfkxClg;

	public MirrorPhoenixMechanics(CombatModel model, ContinuationMechanics continuations)
	{
		InhHbjFWn9n = model;
		H3FHbZpocjn = continuations;
		I36HbUhuWKE = new Dictionary<Pet, PhoenixCounterState>();
		ln7HbmlsP7A = new Dictionary<Pet, PhoenixCounterState>();
		MXqHbtyivXw = new Dictionary<Pet, int>();
		vLWHbwpXOnA = new Dictionary<Pet, int>();
		yBaHbCIeC9r = new Dictionary<Pet, byte[]>();
		wtSHbhsw7PB = new Dictionary<Pet, byte[]>();
		VeBHbXZxcKK = new Dictionary<uint, byte>();
		rEUHbRnLQRO = new Dictionary<uint, byte>();
		XEcHbQluc6u = new Dictionary<uint, int>();
		xahHbNi8Tn2 = new Dictionary<uint, int>();
		vuGHb23PMwY = new Dictionary<Head, PhoenixActionObservation>();
		zJLHb9u2fK6 = new List<object>();
		iK4HbkAgrgq = new HashSet<string>(StringComparer.Ordinal);
		KYYHbpoUL90 = new HashSet<(uint, byte, byte)>();
	}

	private bool dbTHbLSeKmJ(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != InhHbjFWn9n.MyUin)
			{
				return P_0 == InhHbjFWn9n.RivalUin;
			}
			return true;
		}
		return false;
	}

	private uint W3hHb8seSfl(uint P_0)
	{
		if (P_0 != InhHbjFWn9n.MyUin)
		{
			return InhHbjFWn9n.MyUin;
		}
		return InhHbjFWn9n.RivalUin;
	}

	private SpiritState? yw3HbOCOmEo(Pet P_0)
	{
		if (dbTHbLSeKmJ(P_0.CdGETJ6xVJC()))
		{
			return BattleState.Find((P_0.CdGETJ6xVJC() == InhHbjFWn9n.MyUin) ? InhHbjFWn9n.MySpirits : InhHbjFWn9n.RivalSpirits, P_0.wNXET4G9NTm());
		}
		return null;
	}

	private IEnumerable<(Pet, SpiritState)> cH4HbDyfvtU()
	{
		return InhHbjFWn9n.MySpirits.Select((SpiritState P_0) => (new Pet(InhHbjFWn9n.MyUin, (byte)P_0.Index), P_0)).Concat(InhHbjFWn9n.RivalSpirits.Select((SpiritState P_0) => (new Pet(InhHbjFWn9n.RivalUin, (byte)P_0.Index), P_0)));
	}

	private bool bbCHbJSwfp9(Pet P_0)
	{
		SpiritState spiritState = yw3HbOCOmEo(P_0);
		if (spiritState == null)
		{
			int num = 10;
			while (true)
			{
				switch (num)
				{
				case 990:
					break;
				case 1:
					goto end_IL_0003;
				case 0:
					goto IL_0049;
				default:
					goto IL_0066;
				case 10:
					return false;
				}
				continue;
				end_IL_0003:
				break;
			}
			goto IL_003a;
		}
		goto IL_0049;
		IL_0070:
		return false;
		IL_003a:
		if (spiritState.Id == 2030)
		{
			goto IL_0066;
		}
		goto IL_0070;
		IL_0049:
		if (!BloodRules.HasAwakenedTalent(spiritState, 27))
		{
			if (P_0.CdGETJ6xVJC() == InhHbjFWn9n.RivalUin)
			{
				goto IL_003a;
			}
			goto IL_0070;
		}
		return true;
		IL_0066:
		return spiritState.TalentId == 0;
	}

	private int tqwHbdJj2af(Pet P_0)
	{
		return yw3HbOCOmEo(P_0)?.MaxHp ?? 0;
	}

	private PhoenixCounterState q3hHbYCh5OB(Pet P_0)
	{
		if (!I36HbUhuWKE.TryGetValue(P_0, out PhoenixCounterState value))
		{
			Dictionary<Pet, PhoenixCounterState> i36HbUhuWKE = I36HbUhuWKE;
			PhoenixCounterState obj = new PhoenixCounterState
			{
				u5WEAY1Npd0 = ((!YMAHbfkxClg) ? tqwHbdJj2af(P_0) : 0),
				UIjEAeYfgiO = ((!YMAHbfkxClg) ? 3 : 0)
			};
			value = obj;
			i36HbUhuWKE[P_0] = obj;
		}
		return value;
	}

	private static bool JOhHb4Bii6h(AttackAffect P_0)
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

	private static bool dFaHbevOW3s(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any(delegate(AttackAffect f)
			{
				if (JOhHb4Bii6h(f))
				{
					goto IL_004d;
				}
				if (f.HasAllHp)
				{
					int num2 = 10;
					while (true)
					{
						switch (num2)
						{
						case 990:
							break;
						case 1:
							goto end_IL_0003;
						default:
							goto IL_0034;
						case 10:
							goto IL_004d;
						case 2:
							goto IL_004f;
						}
						continue;
						end_IL_0003:
						break;
					}
					goto IL_0024;
				}
				goto IL_004f;
				IL_0024:
				if (f.ImmunityVars.Count <= 0)
				{
					goto IL_0034;
				}
				goto IL_004d;
				IL_0034:
				return f.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0);
				IL_004d:
				return true;
				IL_004f:
				if (f.BuffVars.Count <= 0)
				{
					goto IL_0024;
				}
				goto IL_004d;
			});
		}
		return true;
	}

	public void Reset()
	{
		foreach (var item2 in cH4HbDyfvtU())
		{
			SpiritState item = item2.Item2;
			item.TalentDisplayMarks.Remove("mirror-phoenix/self");
			item.TalentDisplayMarks.Remove("mirror-phoenix/link");
			item.TalentDisplayMarks.Remove("mirror-phoenix/link/pending");
		}
		I36HbUhuWKE.Clear();
		ln7HbmlsP7A.Clear();
		MXqHbtyivXw.Clear();
		vLWHbwpXOnA.Clear();
		yBaHbCIeC9r.Clear();
		wtSHbhsw7PB.Clear();
		VeBHbXZxcKK.Clear();
		rEUHbRnLQRO.Clear();
		XEcHbQluc6u.Clear();
		xahHbNi8Tn2.Clear();
		vuGHb23PMwY.Clear();
		zJLHb9u2fK6.Clear();
		iK4HbkAgrgq.Clear();
		KYYHbpoUL90.Clear();
		ofjHbsJPfWI = (Mf4HbTXQvqx = null);
		tv7HbAyxdvY = 0u;
		OsuHb1ByfO3 = (YMAHbfkxClg = false);
	}

	public void Begin()
	{
		OsuHb1ByfO3 = true;
		YMAHbfkxClg = InhHbjFWn9n.Round == 0;
		VeBHbXZxcKK[InhHbjFWn9n.MyUin] = (byte)InhHbjFWn9n.MyActiveIndex;
		VeBHbXZxcKK[InhHbjFWn9n.RivalUin] = (byte)InhHbjFWn9n.RivalActiveIndex;
		foreach (var (vqWJlIET8yeMUuPXLdAD, spiritState) in cH4HbDyfvtU())
		{
			MXqHbtyivXw[vqWJlIET8yeMUuPXLdAD] = spiritState.Hp;
			if (bbCHbJSwfp9(vqWJlIET8yeMUuPXLdAD))
			{
				q3hHbYCh5OB(vqWJlIET8yeMUuPXLdAD);
			}
		}
		vm2HbIcSWYE();
	}

	private void v14Hbiubx9q(uint P_0, byte P_1)
	{
		int num = 9;
		bool flag2 = default(bool);
		PhoenixCounterState value = default(PhoenixCounterState);
		SpiritState spiritState = default(SpiritState);
		while (true)
		{
			bool flag = !dbTHbLSeKmJ(P_0);
			while (true)
			{
				IL_00f6:
				if (!flag)
				{
					while (true)
					{
						IL_00bd:
						if (P_1 < 1)
						{
							goto IL_00d1;
						}
						while (true)
						{
							IL_00c3:
							if (P_1 > 6)
							{
								num = 7;
								while (true)
								{
									switch (num)
									{
									case 1000:
										break;
									case 0:
										goto end_IL_000b;
									case 4:
										goto IL_007d;
									case 3:
									case 19:
										return;
									default:
										goto IL_0094;
									case 11:
										goto IL_00a6;
									case 9:
										goto end_IL_00f6;
									case 6:
										goto IL_00bd;
									case 12:
										goto IL_00c3;
									case 2:
									case 7:
										goto IL_00d1;
									case 1:
										goto IL_00d5;
									case 8:
										goto IL_00f6;
									case 10:
										goto IL_00fc;
									}
									continue;
									end_IL_000b:
									break;
								}
								break;
							}
							flag2 = false;
							goto IL_00d5;
						}
						break;
						IL_00d5:
						flag = flag2;
						goto IL_007d;
						IL_00d1:
						flag2 = true;
						goto IL_00d5;
					}
					goto IL_0066;
				}
				goto IL_007d;
				IL_00a6:
				value.LOsEAiaXsfr = 0u;
				goto IL_0054;
				IL_007d:
				if (!flag)
				{
					goto IL_0066;
				}
				return;
				IL_0066:
				spiritState = yw3HbOCOmEo(new Pet(P_0, P_1));
				if (spiritState == null)
				{
					return;
				}
				goto IL_0094;
				IL_0094:
				if (spiritState.Id == 0)
				{
					return;
				}
				byte valueOrDefault = VeBHbXZxcKK.GetValueOrDefault(P_0);
				if (valueOrDefault == P_1)
				{
					return;
				}
				if (!I36HbUhuWKE.TryGetValue(new Pet(P_0, valueOrDefault), out value))
				{
					goto IL_0054;
				}
				goto IL_00a6;
				IL_0054:
				VeBHbXZxcKK[P_0] = P_1;
				goto IL_00fc;
				IL_00fc:
				XEcHbQluc6u[P_0] = XEcHbQluc6u.GetValueOrDefault(P_0) + 1;
				num = 19;
				return;
				end_IL_00f6:
				break;
			}
		}
	}

	public void OnReplace(ReplaceSpirit c)
	{
		if (!OsuHb1ByfO3)
		{
			Begin();
		}
		if (tv7HbAyxdvY == 0)
		{
			mC2HbF2HhNP(c, null);
		}
		else if (KYYHbpoUL90.Add((c.Id, c.OldIndex, c.NewIndex)))
		{
			zJLHb9u2fK6.Add(new ReplaceSpirit
			{
				Id = c.Id,
				OldIndex = c.OldIndex,
				NewIndex = c.NewIndex
			});
			RlmHbVJPMV4();
		}
		vm2HbIcSWYE();
	}

	private void mC2HbF2HhNP(ReplaceSpirit P_0, HashSet<uint>? acted)
	{
		byte valueOrDefault = VeBHbXZxcKK.GetValueOrDefault(P_0.Id);
		bool num = valueOrDefault != P_0.NewIndex && MXqHbtyivXw.GetValueOrDefault(new Pet(P_0.Id, valueOrDefault)) > 0 && MXqHbtyivXw.GetValueOrDefault(new Pet(P_0.Id, P_0.NewIndex)) > 0;
		v14Hbiubx9q(P_0.Id, P_0.NewIndex);
		if (!num || VeBHbXZxcKK.GetValueOrDefault(P_0.Id) != P_0.NewIndex)
		{
			return;
		}
		if (acted != null)
		{
			if (!acted.Add(P_0.Id))
			{
				return;
			}
		}
		RFvHb7JnRro(new Pet(P_0.Id, P_0.NewIndex), 30);
	}

	public void ObserveRound(FightResult result, Func<AttackResInfo, int, bool>? implicitCarry = null, Action<string>? trace = null)
	{
		if (result.Round < tv7HbAyxdvY || result.Round < InhHbjFWn9n.Round)
		{
			return;
		}
		if (!OsuHb1ByfO3)
		{
			Begin();
		}
		if (result.Round != tv7HbAyxdvY)
		{
			Pet key;
			PhoenixCounterState value;
			if (result.Round > tv7HbAyxdvY + 1)
			{
				YMAHbfkxClg = false;
				ofjHbsJPfWI = null;
				foreach (KeyValuePair<Pet, PhoenixCounterState> item in I36HbUhuWKE)
				{
					item.Deconstruct(out key, out value);
					Pet vqWJlIET8yeMUuPXLdAD = key;
					PhoenixCounterState ytyMdOEADqcSUvhi4FLv = value;
					ytyMdOEADqcSUvhi4FLv.KQQEAdZUmVh = 0;
					ytyMdOEADqcSUvhi4FLv.u5WEAY1Npd0 = tqwHbdJj2af(vqWJlIET8yeMUuPXLdAD);
					ytyMdOEADqcSUvhi4FLv.UIjEAeYfgiO = 3;
					ytyMdOEADqcSUvhi4FLv.LOsEAiaXsfr = 0u;
				}
			}
			tv7HbAyxdvY = result.Round;
			ln7HbmlsP7A.Clear();
			foreach (KeyValuePair<Pet, PhoenixCounterState> item2 in I36HbUhuWKE)
			{
				item2.Deconstruct(out key, out value);
				Pet key2 = key;
				PhoenixCounterState ytyMdOEADqcSUvhi4FLv2 = value;
				ln7HbmlsP7A[key2] = ytyMdOEADqcSUvhi4FLv2.n1pEAJCo3do();
			}
			vLWHbwpXOnA.Clear();
			foreach (var (key3, spiritState) in cH4HbDyfvtU())
			{
				vLWHbwpXOnA[key3] = spiritState.Hp;
			}
			wtSHbhsw7PB.Clear();
			foreach (var (key4, spiritState2) in cH4HbDyfvtU())
			{
				if (!spiritState2.PpKnown)
				{
				}
				else
				{
					wtSHbhsw7PB[key4] = (byte[])spiritState2.Pps.Clone();
				}
			}
			rEUHbRnLQRO.Clear();
			foreach (KeyValuePair<uint, byte> item3 in VeBHbXZxcKK)
			{
				rEUHbRnLQRO.Add(item3.Key, item3.Value);
			}
			xahHbNi8Tn2.Clear();
			foreach (KeyValuePair<uint, int> item4 in XEcHbQluc6u)
			{
				xahHbNi8Tn2.Add(item4.Key, item4.Value);
			}
			Mf4HbTXQvqx = ofjHbsJPfWI;
			vuGHb23PMwY.Clear();
			zJLHb9u2fK6.Clear();
			iK4HbkAgrgq.Clear();
			KYYHbpoUL90.Clear();
		}
		int num5 = 0;
		CallbackScope49_0 _003C_003Ec__DisplayClass49_1 = default(CallbackScope49_0);
		foreach (FightBlock block in result.Blocks)
		{
			if (!(block.Value is BuffAffect buffAffect))
			{
				if (!(block.Value is AttackResInfo attackResInfo))
				{
					continue;
				}
				num5++;
				if (!dbTHbLSeKmJ(attackResInfo.OffenseId))
				{
					continue;
				}
				if (attackResInfo.SkillType == 4)
				{
					CombatResultInfo combatResInfo = result.CombatResInfo;
					if (combatResInfo != null && combatResInfo.Finished != 0)
					{
						break;
					}
				}
				if (attackResInfo.SkillType == 2)
				{
					uint skillId = attackResInfo.SkillId;
					if (skillId >= 1 && skillId <= 6 && InhHbjFWn9n.pgCgvcQMYPb(attackResInfo, attackResInfo.OffenseId, VeBHbXZxcKK.GetValueOrDefault(attackResInfo.OffenseId)) == attackResInfo.SkillId && KYYHbpoUL90.Add((attackResInfo.OffenseId, attackResInfo.OffenseIndex, (byte)attackResInfo.SkillId)))
					{
						zJLHb9u2fK6.Add(new ReplaceSpirit
						{
							Id = attackResInfo.OffenseId,
							OldIndex = attackResInfo.OffenseIndex,
							NewIndex = (byte)attackResInfo.SkillId
						});
					}
				}
				byte skillType = attackResInfo.SkillType;
				if ((skillType < 1 || skillType > 5) ? true : false)
				{
					continue;
				}
				Head vSJ4O7ETndC9nqvxJjqF = new Head(new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex), new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex), attackResInfo.SkillId);
				if (!vuGHb23PMwY.TryGetValue(vSJ4O7ETndC9nqvxJjqF, out _003C_003Ec__DisplayClass49_1.JyVEAtDP1Pk))
				{
					vuGHb23PMwY[vSJ4O7ETndC9nqvxJjqF] = (_003C_003Ec__DisplayClass49_1.JyVEAtDP1Pk = new PhoenixActionObservation(vSJ4O7ETndC9nqvxJjqF));
					zJLHb9u2fK6.Add(_003C_003Ec__DisplayClass49_1.JyVEAtDP1Pk);
				}
				bool flag = !_003C_003Ec__DisplayClass49_1.JyVEAtDP1Pk.w5FEAllB44f && dFaHbevOW3s(attackResInfo) && !CombatModel.t4ggvr3bS3v(attackResInfo);
				_003C_003Ec__DisplayClass49_1.JyVEAtDP1Pk.w5FEAllB44f |= flag;
				if (flag)
				{
					zJLHb9u2fK6.Remove(_003C_003Ec__DisplayClass49_1.JyVEAtDP1Pk);
					zJLHb9u2fK6.Add(_003C_003Ec__DisplayClass49_1.JyVEAtDP1Pk);
				}
				_003C_003Ec__DisplayClass49_1.JyVEAtDP1Pk.WyOEAV2yg8e |= attackResInfo.SkillType == 1 && !H3FHbZpocjn.IsConfirmedContinuation(attackResInfo, num5) && (implicitCarry == null || !implicitCarry(attackResInfo, num5));
				_003C_003Ec__DisplayClass49_1.H81EAmGjEON = new Dictionary<string, int>(StringComparer.Ordinal);
				foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
				{
					Pet vqWJlIET8yeMUuPXLdAD2 = new Pet(attackAffect.Id, attackAffect.Index);
					_003C_003Ec__DisplayClass49_1.JyVEAtDP1Pk.fvAEAIX2aJN |= vqWJlIET8yeMUuPXLdAD2 == vSJ4O7ETndC9nqvxJjqF.Source && !attackAffect.IsPp && (attackAffect.BuffVars.Count > 0 || attackAffect.ImmunityVars.Count > 0 || attackAffect.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0));
					if (JOhHb4Bii6h(attackAffect))
					{
						JvDHbBU0pNf("hp", new HpFact(vqWJlIET8yeMUuPXLdAD2, attackAffect.HpVar), ref _003C_003Ec__DisplayClass49_1);
					}
					if (attackAffect.IsPp && attackAffect.PpVar.Length >= 4)
					{
						JvDHbBU0pNf("pp", new PpFact(vqWJlIET8yeMUuPXLdAD2, (byte[])attackAffect.PpVar.Clone()), ref _003C_003Ec__DisplayClass49_1);
					}
					if (attackAffect.HasAllHp)
					{
						JvDHbBU0pNf("all", new AllFact(attackAffect.Id, attackAffect.AllSpiritsHp.ToArray()), ref _003C_003Ec__DisplayClass49_1);
					}
				}
			}
			else if (iK4HbkAgrgq.Add(JsonSerializer.Serialize(buffAffect)))
			{
				zJLHb9u2fK6.Add(buffAffect);
			}
		}
		RlmHbVJPMV4();
		vm2HbIcSWYE();
		if (trace != null)
		{
			trace($"mirror-phoenix round={tv7HbAyxdvY} holders={I36HbUhuWKE.Count}");
		}
	}

	private void RFvHb7JnRro(Pet P_0, int P_1)
	{
		if (P_1 > 0 && bbCHbJSwfp9(P_0))
		{
			PhoenixCounterState ytyMdOEADqcSUvhi4FLv = q3hHbYCh5OB(P_0);
			int num2 = tqwHbdJj2af(P_0);
			ytyMdOEADqcSUvhi4FLv.KQQEAdZUmVh = (int)Math.Min(num2, (long)ytyMdOEADqcSUvhi4FLv.KQQEAdZUmVh + (long)P_1);
			ytyMdOEADqcSUvhi4FLv.u5WEAY1Npd0 = (int)Math.Min(num2, (long)ytyMdOEADqcSUvhi4FLv.u5WEAY1Npd0 + (long)P_1);
		}
	}

	private void CssHbnlUwo2(Pet P_0, HpVar P_1, Dictionary<Pet, bool> P_2, bool P_3)
	{
		if (!dbTHbLSeKmJ(P_0.CdGETJ6xVJC()))
		{
			return;
		}
		int valueOrDefault = MXqHbtyivXw.GetValueOrDefault(P_0, yw3HbOCOmEo(P_0)?.Hp ?? 0);
		int num2 = tqwHbdJj2af(P_0);
		if (bbCHbJSwfp9(P_0) && P_1.HpV < 0)
		{
			P_2[P_0] = P_1.HpLeft == 1 && valueOrDefault > 1;
		}
		if (P_1.HpV > 0 && bbCHbJSwfp9(P_0))
		{
			PhoenixCounterState ytyMdOEADqcSUvhi4FLv = q3hHbYCh5OB(P_0);
			if (P_2.GetValueOrDefault(P_0) && valueOrDefault == 1 && ytyMdOEADqcSUvhi4FLv.iYZEA4qyuSn < 3 && P_1.HpV >= ytyMdOEADqcSUvhi4FLv.KQQEAdZUmVh && P_1.HpV <= ytyMdOEADqcSUvhi4FLv.u5WEAY1Npd0)
			{
				if (P_1.HpLeft == Math.Min(num2, 1 + P_1.HpV))
				{
					ytyMdOEADqcSUvhi4FLv.KQQEAdZUmVh = (ytyMdOEADqcSUvhi4FLv.u5WEAY1Npd0 = 0);
					ytyMdOEADqcSUvhi4FLv.iYZEA4qyuSn = Math.Min(3, ytyMdOEADqcSUvhi4FLv.iYZEA4qyuSn + 1);
					ytyMdOEADqcSUvhi4FLv.UIjEAeYfgiO = Math.Min(3, ytyMdOEADqcSUvhi4FLv.UIjEAeYfgiO + 1);
					goto IL_0065;
				}
			}
			if (P_1.HpLeft == Math.Min(num2, valueOrDefault + P_1.HpV))
			{
				RFvHb7JnRro(P_0, Math.Max(0, P_1.HpV - Math.Max(0, P_1.HpLeft - valueOrDefault)));
				if (P_3)
				{
					if (valueOrDefault * 5 < num2)
					{
						RFvHb7JnRro(P_0, P_1.HpV);
					}
				}
			}
			else
			{
				ytyMdOEADqcSUvhi4FLv.KQQEAdZUmVh = 0;
				ytyMdOEADqcSUvhi4FLv.u5WEAY1Npd0 = num2;
			}
			goto IL_0065;
		}
		goto IL_0072;
		IL_0065:
		P_2.Remove(P_0);
		goto IL_0072;
		IL_0072:
		MXqHbtyivXw[P_0] = P_1.HpLeft;
	}

	private void m2DHbaIgg64(BuffAffect P_0, Dictionary<Pet, bool> P_1)
	{
		if (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpV != 0)
		{
			CssHbnlUwo2(new Pet(P_0.Id, P_0.Index), P_0.HpVar, P_1, false);
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			m2DHbaIgg64(other, P_1);
		}
	}

	private void HykHb39Bc7B(PpFact P_0, Dictionary<Pet, bool> P_1)
	{
		CallbackScope53_0 CS_0024_003C_003E8__locals8 = new CallbackScope53_0();
		CS_0024_003C_003E8__locals8.YyLEAC4vshL = P_0;
		Pet vqWJlIET8yeMUuPXLdAD = CS_0024_003C_003E8__locals8.YyLEAC4vshL.Pet;
		if (P_1.GetValueOrDefault(vqWJlIET8yeMUuPXLdAD) && bbCHbJSwfp9(vqWJlIET8yeMUuPXLdAD) && yBaHbCIeC9r.TryGetValue(vqWJlIET8yeMUuPXLdAD, out CS_0024_003C_003E8__locals8.X6iEAhjWBkL))
		{
			PhoenixCounterState ytyMdOEADqcSUvhi4FLv = q3hHbYCh5OB(vqWJlIET8yeMUuPXLdAD);
			CS_0024_003C_003E8__locals8.zbhEAXROnQH = ((ytyMdOEADqcSUvhi4FLv.iYZEA4qyuSn != 0) ? 1 : 2);
			if (ytyMdOEADqcSUvhi4FLv.KQQEAdZUmVh == 0 && ytyMdOEADqcSUvhi4FLv.u5WEAY1Npd0 == 0 && ytyMdOEADqcSUvhi4FLv.iYZEA4qyuSn == ytyMdOEADqcSUvhi4FLv.UIjEAeYfgiO && ytyMdOEADqcSUvhi4FLv.iYZEA4qyuSn < 2 && Enumerable.Range(0, 4).All((int i) => CS_0024_003C_003E8__locals8.YyLEAC4vshL.txfEAg73fjc()[i] - CS_0024_003C_003E8__locals8.X6iEAhjWBkL[i] == CS_0024_003C_003E8__locals8.zbhEAXROnQH))
			{
				ytyMdOEADqcSUvhi4FLv.iYZEA4qyuSn++;
				ytyMdOEADqcSUvhi4FLv.UIjEAeYfgiO++;
				P_1.Remove(vqWJlIET8yeMUuPXLdAD);
			}
		}
		yBaHbCIeC9r[vqWJlIET8yeMUuPXLdAD] = CS_0024_003C_003E8__locals8.YyLEAC4vshL.txfEAg73fjc();
	}

	private void RlmHbVJPMV4()
	{
		int num = 1;
		List<object>.Enumerator enumerator6 = default(List<object>.Enumerator);
		HashSet<uint> hashSet = default(HashSet<uint>);
		Dictionary<Pet, PhoenixCounterState>.ValueCollection.Enumerator enumerator7 = default(Dictionary<Pet, PhoenixCounterState>.ValueCollection.Enumerator);
		List<object>.Enumerator enumerator8 = default(List<object>.Enumerator);
		bool flag2 = default(bool);
		bool flag3 = default(bool);
		Pet[] array = default(Pet[]);
		PhoenixCounterState ytyMdOEADqcSUvhi4FLv4 = default(PhoenixCounterState);
		Dictionary<Pet, int>.Enumerator enumerator2 = default(Dictionary<Pet, int>.Enumerator);
		Dictionary<uint, int>.Enumerator enumerator5 = default(Dictionary<uint, int>.Enumerator);
		while (true)
		{
			CallbackScope54_0 _003C_003Ec__DisplayClass54_2 = new CallbackScope54_0();
			while (true)
			{
				_003C_003Ec__DisplayClass54_2.OSeEANZXdTD = this;
				while (true)
				{
					IL_0951:
					I36HbUhuWKE.Clear();
					while (true)
					{
						IL_0972:
						Dictionary<Pet, PhoenixCounterState>.Enumerator enumerator = ln7HbmlsP7A.GetEnumerator();
						int num2 = 4;
						while (true)
						{
							IL_000a:
							num = num2;
							while (true)
							{
								switch (num)
								{
								case 1002:
									break;
								case 14:
									try
									{
										while (enumerator6.MoveNext())
										{
											while (true)
											{
												IL_0230:
												object current5 = enumerator6.Current;
												while (true)
												{
													IL_014a:
													CallbackScope54_1 CS_0024_003C_003E8__locals39 = new CallbackScope54_1();
													while (true)
													{
														IL_0185:
														CS_0024_003C_003E8__locals39.EbnEA1MYAeM = _003C_003Ec__DisplayClass54_2;
														ReplaceSpirit replaceSpirit = current5 as ReplaceSpirit;
														while (true)
														{
															IL_06e1:
															if (replaceSpirit != null)
															{
																CS_0024_003C_003E8__locals39.EbnEA1MYAeM.T27EARJua4A();
																mC2HbF2HhNP(replaceSpirit, hashSet);
																break;
															}
															while (true)
															{
																IL_0452:
																BuffAffect buffAffect = current5 as BuffAffect;
																while (true)
																{
																	IL_0446:
																	if (buffAffect == null)
																	{
																		while (true)
																		{
																			IL_0260:
																			PhoenixActionObservation qQnqhEEAaDELNcv2vkfp2 = current5 as PhoenixActionObservation;
																			int num4 = 14;
																			while (qQnqhEEAaDELNcv2vkfp2 != null)
																			{
																				while (true)
																				{
																					IL_0401:
																					CS_0024_003C_003E8__locals39.rItEApq7F7F = qQnqhEEAaDELNcv2vkfp2.mcYEA3h4ymt.Source;
																					while (true)
																					{
																						IL_038e:
																						CS_0024_003C_003E8__locals39.Od1EAAyDvYd = qQnqhEEAaDELNcv2vkfp2.mcYEA3h4ymt.Target;
																						if (VeBHbXZxcKK.GetValueOrDefault(CS_0024_003C_003E8__locals39.rItEApq7F7F.CdGETJ6xVJC()) == CS_0024_003C_003E8__locals39.rItEApq7F7F.wNXET4G9NTm())
																						{
																							num4 = 9;
																							goto IL_01f7;
																						}
																						bool flag = false;
																						goto IL_0732;
																						IL_0732:
																						while (true)
																						{
																							IL_0732_2:
																							SpiritState spiritState = yw3HbOCOmEo(CS_0024_003C_003E8__locals39.rItEApq7F7F);
																							CS_0024_003C_003E8__locals39.tDPEAspFiIR = ((spiritState != null) ? Array.IndexOf(spiritState.SkillIds, (ushort)2564) : (-1));
																							while (true)
																							{
																								IL_032d:
																								if (qQnqhEEAaDELNcv2vkfp2.mcYEA3h4ymt.ClpETqCD3fu() == 2564)
																								{
																									while (!qQnqhEEAaDELNcv2vkfp2.fvAEAIX2aJN && !qQnqhEEAaDELNcv2vkfp2.eDqEAW59PmD.OfType<HpFact>().Any(delegate(HpFact h)
																									{
																										return h.Pet == CS_0024_003C_003E8__locals39.rItEApq7F7F && h.B3PETNLuuc8().HpV > 0;
																									}))
																									{
																										if (CS_0024_003C_003E8__locals39.tDPEAspFiIR < 0)
																										{
																											goto IL_0314;
																										}
																										while (!yBaHbCIeC9r.TryGetValue(CS_0024_003C_003E8__locals39.rItEApq7F7F, out CS_0024_003C_003E8__locals39.hlkEAT7oOV3))
																										{
																											num4 = 13;
																											while (true)
																											{
																												switch (num4)
																												{
																												case 1034:
																													break;
																												case 7:
																													goto end_IL_006d;
																												case 38:
																													goto IL_0153;
																												case 18:
																													goto IL_0178;
																												case 24:
																													goto IL_0185;
																												case 15:
																													goto IL_01bb;
																												case 26:
																													goto IL_01d6;
																												case 9:
																													goto IL_01f7;
																												case 11:
																												case 12:
																												case 25:
																													goto end_IL_03f8;
																												case 39:
																													goto IL_0230;
																												case 35:
																													goto IL_023e;
																												case 6:
																													goto IL_024a;
																												case 3:
																													goto IL_0256;
																												default:
																													goto IL_0260;
																												case 21:
																													goto IL_02b1;
																												case 32:
																													goto IL_02c2;
																												case 36:
																													goto IL_02ec;
																												case 8:
																													goto IL_02ff;
																												case 13:
																													goto IL_0314;
																												case 45:
																													goto IL_031a;
																												case 20:
																													goto IL_032d;
																												case 54:
																													goto IL_0348;
																												case 31:
																													goto IL_0354;
																												case 23:
																													goto IL_037b;
																												case 43:
																													goto IL_038e;
																												case 29:
																													goto IL_03c3;
																												case 14:
																													goto IL_03f8;
																												case 2:
																													goto IL_0401;
																												case 37:
																													goto IL_0419;
																												case 0:
																													goto IL_042d;
																												case 28:
																													goto IL_0446;
																												case 41:
																													goto IL_0452;
																												case 40:
																													goto IL_045d;
																												case 1:
																													goto IL_0499;
																												case 4:
																												case 22:
																													goto IL_04ca;
																												case 27:
																													goto end_IL_0153;
																												case 16:
																													goto IL_0532;
																												case 30:
																													goto IL_0543;
																												case 34:
																													goto IL_0554;
																												case 46:
																													goto IL_0586;
																												case 10:
																													goto IL_06e1;
																												case 17:
																													goto IL_0732_2;
																												case 44:
																													goto IL_077b;
																												case 19:
																													goto IL_07a0;
																												case 33:
																													goto end_IL_0211;
																												}
																												continue;
																												end_IL_006d:
																												break;
																											}
																											goto end_IL_032d;
																											end_IL_0153:
																											break;
																											IL_0153:;
																										}
																										goto IL_050f;
																										IL_0543:;
																									}
																								}
																								int num5 = 1;
																								goto IL_0766;
																								IL_0499:
																								try
																								{
																									while (enumerator7.MoveNext())
																									{
																										enumerator7.Current.hxyEAnWRsSE = false;
																									}
																								}
																								finally
																								{
																									((IDisposable)enumerator7/*cast due to constrained. prefix*/).Dispose();
																								}
																								goto IL_03b4;
																								IL_050f:
																								num5 = (qQnqhEEAaDELNcv2vkfp2.eDqEAW59PmD.OfType<PpFact>().Any((PpFact f) => f.Pet == CS_0024_003C_003E8__locals39.rItEApq7F7F && f.txfEAg73fjc()[CS_0024_003C_003E8__locals39.tDPEAspFiIR] < CS_0024_003C_003E8__locals39.hlkEAT7oOV3[CS_0024_003C_003E8__locals39.tDPEAspFiIR]) ? 1 : 0);
																								goto IL_0766;
																								IL_0314:
																								num5 = 0;
																								goto IL_0766;
																								IL_0586:
																								try
																								{
																									while (enumerator8.MoveNext())
																									{
																										object current6 = enumerator8.Current;
																										if (current6 is HpFact bJArX4ETmHCNk62mQa5b2)
																										{
																											CssHbnlUwo2(bJArX4ETmHCNk62mQa5b2.Pet, bJArX4ETmHCNk62mQa5b2.B3PETNLuuc8(), CS_0024_003C_003E8__locals39.EbnEA1MYAeM.NJ4EAQxrmiV, flag2 && qQnqhEEAaDELNcv2vkfp2.mcYEA3h4ymt.ClpETqCD3fu() == 2564 && bJArX4ETmHCNk62mQa5b2.Pet == CS_0024_003C_003E8__locals39.rItEApq7F7F);
																										}
																										if (current6 is PpFact rNBHMrETsqfkhU4bKvPy)
																										{
																											HykHb39Bc7B(rNBHMrETsqfkhU4bKvPy, CS_0024_003C_003E8__locals39.EbnEA1MYAeM.NJ4EAQxrmiV);
																										}
																										if (!(current6 is AllFact fwRegVEAKbsfoFdQruvL2))
																										{
																											continue;
																										}
																										int num6 = 0;
																										while (num6 < Math.Min(6, fwRegVEAKbsfoFdQruvL2.j5YEAr881cO().Length))
																										{
																											Pet vqWJlIET8yeMUuPXLdAD2 = new Pet(fwRegVEAKbsfoFdQruvL2.LfEEASJp25m(), (byte)(num6 + 1));
																											int num7 = fwRegVEAKbsfoFdQruvL2.j5YEAr881cO()[num6];
																											if (MXqHbtyivXw.GetValueOrDefault(vqWJlIET8yeMUuPXLdAD2) != num7 && bbCHbJSwfp9(vqWJlIET8yeMUuPXLdAD2))
																											{
																												PhoenixCounterState ytyMdOEADqcSUvhi4FLv3 = q3hHbYCh5OB(vqWJlIET8yeMUuPXLdAD2);
																												ytyMdOEADqcSUvhi4FLv3.KQQEAdZUmVh = 0;
																												ytyMdOEADqcSUvhi4FLv3.u5WEAY1Npd0 = tqwHbdJj2af(vqWJlIET8yeMUuPXLdAD2);
																											}
																											MXqHbtyivXw[vqWJlIET8yeMUuPXLdAD2] = num7;
																											num6++;
																										}
																									}
																								}
																								finally
																								{
																									((IDisposable)enumerator8/*cast due to constrained. prefix*/).Dispose();
																								}
																								goto end_IL_03f8;
																								IL_0766:
																								flag3 = (byte)num5 != 0;
																								if (qQnqhEEAaDELNcv2vkfp2.WyOEAV2yg8e)
																								{
																									num4 = 54;
																									goto IL_0348;
																								}
																								int num9 = 0;
																								goto IL_076e;
																								IL_03b4:
																								if (array.Length == 1)
																								{
																									goto IL_01d6;
																								}
																								goto IL_024a;
																								IL_0348:
																								num9 = (qQnqhEEAaDELNcv2vkfp2.w5FEAllB44f ? 1 : 0);
																								goto IL_076e;
																								IL_01d6:
																								ofjHbsJPfWI = (CS_0024_003C_003E8__locals39.Od1EAAyDvYd, array[0]);
																								goto IL_0178;
																								IL_076e:
																								int num10;
																								if (((uint)num9 & (flag ? 1u : 0u) & (flag3 ? 1u : 0u)) != 0)
																								{
																									num10 = (hashSet.Add(CS_0024_003C_003E8__locals39.rItEApq7F7F.CdGETJ6xVJC()) ? 1 : 0);
																									goto IL_077c;
																								}
																								goto IL_077b;
																								IL_077b:
																								num10 = 0;
																								goto IL_077c;
																								IL_0178:
																								ytyMdOEADqcSUvhi4FLv4.hxyEAnWRsSE = false;
																								goto IL_02ff;
																								IL_077c:
																								flag2 = (byte)num10 != 0;
																								goto IL_023e;
																								IL_023e:
																								if (!flag2)
																								{
																									goto IL_048d;
																								}
																								goto IL_0532;
																								IL_0532:
																								CS_0024_003C_003E8__locals39.EbnEA1MYAeM.T27EARJua4A();
																								goto IL_048d;
																								IL_048d:
																								if (!flag2)
																								{
																									goto IL_037b;
																								}
																								goto IL_0554;
																								IL_0554:
																								if (!bbCHbJSwfp9(CS_0024_003C_003E8__locals39.rItEApq7F7F))
																								{
																									goto IL_042d;
																								}
																								goto IL_04ca;
																								IL_042d:
																								SpiritState? spiritState2 = yw3HbOCOmEo(CS_0024_003C_003E8__locals39.rItEApq7F7F);
																								if (spiritState2 == null || spiritState2.Id != 2030)
																								{
																									goto IL_01bb;
																								}
																								num4 = 22;
																								goto IL_04ca;
																								IL_024a:
																								if (array.Length > 1)
																								{
																									goto IL_02b1;
																								}
																								goto IL_02ff;
																								IL_02b1:
																								ofjHbsJPfWI = null;
																								ytyMdOEADqcSUvhi4FLv4.hxyEAnWRsSE = true;
																								goto IL_02ff;
																								IL_01bb:
																								if (qQnqhEEAaDELNcv2vkfp2.mcYEA3h4ymt.ClpETqCD3fu() != 2565)
																								{
																									goto IL_045d;
																								}
																								goto IL_04ca;
																								IL_045d:
																								if (!I36HbUhuWKE.ContainsKey(CS_0024_003C_003E8__locals39.rItEApq7F7F))
																								{
																									goto IL_037b;
																								}
																								goto IL_04ca;
																								IL_04ca:
																								ytyMdOEADqcSUvhi4FLv4 = q3hHbYCh5OB(CS_0024_003C_003E8__locals39.rItEApq7F7F);
																								goto IL_0419;
																								IL_0419:
																								RFvHb7JnRro(CS_0024_003C_003E8__locals39.rItEApq7F7F, 30);
																								if (qQnqhEEAaDELNcv2vkfp2.mcYEA3h4ymt.ClpETqCD3fu() == 2565)
																								{
																									goto IL_02ec;
																								}
																								goto IL_02ff;
																								IL_02ec:
																								if (ytyMdOEADqcSUvhi4FLv4.LOsEAiaXsfr == 2565 && ytyMdOEADqcSUvhi4FLv4.okWEAFWtcPG == CS_0024_003C_003E8__locals39.Od1EAAyDvYd && ytyMdOEADqcSUvhi4FLv4.u3DEA7xADgt == XEcHbQluc6u.GetValueOrDefault(CS_0024_003C_003E8__locals39.Od1EAAyDvYd.CdGETJ6xVJC()))
																								{
																									goto IL_02c2;
																								}
																								goto IL_02ff;
																								IL_02ff:
																								ytyMdOEADqcSUvhi4FLv4.LOsEAiaXsfr = qQnqhEEAaDELNcv2vkfp2.mcYEA3h4ymt.ClpETqCD3fu();
																								goto IL_031a;
																								IL_031a:
																								ytyMdOEADqcSUvhi4FLv4.okWEAFWtcPG = CS_0024_003C_003E8__locals39.Od1EAAyDvYd;
																								goto IL_03c3;
																								IL_02c2:
																								if (VeBHbXZxcKK.GetValueOrDefault(CS_0024_003C_003E8__locals39.Od1EAAyDvYd.CdGETJ6xVJC()) != CS_0024_003C_003E8__locals39.Od1EAAyDvYd.wNXET4G9NTm())
																								{
																									goto IL_02ff;
																								}
																								goto IL_07a0;
																								IL_07a0:
																								array = (from x in cH4HbDyfvtU().Where<(Pet, SpiritState)>(delegate((Pet Pet, SpiritState Spirit) x)
																									{
																										return x.Pet.CdGETJ6xVJC() == CS_0024_003C_003E8__locals39.rItEApq7F7F.CdGETJ6xVJC() && x.Spirit.Id != 0 && x.Spirit.Id == CS_0024_003C_003E8__locals39.EbnEA1MYAeM.OSeEANZXdTD.yw3HbOCOmEo(CS_0024_003C_003E8__locals39.Od1EAAyDvYd)?.Id && CS_0024_003C_003E8__locals39.EbnEA1MYAeM.OSeEANZXdTD.MXqHbtyivXw.GetValueOrDefault(x.Pet) > 0;
																									})
																									select x.Item1).ToArray();
																								num4 = 3;
																								goto IL_0256;
																								IL_037b:
																								enumerator8 = qQnqhEEAaDELNcv2vkfp2.eDqEAW59PmD.GetEnumerator();
																								goto IL_0586;
																								IL_03c3:
																								ytyMdOEADqcSUvhi4FLv4.u3DEA7xADgt = XEcHbQluc6u.GetValueOrDefault(CS_0024_003C_003E8__locals39.Od1EAAyDvYd.CdGETJ6xVJC());
																								goto IL_037b;
																								IL_0256:
																								if (array.Length == 0)
																								{
																									goto IL_03b4;
																								}
																								enumerator7 = I36HbUhuWKE.Values.GetEnumerator();
																								goto IL_0499;
																								end_IL_032d:
																								break;
																							}
																							break;
																						}
																						break;
																						IL_01f7:
																						flag = MXqHbtyivXw.GetValueOrDefault(CS_0024_003C_003E8__locals39.rItEApq7F7F) > 0;
																						goto IL_0732;
																					}
																					break;
																				}
																				goto IL_014a;
																				end_IL_03f8:
																				break;
																				IL_03f8:;
																			}
																			break;
																		}
																		break;
																	}
																	goto IL_0354;
																	IL_0354:
																	m2DHbaIgg64(buffAffect, CS_0024_003C_003E8__locals39.EbnEA1MYAeM.NJ4EAQxrmiV);
																	break;
																}
																break;
															}
															break;
														}
														break;
													}
													break;
												}
												break;
											}
											continue;
											end_IL_0211:
											break;
										}
									}
									finally
									{
										((IDisposable)enumerator6/*cast due to constrained. prefix*/).Dispose();
									}
									_003C_003Ec__DisplayClass54_2.T27EARJua4A();
									return;
								case 0:
									goto end_IL_000c;
								case 21:
									foreach (KeyValuePair<uint, byte> item in rEUHbRnLQRO)
									{
										VeBHbXZxcKK.Add(item.Key, item.Value);
									}
									goto default;
								case 1:
									goto end_IL_0845;
								case 8:
									_003C_003Ec__DisplayClass54_2.NJ4EAQxrmiV = new Dictionary<Pet, bool>();
									enumerator6 = zJLHb9u2fK6.GetEnumerator();
									num2 = 14;
									goto IL_000a;
								case 6:
									hashSet = new HashSet<uint>();
									goto case 8;
								case 12:
									VeBHbXZxcKK.Clear();
									num = 21;
									goto case 21;
								case 13:
									try
									{
										while (enumerator2.MoveNext())
										{
											KeyValuePair<Pet, int> current = enumerator2.Current;
											MXqHbtyivXw.Add(current.Key, current.Value);
										}
									}
									finally
									{
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									}
									goto case 3;
								case 2:
									goto IL_0951;
								case 7:
									goto IL_0972;
								default:
									XEcHbQluc6u.Clear();
									enumerator5 = xahHbNi8Tn2.GetEnumerator();
									goto case 5;
								case 3:
									yBaHbCIeC9r.Clear();
									foreach (KeyValuePair<Pet, byte[]> item2 in wtSHbhsw7PB)
									{
										yBaHbCIeC9r.Add(item2.Key, item2.Value);
									}
									goto case 12;
								case 11:
									enumerator2 = vLWHbwpXOnA.GetEnumerator();
									goto case 13;
								case 4:
									try
									{
										while (enumerator.MoveNext())
										{
											var (key, ytyMdOEADqcSUvhi4FLv2) = (KeyValuePair<Pet, PhoenixCounterState>)(enumerator.Current);
											I36HbUhuWKE[key] = ytyMdOEADqcSUvhi4FLv2.n1pEAJCo3do();
										}
									}
									finally
									{
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									}
									goto case 10;
								case 5:
									try
									{
										while (enumerator5.MoveNext())
										{
											KeyValuePair<uint, int> current4 = enumerator5.Current;
											XEcHbQluc6u.Add(current4.Key, current4.Value);
										}
									}
									finally
									{
										((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
									}
									ofjHbsJPfWI = Mf4HbTXQvqx;
									goto case 6;
								case 10:
									MXqHbtyivXw.Clear();
									num = 11;
									goto case 11;
								}
								continue;
								end_IL_000c:
								break;
							}
							break;
						}
						break;
					}
					break;
				}
				continue;
				end_IL_0845:
				break;
			}
		}
	}

	private static string KuLHbl1LWe2(int P_0, int P_1)
	{
		if (P_0 != P_1)
		{
			return P_0 + "–" + P_1;
		}
		return P_0.ToString();
	}

	private void vm2HbIcSWYE()
	{
		foreach (var (vqWJlIET8yeMUuPXLdAD, spiritState) in cH4HbDyfvtU())
		{
			spiritState.TalentDisplayMarks.Remove("mirror-phoenix/link");
			spiritState.TalentDisplayMarks.Remove("mirror-phoenix/link/pending");
			if (I36HbUhuWKE.TryGetValue(vqWJlIET8yeMUuPXLdAD, out PhoenixCounterState value) && value.hxyEAnWRsSE)
			{
				spiritState.TalentDisplayMarks["mirror-phoenix/link/pending"] = new TalentDisplayMark("phoenix_link", "昏镜已触发新链接；本方同种存活宠物不唯一，具体对象未确认，旧链接已撤下。", null, HoverOnly: true, "镜链?")
				{
					Origin = MarkOrigin.Self
				};
			}
			if (!bbCHbJSwfp9(vqWJlIET8yeMUuPXLdAD))
			{
				spiritState.TalentDisplayMarks.Remove("mirror-phoenix/self");
				continue;
			}
			PhoenixCounterState ytyMdOEADqcSUvhi4FLv = q3hHbYCh5OB(vqWJlIET8yeMUuPXLdAD);
			string text = KuLHbl1LWe2(ytyMdOEADqcSUvhi4FLv.KQQEAdZUmVh, ytyMdOEADqcSUvhi4FLv.u5WEAY1Npd0);
			string value2 = KuLHbl1LWe2(ytyMdOEADqcSUvhi4FLv.iYZEA4qyuSn, ytyMdOEADqcSUvhi4FLv.UIjEAeYfgiO);
			string text2 = (BloodRules.HasAwakenedTalent(spiritState, 27) ? "" : "对手血脉未公开，以下按镜影涅槃推算。\n");
			spiritState.TalentDisplayMarks["mirror-phoenix/self"] = new TalentDisplayMark("mirror_phoenix", text2 + $"镜影：{text}/{tqwHbdJj2af(vqWJlIET8yeMUuPXLdAD)}；已复活{value2}/3次。\n" + "实际主动出招或非死亡换入＋30；死亡补位不计。普通回血溢出转镜影；鸾凤回血前低于20%精力时另获本次回复额度。\n血脉复起清空镜影，其回血不再转镜影。每次复起双防能力值降低10%；第1/2次全技能回复2/1PP。\n镜影与复起抗性下降换下保留；鸾凤防控外全PP为0且次数未尽时，受伤触发致命复起。" + (ytyMdOEADqcSUvhi4FLv.hxyEAnWRsSE ? "\n本次同种队友不唯一，链接对象未确认。" : ""), text, HoverOnly: true, $"镜影{text}/{tqwHbdJj2af(vqWJlIET8yeMUuPXLdAD)}·复活{value2}/3");
		}
		int num3 = default(int);
		(Pet, Pet)[] array = default((Pet, Pet)[]);
		Pet vqWJlIET8yeMUuPXLdAD2 = default(Pet);
		Pet vqWJlIET8yeMUuPXLdAD3 = default(Pet);
		SpiritState spiritState2 = default(SpiritState);
		while (true)
		{
			(Pet, Pet)? tuple2 = ofjHbsJPfWI;
			while (true)
			{
				if (!tuple2.HasValue)
				{
					return;
				}
				while (true)
				{
					IL_0076:
					(Pet, Pet) valueOrDefault = tuple2.GetValueOrDefault();
					int num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 996:
							break;
						case 16:
							if (num3 >= array.Length)
							{
								return;
							}
							goto case 6;
						case 1:
							goto end_IL_0004;
						case 5:
							goto end_IL_0050;
						case 7:
							goto IL_0076;
						case 2:
							array = new(Pet, Pet)[2]
							{
								(valueOrDefault.Item1, valueOrDefault.Item2),
								(valueOrDefault.Item2, valueOrDefault.Item1)
							};
							num3 = 0;
							num2 = 16;
							goto case 16;
						case 6:
							(vqWJlIET8yeMUuPXLdAD2, vqWJlIET8yeMUuPXLdAD3) = array[num3];
							goto case 3;
						case 3:
							spiritState2 = yw3HbOCOmEo(vqWJlIET8yeMUuPXLdAD2);
							goto case 4;
						default:
							return;
						case 4:
							if (spiritState2 != null)
							{
								spiritState2.TalentDisplayMarks["mirror-phoenix/link"] = new TalentDisplayMark("phoenix_link", $"昏镜链接：{((vqWJlIET8yeMUuPXLdAD3.CdGETJ6xVJC() == InhHbjFWn9n.MyUin) ? "我方" : "对方")}#{vqWJlIET8yeMUuPXLdAD3.wNXET4G9NTm()}。\n双方精力回复效果降低20%；任一方原受伤害的20%转移给另一方。\n全场仅一对；重新链接替换旧关系。", null, HoverOnly: false, "镜链")
								{
									Origin = ((vqWJlIET8yeMUuPXLdAD2 == valueOrDefault.Item1) ? MarkOrigin.Enemy : ((spiritState2.Id == 2030) ? MarkOrigin.Self : MarkOrigin.Ally))
								};
							}
							num3++;
							goto case 16;
						}
						continue;
						end_IL_0004:
						break;
					}
					break;
				}
				continue;
				end_IL_0050:
				break;
			}
		}
	}

	internal (int, int, int, int)? vTJHbWO2KPb(uint P_0, byte P_1)
	{
		if (I36HbUhuWKE.TryGetValue(new Pet(P_0, P_1), out PhoenixCounterState value))
		{
			return (value.KQQEAdZUmVh, value.u5WEAY1Npd0, value.iYZEA4qyuSn, value.UIjEAeYfgiO);
		}
		return null;
	}

	[CompilerGenerated]
	private (Pet, SpiritState) SrrHbqd6WpT(SpiritState P_0)
	{
		return (new Pet(InhHbjFWn9n.MyUin, (byte)P_0.Index), P_0);
	}

	[CompilerGenerated]
	private (Pet, SpiritState) TNjHbv9cyaq(SpiritState P_0)
	{
		return (new Pet(InhHbjFWn9n.RivalUin, (byte)P_0.Index), P_0);
	}

	[CompilerGenerated]
	internal static void JvDHbBU0pNf(string P_0, object P_1, ref CallbackScope49_0 P_2)
	{
		string key = P_0 + JsonSerializer.Serialize(P_1, P_1.GetType());
		int num2 = P_2.H81EAmGjEON.GetValueOrDefault(key) + 1;
		P_2.H81EAmGjEON[key] = num2;
		if (num2 > P_2.JyVEAtDP1Pk.cjXEAqq47M7.GetValueOrDefault(key))
		{
			P_2.JyVEAtDP1Pk.cjXEAqq47M7[key] = num2;
			P_2.JyVEAtDP1Pk.eDqEAW59PmD.Add(P_1);
		}
	}

	static MirrorPhoenixMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
