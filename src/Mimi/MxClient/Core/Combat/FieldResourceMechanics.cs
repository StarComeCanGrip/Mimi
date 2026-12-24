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

public sealed class FieldResourceMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint zmPEvElSidu = P_0;

		[CompilerGenerated]
		private byte vSrEvu9jpAr = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint OujEqzMTvJK()
		{
			return zmPEvElSidu;
		}

		[SpecialName]
		[CompilerGenerated]
		public void T7nEvbpyH6P(uint P_0)
		{
			zmPEvElSidu = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte j85EvgpAhT5()
		{
			return vSrEvu9jpAr;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tMoEvHFPtnV(byte P_0)
		{
			vSrEvu9jpAr = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (ARlEq1quXwi(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool ARlEq1quXwi(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(OujEqzMTvJK().ToString());
			P_0.Append(", Index = ");
			P_0.Append(j85EvgpAhT5().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(zmPEvElSidu) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(vSrEvu9jpAr);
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
			if (EqualityComparer<uint>.Default.Equals(zmPEvElSidu, P_0.zmPEvElSidu))
			{
				return EqualityComparer<byte>.Default.Equals(vSrEvu9jpAr, P_0.vSrEvu9jpAr);
			}
			return false;
		}

		[CompilerGenerated]
		public void jGhEqf4laOx(out uint P_0, out byte P_1)
		{
			P_0 = OujEqzMTvJK();
			P_1 = j85EvgpAhT5();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Head : IEquatable<Head>
	{
		[CompilerGenerated]
		private uint wo7EvDewN07;

		[CompilerGenerated]
		private byte u6nEvJm8pNQ;

		[CompilerGenerated]
		private readonly byte YlxEvdxJbEA;

		[CompilerGenerated]
		private uint br3EvYJehCD;

		public byte Type
		{
			[CompilerGenerated]
			get
			{
				return YlxEvdxJbEA;
			}
			[CompilerGenerated]
			init
			{
				YlxEvdxJbEA = value;
			}
		}

		public Head(uint P_0, byte P_1, byte P_2, uint P_3)
		{
			wo7EvDewN07 = P_0;
			u6nEvJm8pNQ = P_1;
			YlxEvdxJbEA = P_2;
			br3EvYJehCD = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint WHfEv6tWYsn()
		{
			return wo7EvDewN07;
		}

		[SpecialName]
		[CompilerGenerated]
		public void BoSEvojlxRw(uint P_0)
		{
			wo7EvDewN07 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte bdJEvS78aoK()
		{
			return u6nEvJm8pNQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void BvvEvxOJWpL(byte P_0)
		{
			u6nEvJm8pNQ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint BZJEvLAjEal()
		{
			return br3EvYJehCD;
		}

		[SpecialName]
		[CompilerGenerated]
		public void woaEv8T410l(uint P_0)
		{
			br3EvYJehCD = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Head");
			stringBuilder.Append(" { ");
			if (HE0EvPw8Is2(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool HE0EvPw8Is2(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(WHfEv6tWYsn().ToString());
			P_0.Append(", Index = ");
			P_0.Append(bdJEvS78aoK().ToString());
			P_0.Append(", Type = ");
			P_0.Append(Type.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(BZJEvLAjEal().ToString());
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
			return ((EqualityComparer<uint>.Default.GetHashCode(wo7EvDewN07) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(u6nEvJm8pNQ)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(YlxEvdxJbEA)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(br3EvYJehCD);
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
			if (EqualityComparer<uint>.Default.Equals(wo7EvDewN07, P_0.wo7EvDewN07) && EqualityComparer<byte>.Default.Equals(u6nEvJm8pNQ, P_0.u6nEvJm8pNQ) && EqualityComparer<byte>.Default.Equals(YlxEvdxJbEA, P_0.YlxEvdxJbEA))
			{
				return EqualityComparer<uint>.Default.Equals(br3EvYJehCD, P_0.br3EvYJehCD);
			}
			return false;
		}

		[CompilerGenerated]
		public void kWVEvGLHyGM(out uint P_0, out byte P_1, out byte P_2, out uint P_3)
		{
			P_0 = WHfEv6tWYsn();
			P_1 = bdJEvS78aoK();
			P_2 = Type;
			P_3 = BZJEvLAjEal();
		}

		static Head()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ResourceCounterState
	{
		public int hjGEveus36O;

		public int m9TEviptYQy;

		public long XryEvFg5pet;

		public long? C1qEv7yWF3v;

		public uint kY0EvnGNkHj;

		public (uint, int, bool)? rtHEvawJqdd;

		public bool to4Ev3FHmRJ;

		public uint wUgEvVs3oBf;

		public ResourceEffectObservation? N3XEvlwu62t;

		public int kBCEvI0flTi;

		public int mNdEvWlFjAj;

		public int edTEvqJ2Uul;

		public bool tr5Evv01DTH;

		public bool ChwEvB0tgxA;

		public bool mUDEvjTA3os;

		public bool KpQEvZ7YYo3;

		public bool E49EvUN1kEA;

		public string qdiEvmGfxcl;

		public ResourceCounterState()
		{
			C1qEv7yWF3v = 0L;
			qdiEvmGfxcl = "";
		}

		static ResourceCounterState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private enum ResourceObservationKind
	{

	}

	public sealed class Readout : IEquatable<Readout>
	{

		[CompilerGenerated]
		private Type fbAEvh9D3sM
		{
			[CompilerGenerated]
			get
			{
				return typeof(Readout);
			}
		}

		public int Min { get; init; }

		public int Max { get; init; }

		public long WheelMin { get; init; }

		public long? WheelMax { get; init; }

		public Readout(int Min, int Max, long WheelMin, long? WheelMax)
		{
			this.Min = Min;
			this.Max = Max;
			this.WheelMin = WheelMin;
			this.WheelMax = WheelMax;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Readout");
			stringBuilder.Append(" { ");
			if (WQgEvwClEl3(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool WQgEvwClEl3(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Min = ");
			P_0.Append(Min.ToString());
			P_0.Append(", Max = ");
			P_0.Append(Max.ToString());
			P_0.Append(", WheelMin = ");
			P_0.Append(WheelMin.ToString());
			P_0.Append(", WheelMax = ");
			P_0.Append(WheelMax.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Readout? left, Readout? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Readout? left, Readout? right)
		{
			if ((object)left == right)
			{
				return true;
			}
			return left?.Equals(right) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Type>.Default.GetHashCode(fbAEvh9D3sM) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Min)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Max)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.WheelMin)) * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(this.WheelMax);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Readout);
		}

		[CompilerGenerated]
		public bool Equals(Readout? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && fbAEvh9D3sM == other.fbAEvh9D3sM && EqualityComparer<int>.Default.Equals(this.Min, other.Min) && EqualityComparer<int>.Default.Equals(this.Max, other.Max) && EqualityComparer<long>.Default.Equals(this.WheelMin, other.WheelMin))
				{
					return EqualityComparer<long?>.Default.Equals(this.WheelMax, other.WheelMax);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private Readout(Readout original)
		{
			this.Min = original.Min;
			this.Max = original.Max;
			this.WheelMin = original.WheelMin;
			this.WheelMax = original.WheelMax;
		}

		[CompilerGenerated]
		public void Deconstruct(out int Min, out int Max, out long WheelMin, out long? WheelMax)
		{
			Min = this.Min;
			Max = this.Max;
			WheelMin = this.WheelMin;
			WheelMax = this.WheelMax;
		}

		static Readout()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ResourceEffectObservation
	{
		public int gaXEvkn4tnn;

		public int nmTEvpAfaOu;

		public bool UN9EvsVCp3D;

		public bool W8ZEvT3oQyN;

		public AttackAffect? W4pEvA3m9Q6;

		public int VV3Ev1G0XVr;

		public void de8Ev9Mtstc()
		{
			if (!UN9EvsVCp3D)
			{
				UN9EvsVCp3D = true;
				gaXEvkn4tnn = ((!W8ZEvT3oQyN) ? 3 : 0);
				nmTEvpAfaOu = 3;
			}
		}

		static ResourceEffectObservation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ResourceRoundState
	{
		public uint FtuEBbS4kio;

		public uint uNoEBy3QKv6;

		public uint vc5EBgoFtTs;

		public readonly HashSet<byte> oR8EBHRiqO7;

		public readonly HashSet<(Pet, uint, byte)> cnsEB0QRUoj;

		public void DlrEvz7pwNQ(SpiritState P_0)
		{
			cnsEB0QRUoj.Clear();
			oR8EBHRiqO7.Clear();
			foreach (BuffInfo buff in P_0.Buffs)
			{
				if (BuffNames.Status(buff.Id).Length != 0)
				{
					oR8EBHRiqO7.Add(buff.Id);
				}
			}
		}

		public ResourceRoundState()
		{
			oR8EBHRiqO7 = new HashSet<byte>();
			cnsEB0QRUoj = new HashSet<(Pet, uint, byte)>();
		}

		static ResourceRoundState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope37_0
	{
		public Pet oTYEB1Yb2om;

		static CallbackScope37_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope41_0
	{
		public AttackResInfo AaSEjyJhjrk;

		static CallbackScope41_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope42_0
	{
		public Pet OlCEjH2iLPY;

		public int dc4Ej0wbY6O;

		public byte[] o7TEjE8EELI;

		static CallbackScope42_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope45_0
	{
		public FieldResourceMechanics Ud5Ej6xtFgL;

		public FightResult oTsEjoEN6aQ;

		internal bool wXuEjupQ9hN(AttackResInfo action)
		{
			CallbackScope45_1 CS_0024_003C_003E8__locals10 = new CallbackScope45_1();
			CS_0024_003C_003E8__locals10.PtXEjS1tRYE = action;
			if (CS_0024_003C_003E8__locals10.PtXEjS1tRYE != null && CS_0024_003C_003E8__locals10.PtXEjS1tRYE.IsHurt && !CS_0024_003C_003E8__locals10.PtXEjS1tRYE.IsMiss)
			{
				List<AttackAffect> attackAffects = CS_0024_003C_003E8__locals10.PtXEjS1tRYE.AttackAffects;
				if (attackAffects != null && attackAffects.Count == 0 && Ud5Ej6xtFgL.gJeg99h3KTJ.GetValueOrDefault(CS_0024_003C_003E8__locals10.PtXEjS1tRYE.OffenseId) == CS_0024_003C_003E8__locals10.PtXEjS1tRYE.OffenseIndex && !ContinuationDefinitionCatalog.ApTgtvAYRix.ContainsKey(CS_0024_003C_003E8__locals10.PtXEjS1tRYE.SkillId))
				{
					return !oTsEjoEN6aQ.Blocks.Any(delegate(FightBlock b)
					{
						if (!(b.Value is AttackResInfo attackResInfo) || attackResInfo == CS_0024_003C_003E8__locals10.PtXEjS1tRYE || attackResInfo.OffenseId != CS_0024_003C_003E8__locals10.PtXEjS1tRYE.OffenseId)
						{
							return false;
						}
						byte skillType = attackResInfo.SkillType;
						return skillType >= 1 && skillType <= 4;
					});
				}
			}
			return false;
		}

		internal bool indEjKXGgbS(AttackResInfo a)
		{
			if (a.OffenseId == Ud5Ej6xtFgL.CeUg9NCGVlc.MyUin)
			{
				SpiritState spiritState = Ud5Ej6xtFgL.CQfg9MZpeg6(new Pet(a.OffenseId, a.OffenseIndex));
				if (spiritState != null && spiritState.Id == 3081)
				{
					return Ud5Ej6xtFgL.CeUg9NCGVlc.GetActionRequestTracker().HasMatchingAck(Ud5Ej6xtFgL.yaugkbdPdyV, a.OffenseIndex, a.SkillId);
				}
			}
			return false;
		}

		internal bool VrXEjP7xMAl(AttackResInfo a)
		{
			if (a.SkillType == 1 && a.OffenseId == Ud5Ej6xtFgL.CeUg9NCGVlc.MyUin)
			{
				SpiritState spiritState = Ud5Ej6xtFgL.CQfg9MZpeg6(new Pet(a.OffenseId, a.OffenseIndex));
				if (spiritState != null && spiritState.Id == 3081)
				{
					return Ud5Ej6xtFgL.CeUg9NCGVlc.GetActionRequestTracker().HasDifferentAck(Ud5Ej6xtFgL.yaugkbdPdyV, a.OffenseIndex, a.SkillId);
				}
			}
			return false;
		}

		static CallbackScope45_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope45_1
	{
		public AttackResInfo PtXEjS1tRYE;

		static CallbackScope45_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope45_2
	{
		public Pet PDNEjcFUZgD;

		static CallbackScope45_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope47_0
	{
		public FieldResourceMechanics yhxEjL1EmOX;

		public Pet sFnEj8HBSwl;

		static CallbackScope47_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope48_0
	{
		public AttackAffect RpAEjJTvSpV;

		public Pet IIcEjdRcjKd;

		static CallbackScope48_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope49_0
	{
		public Pet FisEjFIr9cO;

		public AttackResInfo fKAEj7xIALc;

		public AttackAffect NLDEjnq4O6A;

		static CallbackScope49_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope52_0
	{
		public AttackAffect Ef3EjlJ3w1r;

		public Pet V14EjIObEqs;

		public AttackResInfo LWAEjWiYCrY;

		public int NTfEjqiOsLv;

		public int c7KEjvMq8bQ;

		static CallbackScope52_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_0
	{
		public Pet Vb6EjtmtENq;

		public AttackResInfo OrVEjw6U50g;

		public string c18EjCEiQBB;

		static CallbackScope55_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope59_0
	{
		public AttackResInfo F4cEjNtgdy8;

		public Pet A67Ej2q9VYP;

		static CallbackScope59_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope73_0
	{
		public AttackResInfo tLyEjpjqYfG;

		public Pet qfIEjs2l5V8;

		static CallbackScope73_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope74_0
	{
		public Pet QCiEjAF5Wto;

		static CallbackScope74_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope81_0
	{
		public AttackAffect KLSEjz7BmCP;

		public Pet JeFEZb20OFl;

		static CallbackScope81_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope92_0
	{
		public Pet FcdEZgJ6gx8;

		static CallbackScope92_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope93_0
	{
		public Pet myvEZKHZDJk;

		public Pet G4XEZPDu2lq;

		public int vt3EZGcZnNl;

		public AttackAffect[] e85EZ6N8Opm;

		static CallbackScope93_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope94_0
	{
		public Pet jkUEZMX3M8h;

		static CallbackScope94_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel CeUg9NCGVlc;

	public const uint Fox = 3081u;

	public const uint Deer = 3018u;

	public const uint Rabbit = 3317u;

	public const string FoxKey = "field-resource/fox";

	public const string DeerKey = "field-resource/deer";

	public const string RabbitKey = "field-resource/rabbit";

	private readonly Dictionary<Pet, ResourceCounterState> EwUg92cviv9;

	private readonly Dictionary<uint, byte> gJeg99h3KTJ;

	private readonly Dictionary<Pet, uint> AI6g9kfqwFa;

	private readonly Dictionary<(Pet, uint), (uint, uint)> a2qg9pFFgnG;

	private readonly Dictionary<Pet, int> SVKg9sp3q4t;

	private readonly Dictionary<Pet, byte[]> UFRg9TJWoJ0;

	private readonly HashSet<Head> iPAg9ArZd4m;

	private readonly HashSet<uint> Eswg91ET0lw;

	private readonly HashSet<Pet> zaFg9f0A5yV;

	private readonly HashSet<string> cXbg9zQdruy;

	private uint yaugkbdPdyV;

	private uint NQHgkyt8RAi;

	private bool L4HgkgQ3X4n;

	private bool MlEgkHalU1Q;

	private CombatCatalog? BVsgk0gTUCS;

	private FightResult? lsLgkEBVG4k;

	public const uint Gold = 3332u;

	public const string GoldKey = "field-resource/gold";

	private int pANgkuGL6DC;

	private bool oBVgkK5rk75;

	private bool of9gkPsLqCy;

	private readonly Dictionary<Pet, ResourceRoundState> TTjgkGeMMtW;

	public FieldResourceMechanics(CombatModel model)
	{
		CeUg9NCGVlc = model;
		EwUg92cviv9 = new Dictionary<Pet, ResourceCounterState>();
		gJeg99h3KTJ = new Dictionary<uint, byte>();
		AI6g9kfqwFa = new Dictionary<Pet, uint>();
		a2qg9pFFgnG = new Dictionary<(Pet, uint), (uint, uint)>();
		SVKg9sp3q4t = new Dictionary<Pet, int>();
		UFRg9TJWoJ0 = new Dictionary<Pet, byte[]>();
		iPAg9ArZd4m = new HashSet<Head>();
		Eswg91ET0lw = new HashSet<uint>();
		zaFg9f0A5yV = new HashSet<Pet>();
		cXbg9zQdruy = new HashSet<string>(StringComparer.Ordinal);
		TTjgkGeMMtW = new Dictionary<Pet, ResourceRoundState>();
	}

	private bool R6Ug9oCE5dx(uint P_0)
	{
		if (P_0 == 0)
		{
			return false;
		}
		if (P_0 != CeUg9NCGVlc.MyUin)
		{
			return P_0 == CeUg9NCGVlc.RivalUin;
		}
		return true;
	}

	private SpiritState? CQfg9MZpeg6(Pet P_0)
	{
		if (R6Ug9oCE5dx(P_0.OujEqzMTvJK()))
		{
			return BattleState.Find((P_0.OujEqzMTvJK() == CeUg9NCGVlc.MyUin) ? CeUg9NCGVlc.MySpirits : CeUg9NCGVlc.RivalSpirits, P_0.j85EvgpAhT5());
		}
		return null;
	}

	private static Head wWWg9SnqeKT(AttackResInfo P_0)
	{
		return new Head(P_0.OffenseId, P_0.OffenseIndex, P_0.SkillType, P_0.SkillId);
	}

	private bool Dorg9x66Hju(SpiritState P_0)
	{
		uint id = P_0.Id;
		if (id > 3081)
		{
			if (id != 3317 && id != 3332 && id != 3353)
			{
				goto IL_005a;
			}
		}
		else if (id != 3018 && id != 3081)
		{
			goto IL_005a;
		}
		bool flag = true;
		goto IL_0066;
		IL_005a:
		flag = false;
		goto IL_0066;
		IL_0066:
		if (!flag)
		{
			return BloodRules.HasAwakenedTalent(P_0, 70);
		}
		return true;
	}

	private int AYPg9cvfD3f(Pet P_0, ushort P_1)
	{
		if (!BloodRules.HasAwakenedTalent(CQfg9MZpeg6(P_0), P_1))
		{
			if (P_0.OujEqzMTvJK() == CeUg9NCGVlc.RivalUin)
			{
				SpiritState spiritState = CQfg9MZpeg6(P_0);
				if (spiritState != null && spiritState.TalentId == 0)
				{
					return 1;
				}
			}
			return 0;
		}
		return 2;
	}

	private int f1pg9rAjcds(Pet P_0)
	{
		SpiritState spiritState = CQfg9MZpeg6(P_0);
		if (spiritState == null || spiritState.MaxHp <= 0)
		{
			return 650;
		}
		return Math.Min(650, (int)spiritState.MaxHp);
	}

	private ResourceCounterState? X2Tg95w5cvj(Pet P_0)
	{
		SpiritState spiritState = CQfg9MZpeg6(P_0);
		if (spiritState != null && Dorg9x66Hju(spiritState))
		{
			if (EwUg92cviv9.TryGetValue(P_0, out var value))
			{
				return value;
			}
			if (spiritState.Id == 3332)
			{
				oBVgkK5rk75 = true;
			}
			value = new ResourceCounterState
			{
				to4Ev3FHmRJ = ((IEnumerable<ushort>)spiritState.SkillIds).Contains((ushort)3699),
				mNdEvWlFjAj = spiritState.Shield,
				edTEvqJ2Uul = spiritState.Shield
			};
			bool flag = !MlEgkHalU1Q;
			if (flag)
			{
				uint id = spiritState.Id;
				flag = id == 3018 || id == 3332 || gJeg99h3KTJ.GetValueOrDefault(P_0.OujEqzMTvJK()) == P_0.j85EvgpAhT5();
			}
			if (flag)
			{
				value.m9TEviptYQy = ((spiritState.Id == 3332) ? 700 : ((spiritState.Id == 3353) ? 3 : ((spiritState.Id == 3081) ? 9 : ((AYPg9cvfD3f(P_0, 36) != 0) ? f1pg9rAjcds(P_0) : 0))));
				value.tr5Evv01DTH = spiritState.Id == 3018;
				value.C1qEv7yWF3v = null;
			}
			if (BloodRules.HasAwakenedTalent(spiritState, 70))
			{
				of9gkPsLqCy = true;
				value.N3XEvlwu62t = new ResourceEffectObservation
				{
					W8ZEvT3oQyN = !MlEgkHalU1Q
				};
				if (gJeg99h3KTJ.GetValueOrDefault(P_0.OujEqzMTvJK()) == P_0.j85EvgpAhT5())
				{
					value.N3XEvlwu62t.de8Ev9Mtstc();
				}
			}
			EwUg92cviv9[P_0] = value;
			return value;
		}
		return null;
	}

	public void Reset()
	{
		TTjgkGeMMtW.Clear();
		oARg9lxcuFY();
		EwUg92cviv9.Clear();
		gJeg99h3KTJ.Clear();
		AI6g9kfqwFa.Clear();
		a2qg9pFFgnG.Clear();
		SVKg9sp3q4t.Clear();
		UFRg9TJWoJ0.Clear();
		iPAg9ArZd4m.Clear();
		Eswg91ET0lw.Clear();
		zaFg9f0A5yV.Clear();
		cXbg9zQdruy.Clear();
		yaugkbdPdyV = (NQHgkyt8RAi = 0u);
		L4HgkgQ3X4n = (MlEgkHalU1Q = (oBVgkK5rk75 = (of9gkPsLqCy = false)));
		BVsgk0gTUCS = null;
		lsLgkEBVG4k = null;
	}

	public void Begin()
	{
		L4HgkgQ3X4n = true;
		MlEgkHalU1Q = CeUg9NCGVlc.Round == 0;
		gJeg99h3KTJ[CeUg9NCGVlc.MyUin] = (byte)CeUg9NCGVlc.MyActiveIndex;
		gJeg99h3KTJ[CeUg9NCGVlc.RivalUin] = (byte)CeUg9NCGVlc.RivalActiveIndex;
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(CeUg9NCGVlc.MyUin, CeUg9NCGVlc.MySpirits),
			(CeUg9NCGVlc.RivalUin, CeUg9NCGVlc.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				X2Tg95w5cvj(new Pet(p_, (byte)item.Index));
			}
		}
		ESRg9W4wt1m();
	}

	private void QXJg9LjiPg7(uint P_0, byte P_1, bool P_2 = false)
	{
		CallbackScope37_0 CS_0024_003C_003E8__locals9 = new CallbackScope37_0();
		Pet pet = new Pet(P_0, P_1);
		bool flag = !R6Ug9oCE5dx(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = CQfg9MZpeg6(pet);
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = gJeg99h3KTJ.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		CS_0024_003C_003E8__locals9.oTYEB1Yb2om = new Pet(P_0, valueOrDefault);
		if (P_2)
		{
			AI6g9kfqwFa.Remove(pet);
			if (valueOrDefault > 0)
			{
				AI6g9kfqwFa[CS_0024_003C_003E8__locals9.oTYEB1Yb2om] = Math.Max(yaugkbdPdyV, CeUg9NCGVlc.Round) + 1;
			}
		}
		if (EwUg92cviv9.TryGetValue(CS_0024_003C_003E8__locals9.oTYEB1Yb2om, out var value))
		{
			SpiritState spiritState2 = CQfg9MZpeg6(CS_0024_003C_003E8__locals9.oTYEB1Yb2om);
			if (spiritState2 != null && spiritState2.Id == 3353)
			{
				value.hjGEveus36O = (value.m9TEviptYQy = 0);
				TTjgkGeMMtW.Remove(CS_0024_003C_003E8__locals9.oTYEB1Yb2om);
			}
			SpiritState spiritState3 = CQfg9MZpeg6(CS_0024_003C_003E8__locals9.oTYEB1Yb2om);
			if (spiritState3 != null && spiritState3.Id == 3081)
			{
				value.hjGEveus36O = (value.m9TEviptYQy = 0);
				value.qdiEvmGfxcl = "";
				value.kY0EvnGNkHj = 0u;
				value.rtHEvawJqdd = null;
			}
			SpiritState spiritState4 = CQfg9MZpeg6(CS_0024_003C_003E8__locals9.oTYEB1Yb2om);
			if (spiritState4 != null && spiritState4.Id == 3317)
			{
				value.XryEvFg5pet = 0L;
				value.C1qEv7yWF3v = 0L;
			}
			SpiritState spiritState5 = CQfg9MZpeg6(CS_0024_003C_003E8__locals9.oTYEB1Yb2om);
			if (spiritState5 != null && spiritState5.Id == 3332)
			{
				value.wUgEvVs3oBf = 0u;
			}
		}
		(Pet, uint)[] array = a2qg9pFFgnG.Keys.Where(((Pet, uint) k) => k.Item1 == CS_0024_003C_003E8__locals9.oTYEB1Yb2om).ToArray();
		foreach ((Pet, uint) key in array)
		{
			a2qg9pFFgnG.Remove(key);
		}
		gJeg99h3KTJ[P_0] = P_1;
		X2Tg95w5cvj(pet)?.N3XEvlwu62t?.de8Ev9Mtstc();
	}

	public void OnReplace(ReplaceSpirit change)
	{
		if (!L4HgkgQ3X4n)
		{
			Begin();
		}
		if (!gJeg99h3KTJ.ContainsKey(change.Id))
		{
			gJeg99h3KTJ[change.Id] = change.OldIndex;
		}
		QXJg9LjiPg7(change.Id, change.NewIndex, P_2: true);
		ESRg9W4wt1m();
	}

	private bool RlYg988uqe9(Pet P_0)
	{
		if (AI6g9kfqwFa.TryGetValue(P_0, out var value) && yaugkbdPdyV <= value)
		{
			return gJeg99h3KTJ.GetValueOrDefault(P_0.OujEqzMTvJK()) != P_0.j85EvgpAhT5();
		}
		return false;
	}

	private bool PmCg9Or8qSt(AttackResInfo P_0)
	{
		if (a2qg9pFFgnG.TryGetValue((new Pet(P_0.OffenseId, P_0.OffenseIndex), P_0.SkillId), out var value) && value.Item1 < yaugkbdPdyV)
		{
			return value.Item2 >= yaugkbdPdyV;
		}
		return false;
	}

	private static bool VVFg9DE50er(AttackResInfo P_0)
	{
		CallbackScope41_0 CS_0024_003C_003E8__locals10 = new CallbackScope41_0();
		CS_0024_003C_003E8__locals10.AaSEjyJhjrk = P_0;
		return CS_0024_003C_003E8__locals10.AaSEjyJhjrk.SkillId switch
		{
			2997u => (CS_0024_003C_003E8__locals10.AaSEjyJhjrk.Weather != 0 && CS_0024_003C_003E8__locals10.AaSEjyJhjrk.SkillBgFlag == 3) || CS_0024_003C_003E8__locals10.AaSEjyJhjrk.AttackAffects.Any((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals10.AaSEjyJhjrk.OffenseId && af.Index == CS_0024_003C_003E8__locals10.AaSEjyJhjrk.OffenseIndex && af.HpVar.HitTimes > 0 && af.HpVar.HpV >= 50), 
			2856u => CS_0024_003C_003E8__locals10.AaSEjyJhjrk.AttackAffects.Any((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals10.AaSEjyJhjrk.OffenseId && af.Index == CS_0024_003C_003E8__locals10.AaSEjyJhjrk.OffenseIndex && ((af.HpVar.HitTimes > 0 && af.HpVar.HpV > 0) || af.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0))), 
			_ => false, 
		};
	}

	private bool XcHg9J4By1O(AttackResInfo P_0)
	{
		CallbackScope42_0 CS_0024_003C_003E8__locals14 = new CallbackScope42_0();
		if (!P_0.IsMiss && !P_0.AttackAffects.Any((AttackAffect af) => af.HasAllHp || af.HpVar.HitTimes > 0 || (!af.IsPp && (af.HpVar.HpV != 0 || af.BuffVars.Count > 0 || af.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0)))))
		{
			CS_0024_003C_003E8__locals14.OlCEjH2iLPY = new Pet(P_0.OffenseId, P_0.OffenseIndex);
			SpiritState spiritState = CQfg9MZpeg6(CS_0024_003C_003E8__locals14.OlCEjH2iLPY);
			CS_0024_003C_003E8__locals14.dc4Ej0wbY6O = ((spiritState == null) ? (-1) : Array.IndexOf(spiritState.SkillIds, (ushort)P_0.SkillId));
			if (CS_0024_003C_003E8__locals14.dc4Ej0wbY6O < 0 || !UFRg9TJWoJ0.TryGetValue(CS_0024_003C_003E8__locals14.OlCEjH2iLPY, out CS_0024_003C_003E8__locals14.o7TEjE8EELI) || CS_0024_003C_003E8__locals14.o7TEjE8EELI[CS_0024_003C_003E8__locals14.dc4Ej0wbY6O] <= 0)
			{
				return false;
			}
			return P_0.AttackAffects.Any((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals14.OlCEjH2iLPY.OujEqzMTvJK() && af.Index == CS_0024_003C_003E8__locals14.OlCEjH2iLPY.j85EvgpAhT5() && af.IsPp && af.PpVar.Length > CS_0024_003C_003E8__locals14.dc4Ej0wbY6O && af.PpVar[CS_0024_003C_003E8__locals14.dc4Ej0wbY6O] < CS_0024_003C_003E8__locals14.o7TEjE8EELI[CS_0024_003C_003E8__locals14.dc4Ej0wbY6O]);
		}
		return true;
	}

	private int CIAg9dlbLWt(uint P_0)
	{
		Match match = null;
		bool flag = false;
		if (P_0 != 1305 && P_0 != 2997)
		{
			goto IL_004f;
		}
		goto IL_0178;
		IL_01d5:
		object obj = null;
		goto IL_0029;
		IL_004f:
		int num;
		if (P_0 == 3700)
		{
			num = 17;
			goto IL_0084;
		}
		goto IL_016d;
		IL_0069:
		if (!match.Success)
		{
			goto IL_0172;
		}
		goto IL_0129;
		IL_0084:
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			case 1:
				break;
			case 7:
				goto IL_0069;
			case 9:
				return 2;
			case 997:
				continue;
			case 6:
				goto IL_0129;
			case 3:
				goto IL_016d;
			default:
				goto IL_0172;
			case 17:
				goto IL_0178;
			case 0:
			case 8:
				goto IL_017d;
			case 4:
				goto IL_01cf;
			case 2:
				goto IL_01d5;
			}
			break;
		}
		goto IL_004f;
		IL_0129:
		char c = match.Groups[1].Value[0];
		if (!char.IsAsciiDigit(c))
		{
			return "〇一二三四五六七八九".IndexOf(c);
		}
		return c - 48;
		IL_0172:
		return 1;
		IL_016d:
		flag = false;
		goto IL_017d;
		IL_0178:
		flag = true;
		goto IL_017d;
		IL_017d:
		if (flag)
		{
			goto IL_01cf;
		}
		if (P_0 == 2856)
		{
			num = 9;
			goto IL_0084;
		}
		CombatCatalog bVsgk0gTUCS = BVsgk0gTUCS;
		if (bVsgk0gTUCS == null)
		{
			goto IL_01d5;
		}
		obj = bVsgk0gTUCS.Skill(P_0)?.Description;
		goto IL_0029;
		IL_0029:
		if (obj == null)
		{
			obj = "";
		}
		match = Regex.Match((string)obj, "连续\\s*([2-9二三四五六七八九])\\s*回合发动");
		goto IL_0069;
		IL_01cf:
		return 3;
	}

	private void E81g9YhIUGa(uint P_0)
	{
		if (yaugkbdPdyV != 0 && P_0 > yaugkbdPdyV + 1)
		{
			foreach (KeyValuePair<Pet, ResourceCounterState> item in EwUg92cviv9)
			{
				item.Deconstruct(out var key, out var value);
				Pet p_ = key;
				ResourceCounterState resourceCounterState = value;
				ResourceEffectObservation n3XEvlwu62t = resourceCounterState.N3XEvlwu62t;
				if (n3XEvlwu62t != null)
				{
					n3XEvlwu62t.W8ZEvT3oQyN = true;
					n3XEvlwu62t.gaXEvkn4tnn = 0;
					n3XEvlwu62t.nmTEvpAfaOu = 3;
				}
				SpiritState spiritState = CQfg9MZpeg6(p_);
				if (spiritState != null && spiritState.Id == 3332)
				{
					resourceCounterState.hjGEveus36O = 0;
					resourceCounterState.m9TEviptYQy = 700;
					resourceCounterState.wUgEvVs3oBf = 0u;
					continue;
				}
				if (gJeg99h3KTJ.GetValueOrDefault(p_.OujEqzMTvJK()) != p_.j85EvgpAhT5())
				{
					continue;
				}
				resourceCounterState.hjGEveus36O = 0;
				value = resourceCounterState;
				uint? num = CQfg9MZpeg6(p_)?.Id;
				uint? num2 = num;
				if (!num2.HasValue)
				{
					goto IL_05b7;
				}
				uint valueOrDefault = num2.GetValueOrDefault();
				int m9TEviptYQy;
				if (valueOrDefault == 3081)
				{
					m9TEviptYQy = 9;
				}
				else
				{
					if (valueOrDefault != 3353)
					{
						goto IL_05b7;
					}
					m9TEviptYQy = 3;
				}
				goto IL_05f7;
				IL_05f7:
				value.m9TEviptYQy = m9TEviptYQy;
				resourceCounterState.XryEvFg5pet = 0L;
				resourceCounterState.C1qEv7yWF3v = null;
				bool tr5Evv01DTH = resourceCounterState.tr5Evv01DTH;
				SpiritState spiritState2 = CQfg9MZpeg6(p_);
				resourceCounterState.tr5Evv01DTH = tr5Evv01DTH | (spiritState2 != null && spiritState2.Id == 3018 && !resourceCounterState.ChwEvB0tgxA);
				resourceCounterState.mUDEvjTA3os = false;
				SpiritState spiritState3 = CQfg9MZpeg6(p_);
				if (spiritState3 != null && spiritState3.Id == 3317 && !((IEnumerable<ushort>)spiritState3.SkillIds).Contains((ushort)3699) && spiritState3.SkillIds.All((ushort id) => id != 0))
				{
					resourceCounterState.C1qEv7yWF3v = 0L;
				}
				continue;
				IL_05b7:
				int num3 = ((AYPg9cvfD3f(p_, 36) != 0) ? f1pg9rAjcds(p_) : 0);
				m9TEviptYQy = num3;
				goto IL_05f7;
			}
		}
		foreach (ResourceCounterState value3 in EwUg92cviv9.Values)
		{
			value3.kBCEvI0flTi = 0;
			value3.KpQEvZ7YYo3 = false;
		}
		bool flag = yaugkbdPdyV != 0 && CeUg9NCGVlc.Round == yaugkbdPdyV && P_0 == yaugkbdPdyV + 1;
		pANgkuGL6DC = ((CeUg9NCGVlc.State.WeatherEndRound > P_0) ? CeUg9NCGVlc.State.WeatherId : 0);
		yaugkbdPdyV = P_0;
		iPAg9ArZd4m.Clear();
		Eswg91ET0lw.Clear();
		zaFg9f0A5yV.Clear();
		cXbg9zQdruy.Clear();
		SVKg9sp3q4t.Clear();
		UFRg9TJWoJ0.Clear();
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(CeUg9NCGVlc.MyUin, CeUg9NCGVlc.MySpirits),
			(CeUg9NCGVlc.RivalUin, CeUg9NCGVlc.RivalSpirits)
		};
		for (int m9TEviptYQy = 0; m9TEviptYQy < array.Length; m9TEviptYQy++)
		{
			(uint, List<SpiritState>) tuple = array[m9TEviptYQy];
			var (num4, _) = tuple;
			foreach (SpiritState item2 in tuple.Item2)
			{
				Pet pet = new Pet(num4, (byte)item2.Index);
				SVKg9sp3q4t[pet] = item2.Hp;
				if (flag && item2.Id == 3018 && item2.FieldStatusKnown && gJeg99h3KTJ.GetValueOrDefault(num4) == pet.j85EvgpAhT5() && EwUg92cviv9.TryGetValue(pet, out var value2))
				{
					value2.mNdEvWlFjAj = (value2.edTEvqJ2Uul = item2.Shield);
				}
				if (item2.Id == 3353)
				{
					oQ9g9w0CDs2(pet).DlrEvz7pwNQ(item2);
				}
				if (item2.PpKnown)
				{
					UFRg9TJWoJ0[pet] = (byte[])item2.Pps.Clone();
				}
			}
		}
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		CallbackScope45_0 CS_0024_003C_003E8__locals43 = new CallbackScope45_0();
		CS_0024_003C_003E8__locals43.Ud5Ej6xtFgL = this;
		CS_0024_003C_003E8__locals43.oTsEjoEN6aQ = result;
		if (!CeUg9NCGVlc.MySpirits.Concat(CeUg9NCGVlc.RivalSpirits).Any(Dorg9x66Hju))
		{
			return;
		}
		if (!L4HgkgQ3X4n)
		{
			Begin();
		}
		if (CS_0024_003C_003E8__locals43.oTsEjoEN6aQ.Round < yaugkbdPdyV || CS_0024_003C_003E8__locals43.oTsEjoEN6aQ.Round < CeUg9NCGVlc.Round)
		{
			return;
		}
		BVsgk0gTUCS = cat ?? BVsgk0gTUCS;
		lsLgkEBVG4k = CS_0024_003C_003E8__locals43.oTsEjoEN6aQ;
		if (yaugkbdPdyV != CS_0024_003C_003E8__locals43.oTsEjoEN6aQ.Round)
		{
			E81g9YhIUGa(CS_0024_003C_003E8__locals43.oTsEjoEN6aQ.Round);
		}
		uint[] array = (from a in CS_0024_003C_003E8__locals43.oTsEjoEN6aQ.Blocks.Select((FightBlock fightBlock) => fightBlock.Value).OfType<AttackResInfo>().Where(delegate(AttackResInfo a)
			{
				if (CS_0024_003C_003E8__locals43.Ud5Ej6xtFgL.R6Ug9oCE5dx(a.OffenseId))
				{
					byte skillType2 = a.SkillType;
					if (skillType2 >= 1 && skillType2 <= 4 && !CS_0024_003C_003E8__locals43.Ud5Ej6xtFgL.RlYg988uqe9(new Pet(a.OffenseId, a.OffenseIndex)))
					{
						if (a.SkillType == 1)
						{
							if (a.SkillId != 0 && !CS_0024_003C_003E8__locals43.VrXEjP7xMAl(a) && (!CS_0024_003C_003E8__locals43.Ud5Ej6xtFgL.PmCg9Or8qSt(a) || CS_0024_003C_003E8__locals43.indEjKXGgbS(a) || (a.SkillId == 2997 && VVFg9DE50er(a))))
							{
								if (!CS_0024_003C_003E8__locals43.Ud5Ej6xtFgL.XcHg9J4By1O(a))
								{
									return CS_0024_003C_003E8__locals43.wXuEjupQ9hN(a);
								}
								return true;
							}
							return false;
						}
						return true;
					}
				}
				return false;
			})
				.DistinctBy((AttackResInfo a) => a.OffenseId)
			select a.OffenseId).ToArray();
		BuffAffect buffAffect = null;
		ResourceCounterState resourceCounterState = null;
		int num = 0;
		bool flag = false;
		uint num2 = 0u;
		byte b = 0;
		Dictionary<string, int> dictionary = null;
		bool flag2 = false;
		(Pet, uint)[] array2 = null;
		int num3 = 0;
		uint? num4 = null;
		(Pet, uint) key = default((Pet, uint));
		ResourceCounterState value = null;
		uint? num5 = null;
		foreach (FightBlock block in CS_0024_003C_003E8__locals43.oTsEjoEN6aQ.Blocks)
		{
			CallbackScope45_2 CS_0024_003C_003E8__locals44;
			while (true)
			{
				IL_0224:
				CS_0024_003C_003E8__locals44 = new CallbackScope45_2();
				while (true)
				{
					IL_0237:
					BuffAffect buffAffect2 = block.Value as BuffAffect;
					while (true)
					{
						IL_024c:
						if (buffAffect2 != null)
						{
							oBbg9VHOnCA(buffAffect2);
							buffAffect = buffAffect2.Other;
							goto IL_13aa;
						}
						AttackResInfo attackResInfo = block.Value as AttackResInfo;
						while (attackResInfo != null)
						{
							while (R6Ug9oCE5dx(attackResInfo.OffenseId))
							{
								while (true)
								{
									IL_0293:
									CS_0024_003C_003E8__locals44.PDNEjcFUZgD = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
									if (PmCg9Or8qSt(attackResInfo))
									{
										goto IL_133d;
									}
									goto IL_02c9;
									IL_02c9:
									int num6 = 0;
									goto IL_02cf;
									IL_02cf:
									bool flag3 = (byte)num6 != 0;
									if (attackResInfo.SkillType != 5)
									{
										goto IL_1328;
									}
									bool flag4 = true;
									goto IL_0315;
									IL_02f6:
									num6 = ((!CS_0024_003C_003E8__locals43.indEjKXGgbS(attackResInfo)) ? 1 : 0);
									goto IL_02cf;
									IL_0315:
									while (true)
									{
										IL_0315_2:
										bool flag5 = XcHg9J4By1O(attackResInfo);
										while (true)
										{
											IL_0326:
											if (!RlYg988uqe9(CS_0024_003C_003E8__locals44.PDNEjcFUZgD))
											{
												goto IL_0347;
											}
											goto IL_0367;
											IL_0367:
											int num7 = 0;
											goto IL_036d;
											IL_036d:
											bool flag6 = (byte)num7 != 0;
											byte skillType;
											while (true)
											{
												IL_037c:
												if (flag6)
												{
													goto IL_11d6;
												}
												goto IL_1175;
												IL_1175:
												while (!RlYg988uqe9(CS_0024_003C_003E8__locals44.PDNEjcFUZgD) && (attackResInfo.SkillType == 2 || gJeg99h3KTJ.GetValueOrDefault(CS_0024_003C_003E8__locals44.PDNEjcFUZgD.OujEqzMTvJK()) == CS_0024_003C_003E8__locals44.PDNEjcFUZgD.j85EvgpAhT5()))
												{
													while (true)
													{
														IL_039a:
														if (!flag6 || !Eswg91ET0lw.Add(attackResInfo.OffenseId))
														{
															goto IL_03ce;
														}
														bool flag7 = attackResInfo.SkillType == 1;
														goto IL_03db;
														IL_03ce:
														flag7 = false;
														goto IL_03db;
														IL_03db:
														while (true)
														{
															IL_03db_2:
															if (oBVgkK5rk75 && flag7)
															{
																goto IL_1105;
															}
															goto IL_03fa;
															IL_03fa:
															while (true)
															{
																IL_03fa_2:
																if (oBVgkK5rk75 && attackResInfo.SkillId == 3738)
																{
																	goto IL_041f;
																}
																goto IL_0432;
																IL_041f:
																Jofg9voAL9i(attackResInfo);
																goto IL_0432;
																IL_0432:
																while (true)
																{
																	IL_0432_2:
																	skillType = attackResInfo.SkillType;
																	while (true)
																	{
																		IL_0442:
																		if (skillType != 1 && skillType != 5)
																		{
																			goto IL_045e;
																		}
																		goto IL_0464;
																		IL_045e:
																		bool flag8 = false;
																		goto IL_0471;
																		IL_0464:
																		flag8 = true;
																		goto IL_0471;
																		IL_0471:
																		while (true)
																		{
																			IL_0471_2:
																			if (flag8)
																			{
																				goto IL_0f99;
																			}
																			goto IL_049b;
																			IL_049b:
																			while (true)
																			{
																				IL_049b_2:
																				skillType = attackResInfo.SkillType;
																				if (skillType == 1)
																				{
																					goto IL_04b8;
																				}
																				goto IL_0d0b;
																				IL_0d0b:
																				int num8;
																				if (skillType == 5)
																				{
																					num8 = 52;
																					goto IL_0504;
																				}
																				goto IL_0e79;
																				IL_0d26:
																				if (num4 == num2)
																				{
																					goto IL_0e5c;
																				}
																				goto IL_0f73;
																				IL_0e79:
																				flag8 = false;
																				goto IL_04c2;
																				IL_04c2:
																				if (flag8)
																				{
																					goto IL_0ee8;
																				}
																				goto IL_04d3;
																				IL_04d3:
																				if (flag7)
																				{
																					num = CIAg9dlbLWt(attackResInfo.SkillId);
																					if (flag3)
																					{
																						goto IL_0d7c;
																					}
																					goto IL_0cca;
																				}
																				goto IL_0f42;
																				IL_0e5c:
																				YCgg9I7YXKS(CS_0024_003C_003E8__locals44.PDNEjcFUZgD, value, attackResInfo);
																				goto IL_0f73;
																				IL_0f42:
																				if (attackResInfo == null || attackResInfo.SkillType != 1)
																				{
																					goto IL_0f73;
																				}
																				goto IL_0e3f;
																				IL_0cca:
																				array2 = a2qg9pFFgnG.Keys.Where(((Pet, uint) k) => k.Item1 == CS_0024_003C_003E8__locals44.PDNEjcFUZgD).ToArray();
																				num3 = 0;
																				goto IL_0d53;
																				IL_0f73:
																				dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
																				flag2 = false;
																				num8 = 43;
																				goto IL_0504;
																				IL_0504:
																				int num9 = num8;
																				while (true)
																				{
																					switch (num9)
																					{
																					case 83:
																						break;
																					case 44:
																						goto IL_0237;
																					case 27:
																						goto IL_024c;
																					case 51:
																						goto IL_0293;
																					case 57:
																						goto IL_02f6;
																					case 53:
																						goto IL_0315_2;
																					case 87:
																						goto IL_0326;
																					case 45:
																						goto IL_0347;
																					case 6:
																					case 25:
																						goto IL_0367;
																					case 65:
																						goto IL_037c;
																					case 41:
																						goto IL_039a;
																					case 21:
																						goto IL_03ce;
																					case 81:
																						goto IL_03db_2;
																					case 11:
																						goto IL_03fa_2;
																					case 93:
																						goto IL_041f;
																					case 15:
																						goto IL_0432_2;
																					case 34:
																						goto IL_0442;
																					case 82:
																						goto IL_045e;
																					case 80:
																						goto IL_0464;
																					case 7:
																					case 84:
																						goto IL_0471_2;
																					case 29:
																						goto IL_0486;
																					case 16:
																					case 22:
																					case 35:
																					case 67:
																					case 88:
																						goto IL_049b_2;
																					case 52:
																						goto IL_04b8;
																					case 19:
																					case 20:
																						goto IL_04c2;
																					case 79:
																						goto IL_04d3;
																					case 86:
																						b = attackResInfo.SkillType;
																						if (b == 1)
																						{
																							goto case 78;
																						}
																						goto case 98;
																					case 97:
																						LiFg97Nex3b(new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex), attackResInfo.OtherProxy);
																						goto case 32;
																					case 58:
																						Jofg9voAL9i(attackResInfo);
																						goto end_IL_1175;
																					default:
																						if (flag)
																						{
																							goto case 97;
																						}
																						goto case 32;
																					case 78:
																						flag8 = true;
																						goto case 91;
																					case 43:
																						flag = false;
																						foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
																						{
																							int num10 = ((attackAffect.HpVar.HitTimes > 0) ? 1 : ((!attackAffect.IsPp && attackAffect.HpVar.HpV != 0) ? 1 : 0));
																							bool flag9 = (byte)num10 != 0;
																							num2 = attackResInfo.OffenseId;
																							skillType = attackResInfo.OffenseIndex;
																							uint skillId = attackResInfo.SkillId;
																							b = attackResInfo.SkillType;
																							flag8 = ((b == 1 || b == 5) ? true : false);
																							string text = JsonSerializer.Serialize(new
																							{
																								OffenseId = num2,
																								OffenseIndex = skillType,
																								SkillId = skillId,
																								Type = (byte)(flag8 ? 1 : attackResInfo.SkillType),
																								Id = attackAffect.Id,
																								Index = attackAffect.Index,
																								HpVar = attackAffect.HpVar,
																								RealHp = flag9
																							});
																							int valueOrDefault = dictionary.GetValueOrDefault(text);
																							dictionary[text] = valueOrDefault + 1;
																							Pet pet = new Pet(attackAffect.Id, attackAffect.Index);
																							if (flag9 && cXbg9zQdruy.Add(text + "/" + valueOrDefault))
																							{
																								HpVar hpVar;
																								if (pet.OujEqzMTvJK() == attackResInfo.DefenseId && pet.j85EvgpAhT5() == attackResInfo.DefenseIndex && pet.OujEqzMTvJK() != CS_0024_003C_003E8__locals44.PDNEjcFUZgD.OujEqzMTvJK() && attackResInfo.IsHurt && !attackResInfo.IsMiss)
																								{
																									hpVar = attackAffect.HpVar;
																									if ((object)hpVar != null && hpVar.HitTimes == 1 && hpVar.HpV == 0 && EwUg92cviv9.TryGetValue(pet, out var value2) && value2.ChwEvB0tgxA && value2.mNdEvWlFjAj == value2.edTEvqJ2Uul && value2.mNdEvWlFjAj != attackResInfo.OtherProxy)
																									{
																										flag = true;
																									}
																								}
																								Euig9n3TMfe(pet, attackResInfo, attackAffect);
																								if (oBVgkK5rk75)
																								{
																									JqIg9jgPI6Y(CS_0024_003C_003E8__locals44.PDNEjcFUZgD, pet, attackResInfo, attackAffect);
																								}
																								if (of9gkPsLqCy)
																								{
																									gO7g9m0c2ic(CS_0024_003C_003E8__locals44.PDNEjcFUZgD, pet, attackResInfo, attackAffect);
																								}
																								qQMg9eg2m5Z(pet, attackResInfo, attackAffect);
																								hpVar = attackAffect.HpVar;
																								if ((object)hpVar != null && hpVar.HitTimes > 0 && hpVar.HpV < 0)
																								{
																									flag2 |= pet == CS_0024_003C_003E8__locals44.PDNEjcFUZgD;
																									flag |= pet.OujEqzMTvJK() == attackResInfo.DefenseId && pet.j85EvgpAhT5() == attackResInfo.DefenseIndex;
																								}
																							}
																							if (attackAffect.IsPp)
																							{
																								UFRg9TJWoJ0[pet] = (byte[])attackAffect.PpVar.Clone();
																							}
																						}
																						goto case 86;
																					case 32:
																						if (!oBVgkK5rk75)
																						{
																							goto end_IL_1175;
																						}
																						goto case 13;
																					case 98:
																						if (b == 5)
																						{
																							goto case 78;
																						}
																						flag8 = false;
																						goto case 91;
																					case 13:
																						if (attackResInfo.SkillId == 3738)
																						{
																							goto end_IL_1175;
																						}
																						goto case 58;
																					case 10:
																						if (!flag2)
																						{
																							goto default;
																						}
																						goto case 73;
																					case 73:
																						LiFg97Nex3b(CS_0024_003C_003E8__locals44.PDNEjcFUZgD, attackResInfo.MyProxy);
																						goto default;
																					case 91:
																						if (!flag8)
																						{
																							goto case 32;
																						}
																						goto case 10;
																					case 59:
																						goto end_IL_13e2;
																					case 1089:
																						continue;
																					case 74:
																						goto IL_0cca;
																					case 55:
																						goto IL_0d0b;
																					case 92:
																						goto IL_0d26;
																					case 24:
																					case 42:
																						goto IL_0d53;
																					case 9:
																					case 72:
																						goto IL_0d7c;
																					case 48:
																						goto IL_0e3f;
																					case 77:
																						goto IL_0e5c;
																					case 0:
																						goto IL_0e79;
																					case 4:
																						goto IL_0e86;
																					case 33:
																						goto IL_0ee8;
																					case 26:
																						goto IL_0f1a;
																					case 94:
																						goto IL_0f3b;
																					case 5:
																					case 64:
																						goto IL_0f42;
																					case 60:
																						goto IL_0f65;
																					case 3:
																					case 49:
																						goto IL_0f73;
																					case 17:
																						goto IL_0f99;
																					case 95:
																						goto IL_0fc6;
																					case 47:
																						goto IL_0fd1;
																					case 66:
																						goto IL_0fdd;
																					case 46:
																						goto IL_0ff9;
																					case 71:
																						goto IL_100c;
																					case 56:
																						goto IL_1044;
																					case 2:
																						goto IL_1060;
																					case 40:
																						goto IL_1086;
																					case 100:
																						goto IL_10b2;
																					case 69:
																						goto IL_10c4;
																					case 54:
																						goto IL_1105;
																					case 38:
																						goto IL_113d;
																					case 36:
																					case 101:
																						goto IL_1175_2;
																					case 39:
																						goto IL_11d6;
																					case 63:
																						goto IL_11f7;
																					case 12:
																					case 109:
																						goto IL_1222;
																					case 14:
																						goto IL_123e;
																					case 8:
																						goto IL_1257;
																					case 75:
																						goto IL_126d;
																					case 23:
																						goto IL_1279;
																					case 28:
																						goto IL_128d;
																					case 99:
																						goto IL_12a2;
																					case 1:
																						goto IL_12c9;
																					case 89:
																						goto IL_12e4;
																					case 37:
																						goto IL_1328;
																					case 50:
																						goto IL_133d;
																					case 68:
																						goto IL_1356;
																					case 61:
																						goto IL_137f;
																					case 31:
																						goto IL_139a;
																					case 30:
																						goto IL_13aa;
																					case 18:
																					case 62:
																					case 70:
																					case 76:
																					case 85:
																						goto end_IL_1175;
																					}
																					break;
																				}
																				break;
																				IL_04b8:
																				flag8 = true;
																				goto IL_04c2;
																				IL_0ee8:
																				MVAg9XKqnUB(attackResInfo, CS_0024_003C_003E8__locals44.PDNEjcFUZgD, new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex), flag7, flag5);
																				goto IL_04d3;
																				IL_0e3f:
																				if (attackResInfo.SkillId == 2998)
																				{
																					goto IL_0e86;
																				}
																				goto IL_0f73;
																				IL_0e86:
																				if (!EwUg92cviv9.TryGetValue(CS_0024_003C_003E8__locals44.PDNEjcFUZgD, out value))
																				{
																					goto IL_0f73;
																				}
																				ref(uint, int, bool)? rtHEvawJqdd = ref value.rtHEvawJqdd;
																				if (!rtHEvawJqdd.HasValue)
																				{
																					num5 = null;
																					goto IL_0f3b;
																				}
																				uint? num11 = rtHEvawJqdd.GetValueOrDefault().Item1;
																				goto IL_0f34;
																				IL_0f1a:
																				a2qg9pFFgnG.Remove(key);
																				num3++;
																				goto IL_0d53;
																				IL_0d53:
																				if (num3 >= array2.Length)
																				{
																					goto IL_0d7c;
																				}
																				key = array2[num3];
																				goto IL_0f1a;
																				IL_0f3b:
																				num11 = num5;
																				goto IL_0f34;
																				IL_0d7c:
																				if (num > 1)
																				{
																					(uint, uint) valueOrDefault2 = a2qg9pFFgnG.GetValueOrDefault((CS_0024_003C_003E8__locals44.PDNEjcFUZgD, attackResInfo.SkillId));
																					a2qg9pFFgnG[(CS_0024_003C_003E8__locals44.PDNEjcFUZgD, attackResInfo.SkillId)] = (flag3 ? valueOrDefault2.Item1 : yaugkbdPdyV, (uint)((int)yaugkbdPdyV + num - 1));
																				}
																				Use(CS_0024_003C_003E8__locals44.PDNEjcFUZgD, attackResInfo, (array.Length == 2) ? new bool?(array[1] == CS_0024_003C_003E8__locals44.PDNEjcFUZgD.OujEqzMTvJK()) : ((bool?)null), flag3);
																				goto IL_0f42;
																				IL_0f34:
																				num4 = num11;
																				goto IL_0f65;
																				IL_0f65:
																				num2 = yaugkbdPdyV;
																				goto IL_0d26;
																			}
																			break;
																			IL_0f99:
																			num2 = attackResInfo.SkillId;
																			if (num2 < 2855 || num2 > 2858)
																			{
																				goto IL_049b;
																			}
																			goto IL_0fd1;
																			IL_0ff9:
																			resourceCounterState.mUDEvjTA3os = false;
																			resourceCounterState.hjGEveus36O = 0;
																			goto IL_1044;
																			IL_0fd1:
																			b = attackResInfo.SuperformType;
																			goto IL_0fdd;
																			IL_0fdd:
																			if (b < 1 || b > 4)
																			{
																				goto IL_049b;
																			}
																			goto IL_100c;
																			IL_1044:
																			resourceCounterState.m9TEviptYQy = f1pg9rAjcds(CS_0024_003C_003E8__locals44.PDNEjcFUZgD);
																			goto IL_10b2;
																			IL_100c:
																			SpiritState spiritState = CQfg9MZpeg6(CS_0024_003C_003E8__locals44.PDNEjcFUZgD);
																			if (spiritState == null || spiritState.Id != 3018)
																			{
																				goto IL_049b;
																			}
																			goto IL_1060;
																			IL_10b2:
																			resourceCounterState.qdiEvmGfxcl = "";
																			goto IL_049b;
																			IL_1060:
																			if (AYPg9cvfD3f(CS_0024_003C_003E8__locals44.PDNEjcFUZgD, 36) != 2)
																			{
																				goto IL_049b;
																			}
																			goto IL_1086;
																			IL_1086:
																			resourceCounterState = X2Tg95w5cvj(CS_0024_003C_003E8__locals44.PDNEjcFUZgD);
																			if (resourceCounterState == null)
																			{
																				goto IL_049b;
																			}
																			goto IL_10c4;
																			IL_10c4:
																			if (resourceCounterState.ChwEvB0tgxA)
																			{
																				goto IL_049b;
																			}
																			goto IL_0486;
																			IL_0486:
																			resourceCounterState.ChwEvB0tgxA = true;
																			goto IL_0fc6;
																			IL_0fc6:
																			resourceCounterState.tr5Evv01DTH = false;
																			goto IL_0ff9;
																		}
																		break;
																	}
																	break;
																}
																break;
															}
															break;
															IL_1105:
															SpiritState spiritState2 = CQfg9MZpeg6(CS_0024_003C_003E8__locals44.PDNEjcFUZgD);
															if (spiritState2 == null || spiritState2.Id != 3332)
															{
																goto IL_03fa;
															}
															goto IL_113d;
															IL_113d:
															M3Vg9B3GThk(CS_0024_003C_003E8__locals44.PDNEjcFUZgD, attackResInfo);
															goto IL_03fa;
														}
														break;
													}
													goto IL_0224;
													end_IL_1175:
													break;
													IL_1175_2:;
												}
												break;
												IL_11d6:
												if (!iPAg9ArZd4m.Add(wWWg9SnqeKT(attackResInfo)))
												{
													goto IL_1175;
												}
												goto IL_11f7;
												IL_11f7:
												if (!RlYg988uqe9(new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex)))
												{
													goto IL_123e;
												}
												goto IL_1257;
												IL_123e:
												QXJg9LjiPg7(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
												goto IL_1257;
												IL_1257:
												if (attackResInfo.SkillType == 2)
												{
													goto IL_126d;
												}
												goto IL_1222;
												IL_126d:
												num2 = attackResInfo.SkillId;
												goto IL_1279;
												IL_1279:
												if (num2 >= 1)
												{
													goto IL_128d;
												}
												goto IL_1222;
												IL_128d:
												if (num2 > 6)
												{
													goto IL_1222;
												}
												goto IL_12a2;
												IL_12a2:
												QXJg9LjiPg7(attackResInfo.OffenseId, (byte)attackResInfo.SkillId, P_2: true);
												goto IL_1175;
												IL_1222:
												QXJg9LjiPg7(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
												goto IL_1175;
											}
											break;
											IL_12c9:
											num7 = ((attackResInfo.SkillId != 0 && flag5) ? 1 : 0);
											goto IL_036d;
											IL_0347:
											skillType = attackResInfo.SkillType;
											if (skillType >= 1)
											{
												goto IL_12e4;
											}
											goto IL_0367;
											IL_12e4:
											if (skillType > 4 || flag4)
											{
												goto IL_0367;
											}
											if (attackResInfo.SkillType == 1)
											{
												goto IL_12c9;
											}
											num7 = 1;
											goto IL_036d;
										}
										break;
									}
									break;
									IL_133d:
									if (attackResInfo.SkillType == 1)
									{
										goto IL_1356;
									}
									goto IL_02c9;
									IL_1356:
									if (!VVFg9DE50er(attackResInfo))
									{
										goto IL_02f6;
									}
									goto IL_02c9;
									IL_1328:
									flag4 = CS_0024_003C_003E8__locals43.VrXEjP7xMAl(attackResInfo);
									goto IL_0315;
								}
								break;
								IL_137f:;
							}
							break;
							IL_139a:;
						}
						break;
						IL_13aa:
						if (buffAffect != null)
						{
							oBbg9VHOnCA(buffAffect);
						}
						break;
					}
					break;
				}
				break;
			}
			continue;
			end_IL_13e2:
			break;
		}
		if (oBVgkK5rk75 && CS_0024_003C_003E8__locals43.oTsEjoEN6aQ.CombatResInfo != null)
		{
			kVig9UkA1Hi();
		}
		ESRg9W4wt1m();
		trace?.Invoke($"field-resources round={yaugkbdPdyV} pets={EwUg92cviv9.Count}");
	}

	private void Okvg94TY2xq(Pet P_0, ResourceCounterState P_1, int P_2, int P_3, bool P_4)
	{
		int num = AYPg9cvfD3f(P_0, 47);
		if (!P_4 || num != 0)
		{
			P_1.hjGEveus36O = Math.Min(9, P_1.hjGEveus36O + ((!P_4 || num != 1) ? P_2 : 0));
			P_1.m9TEviptYQy = Math.Min(9, P_1.m9TEviptYQy + P_3);
			if (P_4)
			{
				P_1.qdiEvmGfxcl = ((SVKg9sp3q4t.GetValueOrDefault(P_0) == 0) ? "阵亡，本次无回复。" : "");
			}
		}
	}

	private void Use(Pet p, AttackResInfo a, bool? later, bool uncertain)
	{
		CallbackScope47_0 CS_0024_003C_003E8__locals11 = new CallbackScope47_0();
		CS_0024_003C_003E8__locals11.yhxEjL1EmOX = this;
		CS_0024_003C_003E8__locals11.sFnEj8HBSwl = p;
		ResourceCounterState resourceCounterState = X2Tg95w5cvj(CS_0024_003C_003E8__locals11.sFnEj8HBSwl);
		if (resourceCounterState == null)
		{
			return;
		}
		switch (CQfg9MZpeg6(CS_0024_003C_003E8__locals11.sFnEj8HBSwl).Id)
		{
		case 3317u:
			if (a.SkillId == 3699)
			{
				resourceCounterState.to4Ev3FHmRJ = true;
			}
			break;
		case 3081u:
			Okvg94TY2xq(CS_0024_003C_003E8__locals11.sFnEj8HBSwl, resourceCounterState, (!uncertain) ? 1 : 0, 1, P_4: true);
			if (a.SkillId == 2996)
			{
				resourceCounterState.kY0EvnGNkHj = yaugkbdPdyV + 6;
			}
			if (a.SkillId == 2998)
			{
				if (later != false)
				{
					Okvg94TY2xq(CS_0024_003C_003E8__locals11.sFnEj8HBSwl, resourceCounterState, (later == true) ? 1 : 0, 1, P_4: false);
				}
				resourceCounterState.rtHEvawJqdd = (yaugkbdPdyV, SVKg9sp3q4t.GetValueOrDefault(CS_0024_003C_003E8__locals11.sFnEj8HBSwl), zaFg9f0A5yV.Contains(CS_0024_003C_003E8__locals11.sFnEj8HBSwl));
			}
			break;
		case 3018u:
		{
			int num = AYPg9cvfD3f(CS_0024_003C_003E8__locals11.sFnEj8HBSwl, 36);
			if (num != 0)
			{
				int[] source = (from n in Enumerable.Range(resourceCounterState.hjGEveus36O, resourceCounterState.m9TEviptYQy - resourceCounterState.hjGEveus36O + 1)
					select Math.Min(CS_0024_003C_003E8__locals11.yhxEjL1EmOX.f1pg9rAjcds(CS_0024_003C_003E8__locals11.sFnEj8HBSwl), (n < 300) ? (n + 30) : n)).ToArray();
				resourceCounterState.hjGEveus36O = ((num == 1 || uncertain) ? Math.Min(resourceCounterState.hjGEveus36O, source.Min()) : source.Min());
				resourceCounterState.m9TEviptYQy = Math.Max(source.Max(), (num == 1 || uncertain) ? resourceCounterState.m9TEviptYQy : 0);
			}
			break;
		}
		}
	}

	private void qQMg9eg2m5Z(Pet P_0, AttackResInfo P_1, AttackAffect P_2)
	{
		CallbackScope48_0 CS_0024_003C_003E8__locals45 = new CallbackScope48_0();
		CS_0024_003C_003E8__locals45.RpAEjJTvSpV = P_2;
		CS_0024_003C_003E8__locals45.IIcEjdRcjKd = P_0;
		ResourceCounterState resourceCounterState = ((gJeg99h3KTJ.GetValueOrDefault(CS_0024_003C_003E8__locals45.IIcEjdRcjKd.OujEqzMTvJK()) == CS_0024_003C_003E8__locals45.IIcEjdRcjKd.j85EvgpAhT5() && !RlYg988uqe9(CS_0024_003C_003E8__locals45.IIcEjdRcjKd)) ? X2Tg95w5cvj(CS_0024_003C_003E8__locals45.IIcEjdRcjKd) : null);
		if (resourceCounterState != null && !resourceCounterState.ChwEvB0tgxA && !resourceCounterState.tr5Evv01DTH)
		{
			SpiritState spiritState = CQfg9MZpeg6(CS_0024_003C_003E8__locals45.IIcEjdRcjKd);
			if (spiritState != null && spiritState.Id == 3018 && spiritState.MaxHp > 0 && CS_0024_003C_003E8__locals45.IIcEjdRcjKd.OujEqzMTvJK() == P_1.DefenseId && CS_0024_003C_003E8__locals45.IIcEjdRcjKd.j85EvgpAhT5() == P_1.DefenseIndex && CS_0024_003C_003E8__locals45.IIcEjdRcjKd.OujEqzMTvJK() != P_1.OffenseId && AYPg9cvfD3f(CS_0024_003C_003E8__locals45.IIcEjdRcjKd, 36) == 2 && CS_0024_003C_003E8__locals45.RpAEjJTvSpV.HpVar.HpV > 0 && CS_0024_003C_003E8__locals45.RpAEjJTvSpV.HpVar.HpLeft == spiritState.MaxHp * 7 / 10 && CS_0024_003C_003E8__locals45.RpAEjJTvSpV.HpVar.HpLeft == SVKg9sp3q4t.GetValueOrDefault(CS_0024_003C_003E8__locals45.IIcEjdRcjKd) + CS_0024_003C_003E8__locals45.RpAEjJTvSpV.HpVar.HpV)
			{
				HpVar hpVar = P_1.AttackAffects.TakeWhile((AttackAffect f) => f != CS_0024_003C_003E8__locals45.RpAEjJTvSpV).LastOrDefault((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals45.IIcEjdRcjKd.OujEqzMTvJK() && f.Index == CS_0024_003C_003E8__locals45.IIcEjdRcjKd.j85EvgpAhT5() && f.HpVar.HitTimes > 0)?.HpVar;
				if ((object)hpVar != null && hpVar.HpV == 0 && hpVar.HpLeft == SVKg9sp3q4t.GetValueOrDefault(CS_0024_003C_003E8__locals45.IIcEjdRcjKd))
				{
					resourceCounterState.tr5Evv01DTH = true;
					resourceCounterState.hjGEveus36O = 0;
					resourceCounterState.m9TEviptYQy = f1pg9rAjcds(CS_0024_003C_003E8__locals45.IIcEjdRcjKd);
					resourceCounterState.qdiEvmGfxcl = "";
					resourceCounterState.mUDEvjTA3os = false;
				}
			}
		}
		if (resourceCounterState != null && (CS_0024_003C_003E8__locals45.RpAEjJTvSpV.HpVar.HpV < 0 || (CS_0024_003C_003E8__locals45.RpAEjJTvSpV.HpVar.HpV == 0 && CS_0024_003C_003E8__locals45.RpAEjJTvSpV.HpVar.HitTimes > 0 && !P_1.IsMiss)))
		{
			uint id = CQfg9MZpeg6(CS_0024_003C_003E8__locals45.IIcEjdRcjKd).Id;
			if (id != 3018)
			{
				switch (id)
				{
				case 3081u:
					if (CS_0024_003C_003E8__locals45.IIcEjdRcjKd.OujEqzMTvJK() != P_1.OffenseId && !P_1.IsMiss && CS_0024_003C_003E8__locals45.RpAEjJTvSpV.HpVar.HpV < 0 && CS_0024_003C_003E8__locals45.RpAEjJTvSpV.HpVar.HitTimes > 0 && zaFg9f0A5yV.Add(CS_0024_003C_003E8__locals45.IIcEjdRcjKd))
					{
						SVKg9sp3q4t[CS_0024_003C_003E8__locals45.IIcEjdRcjKd] = CS_0024_003C_003E8__locals45.RpAEjJTvSpV.HpVar.HpLeft;
						Okvg94TY2xq(CS_0024_003C_003E8__locals45.IIcEjdRcjKd, resourceCounterState, 1, 1, P_4: true);
					}
					break;
				case 3317u:
				{
					bool flag = CS_0024_003C_003E8__locals45.RpAEjJTvSpV.HpVar.HpV < 0 && !P_1.IsMiss;
					if (flag)
					{
						byte skillType = P_1.SkillType;
						bool flag2 = ((skillType == 1 || skillType == 5) ? true : false);
						flag = flag2;
					}
					if (flag)
					{
						F8Fg9a8MyKu(CS_0024_003C_003E8__locals45.IIcEjdRcjKd, resourceCounterState, P_1, CS_0024_003C_003E8__locals45.RpAEjJTvSpV);
					}
					break;
				}
				}
			}
			else if (AYPg9cvfD3f(CS_0024_003C_003E8__locals45.IIcEjdRcjKd, 36) != 0 && (CS_0024_003C_003E8__locals45.RpAEjJTvSpV.HpVar.HpV < 0 || (CS_0024_003C_003E8__locals45.IIcEjdRcjKd.OujEqzMTvJK() != P_1.OffenseId && P_1.IsHurt && !P_1.IsMiss && CS_0024_003C_003E8__locals45.RpAEjJTvSpV.HpVar.HitTimes > 0)))
			{
				Ob7g9FrUh2D(CS_0024_003C_003E8__locals45.IIcEjdRcjKd, resourceCounterState, CS_0024_003C_003E8__locals45.RpAEjJTvSpV.HpVar, mvog9i98Tec(CS_0024_003C_003E8__locals45.IIcEjdRcjKd, P_1, CS_0024_003C_003E8__locals45.RpAEjJTvSpV));
			}
		}
		SVKg9sp3q4t[CS_0024_003C_003E8__locals45.IIcEjdRcjKd] = CS_0024_003C_003E8__locals45.RpAEjJTvSpV.HpVar.HpLeft;
	}

	private BattleDamageCalculator.DamageRange? mvog9i98Tec(Pet P_0, AttackResInfo P_1, AttackAffect P_2)
	{
		CallbackScope49_0 CS_0024_003C_003E8__locals27 = new CallbackScope49_0();
		CS_0024_003C_003E8__locals27.FisEjFIr9cO = P_0;
		CS_0024_003C_003E8__locals27.fKAEj7xIALc = P_1;
		CS_0024_003C_003E8__locals27.NLDEjnq4O6A = P_2;
		int num = ((CS_0024_003C_003E8__locals27.FisEjFIr9cO.OujEqzMTvJK() != CS_0024_003C_003E8__locals27.fKAEj7xIALc.OffenseId || CS_0024_003C_003E8__locals27.FisEjFIr9cO.j85EvgpAhT5() != CS_0024_003C_003E8__locals27.fKAEj7xIALc.OffenseIndex || CS_0024_003C_003E8__locals27.fKAEj7xIALc.SkillType != 1) ? 1 : 0);
		bool flag = (byte)num != 0;
		if (!flag)
		{
			uint skillId = CS_0024_003C_003E8__locals27.fKAEj7xIALc.SkillId;
			bool flag2 = ((skillId == 2855 || skillId - 2857 <= 1) ? true : false);
			flag = !flag2;
		}
		if (!flag)
		{
			HpVar hpVar = CS_0024_003C_003E8__locals27.NLDEjnq4O6A.HpVar;
			if ((object)hpVar != null && hpVar.HitTimes == 1 && hpVar.HpV < 0)
			{
				SpiritState spiritState = CQfg9MZpeg6(CS_0024_003C_003E8__locals27.FisEjFIr9cO);
				if (spiritState != null && spiritState.MaxHp > 0 && SVKg9sp3q4t.TryGetValue(CS_0024_003C_003E8__locals27.FisEjFIr9cO, out var value) && value <= spiritState.MaxHp && value + CS_0024_003C_003E8__locals27.NLDEjnq4O6A.HpVar.HpV == CS_0024_003C_003E8__locals27.NLDEjnq4O6A.HpVar.HpLeft && value * 4 >= spiritState.MaxHp * 3)
				{
					AttackAffect[] array = CS_0024_003C_003E8__locals27.fKAEj7xIALc.AttackAffects.Where(delegate(AttackAffect f)
					{
						HpVar hpVar2 = f.HpVar;
						if ((object)hpVar2 != null && hpVar2.HitTimes > 0 && hpVar2.HpV < 0)
						{
							if (f.Id == CS_0024_003C_003E8__locals27.FisEjFIr9cO.OujEqzMTvJK() && f.Index == CS_0024_003C_003E8__locals27.FisEjFIr9cO.j85EvgpAhT5())
							{
								return true;
							}
							if (f.Id == CS_0024_003C_003E8__locals27.fKAEj7xIALc.DefenseId)
							{
								return f.Index == CS_0024_003C_003E8__locals27.fKAEj7xIALc.DefenseIndex;
							}
							return false;
						}
						return false;
					}).ToArray();
					if (array.Length == 0 || array[0] != CS_0024_003C_003E8__locals27.NLDEjnq4O6A)
					{
						return null;
					}
					if (CS_0024_003C_003E8__locals27.fKAEj7xIALc.SkillId == 2855)
					{
						AttackAffect attackAffect = CS_0024_003C_003E8__locals27.fKAEj7xIALc.AttackAffects.TakeWhile((AttackAffect f) => f != CS_0024_003C_003E8__locals27.NLDEjnq4O6A).LastOrDefault((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals27.FisEjFIr9cO.OujEqzMTvJK() && f.Index == CS_0024_003C_003E8__locals27.FisEjFIr9cO.j85EvgpAhT5() && f.HpVar.HitTimes > 0);
						if (attackAffect == null || attackAffect.HpVar.HpV <= 0 || attackAffect.HpVar.HpLeft != value)
						{
							return null;
						}
						int num2 = spiritState.MaxHp - value;
						return new BattleDamageCalculator.DamageRange(10 + num2 / 5, 10 + (num2 + 4) / 5);
					}
					if (array.Length == 3 && !array.Skip(1).Any((AttackAffect f) => f.Id != CS_0024_003C_003E8__locals27.fKAEj7xIALc.DefenseId || f.Index != CS_0024_003C_003E8__locals27.fKAEj7xIALc.DefenseIndex || f.HpVar.HitTimes != 1) && array[1].HpVar.HpLeft != 0)
					{
						int num3 = spiritState.MaxHp * 3;
						int num4 = Math.Min(120, 50 + (value - (num3 + 3) / 4) * 45 / 100);
						int num5 = Math.Min(120, 50 + ((value - num3 / 4) * 45 + 99) / 100);
						int num6 = -array[1].HpVar.HpV;
						if (num6 < num4 || num6 > num5)
						{
							return null;
						}
						return new BattleDamageCalculator.DamageRange(num4, num5);
					}
					return null;
				}
			}
		}
		return null;
	}

	private void Ob7g9FrUh2D(Pet P_0, ResourceCounterState P_1, HpVar P_2, BattleDamageCalculator.DamageRange? P_3 = null)
	{
		int num = f1pg9rAjcds(P_0);
		int num2 = Math.Max(0, -P_2.HpV);
		P_1.kBCEvI0flTi++;
		P_1.mUDEvjTA3os = false;
		P_1.KpQEvZ7YYo3 |= P_2.HitTimes > 1;
		if (!P_1.tr5Evv01DTH && !P_1.KpQEvZ7YYo3 && P_2.HpLeft > 1)
		{
			int num3 = (P_1.ChwEvB0tgxA ? Math.Max(20, 70 - P_1.kBCEvI0flTi * 20) : Math.Min(50, P_1.kBCEvI0flTi * 20));
			int num4 = num3;
			BattleDamageCalculator.DamageRange damageRange = BattleDamageCalculator.aZdgY57yCjt(num2, P_1.mNdEvWlFjAj, num4);
			BattleDamageCalculator.DamageRange damageRange2 = BattleDamageCalculator.aZdgY57yCjt(num2, P_1.edTEvqJ2Uul, num4);
			int num5 = damageRange.Min;
			int num6 = damageRange2.Max;
			if (P_3.HasValue)
			{
				BattleDamageCalculator.DamageRange valueOrDefault = P_3.GetValueOrDefault();
				if (P_1.edTEvqJ2Uul == 0 && num2 >= valueOrDefault.Min * (100 - num4) / 100 && num2 <= (valueOrDefault.Max * (100 - num4) + 99) / 100)
				{
					num5 = Math.Max(num5, valueOrDefault.Min * num4 / 100);
					num6 = Math.Min(num6, valueOrDefault.Max * num4 / 100);
				}
			}
			P_1.hjGEveus36O = Math.Min(num, P_1.hjGEveus36O + ((AYPg9cvfD3f(P_0, 36) == 2) ? num5 : 0));
			P_1.m9TEviptYQy = Math.Min(num, P_1.m9TEviptYQy + num6);
			P_1.mNdEvWlFjAj = P_1.hjGEveus36O / 100;
			P_1.edTEvqJ2Uul = P_1.m9TEviptYQy / 100;
		}
		else
		{
			if (!P_1.ChwEvB0tgxA || P_2.HpLeft == 0)
			{
				P_1.hjGEveus36O = 0;
			}
			P_1.m9TEviptYQy = num;
			P_1.tr5Evv01DTH |= !P_1.ChwEvB0tgxA && P_2.HpLeft <= 1;
			P_1.E49EvUN1kEA = true;
			P_1.mNdEvWlFjAj = 0;
			P_1.edTEvqJ2Uul = num / 100;
		}
	}

	private void LiFg97Nex3b(Pet P_0, int P_1)
	{
		if (!EwUg92cviv9.TryGetValue(P_0, out var value) || !value.ChwEvB0tgxA || SVKg9sp3q4t.GetValueOrDefault(P_0) <= 0 || gJeg99h3KTJ.GetValueOrDefault(P_0.OujEqzMTvJK()) != P_0.j85EvgpAhT5())
		{
			return;
		}
		int num = f1pg9rAjcds(P_0);
		int num2 = P_1 * 100;
		int num3 = Math.Min(num, num2 + 99);
		if (num2 <= num)
		{
			if (num2 <= value.m9TEviptYQy && num3 >= value.hjGEveus36O)
			{
				value.hjGEveus36O = Math.Max(value.hjGEveus36O, num2);
				value.m9TEviptYQy = Math.Min(value.m9TEviptYQy, num3);
				value.mNdEvWlFjAj = (value.edTEvqJ2Uul = P_1);
				value.mUDEvjTA3os = true;
			}
			else
			{
				value.hjGEveus36O = 0;
				value.m9TEviptYQy = num;
				value.mUDEvjTA3os = false;
				value.mNdEvWlFjAj = (value.edTEvqJ2Uul = P_1);
			}
		}
	}

	private void Euig9n3TMfe(Pet P_0, AttackResInfo P_1, AttackAffect P_2)
	{
		CallbackScope52_0 CS_0024_003C_003E8__locals35 = new CallbackScope52_0();
		CS_0024_003C_003E8__locals35.Ef3EjlJ3w1r = P_2;
		CS_0024_003C_003E8__locals35.V14EjIObEqs = P_0;
		CS_0024_003C_003E8__locals35.LWAEjWiYCrY = P_1;
		bool flag = CS_0024_003C_003E8__locals35.V14EjIObEqs.OujEqzMTvJK() != CS_0024_003C_003E8__locals35.LWAEjWiYCrY.OffenseId || CS_0024_003C_003E8__locals35.V14EjIObEqs.j85EvgpAhT5() != CS_0024_003C_003E8__locals35.LWAEjWiYCrY.OffenseIndex;
		if (!flag)
		{
			uint skillId = CS_0024_003C_003E8__locals35.LWAEjWiYCrY.SkillId;
			bool flag2 = skillId - 2857 <= 1;
			flag = !flag2;
		}
		if (flag || CS_0024_003C_003E8__locals35.LWAEjWiYCrY.IsMiss || AYPg9cvfD3f(CS_0024_003C_003E8__locals35.V14EjIObEqs, 36) != 2)
		{
			return;
		}
		SpiritState spiritState = CQfg9MZpeg6(CS_0024_003C_003E8__locals35.V14EjIObEqs);
		if (spiritState == null || spiritState.Id != 3018 || !EwUg92cviv9.TryGetValue(CS_0024_003C_003E8__locals35.V14EjIObEqs, out var value) || value.tr5Evv01DTH || CS_0024_003C_003E8__locals35.Ef3EjlJ3w1r.HpVar.HpV <= 0 || !HealingAmountEstimator.HuGHogrRGe5(SVKg9sp3q4t.GetValueOrDefault(CS_0024_003C_003E8__locals35.V14EjIObEqs), spiritState.MaxHp, CS_0024_003C_003E8__locals35.Ef3EjlJ3w1r.HpVar))
		{
			return;
		}
		AttackAffect[] array = CS_0024_003C_003E8__locals35.LWAEjWiYCrY.AttackAffects.TakeWhile((AttackAffect f) => f != CS_0024_003C_003E8__locals35.Ef3EjlJ3w1r).Where(delegate(AttackAffect f)
		{
			HpVar hpVar2 = f.HpVar;
			if ((object)hpVar2 != null && hpVar2.HitTimes > 0 && hpVar2.HpV < 0)
			{
				if (f.Id == CS_0024_003C_003E8__locals35.V14EjIObEqs.OujEqzMTvJK() && f.Index == CS_0024_003C_003E8__locals35.V14EjIObEqs.j85EvgpAhT5())
				{
					return true;
				}
				if (f.Id == CS_0024_003C_003E8__locals35.LWAEjWiYCrY.DefenseId)
				{
					return f.Index == CS_0024_003C_003E8__locals35.LWAEjWiYCrY.DefenseIndex;
				}
				return false;
			}
			return false;
		}).ToArray();
		bool flag3 = array.Length == 1 && SVKg9sp3q4t[CS_0024_003C_003E8__locals35.V14EjIObEqs] * 4 < spiritState.MaxHp * 3;
		int num;
		if (array.Length == 3 && array[0].Id == CS_0024_003C_003E8__locals35.V14EjIObEqs.OujEqzMTvJK() && array[1].Id == CS_0024_003C_003E8__locals35.LWAEjWiYCrY.DefenseId)
		{
			HpVar hpVar = array[1].HpVar;
			num = (((object)hpVar != null && hpVar.HitTimes == 1 && hpVar.HpLeft > 0) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag4 = (byte)num != 0;
		if (!(flag3 || flag4) || array[^1].Id != CS_0024_003C_003E8__locals35.LWAEjWiYCrY.DefenseId || array[^1].HpVar.HitTimes != 1)
		{
			return;
		}
		AttackAffect attackAffect = array[^1];
		int? num2 = HealingAmountEstimator.csRHo0tnRyq(CS_0024_003C_003E8__locals35.LWAEjWiYCrY.MyDetreat, spiritState.HealingRate);
		if (FlatHealingMechanics.ghcgk60Dmwl(CeUg9NCGVlc, lsLgkEBVG4k, CS_0024_003C_003E8__locals35.LWAEjWiYCrY) || num2 != 100 || spiritState.TalentDisplayMarks.Values.Any(delegate(TalentDisplayMark m)
		{
			string key = m.Key;
			return (key == "healing_down" || key == "pandora_healing_flat") ? true : false;
		}))
		{
			return;
		}
		CS_0024_003C_003E8__locals35.NTfEjqiOsLv = -attackAffect.HpVar.HpV;
		CS_0024_003C_003E8__locals35.c7KEjvMq8bQ = CS_0024_003C_003E8__locals35.Ef3EjlJ3w1r.HpVar.HpV;
		int[] array2 = (from n in Enumerable.Range(value.hjGEveus36O, value.m9TEviptYQy - value.hjGEveus36O + 1)
			where Math.Min(180L, (long)CS_0024_003C_003E8__locals35.NTfEjqiOsLv * (long)n / 1000) == CS_0024_003C_003E8__locals35.c7KEjvMq8bQ
			select n).ToArray();
		if (array2.Length != 0)
		{
			value.hjGEveus36O = array2.Min();
			value.m9TEviptYQy = array2.Max();
			if (value.m9TEviptYQy < f1pg9rAjcds(CS_0024_003C_003E8__locals35.V14EjIObEqs) || value.hjGEveus36O == value.m9TEviptYQy)
			{
				value.E49EvUN1kEA = false;
			}
			value.qdiEvmGfxcl = $"第{yaugkbdPdyV}回合威力伤害{CS_0024_003C_003E8__locals35.NTfEjqiOsLv}，回复{CS_0024_003C_003E8__locals35.c7KEjvMq8bQ}点精力。";
		}
	}

	private void F8Fg9a8MyKu(Pet P_0, ResourceCounterState P_1, AttackResInfo P_2, AttackAffect P_3)
	{
		SpiritState spiritState = CQfg9MZpeg6(P_0);
		bool flag = ((IEnumerable<ushort>)spiritState.SkillIds).Contains((ushort)3699);
		if (!flag && spiritState.SkillIds.All((ushort id) => id != 0))
		{
			return;
		}
		bool flag2 = flag || P_1.to4Ev3FHmRJ;
		ResourceObservationKind resourceObservationKind = lRZg93owi1e(P_0, P_2, P_3);
		if (resourceObservationKind != (ResourceObservationKind)1)
		{
			long num = -P_3.HpVar.HpV;
			if (P_3.HpVar.HpLeft <= 1 && spiritState.MaxHp > 0 && SVKg9sp3q4t.TryGetValue(P_0, out var value) && value > 0)
			{
				num = Math.Min(num, value - P_3.HpVar.HpLeft);
			}
			if (flag2 && resourceObservationKind == (ResourceObservationKind)2)
			{
				P_1.XryEvFg5pet += num;
			}
			long? c1qEv7yWF3v = P_1.C1qEv7yWF3v;
			if (c1qEv7yWF3v.HasValue)
			{
				long valueOrDefault = c1qEv7yWF3v.GetValueOrDefault();
				P_1.C1qEv7yWF3v = valueOrDefault + num;
			}
		}
	}

	private ResourceObservationKind lRZg93owi1e(Pet P_0, AttackResInfo P_1, AttackAffect P_2)
	{
		CallbackScope55_0 CS_0024_003C_003E8__locals44 = new CallbackScope55_0();
		CS_0024_003C_003E8__locals44.Vb6EjtmtENq = P_0;
		CS_0024_003C_003E8__locals44.OrVEjw6U50g = P_1;
		object obj = BVsgk0gTUCS?.Skill(CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillId);
		CombatSkill combatSkill = (CombatSkill)obj;
		bool flag = combatSkill != null && combatSkill.DamageType == 3;
		bool flag2;
		if (!flag)
		{
			uint skillId = CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillId;
			flag2 = ((skillId == 566 || skillId == 3600) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return (ResourceObservationKind)1;
		}
		if (CS_0024_003C_003E8__locals44.Vb6EjtmtENq.OujEqzMTvJK() != CS_0024_003C_003E8__locals44.OrVEjw6U50g.OffenseId && CS_0024_003C_003E8__locals44.Vb6EjtmtENq.OujEqzMTvJK() == CS_0024_003C_003E8__locals44.OrVEjw6U50g.DefenseId && CS_0024_003C_003E8__locals44.Vb6EjtmtENq.j85EvgpAhT5() == CS_0024_003C_003E8__locals44.OrVEjw6U50g.DefenseIndex && P_2.HpVar.HitTimes == 1)
		{
			if (CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillId != 3809 || CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillType != 1 || CS_0024_003C_003E8__locals44.OrVEjw6U50g.IsMiss)
			{
				switch (CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillId)
				{
				default:
					flag = false;
					break;
				case 3022u:
				case 3498u:
				case 3700u:
				case 3814u:
					flag = true;
					break;
				}
				bool flag3 = flag;
				uint skillId = CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillId;
				flag = ((skillId == 3633 || skillId == 3813) ? true : false);
				flag2 = flag;
				if (!flag2)
				{
					uint skillId2 = CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillId;
					int num = ((skillId2 - 3601 <= 1 && CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillType == 1) ? 1 : 0);
					flag2 = (byte)num != 0;
				}
				bool flag4 = flag2;
				skillId = CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillId;
				flag2 = ((skillId == 3701 || skillId == 3838) ? true : false);
				bool flag5 = flag2;
				flag2 = CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillType == 1;
				if (flag2)
				{
					skillId = CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillId;
					flag = ((skillId == 2857 || skillId == 3493) ? true : false);
					flag2 = flag;
				}
				bool flag6 = flag2;
				if (CS_0024_003C_003E8__locals44.OrVEjw6U50g.IsMiss && (flag3 || flag4 || flag5))
				{
					return (ResourceObservationKind)1;
				}
				if (!(flag3 || flag4 || flag5 || flag6))
				{
					flag2 = CS_0024_003C_003E8__locals44.OrVEjw6U50g.IsMiss;
					if (flag2)
					{
						goto IL_0458;
					}
					if (combatSkill != null)
					{
						int damageType = combatSkill.DamageType;
						if ((uint)(damageType - 1) <= 1u && combatSkill.PowerValue > 0)
						{
							flag = true;
							goto IL_02fe;
						}
					}
					flag = false;
					goto IL_02fe;
				}
				AttackAffect[] RCtEjXOXBfO = CS_0024_003C_003E8__locals44.OrVEjw6U50g.AttackAffects.Where(delegate(AttackAffect f)
				{
					if (f.Id == CS_0024_003C_003E8__locals44.Vb6EjtmtENq.OujEqzMTvJK() && f.Index == CS_0024_003C_003E8__locals44.Vb6EjtmtENq.j85EvgpAhT5())
					{
						HpVar hpVar = f.HpVar;
						if ((object)hpVar != null && hpVar.HitTimes > 0)
						{
							return hpVar.HpV <= 0;
						}
						return false;
					}
					return false;
				}).ToArray();
				if (RCtEjXOXBfO.Length == 0 || RCtEjXOXBfO.Any((AttackAffect f) => f.HpVar.HitTimes != 1))
				{
					return (ResourceObservationKind)0;
				}
				if (flag6)
				{
					if (!CS_0024_003C_003E8__locals44.OrVEjw6U50g.IsMiss && RCtEjXOXBfO.Length == 2 && RCtEjXOXBfO[0].HpVar.HpLeft != 0)
					{
						if (CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillId != 2857 || CS_0024_003C_003E8__locals44.OrVEjw6U50g.AttackAffects.TakeWhile((AttackAffect f) => f != RCtEjXOXBfO[0]).Any(delegate(AttackAffect f)
						{
							if (f.Id == CS_0024_003C_003E8__locals44.OrVEjw6U50g.OffenseId && f.Index == CS_0024_003C_003E8__locals44.OrVEjw6U50g.OffenseIndex)
							{
								HpVar hpVar = f.HpVar;
								if ((object)hpVar != null && hpVar.HitTimes > 0)
								{
									return hpVar.HpV < 0;
								}
								return false;
							}
							return false;
						}))
						{
							if (CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillId == 3493)
							{
								SpiritState spiritState = CQfg9MZpeg6(CS_0024_003C_003E8__locals44.Vb6EjtmtENq);
								if (spiritState == null || spiritState.MaxHp <= 0 || 2 * RCtEjXOXBfO[0].HpVar.HpLeft >= spiritState.MaxHp)
								{
									return (ResourceObservationKind)0;
								}
							}
							if (P_2 != RCtEjXOXBfO[(CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillId == 2857) ? 1u : 0u])
							{
								return (ResourceObservationKind)1;
							}
							return (ResourceObservationKind)2;
						}
						return (ResourceObservationKind)0;
					}
					return (ResourceObservationKind)0;
				}
				if (!flag3)
				{
					if (!flag4)
					{
						if (RCtEjXOXBfO.Length != 1)
						{
							return (ResourceObservationKind)0;
						}
						return (ResourceObservationKind)2;
					}
					if (RCtEjXOXBfO[0] != P_2)
					{
						return (ResourceObservationKind)1;
					}
					return (ResourceObservationKind)2;
				}
				if (RCtEjXOXBfO[^1] == P_2)
				{
					if ((RCtEjXOXBfO.Length != 1 || (P_2.HpVar.HpLeft != 0 && CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillId != 3498 && (CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillId != 3700 || !CS_0024_003C_003E8__locals44.OrVEjw6U50g.AttackAffects.Any((AttackAffect f) => f.IsPp && f.Id == CS_0024_003C_003E8__locals44.OrVEjw6U50g.OffenseId && f.Index == CS_0024_003C_003E8__locals44.OrVEjw6U50g.OffenseIndex)))) && !RCtEjXOXBfO.Take(RCtEjXOXBfO.Length - 1).Any((AttackAffect f) => f.HpVar.HpLeft == 0))
					{
						return (ResourceObservationKind)2;
					}
					return (ResourceObservationKind)0;
				}
				return (ResourceObservationKind)1;
			}
			AttackAffect[] array = CS_0024_003C_003E8__locals44.OrVEjw6U50g.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals44.Vb6EjtmtENq.OujEqzMTvJK() && f.Index == CS_0024_003C_003E8__locals44.Vb6EjtmtENq.j85EvgpAhT5() && f.HpVar.HitTimes > 0 && f.HpVar.HpV <= 0).ToArray();
			int num2 = Array.FindIndex(array, (AttackAffect f) => f.HpVar.HpV < -150);
			flag = ((num2 < 0 || num2 > 1) ? true : false);
			if (flag || array.Length - num2 > 2 || array.Any((AttackAffect f) => f.HpVar.HitTimes != 1) || (num2 == 1 && array[0].HpVar.HpV < -60) || (array[^1] != array[num2] && array[^1].HpVar.HpV < -150))
			{
				return (ResourceObservationKind)0;
			}
			if (array[num2] != P_2)
			{
				return (ResourceObservationKind)1;
			}
			return (ResourceObservationKind)2;
		}
		return (ResourceObservationKind)0;
		IL_0458:
		if (!flag2)
		{
			CS_0024_003C_003E8__locals44.c18EjCEiQBB = combatSkill.Description;
			if (CS_0024_003C_003E8__locals44.OrVEjw6U50g.SkillId != 559 && !new string[5] { "固伤", "固定伤害", "波及", "反弹", "反伤" }.Any((string word) => CS_0024_003C_003E8__locals44.c18EjCEiQBB.Contains(word, StringComparison.Ordinal)))
			{
				return (ResourceObservationKind)2;
			}
			return (ResourceObservationKind)0;
		}
		return (ResourceObservationKind)0;
		IL_02fe:
		flag2 = !flag;
		goto IL_0458;
	}

	private void oBbg9VHOnCA(BuffAffect P_0)
	{
		if (TTjgkGeMMtW.TryGetValue(new Pet(P_0.Id, P_0.Index), out var value) && P_0.IsRemove != 0)
		{
			value.oR8EBHRiqO7.Remove(P_0.BuffId);
		}
		string item = JsonSerializer.Serialize(new
		{
			Buff = true,
			Id = P_0.Id,
			Index = P_0.Index,
			HpVar = P_0.HpVar
		});
		if ((P_0.HpVar.HitTimes == 0 && P_0.HpVar.HpV == 0) || !cXbg9zQdruy.Add(item))
		{
			return;
		}
		Pet pet = new Pet(P_0.Id, P_0.Index);
		if (oBVgkK5rk75)
		{
			JS3g9Z7f3hP(pet, P_0.HpVar);
		}
		if (P_0.HpVar.HpV < 0 && gJeg99h3KTJ.GetValueOrDefault(pet.OujEqzMTvJK()) == pet.j85EvgpAhT5())
		{
			SpiritState spiritState = CQfg9MZpeg6(pet);
			if (spiritState != null && spiritState.Id == 3018 && AYPg9cvfD3f(pet, 36) != 0)
			{
				ResourceCounterState resourceCounterState = X2Tg95w5cvj(pet);
				if (resourceCounterState != null)
				{
					Ob7g9FrUh2D(pet, resourceCounterState, P_0.HpVar);
				}
			}
		}
		SVKg9sp3q4t[pet] = P_0.HpVar.HpLeft;
	}

	public bool BeginDecision(uint round)
	{
		if (round <= NQHgkyt8RAi || EwUg92cviv9.Count == 0)
		{
			return false;
		}
		NQHgkyt8RAi = round;
		ESRg9W4wt1m();
		return true;
	}

	private void oARg9lxcuFY()
	{
		foreach (SpiritState item in CeUg9NCGVlc.MySpirits.Concat(CeUg9NCGVlc.RivalSpirits))
		{
			string[] array = new string[6] { "field-resource/fox", "field-resource/deer", "field-resource/rabbit", "field-resource/sun", "field-resource/gold", "field-resource/sly" };
			foreach (string key in array)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
	}

	private void YCgg9I7YXKS(Pet P_0, ResourceCounterState P_1, AttackResInfo P_2)
	{
		CallbackScope59_0 CS_0024_003C_003E8__locals13 = new CallbackScope59_0();
		CS_0024_003C_003E8__locals13.F4cEjNtgdy8 = P_2;
		CS_0024_003C_003E8__locals13.A67Ej2q9VYP = P_0;
		if (P_1.hjGEveus36O == P_1.m9TEviptYQy)
		{
			return;
		}
		(uint, int, bool)? rtHEvawJqdd = P_1.rtHEvawJqdd;
		if (!rtHEvawJqdd.HasValue)
		{
			return;
		}
		(uint, int, bool) valueOrDefault = rtHEvawJqdd.GetValueOrDefault();
		if (AYPg9cvfD3f(CS_0024_003C_003E8__locals13.A67Ej2q9VYP, 47) != 2)
		{
			return;
		}
		SpiritState spiritState = CQfg9MZpeg6(CS_0024_003C_003E8__locals13.A67Ej2q9VYP);
		if (spiritState == null || HealingAmountEstimator.csRHo0tnRyq(CS_0024_003C_003E8__locals13.F4cEjNtgdy8.MyDetreat, spiritState.HealingRate) != 100 || HealingAmountEstimator.qhFHoHdKlDT(spiritState, lsLgkEBVG4k, CS_0024_003C_003E8__locals13.F4cEjNtgdy8) != 0 || FlatHealingMechanics.ghcgk60Dmwl(CeUg9NCGVlc, lsLgkEBVG4k, CS_0024_003C_003E8__locals13.F4cEjNtgdy8))
		{
			return;
		}
		HpVar[] array = (from f in CS_0024_003C_003E8__locals13.F4cEjNtgdy8.AttackAffects.TakeWhile((AttackAffect f) => f.Id != CS_0024_003C_003E8__locals13.F4cEjNtgdy8.DefenseId || f.Index != CS_0024_003C_003E8__locals13.F4cEjNtgdy8.DefenseIndex || f.HpVar.HpV >= 0)
			where f.Id == CS_0024_003C_003E8__locals13.A67Ej2q9VYP.OujEqzMTvJK() && f.Index == CS_0024_003C_003E8__locals13.A67Ej2q9VYP.j85EvgpAhT5() && f.HpVar.HitTimes > 0
			select f.HpVar).ToArray();
		if (array.Length != 2 || !HealingAmountEstimator.HuGHogrRGe5(valueOrDefault.Item2, spiritState.MaxHp, array[0]) || !HealingAmountEstimator.HuGHogrRGe5(array[0].HpLeft, spiritState.MaxHp, array[1]))
		{
			return;
		}
		int num = array[0].HpV / 10;
		int num2 = array[1].HpV;
		bool flag = ((num < 0 || num > 9) ? true : false);
		if (!flag && num * 10 == array[0].HpV && num2 == Math.Min(9, num + 1))
		{
			if (!valueOrDefault.Item3 && zaFg9f0A5yV.Contains(CS_0024_003C_003E8__locals13.A67Ej2q9VYP))
			{
				num2 = Math.Min(9, num2 + 1);
			}
			if (num2 >= P_1.hjGEveus36O && num2 <= P_1.m9TEviptYQy)
			{
				P_1.hjGEveus36O = (P_1.m9TEviptYQy = num2);
			}
		}
	}

	private void ESRg9W4wt1m()
	{
		oARg9lxcuFY();
		foreach (KeyValuePair<Pet, ResourceCounterState> item in EwUg92cviv9)
		{
			item.Deconstruct(out var key, out var value);
			Pet p_ = key;
			ResourceCounterState resourceCounterState = value;
			SpiritState spiritState = CQfg9MZpeg6(p_);
			if (spiritState == null)
			{
				continue;
			}
			ResourceEffectObservation n3XEvlwu62t = resourceCounterState.N3XEvlwu62t;
			if (n3XEvlwu62t != null && n3XEvlwu62t.UN9EvsVCp3D)
			{
				string text = ((n3XEvlwu62t.gaXEvkn4tnn == n3XEvlwu62t.nmTEvpAfaOu) ? $"狡黠{n3XEvlwu62t.gaXEvkn4tnn}/3" : "狡黠");
				spiritState.TalentDisplayMarks["field-resource/sly"] = BloodlineResourceDefinition.nhnHuaetvGU.eKjHuOQIt5J(text + "\n① 主动先手使用任意技能，对手后手打出的普通相性威力伤害减半。\n② 本局首次上场获得3层，上限3层。换下保留，返场沿用剩余层数。\n③ 打出的伤害被抵抗时，加1层，再按当前层数回复精力，每层1点。\n④ 自己抵抗对手伤害时，先加1层并按当前层数回复精力，再结算伤害。\n⑤ 有印记时，若受到的克制伤害原本超过100点，消耗1层，本次最多受100点伤害。", text);
			}
			if (spiritState.Id == 3353)
			{
				if ((resourceCounterState.hjGEveus36O == resourceCounterState.m9TEviptYQy || resourceCounterState.hjGEveus36O > 0) && gJeg99h3KTJ.GetValueOrDefault(p_.OujEqzMTvJK()) == p_.j85EvgpAhT5() && !spiritState.Died)
				{
					object obj = ((resourceCounterState.hjGEveus36O == resourceCounterState.m9TEviptYQy) ? $"炎阳{resourceCounterState.hjGEveus36O}层" : "炎阳");
					string text2 = (string)obj;
					spiritState.TalentDisplayMarks["field-resource/sun"] = BloodlineResourceDefinition.zr3HuVC7tb8.eKjHuOQIt5J(text2 + "\n祓魔龙鳞期间受控转化加层，击败对手置为3层。振臂摧山额外回合无异常时加1层，自身换下清零。", text2);
				}
			}
			else if (spiritState.Id == 3332)
			{
				string text3 = ((resourceCounterState.hjGEveus36O == resourceCounterState.m9TEviptYQy) ? $"灵力{resourceCounterState.hjGEveus36O}" : "灵力");
				spiritState.TalentDisplayMarks["field-resource/gold"] = BloodlineResourceDefinition.wQLHu3WNZbR.eKjHuOQIt5J(text3 + "\n灵曜按造成的威力伤害获得30%灵力，芬芳环境翻倍。单次最多200，整局最多700，换下保留。\n超过700的部分转为护盾，护盾最多200。成功从无天气环境或其他环境召唤芬芳后，免疫负面至下一次主动使用威力技能，该招追加最多200点魔法固伤。", text3);
			}
			else if (spiritState.Id == 3081)
			{
				string text4 = ((AYPg9cvfD3f(p_, 47) != 2) ? "" : ((resourceCounterState.hjGEveus36O != resourceCounterState.m9TEviptYQy) ? "尾数" : $"尾数{resourceCounterState.hjGEveus36O}·威增{resourceCounterState.hjGEveus36O * 5}%"));
				uint num = Math.Max(yaugkbdPdyV, NQHgkyt8RAi);
				string text5 = ((resourceCounterState.kY0EvnGNkHj <= num) ? "" : $"展诗会舞：剩余{resourceCounterState.kY0EvnGNkHj - num}回合，威力技能＋30点。");
				string text6 = ((text4.Length > 0) ? text4 : text5) + "\n雷鸣千古：每回合实际受伤一次、每次主动用技能各得1尾，上限9；零伤害不加受击尾，带出技能不算主动。对方换下保留，自身换下清零。\n威增表示血脉对威力伤害与双抗的加成，每尾提升5%。\n承伤减免75−尾数×5点；单段承伤上限为最大精力×（20%＋尾数×5%）。\n驰援北斗：基础120＋尾数×10点威力；展诗会舞生效时再加30点威力。\n展诗会舞：6回合内变化技能（含带出）全队回25；实际HP/PP只认服务端。";
				if (text5.Length > 0 && text4.Length > 0)
				{
					text6 = text6 + "\n" + text5;
				}
				if (resourceCounterState.qdiEvmGfxcl.Length > 0)
				{
					text6 = text6 + "\n" + resourceCounterState.qdiEvmGfxcl;
				}
				spiritState.TalentDisplayMarks["field-resource/fox"] = new TalentDisplayMark("thunder_tail", text6, null, HoverOnly: true, text4);
			}
			else if (spiritState.Id == 3018)
			{
				int num2 = AYPg9cvfD3f(p_, 36);
				if (num2 == 0)
				{
					continue;
				}
				int num3 = Math.Min(150, resourceCounterState.hjGEveus36O / 4);
				int num4 = Math.Min(150, resourceCounterState.m9TEviptYQy / 4);
				string text7 = "";
				if (num2 == 2)
				{
					if (resourceCounterState.hjGEveus36O == resourceCounterState.m9TEviptYQy || (!resourceCounterState.ChwEvB0tgxA && !resourceCounterState.tr5Evv01DTH && !resourceCounterState.E49EvUN1kEA))
					{
						text7 = $"灵气{resourceCounterState.m9TEviptYQy}·增威{num4}点";
					}
					else
					{
						bool flag = resourceCounterState.mUDEvjTA3os && resourceCounterState.hjGEveus36O / 100 == resourceCounterState.m9TEviptYQy / 100;
						object obj2 = (flag ? $"灵气{resourceCounterState.hjGEveus36O / 100 * 100}+" : "灵气");
						text7 = (string)obj2;
						if (num3 != num4)
						{
							if (flag)
							{
								text7 += $"·增威{num3}~{num4}点";
							}
						}
						else
						{
							text7 += $"·增威{num3}点";
						}
					}
				}
				string text8 = text7 + "\n灵珏御光：每满4层灵气增威1点，最多150点。灵气最多为最大精力、上限650，换下保留。\n灵气不足300时，每次主动使用技能＋30；远举云中续段不重复增加。\n每轮逐段减伤20%/40%/50%，通灵后为50%/30%/20%。自伤也加灵气，每段减免单独舍去小数。每满100层刷新1点盾。\n按威力伤害×灵气×0.1%回复精力，上限180；不与华采若英低血量＋40%伤害混算。\n通灵保命全局最多一次：消费致命伤害等额灵气；未阵亡才有后续回复。";
				if (resourceCounterState.qdiEvmGfxcl.Length > 0)
				{
					text8 = text8 + "\n" + resourceCounterState.qdiEvmGfxcl;
				}
				spiritState.TalentDisplayMarks["field-resource/deer"] = new TalentDisplayMark("jade_deer", text8, null, HoverOnly: true, text7);
			}
			else
			{
				if (spiritState.Id != 3317 || (!((IEnumerable<ushort>)spiritState.SkillIds).Contains((ushort)3699) && (!resourceCounterState.to4Ev3FHmRJ || spiritState.SkillIds.All((ushort id) => id != 0))))
				{
					continue;
				}
				TimeWheelProgress timeWheelProgress = new TimeWheelProgress(resourceCounterState.XryEvFg5pet, resourceCounterState.C1qEv7yWF3v, spiritState.MaxHp);
				string display = timeWheelProgress.Display;
				string text9 = ((display != null) ? ("时轮值：" + display) : timeWheelProgress.BonusText);
				string text10 = text9 + "\n来源：携带蹁若棄云，累计本次在场受到的威力伤害；无需主动开防控或觉醒血脉。自身换下清零，对方换下不清。\n" + timeWheelProgress.Tip;
				if (timeWheelProgress.Display != null)
				{
					string bonusText = timeWheelProgress.BonusText;
					if (bonusText != null && bonusText.Length > 0)
					{
						text10 = text10 + "\n" + bonusText;
					}
				}
				spiritState.TalentDisplayMarks["field-resource/rabbit"] = new TalentDisplayMark("time_wheel", text10, null, HoverOnly: true, text9)
				{
					TimeWheel = timeWheelProgress
				};
			}
		}
	}

	public Readout? Read(uint uid, byte index)
	{
		if (!EwUg92cviv9.TryGetValue(new Pet(uid, index), out var value))
		{
			return null;
		}
		return new Readout(value.hjGEveus36O, value.m9TEviptYQy, value.XryEvFg5pet, value.C1qEv7yWF3v);
	}

	private static void dOBg9qGWCNd(ResourceCounterState P_0, int P_1, int P_2)
	{
		P_0.hjGEveus36O = Math.Min(700, P_0.hjGEveus36O + P_1);
		P_0.m9TEviptYQy = Math.Min(700, P_0.m9TEviptYQy + P_2);
	}

	private void Jofg9voAL9i(AttackResInfo P_0)
	{
		if (P_0.Weather != 0 && cXbg9zQdruy.Add($"gold-weather/{P_0.OffenseId}/{P_0.OffenseIndex}/{P_0.SkillId}/{P_0.Weather}/{P_0.SkillBgFlag}"))
		{
			pANgkuGL6DC = ((P_0.SkillBgFlag != 0) ? P_0.Weather : 0);
		}
	}

	private void M3Vg9B3GThk(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope73_0 CS_0024_003C_003E8__locals22 = new CallbackScope73_0();
		CS_0024_003C_003E8__locals22.tLyEjpjqYfG = P_1;
		CS_0024_003C_003E8__locals22.qfIEjs2l5V8 = P_0;
		ResourceCounterState resourceCounterState = X2Tg95w5cvj(CS_0024_003C_003E8__locals22.qfIEjs2l5V8);
		SpiritState spiritState = CQfg9MZpeg6(CS_0024_003C_003E8__locals22.qfIEjs2l5V8);
		int valueOrDefault = SVKg9sp3q4t.GetValueOrDefault(CS_0024_003C_003E8__locals22.qfIEjs2l5V8);
		if (CS_0024_003C_003E8__locals22.tLyEjpjqYfG.SkillId == 3735 && !CS_0024_003C_003E8__locals22.tLyEjpjqYfG.IsMiss)
		{
			resourceCounterState.wUgEvVs3oBf = yaugkbdPdyV + 6;
		}
		if (CS_0024_003C_003E8__locals22.tLyEjpjqYfG.SkillId == 3738 && (CS_0024_003C_003E8__locals22.tLyEjpjqYfG.Weather == 9 || (!CS_0024_003C_003E8__locals22.tLyEjpjqYfG.IsMiss && valueOrDefault > 0 && valueOrDefault == spiritState.MaxHp)))
		{
			dOBg9qGWCNd(resourceCounterState, 100, 100);
		}
		if (CS_0024_003C_003E8__locals22.tLyEjpjqYfG.SkillId != 3736 || CS_0024_003C_003E8__locals22.tLyEjpjqYfG.IsMiss)
		{
			return;
		}
		int valueOrDefault2 = SVKg9sp3q4t.GetValueOrDefault(new Pet(CS_0024_003C_003E8__locals22.tLyEjpjqYfG.DefenseId, CS_0024_003C_003E8__locals22.tLyEjpjqYfG.DefenseIndex));
		if (valueOrDefault <= 0 || valueOrDefault2 <= 0)
		{
			dOBg9qGWCNd(resourceCounterState, 0, 100);
		}
		else if (valueOrDefault < valueOrDefault2)
		{
			dOBg9qGWCNd(resourceCounterState, 100, 100);
		}
		AttackAffect attackAffect = CS_0024_003C_003E8__locals22.tLyEjpjqYfG.AttackAffects.TakeWhile((AttackAffect f) => f.Id != CS_0024_003C_003E8__locals22.tLyEjpjqYfG.DefenseId || f.Index != CS_0024_003C_003E8__locals22.tLyEjpjqYfG.DefenseIndex || f.HpVar.HpV >= 0).FirstOrDefault((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals22.qfIEjs2l5V8.OujEqzMTvJK() && f.Index == CS_0024_003C_003E8__locals22.qfIEjs2l5V8.j85EvgpAhT5() && f.HpVar.HitTimes > 0 && f.HpVar.HpV > 0);
		if (attackAffect == null || !HealingAmountEstimator.HuGHogrRGe5(valueOrDefault, spiritState.MaxHp, attackAffect.HpVar) || FlatHealingMechanics.ghcgk60Dmwl(CeUg9NCGVlc, lsLgkEBVG4k, CS_0024_003C_003E8__locals22.tLyEjpjqYfG))
		{
			return;
		}
		int? num = HealingAmountEstimator.csRHo0tnRyq(CS_0024_003C_003E8__locals22.tLyEjpjqYfG.MyDetreat, spiritState.HealingRate);
		if (!num.HasValue)
		{
			return;
		}
		int valueOrDefault3 = num.GetValueOrDefault();
		num = HealingAmountEstimator.qhFHoHdKlDT(spiritState, lsLgkEBVG4k, CS_0024_003C_003E8__locals22.tLyEjpjqYfG);
		if (!num.HasValue)
		{
			return;
		}
		int valueOrDefault4 = num.GetValueOrDefault();
		(int, int)? tuple = HealingAmountEstimator.uw5HoEeNM5s(attackAffect.HpVar.HpV, 700, 5, 60, valueOrDefault3, valueOrDefault4);
		if (tuple.HasValue)
		{
			(int, int) valueOrDefault5 = tuple.GetValueOrDefault();
			if (valueOrDefault5.Item1 <= resourceCounterState.m9TEviptYQy && resourceCounterState.hjGEveus36O <= valueOrDefault5.Item2)
			{
				resourceCounterState.hjGEveus36O = Math.Max(resourceCounterState.hjGEveus36O, valueOrDefault5.Item1);
				resourceCounterState.m9TEviptYQy = Math.Min(resourceCounterState.m9TEviptYQy, valueOrDefault5.Item2);
			}
		}
	}

	private void JqIg9jgPI6Y(Pet P_0, Pet P_1, AttackResInfo P_2, AttackAffect P_3)
	{
		CallbackScope74_0 CS_0024_003C_003E8__locals7 = new CallbackScope74_0();
		CS_0024_003C_003E8__locals7.QCiEjAF5Wto = P_1;
		JS3g9Z7f3hP(CS_0024_003C_003E8__locals7.QCiEjAF5Wto, P_3.HpVar);
		int num = ((P_0.OujEqzMTvJK() == CS_0024_003C_003E8__locals7.QCiEjAF5Wto.OujEqzMTvJK()) ? 1 : ((CS_0024_003C_003E8__locals7.QCiEjAF5Wto != new Pet(P_2.DefenseId, P_2.DefenseIndex)) ? 1 : 0));
		bool flag = (byte)num != 0;
		if (!flag)
		{
			byte skillType = P_2.SkillType;
			if (skillType == 1 || skillType != 5)
			{
			}
			bool flag2 = false;
			flag = !flag2;
		}
		if (flag || P_2.IsMiss)
		{
			return;
		}
		HpVar hpVar = P_3.HpVar;
		if ((object)hpVar == null || hpVar.HpV >= 0 || hpVar.HitTimes <= 0)
		{
			return;
		}
		SpiritState spiritState = CQfg9MZpeg6(P_0);
		if (spiritState == null || spiritState.Id != 3332 || AYPg9cvfD3f(P_0, 113) == 0 || !EwUg92cviv9.TryGetValue(P_0, out var value))
		{
			return;
		}
		ResourceObservationKind resourceObservationKind = lRZg93owi1e(CS_0024_003C_003E8__locals7.QCiEjAF5Wto, P_2, P_3);
		uint skillId = P_2.SkillId;
		if (skillId - 3735 <= 1)
		{
			return;
		}
		AttackAffect[] array = P_2.AttackAffects.Where(delegate(AttackAffect f)
		{
			if (f.Id == CS_0024_003C_003E8__locals7.QCiEjAF5Wto.OujEqzMTvJK() && f.Index == CS_0024_003C_003E8__locals7.QCiEjAF5Wto.j85EvgpAhT5())
			{
				HpVar hpVar2 = f.HpVar;
				if ((object)hpVar2 != null && hpVar2.HitTimes > 0)
				{
					return hpVar2.HpV <= 0;
				}
				return false;
			}
			return false;
		}).ToArray();
		if (P_2.SkillId == 3738)
		{
			if (array[0] != P_3)
			{
				return;
			}
			resourceObservationKind = (ResourceObservationKind)2;
		}
		else if (P_2.SkillId != 3737)
		{
			if (resourceObservationKind == (ResourceObservationKind)2 && array.Length > 1)
			{
				resourceObservationKind = (ResourceObservationKind)0;
			}
			if (resourceObservationKind == (ResourceObservationKind)1)
			{
				return;
			}
		}
		else
		{
			AttackAffect[] array2 = array.Where((AttackAffect f) => f.HpVar.HpV < -200 && f.HpVar.HitTimes == 1).ToArray();
			if (array2.Length == 1)
			{
				if (array2[0] != P_3)
				{
					return;
				}
				resourceObservationKind = (ResourceObservationKind)2;
			}
			else
			{
				resourceObservationKind = ((array.Length == 1 && P_3.HpVar.HpLeft > 0) ? ((ResourceObservationKind)2) : ((ResourceObservationKind)0));
			}
		}
		int val = -P_3.HpVar.HpV * ((pANgkuGL6DC == 16) ? 60 : 30) / 100;
		bool flag3 = resourceObservationKind == (ResourceObservationKind)2 && AYPg9cvfD3f(P_0, 113) == 2 && P_3.HpVar.HitTimes == 1;
		dOBg9qGWCNd(value, flag3 ? Math.Min(200, val) : 0, Math.Min(200 * P_3.HpVar.HitTimes, val));
	}

	private void JS3g9Z7f3hP(Pet P_0, HpVar P_1)
	{
		if ((object)P_1 != null && P_1.HpV < 0 && P_1.HpLeft > 0)
		{
			SpiritState spiritState = CQfg9MZpeg6(P_0);
			if (spiritState != null && spiritState.Id == 3332 && spiritState.MaxHp > 0 && P_1.HpLeft * 2 <= spiritState.MaxHp && gJeg99h3KTJ.GetValueOrDefault(P_0.OujEqzMTvJK()) == P_0.j85EvgpAhT5() && EwUg92cviv9.TryGetValue(P_0, out var value) && value.wUgEvVs3oBf >= yaugkbdPdyV && value.wUgEvVs3oBf != 0)
			{
				int num = spiritState.MaxHp - P_1.HpLeft;
				value.hjGEveus36O = ((P_1.HitTimes <= 1) ? Math.Max(0, value.hjGEveus36O - num) : 0);
				value.m9TEviptYQy = Math.Max(0, value.m9TEviptYQy - num);
			}
		}
	}

	private void kVig9UkA1Hi()
	{
		foreach (var (pet2, resourceCounterState2) in EwUg92cviv9)
		{
			if (resourceCounterState2.wUgEvVs3oBf < yaugkbdPdyV || resourceCounterState2.wUgEvVs3oBf == 0 || gJeg99h3KTJ.GetValueOrDefault(pet2.OujEqzMTvJK()) != pet2.j85EvgpAhT5() || SVKg9sp3q4t.GetValueOrDefault(pet2) <= 0 || !cXbg9zQdruy.Add($"gold-end/{pet2}"))
			{
				continue;
			}
			CombatCatalog bVsgk0gTUCS = BVsgk0gTUCS;
			object obj;
			if (bVsgk0gTUCS == null)
			{
				obj = null;
			}
			else
			{
				CombatWeather combatWeather = bVsgk0gTUCS.Weather(pANgkuGL6DC);
				obj = ((combatWeather != null) ? combatWeather.Tooltip.Split('：')[0] : null);
			}
			string text = (string)obj;
			int num = pANgkuGL6DC;
			if (num != 0 && num != 21 && num != 100 && 0 == 0 && (text == null || !text.EndsWith("天气", StringComparison.Ordinal)))
			{
				if (pANgkuGL6DC != 16 && pANgkuGL6DC != 9 && (text == null || !text.EndsWith("环境", StringComparison.Ordinal)))
				{
					dOBg9qGWCNd(resourceCounterState2, 0, 100);
				}
			}
			else
			{
				dOBg9qGWCNd(resourceCounterState2, 100, 100);
			}
		}
	}

	private void gO7g9m0c2ic(Pet P_0, Pet P_1, AttackResInfo P_2, AttackAffect P_3)
	{
		CallbackScope81_0 CS_0024_003C_003E8__locals31 = new CallbackScope81_0();
		CS_0024_003C_003E8__locals31.KLSEjz7BmCP = P_3;
		byte skillType = P_2.SkillType;
		bool flag = ((skillType == 1 || skillType == 5) ? true : false);
		if (!flag || P_2.IsMiss || CS_0024_003C_003E8__locals31.KLSEjz7BmCP.HpVar.HitTimes == 0 || P_0.OujEqzMTvJK() == P_2.DefenseId)
		{
			return;
		}
		CS_0024_003C_003E8__locals31.JeFEZb20OFl = new Pet(P_2.DefenseId, P_2.DefenseIndex);
		if (gJeg99h3KTJ.GetValueOrDefault(CS_0024_003C_003E8__locals31.JeFEZb20OFl.OujEqzMTvJK()) != CS_0024_003C_003E8__locals31.JeFEZb20OFl.j85EvgpAhT5())
		{
			return;
		}
		ResourceEffectObservation resourceEffectObservation = EwUg92cviv9.GetValueOrDefault(P_0)?.N3XEvlwu62t;
		object obj = EwUg92cviv9.GetValueOrDefault(CS_0024_003C_003E8__locals31.JeFEZb20OFl)?.N3XEvlwu62t;
		ResourceEffectObservation resourceEffectObservation2 = (ResourceEffectObservation)obj;
		if (resourceEffectObservation == null && resourceEffectObservation2 == null)
		{
			return;
		}
		ResourceObservationKind resourceObservationKind;
		bool flag2;
		if (CS_0024_003C_003E8__locals31.KLSEjz7BmCP.HpVar.HpV <= 0)
		{
			flag = P_1 != CS_0024_003C_003E8__locals31.JeFEZb20OFl;
			if (!flag)
			{
				sbyte restrainType = CS_0024_003C_003E8__locals31.KLSEjz7BmCP.RestrainType;
				flag2 = (((uint)(restrainType - -3) <= 1u || (uint)(restrainType - 2) <= 1u) ? true : false);
				flag = !flag2;
			}
			if (flag)
			{
				return;
			}
			resourceObservationKind = lRZg93owi1e(CS_0024_003C_003E8__locals31.JeFEZb20OFl, P_2, CS_0024_003C_003E8__locals31.KLSEjz7BmCP);
			uint skillId = P_2.SkillId;
			if (skillId > 3230)
			{
				if (skillId == 3243 || skillId == 3676)
				{
					goto IL_02f5;
				}
			}
			else if (skillId == 2542 || skillId == 3230)
			{
				goto IL_02f5;
			}
			flag = false;
			goto IL_0779;
		}
		object obj2 = ((!(P_1 == P_0)) ? ((P_1 == CS_0024_003C_003E8__locals31.JeFEZb20OFl) ? resourceEffectObservation2 : null) : resourceEffectObservation);
		ResourceEffectObservation resourceEffectObservation3 = (ResourceEffectObservation)obj2;
		int num = ((resourceEffectObservation3 == null || CS_0024_003C_003E8__locals31.KLSEjz7BmCP.HpVar.HpV > 3) ? 1 : 0);
		flag = (byte)num != 0;
		if (!flag)
		{
			switch (P_2.SkillId)
			{
			default:
				flag2 = false;
				break;
			case 1452u:
			case 2542u:
			case 3243u:
			case 3676u:
				flag2 = true;
				break;
			}
			flag = !flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = CQfg9MZpeg6(P_1);
		if (spiritState == null || !HealingAmountEstimator.HuGHogrRGe5(SVKg9sp3q4t.GetValueOrDefault(P_1), spiritState.MaxHp, CS_0024_003C_003E8__locals31.KLSEjz7BmCP.HpVar))
		{
			return;
		}
		byte p_ = ((!(P_1 == P_0)) ? P_2.OtherDetreat : P_2.MyDetreat);
		if (HealingAmountEstimator.csRHo0tnRyq(p_, spiritState.HealingRate) == 100 && HealingAmountEstimator.qhFHoHdKlDT(spiritState, lsLgkEBVG4k, P_2) == 0 && !FlatHealingMechanics.ghcgk60Dmwl(CeUg9NCGVlc, lsLgkEBVG4k, P_2))
		{
			resourceEffectObservation3.W4pEvA3m9Q6 = P_2.AttackAffects.SkipWhile((AttackAffect f) => f != CS_0024_003C_003E8__locals31.KLSEjz7BmCP).Skip(1).FirstOrDefault((AttackAffect f) => f.HpVar.HitTimes > 0);
			resourceEffectObservation3.VV3Ev1G0XVr = CS_0024_003C_003E8__locals31.KLSEjz7BmCP.HpVar.HpV;
		}
		return;
		IL_0425:
		flag = flag2;
		goto IL_0498;
		IL_0420:
		flag2 = true;
		goto IL_0425;
		IL_04d0:
		resourceEffectObservation2.gaXEvkn4tnn = Math.Max(0, resourceEffectObservation2.gaXEvkn4tnn - CS_0024_003C_003E8__locals31.KLSEjz7BmCP.HpVar.HitTimes);
		if (resourceObservationKind == (ResourceObservationKind)2)
		{
			HpVar hpVar = CS_0024_003C_003E8__locals31.KLSEjz7BmCP.HpVar;
			if ((object)hpVar != null && hpVar.HitTimes == 1 && hpVar.HpV == -100)
			{
				resourceEffectObservation2.nmTEvpAfaOu = Math.Max(0, resourceEffectObservation2.nmTEvpAfaOu - 1);
			}
		}
		return;
		IL_0473:
		if (CS_0024_003C_003E8__locals31.KLSEjz7BmCP.HpVar.HitTimes > 1)
		{
			goto IL_04d0;
		}
		return;
		IL_02f5:
		flag = true;
		goto IL_0779;
		IL_0779:
		if (flag)
		{
			AttackAffect[] array = P_2.AttackAffects.Where(delegate(AttackAffect f)
			{
				if (f.Id == CS_0024_003C_003E8__locals31.JeFEZb20OFl.OujEqzMTvJK() && f.Index == CS_0024_003C_003E8__locals31.JeFEZb20OFl.j85EvgpAhT5())
				{
					HpVar hpVar2 = f.HpVar;
					if ((object)hpVar2 != null && hpVar2.HitTimes > 0)
					{
						return hpVar2.HpV <= 0;
					}
					return false;
				}
				return false;
			}).ToArray();
			object obj3 = ((P_2.SkillId != 3243) ? array[0] : array[^1]);
			if (obj3 != CS_0024_003C_003E8__locals31.KLSEjz7BmCP)
			{
				return;
			}
			resourceObservationKind = ((P_2.SkillId != 3243 || array.Length != 1 || CS_0024_003C_003E8__locals31.KLSEjz7BmCP.HpVar.HpLeft != 0) ? ((ResourceObservationKind)2) : ((ResourceObservationKind)0));
		}
		else if (resourceObservationKind == (ResourceObservationKind)1)
		{
			return;
		}
		if (CS_0024_003C_003E8__locals31.KLSEjz7BmCP.RestrainType >= 0)
		{
			int num2;
			if (resourceEffectObservation2 == null || resourceObservationKind != (ResourceObservationKind)2)
			{
				num2 = 0;
			}
			else
			{
				HpVar hpVar = CS_0024_003C_003E8__locals31.KLSEjz7BmCP.HpVar;
				num2 = (((object)hpVar != null && hpVar.HitTimes == 1 && hpVar.HpV < -100) ? 1 : 0);
			}
			flag = (byte)num2 != 0;
			if (flag)
			{
				uint skillId = P_2.SkillId;
				if (skillId > 2413)
				{
					if (skillId == 2542 || skillId == 3243 || skillId == 3676)
					{
						goto IL_0420;
					}
				}
				else if (skillId == 602 || skillId == 1452 || skillId == 2413)
				{
					goto IL_0420;
				}
				flag2 = false;
				goto IL_0425;
			}
			goto IL_0498;
		}
		Hpkg9thEJR7(resourceEffectObservation, CS_0024_003C_003E8__locals31.KLSEjz7BmCP, resourceObservationKind);
		Hpkg9thEJR7(resourceEffectObservation2, CS_0024_003C_003E8__locals31.KLSEjz7BmCP, resourceObservationKind);
		return;
		IL_0498:
		if (!flag)
		{
			if (resourceEffectObservation2 == null)
			{
				return;
			}
			if (CS_0024_003C_003E8__locals31.KLSEjz7BmCP.HpVar.HpV != -100)
			{
				short hpV = CS_0024_003C_003E8__locals31.KLSEjz7BmCP.HpVar.HpV;
				if (hpV > 0 || hpV <= -100)
				{
					goto IL_0473;
				}
				if (CS_0024_003C_003E8__locals31.KLSEjz7BmCP.HpVar.HpLeft != 0)
				{
					SpiritState spiritState2 = CQfg9MZpeg6(CS_0024_003C_003E8__locals31.JeFEZb20OFl);
					if ((spiritState2 == null || spiritState2.Shield <= 0) && P_2.OtherProxy <= 0)
					{
						goto IL_0473;
					}
				}
			}
			goto IL_04d0;
		}
		resourceEffectObservation2.gaXEvkn4tnn = (resourceEffectObservation2.nmTEvpAfaOu = 0);
	}

	private static void Hpkg9thEJR7(ResourceEffectObservation? s, AttackAffect P_1, ResourceObservationKind P_2)
	{
		if (s != null)
		{
			if (P_2 == (ResourceObservationKind)2)
			{
				s.gaXEvkn4tnn = Math.Min(3, s.gaXEvkn4tnn + 1);
			}
			s.nmTEvpAfaOu = Math.Min(3, s.nmTEvpAfaOu + P_1.HpVar.HitTimes);
			if (s.W4pEvA3m9Q6 == P_1 && s.VV3Ev1G0XVr >= s.gaXEvkn4tnn && s.VV3Ev1G0XVr <= s.nmTEvpAfaOu && P_1.HpVar.HitTimes == 1)
			{
				s.gaXEvkn4tnn = (s.nmTEvpAfaOu = s.VV3Ev1G0XVr);
			}
			s.W4pEvA3m9Q6 = null;
		}
	}

	private ResourceRoundState oQ9g9w0CDs2(Pet P_0)
	{
		if (!TTjgkGeMMtW.TryGetValue(P_0, out var value))
		{
			ResourceRoundState resourceRoundState = (TTjgkGeMMtW[P_0] = new ResourceRoundState());
			value = resourceRoundState;
			SpiritState spiritState = CQfg9MZpeg6(P_0);
			if (spiritState != null)
			{
				value.DlrEvz7pwNQ(spiritState);
			}
		}
		return value;
	}

	private static bool EX9g9CLKTqZ(ushort P_0)
	{
		switch (P_0)
		{
		case 3:
		case 5:
		case 6:
		case 9:
		case 10:
			return true;
		default:
			return false;
		}
	}

	private static void sLxg9hINvwy(ResourceCounterState P_0, int P_1, int P_2)
	{
		P_0.hjGEveus36O = Math.Min(3, P_0.hjGEveus36O + P_1);
		P_0.m9TEviptYQy = Math.Min(3, P_0.m9TEviptYQy + P_2);
	}

	private void MVAg9XKqnUB(AttackResInfo P_0, Pet P_1, Pet P_2, bool P_3, bool P_4)
	{
		CallbackScope92_0 CS_0024_003C_003E8__locals11 = new CallbackScope92_0();
		CS_0024_003C_003E8__locals11.FcdEZgJ6gx8 = P_2;
		if (gJeg99h3KTJ.GetValueOrDefault(P_1.OujEqzMTvJK()) != P_1.j85EvgpAhT5() || P_1.OujEqzMTvJK() == CS_0024_003C_003E8__locals11.FcdEZgJ6gx8.OujEqzMTvJK())
		{
			return;
		}
		SpiritState spiritState = CQfg9MZpeg6(P_1);
		bool flag = spiritState != null && spiritState.Id == 3353;
		if (!flag)
		{
			SpiritState spiritState2 = CQfg9MZpeg6(CS_0024_003C_003E8__locals11.FcdEZgJ6gx8);
			if (spiritState2 == null || spiritState2.Id != 3353)
			{
				return;
			}
		}
		if (gJeg99h3KTJ.GetValueOrDefault(CS_0024_003C_003E8__locals11.FcdEZgJ6gx8.OujEqzMTvJK()) != CS_0024_003C_003E8__locals11.FcdEZgJ6gx8.j85EvgpAhT5())
		{
			return;
		}
		if (flag && P_4)
		{
			KgUg9RSd9nj(P_0, P_1, CS_0024_003C_003E8__locals11.FcdEZgJ6gx8, P_3);
			if (oQ9g9w0CDs2(P_1).FtuEBbS4kio > yaugkbdPdyV && SVKg9sp3q4t.GetValueOrDefault(CS_0024_003C_003E8__locals11.FcdEZgJ6gx8) > 0 && P_0.AttackAffects.Any(delegate(AttackAffect f)
			{
				if (f.Id == CS_0024_003C_003E8__locals11.FcdEZgJ6gx8.OujEqzMTvJK() && f.Index == CS_0024_003C_003E8__locals11.FcdEZgJ6gx8.j85EvgpAhT5())
				{
					HpVar hpVar = f.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes > 0 && hpVar.HpV < 0)
					{
						return hpVar.HpLeft == 0;
					}
					return false;
				}
				return false;
			}))
			{
				ResourceCounterState resourceCounterState = X2Tg95w5cvj(P_1);
				resourceCounterState.hjGEveus36O = (resourceCounterState.m9TEviptYQy = 3);
			}
		}
		SpiritState spiritState3 = CQfg9MZpeg6(CS_0024_003C_003E8__locals11.FcdEZgJ6gx8);
		if (spiritState3 != null && spiritState3.Id == 3353 && P_4)
		{
			kH1g9Q0iJxU(P_0, P_1, CS_0024_003C_003E8__locals11.FcdEZgJ6gx8, P_3);
		}
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			if (!TTjgkGeMMtW.TryGetValue(new Pet(attackAffect.Id, attackAffect.Index), out var value))
			{
				continue;
			}
			foreach (BuffInfo item in attackAffect.BuffVars.Where((BuffInfo b) => BuffNames.Status(b.Id).Length != 0))
			{
				if (item.BuffType != 1)
				{
					if (item.BuffType == 2)
					{
						value.oR8EBHRiqO7.Remove(item.Id);
					}
				}
				else
				{
					value.oR8EBHRiqO7.Add(item.Id);
				}
			}
		}
	}

	private void KgUg9RSd9nj(AttackResInfo P_0, Pet P_1, Pet P_2, bool P_3)
	{
		CallbackScope93_0 CS_0024_003C_003E8__locals20 = new CallbackScope93_0();
		CS_0024_003C_003E8__locals20.myvEZKHZDJk = P_1;
		CS_0024_003C_003E8__locals20.G4XEZPDu2lq = P_2;
		ResourceRoundState resourceRoundState = oQ9g9w0CDs2(CS_0024_003C_003E8__locals20.myvEZKHZDJk);
		ResourceCounterState resourceCounterState = X2Tg95w5cvj(CS_0024_003C_003E8__locals20.myvEZKHZDJk);
		if (P_3 && P_0.SkillId == 3782)
		{
			resourceRoundState.FtuEBbS4kio = yaugkbdPdyV + 5;
		}
		if (P_0.SkillId != 3783 || P_0.IsMiss)
		{
			return;
		}
		bool flag = P_0.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals20.myvEZKHZDJk.OujEqzMTvJK() && f.Index == CS_0024_003C_003E8__locals20.myvEZKHZDJk.j85EvgpAhT5()).Any((AttackAffect f) => f.BuffVars.Any((BuffInfo b) => b.BuffType == 1 && EX9g9CLKTqZ(b.Id)) || f.ImmunityVars.Any((ImmunityInfo i) => i.ImmunityType == 2 && EX9g9CLKTqZ(i.TypeId))) || (resourceRoundState.uNoEBy3QKv6 < yaugkbdPdyV && resourceRoundState.vc5EBgoFtTs >= yaugkbdPdyV && !P_3);
		if (flag && resourceRoundState.oR8EBHRiqO7.Count == 0 && resourceRoundState.cnsEB0QRUoj.Add((CS_0024_003C_003E8__locals20.myvEZKHZDJk, 3783u, 0)))
		{
			sLxg9hINvwy(resourceCounterState, 1, 1);
		}
		else if (P_3 && !flag && Eswg91ET0lw.Contains(CS_0024_003C_003E8__locals20.G4XEZPDu2lq.OujEqzMTvJK()))
		{
			resourceRoundState.uNoEBy3QKv6 = yaugkbdPdyV;
			resourceRoundState.vc5EBgoFtTs = yaugkbdPdyV + (uint)(1 + resourceCounterState.m9TEviptYQy / 2);
		}
		CS_0024_003C_003E8__locals20.e85EZ6N8Opm = P_0.AttackAffects.Where(delegate(AttackAffect f)
		{
			if (f.Id == CS_0024_003C_003E8__locals20.myvEZKHZDJk.OujEqzMTvJK() && f.Index == CS_0024_003C_003E8__locals20.myvEZKHZDJk.j85EvgpAhT5())
			{
				HpVar hpVar = f.HpVar;
				if ((object)hpVar != null && hpVar.HitTimes == 1)
				{
					return hpVar.HpV > 0;
				}
				return false;
			}
			return false;
		}).ToArray();
		SpiritState spiritState = CQfg9MZpeg6(CS_0024_003C_003E8__locals20.myvEZKHZDJk);
		if (CS_0024_003C_003E8__locals20.e85EZ6N8Opm.Length != 1 || !P_0.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals20.G4XEZPDu2lq.OujEqzMTvJK() && f.Index == CS_0024_003C_003E8__locals20.G4XEZPDu2lq.j85EvgpAhT5() && f.HpVar.HitTimes > 0) || !HealingAmountEstimator.HuGHogrRGe5(SVKg9sp3q4t.GetValueOrDefault(CS_0024_003C_003E8__locals20.myvEZKHZDJk), spiritState.MaxHp, CS_0024_003C_003E8__locals20.e85EZ6N8Opm[0].HpVar))
		{
			return;
		}
		int? num = HealingAmountEstimator.csRHo0tnRyq(P_0.MyDetreat, spiritState.HealingRate);
		if (!num.HasValue)
		{
			return;
		}
		CS_0024_003C_003E8__locals20.vt3EZGcZnNl = num.GetValueOrDefault();
		if (HealingAmountEstimator.qhFHoHdKlDT(spiritState, lsLgkEBVG4k, P_0) == 0 && !FlatHealingMechanics.ghcgk60Dmwl(CeUg9NCGVlc, lsLgkEBVG4k, P_0))
		{
			int[] array = (from n in Enumerable.Range(1, 3)
				where 20 * n * CS_0024_003C_003E8__locals20.vt3EZGcZnNl / 100 == CS_0024_003C_003E8__locals20.e85EZ6N8Opm[0].HpVar.HpV
				select n).ToArray();
			if (array.Length == 1)
			{
				resourceCounterState.hjGEveus36O = (resourceCounterState.m9TEviptYQy = array[0]);
			}
		}
	}

	private void kH1g9Q0iJxU(AttackResInfo P_0, Pet P_1, Pet P_2, bool P_3)
	{
		CallbackScope94_0 CS_0024_003C_003E8__locals5 = new CallbackScope94_0();
		CS_0024_003C_003E8__locals5.jkUEZMX3M8h = P_2;
		ResourceRoundState resourceRoundState = oQ9g9w0CDs2(CS_0024_003C_003E8__locals5.jkUEZMX3M8h);
		if (resourceRoundState.FtuEBbS4kio <= yaugkbdPdyV)
		{
			return;
		}
		ResourceCounterState p_ = X2Tg95w5cvj(CS_0024_003C_003E8__locals5.jkUEZMX3M8h);
		AttackAffect[] source = P_0.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals5.jkUEZMX3M8h.OujEqzMTvJK() && f.Index == CS_0024_003C_003E8__locals5.jkUEZMX3M8h.j85EvgpAhT5()).ToArray();
		byte[] array = (from i in source.SelectMany((AttackAffect f) => f.ImmunityVars)
			where i.ImmunityType == 2 && i.TypeId <= 255 && BuffNames.IsControl((byte)i.TypeId)
			select (byte)i.TypeId).Distinct().ToArray();
		byte[] array2 = array;
		byte[] array3 = array2;
		foreach (byte item in array3)
		{
			if (resourceRoundState.cnsEB0QRUoj.Add((P_1, P_0.SkillId, item)))
			{
				sLxg9hINvwy(p_, 1, 1);
			}
		}
		if (array.Length != 0 || P_0.IsMiss || !P_3)
		{
			return;
		}
		uint skillId = P_0.SkillId;
		if (skillId != 3676 && skillId != 3814)
		{
			string text = BVsgk0gTUCS?.Skill(P_0.SkillId)?.Description ?? "";
			bool flag = source.Any((AttackAffect f) => f.BuffVars.Any((BuffInfo b) => b.BuffType == 1 && EX9g9CLKTqZ(b.Id)));
			if (P_0.SkillId == 3493 && flag)
			{
				int val = source.Sum((AttackAffect f) => f.BuffVars.Count((BuffInfo b) => b.BuffType == 1 && EX9g9CLKTqZ(b.Id)));
				if (resourceRoundState.cnsEB0QRUoj.Add((P_1, P_0.SkillId, 0)))
				{
					sLxg9hINvwy(p_, Math.Min(2, val), 2);
				}
			}
			else if (text.Length > 0 && Regex.IsMatch(text, "(?:沉睡|睡眠|麻醉|冰冻|混乱|恐惧|迷惑|束缚)对手|(?:令|使|让)对手.{0,8}(?:沉睡|睡眠|麻醉|冰冻|混乱|恐惧|迷惑|束缚)") && resourceRoundState.cnsEB0QRUoj.Add((P_1, P_0.SkillId, 0)))
			{
				sLxg9hINvwy(p_, 0, 3);
			}
		}
		else
		{
			byte item2 = (byte)((P_0.SkillId == 3676) ? 11u : 4u);
			if (resourceRoundState.cnsEB0QRUoj.Add((P_1, P_0.SkillId, item2)))
			{
				sLxg9hINvwy(p_, 1, 1);
			}
		}
	}

	static FieldResourceMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
