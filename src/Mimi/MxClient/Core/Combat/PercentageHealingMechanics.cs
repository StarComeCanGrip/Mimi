using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class PercentageHealingMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint d6kuPmgJlVd = P_0;

		[CompilerGenerated]
		private byte MnUuPtwelTf = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint BK3uPqcYotg()
		{
			return d6kuPmgJlVd;
		}

		[SpecialName]
		[CompilerGenerated]
		public void m3quPvQan3P(uint P_0)
		{
			d6kuPmgJlVd = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte mcruPjHDcqj()
		{
			return MnUuPtwelTf;
		}

		[SpecialName]
		[CompilerGenerated]
		public void dqDuPZJXdS8(byte P_0)
		{
			MnUuPtwelTf = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (YwGuPI1iWt4(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool YwGuPI1iWt4(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(BK3uPqcYotg().ToString());
			P_0.Append(", Index = ");
			P_0.Append(mcruPjHDcqj().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(d6kuPmgJlVd) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(MnUuPtwelTf);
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
			if (EqualityComparer<uint>.Default.Equals(d6kuPmgJlVd, P_0.d6kuPmgJlVd))
			{
				return EqualityComparer<byte>.Default.Equals(MnUuPtwelTf, P_0.MnUuPtwelTf);
			}
			return false;
		}

		[CompilerGenerated]
		public void cIVuPW6HxFW(out uint P_0, out byte P_1)
		{
			P_0 = BK3uPqcYotg();
			P_1 = mcruPjHDcqj();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Head : IEquatable<Head>
	{
		[CompilerGenerated]
		private readonly Pet fILuPTDd02K;

		[CompilerGenerated]
		private uint oX2uPAdJAeo;

		[CompilerGenerated]
		private readonly byte NlVuP1jOvgh;

		[CompilerGenerated]
		private readonly Pet HstuPfkwlCd;

		public Pet Source
		{
			[CompilerGenerated]
			get
			{
				return fILuPTDd02K;
			}
			[CompilerGenerated]
			init
			{
				fILuPTDd02K = value;
			}
		}

		public byte Type
		{
			[CompilerGenerated]
			get
			{
				return NlVuP1jOvgh;
			}
			[CompilerGenerated]
			init
			{
				NlVuP1jOvgh = value;
			}
		}

		public Pet Target
		{
			[CompilerGenerated]
			get
			{
				return HstuPfkwlCd;
			}
			[CompilerGenerated]
			init
			{
				HstuPfkwlCd = value;
			}
		}

		public Head(Pet P_0, uint P_1, byte P_2, Pet P_3)
		{
			fILuPTDd02K = P_0;
			oX2uPAdJAeo = P_1;
			NlVuP1jOvgh = P_2;
			HstuPfkwlCd = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint cUNuPQdUK3H()
		{
			return oX2uPAdJAeo;
		}

		[SpecialName]
		[CompilerGenerated]
		public void hICuPN1VOVE(uint P_0)
		{
			oX2uPAdJAeo = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Head");
			stringBuilder.Append(" { ");
			if (em0uPCwSZEF(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool em0uPCwSZEF(StringBuilder P_0)
		{
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(cUNuPQdUK3H().ToString());
			P_0.Append(", Type = ");
			P_0.Append(Type.ToString());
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
			return ((EqualityComparer<Pet>.Default.GetHashCode(fILuPTDd02K) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(oX2uPAdJAeo)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(NlVuP1jOvgh)) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(HstuPfkwlCd);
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
			if (EqualityComparer<Pet>.Default.Equals(fILuPTDd02K, P_0.fILuPTDd02K) && EqualityComparer<uint>.Default.Equals(oX2uPAdJAeo, P_0.oX2uPAdJAeo) && EqualityComparer<byte>.Default.Equals(NlVuP1jOvgh, P_0.NlVuP1jOvgh))
			{
				return EqualityComparer<Pet>.Default.Equals(HstuPfkwlCd, P_0.HstuPfkwlCd);
			}
			return false;
		}

		[CompilerGenerated]
		public void fr6uPh8E9hh(out Pet P_0, out uint P_1, out byte P_2, out Pet P_3)
		{
			P_0 = Source;
			P_1 = cUNuPQdUK3H();
			P_2 = Type;
			P_3 = Target;
		}

		static Head()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Window : IEquatable<Window>
	{

		[CompilerGenerated]
		private Type VjOuG0TrDs5
		{
			[CompilerGenerated]
			get
			{
				return typeof(Window);
			}
		}

		public Pet Source { get; init; }

		public Pet Target { get; init; }

		[CompilerGenerated]
		private uint Oy7uGexBNeX;

		[CompilerGenerated]
		private uint bGHuGiA7IKG;

		[CompilerGenerated]
		private uint D1wuGFkn3qs;

		[CompilerGenerated]
		private bool FB7uG7BSUaH;

		[CompilerGenerated]
		private string? BgMuGnqdcRf;

		public Window(Pet P_0, Pet P_1, uint P_2, uint P_3, uint P_4, bool P_5, string? P_6)
		{
			this.Source = P_0;
			this.Target = P_1;
			Oy7uGexBNeX = P_2;
			bGHuGiA7IKG = P_3;
			D1wuGFkn3qs = P_4;
			FB7uG7BSUaH = P_5;
			BgMuGnqdcRf = P_6;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint IU8uGGYlh8G()
		{
			return Oy7uGexBNeX;
		}

		[SpecialName]
		[CompilerGenerated]
		public void NK5uG6lore9(uint P_0)
		{
			Oy7uGexBNeX = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint nQnuGMsnriI()
		{
			return bGHuGiA7IKG;
		}

		[SpecialName]
		[CompilerGenerated]
		public void OnFuGSPl1uu(uint P_0)
		{
			bGHuGiA7IKG = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint dUnuGcY2cd8()
		{
			return D1wuGFkn3qs;
		}

		[SpecialName]
		[CompilerGenerated]
		public void EOhuGrnKyXb(uint P_0)
		{
			D1wuGFkn3qs = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool ymjuGLTRGfl()
		{
			return FB7uG7BSUaH;
		}

		[SpecialName]
		[CompilerGenerated]
		public void xmtuG8dIOXg(bool P_0)
		{
			FB7uG7BSUaH = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string? CybuGDL6n9X()
		{
			return BgMuGnqdcRf;
		}

		[SpecialName]
		[CompilerGenerated]
		public void OA5uGJaFX49(string? P_0)
		{
			BgMuGnqdcRf = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Window");
			stringBuilder.Append(" { ");
			if (WZ1uGbO95N4(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool WZ1uGbO95N4(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(IU8uGGYlh8G().ToString());
			P_0.Append(", Start = ");
			P_0.Append(nQnuGMsnriI().ToString());
			P_0.Append(", End = ");
			P_0.Append(dUnuGcY2cd8().ToString());
			P_0.Append(", Certain = ");
			P_0.Append(ymjuGLTRGfl().ToString());
			P_0.Append(", Note = ");
			P_0.Append((object?)CybuGDL6n9X());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Window? P_0, Window? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Window? P_0, Window? P_1)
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
			return ((((((EqualityComparer<Type>.Default.GetHashCode(VjOuG0TrDs5) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Source)) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Oy7uGexBNeX)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(bGHuGiA7IKG)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(D1wuGFkn3qs)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(FB7uG7BSUaH)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(BgMuGnqdcRf);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Window);
		}

		[CompilerGenerated]
		public bool Equals(Window? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && VjOuG0TrDs5 == P_0.VjOuG0TrDs5 && EqualityComparer<Pet>.Default.Equals(this.Source, P_0.Source) && EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target) && EqualityComparer<uint>.Default.Equals(Oy7uGexBNeX, P_0.Oy7uGexBNeX) && EqualityComparer<uint>.Default.Equals(bGHuGiA7IKG, P_0.bGHuGiA7IKG) && EqualityComparer<uint>.Default.Equals(D1wuGFkn3qs, P_0.D1wuGFkn3qs) && EqualityComparer<bool>.Default.Equals(FB7uG7BSUaH, P_0.FB7uG7BSUaH))
				{
					return EqualityComparer<string>.Default.Equals(BgMuGnqdcRf, P_0.BgMuGnqdcRf);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Window p9fuGyl5Vef()
		{
			return new Window(this);
		}

		[CompilerGenerated]
		private Window(Window original)
		{
			this.Source = original.Source;
			this.Target = original.Target;
			Oy7uGexBNeX = original.Oy7uGexBNeX;
			bGHuGiA7IKG = original.bGHuGiA7IKG;
			D1wuGFkn3qs = original.D1wuGFkn3qs;
			FB7uG7BSUaH = original.FB7uG7BSUaH;
			BgMuGnqdcRf = original.BgMuGnqdcRf;
		}

		[CompilerGenerated]
		public void ljPuGgD6qUJ(out Pet P_0, out Pet P_1, out uint P_2, out uint P_3, out uint P_4, out bool P_5, out string? P_6)
		{
			P_0 = Source;
			P_1 = Target;
			P_2 = IU8uGGYlh8G();
			P_3 = nQnuGMsnriI();
			P_4 = dUnuGcY2cd8();
			P_5 = ymjuGLTRGfl();
			P_6 = CybuGDL6n9X();
		}

		static Window()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Trap : IEquatable<Trap>
	{

		[CompilerGenerated]
		private Type o4xuGWMR37O
		{
			[CompilerGenerated]
			get
			{
				return typeof(Trap);
			}
		}

		public Pet Source { get; init; }

		public Pet Target { get; init; }

		public uint Cast { get; init; }

		[CompilerGenerated]
		private bool oV3uGRUhgxb;

		public Trap(Pet P_0, Pet P_1, uint P_2, bool P_3)
		{
			this.Source = P_0;
			this.Target = P_1;
			this.Cast = P_2;
			oV3uGRUhgxb = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool WfUuGmHHkcj()
		{
			return oV3uGRUhgxb;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ab0uGt2U5gI(bool P_0)
		{
			oV3uGRUhgxb = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Trap");
			stringBuilder.Append(" { ");
			if (lPouG3M4TMH(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool lPouG3M4TMH(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", Cast = ");
			P_0.Append(Cast.ToString());
			P_0.Append(", Undisturbed = ");
			P_0.Append(WfUuGmHHkcj().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Trap? P_0, Trap? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Trap? P_0, Trap? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(o4xuGWMR37O) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Source)) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.Cast)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(oV3uGRUhgxb);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Trap);
		}

		[CompilerGenerated]
		public bool Equals(Trap? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && o4xuGWMR37O == P_0.o4xuGWMR37O && EqualityComparer<Pet>.Default.Equals(this.Source, P_0.Source) && EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target) && EqualityComparer<uint>.Default.Equals(this.Cast, P_0.Cast))
				{
					return EqualityComparer<bool>.Default.Equals(oV3uGRUhgxb, P_0.oV3uGRUhgxb);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Trap EFZuGV9tOqd()
		{
			return new Trap(this);
		}

		[CompilerGenerated]
		private Trap(Trap P_0)
		{
			this.Source = P_0.Source;
			this.Target = P_0.Target;
			this.Cast = P_0.Cast;
			oV3uGRUhgxb = P_0.oV3uGRUhgxb;
		}

		[CompilerGenerated]
		public void ddSuGlW835f(out Pet P_0, out Pet P_1, out uint P_2, out bool P_3)
		{
			P_0 = Source;
			P_1 = Target;
			P_2 = Cast;
			P_3 = WfUuGmHHkcj();
		}

		static Trap()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope32_0
	{
		public Pet PMnu6YdBJtZ;

		public Pet nOVu64wf5pd;

		public uint Fc1u6eNCdap;

		public PercentageHealingMechanics pcOu6iUCwHh;

		internal bool MMyu6D9f39l(Window w)
		{
			if (w.Source == PMnu6YdBJtZ && w.Target == nOVu64wf5pd && w.IU8uGGYlh8G() == Fc1u6eNCdap)
			{
				return w.nQnuGMsnriI() != pcOu6iUCwHh.C33HEUw0Fuo;
			}
			return false;
		}

		static CallbackScope32_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope33_0
	{
		public AttackResInfo T7bu6aObUHY;

		public Pet Pi0u63WKToU;

		public int kMIu6VrWGsx;

		public byte[] M1uu6lTYPFI;

		static CallbackScope33_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope34_0
	{
		public Pet Yrqu6q1exyu;

		public Pet Jrcu6vn0re1;

		public PercentageHealingMechanics wh9u6BiKZRB;

		static CallbackScope34_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope37_0
	{
		public PercentageHealingMechanics NHQu6mb9r3C;

		public uint LU3u6t4Eswr;

		internal string r7Wu6Z5wnE4()
		{
			return string.Join('|', NHQu6mb9r3C.tkxHEOUbmi0().SelectMany((SpiritState s) => s.TalentDisplayMarks.Where((KeyValuePair<string, TalentDisplayMark> p) => p.Key.StartsWith("healing-rate/source/", StringComparison.Ordinal))).Select(delegate(KeyValuePair<string, TalentDisplayMark> p)
			{
				KeyValuePair<string, TalentDisplayMark> keyValuePair = p;
				string key = keyValuePair.Key;
				keyValuePair = p;
				return key + keyValuePair.Value.ToString();
			}));
		}

		static CallbackScope37_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel x70HE3tyjOI;

	public const string Prefix = "healing-rate/source/";

	private readonly Dictionary<(Pet, Pet, uint, uint), Window> p8dHEVJVFSL;

	private readonly Dictionary<(Pet, Pet, uint), Trap> MF4HEl5muho;

	private readonly Dictionary<uint, byte> S9nHEIJLq4X;

	private readonly Dictionary<Pet, int> oJ0HEWk0xdT;

	private readonly Dictionary<Pet, byte[]> FegHEqn9Gte;

	private readonly Dictionary<Pet, uint> rquHEvvCIbc;

	private readonly Dictionary<(uint, byte, uint), uint> bWDHEBRlegm;

	private readonly HashSet<Head> F9PHEj6Ouch;

	private readonly Dictionary<uint, (Head, int)> CLLHEZ0N4QY;

	private uint C33HEUw0Fuo;

	private uint oQnHEmykDjr;

	private int YAHHEtggrfq;

	private bool sLuHEwVCDhV;

	public PercentageHealingMechanics(CombatModel model)
	{
		x70HE3tyjOI = model;
		p8dHEVJVFSL = new Dictionary<(Pet, Pet, uint, uint), Window>();
		MF4HEl5muho = new Dictionary<(Pet, Pet, uint), Trap>();
		S9nHEIJLq4X = new Dictionary<uint, byte>();
		oJ0HEWk0xdT = new Dictionary<Pet, int>();
		FegHEqn9Gte = new Dictionary<Pet, byte[]>();
		rquHEvvCIbc = new Dictionary<Pet, uint>();
		bWDHEBRlegm = new Dictionary<(uint, byte, uint), uint>();
		F9PHEj6Ouch = new HashSet<Head>();
		CLLHEZ0N4QY = new Dictionary<uint, (Head, int)>();
	}

	private bool CjuHELBXtAE(uint P_0)
	{
		if (P_0 == 0)
		{
			return false;
		}
		if (P_0 != x70HE3tyjOI.MyUin)
		{
			return P_0 == x70HE3tyjOI.RivalUin;
		}
		return true;
	}

	private SpiritState? HciHE801U2I(Pet P_0)
	{
		if (CjuHELBXtAE(P_0.BK3uPqcYotg()))
		{
			return BattleState.Find((P_0.BK3uPqcYotg() == x70HE3tyjOI.MyUin) ? x70HE3tyjOI.MySpirits : x70HE3tyjOI.RivalSpirits, P_0.mcruPjHDcqj());
		}
		return null;
	}

	private IEnumerable<SpiritState> tkxHEOUbmi0()
	{
		return x70HE3tyjOI.MySpirits.Concat(x70HE3tyjOI.RivalSpirits);
	}

	private bool NkAHED8WvT1(Pet P_0)
	{
		if (CjuHELBXtAE(P_0.BK3uPqcYotg()) && S9nHEIJLq4X.GetValueOrDefault(P_0.BK3uPqcYotg()) == P_0.mcruPjHDcqj())
		{
			return oJ0HEWk0xdT.GetValueOrDefault(P_0) > 0;
		}
		return false;
	}

	private static bool WldHEJ42Srr(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any((AttackAffect f) => f.HpVar.HitTimes > 0 || (!f.IsPp && f.HpVar.HpV != 0) || f.HasAllHp || f.BuffVars.Count > 0 || f.ImmunityVars.Count > 0 || f.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0));
		}
		return true;
	}

	public void Reset()
	{
		JFOHE7FkrXy();
		p8dHEVJVFSL.Clear();
		MF4HEl5muho.Clear();
		S9nHEIJLq4X.Clear();
		oJ0HEWk0xdT.Clear();
		FegHEqn9Gte.Clear();
		rquHEvvCIbc.Clear();
		bWDHEBRlegm.Clear();
		F9PHEj6Ouch.Clear();
		CLLHEZ0N4QY.Clear();
		C33HEUw0Fuo = (oQnHEmykDjr = 0u);
		YAHHEtggrfq = 0;
		sLuHEwVCDhV = false;
	}

	public void Begin()
	{
		S9nHEIJLq4X[x70HE3tyjOI.MyUin] = (byte)x70HE3tyjOI.MyActiveIndex;
		S9nHEIJLq4X[x70HE3tyjOI.RivalUin] = (byte)x70HE3tyjOI.RivalActiveIndex;
		sLuHEwVCDhV = x70HE3tyjOI.Round == 0 && x70HE3tyjOI.StartedAt != default(DateTime);
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(x70HE3tyjOI.MyUin, x70HE3tyjOI.MySpirits),
			(x70HE3tyjOI.RivalUin, x70HE3tyjOI.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				Pet key = new Pet(p_, (byte)item.Index);
				oJ0HEWk0xdT[key] = item.Hp;
				if (item.PpKnown)
				{
					FegHEqn9Gte[key] = (byte[])item.Pps.Clone();
				}
			}
		}
	}

	private void Qi0HEdjrPUg(uint P_0, byte P_1)
	{
		SpiritState spiritState = HciHE801U2I(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = S9nHEIJLq4X.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		Pet pet = new Pet(P_0, valueOrDefault);
		S9nHEIJLq4X[P_0] = P_1;
		rquHEvvCIbc[pet] = Math.Max(C33HEUw0Fuo, x70HE3tyjOI.Round) + 1;
		(Pet, Pet, uint, uint)[] array = p8dHEVJVFSL.Keys.ToArray();
		foreach ((Pet, Pet, uint, uint) key in array)
		{
			Window window = p8dHEVJVFSL[key];
			if (!(window.Source != pet) || !(window.Target != pet))
			{
				if (!KknHE4o3JEd(window.IU8uGGYlh8G()) && window.IU8uGGYlh8G() != 3070)
				{
					Dictionary<(Pet, Pet, uint, uint), Window> dictionary = p8dHEVJVFSL;
					Window window2 = window.p9fuGyl5Vef();
					window2.xmtuG8dIOXg(P_0: false);
					window2.OA5uGJaFX49("离场后的存续未确认");
					dictionary[key] = window2;
				}
				else
				{
					p8dHEVJVFSL.Remove(key);
				}
			}
		}
		(Pet, Pet, uint)[] array2 = MF4HEl5muho.Keys.ToArray();
		(Pet, Pet, uint)[] array3 = array2;
		foreach ((Pet, Pet, uint) key2 in array3)
		{
			if (MF4HEl5muho[key2].Source == pet || MF4HEl5muho[key2].Target == pet)
			{
				Dictionary<(Pet, Pet, uint), Trap> mF4HEl5muho = MF4HEl5muho;
				Trap trap = MF4HEl5muho[key2].EFZuGV9tOqd();
				trap.ab0uGt2U5gI(P_0: false);
				mF4HEl5muho[key2] = trap;
			}
		}
	}

	private bool JVSHEYpxsOr(uint P_0, byte P_1, uint P_2)
	{
		byte valueOrDefault = S9nHEIJLq4X.GetValueOrDefault(P_0);
		bool flag = ((P_2 < 1 || P_2 > 6) ? true : false);
		if (flag || !CjuHELBXtAE(P_0))
		{
			return false;
		}
		if (valueOrDefault != P_1 && valueOrDefault != P_2 && bWDHEBRlegm.TryGetValue((P_0, P_1, P_2), out var value))
		{
			value = 0u;
			if (C33HEUw0Fuo <= value)
			{
				return false;
			}
		}
		bWDHEBRlegm[(P_0, P_1, P_2)] = Math.Max(C33HEUw0Fuo, x70HE3tyjOI.Round) + 1;
		return true;
	}

	private static bool KknHE4o3JEd(uint P_0)
	{
		if (P_0 != 3466 && P_0 != 3535)
		{
			return false;
		}
		return true;
	}

	public void OnReplace(ReplaceSpirit c)
	{
		if (S9nHEIJLq4X.Count == 0)
		{
			Begin();
		}
		if ((S9nHEIJLq4X.GetValueOrDefault(c.Id) == c.OldIndex || S9nHEIJLq4X.GetValueOrDefault(c.Id) == c.NewIndex) && JVSHEYpxsOr(c.Id, c.OldIndex, c.NewIndex))
		{
			Qi0HEdjrPUg(c.Id, c.NewIndex);
			KUmHEnNOHPR();
		}
	}

	public bool BeginDecision(uint round)
	{
		oQnHEmykDjr = Math.Max(oQnHEmykDjr, round);
		return KUmHEnNOHPR();
	}

	private void qIBHEeQxjO6(Pet P_0, Pet P_1, uint P_2, uint P_3, bool P_4, string? P_5 = null)
	{
		CallbackScope32_0 CS_0024_003C_003E8__locals16 = new CallbackScope32_0();
		CS_0024_003C_003E8__locals16.PMnu6YdBJtZ = P_0;
		CS_0024_003C_003E8__locals16.nOVu64wf5pd = P_1;
		CS_0024_003C_003E8__locals16.Fc1u6eNCdap = P_2;
		CS_0024_003C_003E8__locals16.pcOu6iUCwHh = this;
		if (!NkAHED8WvT1(CS_0024_003C_003E8__locals16.PMnu6YdBJtZ) || !NkAHED8WvT1(CS_0024_003C_003E8__locals16.nOVu64wf5pd))
		{
			return;
		}
		(Pet, Pet, uint, uint) key = (CS_0024_003C_003E8__locals16.PMnu6YdBJtZ, CS_0024_003C_003E8__locals16.nOVu64wf5pd, CS_0024_003C_003E8__locals16.Fc1u6eNCdap, C33HEUw0Fuo);
		if (p8dHEVJVFSL.TryGetValue(key, out var value) && value.ymjuGLTRGfl())
		{
			return;
		}
		if (!P_4 || CS_0024_003C_003E8__locals16.Fc1u6eNCdap != 2152)
		{
			if (p8dHEVJVFSL.Values.Any((Window w) => w.dUnuGcY2cd8() > CS_0024_003C_003E8__locals16.pcOu6iUCwHh.C33HEUw0Fuo && CS_0024_003C_003E8__locals16.MMyu6D9f39l(w)))
			{
				P_4 = false;
				P_5 = "再次施放的刷新规则未确认";
			}
		}
		else
		{
			(Pet, Pet, uint, uint)[] array = p8dHEVJVFSL.Where(delegate(KeyValuePair<(Pet, Pet, uint, uint), Window> p)
			{
				CallbackScope32_0 callbackScope32_ = CS_0024_003C_003E8__locals16;
				KeyValuePair<(Pet, Pet, uint, uint), Window> keyValuePair = p;
				return callbackScope32_.MMyu6D9f39l(keyValuePair.Value);
			}).Select(delegate(KeyValuePair<(Pet, Pet, uint, uint), Window> p)
			{
				KeyValuePair<(Pet, Pet, uint, uint), Window> keyValuePair = p;
				return keyValuePair.Key;
			}).ToArray();
			foreach ((Pet, Pet, uint, uint) key2 in array)
			{
				p8dHEVJVFSL.Remove(key2);
			}
		}
		p8dHEVJVFSL[key] = new Window(CS_0024_003C_003E8__locals16.PMnu6YdBJtZ, CS_0024_003C_003E8__locals16.nOVu64wf5pd, CS_0024_003C_003E8__locals16.Fc1u6eNCdap, C33HEUw0Fuo, C33HEUw0Fuo + P_3, P_4, P_5);
	}

	private bool nl8HEi9h3Jb(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope33_0 CS_0024_003C_003E8__locals17 = new CallbackScope33_0();
		CS_0024_003C_003E8__locals17.T7bu6aObUHY = P_1;
		CS_0024_003C_003E8__locals17.Pi0u63WKToU = P_0;
		SpiritState spiritState = HciHE801U2I(CS_0024_003C_003E8__locals17.Pi0u63WKToU);
		if (spiritState == null || !FegHEqn9Gte.TryGetValue(CS_0024_003C_003E8__locals17.Pi0u63WKToU, out CS_0024_003C_003E8__locals17.M1uu6lTYPFI))
		{
			return false;
		}
		CS_0024_003C_003E8__locals17.kMIu6VrWGsx = Array.FindIndex(spiritState.SkillIds, (ushort id) => id == CS_0024_003C_003E8__locals17.T7bu6aObUHY.SkillId);
		if (CS_0024_003C_003E8__locals17.kMIu6VrWGsx >= 0 && CS_0024_003C_003E8__locals17.kMIu6VrWGsx < CS_0024_003C_003E8__locals17.M1uu6lTYPFI.Length)
		{
			return CS_0024_003C_003E8__locals17.T7bu6aObUHY.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals17.Pi0u63WKToU.BK3uPqcYotg() && f.Index == CS_0024_003C_003E8__locals17.Pi0u63WKToU.mcruPjHDcqj() && f.IsPp && f.PpVar.Length > CS_0024_003C_003E8__locals17.kMIu6VrWGsx && f.PpVar[CS_0024_003C_003E8__locals17.kMIu6VrWGsx] < CS_0024_003C_003E8__locals17.M1uu6lTYPFI[CS_0024_003C_003E8__locals17.kMIu6VrWGsx]);
		}
		return false;
	}

	public void ObserveRound(FightResult frame, Func<AttackResInfo, int, bool>? isContinuation = null)
	{
		if (frame.Round < C33HEUw0Fuo || frame.Round < x70HE3tyjOI.Round)
		{
			return;
		}
		if (S9nHEIJLq4X.Count == 0)
		{
			Begin();
		}
		(Pet, Pet, uint, uint)[] array;
		(Pet, Pet, uint)[] array3;
		if (frame.Round != C33HEUw0Fuo)
		{
			if (frame.Round != C33HEUw0Fuo + 1)
			{
				sLuHEwVCDhV = false;
				array = p8dHEVJVFSL.Keys.ToArray();
				(Pet, Pet, uint, uint)[] array2 = array;
				foreach ((Pet, Pet, uint, uint) key in array2)
				{
					Dictionary<(Pet, Pet, uint, uint), Window> dictionary = p8dHEVJVFSL;
					Window window = p8dHEVJVFSL[key].p9fuGyl5Vef();
					window.xmtuG8dIOXg(P_0: false);
					window.OA5uGJaFX49("中间回合记录不完整");
					dictionary[key] = window;
				}
				array3 = MF4HEl5muho.Keys.ToArray();
				for (int j = 0; j < array3.Length; j++)
				{
					(Pet, Pet, uint) key2 = array3[j];
					Dictionary<(Pet, Pet, uint), Trap> mF4HEl5muho = MF4HEl5muho;
					Trap trap = MF4HEl5muho[key2].EFZuGV9tOqd();
					trap.ab0uGt2U5gI(P_0: false);
					mF4HEl5muho[key2] = trap;
				}
			}
			C33HEUw0Fuo = frame.Round;
			F9PHEj6Ouch.Clear();
			CLLHEZ0N4QY.Clear();
			YAHHEtggrfq = 0;
		}
		int arg = 0;
		uint value = 0u;
		(Head, int) value2 = default((Head, int));
		foreach (FightBlock block in frame.Blocks)
		{
			CallbackScope34_0 CS_0024_003C_003E8__locals64 = new CallbackScope34_0();
			CS_0024_003C_003E8__locals64.wh9u6BiKZRB = this;
			if (!(block.Value is BuffAffect p_))
			{
				if (!(block.Value is AttackResInfo attackResInfo))
				{
					continue;
				}
				arg++;
				if (!CjuHELBXtAE(attackResInfo.OffenseId))
				{
					continue;
				}
				CS_0024_003C_003E8__locals64.Yrqu6q1exyu = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				CS_0024_003C_003E8__locals64.Jrcu6vn0re1 = new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
				Head head = new Head(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, attackResInfo.SkillId, attackResInfo.SkillType, CS_0024_003C_003E8__locals64.Jrcu6vn0re1);
				bool flag = WldHEJ42Srr(attackResInfo);
				bool flag2 = CombatModel.t4ggvr3bS3v(attackResInfo);
				bool flag3 = !F9PHEj6Ouch.Add(head);
				int num = ((isContinuation != null) ? (isContinuation(attackResInfo, arg) ? 1 : 0) : 0);
				bool flag4 = (byte)num != 0;
				bool flag5 = nl8HEi9h3Jb(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, attackResInfo);
				int num2 = ((attackResInfo.SkillId == 3898 && C33HEUw0Fuo >= 2 && MF4HEl5muho.ContainsKey((CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, C33HEUw0Fuo - 2))) ? ((!flag5 && attackResInfo.OtherDetreat == 70) ? ((S9nHEIJLq4X.GetValueOrDefault(CS_0024_003C_003E8__locals64.Yrqu6q1exyu.BK3uPqcYotg()) != CS_0024_003C_003E8__locals64.Yrqu6q1exyu.mcruPjHDcqj() || S9nHEIJLq4X.GetValueOrDefault(CS_0024_003C_003E8__locals64.Jrcu6vn0re1.BK3uPqcYotg()) != CS_0024_003C_003E8__locals64.Jrcu6vn0re1.mcruPjHDcqj()) ? 1 : 0) : 0) : 0);
				bool flag6 = (byte)num2 != 0;
				if (attackResInfo.SkillType == 2 && !JVSHEYpxsOr(attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.SkillId))
				{
					continue;
				}
				if (attackResInfo.SkillType == 2 || (!(!(attackResInfo.SkillType == 1 && flag) || flag2) && !flag4 && !flag6))
				{
					uint[] array4 = new uint[2] { x70HE3tyjOI.MyUin, x70HE3tyjOI.RivalUin };
					for (int j = 0; j < array4.Length; j++)
					{
						uint num3 = array4[j];
						byte b = (byte)x70HE3tyjOI.pgCgvcQMYPb(attackResInfo, num3, S9nHEIJLq4X.GetValueOrDefault(num3));
						if (!(attackResInfo.SkillType != 2 && flag3) || b == S9nHEIJLq4X.GetValueOrDefault(num3) || !rquHEvvCIbc.TryGetValue(new Pet(num3, b), out value) || C33HEUw0Fuo > value)
						{
							Qi0HEdjrPUg(num3, b);
						}
					}
				}
				bool flag7 = false;
				byte skillType = attackResInfo.SkillType;
				int num4 = ((skillType >= 1 && skillType <= 4 && !flag2 && !flag4 && !flag6) ? 1 : 0);
				bool flag8 = (byte)num4 != 0;
				if (flag8)
				{
					skillType = attackResInfo.SkillType;
					flag8 = (uint)(skillType - 2) <= 2u || NkAHED8WvT1(CS_0024_003C_003E8__locals64.Yrqu6q1exyu);
				}
				if (flag8)
				{
					if (!CLLHEZ0N4QY.ContainsKey(CS_0024_003C_003E8__locals64.Yrqu6q1exyu.BK3uPqcYotg()))
					{
						Dictionary<uint, (Head, int)> cLLHEZ0N4QY = CLLHEZ0N4QY;
						uint key3 = CS_0024_003C_003E8__locals64.Yrqu6q1exyu.BK3uPqcYotg();
						cLLHEZ0N4QY[key3] = (head, ++YAHHEtggrfq);
					}
					flag7 = attackResInfo.SkillType == 1 && CLLHEZ0N4QY[CS_0024_003C_003E8__locals64.Yrqu6q1exyu.BK3uPqcYotg()].Item1 == head;
				}
				int num5 = ((flag && !flag2) ? 1 : 0);
				if ((num5 & (flag7 ? 1 : 0)) != 0 && attackResInfo.SkillId == 3370)
				{
					qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Yrqu6q1exyu, 3370u, 5u, P_4: true);
				}
				int num6 = ((flag && !flag2) ? 1 : 0);
				if ((num6 & (flag7 ? 1 : 0)) != 0 && !attackResInfo.IsMiss)
				{
					if (attackResInfo.SkillId == 3070)
					{
						qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Yrqu6q1exyu, 3070u, 5u, P_4: true);
					}
					if (attackResInfo.SkillId == 3069)
					{
						array = p8dHEVJVFSL.Where((KeyValuePair<(Pet, Pet, uint, uint), Window> w) => w.Value.Source == CS_0024_003C_003E8__locals64.Yrqu6q1exyu && w.Value.IU8uGGYlh8G() == 3070).Select(delegate(KeyValuePair<(Pet, Pet, uint, uint), Window> w)
						{
							KeyValuePair<(Pet, Pet, uint, uint), Window> keyValuePair = w;
							return keyValuePair.Key;
						}).ToArray();
						for (int j = 0; j < array.Length; j++)
						{
							(Pet, Pet, uint, uint) key4 = array[j];
							p8dHEVJVFSL.Remove(key4);
						}
					}
				}
				if (flag && !flag2 && NkAHED8WvT1(CS_0024_003C_003E8__locals64.Yrqu6q1exyu) && NkAHED8WvT1(CS_0024_003C_003E8__locals64.Jrcu6vn0re1))
				{
					flag8 = flag7;
					if (flag8)
					{
						uint skillId = attackResInfo.SkillId;
						bool flag9 = ((skillId == 2956 || skillId == 3085) ? true : false);
						flag8 = flag9;
					}
					if (flag8 && CLLHEZ0N4QY[CS_0024_003C_003E8__locals64.Yrqu6q1exyu.BK3uPqcYotg()].Item2 == 1)
					{
						qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, attackResInfo.SkillId, 1u, P_4: true);
					}
					flag8 = flag7;
					if (flag8)
					{
						uint skillId = attackResInfo.SkillId;
						bool flag9 = ((skillId == 2008 || skillId == 2152) ? true : false);
						flag8 = flag9;
					}
					if (flag8)
					{
						qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, attackResInfo.SkillId, (attackResInfo.SkillId == 2008) ? 3u : 5u, P_4: true);
					}
					if (!attackResInfo.IsMiss)
					{
						if (flag7 && attackResInfo.SkillId == 2085)
						{
							qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, 2085u, 2u, P_4: true);
						}
						if (flag7 && attackResInfo.SkillId == 2411 && CLLHEZ0N4QY[CS_0024_003C_003E8__locals64.Yrqu6q1exyu.BK3uPqcYotg()].Item2 == 1)
						{
							qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, 2411u, 1u, P_4: true);
						}
						if (flag7 && attackResInfo.SkillId == 2502 && attackResInfo.OtherImdebuff == 1)
						{
							qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, 2502u, 3u, P_4: true);
						}
						if (flag7 && attackResInfo.SkillId == 2522)
						{
							qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, 2522u, 2u, P_4: true);
						}
						flag8 = flag7;
						if (flag8)
						{
							uint skillId = attackResInfo.SkillId;
							bool flag9 = ((skillId == 2840 || skillId == 2962 || skillId == 3535) ? true : false);
							flag8 = flag9;
						}
						if (flag8 && CLLHEZ0N4QY[CS_0024_003C_003E8__locals64.Yrqu6q1exyu.BK3uPqcYotg()].Item2 == 1)
						{
							qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, attackResInfo.SkillId, (attackResInfo.SkillId == 2962) ? 3u : 2u, P_4: true);
						}
						flag8 = flag7;
						if (flag8)
						{
							uint skillId = attackResInfo.SkillId;
							bool flag9 = ((skillId == 2464 || skillId == 2664 || skillId == 3276) ? true : false);
							flag8 = flag9;
						}
						if (flag8 && CLLHEZ0N4QY[CS_0024_003C_003E8__locals64.Yrqu6q1exyu.BK3uPqcYotg()].Item2 == 1)
						{
							qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, attackResInfo.SkillId, 1u, P_4: true);
						}
						flag8 = flag7;
						if (flag8)
						{
							uint skillId = attackResInfo.SkillId;
							bool flag9 = ((skillId == 2669 || skillId == 3099) ? true : false);
							flag8 = flag9;
						}
						if (flag8)
						{
							qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, attackResInfo.SkillId, 3u, P_4: true);
						}
						if (flag7 && attackResInfo.SkillId == 3466)
						{
							qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, 3466u, 4u, P_4: true);
						}
						if (flag7 && attackResInfo.SkillId == 3955 && CLLHEZ0N4QY.TryGetValue(CS_0024_003C_003E8__locals64.Jrcu6vn0re1.BK3uPqcYotg(), out value2) && value2.Item2 < CLLHEZ0N4QY[CS_0024_003C_003E8__locals64.Yrqu6q1exyu.BK3uPqcYotg()].Item2)
						{
							qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, 3955u, 5u, P_4: true);
						}
						if (attackResInfo.SkillId == 3470 && (flag7 || flag4) && attackResInfo.OtherDetreat == 80)
						{
							qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, 3470u, 1u, P_4: true);
						}
						if (flag7 && attackResInfo.SkillId == 3937 && attackResInfo.OtherDetreat == 60)
						{
							qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, 3937u, 3u, P_4: false, "旋舞条件及本次触发尚未独立确认");
						}
						if (attackResInfo.SkillId == 3898)
						{
							Trap[] array5 = MF4HEl5muho.Values.Where((Trap t) => t.Source == CS_0024_003C_003E8__locals64.Yrqu6q1exyu && t.Target == CS_0024_003C_003E8__locals64.Jrcu6vn0re1 && t.Cast + 2 == CS_0024_003C_003E8__locals64.wh9u6BiKZRB.C33HEUw0Fuo).ToArray();
							if (array5.Length != 0 && attackResInfo.OtherDetreat == 70 && (attackResInfo.SkillType == 5 || flag4 || !flag5))
							{
								qIBHEeQxjO6(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, 3898u, 4u, array5.Any((Trap t) => t.WfUuGmHHkcj()) && (attackResInfo.SkillType == 5 || flag4), (attackResInfo.SkillType == 1 && !flag4) ? "同名主动与延迟结算尚未区分" : (array5.Any((Trap t) => t.WfUuGmHHkcj()) ? null : "中间曾离场或缺回合，预约存续未确认"));
							}
							if (flag7 && (array5.Length == 0 || flag5))
							{
								MF4HEl5muho.TryAdd((CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, C33HEUw0Fuo), new Trap(CS_0024_003C_003E8__locals64.Yrqu6q1exyu, CS_0024_003C_003E8__locals64.Jrcu6vn0re1, C33HEUw0Fuo, sLuHEwVCDhV));
							}
						}
					}
				}
				foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
				{
					Pet key5 = new Pet(attackAffect.Id, attackAffect.Index);
					if (attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0))
					{
						oJ0HEWk0xdT[key5] = attackAffect.HpVar.HpLeft;
					}
					if (attackAffect.IsPp && attackAffect.PpVar.Length >= 4)
					{
						FegHEqn9Gte[key5] = (byte[])attackAffect.PpVar.Clone();
					}
					if (attackAffect.HasAllHp)
					{
						for (int num7 = 0; num7 < Math.Min(6, attackAffect.AllSpiritsHp.Count); num7++)
						{
							oJ0HEWk0xdT[new Pet(attackAffect.Id, (byte)(num7 + 1))] = attackAffect.AllSpiritsHp[num7];
						}
					}
				}
			}
			else
			{
				yLiHEFJ3CWi(p_);
			}
		}
		array = p8dHEVJVFSL.Keys.ToArray();
		(Pet, Pet, uint, uint)[] array6 = array;
		foreach ((Pet, Pet, uint, uint) key6 in array6)
		{
			Window window2 = p8dHEVJVFSL[key6];
			if (oJ0HEWk0xdT.GetValueOrDefault(window2.Source) <= 0 || oJ0HEWk0xdT.GetValueOrDefault(window2.Target) <= 0)
			{
				Dictionary<(Pet, Pet, uint, uint), Window> dictionary2 = p8dHEVJVFSL;
				Window window3 = window2.p9fuGyl5Vef();
				window3.xmtuG8dIOXg(P_0: false);
				window3.OA5uGJaFX49("阵亡后的存续未确认");
				dictionary2[key6] = window3;
			}
		}
		array3 = MF4HEl5muho.Where(delegate(KeyValuePair<(Pet, Pet, uint), Trap> p)
		{
			KeyValuePair<(Pet, Pet, uint), Trap> keyValuePair = p;
			return keyValuePair.Value.Cast + 2 < C33HEUw0Fuo;
		}).Select(delegate(KeyValuePair<(Pet, Pet, uint), Trap> p)
		{
			KeyValuePair<(Pet, Pet, uint), Trap> keyValuePair = p;
			return keyValuePair.Key;
		}).ToArray();
		(Pet, Pet, uint)[] array7 = array3;
		foreach ((Pet, Pet, uint) key7 in array7)
		{
			MF4HEl5muho.Remove(key7);
		}
		CombatResultInfo combatResInfo = frame.CombatResInfo;
		if (combatResInfo != null && combatResInfo.Finished != 0)
		{
			p8dHEVJVFSL.Clear();
			MF4HEl5muho.Clear();
		}
		KUmHEnNOHPR();
	}

	private void yLiHEFJ3CWi(BuffAffect P_0)
	{
		if (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpV != 0)
		{
			oJ0HEWk0xdT[new Pet(P_0.Id, P_0.Index)] = P_0.HpVar.HpLeft;
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			yLiHEFJ3CWi(other);
		}
	}

	private void JFOHE7FkrXy()
	{
		foreach (SpiritState item in tkxHEOUbmi0())
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("healing-rate/source/", StringComparison.Ordinal)).ToArray();
			foreach (string key in array)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
	}

	private bool KUmHEnNOHPR()
	{
		CallbackScope37_0 CS_0024_003C_003E8__locals8 = new CallbackScope37_0();
		CS_0024_003C_003E8__locals8.NHQu6mb9r3C = this;
		string text = CS_0024_003C_003E8__locals8.r7Wu6Z5wnE4();
		CS_0024_003C_003E8__locals8.LU3u6t4Eswr = Math.Max(C33HEUw0Fuo, oQnHEmykDjr);
		JFOHE7FkrXy();
		(Pet, Pet, uint, uint)[] array = p8dHEVJVFSL.Where(delegate(KeyValuePair<(Pet, Pet, uint, uint), Window> p)
		{
			KeyValuePair<(Pet, Pet, uint, uint), Window> keyValuePair = p;
			return keyValuePair.Value.dUnuGcY2cd8() <= CS_0024_003C_003E8__locals8.LU3u6t4Eswr;
		}).Select(delegate(KeyValuePair<(Pet, Pet, uint, uint), Window> p)
		{
			KeyValuePair<(Pet, Pet, uint, uint), Window> keyValuePair = p;
			return keyValuePair.Key;
		}).ToArray();
		foreach ((Pet, Pet, uint, uint) key in array)
		{
			p8dHEVJVFSL.Remove(key);
		}
		foreach (IGrouping<(Pet, Pet, uint), Window> item in from w in p8dHEVJVFSL.Values
			group w by (Source: w.Source, Target: w.Target, w.IU8uGGYlh8G()))
		{
			Window window = item.Where((Window w) => w.ymjuGLTRGfl()).MaxBy((Window w) => w.dUnuGcY2cd8()) ?? item.MaxBy((Window w) => w.dUnuGcY2cd8());
			if (!NkAHED8WvT1(window.Target))
			{
				continue;
			}
			SpiritState spiritState = HciHE801U2I(window.Target);
			if (spiritState == null)
			{
				continue;
			}
			string value = window.IU8uGGYlh8G() switch
			{
				3099u => "神圣气泡", 
				3370u => "马踏飞燕", 
				3276u => "孤爪一闪", 
				3085u => "小型雷电", 
				3070u => "萌生枝", 
				2962u => "以静制动", 
				3937u => "禁忌舞步", 
				3955u => "懒抱歪桃", 
				3898u => "橙皮陷阱", 
				3535u => "火云满天", 
				3470u => "破空", 
				3466u => "偷云追猎", 
				2522u => "狂怒撕咬", 
				2664u => "横冲直撞", 
				2502u => "天星闪耀", 
				2840u => "行云流水", 
				2956u => "安枕入梦", 
				2669u => "雾镜白涛", 
				2152u => "月影圣火", 
				2411u => "白景", 
				2464u => "渴血指刃", 
				2085u => "聚灵破", 
				2008u => "安魂终曲", 
				_ => "", 
			};
			uint num2 = window.IU8uGGYlh8G();
			string text2;
			if (num2 <= 2956)
			{
				if (num2 != 2464)
				{
					if (num2 != 2664)
					{
						if (num2 != 2956)
						{
							goto IL_054f;
						}
						text2 = "后手回复降低20%";
					}
					else
					{
						text2 = "后手回复降低30%";
					}
				}
				else
				{
					text2 = "后手回复降低35%";
				}
			}
			else if (num2 <= 3085)
			{
				if (num2 != 3070)
				{
					if (num2 != 3085)
					{
						goto IL_054f;
					}
					text2 = "后手回复降低15%";
				}
				else
				{
					text2 = "回复提升10%";
				}
			}
			else if (num2 != 3276)
			{
				if (num2 != 3370)
				{
					goto IL_054f;
				}
				text2 = "回复提升20%";
			}
			else
			{
				text2 = "后手回复降低50%";
			}
			goto IL_0717;
			IL_0705:
			int num = 25;
			goto IL_051e;
			IL_053c:
			num = 20;
			goto IL_051e;
			IL_051e:
			text2 = "回复降低" + num + "%";
			goto IL_0717;
			IL_0717:
			string value2 = text2;
			string value3 = ((!window.ymjuGLTRGfl()) ? $"期限候选{window.dUnuGcY2cd8() - CS_0024_003C_003E8__locals8.LU3u6t4Eswr}回合（{window.CybuGDL6n9X() ?? "触发未确认"}）" : $"剩余{window.dUnuGcY2cd8() - CS_0024_003C_003E8__locals8.LU3u6t4Eswr}回合");
			string text3 = $"{value}：{value2}；{value3}";
			if (KknHE4o3JEd(window.IU8uGGYlh8G()))
			{
				text3 += "；任一方换下失效";
			}
			if (window.ymjuGLTRGfl() && item.Any((Window p) => !p.ymjuGLTRGfl()))
			{
				text3 += "\n另有再次施放候选，当前仅列原已确认窗口";
			}
			spiritState.TalentDisplayMarks[$"{"healing-rate/source/"}{window.Source.BK3uPqcYotg()}/{window.Source.mcruPjHDcqj()}/{window.IU8uGGYlh8G()}"] = new TalentDisplayMark("healing_rate_window", text3, window.ymjuGLTRGfl() ? (window.dUnuGcY2cd8() - CS_0024_003C_003E8__locals8.LU3u6t4Eswr).ToString() : "?");
			continue;
			IL_070e:
			num = 30;
			goto IL_051e;
			IL_054f:
			uint num3 = window.IU8uGGYlh8G();
			if (num3 > 2669)
			{
				if (num3 > 3099)
				{
					if (num3 > 3535)
					{
						if (num3 == 3898)
						{
							goto IL_070e;
						}
						if (num3 != 3937)
						{
							goto IL_053c;
						}
					}
					else
					{
						if (num3 == 3466)
						{
							goto IL_0705;
						}
						if (num3 != 3535)
						{
							goto IL_053c;
						}
					}
					num = 40;
					goto IL_051e;
				}
				if (num3 != 2840 && num3 != 2962)
				{
					if (num3 != 3099)
					{
						goto IL_053c;
					}
					goto IL_0705;
				}
			}
			else
			{
				if (num3 <= 2152)
				{
					if (num3 != 2008)
					{
						if (num3 == 2085)
						{
							goto IL_070e;
						}
						if (num3 != 2152)
						{
							goto IL_053c;
						}
					}
					num = 50;
					goto IL_051e;
				}
				if (num3 <= 2502)
				{
					if (num3 != 2411)
					{
						if (num3 != 2502)
						{
							goto IL_053c;
						}
						num = 35;
						goto IL_051e;
					}
				}
				else if (num3 != 2522 && num3 != 2669)
				{
					goto IL_053c;
				}
			}
			goto IL_070e;
		}
		return text != CS_0024_003C_003E8__locals8.r7Wu6Z5wnE4();
	}

	[CompilerGenerated]
	private bool kPCHEaQIFtH(KeyValuePair<(Pet, Pet, uint), Trap> P_0)
	{
		return P_0.Value.Cast + 2 < C33HEUw0Fuo;
	}

	static PercentageHealingMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
