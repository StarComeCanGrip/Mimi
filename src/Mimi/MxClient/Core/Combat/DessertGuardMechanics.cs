using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class DessertGuardMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint DQlE3y7Z50v = P_0;

		[CompilerGenerated]
		private byte XdTE3gZrAwQ = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint XtFEaTqWTRf()
		{
			return DQlE3y7Z50v;
		}

		[SpecialName]
		[CompilerGenerated]
		public void TvXEaA4Mful(uint P_0)
		{
			DQlE3y7Z50v = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte OtyEafRSu9h()
		{
			return XdTE3gZrAwQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void OsAEaz3QIt5(byte P_0)
		{
			XdTE3gZrAwQ = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (rqaEapec4RT(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool rqaEapec4RT(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(XtFEaTqWTRf().ToString());
			P_0.Append(", Index = ");
			P_0.Append(OtyEafRSu9h().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(DQlE3y7Z50v) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(XdTE3gZrAwQ);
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
			if (EqualityComparer<uint>.Default.Equals(DQlE3y7Z50v, P_0.DQlE3y7Z50v))
			{
				return EqualityComparer<byte>.Default.Equals(XdTE3gZrAwQ, P_0.XdTE3gZrAwQ);
			}
			return false;
		}

		[CompilerGenerated]
		public void OLaEasKKeUR(out uint P_0, out byte P_1)
		{
			P_0 = XtFEaTqWTRf();
			P_1 = OtyEafRSu9h();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Plan(byte P_0, byte P_1, byte P_2, bool P_3, bool P_4 = false) : IEquatable<Plan>
	{
		[CompilerGenerated]
		private byte Sf2E3Db9tiA = P_0;

		[CompilerGenerated]
		private byte epIE3JVLYO6 = P_1;

		[CompilerGenerated]
		private byte WXsE3dtm7eY = P_2;

		[CompilerGenerated]
		private bool lKxE3YlFPVY = P_3;

		[CompilerGenerated]
		private bool LrdE34lQ6kt = P_4;

		[SpecialName]
		[CompilerGenerated]
		public byte vDvE3ud23sh()
		{
			return Sf2E3Db9tiA;
		}

		[SpecialName]
		[CompilerGenerated]
		public void SiNE3KHnS9w(byte P_0)
		{
			Sf2E3Db9tiA = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte H4FE3GC5dL7()
		{
			return epIE3JVLYO6;
		}

		[SpecialName]
		[CompilerGenerated]
		public void EqaE36XfNPJ(byte P_0)
		{
			epIE3JVLYO6 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte APZE3MwgZVg()
		{
			return WXsE3dtm7eY;
		}

		[SpecialName]
		[CompilerGenerated]
		public void G25E3SxqkR5(byte P_0)
		{
			WXsE3dtm7eY = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool SQaE3c72sw1()
		{
			return lKxE3YlFPVY;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tG1E3rLYEgS(bool P_0)
		{
			lKxE3YlFPVY = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool VgiE3LqnRFR()
		{
			return LrdE34lQ6kt;
		}

		[SpecialName]
		[CompilerGenerated]
		public void mjAE38uHyVS(bool P_0)
		{
			LrdE34lQ6kt = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Plan");
			stringBuilder.Append(" { ");
			if (BAKE30ajxul(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool BAKE30ajxul(StringBuilder P_0)
		{
			P_0.Append("Sweet = ");
			P_0.Append(vDvE3ud23sh().ToString());
			P_0.Append(", Desserts = ");
			P_0.Append(H4FE3GC5dL7().ToString());
			P_0.Append(", Left = ");
			P_0.Append(APZE3MwgZVg().ToString());
			P_0.Append(", Terminated = ");
			P_0.Append(SQaE3c72sw1().ToString());
			P_0.Append(", Started = ");
			P_0.Append(VgiE3LqnRFR().ToString());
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
			return (((EqualityComparer<byte>.Default.GetHashCode(Sf2E3Db9tiA) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(epIE3JVLYO6)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(WXsE3dtm7eY)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(lKxE3YlFPVY)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(LrdE34lQ6kt);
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
			if (EqualityComparer<byte>.Default.Equals(Sf2E3Db9tiA, P_0.Sf2E3Db9tiA) && EqualityComparer<byte>.Default.Equals(epIE3JVLYO6, P_0.epIE3JVLYO6) && EqualityComparer<byte>.Default.Equals(WXsE3dtm7eY, P_0.WXsE3dtm7eY) && EqualityComparer<bool>.Default.Equals(lKxE3YlFPVY, P_0.lKxE3YlFPVY))
			{
				return EqualityComparer<bool>.Default.Equals(LrdE34lQ6kt, P_0.LrdE34lQ6kt);
			}
			return false;
		}

		[CompilerGenerated]
		public void RXhE3Ex1S3K(out byte P_0, out byte P_1, out byte P_2, out bool P_3, out bool P_4)
		{
			P_0 = vDvE3ud23sh();
			P_1 = H4FE3GC5dL7();
			P_2 = APZE3MwgZVg();
			P_3 = SQaE3c72sw1();
			P_4 = VgiE3LqnRFR();
		}

		static Plan()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Head : IEquatable<Head>
	{
		[CompilerGenerated]
		private readonly Pet f3iE3WRJid3;

		[CompilerGenerated]
		private readonly byte oafE3qhD1US;

		[CompilerGenerated]
		private uint nDjE3vNHiVc;

		public Pet Pet
		{
			[CompilerGenerated]
			get
			{
				return f3iE3WRJid3;
			}
			[CompilerGenerated]
			init
			{
				f3iE3WRJid3 = value;
			}
		}

		public byte Type
		{
			[CompilerGenerated]
			get
			{
				return oafE3qhD1US;
			}
			[CompilerGenerated]
			init
			{
				oafE3qhD1US = value;
			}
		}

		public Head(Pet P_0, byte P_1, uint P_2)
		{
			f3iE3WRJid3 = P_0;
			oafE3qhD1US = P_1;
			nDjE3vNHiVc = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint qGTE3VJwgGG()
		{
			return nDjE3vNHiVc;
		}

		[SpecialName]
		[CompilerGenerated]
		public void JXhE3lhO7i4(uint P_0)
		{
			nDjE3vNHiVc = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Head");
			stringBuilder.Append(" { ");
			if (OdiE3iN2XTq(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool OdiE3iN2XTq(StringBuilder P_0)
		{
			P_0.Append("Pet = ");
			P_0.Append(Pet.ToString());
			P_0.Append(", Type = ");
			P_0.Append(Type.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(qGTE3VJwgGG().ToString());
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
			return (EqualityComparer<Pet>.Default.GetHashCode(f3iE3WRJid3) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(oafE3qhD1US)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(nDjE3vNHiVc);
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
			if (EqualityComparer<Pet>.Default.Equals(f3iE3WRJid3, P_0.f3iE3WRJid3) && EqualityComparer<byte>.Default.Equals(oafE3qhD1US, P_0.oafE3qhD1US))
			{
				return EqualityComparer<uint>.Default.Equals(nDjE3vNHiVc, P_0.nDjE3vNHiVc);
			}
			return false;
		}

		[CompilerGenerated]
		public void hHAE3FYMNdH(out Pet P_0, out byte P_1, out uint P_2)
		{
			P_0 = Pet;
			P_1 = Type;
			P_2 = qGTE3VJwgGG();
		}

		static Head()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Entry : IEquatable<Entry>
	{
		[CompilerGenerated]
		private AttackResInfo? M5EE3Na0sqF;

		[CompilerGenerated]
		private ReplaceSpirit? cw3E32LRh9u;

		[CompilerGenerated]
		private Type SUSE3tXJ1r9
		{
			[CompilerGenerated]
			get
			{
				return typeof(Entry);
			}
		}

		public Entry(AttackResInfo? P_0 = null, ReplaceSpirit? P_1 = null)
		{
			M5EE3Na0sqF = P_0;
			cw3E32LRh9u = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public AttackResInfo? DgLE3w2Riji()
		{
			return M5EE3Na0sqF;
		}

		[SpecialName]
		[CompilerGenerated]
		public void otgE3CMDm8H(AttackResInfo? P_0)
		{
			M5EE3Na0sqF = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public ReplaceSpirit? Xq0E3X5Jym5()
		{
			return cw3E32LRh9u;
		}

		[SpecialName]
		[CompilerGenerated]
		public void jhjE3Rt2YM0(ReplaceSpirit? P_0)
		{
			cw3E32LRh9u = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Entry");
			stringBuilder.Append(" { ");
			if (qtjE3jEuCuu(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool qtjE3jEuCuu(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Attack = ");
			P_0.Append(DgLE3w2Riji());
			P_0.Append(", Replace = ");
			P_0.Append(Xq0E3X5Jym5());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Entry? P_0, Entry? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Entry? P_0, Entry? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(SUSE3tXJ1r9) * -1521134295 + EqualityComparer<AttackResInfo>.Default.GetHashCode(M5EE3Na0sqF)) * -1521134295 + EqualityComparer<ReplaceSpirit>.Default.GetHashCode(cw3E32LRh9u);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Entry);
		}

		[CompilerGenerated]
		public bool Equals(Entry? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && SUSE3tXJ1r9 == P_0.SUSE3tXJ1r9 && EqualityComparer<AttackResInfo>.Default.Equals(M5EE3Na0sqF, P_0.M5EE3Na0sqF))
				{
					return EqualityComparer<ReplaceSpirit>.Default.Equals(cw3E32LRh9u, P_0.cw3E32LRh9u);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Entry QWTE3Z98wTs()
		{
			return new Entry(this);
		}

		[CompilerGenerated]
		private Entry(Entry original)
		{
			M5EE3Na0sqF = original.M5EE3Na0sqF;
			cw3E32LRh9u = original.cw3E32LRh9u;
		}

		[CompilerGenerated]
		public void sDZE3UIGdSV(out AttackResInfo? P_0, out ReplaceSpirit? P_1)
		{
			P_0 = DgLE3w2Riji();
			P_1 = Xq0E3X5Jym5();
		}

		static Entry()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class GuardSettlementFlags
	{
		public bool tDeE3kgnPsC;

		public bool JtiE3pkyll9;

		public bool BjSE3spJ9tm;

		public bool qeeE3TVl2BE;

		public bool IEwE3AbDk17;

		public int T3OE31ju6dX;

		static GuardSettlementFlags()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Choice : IEquatable<Choice>
	{
		[CompilerGenerated]
		private readonly byte heeEVMqxTVi;

		[CompilerGenerated]
		private uint m0BEVSbwENC;

		[CompilerGenerated]
		private bool gyuEVx0Cy0m;

		[CompilerGenerated]
		private bool IiDEVcsXVSU;

		public byte Type
		{
			[CompilerGenerated]
			get
			{
				return heeEVMqxTVi;
			}
			[CompilerGenerated]
			init
			{
				heeEVMqxTVi = value;
			}
		}

		public Choice(byte P_0, uint P_1, bool P_2 = false, bool P_3 = false)
		{
			heeEVMqxTVi = P_0;
			m0BEVSbwENC = P_1;
			gyuEVx0Cy0m = P_2;
			IiDEVcsXVSU = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint j5WEVH8PtSp()
		{
			return m0BEVSbwENC;
		}

		[SpecialName]
		[CompilerGenerated]
		public void eBIEV0tj2Vq(uint P_0)
		{
			m0BEVSbwENC = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool w5eEVum3C75()
		{
			return gyuEVx0Cy0m;
		}

		[SpecialName]
		[CompilerGenerated]
		public void gIiEVK1Ysl4(bool P_0)
		{
			gyuEVx0Cy0m = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool ubkEVGltMyl()
		{
			return IiDEVcsXVSU;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Gi0EV6eZfM1(bool P_0)
		{
			IiDEVcsXVSU = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Choice");
			stringBuilder.Append(" { ");
			if (HJKE3zKFyoF(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool HJKE3zKFyoF(StringBuilder P_0)
		{
			P_0.Append("Type = ");
			P_0.Append(Type.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(j5WEVH8PtSp().ToString());
			P_0.Append(", Unknown = ");
			P_0.Append(w5eEVum3C75().ToString());
			P_0.Append(", Conflict = ");
			P_0.Append(ubkEVGltMyl().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Choice P_0, Choice P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Choice P_0, Choice P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<byte>.Default.GetHashCode(heeEVMqxTVi) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(m0BEVSbwENC)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(gyuEVx0Cy0m)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(IiDEVcsXVSU);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Choice)
			{
				return Equals((Choice)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Choice P_0)
		{
			if (EqualityComparer<byte>.Default.Equals(heeEVMqxTVi, P_0.heeEVMqxTVi) && EqualityComparer<uint>.Default.Equals(m0BEVSbwENC, P_0.m0BEVSbwENC) && EqualityComparer<bool>.Default.Equals(gyuEVx0Cy0m, P_0.gyuEVx0Cy0m))
			{
				return EqualityComparer<bool>.Default.Equals(IiDEVcsXVSU, P_0.IiDEVcsXVSU);
			}
			return false;
		}

		[CompilerGenerated]
		public void wH7EVboZuWt(out byte P_0, out uint P_1, out bool P_2, out bool P_3)
		{
			P_0 = Type;
			P_1 = j5WEVH8PtSp();
			P_2 = w5eEVum3C75();
			P_3 = ubkEVGltMyl();
		}

		static Choice()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CallbackScope39_0
	{
		public Dictionary<Pet, HashSet<Plan>> DBQEVA1HHSB;

		public HashSet<Pet> vNqEV1V4aYs;

		public Dictionary<Pet, GuardSettlementFlags> M0LEVfTFbd0;

		public DessertGuardMechanics uNoEVzCCJHZ;

		public Dictionary<uint, byte> qQsElb2GUS1;

		public HashSet<Pet> OO7ElycrI8e;

		public Dictionary<uint, Choice> Xn4ElgXIsmb;
	}

	[CompilerGenerated]
	private sealed class CallbackScope39_1
	{
		public AttackResInfo wLgEl06c87l;

		static CallbackScope39_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope39_2
	{
		public GuardSettlementFlags SeyElKh9XlQ;

		static CallbackScope39_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope40_0
	{
		public int[] mVcElGb1ymj;

		static CallbackScope40_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope40_1
	{
		public int MSBElowEJVN;

		static CallbackScope40_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint Species = 3345u;

	public const uint Brew = 3761u;

	public const uint Gift = 3762u;

	private readonly CombatModel TNIgQeH7vtw;

	private readonly Dictionary<Pet, HashSet<Plan>> TOHgQiRy2qt;

	private readonly Dictionary<Pet, HashSet<Plan>> idRgQFXKGMN;

	private readonly Dictionary<uint, byte> HXegQ7bFWpg;

	private readonly Dictionary<uint, byte> umxgQnJUi2Z;

	private readonly Dictionary<Pet, byte[]> fTZgQaqSDoG;

	private readonly Dictionary<Pet, byte[]> V4DgQ3srHCc;

	private readonly HashSet<Pet> XeYgQVWxxhy;

	private readonly HashSet<Pet> aIxgQlMVhUG;

	private readonly List<Entry> fqxgQIDVkRT;

	private readonly HashSet<string> kt8gQWTTuk7;

	private CombatCatalog? b2FgQqK156G;

	private uint pvsgQvI5IwC;

	private bool Pm4gQBvbwAi;

	private bool FdXgQjtec5Q;

	public DessertGuardMechanics(CombatModel model)
	{
		TOHgQiRy2qt = new Dictionary<Pet, HashSet<Plan>>();
		idRgQFXKGMN = new Dictionary<Pet, HashSet<Plan>>();
		HXegQ7bFWpg = new Dictionary<uint, byte>();
		umxgQnJUi2Z = new Dictionary<uint, byte>();
		fTZgQaqSDoG = new Dictionary<Pet, byte[]>();
		V4DgQ3srHCc = new Dictionary<Pet, byte[]>();
		XeYgQVWxxhy = new HashSet<Pet>();
		aIxgQlMVhUG = new HashSet<Pet>();
		fqxgQIDVkRT = new List<Entry>();
		kt8gQWTTuk7 = new HashSet<string>(StringComparer.Ordinal);
		TNIgQeH7vtw = model;
	}

	private bool bJlgQgfPulI(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != TNIgQeH7vtw.MyUin)
			{
				return P_0 == TNIgQeH7vtw.RivalUin;
			}
			return true;
		}
		return false;
	}

	private uint xjxgQHIPr2q(uint P_0)
	{
		if (P_0 != TNIgQeH7vtw.MyUin)
		{
			return TNIgQeH7vtw.MyUin;
		}
		return TNIgQeH7vtw.RivalUin;
	}

	private SpiritState? DwIgQ0V2J6A(Pet P_0)
	{
		if (P_0.XtFEaTqWTRf() != TNIgQeH7vtw.MyUin)
		{
			if (P_0.XtFEaTqWTRf() != TNIgQeH7vtw.RivalUin)
			{
				return null;
			}
			return BattleState.Find(TNIgQeH7vtw.RivalSpirits, P_0.OtyEafRSu9h());
		}
		return BattleState.Find(TNIgQeH7vtw.MySpirits, P_0.OtyEafRSu9h());
	}

	private static bool qh8gQEJLJtt(SpiritState P_0)
	{
		if (P_0.Id != 3345)
		{
			return P_0.SkillIds.Any((ushort id) => id == 3761 || id == 3762);
		}
		return true;
	}

	private static HashSet<Plan> hUkgQuC3gMp()
	{
		return new HashSet<Plan>
		{
			new Plan(0, 0, 0, P_3: false)
		};
	}

	private static HashSet<Plan> ia9gQK8aUNE()
	{
		HashSet<Plan> hashSet = new HashSet<Plan>();
		for (byte b = 0; b < 20; b++)
		{
			for (byte b2 = 0; b2 <= 2; b2++)
			{
				for (byte b3 = 0; b3 <= 7; b3++)
				{
					hashSet.Add(new Plan(b, b2, b3, P_3: false, P_4: true));
					if (b3 == 0)
					{
						hashSet.Add(new Plan(b, b2, b3, P_3: false));
					}
				}
			}
		}
		return hashSet;
	}

	public void Reset()
	{
		TOHgQiRy2qt.Clear();
		idRgQFXKGMN.Clear();
		HXegQ7bFWpg.Clear();
		umxgQnJUi2Z.Clear();
		fTZgQaqSDoG.Clear();
		V4DgQ3srHCc.Clear();
		fqxgQIDVkRT.Clear();
		kt8gQWTTuk7.Clear();
		XeYgQVWxxhy.Clear();
		aIxgQlMVhUG.Clear();
		pvsgQvI5IwC = 0u;
		Pm4gQBvbwAi = (FdXgQjtec5Q = false);
		b2FgQqK156G = null;
	}

	public void Begin()
	{
		Reset();
		Pm4gQBvbwAi = true;
		FdXgQjtec5Q = TNIgQeH7vtw.StartedAt != default(DateTime) && TNIgQeH7vtw.Round == 0;
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(TNIgQeH7vtw.MyUin, TNIgQeH7vtw.MySpirits),
			(TNIgQeH7vtw.RivalUin, TNIgQeH7vtw.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2.Where(delegate(SpiritState sp)
			{
				if (sp.Id != 0)
				{
					int index = sp.Index;
					if (index >= 1)
					{
						return index <= 6;
					}
					return false;
				}
				return false;
			}))
			{
				Pet pet = new Pet(p_, (byte)item.Index);
				if (FdXgQjtec5Q)
				{
					XeYgQVWxxhy.Add(pet);
				}
				if (qh8gQEJLJtt(item))
				{
					TOHgQiRy2qt[pet] = (FdXgQjtec5Q ? hUkgQuC3gMp() : ia9gQK8aUNE());
				}
				if (FdXgQjtec5Q && item.PpKnown)
				{
					fTZgQaqSDoG[pet] = (byte[])item.Pps.Clone();
				}
			}
		}
		HXegQ7bFWpg[TNIgQeH7vtw.MyUin] = (byte)TNIgQeH7vtw.MyActiveIndex;
		HXegQ7bFWpg[TNIgQeH7vtw.RivalUin] = (byte)TNIgQeH7vtw.RivalActiveIndex;
		XD3gQPO9yHi();
	}

	private void XD3gQPO9yHi()
	{
		idRgQFXKGMN.Clear();
		Pet key;
		foreach (KeyValuePair<Pet, HashSet<Plan>> item in TOHgQiRy2qt)
		{
			item.Deconstruct(out key, out var value);
			Pet key2 = key;
			HashSet<Plan> source = value;
			idRgQFXKGMN[key2] = source.ToHashSet();
		}
		umxgQnJUi2Z.Clear();
		foreach (KeyValuePair<uint, byte> item2 in HXegQ7bFWpg)
		{
			umxgQnJUi2Z[item2.Key] = item2.Value;
		}
		V4DgQ3srHCc.Clear();
		foreach (KeyValuePair<Pet, byte[]> item3 in fTZgQaqSDoG)
		{
			item3.Deconstruct(out key, out var value2);
			Pet key3 = key;
			byte[] array = value2;
			V4DgQ3srHCc[key3] = (byte[])array.Clone();
		}
		aIxgQlMVhUG.Clear();
		aIxgQlMVhUG.UnionWith(XeYgQVWxxhy);
	}

	public void OnReplace(ReplaceSpirit change)
	{
		if (!Pm4gQBvbwAi)
		{
			Begin();
		}
		bool flag = !bJlgQgfPulI(change.Id) || change.OldIndex == change.NewIndex;
		if (!flag)
		{
			byte newIndex = change.NewIndex;
			bool flag2 = ((newIndex < 1 || newIndex > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = DwIgQ0V2J6A(new Pet(change.Id, change.NewIndex));
		if (spiritState != null && spiritState.Id != 0)
		{
			string item = "replace/" + JsonSerializer.Serialize(change);
			if (kt8gQWTTuk7.Add(item))
			{
				fqxgQIDVkRT.Add(new Entry(null, change));
				l4AgQMtbqhs();
			}
		}
	}

	private static bool KvwgQGiBdlJ(SpiritProps P_0)
	{
		if (P_0.Pa == 0 && P_0.Pd == 0 && P_0.Ma == 0 && P_0.Md == 0 && P_0.Ve == 0 && P_0.Sp == 0 && P_0.Dp == 0)
		{
			return P_0.Crit != 0;
		}
		return true;
	}

	private static bool ev4gQ6VAZNE(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any((AttackAffect af) => af.HpVar.HitTimes > 0 || (!af.IsPp && af.HpVar.HpV != 0) || af.HasAllHp || KvwgQGiBdlJ(af.ProVars) || af.BuffVars.Count > 0 || af.ImmunityVars.Count > 0);
		}
		return true;
	}

	private bool l5agQoO1IOL(AttackResInfo P_0, Dictionary<Pet, HashSet<Plan>> P_1)
	{
		HashSet<Plan> value = null;
		bool flag;
		if (P_0.SkillId != 3761 || !P_1.TryGetValue(new Pet(P_0.OffenseId, P_0.OffenseIndex), out value) || !value.Any((Plan p) => p.VgiE3LqnRFR() || p.APZE3MwgZVg() > 0))
		{
			uint skillId = P_0.SkillId;
			if (skillId <= 3491)
			{
				if (skillId == 2434 || skillId == 3268 || skillId == 3491)
				{
					goto IL_007f;
				}
			}
			else if (skillId == 3768 || skillId == 3911 || skillId == 3971)
			{
				goto IL_007f;
			}
			flag = false;
			goto IL_00b1;
		}
		return true;
		IL_00b1:
		if (flag)
		{
			return true;
		}
		object obj = b2FgQqK156G?.Skill(P_0.SkillId)?.Description;
		string text = (string)obj;
		if (text != null)
		{
			if (text.Contains("连续", StringComparison.Ordinal))
			{
				return true;
			}
			return text.Contains("额外发动", StringComparison.Ordinal);
		}
		return false;
		IL_007f:
		flag = true;
		goto IL_00b1;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		if (result.Round < pvsgQvI5IwC || result.Round < TNIgQeH7vtw.Round)
		{
			return;
		}
		if (!Pm4gQBvbwAi)
		{
			Begin();
		}
		if (cat != null)
		{
			b2FgQqK156G = cat;
		}
		bool flag = ((pvsgQvI5IwC == 0) ? (result.Round > 1) : (result.Round > pvsgQvI5IwC + 1));
		bool flag2 = result.Blocks.Any((FightBlock b) => (b.Value is AttackResInfo { SkillId: var skillId } && skillId - 3761 <= 1) ? true : false);
		if (TOHgQiRy2qt.Count == 0 && !TNIgQeH7vtw.MySpirits.Any(qh8gQEJLJtt) && !TNIgQeH7vtw.RivalSpirits.Any(qh8gQEJLJtt) && !flag2)
		{
			if (flag)
			{
				XeYgQVWxxhy.Clear();
				fTZgQaqSDoG.Clear();
				FdXgQjtec5Q = false;
			}
			pvsgQvI5IwC = result.Round;
			fqxgQIDVkRT.Clear();
			kt8gQWTTuk7.Clear();
			HXegQ7bFWpg[TNIgQeH7vtw.MyUin] = (byte)TNIgQeH7vtw.MyActiveIndex;
			HXegQ7bFWpg[TNIgQeH7vtw.RivalUin] = (byte)TNIgQeH7vtw.RivalActiveIndex;
			XD3gQPO9yHi();
			return;
		}
		if (pvsgQvI5IwC != result.Round)
		{
			if (flag)
			{
				Pet[] array = TOHgQiRy2qt.Keys.ToArray();
				Pet[] array2 = array;
				foreach (Pet key in array2)
				{
					TOHgQiRy2qt[key] = ia9gQK8aUNE();
				}
				fTZgQaqSDoG.Clear();
				XeYgQVWxxhy.Clear();
				FdXgQjtec5Q = false;
			}
			else if (pvsgQvI5IwC != 0)
			{
				Pet[] array3 = TOHgQiRy2qt.Keys.ToArray();
				Pet[] array4 = array3;
				foreach (Pet key2 in array4)
				{
					TOHgQiRy2qt[key2] = TOHgQiRy2qt[key2].Select(delegate(Plan p)
					{
						Plan result2 = p;
						result2.G25E3SxqkR5((byte)Math.Max(0, p.APZE3MwgZVg() - 1));
						return result2;
					}).ToHashSet();
				}
			}
			pvsgQvI5IwC = result.Round;
			fqxgQIDVkRT.Clear();
			kt8gQWTTuk7.Clear();
			XD3gQPO9yHi();
		}
		foreach (AttackResInfo item in result.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
		{
			if (bJlgQgfPulI(item.OffenseId) && kt8gQWTTuk7.Add("attack/" + JsonSerializer.Serialize(item)))
			{
				fqxgQIDVkRT.Add(new Entry(item));
			}
		}
		l4AgQMtbqhs();
		foreach (Pet item2 in TOHgQiRy2qt.Keys.Where((Pet P_0) => WasTerminated(P_0.XtFEaTqWTRf(), P_0.OtyEafRSu9h())))
		{
			trace?.Invoke($"dessert-guard terminated round={pvsgQvI5IwC} side={item2.XtFEaTqWTRf()} index={item2.OtyEafRSu9h()} reason=sweetness20");
		}
	}

	private void l4AgQMtbqhs()
	{
		CallbackScope39_0 P_ = new CallbackScope39_0
		{
			uNoEVzCCJHZ = this,
			DBQEVA1HHSB = idRgQFXKGMN.ToDictionary((KeyValuePair<Pet, HashSet<Plan>> p) => p.Key, (KeyValuePair<Pet, HashSet<Plan>> p) => p.Value.ToHashSet()),
			qQsElb2GUS1 = new Dictionary<uint, byte>(umxgQnJUi2Z)
		};
		Dictionary<Pet, byte[]> dictionary = V4DgQ3srHCc.ToDictionary((KeyValuePair<Pet, byte[]> p) => p.Key, (KeyValuePair<Pet, byte[]> p) => (byte[])p.Value.Clone());
		P_.OO7ElycrI8e = new HashSet<Pet>();
		P_.M0LEVfTFbd0 = new Dictionary<Pet, GuardSettlementFlags>();
		P_.Xn4ElgXIsmb = new Dictionary<uint, Choice>();
		HashSet<Head> hashSet = new HashSet<Head>();
		Dictionary<Head, int> dictionary2 = new Dictionary<Head, int>();
		P_.vNqEV1V4aYs = aIxgQlMVhUG.ToHashSet();
		using (IEnumerator<AttackResInfo> enumerator = (from e in fqxgQIDVkRT
			where e.DgLE3w2Riji() != null
			select e.DgLE3w2Riji()).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				CallbackScope39_1 CS_0024_003C_003E8__locals29 = new CallbackScope39_1();
				CS_0024_003C_003E8__locals29.wLgEl06c87l = enumerator.Current;
				Pet pet = new Pet(CS_0024_003C_003E8__locals29.wLgEl06c87l.OffenseId, CS_0024_003C_003E8__locals29.wLgEl06c87l.OffenseIndex);
				Head key = new Head(pet, CS_0024_003C_003E8__locals29.wLgEl06c87l.SkillType, CS_0024_003C_003E8__locals29.wLgEl06c87l.SkillId);
				foreach (AttackAffect item in CS_0024_003C_003E8__locals29.wLgEl06c87l.AttackAffects.Where((AttackAffect af) => af.IsPp && af.PpVar.Length >= 4))
				{
					Pet pet2 = new Pet(item.Id, item.Index);
					if (!bJlgQgfPulI(pet2.XtFEaTqWTRf()))
					{
						continue;
					}
					SpiritState spiritState = DwIgQ0V2J6A(pet2);
					if (spiritState != null)
					{
						int num = Array.FindIndex(spiritState.SkillIds, (ushort id) => id == CS_0024_003C_003E8__locals29.wLgEl06c87l.SkillId);
						if (pet2 == pet && CS_0024_003C_003E8__locals29.wLgEl06c87l.SkillType == 1 && num >= 0 && dictionary.TryGetValue(pet, out var value) && num < value.Length && item.PpVar[num] < value[num])
						{
							dictionary2[key] = dictionary2.GetValueOrDefault(key) + 1;
						}
						dictionary[pet2] = (byte[])item.PpVar.Clone();
					}
				}
			}
		}
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(TNIgQeH7vtw.MyUin, TNIgQeH7vtw.MySpirits),
			(TNIgQeH7vtw.RivalUin, TNIgQeH7vtw.RivalSpirits)
		};
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			(uint, List<SpiritState>) tuple = array[num2];
			var (p_, _) = tuple;
			foreach (SpiritState item2 in tuple.Item2.Where(delegate(SpiritState sp)
			{
				if (qh8gQEJLJtt(sp) && sp.Id != 0)
				{
					int index = sp.Index;
					if (index >= 1)
					{
						return index <= 6;
					}
					return false;
				}
				return false;
			}))
			{
				vfqgQO3gxgb(new Pet(p_, (byte)item2.Index), ref P_);
			}
		}
		foreach (Entry item3 in fqxgQIDVkRT)
		{
			ReplaceSpirit replaceSpirit = item3.Xq0E3X5Jym5();
			AttackResInfo attackResInfo;
			Pet pet3;
			Head head;
			bool flag3;
			bool flag4;
			byte skillType;
			bool flag;
			if (replaceSpirit == null)
			{
				attackResInfo = item3.DgLE3w2Riji();
				if (attackResInfo == null)
				{
					continue;
				}
				pet3 = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				SpiritState spiritState2 = DwIgQ0V2J6A(pet3);
				if (spiritState2 == null || spiritState2.Id == 0)
				{
					continue;
				}
				flag = P_.DBQEVA1HHSB.ContainsKey(pet3) || qh8gQEJLJtt(DwIgQ0V2J6A(pet3));
				if (!flag)
				{
					uint skillId = attackResInfo.SkillId;
					bool flag2 = skillId - 3761 <= 1;
					flag = flag2;
				}
				if (flag)
				{
					vfqgQO3gxgb(pet3, ref P_);
				}
				head = new Head(pet3, attackResInfo.SkillType, attackResInfo.SkillId);
				flag3 = ev4gQ6VAZNE(attackResInfo);
				flag4 = dictionary2.ContainsKey(head);
				if (attackResInfo.SkillType == 2)
				{
					uint skillId = attackResInfo.SkillId;
					if (skillId >= 1 && skillId <= 6)
					{
						qRFgQJ85uKW(attackResInfo.OffenseId, (byte)attackResInfo.SkillId, P_2: true, ref P_);
						goto IL_0836;
					}
				}
				skillType = attackResInfo.SkillType;
				int num3 = ((skillType >= 1 && skillType <= 4) ? 1 : 0);
				if ((num3 & (flag3 ? 1 : 0)) != 0 && !P_.OO7ElycrI8e.Contains(pet3))
				{
					qRFgQJ85uKW(attackResInfo.OffenseId, attackResInfo.OffenseIndex, P_2: false, ref P_);
					if (bJlgQgfPulI(attackResInfo.DefenseId))
					{
						qRFgQJ85uKW(attackResInfo.DefenseId, attackResInfo.DefenseIndex, P_2: false, ref P_);
					}
				}
				goto IL_0836;
			}
			qRFgQJ85uKW(replaceSpirit.Id, replaceSpirit.NewIndex, P_2: true, ref P_);
			continue;
			IL_0836:
			if ((P_.qQsElb2GUS1.GetValueOrDefault(pet3.XtFEaTqWTRf()) != pet3.OtyEafRSu9h() || P_.OO7ElycrI8e.Contains(pet3)) && attackResInfo.SkillType != 2)
			{
				continue;
			}
			skillType = attackResInfo.SkillType;
			if (skillType >= 1 && skillType <= 4 && (attackResInfo.SkillType != 1 || flag3) && hashSet.Add(head))
			{
				YbNgQdSTYFH(attackResInfo.OffenseId, (attackResInfo.SkillType == 1 && l5agQoO1IOL(attackResInfo, P_.DBQEVA1HHSB) && !flag4) ? new Choice(0, 0u, P_2: true) : new Choice(attackResInfo.SkillType, attackResInfo.SkillId), ref P_);
			}
			if (attackResInfo.SkillType == 1 && attackResInfo.SkillId == 3761)
			{
				YdGgQDa5pEp(pet3, ref P_).tDeE3kgnPsC = true;
			}
			skillType = attackResInfo.SkillType;
			flag = ((skillType == 1 || skillType == 5) ? true : false);
			if (flag && attackResInfo.SkillId == 3762)
			{
				YdGgQDa5pEp(pet3, ref P_).qeeE3TVl2BE = true;
				uint num4 = xjxgQHIPr2q(pet3.XtFEaTqWTRf());
				Pet pet4 = new Pet(num4, P_.qQsElb2GUS1.GetValueOrDefault(num4));
				SpiritState spiritState3 = DwIgQ0V2J6A(pet4);
				if (spiritState3 != null && spiritState3.Id != 0)
				{
					if (P_.DBQEVA1HHSB.ContainsKey(pet4) || qh8gQEJLJtt(spiritState3))
					{
						vfqgQO3gxgb(pet4, ref P_);
						YdGgQDa5pEp(pet4, ref P_).IEwE3AbDk17 = true;
					}
					P_.vNqEV1V4aYs.Remove(pet4);
				}
			}
			skillType = attackResInfo.SkillType;
			flag = ((skillType == 1 || skillType == 5) ? true : false);
			if (flag && flag3 && !attackResInfo.IsMiss && attackResInfo.SkillId == 3761)
			{
				GuardSettlementFlags guardSettlementFlags = YdGgQDa5pEp(pet3, ref P_);
				guardSettlementFlags.JtiE3pkyll9 |= attackResInfo.SkillType == 1;
				guardSettlementFlags.BjSE3spJ9tm |= attackResInfo.SkillType == 5;
				guardSettlementFlags.T3OE31ju6dX = Math.Max(guardSettlementFlags.T3OE31ju6dX, dictionary2.GetValueOrDefault(head));
			}
		}
		Pet[] array2 = P_.DBQEVA1HHSB.Keys.ToArray();
		for (int num5 = 0; num5 < array2.Length; num5++)
		{
			Pet key2 = array2[num5];
			CallbackScope39_2 CS_0024_003C_003E8__locals30 = new CallbackScope39_2();
			if (P_.qQsElb2GUS1.GetValueOrDefault(key2.XtFEaTqWTRf()) != key2.OtyEafRSu9h())
			{
				continue;
			}
			P_.M0LEVfTFbd0.TryGetValue(key2, out CS_0024_003C_003E8__locals30.SeyElKh9XlQ);
			GuardSettlementFlags guardSettlementFlags2 = CS_0024_003C_003E8__locals30.SeyElKh9XlQ;
			if (guardSettlementFlags2 == null || guardSettlementFlags2.T3OE31ju6dX <= 1)
			{
				HashSet<Plan> hashSet2 = P_.DBQEVA1HHSB[key2];
				Choice value2;
				bool flag5 = CS_0024_003C_003E8__locals30.SeyElKh9XlQ != null && CS_0024_003C_003E8__locals30.SeyElKh9XlQ.JtiE3pkyll9 && CS_0024_003C_003E8__locals30.SeyElKh9XlQ.T3OE31ju6dX == 0 && P_.Xn4ElgXIsmb.TryGetValue(key2.XtFEaTqWTRf(), out value2) && !value2.w5eEVum3C75() && value2.j5WEVH8PtSp() != 3761;
				if (CS_0024_003C_003E8__locals30.SeyElKh9XlQ == null || !CS_0024_003C_003E8__locals30.SeyElKh9XlQ.JtiE3pkyll9 || flag5)
				{
					if (CS_0024_003C_003E8__locals30.SeyElKh9XlQ == null || !CS_0024_003C_003E8__locals30.SeyElKh9XlQ.tDeE3kgnPsC || CS_0024_003C_003E8__locals30.SeyElKh9XlQ.JtiE3pkyll9)
					{
						if (CS_0024_003C_003E8__locals30.SeyElKh9XlQ != null && CS_0024_003C_003E8__locals30.SeyElKh9XlQ.BjSE3spJ9tm && hashSet2.All((Plan p) => p.APZE3MwgZVg() == 0))
						{
							hashSet2 = ia9gQK8aUNE();
						}
					}
					else
					{
						hashSet2 = hashSet2.Concat(hashSet2.Select(delegate(Plan p)
						{
							Plan result = p;
							result.G25E3SxqkR5(7);
							result.tG1E3rLYEgS(P_0: false);
							result.mjAE38uHyVS(P_0: true);
							return result;
						})).ToHashSet();
					}
				}
				else
				{
					hashSet2 = hashSet2.SelectMany(delegate(Plan p)
					{
						Plan plan;
						if (p.VgiE3LqnRFR() && CS_0024_003C_003E8__locals30.SeyElKh9XlQ.T3OE31ju6dX == 0)
						{
							Plan[] array3 = new Plan[2]
							{
								p,
								default(Plan)
							};
							plan = p;
							plan.G25E3SxqkR5(7);
							plan.tG1E3rLYEgS(P_0: false);
							plan.mjAE38uHyVS(P_0: true);
							array3[1] = plan;
							return array3;
						}
						Plan[] array4 = new Plan[1];
						plan = p;
						plan.G25E3SxqkR5(7);
						plan.tG1E3rLYEgS(P_0: false);
						plan.mjAE38uHyVS(P_0: true);
						array4[0] = plan;
						return array4;
					}).ToHashSet();
				}
				bool flag6 = ((CS_0024_003C_003E8__locals30.SeyElKh9XlQ != null && (CS_0024_003C_003E8__locals30.SeyElKh9XlQ.JtiE3pkyll9 || CS_0024_003C_003E8__locals30.SeyElKh9XlQ.BjSE3spJ9tm)) ? true : false);
				bool p_2 = flag6;
				int[] p_3 = MqdgQSbGnXW(key2.XtFEaTqWTRf(), P_.Xn4ElgXIsmb);
				HashSet<Plan> hashSet3 = md8gQxpKYYj(hashSet2, p_3, p_2);
				if (CS_0024_003C_003E8__locals30.SeyElKh9XlQ != null && CS_0024_003C_003E8__locals30.SeyElKh9XlQ.qeeE3TVl2BE && CS_0024_003C_003E8__locals30.SeyElKh9XlQ.IEwE3AbDk17)
				{
					hashSet3 = DGhgQcvNZwc(grKgQrNLAaT(hashSet3));
					hashSet3.UnionWith(grKgQrNLAaT(DGhgQcvNZwc(md8gQxpKYYj(hashSet2, p_3, p_2))));
					hashSet3.UnionWith(md8gQxpKYYj(DGhgQcvNZwc(grKgQrNLAaT(hashSet2)), p_3, p_2));
					hashSet3.UnionWith(md8gQxpKYYj(grKgQrNLAaT(DGhgQcvNZwc(hashSet2)), p_3, p_2));
					hashSet3.UnionWith(DGhgQcvNZwc(md8gQxpKYYj(grKgQrNLAaT(hashSet2), p_3, p_2)));
					hashSet3.UnionWith(grKgQrNLAaT(md8gQxpKYYj(DGhgQcvNZwc(hashSet2), p_3, p_2)));
				}
				else
				{
					GuardSettlementFlags guardSettlementFlags3 = CS_0024_003C_003E8__locals30.SeyElKh9XlQ;
					if (guardSettlementFlags3 != null && guardSettlementFlags3.qeeE3TVl2BE)
					{
						hashSet3 = DGhgQcvNZwc(hashSet3);
						hashSet3.UnionWith(md8gQxpKYYj(DGhgQcvNZwc(hashSet2), p_3, p_2));
					}
					else
					{
						GuardSettlementFlags guardSettlementFlags4 = CS_0024_003C_003E8__locals30.SeyElKh9XlQ;
						if (guardSettlementFlags4 != null && guardSettlementFlags4.IEwE3AbDk17)
						{
							hashSet3 = grKgQrNLAaT(hashSet3);
							hashSet3.UnionWith(md8gQxpKYYj(grKgQrNLAaT(hashSet2), p_3, p_2));
						}
					}
				}
				P_.DBQEVA1HHSB[key2] = hashSet3;
			}
			else
			{
				P_.DBQEVA1HHSB[key2] = ia9gQK8aUNE();
			}
		}
		TOHgQiRy2qt.Clear();
		foreach (KeyValuePair<Pet, HashSet<Plan>> item4 in P_.DBQEVA1HHSB)
		{
			TOHgQiRy2qt[item4.Key] = item4.Value;
		}
		HXegQ7bFWpg.Clear();
		foreach (KeyValuePair<uint, byte> item5 in P_.qQsElb2GUS1)
		{
			HXegQ7bFWpg[item5.Key] = item5.Value;
		}
		fTZgQaqSDoG.Clear();
		foreach (KeyValuePair<Pet, byte[]> item6 in dictionary)
		{
			fTZgQaqSDoG[item6.Key] = item6.Value;
		}
		XeYgQVWxxhy.Clear();
		XeYgQVWxxhy.UnionWith(P_.vNqEV1V4aYs);
	}

	private int[] MqdgQSbGnXW(uint P_0, Dictionary<uint, Choice> P_1)
	{
		CallbackScope40_0 CS_0024_003C_003E8__locals4 = new CallbackScope40_0();
		CombatSkill combatSkill;
		CombatSkill combatSkill2;
		object obj;
		if (P_1.TryGetValue(P_0, out var value) && P_1.TryGetValue(xjxgQHIPr2q(P_0), out var value2) && !value.w5eEVum3C75() && !value2.w5eEVum3C75())
		{
			if (value.Type != 1 || value2.Type != 1)
			{
				return new int[1] { 2 };
			}
			combatSkill = b2FgQqK156G?.Skill(value.j5WEVH8PtSp());
			combatSkill2 = b2FgQqK156G?.Skill(value2.j5WEVH8PtSp());
			if (combatSkill != null)
			{
				int damageType = combatSkill.DamageType;
				if (damageType >= 1 && damageType <= 3 && combatSkill2 != null)
				{
					damageType = combatSkill2.DamageType;
					if (damageType >= 1 && damageType <= 3)
					{
						obj = new int[1] { (combatSkill.DamageType == combatSkill2.DamageType) ? 1 : 0 };
						goto IL_0150;
					}
				}
			}
			obj = new int[2] { 0, 1 };
			goto IL_0150;
		}
		return new int[3] { 2, 3, 4 };
		IL_0150:
		int[] source = (int[])obj;
		CS_0024_003C_003E8__locals4.mVcElGb1ymj = ((combatSkill != null && combatSkill2 != null) ? new int[1] { (combatSkill.Speed == combatSkill2.Speed) ? 1 : 0 } : new int[2] { 0, 1 });
		return source.SelectMany(delegate(int type)
		{
			CallbackScope40_1 CS_0024_003C_003E8__locals5 = new CallbackScope40_1();
			CS_0024_003C_003E8__locals5.MSBElowEJVN = type;
			return CS_0024_003C_003E8__locals4.mVcElGb1ymj.Select((int speed) => 2 + CS_0024_003C_003E8__locals5.MSBElowEJVN + speed);
		}).Distinct().ToArray();
	}

	private static HashSet<Plan> md8gQxpKYYj(HashSet<Plan> P_0, int[] P_1, bool P_2)
	{
		HashSet<Plan> hashSet = new HashSet<Plan>();
		foreach (Plan item2 in P_0)
		{
			if (!P_2 || item2.APZE3MwgZVg() == 0 || item2.H4FE3GC5dL7() >= 2)
			{
				hashSet.Add(item2);
			}
			if (item2.APZE3MwgZVg() == 0 || item2.H4FE3GC5dL7() >= 2)
			{
				continue;
			}
			foreach (int num in P_1)
			{
				int num2 = item2.vDvE3ud23sh() + num;
				Plan item;
				if (num2 < 20)
				{
					Plan plan = item2;
					plan.SiNE3KHnS9w((byte)num2);
					plan.tG1E3rLYEgS(P_0: false);
					item = plan;
				}
				else
				{
					item = new Plan(0, (byte)(item2.H4FE3GC5dL7() + 1), 0, P_3: true, P_4: true);
				}
				hashSet.Add(item);
			}
		}
		return hashSet;
	}

	private static HashSet<Plan> DGhgQcvNZwc(HashSet<Plan> P_0)
	{
		HashSet<Plan> hashSet = P_0.ToHashSet();
		foreach (Plan item2 in P_0)
		{
			for (byte b = 0; b < item2.H4FE3GC5dL7(); b++)
			{
				Plan item = item2;
				item.EqaE36XfNPJ(b);
				hashSet.Add(item);
			}
		}
		return hashSet;
	}

	private static HashSet<Plan> grKgQrNLAaT(HashSet<Plan> P_0)
	{
		HashSet<Plan> hashSet = P_0.ToHashSet();
		foreach (Plan item2 in P_0)
		{
			Plan item = item2;
			item.EqaE36XfNPJ((byte)Math.Min(2, item2.H4FE3GC5dL7() + 1));
			hashSet.Add(item);
		}
		return hashSet;
	}

	public bool WasTerminated(uint uid, int index, uint skill = 3761u)
	{
		HashSet<Plan> value = null;
		if (skill == 3761 && index >= 1 && index <= 6 && pvsgQvI5IwC >= TNIgQeH7vtw.Round && TOHgQiRy2qt.TryGetValue(new Pet(uid, (byte)index), out value) && value.Count > 0)
		{
			return value.All((Plan p) => p.SQaE3c72sw1());
		}
		return false;
	}

	internal int[] VYvgQ5nOdiS(uint P_0, byte P_1)
	{
		if (!TOHgQiRy2qt.TryGetValue(new Pet(P_0, P_1), out var value))
		{
			return Array.Empty<int>();
		}
		return ((IEnumerable<Plan>)value).Select((Func<Plan, int>)((Plan p) => p.vDvE3ud23sh())).Distinct().Order()
			.ToArray();
	}

	internal int[] BcrgQLuWpnI(uint P_0, byte P_1)
	{
		if (!TOHgQiRy2qt.TryGetValue(new Pet(P_0, P_1), out var value))
		{
			return Array.Empty<int>();
		}
		return ((IEnumerable<Plan>)value).Select((Func<Plan, int>)((Plan p) => p.H4FE3GC5dL7())).Distinct().Order()
			.ToArray();
	}

	[SpecialName]
	internal int lBrgQYI9Qmn()
	{
		return TOHgQiRy2qt.Count;
	}

	[CompilerGenerated]
	private bool Y9HgQ8C27SS(Pet P_0)
	{
		return WasTerminated(P_0.XtFEaTqWTRf(), P_0.OtyEafRSu9h());
	}

	[CompilerGenerated]
	private void vfqgQO3gxgb(Pet P_0, ref CallbackScope39_0 P_1)
	{
		if (!P_1.DBQEVA1HHSB.ContainsKey(P_0))
		{
			P_1.DBQEVA1HHSB[P_0] = (P_1.vNqEV1V4aYs.Contains(P_0) ? hUkgQuC3gMp() : ia9gQK8aUNE());
		}
	}

	[CompilerGenerated]
	private GuardSettlementFlags YdGgQDa5pEp(Pet P_0, ref CallbackScope39_0 P_1)
	{
		if (!P_1.M0LEVfTFbd0.TryGetValue(P_0, out var value))
		{
			return P_1.M0LEVfTFbd0[P_0] = new GuardSettlementFlags();
		}
		return value;
	}

	[CompilerGenerated]
	private void qRFgQJ85uKW(uint P_0, byte P_1, bool P_2, ref CallbackScope39_0 P_3)
	{
		Pet pet = new Pet(P_0, P_1);
		bool flag = !bJlgQgfPulI(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = DwIgQ0V2J6A(pet);
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = P_3.qQsElb2GUS1.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1 || (!P_2 && P_3.OO7ElycrI8e.Contains(pet)))
		{
			return;
		}
		if (valueOrDefault != 0)
		{
			Pet pet2 = new Pet(P_0, valueOrDefault);
			if (P_3.DBQEVA1HHSB.ContainsKey(pet2))
			{
				P_3.DBQEVA1HHSB[pet2] = hUkgQuC3gMp();
			}
			P_3.vNqEV1V4aYs.Add(pet2);
			P_3.M0LEVfTFbd0.Remove(pet2);
			P_3.OO7ElycrI8e.Add(pet2);
		}
		P_3.qQsElb2GUS1[P_0] = P_1;
		if (!P_3.DBQEVA1HHSB.ContainsKey(pet))
		{
			SpiritState spiritState2 = DwIgQ0V2J6A(pet);
			if (spiritState2 == null || !qh8gQEJLJtt(spiritState2))
			{
				goto IL_0161;
			}
		}
		P_3.DBQEVA1HHSB[pet] = hUkgQuC3gMp();
		goto IL_0161;
		IL_0161:
		P_3.vNqEV1V4aYs.Add(pet);
		P_3.M0LEVfTFbd0.Remove(pet);
		P_3.OO7ElycrI8e.Remove(pet);
	}

	[CompilerGenerated]
	private void YbNgQdSTYFH(uint P_0, Choice P_1, ref CallbackScope39_0 P_2)
	{
		if (!P_2.Xn4ElgXIsmb.TryGetValue(P_0, out var value))
		{
			P_2.Xn4ElgXIsmb[P_0] = P_1;
		}
		else
		{
			if (value.ubkEVGltMyl() || P_1.w5eEVum3C75())
			{
				return;
			}
			if (!value.w5eEVum3C75())
			{
				if (value != P_1)
				{
					P_2.Xn4ElgXIsmb[P_0] = new Choice(0, 0u, P_2: true, P_3: true);
				}
			}
			else
			{
				P_2.Xn4ElgXIsmb[P_0] = P_1;
			}
		}
	}

	static DessertGuardMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
