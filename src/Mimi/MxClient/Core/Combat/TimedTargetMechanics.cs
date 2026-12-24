using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


using MxClient.Core.Combat.Recovered;



namespace MxClient.Core.Combat;

public sealed class TimedTargetMechanics
{
	[Flags]
	private enum TargetEffectKind
	{

	}

	private sealed class Electron : IEquatable<Electron>
	{

		[CompilerGenerated]
		private Type a0puNRPIQs1
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.TimedTargetMechanics.Electron).TypeHandle);
			}
		}

		public Pet Source { get; init; }

		public uint Until { get; init; }

		[CompilerGenerated]
		private  bool y6kuN1EPq9I;

		public Electron(Pet P_0, uint P_1, bool P_2 = false)
		{
			this.Source = P_0;
			this.Until = P_1;
			y6kuN1EPq9I = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool XrruNkoUMZ8()
		{
			return y6kuN1EPq9I;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bXZuNpCanpk(bool P_0)
		{
			y6kuN1EPq9I = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Electron");
			stringBuilder.Append(" { ");
			if (iWfuNwDN58r(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool iWfuNwDN58r(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Until = ");
			P_0.Append(Until.ToString());
			P_0.Append(", UntilSwitch = ");
			P_0.Append(XrruNkoUMZ8().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Electron? P_0, Electron? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Electron? P_0, Electron? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(a0puNRPIQs1) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Source)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.Until)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(y6kuN1EPq9I);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Electron);
		}

		[CompilerGenerated]
		public bool Equals(Electron? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && a0puNRPIQs1 == P_0.a0puNRPIQs1)
				{
					if (EqualityComparer<Pet>.Default.Equals(this.Source, P_0.Source) && EqualityComparer<uint>.Default.Equals(this.Until, P_0.Until))
					{
						return EqualityComparer<bool>.Default.Equals(y6kuN1EPq9I, P_0.y6kuN1EPq9I);
					}
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Electron uMEuNCmZTXi()
		{
			return new Electron(this);
		}

		[CompilerGenerated]
		private Electron(Electron P_0)
		{
			this.Source = P_0.Source;
			this.Until = P_0.Until;
			y6kuN1EPq9I = P_0.y6kuN1EPq9I;
		}

		[CompilerGenerated]
		public void PAGuNhUN4xt(out Pet P_0, out uint P_1, out bool P_2)
		{
			P_0 = Source;
			P_1 = Until;
			P_2 = XrruNkoUMZ8();
		}

		static Electron()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private  struct Pet : IEquatable<Pet>
	{
		[CompilerGenerated]
		private  uint LT7u2KeVJxC;

		[CompilerGenerated]
		private  byte W3Ou2P6k4dc;

		public Pet(uint P_0, byte P_1)
		{
			LT7u2KeVJxC = P_0;
			W3Ou2P6k4dc = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint z2hu2yR4qZD()
		{
			return LT7u2KeVJxC;
		}

		[SpecialName]
		[CompilerGenerated]
		public void x8Tu2gcXHoB(uint P_0)
		{
			LT7u2KeVJxC = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte iCyu20Ba5gZ()
		{
			return W3Ou2P6k4dc;
		}

		[SpecialName]
		[CompilerGenerated]
		public void EVTu2ELgTr9(byte P_0)
		{
			W3Ou2P6k4dc = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (ai7uNzQ6WCL(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool ai7uNzQ6WCL(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(z2hu2yR4qZD().ToString());
			P_0.Append(", Index = ");
			P_0.Append(iCyu20Ba5gZ().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(LT7u2KeVJxC) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(W3Ou2P6k4dc);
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
			if (EqualityComparer<uint>.Default.Equals(LT7u2KeVJxC, P_0.LT7u2KeVJxC))
			{
				return EqualityComparer<byte>.Default.Equals(W3Ou2P6k4dc, P_0.W3Ou2P6k4dc);
			}
			return false;
		}

		[CompilerGenerated]
		public void FYFu2bb3M2D(out uint P_0, out byte P_1)
		{
			P_0 = z2hu2yR4qZD();
			P_1 = iCyu20Ba5gZ();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Effect : IEquatable<Effect>
	{

		[CompilerGenerated]
		private Type rEDu2xI7vv6
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.TimedTargetMechanics.Effect).TypeHandle);
			}
		}

		public Pet Source { get; init; }

		public Pet Target { get; init; }

		[CompilerGenerated]
		private  uint FXnu2VpVOYS;

		[CompilerGenerated]
		private  uint zYFu2l7nLUb;

		[CompilerGenerated]
		private  uint WHeu2IFiTww;

		[CompilerGenerated]
		private  bool Cpsu2WnitcA;

		public Effect(Pet P_0, Pet P_1, uint P_2, uint P_3, uint P_4, bool P_5)
		{
			this.Source = P_0;
			this.Target = P_1;
			FXnu2VpVOYS = P_2;
			zYFu2l7nLUb = P_3;
			WHeu2IFiTww = P_4;
			Cpsu2WnitcA = P_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint pRIu28oclft()
		{
			return FXnu2VpVOYS;
		}

		[SpecialName]
		[CompilerGenerated]
		public void g8Pu2Oxr0l6(uint P_0)
		{
			FXnu2VpVOYS = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint hmxu2Ja5wZC()
		{
			return zYFu2l7nLUb;
		}

		[SpecialName]
		[CompilerGenerated]
		public void VWju2dxPNaH(uint P_0)
		{
			zYFu2l7nLUb = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint HJsu24ctSyS()
		{
			return WHeu2IFiTww;
		}

		[SpecialName]
		[CompilerGenerated]
		public void fZNu2eXI0BK(uint P_0)
		{
			WHeu2IFiTww = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool Unau2FFCMnt()
		{
			return Cpsu2WnitcA;
		}

		[SpecialName]
		[CompilerGenerated]
		public void EETu27o1ajw(bool P_0)
		{
			Cpsu2WnitcA = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Effect");
			stringBuilder.Append(" { ");
			if (IqBu26LBeEv(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool IqBu26LBeEv(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(pRIu28oclft().ToString());
			P_0.Append(", Start = ");
			P_0.Append(hmxu2Ja5wZC().ToString());
			P_0.Append(", End = ");
			P_0.Append(HJsu24ctSyS().ToString());
			P_0.Append(", Certain = ");
			P_0.Append(Unau2FFCMnt().ToString());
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(rEDu2xI7vv6) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Source)) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(FXnu2VpVOYS)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(zYFu2l7nLUb)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(WHeu2IFiTww)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Cpsu2WnitcA);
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
				if ((object)P_0 != null)
				{
					int num = 4;
					while (rEDu2xI7vv6 == P_0.rEDu2xI7vv6 && EqualityComparer<Pet>.Default.Equals(this.Source, P_0.Source))
					{
						while (true)
						{
							if (!EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target))
							{
								num = 12;
								while (true)
								{
									switch (num)
									{
									case 992:
										break;
									case 2:
										goto end_IL_0003;
									case 3:
										goto IL_0048;
									case 12:
										goto end_IL_002c;
									default:
										goto IL_009d;
									case 4:
										goto IL_00b7;
									case 0:
										goto IL_00d3;
									}
									continue;
									end_IL_0003:
									break;
								}
								continue;
							}
							if (!EqualityComparer<uint>.Default.Equals(FXnu2VpVOYS, P_0.FXnu2VpVOYS))
							{
								break;
							}
							goto IL_009d;
							IL_009d:
							if (!EqualityComparer<uint>.Default.Equals(zYFu2l7nLUb, P_0.zYFu2l7nLUb))
							{
								break;
							}
							goto IL_00d3;
							IL_0048:
							return EqualityComparer<bool>.Default.Equals(Cpsu2WnitcA, P_0.Cpsu2WnitcA);
							IL_00d3:
							if (!EqualityComparer<uint>.Default.Equals(WHeu2IFiTww, P_0.WHeu2IFiTww))
							{
								break;
							}
							goto IL_0048;
							end_IL_002c:
							break;
						}
						break;
						IL_00b7:;
					}
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Effect Ouou2o5aVW1()
		{
			return new Effect(this);
		}

		[CompilerGenerated]
		private Effect(Effect P_0)
		{
			this.Source = P_0.Source;
			this.Target = P_0.Target;
			FXnu2VpVOYS = P_0.FXnu2VpVOYS;
			zYFu2l7nLUb = P_0.zYFu2l7nLUb;
			WHeu2IFiTww = P_0.WHeu2IFiTww;
			Cpsu2WnitcA = P_0.Cpsu2WnitcA;
		}

		[CompilerGenerated]
		public void lOsu2MqKrgL(out Pet P_0, out Pet P_1, out uint P_2, out uint P_3, out uint P_4, out bool P_5)
		{
			P_0 = Source;
			P_1 = Target;
			P_2 = pRIu28oclft();
			P_3 = hmxu2Ja5wZC();
			P_4 = HJsu24ctSyS();
			P_5 = Unau2FFCMnt();
		}

		static Effect()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class TargetMark : IEquatable<TargetMark>
	{
		[CompilerGenerated]
		private  string zx5u2QU6s73;

		[CompilerGenerated]
		private Type Ra7u2U7rQYa
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.TimedTargetMechanics.TargetMark).TypeHandle);
			}
		}

		public string Name { get; init; }

		public string Effect { get; init; }

		public TargetMark(string P_0, string P_1, string P_2)
		{
			zx5u2QU6s73 = P_0;
			this.Name = P_1;
			this.Effect = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public string rCCu2mt6mIP()
		{
			return zx5u2QU6s73;
		}

		[SpecialName]
		[CompilerGenerated]
		public void nUpu2tGUk5d(string P_0)
		{
			zx5u2QU6s73 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("TargetMark");
			stringBuilder.Append(" { ");
			if (VRAu2v2DA1R(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool VRAu2v2DA1R(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Icon = ");
			P_0.Append((object?)rCCu2mt6mIP());
			P_0.Append(", Name = ");
			P_0.Append((object?)Name);
			P_0.Append(", Effect = ");
			P_0.Append((object?)Effect);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(TargetMark? P_0, TargetMark? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(TargetMark? P_0, TargetMark? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(Ra7u2U7rQYa) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(zx5u2QU6s73)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Effect);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as TargetMark);
		}

		[CompilerGenerated]
		public bool Equals(TargetMark? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null)
				{
					if (Ra7u2U7rQYa == P_0.Ra7u2U7rQYa && EqualityComparer<string>.Default.Equals(zx5u2QU6s73, P_0.zx5u2QU6s73) && EqualityComparer<string>.Default.Equals(this.Name, P_0.Name))
					{
						return EqualityComparer<string>.Default.Equals(this.Effect, P_0.Effect);
					}
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public TargetMark liJu2B1OFDY()
		{
			return new TargetMark(this);
		}

		[CompilerGenerated]
		private TargetMark(TargetMark P_0)
		{
			zx5u2QU6s73 = P_0.zx5u2QU6s73;
			this.Name = P_0.Name;
			this.Effect = P_0.Effect;
		}

		[CompilerGenerated]
		public void pyeu2jNEwFe(out string P_0, out string P_1, out string P_2)
		{
			P_0 = rCCu2mt6mIP();
			P_1 = Name;
			P_2 = Effect;
		}

		static TargetMark()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope111_0
	{
		public Pet r2Hu9vx3wLX;

		public Pet t6au9BxQALJ;

		public CallbackScope111_0()
		{
		}

		static CallbackScope111_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope119_0
	{
		public Pet hLCu9ZE9FUl;

		public CallbackScope119_0()
		{
		}

		static CallbackScope119_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope120_0
	{
		public Pet rhPu9tJkD6A;

		public CallbackScope120_0()
		{
		}

		static CallbackScope120_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope19_0
	{
		public Pet YTEu9hOCW76;

		public CallbackScope19_0()
		{
		}

		static CallbackScope19_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope22_0
	{
		public Pet D3Cu9QQl0ZS;

		public CallbackScope22_0()
		{
		}

		static CallbackScope22_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope85_0
	{
		public Pet FQHu9kNbQox;

		public AttackResInfo Bgju9pPRj4X;

		public Pet Vgwu9sODiBv;

		public TimedTargetMechanics garu9TUBL4Z;

		public CallbackScope85_0()
		{
		}

		static CallbackScope85_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}


	[CompilerGenerated]
	private sealed class CallbackScope85_2
	{
		public Pet x6Kuky5mJnk;

		public CallbackScope85_2()
		{
		}

		static CallbackScope85_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope87_0
	{
		public Pet eZpukHreGXx;

		public CallbackScope87_0()
		{
		}

		static CallbackScope87_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope88_0
	{
		public Pet bP8ukE2m2h8;

		public CallbackScope88_0()
		{
		}

		static CallbackScope88_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope90_0
	{
		public AttackResInfo IU6ukPvAkwH;

		public int ksPukG3ECRn;

		public SpiritState R7Fuk6Z9S7d;

		public CallbackScope90_0()
		{
		}

		static CallbackScope90_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope91_0
	{
		public Pet rh3ukS1jnA0;

		public Pet N9QukxFd1e0;

		public AttackAffect oiwukcPrDyf;

		public CallbackScope91_0()
		{
		}

		static CallbackScope91_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope95_0
	{
		public TimedTargetMechanics LDluk8tbgcE;

		public uint TSqukOQf26Y;

		public CallbackScope95_0()
		{
		}

		internal string VmhukrYRmUT()
		{
			return string.Join('|', from p in LDluk8tbgcE.SruHdXflDpG().SelectMany((SpiritState s) => s.TalentDisplayMarks.Where<KeyValuePair<string, TalentDisplayMark>>((KeyValuePair<string, TalentDisplayMark> p) => p.Key.StartsWith("timed-target/", StringComparison.Ordinal)))
				select p.Value.ToString());
		}

		static CallbackScope95_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly Dictionary<Pet, TargetEffectKind> NyJHYS0HU3j;

	private readonly Dictionary<Pet, Electron> hLcHYxpApHW;

	private readonly Dictionary<Pet, Electron> cI8HYcicrOG;

	private readonly Dictionary<Pet, int> svCHYrOKhKk;

	private readonly HashSet<Pet> FPyHY5VlfFO;

	private readonly HashSet<(Pet, uint, bool)> iw7HYLQ7QRm;

	private readonly HashSet<Pet> c08HY8ilZvM;

	private CombatCatalog? kxrHYO7Ey4X;

	private uint KaeHYDryk5q;

	[CompilerGenerated]
	private CombatModel g85HYJxCOeQ;

	[CompilerGenerated]
	private GuardFormulaObserver? vcBHYd4PLr1;

	public const string Prefix = "timed-target/";

	public const string FirelightIcon = "firelight_target";

	public const string GuardianIcon = "guardian_target";

	public const string MilkConfusionIcon = "milk_confusion";

	private readonly Dictionary<(Pet, Pet, uint, uint), Effect> uxsHYYvlRL1;

	private readonly Dictionary<(Pet, string), TargetMark> UfLHY4Snjvf;

	private readonly Dictionary<Pet, int> dxOHYeArGIk;

	private readonly Dictionary<Pet, int> bnjHYiunCDl;

	private readonly Dictionary<Pet, MarkOrigin> wllHYFKhadd;

	private readonly Dictionary<Pet, uint> vNAHY751D1p;

	private readonly HashSet<uint> VqEHYnS9WYt;

	private uint PJ3HYaYpAYO;

	private readonly Dictionary<Pet, uint> YQEHY3lTgVb;

	private readonly Dictionary<Pet, int> or4HYVrdiWj;

	private readonly FightBlockOccurrenceTracker kENHYlcP0qS;

	private bool avBHYIKii00;

	private readonly HashSet<(Pet, Pet, uint)> mcPHYWBYMQP;

	private static readonly TargetMark Tx0HYq1TKxN;

	private static readonly Dictionary<uint, TargetMark> MUvHYvKigcv;

	private readonly Dictionary<(uint, byte, uint), uint> mDUHYBxjnNA;

	private readonly HashSet<(uint, byte, uint, byte, uint, byte)> fKfHYj7b9CT;

	private readonly Dictionary<Pet, uint> qs4HYZf3aMT;

	private readonly Dictionary<uint, byte> tOyHYUyIKbL;

	private readonly Dictionary<Pet, int> JxJHYmWVXxj;

	private readonly HashSet<(Pet, uint)> f1xHYt2qrvK;

	private uint bFCHYw0eF9H;

	private uint NfSHYCBVJiv;

	private readonly Dictionary<Pet, uint> Kn7HYhudD2m;

	private readonly Dictionary<Pet, int[]> vXRHYXsi6H6;

	private readonly HashSet<Pet> HhIHYRhcVa3;

	private Pet? BgAHYQvA5qv;

	private bool QkSHYNerT9E;

	private bool DVvHY2wuugG;

	private bool nDXHY9eAT9Z;

	private readonly Dictionary<(Pet, Pet), int> WmIHYkti2Jp;

	private readonly HashSet<Pet> p8AHYpWmSxZ;

	private static TargetEffectKind eh2HdWmyAPc(TargetEffectKind P_0)
	{
		return (TargetEffectKind)((int)(P_0 & (TargetEffectKind)(-2)) | (P_0.HasFlag((TargetEffectKind)1) ? 2 : 0));
	}

	private void AdGHdqKYOQR()
	{
		NyJHYS0HU3j.Clear();
		hLcHYxpApHW.Clear();
		c08HY8ilZvM.Clear();
		cI8HYcicrOG.Clear();
		svCHYrOKhKk.Clear();
		iw7HYLQ7QRm.Clear();
		FPyHY5VlfFO.Clear();
		kxrHYO7Ey4X = null;
		KaeHYDryk5q = 0u;
	}

	private void zZPHdvqrBrF(CombatCatalog? P_0)
	{
		AdGHdqKYOQR();
		kxrHYO7Ey4X = P_0;
		uint[] array = new uint[2] { g85HYJxCOeQ.MyUin, g85HYJxCOeQ.RivalUin };
		int i = 0;
		for (; i < array.Length; i++)
		{
			uint num = array[i];
			List<SpiritState> list = ((num != g85HYJxCOeQ.MyUin) ? g85HYJxCOeQ.RivalSpirits : g85HYJxCOeQ.MySpirits);
			List<SpiritState>.Enumerator enumerator = list.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					SpiritState current = enumerator.Current;
					if (current.Id == 3300)
					{
						Pet pet = new Pet(num, (byte)current.Index);
						NyJHYS0HU3j[pet] = ((g85HYJxCOeQ.Round == 0) ? ((TargetEffectKind)1) : ((TargetEffectKind)7));
						if (xaZHdRvCGsN(pet))
						{
							siUHdBEPAFd(pet);
						}
					}
				}
			}
			finally
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		if (NyJHYS0HU3j.Count > 0)
		{
			tuUHdm2Gqka();
		}
	}

	private void siUHdBEPAFd(Pet P_0)
	{
		CallbackScope19_0 CS_0024_003C_003E8__locals8 = new CallbackScope19_0();
		CS_0024_003C_003E8__locals8.YTEu9hOCW76 = P_0;
		if (!NyJHYS0HU3j.TryGetValue(CS_0024_003C_003E8__locals8.YTEu9hOCW76, out var value))
		{
			return;
		}
		List<SpiritState> source = ((CS_0024_003C_003E8__locals8.YTEu9hOCW76.z2hu2yR4qZD() == g85HYJxCOeQ.MyUin) ? g85HYJxCOeQ.MySpirits : g85HYJxCOeQ.RivalSpirits);
		bool flag = false;
		using (IEnumerator<SpiritState> enumerator = source.Where((SpiritState sp) => sp.Index != CS_0024_003C_003E8__locals8.YTEu9hOCW76.iCyu20Ba5gZ()).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SpiritState current = enumerator.Current;
				int[] array = kxrHYO7Ey4X?.Spirit(current.Id)?.Features;
				if (array != null && array.Any((int e) => (e == 4 || e == 17) ? true : false))
				{
					NyJHYS0HU3j[CS_0024_003C_003E8__locals8.YTEu9hOCW76] = eh2HdWmyAPc(value);
					c08HY8ilZvM.Remove(CS_0024_003C_003E8__locals8.YTEu9hOCW76);
					return;
				}
				flag |= array == null || array.Length <= 0 || array.Any(delegate(int e)
				{
					if (e >= 1)
					{
						if (e <= 21)
						{
							return false;
						}
					}
					return true;
				});
			}
		}
		if (flag)
		{
			c08HY8ilZvM.Add(CS_0024_003C_003E8__locals8.YTEu9hOCW76);
		}
		else
		{
			c08HY8ilZvM.Remove(CS_0024_003C_003E8__locals8.YTEu9hOCW76);
		}
	}

	private void GQjHdjDXTFc(Pet P_0, Pet P_1)
	{
		if (NyJHYS0HU3j.Count == 0)
		{
			return;
		}
		uint num2 = Math.Max(bFCHYw0eF9H, NfSHYCBVJiv);
		if (hLcHYxpApHW.TryGetValue(P_0, out Electron value))
		{
			if (value.XrruNkoUMZ8())
			{
				hLcHYxpApHW.Remove(P_0);
			}
			else
			{
			}
		}
		KeyValuePair<Pet, Electron>[] array = hLcHYxpApHW.ToArray();
		foreach (KeyValuePair<Pet, Electron> keyValuePair in array)
		{
			keyValuePair.Deconstruct(out var key, out var value2);
			Pet key2 = key;
			Electron yohDjHuNt9AuPB1mp5wn = value2;
			if (yohDjHuNt9AuPB1mp5wn.Source == P_0 && !yohDjHuNt9AuPB1mp5wn.XrruNkoUMZ8() && yohDjHuNt9AuPB1mp5wn.Until > num2)
			{
				Dictionary<Pet, Electron> dictionary = hLcHYxpApHW;
				Electron yohDjHuNt9AuPB1mp5wn2 = yohDjHuNt9AuPB1mp5wn.uMEuNCmZTXi();
				yohDjHuNt9AuPB1mp5wn2.bXZuNpCanpk(true);
				dictionary[key2] = yohDjHuNt9AuPB1mp5wn2;
			}
		}
		if (c08HY8ilZvM.Remove(P_0) && NyJHYS0HU3j.TryGetValue(P_0, out var value3))
		{
			NyJHYS0HU3j[P_0] = value3 | eh2HdWmyAPc(value3);
		}
		siUHdBEPAFd(P_1);
	}

	private void A44HdZhdmto(uint P_0, CombatCatalog? P_1)
	{
		Pet[] array = null;
		Pet pet = default(Pet);
		Electron electron = null;
		Pet pet2 = default(Pet);
		int num2 = 0;
		Pet key = default(Pet);
		Pet pet3 = default(Pet);
		Electron value = null;
		KeyValuePair<Pet, Electron> keyValuePair = default(KeyValuePair<Pet, Electron>);
		Pet pet4 = default(Pet);
		if (NyJHYS0HU3j.Count == 0)
		{
			return;
		}
		if (P_1 != null && kxrHYO7Ey4X != P_1)
		{
			kxrHYO7Ey4X = P_1;
			array = c08HY8ilZvM.ToArray();
			for (num2 = 0; num2 < array.Length; num2++)
			{
				pet4 = array[num2];
				siUHdBEPAFd(pet4);
			}
		}
		if (P_0 <= KaeHYDryk5q)
		{
			return;
		}
		if (P_0 > KaeHYDryk5q + 1)
		{
			array = NyJHYS0HU3j.Keys.ToArray();
			for (num2 = 0; num2 < array.Length; num2++)
			{
				pet = array[num2];
				NyJHYS0HU3j[pet] = (TargetEffectKind)7;
			}
			hLcHYxpApHW.Clear();
		}
		KaeHYDryk5q = P_0;
		iw7HYLQ7QRm.Clear();
		FPyHY5VlfFO.Clear();
		svCHYrOKhKk.Clear();
		cI8HYcicrOG.Clear();
		KeyValuePair<Pet, Electron>[] array2 = hLcHYxpApHW.ToArray();
		for (num2 = 0; num2 < array2.Length; num2++)
		{
			keyValuePair = array2[num2];
			keyValuePair.Deconstruct(out key, out value);
			pet2 = key;
			electron = value;
			if (!electron.XrruNkoUMZ8() && electron.Until <= P_0)
			{
				hLcHYxpApHW.Remove(pet2);
			}
		}
		num2 = g85HYJxCOeQ.State.WeatherId;
		if (num2 == 4 || num2 == 15)
		{
			if (g85HYJxCOeQ.State.WeatherEndRound > P_0)
			{
				array = NyJHYS0HU3j.Keys.Where(xaZHdRvCGsN).ToArray();
				for (num2 = 0; num2 < array.Length; num2++)
				{
					pet3 = array[num2];
					NyJHYS0HU3j[pet3] = eh2HdWmyAPc(NyJHYS0HU3j[pet3]);
					c08HY8ilZvM.Remove(pet3);
				}
			}
		}
		else
		{
		}
	}

	private void gBQHdU10LdP(AttackResInfo P_0, Pet P_1, Pet P_2, bool P_3, bool P_4, bool P_5)
	{
		CallbackScope22_0 CS_0024_003C_003E8__locals10 = new CallbackScope22_0();
		CS_0024_003C_003E8__locals10.D3Cu9QQl0ZS = P_2;
		TargetEffectKind targetEffectKind = (TargetEffectKind)0;
		TargetEffectKind targetEffectKind2 = (TargetEffectKind)0;
		Electron value = null;
		SpiritState spiritState = null;
		int? num2 = null;
		int num3 = 0;
		uint num4 = 0u;
		Electron value2 = null;
		if (!xaZHdRvCGsN(P_1))
		{
			return;
		}
		byte skillType = P_0.SkillType;
		int num5;
		if (skillType < 2 || skillType > 4)
		{
			skillType = P_0.SkillType;
			if (skillType == 1)
			{
			}
			else
			{
				if (skillType != 5)
				{
					num5 = 1;
					goto IL_00ba;
				}
			}
			num5 = ((!P_3) ? 1 : 0);
			goto IL_00ba;
		}
		FPyHY5VlfFO.Add(P_1);
		return;
		IL_02fe:
		int num6;
		TargetEffectKind value3;
		if ((byte)num6 != 0)
		{
			targetEffectKind2 = value3 & (TargetEffectKind)1;
			if (value3.HasFlag((TargetEffectKind)4))
			{
				targetEffectKind2 |= (TargetEffectKind)1;
			}
			if (value3.HasFlag((TargetEffectKind)2))
			{
				targetEffectKind2 |= (TargetEffectKind)4;
			}
			if (!BloodRules.HasAwakenedTalent(spiritState, 105))
			{
				if (P_1.z2hu2yR4qZD() == g85HYJxCOeQ.RivalUin && spiritState.TalentId == 0)
				{
					value3 |= targetEffectKind2;
				}
			}
			else
			{
				value3 = targetEffectKind2;
			}
		}
		goto IL_05e6;
		IL_00ba:
		;
		if ((num5 | (P_4 ? 1 : 0)) != 0)
		{
			return;
		}
		int num8 = ((P_0.SkillType == 1 && !P_5) ? (FPyHY5VlfFO.Add(P_1) ? 1 : 0) : 0);
		bool flag8 = (byte)num8 != 0;
		object obj = kxrHYO7Ey4X?.Skill(P_0.SkillId);
		CombatSkill combatSkill = (CombatSkill)obj;
		if (flag8 && combatSkill != null)
		{
			svCHYrOKhKk[P_1] = combatSkill.DamageType;
			if (combatSkill.DamageType == 3 && cI8HYcicrOG.TryGetValue(P_1, out value2))
			{
				if (hLcHYxpApHW.GetValueOrDefault(P_1) == value2)
				{
					hLcHYxpApHW.Remove(P_1);
				}
			}
		}
		if (!NyJHYS0HU3j.TryGetValue(P_1, out value3) || CS_0024_003C_003E8__locals10.D3Cu9QQl0ZS.z2hu2yR4qZD() != MZGHdCvg798(P_1.z2hu2yR4qZD()) || !xaZHdRvCGsN(CS_0024_003C_003E8__locals10.D3Cu9QQl0ZS) || (!flag8 && !P_5) || !iw7HYLQ7QRm.Add((P_1, P_0.SkillId, P_5)))
		{
			return;
		}
		if (c08HY8ilZvM.Remove(P_1))
		{
			value3 |= eh2HdWmyAPc(value3);
		}
		if (P_0.SkillId == 3650 && flag8 && P_0.SkillBgFlag == 6)
		{
			if (P_0.Weather == 18)
			{
				value3 = (TargetEffectKind)1;
			}
			if (P_0.Weather == 4)
			{
				targetEffectKind = value3 & (TargetEffectKind)(-2);
				value3 = ((targetEffectKind == (TargetEffectKind)0) ? ((TargetEffectKind)6) : targetEffectKind);
			}
		}
		if (flag8 && P_0.SkillId == 3651 && !P_0.IsMiss && !value3.HasFlag((TargetEffectKind)1))
		{
			hLcHYxpApHW.TryAdd(CS_0024_003C_003E8__locals10.D3Cu9QQl0ZS, new Electron(P_1, bFCHYw0eF9H + 3));
		}
		if (flag8 && P_0.SkillId == 3652 && !P_0.IsMiss && hLcHYxpApHW.TryGetValue(CS_0024_003C_003E8__locals10.D3Cu9QQl0ZS, out value))
		{
			if (svCHYrOKhKk.GetValueOrDefault(CS_0024_003C_003E8__locals10.D3Cu9QQl0ZS) == 3)
			{
				hLcHYxpApHW.Remove(CS_0024_003C_003E8__locals10.D3Cu9QQl0ZS);
			}
			else
			{
				cI8HYcicrOG[CS_0024_003C_003E8__locals10.D3Cu9QQl0ZS] = value;
			}
		}
		spiritState = zQHHdht7V1E(P_1);
		int? num11 = combatSkill?.Property;
		num2 = num11;
		if (!num2.HasValue)
		{
		}
		else
		{
			num3 = num2.GetValueOrDefault();
			if (num3 == 4)
			{
			}
			else
			{
				if (num3 != 17)
				{
					goto IL_05e6;
				}
			}
			num4 = P_0.SkillId;
			if (num4 == 1305 || num4 == 1431)
			{
			}
			else
			{
				if (num4 != 3650)
				{
					num4 = P_0.SkillId;
					if (num4 <= 1647)
					{
						if (num4 == 1198)
						{
							num6 = 1;
						}
						else
						{
							if (num4 != 1647)
							{
								goto IL_0688;
							}
							num6 = 1;
						}
					}
					else
					{
						if (num4 != 2349 && num4 != 3652)
						{
							goto IL_0688;
						}
						num6 = 1;
					}
					goto IL_02fe;
				}
			}
		}
		goto IL_05e6;
		IL_05e6:
		NyJHYS0HU3j[P_1] = value3;
		return;
		IL_0688:
		num6 = (P_0.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals10.D3Cu9QQl0ZS.z2hu2yR4qZD() && f.Index == CS_0024_003C_003E8__locals10.D3Cu9QQl0ZS.iCyu20Ba5gZ() && (f.HpVar.HpV < 0 || f.BuffVars.Count > 0 || f.ImmunityVars.Count > 0)) ? 1 : 0);
		goto IL_02fe;
	}

	private void tuUHdm2Gqka()
	{
		Pet key;
		foreach (KeyValuePair<Pet, TargetEffectKind> item in NyJHYS0HU3j)
		{
			item.Deconstruct(out key, out var value);
			Pet oaWBb0uNfg9LdesISqo4 = key;
			TargetEffectKind dnFAwBuNmxXKuW97UdDY = value;
			SpiritState spiritState = zQHHdht7V1E(oaWBb0uNfg9LdesISqo4);
			if (spiritState != null)
			{
				int num3;
				if (!c08HY8ilZvM.Contains(oaWBb0uNfg9LdesISqo4))
				{
					num3 = (int)dnFAwBuNmxXKuW97UdDY;
				}
				else
				{
					num3 = (int)(dnFAwBuNmxXKuW97UdDY | eh2HdWmyAPc(dnFAwBuNmxXKuW97UdDY));
				}
				TargetEffectKind dnFAwBuNmxXKuW97UdDY2 = (TargetEffectKind)num3;
				string text = ((dnFAwBuNmxXKuW97UdDY2 == (TargetEffectKind)1) ? "基态·电子0层" : (dnFAwBuNmxXKuW97UdDY2.HasFlag((TargetEffectKind)1) ? "" : "激发态·电子1层"));
				if (text.Length > 0)
				{
					spiritState.TalentDisplayMarks["timed-target/crystal-state"] = new TalentDisplayMark("crystal_state", text, null, HoverOnly: true, text);
				}
			}
		}
		foreach (KeyValuePair<Pet, Electron> item2 in hLcHYxpApHW)
		{
			item2.Deconstruct(out key, out var value2);
			Pet oaWBb0uNfg9LdesISqo5 = key;
			Electron yohDjHuNt9AuPB1mp5wn = value2;
			if (JxJHYmWVXxj.GetValueOrDefault(oaWBb0uNfg9LdesISqo5) > 0)
			{
				SpiritState spiritState2 = zQHHdht7V1E(oaWBb0uNfg9LdesISqo5);
				if (spiritState2 != null)
				{
					string text2 = (yohDjHuNt9AuPB1mp5wn.XrruNkoUMZ8() ? "换下失效" : $"剩{yohDjHuNt9AuPB1mp5wn.Until - KaeHYDryk5q}回合");
					spiritState2.TalentDisplayMarks["timed-target/crystal_electron"] = new TalentDisplayMark("crystal_electron", "电子1层·" + text2 + "\n使用技能额外消耗1PP，受到电或机械系宠物的伤害提升25%。", "1", HoverOnly: false, "电子1层·" + text2)
					{
						Origin = MarkOrigin.Enemy
					};
				}
			}
		}
	}

	public TimedTargetMechanics(CombatModel model, GuardFormulaObserver? actions = null)
	{
		g85HYJxCOeQ = model;
		vcBHYd4PLr1 = actions;
		NyJHYS0HU3j = new Dictionary<Pet, TargetEffectKind>();
		hLcHYxpApHW = new Dictionary<Pet, Electron>();
		cI8HYcicrOG = new Dictionary<Pet, Electron>();
		svCHYrOKhKk = new Dictionary<Pet, int>();
		FPyHY5VlfFO = new HashSet<Pet>();
		iw7HYLQ7QRm = new HashSet<(Pet, uint, bool)>();
		c08HY8ilZvM = new HashSet<Pet>();
		uxsHYYvlRL1 = new Dictionary<(Pet, Pet, uint, uint), Effect>();
		UfLHY4Snjvf = new Dictionary<(Pet, string), TargetMark>();
		dxOHYeArGIk = new Dictionary<Pet, int>();
		bnjHYiunCDl = new Dictionary<Pet, int>();
		wllHYFKhadd = new Dictionary<Pet, MarkOrigin>();
		vNAHY751D1p = new Dictionary<Pet, uint>();
		VqEHYnS9WYt = new HashSet<uint>();
		YQEHY3lTgVb = new Dictionary<Pet, uint>();
		or4HYVrdiWj = new Dictionary<Pet, int>();
		kENHYlcP0qS = new FightBlockOccurrenceTracker();
		mcPHYWBYMQP = new HashSet<(Pet, Pet, uint)>();
		mDUHYBxjnNA = new Dictionary<(uint, byte, uint), uint>();
		fKfHYj7b9CT = new HashSet<(uint, byte, uint, byte, uint, byte)>();
		qs4HYZf3aMT = new Dictionary<Pet, uint>();
		tOyHYUyIKbL = new Dictionary<uint, byte>();
		JxJHYmWVXxj = new Dictionary<Pet, int>();
		f1xHYt2qrvK = new HashSet<(Pet, uint)>();
		Kn7HYhudD2m = new Dictionary<Pet, uint>();
		vXRHYXsi6H6 = new Dictionary<Pet, int[]>();
		HhIHYRhcVa3 = new HashSet<Pet>();
		WmIHYkti2Jp = new Dictionary<(Pet, Pet), int>();
		p8AHYpWmSxZ = new HashSet<Pet>();
	}

	internal static string? cV4Hdt2DOLP(uint P_0)
	{
		if (P_0 > 2034)
		{
			if (P_0 <= 2432)
			{
				if (P_0 == 2430 || P_0 == 2432)
				{
					return "reincarnation_circle";
				}
			}
			else
			{
				switch (P_0)
				{
				case 3921u:
					return "garbled_code";
				case 3651u:
					return "crystal_electron";
				}
			}
		}
		else
		{
			switch (P_0)
			{
			case 1659u:
				return "war_illusion";
			case 2034u:
				return "earth_hatred";
			case 1805u:
			case 1807u:
				return "fire_dance";
			}
		}
		return MUvHYvKigcv.GetValueOrDefault(P_0)?.rCCu2mt6mIP();
	}

	private bool iQ3HdwkKA5R(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != g85HYJxCOeQ.MyUin)
			{
				return P_0 == g85HYJxCOeQ.RivalUin;
			}
			return true;
		}
		return false;
	}

	private uint MZGHdCvg798(uint P_0)
	{
		if (P_0 != g85HYJxCOeQ.MyUin)
		{
			return g85HYJxCOeQ.MyUin;
		}
		return g85HYJxCOeQ.RivalUin;
	}

	private SpiritState? zQHHdht7V1E(Pet P_0)
	{
		if (iQ3HdwkKA5R(P_0.z2hu2yR4qZD()))
		{
			return BattleState.Find((P_0.z2hu2yR4qZD() == g85HYJxCOeQ.MyUin) ? g85HYJxCOeQ.MySpirits : g85HYJxCOeQ.RivalSpirits, P_0.iCyu20Ba5gZ());
		}
		return null;
	}

	private IEnumerable<SpiritState> SruHdXflDpG()
	{
		return g85HYJxCOeQ.MySpirits.Concat(g85HYJxCOeQ.RivalSpirits);
	}

	private bool xaZHdRvCGsN(Pet P_0)
	{
		if (tOyHYUyIKbL.GetValueOrDefault(P_0.z2hu2yR4qZD()) == P_0.iCyu20Ba5gZ())
		{
			return JxJHYmWVXxj.GetValueOrDefault(P_0) > 0;
		}
		return false;
	}

	private static bool gRCHdQaoA5j(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any(delegate(AttackAffect f)
			{
				if (f.HpVar.HitTimes <= 0 && (f.IsPp || f.HpVar.HpV == 0) && f.BuffVars.Count <= 0)
				{
					if (f.ImmunityVars.Count > 0)
					{
						return true;
					}
					if (!f.HasAllHp)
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
		UTmHYbm2wrC();
		fBuHYg8FSbF();
		AdGHdqKYOQR();
		WmIHYkti2Jp.Clear();
		p8AHYpWmSxZ.Clear();
		wllHYFKhadd.Clear();
		vNAHY751D1p.Clear();
		uxsHYYvlRL1.Clear();
		UfLHY4Snjvf.Clear();
		dxOHYeArGIk.Clear();
		bnjHYiunCDl.Clear();
		VqEHYnS9WYt.Clear();
		PJ3HYaYpAYO = 0u;
		mcPHYWBYMQP.Clear();
		tOyHYUyIKbL.Clear();
		JxJHYmWVXxj.Clear();
		mDUHYBxjnNA.Clear();
		fKfHYj7b9CT.Clear();
		qs4HYZf3aMT.Clear();
		f1xHYt2qrvK.Clear();
		YQEHY3lTgVb.Clear();
		or4HYVrdiWj.Clear();
		kENHYlcP0qS.EjiHbK1rPca();
		avBHYIKii00 = false;
		bFCHYw0eF9H = (NfSHYCBVJiv = 0u);
	}

	public void Begin(CombatCatalog? catalog = null)
	{
		WmIHYkti2Jp.Clear();
		p8AHYpWmSxZ.Clear();
		icPHYHAKwmG();
		tOyHYUyIKbL[g85HYJxCOeQ.MyUin] = (byte)g85HYJxCOeQ.MyActiveIndex;
		tOyHYUyIKbL[g85HYJxCOeQ.RivalUin] = (byte)g85HYJxCOeQ.RivalActiveIndex;
		foreach (SpiritState mySpirit in g85HYJxCOeQ.MySpirits)
		{
			JxJHYmWVXxj[new Pet(g85HYJxCOeQ.MyUin, (byte)mySpirit.Index)] = mySpirit.Hp;
		}
		foreach (SpiritState rivalSpirit in g85HYJxCOeQ.RivalSpirits)
		{
			JxJHYmWVXxj[new Pet(g85HYJxCOeQ.RivalUin, (byte)rivalSpirit.Index)] = rivalSpirit.Hp;
		}
		zZPHdvqrBrF(catalog);
		if (SruHdXflDpG().Any((SpiritState sp) => sp.Id == 3420 || ((IEnumerable<ushort>)sp.SkillIds).Contains((ushort)3931)))
		{
			b2uHdNTPniC();
		}
	}

	private void b2uHdNTPniC()
	{
		avBHYIKii00 = true;
		foreach (SpiritState mySpirit in g85HYJxCOeQ.MySpirits)
		{
			or4HYVrdiWj[new Pet(g85HYJxCOeQ.MyUin, (byte)mySpirit.Index)] = mySpirit.Stages[4];
		}
		foreach (SpiritState rivalSpirit in g85HYJxCOeQ.RivalSpirits)
		{
			or4HYVrdiWj[new Pet(g85HYJxCOeQ.RivalUin, (byte)rivalSpirit.Index)] = rivalSpirit.Stages[4];
		}
	}

	private void JJkHd2hckwj(uint P_0, byte P_1, bool P_2 = false)
	{
		bool flag = !iQ3HdwkKA5R(P_0);
		if (!flag)
		{
			bool flag2;
			if (P_1 >= 1 && P_1 <= 6)
			{
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = zQHHdht7V1E(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = tOyHYUyIKbL.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		Pet oaWBb0uNfg9LdesISqo4 = new Pet(P_0, valueOrDefault);
		tOyHYUyIKbL[P_0] = P_1;
		qs4HYZf3aMT[oaWBb0uNfg9LdesISqo4] = Math.Max(bFCHYw0eF9H, g85HYJxCOeQ.Round) + 1;
		GQjHdjDXTFc(oaWBb0uNfg9LdesISqo4, new Pet(P_0, P_1));
		dBpHYG9Jtup(oaWBb0uNfg9LdesISqo4);
		bnjHYiunCDl.Remove(oaWBb0uNfg9LdesISqo4);
		if (P_2 || bFCHYw0eF9H > PJ3HYaYpAYO)
		{
			VqEHYnS9WYt.Remove(P_0);
		}
		wllHYFKhadd.Remove(oaWBb0uNfg9LdesISqo4);
		vNAHY751D1p.Remove(oaWBb0uNfg9LdesISqo4);
		WSaHdTePdD7(oaWBb0uNfg9LdesISqo4);
		YQEHY3lTgVb.Remove(oaWBb0uNfg9LdesISqo4);
		Kn7HYhudD2m.Remove(oaWBb0uNfg9LdesISqo4);
		(Pet, Pet, uint, uint)[] array = uxsHYYvlRL1.Keys.ToArray();
		foreach ((Pet, Pet, uint, uint) key in array)
		{
			Effect a023LGu2GFfOMSfCYGlp = uxsHYYvlRL1[key];
			if (!(a023LGu2GFfOMSfCYGlp.Source != oaWBb0uNfg9LdesISqo4) || !(a023LGu2GFfOMSfCYGlp.Target != oaWBb0uNfg9LdesISqo4))
			{
				uint num2 = a023LGu2GFfOMSfCYGlp.pRIu28oclft();
				if ((num2 == 1763 || num2 == 2383) ? true : false)
				{
					uxsHYYvlRL1.Remove(key);
					continue;
				}
				Dictionary<(Pet, Pet, uint, uint), Effect> dictionary = uxsHYYvlRL1;
				Effect a023LGu2GFfOMSfCYGlp2 = a023LGu2GFfOMSfCYGlp.Ouou2o5aVW1();
				a023LGu2GFfOMSfCYGlp2.EETu27o1ajw(false);
				dictionary[key] = a023LGu2GFfOMSfCYGlp2;
			}
		}
	}

	private bool fb8Hd9DEwmI(uint P_0, byte P_1, uint P_2)
	{
		byte valueOrDefault = tOyHYUyIKbL.GetValueOrDefault(P_0);
		if (valueOrDefault != P_1)
		{
			if (valueOrDefault != P_2 && mDUHYBxjnNA.TryGetValue((P_0, P_1, P_2), out var value) && bFCHYw0eF9H <= value)
			{
				return false;
			}
		}
		mDUHYBxjnNA[(P_0, P_1, P_2)] = Math.Max(bFCHYw0eF9H, g85HYJxCOeQ.Round) + 1;
		return true;
	}

	public void OnReplace(ReplaceSpirit c)
	{
		if (tOyHYUyIKbL.GetValueOrDefault(c.Id) == c.OldIndex || tOyHYUyIKbL.GetValueOrDefault(c.Id) == c.NewIndex)
		{
			fb8Hd9DEwmI(c.Id, c.OldIndex, c.NewIndex);
			JJkHd2hckwj(c.Id, c.NewIndex, true);
			i5QHYy3SUvA();
		}
	}

	public bool BeginDecision(uint round, CombatCatalog? catalog = null)
	{
		NfSHYCBVJiv = Math.Max(NfSHYCBVJiv, round);
		A44HdZhdmto(round, catalog);
		return i5QHYy3SUvA();
	}

	public IReadOnlyList<ContinuationEffectNotice> ObserveRound(FightResult result, CombatCatalog? catalog = null, Func<AttackResInfo, int, bool>? isContinuation = null)
	{
		if (result.Round < bFCHYw0eF9H || result.Round < g85HYJxCOeQ.Round)
		{
			return Array.Empty<ContinuationEffectNotice>();
		}
		List<ContinuationEffectNotice> list = null;
		int num = 0;
		if (tOyHYUyIKbL.Count == 0)
		{
			Begin(catalog);
		}
		A44HdZhdmto(result.Round, catalog);
		if (!avBHYIKii00 && result.Blocks.Any((FightBlock fightBlock) => fightBlock.Value is AttackResInfo attackResInfo && attackResInfo.SkillId == 3931))
		{
			b2uHdNTPniC();
		}
		object obj = ((avBHYIKii00 || nDXHY9eAT9Z) ? (from item in kENHYlcP0qS.jhIHbPSdaYp(result)
			select item.Item1).ToHashSet(ReferenceEqualityComparer.Instance) : null);
		HashSet<object> hashSet = (HashSet<object>)obj;
		byte value = 0;
		uint value2;
		if (result.Round != bFCHYw0eF9H)
		{
			if (result.Round - bFCHYw0eF9H > 1)
			{
				WmIHYkti2Jp.Clear();
				foreach (KeyValuePair<uint, byte> item in tOyHYUyIKbL)
				{
					item.Deconstruct(out value2, out value);
					uint p_ = value2;
					byte p_2 = value;
					SpiritState spiritState = zQHHdht7V1E(new Pet(p_, p_2));
					if (spiritState != null && spiritState.Id == 3410)
					{
						p8AHYpWmSxZ.Add(new Pet(p_, p_2));
					}
				}
				UfLHY4Snjvf.Clear();
				dxOHYeArGIk.Clear();
				bnjHYiunCDl.Clear();
				PJ3HYaYpAYO = result.Round;
				VqEHYnS9WYt.Add(g85HYJxCOeQ.MyUin);
				VqEHYnS9WYt.Add(g85HYJxCOeQ.RivalUin);
				wllHYFKhadd.Clear();
				vNAHY751D1p.Clear();
				Kn7HYhudD2m.Clear();
				bool dVvHY2wuugG = DVvHY2wuugG;
				Pet? bgAHYQvA5qv = BgAHYQvA5qv;
				DVvHY2wuugG = dVvHY2wuugG | !bgAHYQvA5qv.HasValue;
				QkSHYNerT9E = false;
				vXRHYXsi6H6.Clear();
			}
			bFCHYw0eF9H = result.Round;
			f1xHYt2qrvK.Clear();
			fKfHYj7b9CT.Clear();
			mcPHYWBYMQP.Clear();
			HhIHYRhcVa3.Clear();
		}
		using (List<FightBlock>.Enumerator enumerator2 = result.Blocks.GetEnumerator())
		{
			uint[] array = null;
			int num2 = 0;
			bool flag = false;
			(Pet, Pet, uint, uint) tuple = default((Pet, Pet, uint, uint));
			bool flag2 = false;
			bool flag3 = false;
			SpiritState spiritState2 = null;
			GuardState guardState = null;
			int num3 = 0;
			uint value3 = 0u;
			uint num4 = 0u;
			byte b = 0;
			uint value4 = 0u;
			while (enumerator2.MoveNext())
			{
				FightBlock current = enumerator2.Current;
				CallbackScope85_0 CS_0024_003C_003E8__locals148 = new CallbackScope85_0();
				CS_0024_003C_003E8__locals148.garu9TUBL4Z = this;
				bool flag5 = hashSet?.Contains(current) ?? false;
				bool flag7 = avBHYIKii00 && flag5;
				BuffAffect buffAffect = current.Value as BuffAffect;
				if (buffAffect != null)
				{
					if (nDXHY9eAT9Z && flag5)
					{
						uNAHYu2V5VT(buffAffect);
					}
					eHlHdzUXPbU(buffAffect, flag7);
					continue;
				}
				object value5 = current.Value;
				CS_0024_003C_003E8__locals148.Bgju9pPRj4X = value5 as AttackResInfo;
				if (CS_0024_003C_003E8__locals148.Bgju9pPRj4X == null)
				{
					continue;
				}
				num++;
				if (!iQ3HdwkKA5R(CS_0024_003C_003E8__locals148.Bgju9pPRj4X.OffenseId))
				{
					continue;
				}
				if (CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillType == 2)
				{
					if (!fb8Hd9DEwmI(CS_0024_003C_003E8__locals148.Bgju9pPRj4X.OffenseId, CS_0024_003C_003E8__locals148.Bgju9pPRj4X.OffenseIndex, CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId))
					{
						continue;
					}
				}
				bool flag10 = gRCHdQaoA5j(CS_0024_003C_003E8__locals148.Bgju9pPRj4X);
				bool flag11 = CombatModel.t4ggvr3bS3v(CS_0024_003C_003E8__locals148.Bgju9pPRj4X);
				MUvHYvKigcv.TryGetValue(CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId, out TargetMark value6);
				value2 = CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId;
				bool flag12 = ((value2 == 1805 || value2 == 1807) ? true : false);
				bool flag13 = flag12;
				value2 = CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId;
				flag12 = ((value2 == 2430 || value2 == 2432) ? true : false);
				bool flag14 = flag12;
				bool flag15 = !fKfHYj7b9CT.Add((CS_0024_003C_003E8__locals148.Bgju9pPRj4X.OffenseId, CS_0024_003C_003E8__locals148.Bgju9pPRj4X.OffenseIndex, CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId, CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillType, CS_0024_003C_003E8__locals148.Bgju9pPRj4X.DefenseId, CS_0024_003C_003E8__locals148.Bgju9pPRj4X.DefenseIndex));
				if (CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillType == 2)
				{
					goto IL_05de;
				}
				if (CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillType == 1 && flag10)
				{
					if (!flag11)
					{
						goto IL_05de;
					}
				}
				goto IL_17c7;
				IL_09a6:
				int num6;
				if ((num6 & (flag10 ? 1 : 0)) != 0)
				{
					if (flag11)
					{
						if (!CS_0024_003C_003E8__locals148.Bgju9pPRj4X.IsMiss)
						{
							goto IL_110f;
						}
					}
					if (CS_0024_003C_003E8__locals148.FQHu9kNbQox.z2hu2yR4qZD() == MZGHdCvg798(CS_0024_003C_003E8__locals148.Vgwu9sODiBv.z2hu2yR4qZD()) && xaZHdRvCGsN(CS_0024_003C_003E8__locals148.Vgwu9sODiBv) && xaZHdRvCGsN(CS_0024_003C_003E8__locals148.FQHu9kNbQox))
					{
						object obj2 = zQHHdht7V1E(CS_0024_003C_003E8__locals148.Vgwu9sODiBv)?.GuardEffects.GetValueOrDefault(1760u);
						guardState = (GuardState)obj2;
						if (guardState != null && guardState.Permanent)
						{
							uxsHYYvlRL1[(CS_0024_003C_003E8__locals148.Vgwu9sODiBv, CS_0024_003C_003E8__locals148.FQHu9kNbQox, 1763u, bFCHYw0eF9H)] = new Effect(CS_0024_003C_003E8__locals148.Vgwu9sODiBv, CS_0024_003C_003E8__locals148.FQHu9kNbQox, 1763u, bFCHYw0eF9H, bFCHYw0eF9H + 1, P_5: false);
						}
					}
				}
				goto IL_110f;
				IL_110f:
				if ((object)value6 == null)
				{
				}
				else if (!(CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillType != 1 || CS_0024_003C_003E8__locals148.Bgju9pPRj4X.IsMiss || flag11) && CS_0024_003C_003E8__locals148.FQHu9kNbQox.z2hu2yR4qZD() == MZGHdCvg798(CS_0024_003C_003E8__locals148.Vgwu9sODiBv.z2hu2yR4qZD()) && xaZHdRvCGsN(CS_0024_003C_003E8__locals148.Vgwu9sODiBv))
				{
					if (xaZHdRvCGsN(CS_0024_003C_003E8__locals148.FQHu9kNbQox) && ((CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId == 3902) ? mlTHd1ttZco(CS_0024_003C_003E8__locals148.Bgju9pPRj4X, CS_0024_003C_003E8__locals148.Vgwu9sODiBv, CS_0024_003C_003E8__locals148.FQHu9kNbQox) : CS_0024_003C_003E8__locals148.Bgju9pPRj4X.AttackAffects.Any(delegate(AttackAffect f)
					{
						if (f.Id != CS_0024_003C_003E8__locals148.FQHu9kNbQox.z2hu2yR4qZD() || f.Index != CS_0024_003C_003E8__locals148.FQHu9kNbQox.iCyu20Ba5gZ())
						{
							return false;
						}
						if (CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId == 3323)
						{
							if (!f.IsPp)
							{
								HpVar hpVar = f.HpVar;
								if ((object)hpVar != null && hpVar.HitTimes > 0)
								{
									return hpVar.HpV <= 0;
								}
								return false;
							}
							return false;
						}
						return f.HpVar.HitTimes > 0 || (!f.IsPp && f.HpVar.HpV < 0);
					})) && mcPHYWBYMQP.Add((CS_0024_003C_003E8__locals148.Vgwu9sODiBv, CS_0024_003C_003E8__locals148.FQHu9kNbQox, CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId)))
					{
						UfLHY4Snjvf[(CS_0024_003C_003E8__locals148.FQHu9kNbQox, value6.rCCu2mt6mIP())] = value6;
					}
				}
				if (flag13 && !CS_0024_003C_003E8__locals148.Bgju9pPRj4X.IsMiss && CS_0024_003C_003E8__locals148.FQHu9kNbQox.z2hu2yR4qZD() == MZGHdCvg798(CS_0024_003C_003E8__locals148.Vgwu9sODiBv.z2hu2yR4qZD()) && xaZHdRvCGsN(CS_0024_003C_003E8__locals148.Vgwu9sODiBv) && xaZHdRvCGsN(CS_0024_003C_003E8__locals148.FQHu9kNbQox))
				{
					spiritState2 = zQHHdht7V1E(CS_0024_003C_003E8__locals148.Vgwu9sODiBv);
					if (spiritState2 != null && spiritState2.Id == 2427 && i9PHdAlgFOq(CS_0024_003C_003E8__locals148.Bgju9pPRj4X, spiritState2) && f1xHYt2qrvK.Add((CS_0024_003C_003E8__locals148.Vgwu9sODiBv, CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId)))
					{
						dxOHYeArGIk[CS_0024_003C_003E8__locals148.FQHu9kNbQox] = dxOHYeArGIk.GetValueOrDefault(CS_0024_003C_003E8__locals148.FQHu9kNbQox) + 1;
					}
				}
				flag12 = CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillType == 1;
				if (flag12)
				{
					value2 = CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId;
					if (value2 != 2017)
					{
						if (value2 == 2383)
						{
							flag = true;
							flag12 = true;
							goto IL_0c35;
						}
						flag = false;
					}
					else
					{
						flag = true;
					}
					flag12 = flag;
				}
				goto IL_0c35;
				IL_17c7:
				CS_0024_003C_003E8__locals148.Vgwu9sODiBv = new Pet(CS_0024_003C_003E8__locals148.Bgju9pPRj4X.OffenseId, CS_0024_003C_003E8__locals148.Bgju9pPRj4X.OffenseIndex);
				CS_0024_003C_003E8__locals148.FQHu9kNbQox = new Pet(CS_0024_003C_003E8__locals148.Bgju9pPRj4X.DefenseId, CS_0024_003C_003E8__locals148.Bgju9pPRj4X.DefenseIndex);
				if (NyJHYS0HU3j.Count != 0)
				{
					gBQHdU10LdP(CS_0024_003C_003E8__locals148.Bgju9pPRj4X, CS_0024_003C_003E8__locals148.Vgwu9sODiBv, CS_0024_003C_003E8__locals148.FQHu9kNbQox, flag10, flag11, isContinuation?.Invoke(CS_0024_003C_003E8__locals148.Bgju9pPRj4X, num) ?? false);
				}
				value2 = CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId;
				if (value2 - 3921 > 1)
				{
					flag12 = false;
				}
				else
				{
					flag12 = true;
					Sf9HY65d8DG(CS_0024_003C_003E8__locals148.Bgju9pPRj4X, CS_0024_003C_003E8__locals148.Vgwu9sODiBv, CS_0024_003C_003E8__locals148.FQHu9kNbQox, flag10, flag11);
				}
				if (!(CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId != 1659 || CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillType != 1 || flag11))
				{
					SpiritState spiritState3 = zQHHdht7V1E(CS_0024_003C_003E8__locals148.Vgwu9sODiBv);
					if (spiritState3 != null && spiritState3.Id == 2366 && xaZHdRvCGsN(CS_0024_003C_003E8__locals148.Vgwu9sODiBv) && xaZHdRvCGsN(CS_0024_003C_003E8__locals148.FQHu9kNbQox) && CS_0024_003C_003E8__locals148.FQHu9kNbQox.z2hu2yR4qZD() == MZGHdCvg798(CS_0024_003C_003E8__locals148.Vgwu9sODiBv.z2hu2yR4qZD()) && K6HHdsZ1b9N(CS_0024_003C_003E8__locals148.Bgju9pPRj4X, CS_0024_003C_003E8__locals148.Vgwu9sODiBv, CS_0024_003C_003E8__locals148.FQHu9kNbQox) && f1xHYt2qrvK.Add((CS_0024_003C_003E8__locals148.Vgwu9sODiBv, 1659u)))
					{
						wllHYFKhadd[CS_0024_003C_003E8__locals148.Vgwu9sODiBv] = MarkOrigin.Self;
						wllHYFKhadd[CS_0024_003C_003E8__locals148.FQHu9kNbQox] = MarkOrigin.Enemy;
						vNAHY751D1p[CS_0024_003C_003E8__locals148.Vgwu9sODiBv] = bFCHYw0eF9H;
						goto IL_14cc;
					}
				}
				if (CS_0024_003C_003E8__locals148.Bgju9pPRj4X != null && CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId == 1659)
				{
					value = CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillType;
					if ((value == 1 || value == 5) && CS_0024_003C_003E8__locals148.Bgju9pPRj4X.IsHurt)
					{
						flag12 = true;
						goto IL_0860;
					}
				}
				flag12 = false;
				goto IL_0860;
				IL_14cc:
				if (nDXHY9eAT9Z && flag5)
				{
					VHTHY0kNOgP(CS_0024_003C_003E8__locals148.Bgju9pPRj4X, CS_0024_003C_003E8__locals148.Vgwu9sODiBv, CS_0024_003C_003E8__locals148.FQHu9kNbQox);
				}
				if (flag14 && CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillType == 1 && !CS_0024_003C_003E8__locals148.Bgju9pPRj4X.IsMiss && CS_0024_003C_003E8__locals148.FQHu9kNbQox.z2hu2yR4qZD() == MZGHdCvg798(CS_0024_003C_003E8__locals148.Vgwu9sODiBv.z2hu2yR4qZD()))
				{
					SpiritState spiritState4 = zQHHdht7V1E(CS_0024_003C_003E8__locals148.Vgwu9sODiBv);
					if (spiritState4 != null && spiritState4.Id == 2806 && xaZHdRvCGsN(CS_0024_003C_003E8__locals148.Vgwu9sODiBv) && xaZHdRvCGsN(CS_0024_003C_003E8__locals148.FQHu9kNbQox))
					{
						if (!VqEHYnS9WYt.Contains(CS_0024_003C_003E8__locals148.FQHu9kNbQox.z2hu2yR4qZD()) && CS_0024_003C_003E8__locals148.Bgju9pPRj4X.AttackAffects.Any(delegate(AttackAffect f)
						{
							if (f.Id == CS_0024_003C_003E8__locals148.FQHu9kNbQox.z2hu2yR4qZD() && f.Index == CS_0024_003C_003E8__locals148.FQHu9kNbQox.iCyu20Ba5gZ())
							{
								if (f.IsPp)
								{
									return false;
								}
								if (f.HpVar.HitTimes > 0 || f.BuffVars.Count > 0)
								{
									return true;
								}
								return f.ImmunityVars.Count > 0;
							}
							return false;
						}) && f1xHYt2qrvK.Add((CS_0024_003C_003E8__locals148.Vgwu9sODiBv, CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId)))
						{
							num3 = bnjHYiunCDl.GetValueOrDefault(CS_0024_003C_003E8__locals148.FQHu9kNbQox) + 1;
							if (num3 != 4)
							{
								bnjHYiunCDl[CS_0024_003C_003E8__locals148.FQHu9kNbQox] = num3;
							}
							else
							{
								bnjHYiunCDl.Remove(CS_0024_003C_003E8__locals148.FQHu9kNbQox);
							}
						}
					}
				}
				if (flag7 && CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId == 3931)
				{
					ycqHdpTCwqx(CS_0024_003C_003E8__locals148.Bgju9pPRj4X, CS_0024_003C_003E8__locals148.Vgwu9sODiBv, CS_0024_003C_003E8__locals148.FQHu9kNbQox, flag11);
				}
				if (CS_0024_003C_003E8__locals148.Bgju9pPRj4X != null)
				{
					if (CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId == 1763)
					{
						num6 = ((CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillType == 1) ? 1 : 0);
						goto IL_09a6;
					}
				}
				num6 = 0;
				goto IL_09a6;
				IL_0860:
				if (flag12 && flag11 && CS_0024_003C_003E8__locals148.FQHu9kNbQox.z2hu2yR4qZD() == MZGHdCvg798(CS_0024_003C_003E8__locals148.Vgwu9sODiBv.z2hu2yR4qZD()) && xaZHdRvCGsN(CS_0024_003C_003E8__locals148.Vgwu9sODiBv) && xaZHdRvCGsN(CS_0024_003C_003E8__locals148.FQHu9kNbQox) && vNAHY751D1p.TryGetValue(CS_0024_003C_003E8__locals148.Vgwu9sODiBv, out value3) && bFCHYw0eF9H > value3 && bFCHYw0eF9H - value3 <= 2)
				{
					FightSettlementContext wi2gqyHa9Yj = result.wi2gqyHa9Yj;
					if ((wi2gqyHa9Yj == null || wi2gqyHa9Yj.xrRgUqoOviR(num, CS_0024_003C_003E8__locals148.Vgwu9sODiBv.z2hu2yR4qZD(), CS_0024_003C_003E8__locals148.Vgwu9sODiBv.iCyu20Ba5gZ(), 1659u)) && CS_0024_003C_003E8__locals148.Bgju9pPRj4X.AttackAffects.All((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals148.FQHu9kNbQox.z2hu2yR4qZD() && f.Index == CS_0024_003C_003E8__locals148.FQHu9kNbQox.iCyu20Ba5gZ() && f.PpVar.Length == 4))
					{
						List<ContinuationEffectNotice> list2 = list;
						if (list2 == null)
						{
							list2 = (list = new List<ContinuationEffectNotice>());
						}
						ContinuationEffectNotice continuationEffectNotice = new ContinuationEffectNotice(bFCHYw0eF9H, num, CS_0024_003C_003E8__locals148.Vgwu9sODiBv.z2hu2yR4qZD(), CS_0024_003C_003E8__locals148.Vgwu9sODiBv.iCyu20Ba5gZ(), 1659u, (int)(1 + (bFCHYw0eF9H - value3)), Permanent: false, IsGuard: false, IsExpiry: false, OnDeath: false, BroadcastContinuationKind.ContinuousSkill);
						continuationEffectNotice.P66g2uGGp8c(CS_0024_003C_003E8__locals148.Bgju9pPRj4X);
						list2.Add(continuationEffectNotice);
					}
				}
				goto IL_14cc;
				IL_0c35:
				if (flag12 && flag10 && !flag11 && xaZHdRvCGsN(CS_0024_003C_003E8__locals148.Vgwu9sODiBv) && f1xHYt2qrvK.Add((CS_0024_003C_003E8__locals148.Vgwu9sODiBv, CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId)))
				{
					CallbackScope85_0 NOru9f9sw1a = CS_0024_003C_003E8__locals148;
					Pet FJSu919MJ8s = new Pet(MZGHdCvg798(NOru9f9sw1a.Vgwu9sODiBv.z2hu2yR4qZD()), tOyHYUyIKbL.GetValueOrDefault(MZGHdCvg798(NOru9f9sw1a.Vgwu9sODiBv.z2hu2yR4qZD())));
					if (xaZHdRvCGsN(FJSu919MJ8s))
					{
						tuple = (NOru9f9sw1a.Vgwu9sODiBv, FJSu919MJ8s, NOru9f9sw1a.Bgju9pPRj4X.SkillId, bFCHYw0eF9H);
						flag2 = uxsHYYvlRL1.Values.Any((Effect e) => e.Source == NOru9f9sw1a.Vgwu9sODiBv && e.Target == FJSu919MJ8s && e.pRIu28oclft() == NOru9f9sw1a.Bgju9pPRj4X.SkillId && e.HJsu24ctSyS() > NOru9f9sw1a.garu9TUBL4Z.bFCHYw0eF9H);
						flag3 = (NOru9f9sw1a.Bgju9pPRj4X.SkillId == 2017 || !NOru9f9sw1a.Bgju9pPRj4X.IsMiss) && !flag2;
						uxsHYYvlRL1[tuple] = new Effect(NOru9f9sw1a.Vgwu9sODiBv, FJSu919MJ8s, NOru9f9sw1a.Bgju9pPRj4X.SkillId, bFCHYw0eF9H + ((NOru9f9sw1a.Bgju9pPRj4X.SkillId == 2017) ? 1u : 0u), bFCHYw0eF9H + (uint)((NOru9f9sw1a.Bgju9pPRj4X.SkillId == 2017) ? 4 : 2), flag3);
					}
				}
				foreach (AttackAffect attackAffect in CS_0024_003C_003E8__locals148.Bgju9pPRj4X.AttackAffects)
				{
					if (flag7 && attackAffect.ProVars.Ve != 0)
					{
						sQ0HdkQA4ji(new Pet(attackAffect.Id, attackAffect.Index), attackAffect.ProVars.Ve);
					}
					if (attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0))
					{
						ai5Hdfcdrls(new Pet(attackAffect.Id, attackAffect.Index), attackAffect.HpVar.HpLeft);
					}
					if (attackAffect.HasAllHp)
					{
						for (int num9 = 0; num9 < attackAffect.AllSpiritsHp.Count; num9++)
						{
							ai5Hdfcdrls(new Pet(attackAffect.Id, (byte)(num9 + 1)), attackAffect.AllSpiritsHp[num9]);
						}
					}
				}
				continue;
				IL_05de:
				array = new uint[2] { g85HYJxCOeQ.MyUin, g85HYJxCOeQ.RivalUin };
				for (num2 = 0; num2 < array.Length; num2++)
				{
					num4 = array[num2];
					b = (byte)g85HYJxCOeQ.pgCgvcQMYPb(CS_0024_003C_003E8__locals148.Bgju9pPRj4X, num4, tOyHYUyIKbL.GetValueOrDefault(num4));
					flag12 = CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillType != 2;
					if (flag12)
					{
						flag = flag15 || (object)value6 != null || flag13 || flag14;
						if (!flag)
						{
							value2 = CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillId;
							if (value2 <= 1763)
							{
								if (value2 != 1659 && value2 != 1763)
								{
									flag = false;
									flag12 = false;
									goto IL_18f1;
								}
								flag = true;
								flag12 = true;
							}
							else if (value2 == 2034)
							{
								flag = true;
								flag12 = true;
							}
							else if (value2 == 2040)
							{
								flag = true;
								flag12 = true;
							}
							else
							{
								if (value2 - 3921 > 1)
								{
									flag = false;
									flag12 = false;
									goto IL_18f1;
								}
								flag = true;
								flag12 = true;
							}
							goto IL_18ab;
						}
						flag12 = flag;
					}
					if (flag12)
					{
						goto IL_18ab;
					}
					goto IL_18f1;
					IL_18ab:
					if (b != tOyHYUyIKbL.GetValueOrDefault(num4) && qs4HYZf3aMT.TryGetValue(new Pet(num4, b), out value4) && bFCHYw0eF9H <= value4)
					{
						continue;
					}
					goto IL_18f1;
					IL_18f1:
					JJkHd2hckwj(num4, b, CS_0024_003C_003E8__locals148.Bgju9pPRj4X.SkillType == 2 && CS_0024_003C_003E8__locals148.Bgju9pPRj4X.OffenseId == num4);
				}
				goto IL_17c7;
			}
		}
		CombatResultInfo combatResInfo = result.CombatResInfo;
		if (combatResInfo != null && combatResInfo.Finished == 0)
		{
			FightSettlementContext wi2gqyHa9Yj2 = result.wi2gqyHa9Yj;
			if (wi2gqyHa9Yj2 == null || !wi2gqyHa9Yj2.ghFgUQqgkFF())
			{
				using Dictionary<Pet, uint>.Enumerator enumerator5 = vNAHY751D1p.GetEnumerator();
				while (enumerator5.MoveNext())
				{
					CallbackScope85_2 CS_0024_003C_003E8__locals152 = new CallbackScope85_2();
					enumerator5.Current.Deconstruct(out var key, out value2);
					CS_0024_003C_003E8__locals152.x6Kuky5mJnk = key;
					uint num10 = value2;
					if (!xaZHdRvCGsN(CS_0024_003C_003E8__locals152.x6Kuky5mJnk) || bFCHYw0eF9H <= num10 || bFCHYw0eF9H - num10 > 2 || (list != null && list.Any((ContinuationEffectNotice n) => n.SkillId == 1659 && n.OwnerUin == CS_0024_003C_003E8__locals152.x6Kuky5mJnk.z2hu2yR4qZD() && n.SourceIndex == CS_0024_003C_003E8__locals152.x6Kuky5mJnk.iCyu20Ba5gZ())))
					{
						continue;
					}
					int num11 = result.Blocks.Select((FightBlock fightBlock) => fightBlock.Value).OfType<AttackResInfo>().TakeWhile(delegate(AttackResInfo a)
					{
						bool flag20 = a.OffenseId != CS_0024_003C_003E8__locals152.x6Kuky5mJnk.z2hu2yR4qZD() || a.OffenseIndex != CS_0024_003C_003E8__locals152.x6Kuky5mJnk.iCyu20Ba5gZ();
						if (!flag20)
						{
							byte skillType = a.SkillType;
							bool flag21 = ((skillType == 1 || skillType == 3) ? true : false);
							flag20 = !flag21;
						}
						return flag20;
					})
						.Count();
					(list ?? (list = new List<ContinuationEffectNotice>())).Add(new ContinuationEffectNotice(bFCHYw0eF9H, Math.Min(num, num11 + 1), CS_0024_003C_003E8__locals152.x6Kuky5mJnk.z2hu2yR4qZD(), CS_0024_003C_003E8__locals152.x6Kuky5mJnk.iCyu20Ba5gZ(), 1659u, (int)(1 + (bFCHYw0eF9H - num10)), Permanent: false, IsGuard: false, IsExpiry: false, OnDeath: false, BroadcastContinuationKind.ContinuousSkill));
				}
			}
		}
		if (avBHYIKii00 && result.CombatResInfo != null)
		{
			if (iQ3HdwkKA5R(result.Spirit0Uid))
			{
				or4HYVrdiWj[new Pet(result.Spirit0Uid, tOyHYUyIKbL.GetValueOrDefault(result.Spirit0Uid))] = result.Spirit0Base.Ve;
			}
			if (iQ3HdwkKA5R(result.Spirit1Uid))
			{
				or4HYVrdiWj[new Pet(result.Spirit1Uid, tOyHYUyIKbL.GetValueOrDefault(result.Spirit1Uid))] = result.Spirit1Base.Ve;
			}
		}
		(Pet, Pet, uint, uint)[] array2 = uxsHYYvlRL1.Keys.ToArray();
		(Pet, Pet, uint, uint)[] array3 = array2;
		foreach ((Pet, Pet, uint, uint) key2 in array3)
		{
			Effect effect = uxsHYYvlRL1[key2];
			if (effect.pRIu28oclft() == 1763)
			{
				if (effect.hmxu2Ja5wZC() == bFCHYw0eF9H && xaZHdRvCGsN(effect.Source) && xaZHdRvCGsN(effect.Target))
				{
					if (!effect.Unau2FFCMnt())
					{
						GuardFormulaObserver guardFormulaObserver = vcBHYd4PLr1;
						if (guardFormulaObserver != null && guardFormulaObserver.IsConfirmedPrimaryAttempt(effect.Source.z2hu2yR4qZD(), effect.Source.iCyu20Ba5gZ(), 1763u) && vcBHYd4PLr1.IsFirstActor(effect.Source.z2hu2yR4qZD()) == true)
						{
							Dictionary<(Pet, Pet, uint, uint), Effect> dictionary = uxsHYYvlRL1;
							Effect effect2 = effect.Ouou2o5aVW1();
							effect2.EETu27o1ajw(P_0: true);
							dictionary[key2] = effect2;
						}
					}
				}
				else
				{
					uxsHYYvlRL1.Remove(key2);
				}
			}
			else if (JxJHYmWVXxj.GetValueOrDefault(effect.Source) <= 0 || JxJHYmWVXxj.GetValueOrDefault(effect.Target) <= 0)
			{
				Dictionary<(Pet, Pet, uint, uint), Effect> dictionary2 = uxsHYYvlRL1;
				Effect effect3 = effect.Ouou2o5aVW1();
				effect3.EETu27o1ajw(P_0: false);
				dictionary2[key2] = effect3;
			}
		}
		if (nDXHY9eAT9Z)
		{
			WcbHYKP1CHs(result);
		}
		combatResInfo = result.CombatResInfo;
		if (combatResInfo != null && combatResInfo.Finished != 0)
		{
			hLcHYxpApHW.Clear();
		}
		combatResInfo = result.CombatResInfo;
		if (combatResInfo != null && combatResInfo.Finished != 0)
		{
			WmIHYkti2Jp.Clear();
		}
		combatResInfo = result.CombatResInfo;
		if (combatResInfo != null && combatResInfo.Finished != 0)
		{
			uxsHYYvlRL1.Clear();
			UfLHY4Snjvf.Clear();
			dxOHYeArGIk.Clear();
			bnjHYiunCDl.Clear();
			wllHYFKhadd.Clear();
			vNAHY751D1p.Clear();
			QkSHYNerT9E = false;
		}
		i5QHYy3SUvA();
		if (list == null)
		{
			return Array.Empty<ContinuationEffectNotice>();
		}
		return list;
	}

	private void sQ0HdkQA4ji(Pet P_0, int P_1)
	{
		or4HYVrdiWj[P_0] = Math.Clamp(or4HYVrdiWj.GetValueOrDefault(P_0) + P_1, -6, 6);
	}

	private void ycqHdpTCwqx(AttackResInfo P_0, Pet P_1, Pet P_2, bool P_3)
	{
		CallbackScope87_0 CS_0024_003C_003E8__locals8 = new CallbackScope87_0();
		CS_0024_003C_003E8__locals8.eZpukHreGXx = P_1;
		if (P_0.IsMiss || P_3 || !xaZHdRvCGsN(CS_0024_003C_003E8__locals8.eZpukHreGXx) || !xaZHdRvCGsN(P_2))
		{
			return;
		}
		if (P_2.z2hu2yR4qZD() == MZGHdCvg798(CS_0024_003C_003E8__locals8.eZpukHreGXx.z2hu2yR4qZD()))
		{
			bool flag = (P_0.MyImbuff & 0x8000) != 0;
			if (P_0.SkillType == 1 && flag)
			{
				if (P_0.AttackAffects.Any(delegate(AttackAffect f)
				{
					if (f.Id == CS_0024_003C_003E8__locals8.eZpukHreGXx.z2hu2yR4qZD() && f.Index == CS_0024_003C_003E8__locals8.eZpukHreGXx.iCyu20Ba5gZ())
					{
						HpVar hpVar = f.HpVar;
						if ((object)hpVar != null)
						{
							if (hpVar.HitTimes > 0)
							{
								return hpVar.HpV > 0;
							}
						}
						return false;
					}
					return false;
				}) && f1xHYt2qrvK.Add((CS_0024_003C_003E8__locals8.eZpukHreGXx, 3931u)))
				{
					YQEHY3lTgVb[CS_0024_003C_003E8__locals8.eZpukHreGXx] = bFCHYw0eF9H + 5;
				}
			}
			byte skillType = P_0.SkillType;
			bool flag2 = ((skillType == 1 || skillType == 5) ? true : false);
			if (flag2 && flag && YQEHY3lTgVb.TryGetValue(CS_0024_003C_003E8__locals8.eZpukHreGXx, out var value) && value >= bFCHYw0eF9H && or4HYVrdiWj.GetValueOrDefault(P_2) > 0)
			{
				UfLHY4Snjvf[(P_2, "fuying")] = Tx0HYq1TKxN;
			}
		}
		else
		{
		}
	}

	private bool K6HHdsZ1b9N(AttackResInfo P_0, Pet P_1, Pet P_2)
	{
		CallbackScope88_0 CS_0024_003C_003E8__locals3 = new CallbackScope88_0();
		CS_0024_003C_003E8__locals3.bP8ukE2m2h8 = P_2;
		if (P_0.AttackAffects.Any(delegate(AttackAffect f)
		{
			if (f.Id == CS_0024_003C_003E8__locals3.bP8ukE2m2h8.z2hu2yR4qZD() && f.Index == CS_0024_003C_003E8__locals3.bP8ukE2m2h8.iCyu20Ba5gZ() && !f.IsPp)
			{
				HpVar hpVar = f.HpVar;
				if (((object)hpVar == null || hpVar.HitTimes <= 0 || hpVar.HpV > 0) && f.ProVars.Pa >= 0 && f.ProVars.Pd >= 0 && f.ProVars.Ma >= 0 && f.ProVars.Md >= 0 && f.ProVars.Ve >= 0 && f.ProVars.Sp >= 0)
				{
					if (f.ProVars.Dp >= 0)
					{
						return f.ProVars.Crit < 0;
					}
				}
				return true;
			}
			return false;
		}))
		{
			return true;
		}
		if (P_0.IsMiss && P_1.z2hu2yR4qZD() == g85HYJxCOeQ.MyUin)
		{
			return g85HYJxCOeQ.GetActionRequestTracker().HasMatchingAck(bFCHYw0eF9H, P_1.iCyu20Ba5gZ(), 1659u);
		}
		return false;
	}

	private void WSaHdTePdD7(Pet P_0)
	{
		UfLHY4Snjvf.Remove((P_0, "firelight_target"));
		UfLHY4Snjvf.Remove((P_0, "guardian_target"));
		UfLHY4Snjvf.Remove((P_0, "milk_confusion"));
		UfLHY4Snjvf.Remove((P_0, "fuying"));
		dxOHYeArGIk.Remove(P_0);
	}

	private bool i9PHdAlgFOq(AttackResInfo P_0, SpiritState P_1)
	{
		CallbackScope90_0 CS_0024_003C_003E8__locals26 = new CallbackScope90_0();
		CS_0024_003C_003E8__locals26.IU6ukPvAkwH = P_0;
		CS_0024_003C_003E8__locals26.R7Fuk6Z9S7d = P_1;
		if (CS_0024_003C_003E8__locals26.IU6ukPvAkwH.SkillId == 1805)
		{
			byte skillType = CS_0024_003C_003E8__locals26.IU6ukPvAkwH.SkillType;
			if ((skillType == 1 || skillType == 5) ? true : false)
			{
				return CS_0024_003C_003E8__locals26.IU6ukPvAkwH.AttackAffects.Any(delegate(AttackAffect f)
				{
					return !f.IsPp && ((f.Id == CS_0024_003C_003E8__locals26.IU6ukPvAkwH.OffenseId && f.Index == CS_0024_003C_003E8__locals26.IU6ukPvAkwH.OffenseIndex) || (f.Id == CS_0024_003C_003E8__locals26.IU6ukPvAkwH.DefenseId && f.Index == CS_0024_003C_003E8__locals26.IU6ukPvAkwH.DefenseIndex));
				});
			}
			return false;
		}
		if (CS_0024_003C_003E8__locals26.IU6ukPvAkwH.SkillType != 1 || CS_0024_003C_003E8__locals26.IU6ukPvAkwH.AttackAffects.Count == 0)
		{
			return false;
		}
		if (!gRCHdQaoA5j(CS_0024_003C_003E8__locals26.IU6ukPvAkwH) && (CS_0024_003C_003E8__locals26.IU6ukPvAkwH.OffenseId != g85HYJxCOeQ.MyUin || !g85HYJxCOeQ.GetActionRequestTracker().HasMatchingAck(bFCHYw0eF9H, CS_0024_003C_003E8__locals26.IU6ukPvAkwH.OffenseIndex, CS_0024_003C_003E8__locals26.IU6ukPvAkwH.SkillId)))
		{
			CS_0024_003C_003E8__locals26.ksPukG3ECRn = Array.IndexOf(CS_0024_003C_003E8__locals26.R7Fuk6Z9S7d.SkillIds, (ushort)1807);
			if (CS_0024_003C_003E8__locals26.ksPukG3ECRn >= 0 && CS_0024_003C_003E8__locals26.R7Fuk6Z9S7d.PpKnown)
			{
				return CS_0024_003C_003E8__locals26.IU6ukPvAkwH.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals26.IU6ukPvAkwH.OffenseId && f.Index == CS_0024_003C_003E8__locals26.IU6ukPvAkwH.OffenseIndex && f.IsPp && CS_0024_003C_003E8__locals26.ksPukG3ECRn < f.PpVar.Length && f.PpVar[CS_0024_003C_003E8__locals26.ksPukG3ECRn] < CS_0024_003C_003E8__locals26.R7Fuk6Z9S7d.Pps[CS_0024_003C_003E8__locals26.ksPukG3ECRn]);
			}
			return false;
		}
		return true;
	}

	private static bool mlTHd1ttZco(AttackResInfo P_0, Pet P_1, Pet P_2)
	{
		CallbackScope91_0 CS_0024_003C_003E8__locals9 = new CallbackScope91_0();
		CS_0024_003C_003E8__locals9.rh3ukS1jnA0 = P_2;
		CS_0024_003C_003E8__locals9.N9QukxFd1e0 = P_1;
		CS_0024_003C_003E8__locals9.oiwukcPrDyf = P_0.AttackAffects.LastOrDefault(delegate(AttackAffect f)
		{
			return f.Id == CS_0024_003C_003E8__locals9.rh3ukS1jnA0.z2hu2yR4qZD() && f.Index == CS_0024_003C_003E8__locals9.rh3ukS1jnA0.iCyu20Ba5gZ() && !f.IsPp && f.RestrainType == 0 && f.HpVar.HpV < 0;
		});
		if (CS_0024_003C_003E8__locals9.oiwukcPrDyf != null)
		{
			return P_0.AttackAffects.Any(delegate(AttackAffect f)
			{
				return f.Id == CS_0024_003C_003E8__locals9.N9QukxFd1e0.z2hu2yR4qZD() && f.Index == CS_0024_003C_003E8__locals9.N9QukxFd1e0.iCyu20Ba5gZ() && !f.IsPp && f.HpVar.HpV == 100 && f.HpVar.HpLeft - 100 < CS_0024_003C_003E8__locals9.oiwukcPrDyf.HpVar.HpLeft;
			});
		}
		return false;
	}

	private void ai5Hdfcdrls(Pet P_0, int P_1)
	{
		JxJHYmWVXxj[P_0] = P_1;
		if (P_1 <= 0)
		{
			dBpHYG9Jtup(P_0);
			vNAHY751D1p.Remove(P_0);
			WSaHdTePdD7(P_0);
		}
	}

	private void eHlHdzUXPbU(BuffAffect P_0, bool P_1)
	{
		if (P_1 && P_0.ProVars.Ve != 0)
		{
			sQ0HdkQA4ji(new Pet(P_0.Id, P_0.Index), P_0.ProVars.Ve);
		}
		if (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpV != 0)
		{
			ai5Hdfcdrls(new Pet(P_0.Id, P_0.Index), P_0.HpVar.HpLeft);
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			eHlHdzUXPbU(other, P_1);
		}
	}

	private void UTmHYbm2wrC()
	{
		foreach (SpiritState item in SruHdXflDpG())
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("timed-target/", StringComparison.Ordinal)).ToArray();
			foreach (string key in array)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
	}

	private bool i5QHYy3SUvA()
	{
		CallbackScope95_0 CS_0024_003C_003E8__locals8 = new CallbackScope95_0();
		CS_0024_003C_003E8__locals8.LDluk8tbgcE = this;
		string text = CS_0024_003C_003E8__locals8.VmhukrYRmUT();
		UTmHYbm2wrC();
		CS_0024_003C_003E8__locals8.TSqukOQf26Y = Math.Max(bFCHYw0eF9H, NfSHYCBVJiv);
		WvwHYP8jdYb();
		XN7HYo9ua0o();
		tuUHdm2Gqka();
		Pet key;
		foreach (KeyValuePair<Pet, MarkOrigin> item in wllHYFKhadd)
		{
			item.Deconstruct(out key, out var value);
			Pet oaWBb0uNfg9LdesISqo4 = key;
			MarkOrigin origin = value;
			if (xaZHdRvCGsN(oaWBb0uNfg9LdesISqo4))
			{
				SpiritState spiritState = zQHHdht7V1E(oaWBb0uNfg9LdesISqo4);
				if (spiritState != null)
				{
					spiritState.TalentDisplayMarks["timed-target/war_illusion"] = new TalentDisplayMark("war_illusion", "虚幻（永久，换下失效）\n千脉玄虚首段赋予双方。连段可删除带标对手上回合技能3PP。\n武王持有虚幻时，万象降魔命中必暴击并波及场下，金刚绝命的斩杀门槛为对手至少两个技能空PP。", null, HoverOnly: false, "虚幻（永久）")
					{
						Origin = origin
					};
				}
			}
		}
		foreach (var (tuple2, ibD7Bfu2q8I2mVmiHFeQ3) in UfLHY4Snjvf)
		{
			if (xaZHdRvCGsN(tuple2.Item1))
			{
				SpiritState spiritState2 = zQHHdht7V1E(tuple2.Item1);
				if (spiritState2 != null)
				{
					string value2 = ((ibD7Bfu2q8I2mVmiHFeQ3.rCCu2mt6mIP() == "fuying") ? "显示当前在场受术位。" : ((!(ibD7Bfu2q8I2mVmiHFeQ3.rCCu2mt6mIP() == "milk_confusion")) ? "同组印记以最后一次施加为准，目标换下或阵亡时清除。" : "目标换下或阵亡时清除。"));
					spiritState2.TalentDisplayMarks["timed-target/" + ibD7Bfu2q8I2mVmiHFeQ3.rCCu2mt6mIP()] = new TalentDisplayMark(ibD7Bfu2q8I2mVmiHFeQ3.rCCu2mt6mIP(), $"{ibD7Bfu2q8I2mVmiHFeQ3.Name}\n{ibD7Bfu2q8I2mVmiHFeQ3.Effect}\n{value2}", null, HoverOnly: false, ibD7Bfu2q8I2mVmiHFeQ3.Name);
				}
			}
		}
		int value3;
		foreach (KeyValuePair<Pet, int> item2 in bnjHYiunCDl)
		{
			item2.Deconstruct(out key, out value3);
			Pet oaWBb0uNfg9LdesISqo5 = key;
			int value4 = value3;
			if (xaZHdRvCGsN(oaWBb0uNfg9LdesISqo5))
			{
				SpiritState spiritState3 = zQHHdht7V1E(oaWBb0uNfg9LdesISqo5);
				if (spiritState3 != null)
				{
					spiritState3.TalentDisplayMarks["timed-target/reincarnation_circle"] = new TalentDisplayMark("reincarnation_circle", $"轮回法阵{value4}层\n凝灵击、永夜临共用层数，目标换下清除。\n凝灵击叠到第4层时回复轮回阵1PP并波及场下全体。永夜临叠到第4层时强制消强，幽王全技能回复2PP，对方全技能扣2PP。两招均在结算后清空法阵。\n轮回空间内，堕魂咒每层增加15威力。", value4.ToString(), HoverOnly: false, $"法阵{value4}层")
					{
						Origin = MarkOrigin.Enemy
					};
				}
			}
		}
		foreach (KeyValuePair<Pet, int> item3 in dxOHYeArGIk)
		{
			item3.Deconstruct(out key, out value3);
			Pet oaWBb0uNfg9LdesISqo6 = key;
			int value5 = value3;
			if (xaZHdRvCGsN(oaWBb0uNfg9LdesISqo6))
			{
				SpiritState spiritState4 = zQHHdht7V1E(oaWBb0uNfg9LdesISqo6);
				if (spiritState4 != null)
				{
					spiritState4.TalentDisplayMarks["timed-target/fire_dance"] = new TalentDisplayMark("fire_dance", $"火舞 {value5}层\n艾瑟丽贝的舞火流风和剑胆琴心各可叠加1层。目标换下或阵亡时清除。", value5.ToString(), HoverOnly: false, $"火舞{value5}层");
				}
			}
		}
		(Pet, Pet, uint, uint)[] array = (from p in uxsHYYvlRL1
			where p.Value.HJsu24ctSyS() <= CS_0024_003C_003E8__locals8.TSqukOQf26Y
			select p.Key).ToArray();
		foreach ((Pet, Pet, uint, uint) key2 in array)
		{
			uxsHYYvlRL1.Remove(key2);
		}
		foreach (IGrouping<(Pet, Pet, uint), Effect> item4 in from e in uxsHYYvlRL1.Values
			group e by (e.Source, e.Target, e.pRIu28oclft()))
		{
			Effect a023LGu2GFfOMSfCYGlp = item4.Where((Effect e) => e.Unau2FFCMnt() && e.hmxu2Ja5wZC() <= CS_0024_003C_003E8__locals8.TSqukOQf26Y).MaxBy((Effect e) => e.HJsu24ctSyS()) ?? item4.Where((Effect e) => e.Unau2FFCMnt()).MinBy((Effect e) => e.hmxu2Ja5wZC()) ?? item4.MaxBy((Effect e) => e.HJsu24ctSyS());
			string text2 = ((item4.Any((Effect e) => !e.Unau2FFCMnt()) && a023LGu2GFfOMSfCYGlp.Unau2FFCMnt()) ? "\n另有再次施放候选，其延长/替代规则未确认；当前计数仅列仍有效的已确认窗口。" : "");
			string text3 = ((a023LGu2GFfOMSfCYGlp.Source.z2hu2yR4qZD() == g85HYJxCOeQ.MyUin) ? "我方" : "对方") + "#" + a023LGu2GFfOMSfCYGlp.Source.iCyu20Ba5gZ();
			string text4 = (a023LGu2GFfOMSfCYGlp.HJsu24ctSyS() - CS_0024_003C_003E8__locals8.TSqukOQf26Y).ToString();
			if (a023LGu2GFfOMSfCYGlp.pRIu28oclft() != 1763)
			{
				if (a023LGu2GFfOMSfCYGlp.pRIu28oclft() != 2383)
				{
					if (xaZHdRvCGsN(a023LGu2GFfOMSfCYGlp.Target))
					{
						SpiritState spiritState5 = zQHHdht7V1E(a023LGu2GFfOMSfCYGlp.Target);
						if (spiritState5 != null)
						{
							bool flag = CS_0024_003C_003E8__locals8.TSqukOQf26Y < a023LGu2GFfOMSfCYGlp.hmxu2Ja5wZC();
							string value6 = (flag ? "下回合开始，持续3回合" : ("剩余" + text4 + "回合（含本回合）"));
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
							defaultInterpolatedStringHandler.AppendLiteral("水流镜来源：");
							defaultInterpolatedStringHandler.AppendFormatted(text3);
							defaultInterpolatedStringHandler.AppendLiteral("\n");
							defaultInterpolatedStringHandler.AppendFormatted(value6);
							defaultInterpolatedStringHandler.AppendLiteral("；使用技能额外消耗对应技能1PP。");
							string text5 = defaultInterpolatedStringHandler.ToStringAndClear() + text2;
							if (!a023LGu2GFfOMSfCYGlp.Unau2FFCMnt())
							{
								text5 += "\n离场或再次施放后的规则未确认；来源期限仅作候选，实际额外耗PP以服务器为准。";
							}
							spiritState5.TalentDisplayMarks[$"{"timed-target/"}2017/{a023LGu2GFfOMSfCYGlp.Source.z2hu2yR4qZD()}/{a023LGu2GFfOMSfCYGlp.Source.iCyu20Ba5gZ()}/{a023LGu2GFfOMSfCYGlp.Target.iCyu20Ba5gZ()}"] = new TalentDisplayMark("status_extra_pp", text5, (!a023LGu2GFfOMSfCYGlp.Unau2FFCMnt()) ? "?" : (flag ? "3" : text4));
						}
					}
					else
					{
					}
					continue;
				}
				if (!xaZHdRvCGsN(a023LGu2GFfOMSfCYGlp.Source) || !xaZHdRvCGsN(a023LGu2GFfOMSfCYGlp.Target))
				{
					continue;
				}
				Pet[] array2 = new Pet[2] { a023LGu2GFfOMSfCYGlp.Source, a023LGu2GFfOMSfCYGlp.Target };
				foreach (Pet oaWBb0uNfg9LdesISqo7 in array2)
				{
					SpiritState spiritState6 = zQHHdht7V1E(oaWBb0uNfg9LdesISqo7);
					if (spiritState6 != null)
					{
						spiritState6.TalentDisplayMarks[$"{"timed-target/"}2383/{a023LGu2GFfOMSfCYGlp.Source.z2hu2yR4qZD()}/{a023LGu2GFfOMSfCYGlp.Source.iCyu20Ba5gZ()}/{a023LGu2GFfOMSfCYGlp.Target.z2hu2yR4qZD()}/{a023LGu2GFfOMSfCYGlp.Target.iCyu20Ba5gZ()}"] = new TalentDisplayMark("healing_invert", "时光交错：双方场上宠物治疗变为伤害\n来源：" + text3 + "\n" + (a023LGu2GFfOMSfCYGlp.Unau2FFCMnt() ? ("剩余" + text4 + "回合（含本回合）；任一方换下失效。") : "触发、离场或重施规则未确认；不表示已转换治疗。") + text2, a023LGu2GFfOMSfCYGlp.Unau2FFCMnt() ? text4 : "?", HoverOnly: false);
					}
				}
			}
			else
			{
				if (!a023LGu2GFfOMSfCYGlp.Unau2FFCMnt())
				{
					continue;
				}
				if (!xaZHdRvCGsN(a023LGu2GFfOMSfCYGlp.Source))
				{
					continue;
				}
				if (xaZHdRvCGsN(a023LGu2GFfOMSfCYGlp.Target))
				{
					SpiritState spiritState7 = zQHHdht7V1E(a023LGu2GFfOMSfCYGlp.Target);
					if (spiritState7 != null)
					{
						spiritState7.TalentDisplayMarks[$"{"timed-target/"}{1763u}/{a023LGu2GFfOMSfCYGlp.Source.z2hu2yR4qZD()}/{a023LGu2GFfOMSfCYGlp.Source.iCyu20Ba5gZ()}"] = new TalentDisplayMark("healing_invert", "娑罗蔓羽 · " + text3 + "\n本宠后手回复的精力会变成等量伤害，仅本回合有效。", "1", HoverOnly: false)
						{
							Origin = MarkOrigin.Enemy
						};
					}
				}
			}
		}
		return text != CS_0024_003C_003E8__locals8.VmhukrYRmUT();
	}

	public static TalentDisplayMark? ExtraPpDisplay(SpiritState pet)
	{
		TalentDisplayMark[] array = (from p in pet.TalentDisplayMarks
			where p.Key.StartsWith("timed-target/2017/", StringComparison.Ordinal)
			select p.Value).ToArray();
		if (!pet.ExtraPp && array.Length == 0)
		{
			return null;
		}
		string tip = (pet.ExtraPp ? "服务器当前状态：技能额外消耗1PP。" : "来源预告/推断；不改写服务器额外耗PP状态。") + ((array.Length == 0) ? "" : ("\n" + string.Join("\n", array.Select((TalentDisplayMark s) => s.Tip))));
		return new TalentDisplayMark("status_extra_pp", tip, (array.Length == 1) ? array[0].Count : null, HoverOnly: false);
	}

	private void fBuHYg8FSbF()
	{
		Kn7HYhudD2m.Clear();
		vXRHYXsi6H6.Clear();
		HhIHYRhcVa3.Clear();
		BgAHYQvA5qv = null;
		QkSHYNerT9E = (DVvHY2wuugG = false);
		nDXHY9eAT9Z = false;
	}

	private void icPHYHAKwmG()
	{
		List<SpiritState>.Enumerator enumerator = default(List<SpiritState>.Enumerator);
		uint num2 = 0u;
		int num3 = 0;
		uint[] array = null;
		array = new uint[2] { g85HYJxCOeQ.MyUin, g85HYJxCOeQ.RivalUin };
		for (num3 = 0; num3 < array.Length; num3++)
		{
			num2 = array[num3];
			List<SpiritState> list = ((num2 == g85HYJxCOeQ.MyUin) ? g85HYJxCOeQ.MySpirits : g85HYJxCOeQ.RivalSpirits);
			enumerator = list.GetEnumerator();
			_ = 13;
			try
			{
				while (enumerator.MoveNext())
				{
					SpiritState current = enumerator.Current;
					if (current.Id == 2559)
					{
						vXRHYXsi6H6[new Pet(num2, (byte)current.Index)] = (int[])current.Stages.Clone();
					}
				}
			}
			finally
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		nDXHY9eAT9Z = vXRHYXsi6H6.Count > 0;
	}

	private void VHTHY0kNOgP(AttackResInfo P_0, Pet P_1, Pet P_2)
	{
		bool flag = false;
		byte b = 0;
		bool flag3 = false;
		bool flag4 = false;
		uint value = 0u;
		bool flag5 = false;
		bool flag6 = false;
		Pet pet = default(Pet);
		Pet? pet2 = null;
		bool flag7 = false;
		CallbackScope111_0 CS_0024_003C_003E8__locals21 = new CallbackScope111_0();
		CS_0024_003C_003E8__locals21.r2Hu9vx3wLX = P_2;
		CS_0024_003C_003E8__locals21.t6au9BxQALJ = P_1;
		bool flag12 = xaZHdRvCGsN(CS_0024_003C_003E8__locals21.t6au9BxQALJ);
		bool flag14 = CS_0024_003C_003E8__locals21.r2Hu9vx3wLX.z2hu2yR4qZD() == MZGHdCvg798(CS_0024_003C_003E8__locals21.t6au9BxQALJ.z2hu2yR4qZD()) && xaZHdRvCGsN(CS_0024_003C_003E8__locals21.r2Hu9vx3wLX);
		bool flag16 = P_0.SkillType == 1 && flag12 && gRCHdQaoA5j(P_0) && !CombatModel.t4ggvr3bS3v(P_0) && HhIHYRhcVa3.Add(CS_0024_003C_003E8__locals21.t6au9BxQALJ);
		if (flag12 && flag14 && P_0.SkillId == 2040 && P_0.SkillType == 1 && !P_0.IsMiss)
		{
			SpiritState spiritState = zQHHdht7V1E(CS_0024_003C_003E8__locals21.t6au9BxQALJ);
			if (spiritState != null && spiritState.Id == 2560)
			{
				pet2 = BgAHYQvA5qv;
				pet = CS_0024_003C_003E8__locals21.r2Hu9vx3wLX;
				if (pet2.HasValue && pet2.GetValueOrDefault() == pet && QkSHYNerT9E && P_0.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals21.r2Hu9vx3wLX.z2hu2yR4qZD() && f.Index == CS_0024_003C_003E8__locals21.r2Hu9vx3wLX.iCyu20Ba5gZ() && !f.IsPp && f.HpVar.HitTimes > 0))
				{
					QkSHYNerT9E = false;
				}
			}
		}
		int num4;
		if (flag12)
		{
			SpiritState spiritState2 = zQHHdht7V1E(CS_0024_003C_003E8__locals21.t6au9BxQALJ);
			if (spiritState2 == null)
			{
				num4 = 0;
			}
			else
			{
				if (spiritState2.Id != 2559)
				{
					goto IL_01de;
				}
				num4 = ((P_0.SkillId == 2034) ? 1 : 0);
			}
			goto IL_01e3;
		}
		goto IL_01de;
		IL_027d:
		int num5;
		flag4 = (byte)num5 != 0;
		int num6 = ((Kn7HYhudD2m.TryGetValue(CS_0024_003C_003E8__locals21.t6au9BxQALJ, out value) && bFCHYw0eF9H > value && bFCHYw0eF9H - value < 5) ? 1 : 0);
		flag5 = (byte)num6 != 0;
		flag6 = P_0.SkillType == 1 && CS_0024_003C_003E8__locals21.t6au9BxQALJ.z2hu2yR4qZD() == g85HYJxCOeQ.MyUin && g85HYJxCOeQ.GetActionRequestTracker().HasMatchingAck(bFCHYw0eF9H, CS_0024_003C_003E8__locals21.t6au9BxQALJ.iCyu20Ba5gZ(), 2034u);
		int num7 = ((flag4 && P_0.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals21.t6au9BxQALJ.z2hu2yR4qZD() && f.Index == CS_0024_003C_003E8__locals21.t6au9BxQALJ.iCyu20Ba5gZ() && (f.HpVar.HitTimes > 0 || f.BuffVars.Count > 0 || f.ImmunityVars.Count > 0)) && P_0.SkillType == 1 && (P_0.MyImbuff & 0x8000) != 0) ? (flag6 ? 1 : ((flag16 && !flag5) ? 1 : 0)) : 0);
		flag7 = (byte)num7 != 0;
		if (flag7)
		{
			Kn7HYhudD2m[CS_0024_003C_003E8__locals21.t6au9BxQALJ] = bFCHYw0eF9H;
		}
		flag3 = false;
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			Pet pet3 = new Pet(attackAffect.Id, attackAffect.Index);
			if (tQ6HYEYRgUr(pet3, attackAffect.ProVars) && pet3 == CS_0024_003C_003E8__locals21.t6au9BxQALJ)
			{
				flag3 = true;
			}
		}
		int num8 = ((flag4 && flag5 && !flag7) ? 1 : 0);
		if ((num8 & (flag14 ? 1 : 0) & (flag3 ? 1 : 0)) != 0 && !DVvHY2wuugG)
		{
			pet = BgAHYQvA5qv.GetValueOrDefault();
			if (!BgAHYQvA5qv.HasValue)
			{
				pet = CS_0024_003C_003E8__locals21.r2Hu9vx3wLX;
				BgAHYQvA5qv = pet;
			}
			if (BgAHYQvA5qv == CS_0024_003C_003E8__locals21.r2Hu9vx3wLX)
			{
				QkSHYNerT9E = true;
			}
		}
		return;
		IL_01e3:
		flag = (byte)num4 != 0;
		if (flag)
		{
			b = P_0.SkillType;
			if (b == 1)
			{
				flag = true;
			}
			else
			{
				if (b != 5)
				{
					flag = false;
					num5 = 0;
					goto IL_027d;
				}
				flag = true;
			}
		}
		else if (!flag)
		{
			num5 = 0;
			goto IL_027d;
		}
		num5 = ((!P_0.IsMiss) ? 1 : 0);
		goto IL_027d;
		IL_01de:
		num4 = 0;
		goto IL_01e3;
	}

	private bool tQ6HYEYRgUr(Pet P_0, SpiritProps P_1)
	{
		if (vXRHYXsi6H6.TryGetValue(P_0, out int[] value))
		{
			if (!g85HYJxCOeQ.State.HolyLocked(P_0.z2hu2yR4qZD()))
			{
				InlineArray7<int> buffer = default(InlineArray7<int>);
				buffer[0] = P_1.Pa;
				buffer[1] = P_1.Pd;
				buffer[2] = P_1.Ma;
				buffer[3] = P_1.Md;
				buffer[4] = P_1.Ve;
				buffer[5] = P_1.Sp;
				buffer[6] = P_1.Dp;
				ReadOnlySpan<int> readOnlySpan = buffer;
				bool flag = false;
				for (int i = 0; i < readOnlySpan.Length; i++)
				{
					int num2 = value[i];
					value[i] = Math.Clamp(num2 + readOnlySpan[i], (i == 5) ? (-12) : (-6), 6);
					flag |= num2 < 0 && value[i] == 0;
				}
				return flag;
			}
		}
		return false;
	}

	private void uNAHYu2V5VT(BuffAffect P_0)
	{
		tQ6HYEYRgUr(new Pet(P_0.Id, P_0.Index), P_0.ProVars);
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			tQ6HYEYRgUr(new Pet(other.Id, other.Index), other.ProVars);
		}
	}

	private void WcbHYKP1CHs(FightResult P_0)
	{
		if (P_0.CombatResInfo != null && P_0.Spirit0Uid != P_0.Spirit1Uid && P_0.Blocks.Any(delegate(FightBlock b)
		{
			object value = b.Value;
			return (value is AttackResInfo || value is BuffAffect) ? true : false;
		}))
		{
			L0cHYMhGdck(P_0.Spirit0Uid, P_0.Spirit0Base);
			L0cHYMhGdck(P_0.Spirit1Uid, P_0.Spirit1Base);
		}
	}

	private void WvwHYP8jdYb()
	{
		if (!QkSHYNerT9E)
		{
			return;
		}
		Pet? bgAHYQvA5qv = BgAHYQvA5qv;
		if (!bgAHYQvA5qv.HasValue)
		{
			return;
		}
		Pet valueOrDefault = bgAHYQvA5qv.GetValueOrDefault();
		if (JxJHYmWVXxj.GetValueOrDefault(valueOrDefault) > 0)
		{
			SpiritState spiritState = zQHHdht7V1E(valueOrDefault);
			if (spiritState != null)
			{
				spiritState.TalentDisplayMarks["timed-target/earth_hatred"] = new TalentDisplayMark("earth_hatred", "仇恨\n全场仅一个，绑定首次中标的宠物。圣辉地焰对它触发仇恨斩杀并消耗标记。", null, HoverOnly: false, "仇恨")
				{
					Origin = MarkOrigin.Enemy
				};
			}
		}
	}

	private void dBpHYG9Jtup(Pet P_0)
	{
		CallbackScope119_0 CS_0024_003C_003E8__locals3 = new CallbackScope119_0();
		CS_0024_003C_003E8__locals3.hLCu9ZE9FUl = P_0;
		p8AHYpWmSxZ.Remove(CS_0024_003C_003E8__locals3.hLCu9ZE9FUl);
		if (WmIHYkti2Jp.Count != 0)
		{
			(Pet, Pet)[] array = WmIHYkti2Jp.Keys.Where<(Pet, Pet)>(((Pet Source, Pet Target) k) => k.Source == CS_0024_003C_003E8__locals3.hLCu9ZE9FUl).ToArray();
			foreach ((Pet, Pet) key in array)
			{
				WmIHYkti2Jp.Remove(key);
			}
		}
	}

	private void Sf9HY65d8DG(AttackResInfo P_0, Pet P_1, Pet P_2, bool P_3, bool P_4)
	{
		CallbackScope120_0 CS_0024_003C_003E8__locals6 = new CallbackScope120_0();
		CS_0024_003C_003E8__locals6.rhPu9tJkD6A = P_2;
		byte skillType = P_0.SkillType;
		bool flag = ((skillType == 1 || skillType == 5) ? true : false);
		if (!flag || P_0.IsMiss || !P_3 || P_4)
		{
			return;
		}
		SpiritState? spiritState = zQHHdht7V1E(P_1);
		if (spiritState == null || spiritState.Id != 3410 || !xaZHdRvCGsN(P_1) || !xaZHdRvCGsN(CS_0024_003C_003E8__locals6.rhPu9tJkD6A) || CS_0024_003C_003E8__locals6.rhPu9tJkD6A.z2hu2yR4qZD() != MZGHdCvg798(P_1.z2hu2yR4qZD()) || !f1xHYt2qrvK.Add((P_1, P_0.SkillId)))
		{
			return;
		}
		if (P_0.SkillId == 3921)
		{
			(Pet, Pet) key = (P_1, CS_0024_003C_003E8__locals6.rhPu9tJkD6A);
			WmIHYkti2Jp[key] = Math.Min(5, WmIHYkti2Jp.GetValueOrDefault(key) + 1);
			return;
		}
		(Pet, Pet)[] array = WmIHYkti2Jp.Keys.Where<(Pet, Pet)>(((Pet Source, Pet Target) k) => k.Target.z2hu2yR4qZD() == CS_0024_003C_003E8__locals6.rhPu9tJkD6A.z2hu2yR4qZD() && k.Target != CS_0024_003C_003E8__locals6.rhPu9tJkD6A).ToArray();
		foreach ((Pet, Pet) key2 in array)
		{
			WmIHYkti2Jp.Remove(key2);
		}
	}

	private void XN7HYo9ua0o()
	{
		foreach (KeyValuePair<(Pet, Pet), int> item in WmIHYkti2Jp)
		{
			item.Deconstruct(out var key, out var value);
			(Pet, Pet) tuple = key;
			int num2 = value;
			SpiritState spiritState = zQHHdht7V1E(tuple.Item2);
			if (spiritState != null && JxJHYmWVXxj.GetValueOrDefault(tuple.Item2) > 0)
			{
				string text = ((!p8AHYpWmSxZ.Contains(tuple.Item1) || num2 == 5) ? num2.ToString() : null);
				string text2 = ((text == null) ? "乱码" : ("乱码" + text + "段"));
				spiritState.TalentDisplayMarks["timed-target/garbled_code"] = new TalentDisplayMark("garbled_code", text2 + "\n艾拉换下或阵亡后清除。像素过山车命中时清除场下对手的乱码。", text, HoverOnly: false, text2)
				{
					Origin = MarkOrigin.Enemy
				};
			}
		}
	}

	static TimedTargetMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Tx0HYq1TKxN = new TargetMark("fuying", "浮映", "浮光映月命中已标记的对手时强制重置其正面强化，追加40点固伤并回复施放者。已觉醒溺海秘法携带者主动使用威力技能时读取对手的浮映。");
		MUvHYvKigcv = new Dictionary<uint, TargetMark>
		{
			[946u] = new TargetMark("firelight_target", "火光治愈", "高能火光造成威力伤害时，施放者回复25%最大精力。"),
			[947u] = new TargetMark("firelight_target", "火光易伤", "高能火光命中时追加30点固伤。"),
			[1049u] = new TargetMark("guardian_target", "雷霆爆捶", "守护光环命中时提高暴击率。"),
			[1050u] = new TargetMark("guardian_target", "灵蛇一击", "守护光环命中时追加40点固伤。"),
			[1051u] = new TargetMark("guardian_target", "不败十字剑", "守护光环命中时，施放者回复25%最大精力。"),
			[3902u] = new TargetMark("milk_confusion", "柴影奶光·混乱印记", "携带者主动用招后会向对手施加混乱。"),
			[3323u] = Tx0HYq1TKxN
		};
	}

	[CompilerGenerated]
	private void L0cHYMhGdck(uint P_0, SpiritProps8 P_1)
	{
		Pet oaWBb0uNfg9LdesISqo4 = new Pet(P_0, tOyHYUyIKbL.GetValueOrDefault(P_0));
		SpiritState? spiritState = zQHHdht7V1E(oaWBb0uNfg9LdesISqo4);
		if (spiritState != null && spiritState.Id == 2559)
		{
			vXRHYXsi6H6[oaWBb0uNfg9LdesISqo4] = new int[7] { P_1.Pa, P_1.Pd, P_1.Ma, P_1.Md, P_1.Ve, P_1.Sp, P_1.Dp };
		}
	}
}
