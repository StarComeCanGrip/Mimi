using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;

namespace MxClient.Core.Combat.Recovered;

internal sealed class ImplicitContinuationTracker
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint nYJum0PFpxs = P_0;

		[CompilerGenerated]
		private byte wCkumEQv8N7 = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint E7RuUfi7sG6()
		{
			return nYJum0PFpxs;
		}

		[SpecialName]
		[CompilerGenerated]
		public void pW6uUz83BJn(uint P_0)
		{
			nYJum0PFpxs = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte PR4umyUGuao()
		{
			return wCkumEQv8N7;
		}

		[SpecialName]
		[CompilerGenerated]
		public void SHuumgfHWGQ(byte P_0)
		{
			wCkumEQv8N7 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (ndauUAUJegB(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool ndauUAUJegB(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(E7RuUfi7sG6().ToString());
			P_0.Append(", Index = ");
			P_0.Append(PR4umyUGuao().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(nYJum0PFpxs) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(wCkumEQv8N7);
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
			if (EqualityComparer<uint>.Default.Equals(nYJum0PFpxs, P_0.nYJum0PFpxs))
			{
				return EqualityComparer<byte>.Default.Equals(wCkumEQv8N7, P_0.wCkumEQv8N7);
			}
			return false;
		}

		[CompilerGenerated]
		public void EPquU1fSKkM(out uint P_0, out byte P_1)
		{
			P_0 = E7RuUfi7sG6();
			P_1 = PR4umyUGuao();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class SeedDrain : IEquatable<SeedDrain>
	{

		[CompilerGenerated]
		private Type PR9umoT4Xon
		{
			[CompilerGenerated]
			get
			{
				return typeof(SeedDrain);
			}
		}

		public Pet Source { get; init; }

		[CompilerGenerated]
		private uint BY9umYse9Xk;

		[CompilerGenerated]
		private uint Ynhum4Dd75d;

		[CompilerGenerated]
		private int? ptTumefoVWW;

		public SeedDrain(Pet P_0, uint P_1, uint P_2, int? P_3)
		{
			this.Source = P_0;
			BY9umYse9Xk = P_1;
			Ynhum4Dd75d = P_2;
			ptTumefoVWW = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint IBnumxLXWM3()
		{
			return BY9umYse9Xk;
		}

		[SpecialName]
		[CompilerGenerated]
		public void mYBumcTxPnf(uint P_0)
		{
			BY9umYse9Xk = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint ISwum5DlHRu()
		{
			return Ynhum4Dd75d;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o5humLhVxqC(uint P_0)
		{
			Ynhum4Dd75d = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int? YZ8umOBrODF()
		{
			return ptTumefoVWW;
		}

		[SpecialName]
		[CompilerGenerated]
		public void PUhumDHjWpJ(int? P_0)
		{
			ptTumefoVWW = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SeedDrain");
			stringBuilder.Append(" { ");
			if (k6numKV74aS(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool k6numKV74aS(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Start = ");
			P_0.Append(IBnumxLXWM3().ToString());
			P_0.Append(", Last = ");
			P_0.Append(ISwum5DlHRu().ToString());
			P_0.Append(", Count = ");
			P_0.Append(YZ8umOBrODF().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(SeedDrain? P_0, SeedDrain? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(SeedDrain? P_0, SeedDrain? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(PR9umoT4Xon) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Source)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(BY9umYse9Xk)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Ynhum4Dd75d)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(ptTumefoVWW);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as SeedDrain);
		}

		[CompilerGenerated]
		public bool Equals(SeedDrain? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && PR9umoT4Xon == P_0.PR9umoT4Xon && EqualityComparer<Pet>.Default.Equals(this.Source, P_0.Source) && EqualityComparer<uint>.Default.Equals(BY9umYse9Xk, P_0.BY9umYse9Xk) && EqualityComparer<uint>.Default.Equals(Ynhum4Dd75d, P_0.Ynhum4Dd75d))
				{
					return EqualityComparer<int?>.Default.Equals(ptTumefoVWW, P_0.ptTumefoVWW);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public SeedDrain J3uumP0jeZi()
		{
			return new SeedDrain(this);
		}

		[CompilerGenerated]
		private SeedDrain(SeedDrain P_0)
		{
			this.Source = P_0.Source;
			BY9umYse9Xk = P_0.BY9umYse9Xk;
			Ynhum4Dd75d = P_0.Ynhum4Dd75d;
			ptTumefoVWW = P_0.ptTumefoVWW;
		}

		[CompilerGenerated]
		public void Hv6umGT10kM(out Pet P_0, out uint P_1, out uint P_2, out int? P_3)
		{
			P_0 = Source;
			P_1 = IBnumxLXWM3();
			P_2 = ISwum5DlHRu();
			P_3 = YZ8umOBrODF();
		}

		static SeedDrain()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Cycle : IEquatable<Cycle>
	{
		[CompilerGenerated]
		private uint qjQutSp7CaG;

		[CompilerGenerated]
		private Type U6lum3Q7Gaw
		{
			[CompilerGenerated]
			get
			{
				return typeof(Cycle);
			}
		}

		public Pet Target { get; set; }

		public ImplicitContinuationCatalog.Window[] Windows { get; set; }

		[CompilerGenerated]
		private byte xYautravLCT;

		[CompilerGenerated]
		private int O79ut5ELatC;

		[CompilerGenerated]
		private uint I8rutLd0Ghi;

		[CompilerGenerated]
		private int pa6ut8P7hCh;

		[CompilerGenerated]
		private uint GolutOsvatg;

		[CompilerGenerated]
		private uint SqKutDuYq6a;

		[CompilerGenerated]
		private bool ahVutJQZQEA;

		[CompilerGenerated]
		private uint Vf5utdilgZh;

		[CompilerGenerated]
		private uint MZxutYRaq4u;

		[CompilerGenerated]
		private int upQut4J6poE;

		[CompilerGenerated]
		private uint l9ButeuMY1H;

		public Cycle(uint P_0, Pet P_1, ImplicitContinuationCatalog.Window[] P_2, byte P_3 = 0, int P_4 = 0, uint P_5 = 0u, int P_6 = 0, uint P_7 = 0u, uint P_8 = 0u, bool P_9 = false, uint P_10 = 0u, uint P_11 = 0u, int P_12 = 0, uint P_13 = 0u)
		{
			qjQutSp7CaG = P_0;
			this.Target = P_1;
			this.Windows = P_2;
			xYautravLCT = P_3;
			O79ut5ELatC = P_4;
			I8rutLd0Ghi = P_5;
			pa6ut8P7hCh = P_6;
			GolutOsvatg = P_7;
			SqKutDuYq6a = P_8;
			ahVutJQZQEA = P_9;
			Vf5utdilgZh = P_10;
			MZxutYRaq4u = P_11;
			upQut4J6poE = P_12;
			l9ButeuMY1H = P_13;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint nsIumVvLU2F()
		{
			return qjQutSp7CaG;
		}

		[SpecialName]
		[CompilerGenerated]
		public void YBDumlvKetR(uint P_0)
		{
			qjQutSp7CaG = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte FySumjyMXFt()
		{
			return xYautravLCT;
		}

		[SpecialName]
		[CompilerGenerated]
		public void N14umZh1gDQ(byte P_0)
		{
			xYautravLCT = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int dJ2ummLotxr()
		{
			return O79ut5ELatC;
		}

		[SpecialName]
		[CompilerGenerated]
		public void eI9umtCeDGv(int P_0)
		{
			O79ut5ELatC = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint LyaumCmUiXL()
		{
			return I8rutLd0Ghi;
		}

		[SpecialName]
		[CompilerGenerated]
		public void WB9umhkv2JE(uint P_0)
		{
			I8rutLd0Ghi = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int hG4umRBA8tb()
		{
			return pa6ut8P7hCh;
		}

		[SpecialName]
		[CompilerGenerated]
		public void AibumQ9RLU8(int P_0)
		{
			pa6ut8P7hCh = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint E4eum2EVMlD()
		{
			return GolutOsvatg;
		}

		[SpecialName]
		[CompilerGenerated]
		public void pkrum97c3yk(uint P_0)
		{
			GolutOsvatg = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint OrZumpi5Pkl()
		{
			return SqKutDuYq6a;
		}

		[SpecialName]
		[CompilerGenerated]
		public void JBmums9BqdG(uint P_0)
		{
			SqKutDuYq6a = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool RjyumAITCYQ()
		{
			return ahVutJQZQEA;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Gaxum1grtf8(bool P_0)
		{
			ahVutJQZQEA = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint tXxumz4CiuY()
		{
			return Vf5utdilgZh;
		}

		[SpecialName]
		[CompilerGenerated]
		public void QqbutbiDEk1(uint P_0)
		{
			Vf5utdilgZh = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint FJRutgFwiZs()
		{
			return MZxutYRaq4u;
		}

		[SpecialName]
		[CompilerGenerated]
		public void xcMutH51nnE(uint P_0)
		{
			MZxutYRaq4u = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int tmZutEtdYQa()
		{
			return upQut4J6poE;
		}

		[SpecialName]
		[CompilerGenerated]
		public void zrMutu73RO8(int P_0)
		{
			upQut4J6poE = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint KvcutPKnX7T()
		{
			return l9ButeuMY1H;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tR4utG6hugL(uint P_0)
		{
			l9ButeuMY1H = P_0;
		}

		[SpecialName]
		internal uint BOrutoP1rO1()
		{
			return nsIumVvLU2F() - KvcutPKnX7T();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Cycle");
			stringBuilder.Append(" { ");
			if (bbsumFD4bBc(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool bbsumFD4bBc(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Start = ");
			P_0.Append(nsIumVvLU2F().ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", Windows = ");
			P_0.Append(Windows);
			P_0.Append(", TargetHealingRate = ");
			P_0.Append(FySumjyMXFt().ToString());
			P_0.Append(", Triggers = ");
			P_0.Append(dJ2ummLotxr().ToString());
			P_0.Append(", LastTrigger = ");
			P_0.Append(LyaumCmUiXL().ToString());
			P_0.Append(", FlamePercent = ");
			P_0.Append(hG4umRBA8tb().ToString());
			P_0.Append(", FlameRecast = ");
			P_0.Append(E4eum2EVMlD().ToString());
			P_0.Append(", TargetSkill = ");
			P_0.Append(OrZumpi5Pkl().ToString());
			P_0.Append(", WeaknessRetained = ");
			P_0.Append(RjyumAITCYQ().ToString());
			P_0.Append(", ThoughtLimitStart = ");
			P_0.Append(tXxumz4CiuY().ToString());
			P_0.Append(", ThoughtNumberedThrough = ");
			P_0.Append(FJRutgFwiZs().ToString());
			P_0.Append(", Phases = ");
			P_0.Append(tmZutEtdYQa().ToString());
			P_0.Append(", Paused = ");
			P_0.Append(KvcutPKnX7T().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Cycle? P_0, Cycle? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Cycle? P_0, Cycle? P_1)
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
			return (((((((((((((EqualityComparer<Type>.Default.GetHashCode(U6lum3Q7Gaw) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(qjQutSp7CaG)) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<ImplicitContinuationCatalog.Window[]>.Default.GetHashCode(this.Windows)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(xYautravLCT)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(O79ut5ELatC)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(I8rutLd0Ghi)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(pa6ut8P7hCh)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(GolutOsvatg)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(SqKutDuYq6a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ahVutJQZQEA)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Vf5utdilgZh)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(MZxutYRaq4u)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(upQut4J6poE)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(l9ButeuMY1H);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Cycle);
		}

		[CompilerGenerated]
		public bool Equals(Cycle? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && U6lum3Q7Gaw == P_0.U6lum3Q7Gaw && EqualityComparer<uint>.Default.Equals(qjQutSp7CaG, P_0.qjQutSp7CaG) && EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target) && EqualityComparer<ImplicitContinuationCatalog.Window[]>.Default.Equals(this.Windows, P_0.Windows) && EqualityComparer<byte>.Default.Equals(xYautravLCT, P_0.xYautravLCT) && EqualityComparer<int>.Default.Equals(O79ut5ELatC, P_0.O79ut5ELatC) && EqualityComparer<uint>.Default.Equals(I8rutLd0Ghi, P_0.I8rutLd0Ghi) && EqualityComparer<int>.Default.Equals(pa6ut8P7hCh, P_0.pa6ut8P7hCh) && EqualityComparer<uint>.Default.Equals(GolutOsvatg, P_0.GolutOsvatg) && EqualityComparer<uint>.Default.Equals(SqKutDuYq6a, P_0.SqKutDuYq6a) && EqualityComparer<bool>.Default.Equals(ahVutJQZQEA, P_0.ahVutJQZQEA) && EqualityComparer<uint>.Default.Equals(Vf5utdilgZh, P_0.Vf5utdilgZh) && EqualityComparer<uint>.Default.Equals(MZxutYRaq4u, P_0.MZxutYRaq4u) && EqualityComparer<int>.Default.Equals(upQut4J6poE, P_0.upQut4J6poE))
				{
					return EqualityComparer<uint>.Default.Equals(l9ButeuMY1H, P_0.l9ButeuMY1H);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Cycle V04um7Hdxhs()
		{
			return new Cycle(this);
		}

		[CompilerGenerated]
		private Cycle(Cycle P_0)
		{
			qjQutSp7CaG = P_0.qjQutSp7CaG;
			this.Target = P_0.Target;
			this.Windows = P_0.Windows;
			xYautravLCT = P_0.xYautravLCT;
			O79ut5ELatC = P_0.O79ut5ELatC;
			I8rutLd0Ghi = P_0.I8rutLd0Ghi;
			pa6ut8P7hCh = P_0.pa6ut8P7hCh;
			GolutOsvatg = P_0.GolutOsvatg;
			SqKutDuYq6a = P_0.SqKutDuYq6a;
			ahVutJQZQEA = P_0.ahVutJQZQEA;
			Vf5utdilgZh = P_0.Vf5utdilgZh;
			MZxutYRaq4u = P_0.MZxutYRaq4u;
			upQut4J6poE = P_0.upQut4J6poE;
			l9ButeuMY1H = P_0.l9ButeuMY1H;
		}

		[CompilerGenerated]
		public void fN0umnnSw6j(out uint P_0, out Pet P_1, out ImplicitContinuationCatalog.Window[] P_2, out byte P_3, out int P_4, out uint P_5, out int P_6, out uint P_7, out uint P_8, out bool P_9, out uint P_10, out uint P_11, out int P_12, out uint P_13)
		{
			P_0 = nsIumVvLU2F();
			P_1 = Target;
			P_2 = Windows;
			P_3 = FySumjyMXFt();
			P_4 = dJ2ummLotxr();
			P_5 = LyaumCmUiXL();
			P_6 = hG4umRBA8tb();
			P_7 = E4eum2EVMlD();
			P_8 = OrZumpi5Pkl();
			P_9 = RjyumAITCYQ();
			P_10 = tXxumz4CiuY();
			P_11 = FJRutgFwiZs();
			P_12 = tmZutEtdYQa();
			P_13 = KvcutPKnX7T();
		}

		static Cycle()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Readout : IEquatable<Readout>
	{
		[CompilerGenerated]
		private int JHcuttsghkj;

		[CompilerGenerated]
		private bool a7sutwHZIOy;

		[CompilerGenerated]
		private bool XQ7utC4KtcC;

		[CompilerGenerated]
		private readonly BroadcastContinuationKind vRVuthh8FXZ;

		[CompilerGenerated]
		private bool PytutXXdJ3j;

		public BroadcastContinuationKind Kind
		{
			[CompilerGenerated]
			get
			{
				return vRVuthh8FXZ;
			}
			[CompilerGenerated]
			init
			{
				vRVuthh8FXZ = value;
			}
		}

		public Readout(int P_0, bool P_1, bool P_2 = false, BroadcastContinuationKind P_3 = BroadcastContinuationKind.ImplicitSettlement, bool P_4 = false)
		{
			JHcuttsghkj = P_0;
			a7sutwHZIOy = P_1;
			XQ7utC4KtcC = P_2;
			vRVuthh8FXZ = P_3;
			PytutXXdJ3j = P_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public int cfLutn0xs8u()
		{
			return JHcuttsghkj;
		}

		[SpecialName]
		[CompilerGenerated]
		public void UP0utaqDw7K(int P_0)
		{
			JHcuttsghkj = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool FUNutVCsVRU()
		{
			return a7sutwHZIOy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void lFhutl8Be9C(bool P_0)
		{
			a7sutwHZIOy = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool eF4utWvI7Ac()
		{
			return XQ7utC4KtcC;
		}

		[SpecialName]
		[CompilerGenerated]
		public void NxxutqjokLO(bool P_0)
		{
			XQ7utC4KtcC = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool BJhutZ2vSCH()
		{
			return PytutXXdJ3j;
		}

		[SpecialName]
		[CompilerGenerated]
		public void vYnutUl4tQv(bool P_0)
		{
			PytutXXdJ3j = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Readout");
			stringBuilder.Append(" { ");
			if (htputF9wa4u(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool htputF9wa4u(StringBuilder P_0)
		{
			P_0.Append("Phase = ");
			P_0.Append(cfLutn0xs8u().ToString());
			P_0.Append(", Carry = ");
			P_0.Append(FUNutVCsVRU().ToString());
			P_0.Append(", Suppress = ");
			P_0.Append(eF4utWvI7Ac().ToString());
			P_0.Append(", Kind = ");
			P_0.Append(Kind.ToString());
			P_0.Append(", RecastAfterCarry = ");
			P_0.Append(BJhutZ2vSCH().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Readout P_0, Readout P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Readout P_0, Readout P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<int>.Default.GetHashCode(JHcuttsghkj) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a7sutwHZIOy)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(XQ7utC4KtcC)) * -1521134295 + EqualityComparer<BroadcastContinuationKind>.Default.GetHashCode(vRVuthh8FXZ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(PytutXXdJ3j);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Readout)
			{
				return Equals((Readout)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Readout P_0)
		{
			if (EqualityComparer<int>.Default.Equals(JHcuttsghkj, P_0.JHcuttsghkj) && EqualityComparer<bool>.Default.Equals(a7sutwHZIOy, P_0.a7sutwHZIOy) && EqualityComparer<bool>.Default.Equals(XQ7utC4KtcC, P_0.XQ7utC4KtcC) && EqualityComparer<BroadcastContinuationKind>.Default.Equals(vRVuthh8FXZ, P_0.vRVuthh8FXZ))
			{
				return EqualityComparer<bool>.Default.Equals(PytutXXdJ3j, P_0.PytutXXdJ3j);
			}
			return false;
		}

		[CompilerGenerated]
		public void OvCut7Sg0Mt(out int P_0, out bool P_1, out bool P_2, out BroadcastContinuationKind P_3, out bool P_4)
		{
			P_0 = cfLutn0xs8u();
			P_1 = FUNutVCsVRU();
			P_2 = eF4utWvI7Ac();
			P_3 = Kind;
			P_4 = BJhutZ2vSCH();
		}

		static Readout()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class SettlementObservationState
	{
		internal int W9nutQvFVRE;

		internal byte? FBWutNGfuRt;

		internal byte? dtout2hoZO3;

		internal bool oLout9h1G1Q;

		internal bool Y01utknEtMA;

		internal int[] VTZutpgEQNT;

		internal byte[] bpwutsBnTka;

		internal byte[] gtLutTfM2gr;

		internal (uint, byte[]) nCwutAB8rGJ;

		public SettlementObservationState()
		{
			VTZutpgEQNT = Array.Empty<int>();
			bpwutsBnTka = Array.Empty<byte>();
			gtLutTfM2gr = Array.Empty<byte>();
		}

		static SettlementObservationState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct DueInduction : IEquatable<DueInduction>
	{
		[CompilerGenerated]
		private readonly Pet ucfuwxZarr7;

		[CompilerGenerated]
		private uint NKyuwcwsmWx;

		[CompilerGenerated]
		private int bO8uwrkuugD;

		[CompilerGenerated]
		private bool yOHuw5nkyOV;

		[CompilerGenerated]
		private int? CqsuwLPtUhC;

		public Pet Target
		{
			[CompilerGenerated]
			get
			{
				return ucfuwxZarr7;
			}
			[CompilerGenerated]
			init
			{
				ucfuwxZarr7 = value;
			}
		}

		public DueInduction(Pet P_0, uint P_1, int P_2, bool P_3 = false, int? P_4 = null)
		{
			ucfuwxZarr7 = P_0;
			NKyuwcwsmWx = P_1;
			bO8uwrkuugD = P_2;
			yOHuw5nkyOV = P_3;
			CqsuwLPtUhC = P_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint Tl5uwgCAjmd()
		{
			return NKyuwcwsmWx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void LbvuwHSNO1C(uint P_0)
		{
			NKyuwcwsmWx = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int KGQuwEOCwa7()
		{
			return bO8uwrkuugD;
		}

		[SpecialName]
		[CompilerGenerated]
		public void rTNuwujHABv(int P_0)
		{
			bO8uwrkuugD = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool AmquwPpXaCc()
		{
			return yOHuw5nkyOV;
		}

		[SpecialName]
		[CompilerGenerated]
		public void sNQuwGMwAgB(bool P_0)
		{
			yOHuw5nkyOV = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int? NuLuwoNFk7Y()
		{
			return CqsuwLPtUhC;
		}

		[SpecialName]
		[CompilerGenerated]
		public void y7NuwMiKsPh(int? P_0)
		{
			CqsuwLPtUhC = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DueInduction");
			stringBuilder.Append(" { ");
			if (jloutfUYr3C(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool jloutfUYr3C(StringBuilder P_0)
		{
			P_0.Append("Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", TargetSkill = ");
			P_0.Append(Tl5uwgCAjmd().ToString());
			P_0.Append(", Phase = ");
			P_0.Append(KGQuwEOCwa7().ToString());
			P_0.Append(", HasReceipt = ");
			P_0.Append(AmquwPpXaCc().ToString());
			P_0.Append(", EndOrder = ");
			P_0.Append(NuLuwoNFk7Y().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(DueInduction P_0, DueInduction P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(DueInduction P_0, DueInduction P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Pet>.Default.GetHashCode(ucfuwxZarr7) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(NKyuwcwsmWx)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(bO8uwrkuugD)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yOHuw5nkyOV)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(CqsuwLPtUhC);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is DueInduction)
			{
				return Equals((DueInduction)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(DueInduction P_0)
		{
			if (EqualityComparer<Pet>.Default.Equals(ucfuwxZarr7, P_0.ucfuwxZarr7) && EqualityComparer<uint>.Default.Equals(NKyuwcwsmWx, P_0.NKyuwcwsmWx) && EqualityComparer<int>.Default.Equals(bO8uwrkuugD, P_0.bO8uwrkuugD) && EqualityComparer<bool>.Default.Equals(yOHuw5nkyOV, P_0.yOHuw5nkyOV))
			{
				return EqualityComparer<int?>.Default.Equals(CqsuwLPtUhC, P_0.CqsuwLPtUhC);
			}
			return false;
		}

		[CompilerGenerated]
		public void IZoutzf70wf(out Pet P_0, out uint P_1, out int P_2, out bool P_3, out int? P_4)
		{
			P_0 = Target;
			P_1 = Tl5uwgCAjmd();
			P_2 = KGQuwEOCwa7();
			P_3 = AmquwPpXaCc();
			P_4 = NuLuwoNFk7Y();
		}

		static DueInduction()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope101_0
	{
		public Pet RKLuhqxxWiY;

		public Pet sVbuhvaoXhE;

		static CallbackScope101_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope102_0
	{
		public Pet FmCuhmEjOue;

		public CombatCatalog QgeuhtgOP7i;

		public AttackResInfo Id0uhwCYdYl;

		static CallbackScope102_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope106_0
	{
		public SkillCastEvent agmuhh8qbAd;

		static CallbackScope106_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope107_0
	{
		public SkillCastEvent IdGuhRrfVdQ;

		static CallbackScope107_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope62_0
	{
		public Pet iiNuhNwMtn8;

		static CallbackScope62_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope65_0
	{
		public int Ekjuh9x86Bq;

		static CallbackScope65_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope68_0
	{
		public SkillCastEvent sVNuhps61OJ;

		public ImplicitContinuationTracker eQvuhs2n44H;

		static CallbackScope68_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope69_0
	{
		public Pet YKQuhAITfDc;

		static CallbackScope69_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope74_0
	{
		public AttackResInfo gZWuhzwmDaO;

		static CallbackScope74_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}


	[CompilerGenerated]
	private sealed class CallbackScope76_0
	{
		public AttackResInfo N7SuXLcuu6L;

		public List<SpiritState> jNKuX8x3UF2;

		public List<ushort> OcauXOF9Mwu;

		public ImplicitContinuationTracker mmsuXD245in;

		internal bool HSsuX5YpPCR(int slot)
		{
			SpiritState spiritState = BattleState.Find(jNKuX8x3UF2, slot);
			if (spiritState != null && spiritState.Id != 0)
			{
				if (OcauXOF9Mwu == null || OcauXOF9Mwu.Count < slot)
				{
					SettlementObservationState valueOrDefault = mmsuXD245in.dCIHdKHiPKW.GetValueOrDefault(new Pet(N7SuXLcuu6L.OffenseId, (byte)slot));
					if (valueOrDefault == null)
					{
						return false;
					}
					return valueOrDefault.W9nutQvFVRE == 0;
				}
				return OcauXOF9Mwu[slot - 1] == 0;
			}
			return false;
		}

		static CallbackScope76_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope77_0
	{
		public AttackResInfo IZ4uXdAS6Jm;

		static CallbackScope77_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope77_1
	{
		public int jIruXetfiGm;

		public CallbackScope77_0 YEguXiv06x4;

		static CallbackScope77_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope80_0
	{
		public Pet P5EuX7ou3cO;

		static CallbackScope80_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope81_0
	{
		public Pet tj2uXa8OQnk;

		static CallbackScope81_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope85_0
	{
		public Pet ldQuXI3cKaI;

		public AttackResInfo BeSuXW6bQMc;

		static CallbackScope85_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope86_0
	{
		public AttackResInfo n3auXZ01029;

		static CallbackScope86_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope92_0
	{
		public uint GlwuXmV7Zy3;

		static CallbackScope92_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_0
	{
		public CombatModel jgVuR0qj55e;

		public CombatCatalog x7auREHDk8J;

		public ImplicitContinuationTracker WrmuRuBAPkL;

		public Dictionary<Pet, (int, int, Pet, AttackResInfo)> IutuRKhlIa8;

		public int a6tuRP0sHdO;

		public Func<AttackResInfo, bool> WjCuRGqV7K4;

		public GuardFormulaObserver foxuR6YbkgY;

		public AttackResInfo[] N72uRo1XVca;

		public bool aMFuRMp8dGQ;

		public IReadOnlySet<uint> G4juRSGawAH;

		public FightSettlementContext kKLuRx6lour;

		internal bool gBnuXtjR6BB(uint uid)
		{
			if (uid != 0)
			{
				if (uid != jgVuR0qj55e.MyUin)
				{
					return uid == jgVuR0qj55e.RivalUin;
				}
				return true;
			}
			return false;
		}

		internal bool DKuuXw4p6fw(uint skill, Cycle cycle)
		{
			if (skill != 1252 || RecordPolicy.IsPlayer(jgVuR0qj55e.CombatType, jgVuR0qj55e.RivalUin))
			{
				return true;
			}
			bool flag = cycle.Target.E7RuUfi7sG6() == jgVuR0qj55e.RivalUin;
			bool flag2;
			bool flag3;
			if (flag)
			{
				flag2 = cycle.dJ2ummLotxr() > 0;
				if (flag2)
				{
					goto IL_0111;
				}
				uint? num = BattleState.Find(jgVuR0qj55e.RivalSpirits, cycle.Target.PR4umyUGuao())?.Id;
				uint? num2 = num;
				if (num2.HasValue)
				{
					uint valueOrDefault = num2.GetValueOrDefault();
					if (valueOrDefault == 10165 || valueOrDefault == 10176)
					{
						flag3 = true;
						goto IL_010c;
					}
				}
				flag3 = false;
				goto IL_010c;
			}
			goto IL_0106;
			IL_0106:
			return flag;
			IL_010c:
			flag2 = flag3;
			goto IL_0111;
			IL_0111:
			flag = flag2;
			goto IL_0106;
		}

		internal void IPvuXCXZAdP(Pet source, Cycle window, int afterOrder)
		{
			if (WrmuRuBAPkL.D5CHJuBwjRN(source) && WrmuRuBAPkL.jj1HdVNt0Do > window.nsIumVvLU2F() && WrmuRuBAPkL.jj1HdVNt0Do - window.nsIumVvLU2F() <= window.Windows[0].BjduZR6jWPa() && window.LyaumCmUiXL() != WrmuRuBAPkL.jj1HdVNt0Do)
			{
				WrmuRuBAPkL.lcWHd3NQSMB.Add(new ContinuationEffectNotice(WrmuRuBAPkL.jj1HdVNt0Do, afterOrder, source.E7RuUfi7sG6(), source.PR4umyUGuao(), 3666u, (int)(WrmuRuBAPkL.jj1HdVNt0Do - window.nsIumVvLU2F()), Permanent: false, IsGuard: false, IsExpiry: false, OnDeath: false, BroadcastContinuationKind.ConditionalSettlement));
				Dictionary<(Pet, uint), Cycle> mHoHJ9tR8jk = WrmuRuBAPkL.mHoHJ9tR8jk;
				(Pet, uint) key = (source, 3666u);
				Cycle cycle = window.V04um7Hdxhs();
				cycle.WB9umhkv2JE(WrmuRuBAPkL.jj1HdVNt0Do);
				mHoHJ9tR8jk[key] = cycle;
			}
		}

		internal int enuuXhmbncs((Pet, uint) key, Cycle cycle)
		{
			if (cycle.LyaumCmUiXL() == WrmuRuBAPkL.jj1HdVNt0Do)
			{
				return cycle.dJ2ummLotxr();
			}
			int num = cycle.dJ2ummLotxr() + 1;
			if (num != 5)
			{
				Dictionary<(Pet, uint), Cycle> mHoHJ9tR8jk = WrmuRuBAPkL.mHoHJ9tR8jk;
				Cycle cycle2 = cycle.V04um7Hdxhs();
				cycle2.eI9umtCeDGv(num);
				cycle2.WB9umhkv2JE(WrmuRuBAPkL.jj1HdVNt0Do);
				mHoHJ9tR8jk[key] = cycle2;
			}
			else
			{
				WrmuRuBAPkL.mHoHJ9tR8jk.Remove(key);
			}
			return num;
		}

		internal int yt4uXXvF698(Pet source, Cycle cycle)
		{
			if (cycle.LyaumCmUiXL() == WrmuRuBAPkL.jj1HdVNt0Do)
			{
				return cycle.dJ2ummLotxr();
			}
			int num = cycle.dJ2ummLotxr() + 1;
			if (num > 4)
			{
				return 0;
			}
			Dictionary<(Pet, uint), Cycle> mHoHJ9tR8jk = WrmuRuBAPkL.mHoHJ9tR8jk;
			(Pet, uint) key = (source, 2622u);
			Cycle cycle2 = cycle.V04um7Hdxhs();
			cycle2.eI9umtCeDGv(num);
			cycle2.WB9umhkv2JE(WrmuRuBAPkL.jj1HdVNt0Do);
			mHoHJ9tR8jk[key] = cycle2;
			return num;
		}

		internal void DFBuXRCUC6o(Pet source, Pet receiver, AttackResInfo cause)
		{
			CallbackScope96_3 CS_0024_003C_003E8__locals3 = new CallbackScope96_3();
			if (WrmuRuBAPkL.mHoHJ9tR8jk.TryGetValue((source, 2565u), out var value) && !(value.Target != receiver) && value.nsIumVvLU2F() < WrmuRuBAPkL.jj1HdVNt0Do)
			{
				CS_0024_003C_003E8__locals3.BDVuQ3YUtx1 = (int)(WrmuRuBAPkL.jj1HdVNt0Do - value.nsIumVvLU2F());
				if (value.Windows.Any((ImplicitContinuationCatalog.Window w) => w.MEUuZpasecd() && CS_0024_003C_003E8__locals3.BDVuQ3YUtx1 <= w.BjduZR6jWPa()))
				{
					(IutuRKhlIa8 ?? (IutuRKhlIa8 = new Dictionary<Pet, (int, int, Pet, AttackResInfo)>())).TryAdd(source, (a6tuRP0sHdO, CS_0024_003C_003E8__locals3.BDVuQ3YUtx1, value.Target, cause));
				}
			}
		}

		internal bool sZhuXQFeMge(AttackResInfo a)
		{
			CallbackScope96_4 CS_0024_003C_003E8__locals20 = new CallbackScope96_4();
			CS_0024_003C_003E8__locals20.l9tuQItrkI1 = a;
			CS_0024_003C_003E8__locals20.H34uQWx3R0A = new Pet(CS_0024_003C_003E8__locals20.l9tuQItrkI1.OffenseId, CS_0024_003C_003E8__locals20.l9tuQItrkI1.OffenseIndex);
			SpiritState spiritState = BattleState.Find((CS_0024_003C_003E8__locals20.H34uQWx3R0A.E7RuUfi7sG6() == jgVuR0qj55e.MyUin) ? jgVuR0qj55e.MySpirits : jgVuR0qj55e.RivalSpirits, CS_0024_003C_003E8__locals20.H34uQWx3R0A.PR4umyUGuao());
			CS_0024_003C_003E8__locals20.OiAuQqNFlTa = ((spiritState == null) ? (-1) : Array.FindIndex(spiritState.SkillIds, (ushort id) => id == CS_0024_003C_003E8__locals20.l9tuQItrkI1.SkillId));
			if (CS_0024_003C_003E8__locals20.OiAuQqNFlTa >= 0 && WrmuRuBAPkL.dCIHdKHiPKW.TryGetValue(CS_0024_003C_003E8__locals20.H34uQWx3R0A, out CS_0024_003C_003E8__locals20.P6PuQvMQ2nL) && CS_0024_003C_003E8__locals20.OiAuQqNFlTa < CS_0024_003C_003E8__locals20.P6PuQvMQ2nL.bpwutsBnTka.Length)
			{
				return CS_0024_003C_003E8__locals20.l9tuQItrkI1.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals20.H34uQWx3R0A.E7RuUfi7sG6() && f.Index == CS_0024_003C_003E8__locals20.H34uQWx3R0A.PR4umyUGuao() && f.IsPp && CS_0024_003C_003E8__locals20.OiAuQqNFlTa < f.PpVar.Length && f.PpVar[CS_0024_003C_003E8__locals20.OiAuQqNFlTa] < CS_0024_003C_003E8__locals20.P6PuQvMQ2nL.bpwutsBnTka[CS_0024_003C_003E8__locals20.OiAuQqNFlTa]);
			}
			return false;
		}

		internal bool nbQuXNEc6PI(AttackResInfo a)
		{
			CallbackScope96_5 CS_0024_003C_003E8__locals20 = new CallbackScope96_5();
			CS_0024_003C_003E8__locals20.lMXuQUbnXGR = this;
			CS_0024_003C_003E8__locals20.DXXuQZ4454N = a;
			Pet pet = new Pet(CS_0024_003C_003E8__locals20.DXXuQZ4454N.OffenseId, CS_0024_003C_003E8__locals20.DXXuQZ4454N.OffenseIndex);
			if (WrmuRuBAPkL.mHoHJ9tR8jk.TryGetValue((pet, CS_0024_003C_003E8__locals20.DXXuQZ4454N.SkillId), out CS_0024_003C_003E8__locals20.oYFuQjUxKVU) && CS_0024_003C_003E8__locals20.oYFuQjUxKVU.nsIumVvLU2F() < WrmuRuBAPkL.jj1HdVNt0Do && WrmuRuBAPkL.D5CHJuBwjRN(pet) && !ImplicitContinuationCatalog.bS9HDRgDG7c(CS_0024_003C_003E8__locals20.DXXuQZ4454N) && !ImplicitContinuationCatalog.O6gHDthHPC4(CS_0024_003C_003E8__locals20.DXXuQZ4454N) && !sZhuXQFeMge(CS_0024_003C_003E8__locals20.DXXuQZ4454N) && (pet.E7RuUfi7sG6() != jgVuR0qj55e.MyUin || !jgVuR0qj55e.GetActionRequestTracker().HasMatchingAck(WrmuRuBAPkL.jj1HdVNt0Do, pet.PR4umyUGuao(), CS_0024_003C_003E8__locals20.DXXuQZ4454N.SkillId)))
			{
				return CS_0024_003C_003E8__locals20.oYFuQjUxKVU.Windows.Any(delegate(ImplicitContinuationCatalog.Window w)
				{
					if (CS_0024_003C_003E8__locals20.lMXuQUbnXGR.WrmuRuBAPkL.jj1HdVNt0Do - CS_0024_003C_003E8__locals20.oYFuQjUxKVU.nsIumVvLU2F() > w.BjduZR6jWPa())
					{
						return false;
					}
					return k9YHJivacNr(w, CS_0024_003C_003E8__locals20.DXXuQZ4454N) || (w.jm1uZAAbV8u() && CS_0024_003C_003E8__locals20.oYFuQjUxKVU.FySumjyMXFt() > 0 && CS_0024_003C_003E8__locals20.DXXuQZ4454N.OtherDetreat == CS_0024_003C_003E8__locals20.oYFuQjUxKVU.FySumjyMXFt()) || ImplicitContinuationCatalog.sudHDCQYNIJ(CS_0024_003C_003E8__locals20.DXXuQZ4454N) || qraHJaQ9jyT(CS_0024_003C_003E8__locals20.DXXuQZ4454N);
				});
			}
			return false;
		}

		internal bool i3PuX2xOBGQ((int Order, ushort Immunity, byte Negative) evidence)
		{
			if (evidence.Order < a6tuRP0sHdO)
			{
				return (evidence.Immunity & 0x8000) != 0;
			}
			return false;
		}

		internal int c0cuX9ihh2U(Pet inducedTarget)
		{
			for (int i = 0; i < N72uRo1XVca.Length; i++)
			{
				int num = ((N72uRo1XVca[i].OffenseId == inducedTarget.E7RuUfi7sG6()) ? ((N72uRo1XVca[i].OffenseIndex == inducedTarget.PR4umyUGuao()) ? 1 : 0) : 0);
				bool flag = (byte)num != 0;
				if (flag)
				{
					byte skillType = N72uRo1XVca[i].SkillType;
					bool flag2 = ((skillType == 1 || skillType == 5) ? true : false);
					flag = flag2;
				}
				if (flag)
				{
					return i + 1;
				}
			}
			return N72uRo1XVca.Length;
		}

		internal int T8huXkMwcj3(Pet self, uint skill)
		{
			CallbackScope96_10 CS_0024_003C_003E8__locals8 = new CallbackScope96_10();
			CS_0024_003C_003E8__locals8.R8WuR8tM2di = self;
			CS_0024_003C_003E8__locals8.lqduROGxPS6 = skill;
			if (WrmuRuBAPkL.B55HdDCcydT.GetValueOrDefault(CS_0024_003C_003E8__locals8.R8WuR8tM2di.E7RuUfi7sG6()).Item1 == CS_0024_003C_003E8__locals8.R8WuR8tM2di)
			{
				goto IL_00ff;
			}
			if (!aMFuRMp8dGQ)
			{
				SettlementObservationState valueOrDefault = WrmuRuBAPkL.dCIHdKHiPKW.GetValueOrDefault(CS_0024_003C_003E8__locals8.R8WuR8tM2di);
				if (valueOrDefault == null)
				{
					return 0;
				}
				if (!valueOrDefault.Y01utknEtMA)
				{
					goto IL_00ff;
				}
			}
			return Array.FindIndex(N72uRo1XVca, (AttackResInfo a) => a.OffenseId == CS_0024_003C_003E8__locals8.R8WuR8tM2di.E7RuUfi7sG6() && a.OffenseIndex == CS_0024_003C_003E8__locals8.R8WuR8tM2di.PR4umyUGuao() && a.SkillType == 5 && a.SkillId == CS_0024_003C_003E8__locals8.lqduROGxPS6 && !CombatModel.t4ggvr3bS3v(a)) + 1;
			IL_00ff:
			return 0;
		}

		internal int s4ouXphmTyi(Pet self, uint skill)
		{
			int num = T8huXkMwcj3(self, skill);
			if (num > 0)
			{
				return num;
			}
			for (int i = 0; i < N72uRo1XVca.Length; i++)
			{
				if (N72uRo1XVca[i].OffenseId == self.E7RuUfi7sG6() && N72uRo1XVca[i].OffenseIndex == self.PR4umyUGuao() && N72uRo1XVca[i].SkillType == 1)
				{
					return i + 1;
				}
			}
			return N72uRo1XVca.Length;
		}

		internal bool vIguXsUeZbP(Pet source, uint skill, uint start, int phase)
		{
			List<SpiritState> list = ((source.E7RuUfi7sG6() != jgVuR0qj55e.MyUin) ? jgVuR0qj55e.RivalSpirits : jgVuR0qj55e.MySpirits);
			GuardState guardState = BattleState.Find(list, source.PR4umyUGuao())?.GuardEffects.GetValueOrDefault(skill);
			if (guardState != null && !guardState.Permanent && !guardState.CountdownUnknown && guardState.StartedAtRound != 0)
			{
				GuardState guardState2 = guardState;
				if (guardState2.StartedAtRound == start && guardState2.ElapsedTurns == phase && guardState2.Turns > 0)
				{
					return guardState2.LastSettledRound + 1 == WrmuRuBAPkL.jj1HdVNt0Do;
				}
			}
			return false;
		}

		internal bool iZMuXTvyrAr(uint left, uint right)
		{
			return ImplicitContinuationCatalog.aa1HDsuIWdC(x7auREHDk8J?.Skill(LsHuXAEFwid(left))?.DamageType, x7auREHDk8J?.Skill(LsHuXAEFwid(right))?.DamageType);
		}

		internal uint LsHuXAEFwid(uint uid)
		{
			CallbackScope96_12 CS_0024_003C_003E8__locals6 = new CallbackScope96_12();
			CS_0024_003C_003E8__locals6.Tc2uRe9JkRH = this;
			CS_0024_003C_003E8__locals6.PjIuR4oJXRY = uid;
			uint[] array = (from x in N72uRo1XVca
				where x.OffenseId == CS_0024_003C_003E8__locals6.PjIuR4oJXRY && x.SkillType == 1 && x.AttackAffects.Count > 0 && !CombatModel.t4ggvr3bS3v(x) && !CS_0024_003C_003E8__locals6.Tc2uRe9JkRH.WrmuRuBAPkL.mHoHJ9tR8jk.ContainsKey((new Pet(CS_0024_003C_003E8__locals6.PjIuR4oJXRY, x.OffenseIndex), x.SkillId))
				select x.SkillId).Distinct().ToArray();
			if (array.Length != 1)
			{
				return WrmuRuBAPkL.B55HdDCcydT.GetValueOrDefault(CS_0024_003C_003E8__locals6.PjIuR4oJXRY).Item2;
			}
			return array[0];
		}

		internal bool tMEuX1naNQI(Pet source, uint skill)
		{
			CallbackScope96_13 CS_0024_003C_003E8__locals4 = new CallbackScope96_13();
			CS_0024_003C_003E8__locals4.B2wuRFb3oN6 = source;
			CS_0024_003C_003E8__locals4.DYmuR7Txnti = skill;
			return WrmuRuBAPkL.uulHdYHZ3Y2.Any((KeyValuePair<(int, Pet, uint), Readout> p) => p.Key.Item2 == CS_0024_003C_003E8__locals4.B2wuRFb3oN6 && p.Key.Item3 == CS_0024_003C_003E8__locals4.DYmuR7Txnti && p.Value.cfLutn0xs8u() > 0 && !p.Value.eF4utWvI7Ac());
		}

		internal bool Q82uXfYNbFB(Pet source, uint skill)
		{
			IReadOnlySet<uint> readOnlySet = G4juRSGawAH;
			if (readOnlySet != null && readOnlySet.Contains(source.E7RuUfi7sG6()))
			{
				FightSettlementContext wCHHdu4c5Ur = WrmuRuBAPkL.WCHHdu4c5Ur;
				if (wCHHdu4c5Ur == null || wCHHdu4c5Ur.I5mgUI3YUQl(source.E7RuUfi7sG6(), source.PR4umyUGuao(), skill) != true)
				{
					FightSettlementContext wCHHdu4c5Ur2 = WrmuRuBAPkL.WCHHdu4c5Ur;
					if (wCHHdu4c5Ur2 == null)
					{
						return true;
					}
					return !wCHHdu4c5Ur2.w1OgUlib71B(source.E7RuUfi7sG6(), source.PR4umyUGuao());
				}
			}
			return false;
		}

		internal void v92uRbwLW8X(uint owner, sbyte value)
		{
			if (!gBnuXtjR6BB(owner) || !WrmuRuBAPkL.LN7HdPpr0Es.TryGetValue(owner, out var value2))
			{
				return;
			}
			Pet pet = new Pet(owner, value2);
			if (WrmuRuBAPkL.D5CHJuBwjRN(pet) && WrmuRuBAPkL.dCIHdKHiPKW.TryGetValue(pet, out var value3))
			{
				List<SpiritState> list = ((owner == jgVuR0qj55e.MyUin) ? jgVuR0qj55e.MySpirits : jgVuR0qj55e.RivalSpirits);
				SpiritState spiritState = BattleState.Find(list, value2);
				if (spiritState != null && spiritState.TalentId == 109 && spiritState.TalentLevel > 0)
				{
					WrmuRuBAPkL.AdkHdoZIxEX[pet] = WrmuRuBAPkL.jj1HdVNt0Do;
					value3.VTZutpgEQNT[3] = Math.Clamp((int)value, -6, 6);
				}
			}
		}

		internal bool vPLuRyFh8S8(AttackResInfo a, Pet p)
		{
			CallbackScope96_18 CS_0024_003C_003E8__locals20 = new CallbackScope96_18();
			CS_0024_003C_003E8__locals20.LupuRzUxbX2 = p;
			CS_0024_003C_003E8__locals20.joXuQgkaGjI = a;
			CS_0024_003C_003E8__locals20.GdJuQbAKnJN = BattleState.Find((CS_0024_003C_003E8__locals20.LupuRzUxbX2.E7RuUfi7sG6() == jgVuR0qj55e.MyUin) ? jgVuR0qj55e.MySpirits : jgVuR0qj55e.RivalSpirits, CS_0024_003C_003E8__locals20.LupuRzUxbX2.PR4umyUGuao());
			if (CS_0024_003C_003E8__locals20.GdJuQbAKnJN == null || !WrmuRuBAPkL.dCIHdKHiPKW.TryGetValue(CS_0024_003C_003E8__locals20.LupuRzUxbX2, out CS_0024_003C_003E8__locals20.ipMuQyMtg3w))
			{
				return false;
			}
			return CS_0024_003C_003E8__locals20.joXuQgkaGjI.AttackAffects.Any(delegate(AttackAffect f)
			{
				CallbackScope96_19 CS_0024_003C_003E8__locals26 = new CallbackScope96_19();
				CS_0024_003C_003E8__locals26.T27uQERYCWc = CS_0024_003C_003E8__locals20;
				CS_0024_003C_003E8__locals26.YlUuQ0TwGTT = f;
				return CS_0024_003C_003E8__locals26.YlUuQ0TwGTT.Id == CS_0024_003C_003E8__locals20.LupuRzUxbX2.E7RuUfi7sG6() && CS_0024_003C_003E8__locals26.YlUuQ0TwGTT.Index == CS_0024_003C_003E8__locals20.LupuRzUxbX2.PR4umyUGuao() && CS_0024_003C_003E8__locals26.YlUuQ0TwGTT.IsPp && Enumerable.Range(0, Math.Min(CS_0024_003C_003E8__locals20.GdJuQbAKnJN.SkillIds.Length, Math.Min(CS_0024_003C_003E8__locals20.ipMuQyMtg3w.bpwutsBnTka.Length, CS_0024_003C_003E8__locals26.YlUuQ0TwGTT.PpVar.Length))).Any((int i) => CS_0024_003C_003E8__locals26.T27uQERYCWc.GdJuQbAKnJN.SkillIds[i] != 0 && CS_0024_003C_003E8__locals26.T27uQERYCWc.GdJuQbAKnJN.SkillIds[i] != CS_0024_003C_003E8__locals26.T27uQERYCWc.joXuQgkaGjI.SkillId && CS_0024_003C_003E8__locals26.YlUuQ0TwGTT.PpVar[i] > CS_0024_003C_003E8__locals26.T27uQERYCWc.ipMuQyMtg3w.bpwutsBnTka[i]);
			});
		}

		internal bool Aj7uRgoEjT4(AttackResInfo a, Pet p, bool checkLoss)
		{
			CallbackScope96_20 CS_0024_003C_003E8__locals34 = new CallbackScope96_20();
			CS_0024_003C_003E8__locals34.zWLuQ8SVeGb = this;
			CS_0024_003C_003E8__locals34.GaquQci8Usp = p;
			CS_0024_003C_003E8__locals34.NZYuQ56sMgH = checkLoss;
			CS_0024_003C_003E8__locals34.zHhuQLoboSP = BattleState.Find((CS_0024_003C_003E8__locals34.GaquQci8Usp.E7RuUfi7sG6() == jgVuR0qj55e.MyUin) ? jgVuR0qj55e.MySpirits : jgVuR0qj55e.RivalSpirits, CS_0024_003C_003E8__locals34.GaquQci8Usp.PR4umyUGuao());
			if (CS_0024_003C_003E8__locals34.zHhuQLoboSP == null || !WrmuRuBAPkL.dCIHdKHiPKW.TryGetValue(CS_0024_003C_003E8__locals34.GaquQci8Usp, out CS_0024_003C_003E8__locals34.xIAuQxZIoVn) || CS_0024_003C_003E8__locals34.xIAuQxZIoVn.bpwutsBnTka.Length != 4)
			{
				return false;
			}
			CS_0024_003C_003E8__locals34.xsAuQMT8aRq = CS_0024_003C_003E8__locals34.zHhuQLoboSP.QCogiQBbtDU(a.SkillId);
			if (CS_0024_003C_003E8__locals34.xsAuQMT8aRq < 0)
			{
				return false;
			}
			byte[] bVDuQSa1g7a;
			if (CS_0024_003C_003E8__locals34.xIAuQxZIoVn.nCwutAB8rGJ.Item1 + 1 == WrmuRuBAPkL.jj1HdVNt0Do)
			{
				byte[] item = CS_0024_003C_003E8__locals34.xIAuQxZIoVn.nCwutAB8rGJ.Item2;
				if (item != null && item.Length == 4)
				{
					bVDuQSa1g7a = item;
					goto IL_019b;
				}
			}
			bVDuQSa1g7a = CS_0024_003C_003E8__locals34.xIAuQxZIoVn.gtLutTfM2gr;
			goto IL_019b;
			IL_019b:
			CS_0024_003C_003E8__locals34.BVDuQSa1g7a = bVDuQSa1g7a;
			if (!CS_0024_003C_003E8__locals34.NZYuQ56sMgH || (CS_0024_003C_003E8__locals34.BVDuQSa1g7a.Length == 4 && (from i in Enumerable.Range(0, 4)
				where i != CS_0024_003C_003E8__locals34.xsAuQMT8aRq
				select i).Sum((int i) => CS_0024_003C_003E8__locals34.BVDuQSa1g7a[i] - CS_0024_003C_003E8__locals34.xIAuQxZIoVn.bpwutsBnTka[i]) >= 6))
			{
				CS_0024_003C_003E8__locals34.i9nuQrJyq1Y = ((WrmuRuBAPkL.B55HdDCcydT.TryGetValue(CS_0024_003C_003E8__locals34.GaquQci8Usp.E7RuUfi7sG6(), out var value) && value.Item1 == CS_0024_003C_003E8__locals34.GaquQci8Usp && value.Item2 != a.SkillId) ? CS_0024_003C_003E8__locals34.zHhuQLoboSP.QCogiQBbtDU(value.Item2) : (-1));
				return a.AttackAffects.Any(delegate(AttackAffect f)
				{
					CallbackScope96_21 CS_0024_003C_003E8__locals48 = new CallbackScope96_21();
					CS_0024_003C_003E8__locals48.mxquQdTQa6R = CS_0024_003C_003E8__locals34;
					CS_0024_003C_003E8__locals48.X9fuQJSmnNJ = f;
					return CS_0024_003C_003E8__locals48.X9fuQJSmnNJ.Id == CS_0024_003C_003E8__locals34.GaquQci8Usp.E7RuUfi7sG6() && CS_0024_003C_003E8__locals48.X9fuQJSmnNJ.Index == CS_0024_003C_003E8__locals34.GaquQci8Usp.PR4umyUGuao() && CS_0024_003C_003E8__locals48.X9fuQJSmnNJ.IsPp && CS_0024_003C_003E8__locals48.X9fuQJSmnNJ.PpVar.Length == 4 && Enumerable.Range(0, 4).All((int i) => CS_0024_003C_003E8__locals48.X9fuQJSmnNJ.PpVar[i] == CS_0024_003C_003E8__locals48.mxquQdTQa6R.xIAuQxZIoVn.bpwutsBnTka[i] + 1 || (CS_0024_003C_003E8__locals48.X9fuQJSmnNJ.PpVar[i] == CS_0024_003C_003E8__locals48.mxquQdTQa6R.xIAuQxZIoVn.bpwutsBnTka[i] && ((i == CS_0024_003C_003E8__locals48.mxquQdTQa6R.i9nuQrJyq1Y && CS_0024_003C_003E8__locals48.mxquQdTQa6R.xIAuQxZIoVn.bpwutsBnTka[i] > 0) || (CS_0024_003C_003E8__locals48.mxquQdTQa6R.NZYuQ56sMgH && CS_0024_003C_003E8__locals48.mxquQdTQa6R.zWLuQ8SVeGb.x7auREHDk8J?.Skill(CS_0024_003C_003E8__locals48.mxquQdTQa6R.zHhuQLoboSP.SkillIds[i])?.PpMax == CS_0024_003C_003E8__locals48.X9fuQJSmnNJ.PpVar[i])))) && Enumerable.Range(0, 4).Any((int i) => CS_0024_003C_003E8__locals48.X9fuQJSmnNJ.PpVar[i] > CS_0024_003C_003E8__locals48.mxquQdTQa6R.xIAuQxZIoVn.bpwutsBnTka[i]);
				});
			}
			return false;
		}

		internal bool KN2uRHTcatO(AttackResInfo a, Pet p)
		{
			CallbackScope96_22 CS_0024_003C_003E8__locals9 = new CallbackScope96_22();
			CS_0024_003C_003E8__locals9.gOluQetpXN7 = p;
			if (!WrmuRuBAPkL.dCIHdKHiPKW.TryGetValue(CS_0024_003C_003E8__locals9.gOluQetpXN7, out CS_0024_003C_003E8__locals9.soeuQiN7k0l) || CS_0024_003C_003E8__locals9.soeuQiN7k0l.bpwutsBnTka.Length != 4)
			{
				return false;
			}
			AttackAffect[] source = a.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals9.gOluQetpXN7.E7RuUfi7sG6() && f.Index == CS_0024_003C_003E8__locals9.gOluQetpXN7.PR4umyUGuao()).ToArray();
			if (source.Sum((AttackAffect f) => f.ProVars.Pa) == 1 && source.Sum((AttackAffect f) => f.ProVars.Ma) == 1)
			{
				return source.Any(delegate(AttackAffect f)
				{
					CallbackScope96_23 CS_0024_003C_003E8__locals14 = new CallbackScope96_23();
					CS_0024_003C_003E8__locals14.sJguQnWeZhD = CS_0024_003C_003E8__locals9;
					CS_0024_003C_003E8__locals14.dHyuQ7IMUYR = f;
					return CS_0024_003C_003E8__locals14.dHyuQ7IMUYR.IsPp && CS_0024_003C_003E8__locals14.dHyuQ7IMUYR.PpVar.Length == 4 && Enumerable.Range(0, 4).All((int i) => CS_0024_003C_003E8__locals14.dHyuQ7IMUYR.PpVar[i] == CS_0024_003C_003E8__locals14.sJguQnWeZhD.soeuQiN7k0l.bpwutsBnTka[i] + 1);
				});
			}
			return false;
		}

		static CallbackScope96_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_1
	{
		public Pet rdXuRriVL7p;

		public CallbackScope96_0 qB7uR5CNRvw;

		static CallbackScope96_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_10
	{
		public Pet R8WuR8tM2di;

		public uint lqduROGxPS6;

		static CallbackScope96_10()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_11
	{
		public Pet B7cuRJ86w4w;

		public (Pet, uint) i8PuRdZ267s;

		static CallbackScope96_11()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_12
	{
		public uint PjIuR4oJXRY;

		public CallbackScope96_0 Tc2uRe9JkRH;

		static CallbackScope96_12()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_13
	{
		public Pet B2wuRFb3oN6;

		public uint DYmuR7Txnti;

		static CallbackScope96_13()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_14
	{
		public Pet u55uR3WfpAe;

		public uint aJTuRVYxrYK;

		static CallbackScope96_14()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_15
	{
		public Cycle tlauRXujYia;

		public int P7DuRRTbPVk;

		public Pet Oc1uRQkxN5W;

		public uint gqAuRNmDEjW;

		public AttackResInfo rLvuR2QDcnh;

		public CallbackScope96_0 uqEuR9nVCf0;

		internal bool B39uRlJPck9(ImplicitContinuationCatalog.Window w)
		{
			return P7DuRRTbPVk > w.BjduZR6jWPa();
		}

		internal bool OLmuRIj66qv(ImplicitContinuationCatalog.Window w)
		{
			if (!w.MEUuZpasecd())
			{
				return P7DuRRTbPVk <= w.BjduZR6jWPa();
			}
			return false;
		}

		internal bool nmIuRW0OLYX(ImplicitContinuationCatalog.Window w)
		{
			if (w.MEUuZpasecd())
			{
				return P7DuRRTbPVk <= w.BjduZR6jWPa();
			}
			return false;
		}

		internal bool I3YuRqO4rja(AttackResInfo a)
		{
			if (a.OffenseId == Oc1uRQkxN5W.E7RuUfi7sG6() && a.OffenseIndex == Oc1uRQkxN5W.PR4umyUGuao())
			{
				return a.SkillId == gqAuRNmDEjW;
			}
			return false;
		}

		internal bool wdOuRvK2uvV(AttackResInfo a)
		{
			byte skillType = a.SkillType;
			bool flag = ((skillType == 1 || skillType == 3) ? true : false);
			if (!flag || CombatModel.t4ggvr3bS3v(a))
			{
				return false;
			}
			if (a.OffenseId == Oc1uRQkxN5W.E7RuUfi7sG6() && a.OffenseIndex == Oc1uRQkxN5W.PR4umyUGuao())
			{
				return true;
			}
			if (a.DefenseId == Oc1uRQkxN5W.E7RuUfi7sG6())
			{
				return a.DefenseIndex == Oc1uRQkxN5W.PR4umyUGuao();
			}
			return false;
		}

		internal bool x42uRBoAVRu(AttackResInfo a)
		{
			if (a.OffenseId == Oc1uRQkxN5W.E7RuUfi7sG6() && a.OffenseIndex == Oc1uRQkxN5W.PR4umyUGuao())
			{
				return a.SkillId == gqAuRNmDEjW;
			}
			return false;
		}

		internal bool R74uRj84GKj(AttackResInfo a)
		{
			byte skillType = a.SkillType;
			bool flag = ((skillType == 1 || skillType == 3) ? true : false);
			if (!flag || CombatModel.t4ggvr3bS3v(a) || ((a.OffenseId != Oc1uRQkxN5W.E7RuUfi7sG6() || a.OffenseIndex != Oc1uRQkxN5W.PR4umyUGuao() || a.DefenseId != tlauRXujYia.Target.E7RuUfi7sG6() || a.DefenseIndex != tlauRXujYia.Target.PR4umyUGuao()) && (a.OffenseId != tlauRXujYia.Target.E7RuUfi7sG6() || a.OffenseIndex != tlauRXujYia.Target.PR4umyUGuao() || a.DefenseId != Oc1uRQkxN5W.E7RuUfi7sG6() || a.DefenseIndex != Oc1uRQkxN5W.PR4umyUGuao())))
			{
				return false;
			}
			if (tlauRXujYia.Windows[0].K6buZ2HK8y7() != ImplicitContinuationCatalog.ActivationCondition.ShirleyFogWeakness)
			{
				if (tlauRXujYia.FySumjyMXFt() > 0)
				{
					return ((a.OffenseId == Oc1uRQkxN5W.E7RuUfi7sG6()) ? a.OtherDetreat : a.MyDetreat) == tlauRXujYia.FySumjyMXFt();
				}
				return false;
			}
			return true;
		}

		internal bool j4CuRZK9r2O(AttackResInfo a)
		{
			if (a.OffenseId == Oc1uRQkxN5W.E7RuUfi7sG6() && a.OffenseIndex == Oc1uRQkxN5W.PR4umyUGuao() && a.SkillId == gqAuRNmDEjW)
			{
				return a.SkillType == 5;
			}
			return false;
		}

		internal bool ii7uRU0OoE0(AttackResInfo a)
		{
			if (a != null && a.SkillType == 1 && a.MyUsePp != 0 && a.OtherUsePp != 0 && !CombatModel.t4ggvr3bS3v(a))
			{
				if (a.OffenseId != Oc1uRQkxN5W.E7RuUfi7sG6() || a.OffenseIndex != Oc1uRQkxN5W.PR4umyUGuao() || a.DefenseId != tlauRXujYia.Target.E7RuUfi7sG6() || a.DefenseIndex != tlauRXujYia.Target.PR4umyUGuao())
				{
					if (a.OffenseId == tlauRXujYia.Target.E7RuUfi7sG6() && a.OffenseIndex == tlauRXujYia.Target.PR4umyUGuao() && a.DefenseId == Oc1uRQkxN5W.E7RuUfi7sG6())
					{
						return a.DefenseIndex == Oc1uRQkxN5W.PR4umyUGuao();
					}
					return false;
				}
				return true;
			}
			return false;
		}

		internal bool x6luRm7ns42(ImplicitContinuationCatalog.Window w)
		{
			if (P7DuRRTbPVk <= w.BjduZR6jWPa())
			{
				if (!w.TouuUSQ3Rsl())
				{
					if (w.jm1uZAAbV8u() && tlauRXujYia.FySumjyMXFt() > 0)
					{
						return rLvuR2QDcnh.MyDetreat == tlauRXujYia.FySumjyMXFt();
					}
					return false;
				}
				return true;
			}
			return false;
		}

		internal bool KkLuRtfp14I(ImplicitContinuationCatalog.Window w)
		{
			if (w.BoXuUrt98D5())
			{
				return P7DuRRTbPVk < w.BjduZR6jWPa();
			}
			return false;
		}

		internal bool HpwuRwecSvp(ImplicitContinuationCatalog.Window w)
		{
			if (!w.nItuUJrU9hc() || P7DuRRTbPVk > w.BjduZR6jWPa())
			{
				return false;
			}
			if (w.MEUuZpasecd())
			{
				return uqEuR9nVCf0.WrmuRuBAPkL.D5CHJuBwjRN(tlauRXujYia.Target);
			}
			return true;
		}

		static CallbackScope96_15()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_17
	{
		public (int, ushort, byte) VFluRTRSJxI;

		public bool r0huRAwdgxT;

		public CallbackScope96_15 SZJuR1KowLC;

		static CallbackScope96_17()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_18
	{
		public Pet LupuRzUxbX2;

		public SpiritState GdJuQbAKnJN;

		public SettlementObservationState ipMuQyMtg3w;

		public AttackResInfo joXuQgkaGjI;

		static CallbackScope96_18()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_19
	{
		public AttackAffect YlUuQ0TwGTT;

		public CallbackScope96_18 T27uQERYCWc;

		static CallbackScope96_19()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_20
	{
		public int xsAuQMT8aRq;

		public byte[] BVDuQSa1g7a;

		public SettlementObservationState xIAuQxZIoVn;

		public Pet GaquQci8Usp;

		public int i9nuQrJyq1Y;

		public bool NZYuQ56sMgH;

		public SpiritState zHhuQLoboSP;

		public CallbackScope96_0 zWLuQ8SVeGb;

		static CallbackScope96_20()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_21
	{
		public AttackAffect X9fuQJSmnNJ;

		public CallbackScope96_20 mxquQdTQa6R;

		static CallbackScope96_21()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_22
	{
		public Pet gOluQetpXN7;

		public SettlementObservationState soeuQiN7k0l;

		static CallbackScope96_22()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_23
	{
		public AttackAffect dHyuQ7IMUYR;

		public CallbackScope96_22 sJguQnWeZhD;

		static CallbackScope96_23()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_3
	{
		public int BDVuQ3YUtx1;

		static CallbackScope96_3()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_4
	{
		public AttackResInfo l9tuQItrkI1;

		public Pet H34uQWx3R0A;

		public int OiAuQqNFlTa;

		public SettlementObservationState P6PuQvMQ2nL;

		static CallbackScope96_4()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_5
	{
		public Cycle oYFuQjUxKVU;

		public AttackResInfo DXXuQZ4454N;

		public CallbackScope96_0 lMXuQUbnXGR;

		static CallbackScope96_5()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_6
	{
		public Pet UDsuNyZFaA6;

		public AttackResInfo x8muNg57OdJ;

		public Pet yvDuNHkSnbZ;

		public Cycle DsNuN0BBRaL;

		public (Pet, uint) lkduNEuY3oo;

		public bool PFnuNuInuD7;

		public bool noquNKDY0mS;

		public bool WGuuNPEN18v;

		public CallbackScope96_0 uPkuNGh2iBn;

		static CallbackScope96_6()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_7
	{
		public int dyCuNx5DNJ6;

		static CallbackScope96_7()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_8
	{
		public int qYIuN53YUTB;

		public bool YevuNLTd2CP;

		public bool inpuN867ipd;

		public int anfuNONjZTw;

		public CallbackScope96_6 CcLuNDu2UvH;

		static CallbackScope96_8()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_9
	{
		public (Pet, uint) mNkuNdCWbUg;

		public int m7ruNYXtaPC;

		static CallbackScope96_9()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope98_0
	{
		public Pet HgxuNnUH5uT;

		public Pet VsBuNaJLLUO;

		public SpiritState RQmuN3x5Old;

		public AttackResInfo vMFuNVXUSU9;

		public bool ulYuNl3y10h;

		public byte[][] nV9uNI1T3ZJ;

		public int aPJuNWDVGbe;

		static CallbackScope98_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope98_1
	{
		public byte[] KkUuNBF35Nd;

		public CallbackScope98_0 FhYuNjT1lch;

		static CallbackScope98_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope99_0
	{
		public Pet t6JuNUurBVa;

		static CallbackScope99_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly Dictionary<(Pet, uint), Cycle> mHoHJ9tR8jk;

	private readonly Dictionary<(Pet, uint), (Pet, uint)> LgCHJkMWuuR;

	private readonly Dictionary<(string, int), int> MdqHJpyJloH;

	private readonly Dictionary<(int, Pet, uint), int> bfiHJsSnq9V;

	private readonly HashSet<(Pet, uint)> YiiHJTYOA00;

	private readonly Dictionary<(Pet, uint), DueInduction> sZKHJAmorZs;

	private readonly Dictionary<Pet, (uint, int)> bMpHJ1J4mtw;

	private readonly Dictionary<(Pet, uint), uint> IC5HJfykw7y;

	private readonly Dictionary<Pet, int> iEdHJzfaVkf;

	private readonly Dictionary<(Pet, uint), ContinuationEffectNotice> p3lHdbEYuQm;

	private int MJTHdyaO4Qq;

	private readonly HashSet<(Pet, uint)> gWtHdgXavVQ;

	private readonly HashSet<(Pet, uint)> T2yHdHMs6bA;

	private readonly HashSet<(Pet, uint)> zTEHd0lsHK8;

	private readonly HashSet<(Pet, uint)> ybfHdEaTBoe;

	private FightSettlementContext? WCHHdu4c5Ur;

	private readonly Dictionary<Pet, SettlementObservationState> dCIHdKHiPKW;

	private readonly Dictionary<uint, byte> LN7HdPpr0Es;

	private readonly Dictionary<Pet, uint> eOeHdGwZ6Dm;

	private readonly Dictionary<Pet, uint> VcSHd6T568D;

	private readonly Dictionary<Pet, uint> AdkHdoZIxEX;

	private readonly Dictionary<Pet, SeedDrain> wJBHdM9VhIT;

	private readonly HashSet<Pet> oGCHdS2YWiU;

	private readonly HashSet<Pet> owTHdxU5GaC;

	private readonly Dictionary<Pet, AttackResInfo> qndHdcN1gjv;

	private readonly HashSet<Pet> LegHdrcF4b3;

	private readonly HashSet<Pet> NOvHd5X5Ktv;

	private readonly HashSet<Pet> p9RHdL9dcSk;

	private readonly Dictionary<Pet, uint> gX3Hd8fXr30;

	private readonly Dictionary<Pet, uint> CKNHdOh5ukK;

	private readonly Dictionary<uint, (Pet, uint)> B55HdDCcydT;

	private readonly HashSet<(Pet, uint)> iFpHdJSA6hV;

	private readonly HashSet<Pet> NshHdd71Seo;

	private readonly Dictionary<(int, Pet, uint), Readout> uulHdYHZ3Y2;

	private readonly Dictionary<AttackResInfo, (int, uint)> fKgHd4scq9d;

	private readonly Dictionary<(string, int), Readout> in4Hded3EHN;

	private readonly HashSet<(string, int)> DxmHdiOpVBY;

	private readonly HashSet<(string, int)> PWfHdFnMV1d;

	private readonly HashSet<(string, int)> UYyHd7MPdrS;

	private readonly Dictionary<Pet, (int, ushort, byte)> s61HdnFXhll;

	private readonly Dictionary<Pet, (int, ushort, byte)> Li5HdalU8TS;

	private readonly List<ContinuationEffectNotice> lcWHd3NQSMB;

	private uint jj1HdVNt0Do;

	private int aDYHdlvWMa7;

	private bool IccHdI21hY0;

	internal bool VIFHDzD9YTP(uint P_0, uint P_1, byte P_2, uint P_3)
	{
		if (P_0 == jj1HdVNt0Do && bMpHJ1J4mtw.TryGetValue(new Pet(P_1, P_2), out var value))
		{
			return value.Item1 == P_3;
		}
		return false;
	}

	internal bool zODHJbJkMRS(uint P_0, uint P_1, byte P_2)
	{
		if (P_0 == jj1HdVNt0Do)
		{
			return bMpHJ1J4mtw.ContainsKey(new Pet(P_1, P_2));
		}
		return false;
	}

	internal int TUEHJyPuMD3(uint P_0, uint P_1, byte P_2, uint P_3, int P_4)
	{
		if (P_3 == 3746 || P_4 <= 0 || !IC5HJfykw7y.TryGetValue((new Pet(P_1, P_2), P_3), out var value) || P_0 <= value)
		{
			return P_4;
		}
		return (int)Math.Min((uint)P_4, P_0 - value);
	}

	private static bool HipHJgbLOQw(uint P_0, Cycle? P_1)
	{
		if (P_0 != 1757 && P_0 != 3350)
		{
			if (P_0 == 3228)
			{
				if ((object)P_1 == null)
				{
					return false;
				}
				return P_1.tmZutEtdYQa() == 1;
			}
			return false;
		}
		return true;
	}

	private int ImgHJHMUQqh(Pet P_0)
	{
		if (!NshHdd71Seo.Contains(P_0))
		{
			return 1;
		}
		return 2;
	}

	internal void LjrHJ0ThVh1()
	{
		T2yHdHMs6bA.Clear();
		ybfHdEaTBoe.Clear();
		zTEHd0lsHK8.Clear();
		WCHHdu4c5Ur = null;
		qndHdcN1gjv.Clear();
		mHoHJ9tR8jk.Clear();
		gWtHdgXavVQ.Clear();
		dCIHdKHiPKW.Clear();
		LN7HdPpr0Es.Clear();
		eOeHdGwZ6Dm.Clear();
		LegHdrcF4b3.Clear();
		LgCHJkMWuuR.Clear();
		MdqHJpyJloH.Clear();
		bfiHJsSnq9V.Clear();
		YiiHJTYOA00.Clear();
		NOvHd5X5Ktv.Clear();
		p9RHdL9dcSk.Clear();
		gX3Hd8fXr30.Clear();
		CKNHdOh5ukK.Clear();
		B55HdDCcydT.Clear();
		iFpHdJSA6hV.Clear();
		NshHdd71Seo.Clear();
		VcSHd6T568D.Clear();
		AdkHdoZIxEX.Clear();
		wJBHdM9VhIT.Clear();
		sZKHJAmorZs.Clear();
		bMpHJ1J4mtw.Clear();
		iEdHJzfaVkf.Clear();
		IC5HJfykw7y.Clear();
		p3lHdbEYuQm.Clear();
		oGCHdS2YWiU.Clear();
		owTHdxU5GaC.Clear();
		uulHdYHZ3Y2.Clear();
		in4Hded3EHN.Clear();
		DxmHdiOpVBY.Clear();
		PWfHdFnMV1d.Clear();
		UYyHd7MPdrS.Clear();
		fKgHd4scq9d.Clear();
		s61HdnFXhll.Clear();
		Li5HdalU8TS.Clear();
		lcWHd3NQSMB.Clear();
		jj1HdVNt0Do = 0u;
		aDYHdlvWMa7 = 0;
		IccHdI21hY0 = false;
	}

	internal void u93HJEkiZJD(ReplaceSpirit P_0, BattleState P_1)
	{
		int num = ((P_0.Id == P_1.MyUin) ? P_1.MyActiveIndex : ((P_0.Id == P_1.RivalUin) ? P_1.RivalActiveIndex : 0));
		if (num == P_0.NewIndex)
		{
			qaPHJK7d5tl(new Pet(P_0.Id, P_0.NewIndex), P_1.Round + 1);
		}
	}

	private bool D5CHJuBwjRN(Pet P_0)
	{
		if (LN7HdPpr0Es.GetValueOrDefault(P_0.E7RuUfi7sG6()) == P_0.PR4umyUGuao())
		{
			SettlementObservationState valueOrDefault = dCIHdKHiPKW.GetValueOrDefault(P_0);
			if (valueOrDefault == null)
			{
				return false;
			}
			return valueOrDefault.W9nutQvFVRE > 0;
		}
		return false;
	}

	private void qaPHJK7d5tl(Pet P_0, uint P_1)
	{
		CallbackScope62_0 CS_0024_003C_003E8__locals13 = new CallbackScope62_0();
		if (!dCIHdKHiPKW.ContainsKey(P_0) || LN7HdPpr0Es.GetValueOrDefault(P_0.E7RuUfi7sG6()) == P_0.PR4umyUGuao())
		{
			return;
		}
		CS_0024_003C_003E8__locals13.iiNuhNwMtn8 = new Pet(P_0.E7RuUfi7sG6(), LN7HdPpr0Es.GetValueOrDefault(P_0.E7RuUfi7sG6()));
		FtWHJUy4t2e(CS_0024_003C_003E8__locals13.iiNuhNwMtn8);
		eOeHdGwZ6Dm[CS_0024_003C_003E8__locals13.iiNuhNwMtn8] = jj1HdVNt0Do;
		LN7HdPpr0Es[P_0.E7RuUfi7sG6()] = P_0.PR4umyUGuao();
		eOeHdGwZ6Dm.Remove(P_0);
		if (dCIHdKHiPKW.TryGetValue(CS_0024_003C_003E8__locals13.iiNuhNwMtn8, out var value))
		{
			value.nCwutAB8rGJ = default((uint, byte[]));
		}
		VcSHd6T568D.Remove(CS_0024_003C_003E8__locals13.iiNuhNwMtn8);
		AdkHdoZIxEX.Remove(CS_0024_003C_003E8__locals13.iiNuhNwMtn8);
		a9eHJx8uyUq(CS_0024_003C_003E8__locals13.iiNuhNwMtn8);
		WiVHJMxfq8u(CS_0024_003C_003E8__locals13.iiNuhNwMtn8);
		oGCHdS2YWiU.Remove(CS_0024_003C_003E8__locals13.iiNuhNwMtn8);
		qndHdcN1gjv.Remove(CS_0024_003C_003E8__locals13.iiNuhNwMtn8);
		gWtHdgXavVQ.RemoveWhere(((Pet, uint) k) => k.Item1 == CS_0024_003C_003E8__locals13.iiNuhNwMtn8);
		(Pet, uint)[] array = mHoHJ9tR8jk.Keys.ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			(Pet, uint) tuple = array[num];
			Cycle cycle = mHoHJ9tR8jk[tuple];
			if (tuple.Item1 == CS_0024_003C_003E8__locals13.iiNuhNwMtn8)
			{
				if (tuple.Item2 != 2622)
				{
					if ((tuple.Item2 == 2675 && (cycle.RjyumAITCYQ() || P_1 <= cycle.nsIumVvLU2F() + 1)) || (tuple.Item2 == 2625 && cycle.Windows.Any((ImplicitContinuationCatalog.Window w) => w.Effect == "weakness") && (cycle.RjyumAITCYQ() || P_1 <= cycle.nsIumVvLU2F() + 3)))
					{
						Dictionary<(Pet, uint), Cycle> dictionary = mHoHJ9tR8jk;
						(Pet, uint) key = tuple;
						Cycle cycle2 = cycle.V04um7Hdxhs();
						cycle2.Gaxum1grtf8(P_0: true);
						dictionary[key] = cycle2;
					}
					else
					{
						mHoHJ9tR8jk.Remove(tuple);
					}
				}
			}
			else if (cycle.Target == CS_0024_003C_003E8__locals13.iiNuhNwMtn8)
			{
				G1xHJP97L8M(tuple, cycle);
			}
		}
	}

	private void G1xHJP97L8M((Pet, uint) P_0, Cycle cycle, bool P_2 = false)
	{
		if (P_0.Item2 == 3228 && cycle.tmZutEtdYQa() == 1)
		{
			mHoHJ9tR8jk.Remove(P_0);
		}
		else
		{
			if (!cycle.Windows.Any((ImplicitContinuationCatalog.Window w) => w.MEUuZpasecd()))
			{
				return;
			}
			T2yHdHMs6bA.Add(P_0);
			if (P_2 && cycle.Windows.Any((ImplicitContinuationCatalog.Window w) => w.MEUuZpasecd() && w.Effect.StartsWith("weakness", StringComparison.Ordinal)))
			{
				ybfHdEaTBoe.Add(P_0);
				if (!cycle.Windows.Any((ImplicitContinuationCatalog.Window w) => w.Effect == "self-weakness"))
				{
					mHoHJ9tR8jk.Remove(P_0);
					return;
				}
			}
			ImplicitContinuationCatalog.Window[] array = cycle.Windows.Where((ImplicitContinuationCatalog.Window w) => !w.MEUuZpasecd()).ToArray();
			if (array.Length == 0)
			{
				mHoHJ9tR8jk.Remove(P_0);
				return;
			}
			Dictionary<(Pet, uint), Cycle> dictionary = mHoHJ9tR8jk;
			(Pet, uint) key = P_0;
			Cycle cycle2 = cycle.V04um7Hdxhs();
			cycle2.Windows = array;
			dictionary[key] = cycle2;
		}
	}

	private static bool GT1HJGilTnx(Cycle P_0)
	{
		return P_0.Windows.Any((ImplicitContinuationCatalog.Window w) => w.K6buZ2HK8y7() == ImplicitContinuationCatalog.ActivationCondition.ShirleyFogWeakness);
	}

	private void XQrHJ6K2j63(Pet P_0, int P_1, int? P_2 = null, int? P_3 = null, object? P_4 = null, bool P_5 = false)
	{
		if (!dCIHdKHiPKW.TryGetValue(P_0, out var value))
		{
			return;
		}
		if (P_1 == 0 && P_4 != null)
		{
			FightSettlementContext wCHHdu4c5Ur = WCHHdu4c5Ur;
			if (wCHHdu4c5Ur != null && wCHHdu4c5Ur.zd7gUWanvpd(P_4, P_0.PR4umyUGuao(), P_5))
			{
				return;
			}
		}
		if (P_1 == 0 && P_2.HasValue)
		{
			int valueOrDefault = P_2.GetValueOrDefault();
			if (D5CHJuBwjRN(P_0) && mHoHJ9tR8jk.TryGetValue((P_0, 2675u), out var value2) && !value2.RjyumAITCYQ() && jj1HdVNt0Do - value2.nsIumVvLU2F() <= value2.Windows[0].BjduZR6jWPa() && D5CHJuBwjRN(value2.Target))
			{
				lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, valueOrDefault, P_0.E7RuUfi7sG6(), P_0.PR4umyUGuao(), 2675u, 1, Permanent: false, IsGuard: false, IsExpiry: false, OnDeath: true));
			}
		}
		if (P_1 == 0 && P_3.HasValue)
		{
			int valueOrDefault2 = P_3.GetValueOrDefault();
			if (D5CHJuBwjRN(P_0) && mHoHJ9tR8jk.TryGetValue((P_0, 2625u), out var value3) && GT1HJGilTnx(value3) && !value3.RjyumAITCYQ() && jj1HdVNt0Do - value3.nsIumVvLU2F() <= value3.Windows[0].BjduZR6jWPa() && D5CHJuBwjRN(value3.Target))
			{
				lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, valueOrDefault2, P_0.E7RuUfi7sG6(), P_0.PR4umyUGuao(), 2625u, 0, Permanent: false, IsGuard: false, IsExpiry: false, OnDeath: true));
			}
		}
		value.W9nutQvFVRE = P_1;
		if (P_1 != 0)
		{
			return;
		}
		value.nCwutAB8rGJ = default((uint, byte[]));
		FtWHJUy4t2e(P_0);
		VcSHd6T568D.Remove(P_0);
		AdkHdoZIxEX.Remove(P_0);
		a9eHJx8uyUq(P_0);
		WiVHJMxfq8u(P_0);
		oGCHdS2YWiU.Remove(P_0);
		qndHdcN1gjv.Remove(P_0);
		(Pet, uint)[] array = mHoHJ9tR8jk.Keys.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			(Pet, uint) tuple = array[i];
			Cycle cycle = mHoHJ9tR8jk[tuple];
			if (!(tuple.Item1 == P_0))
			{
				if (!(cycle.Target == P_0))
				{
					continue;
				}
				if (P_3.HasValue)
				{
					int valueOrDefault3 = P_3.GetValueOrDefault();
					if (jj1HdVNt0Do > cycle.nsIumVvLU2F() && !cycle.RjyumAITCYQ())
					{
						FightSettlementContext wCHHdu4c5Ur2 = WCHHdu4c5Ur;
						if (wCHHdu4c5Ur2 == null || wCHHdu4c5Ur2.I5mgUI3YUQl(tuple.Item1.E7RuUfi7sG6(), tuple.Item1.PR4umyUGuao(), tuple.Item2) != true)
						{
							FightSettlementContext wCHHdu4c5Ur3 = WCHHdu4c5Ur;
							if (wCHHdu4c5Ur3 == null || !wCHHdu4c5Ur3.w1OgUlib71B(tuple.Item1.E7RuUfi7sG6(), tuple.Item1.PR4umyUGuao()))
							{
								goto IL_0448;
							}
						}
						CallbackScope65_0 CS_0024_003C_003E8__locals3 = new CallbackScope65_0();
						CS_0024_003C_003E8__locals3.Ekjuh9x86Bq = (int)(jj1HdVNt0Do - cycle.nsIumVvLU2F());
						if (cycle.Windows.Any((ImplicitContinuationCatalog.Window w) => w.MEUuZpasecd() && w.Effect.StartsWith("weakness", StringComparison.Ordinal) && CS_0024_003C_003E8__locals3.Ekjuh9x86Bq <= w.BjduZR6jWPa()))
						{
							lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, valueOrDefault3, tuple.Item1.E7RuUfi7sG6(), tuple.Item1.PR4umyUGuao(), tuple.Item2, CS_0024_003C_003E8__locals3.Ekjuh9x86Bq));
						}
					}
				}
				goto IL_0448;
			}
			if (tuple.Item2 != 2625 || !cycle.RjyumAITCYQ())
			{
				mHoHJ9tR8jk.Remove(tuple);
			}
			continue;
			IL_0448:
			G1xHJP97L8M(tuple, cycle, P_2: true);
		}
	}

	private void KPcHJol4vy1(BuffAffect P_0, int P_1)
	{
		if (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpLeft > 0)
		{
			XQrHJ6K2j63(new Pet(P_0.Id, P_0.Index), P_0.HpVar.HpLeft, (P_0.HpVar.HpV < 0) ? new int?(P_1) : ((int?)null), P_1, P_0);
		}
		if (dCIHdKHiPKW.TryGetValue(new Pet(P_0.Id, P_0.Index), out var value))
		{
			ApplyObservedStageChanges(value, P_0.ProVars);
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			KPcHJol4vy1(other, P_1);
		}
	}

	private void WiVHJMxfq8u(Pet P_0)
	{
		(Pet, uint) key = default((Pet, uint));
		DueInduction value = default(DueInduction);
		KeyValuePair<(Pet, uint), DueInduction>[] array = sZKHJAmorZs.ToArray();
		foreach (KeyValuePair<(Pet, uint), DueInduction> keyValuePair in array)
		{
			keyValuePair.Deconstruct(out key, out value);
			(Pet, uint) tuple = key;
			DueInduction dueInduction = value;
			if (!dueInduction.NuLuwoNFk7Y().HasValue && (tuple.Item1 == P_0 || dueInduction.Target == P_0))
			{
				Dictionary<(Pet, uint), DueInduction> dictionary = sZKHJAmorZs;
				(Pet, uint) key2 = tuple;
				value = dueInduction;
				value.y7NuwMiKsPh(MJTHdyaO4Qq);
				dictionary[key2] = value;
			}
		}
	}

	internal void LVdHJS8Ypny(FightResult P_0, BattleState P_1, IEnumerable<SkillCastEvent> P_2, ContinuationMechanics? continuations = null)
	{
		if (P_0.Round != jj1HdVNt0Do)
		{
			return;
		}
		using (IEnumerator<SkillCastEvent> enumerator = P_2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				CallbackScope68_0 CS_0024_003C_003E8__locals26 = new CallbackScope68_0();
				CS_0024_003C_003E8__locals26.eQvuhs2n44H = this;
				CS_0024_003C_003E8__locals26.sVNuhps61OJ = enumerator.Current;
				if (CS_0024_003C_003E8__locals26.sVNuhps61OJ.SkillType != 1 || CS_0024_003C_003E8__locals26.sVNuhps61OJ.SkillId == 0)
				{
					continue;
				}
				FightSettlementContext wCHHdu4c5Ur = WCHHdu4c5Ur;
				if (wCHHdu4c5Ur != null && !wCHHdu4c5Ur.xrRgUqoOviR(CS_0024_003C_003E8__locals26.sVNuhps61OJ.Order, CS_0024_003C_003E8__locals26.sVNuhps61OJ.CasterUin, CS_0024_003C_003E8__locals26.sVNuhps61OJ.CasterIndex, CS_0024_003C_003E8__locals26.sVNuhps61OJ.SkillId))
				{
					continue;
				}
				Pet pet = new Pet(CS_0024_003C_003E8__locals26.sVNuhps61OJ.CasterUin, CS_0024_003C_003E8__locals26.sVNuhps61OJ.CasterIndex);
				if (bMpHJ1J4mtw.ContainsKey(pet))
				{
					continue;
				}
				bool P_3;
				int? num = BCAHJQtceVH(CS_0024_003C_003E8__locals26.sVNuhps61OJ, P_1, out P_3);
				if (P_3 || num > 0)
				{
					continue;
				}
				IEnumerable<GuardState> enumerable = BattleState.Find((pet.E7RuUfi7sG6() == P_1.MyUin) ? P_1.MySpirits : P_1.RivalSpirits, pet.PR4umyUGuao())?.Guards;
				if (!uulHdYHZ3Y2.TryGetValue((CS_0024_003C_003E8__locals26.sVNuhps61OJ.Order, pet, CS_0024_003C_003E8__locals26.sVNuhps61OJ.SkillId), out var value))
				{
					if (CS_0024_003C_003E8__locals26.sVNuhps61OJ.ImplicitContinuation || CS_0024_003C_003E8__locals26.sVNuhps61OJ.IsImplicitExpiry || CS_0024_003C_003E8__locals26.sVNuhps61OJ.SuppressContinuationCast || ImplicitContinuationCatalog.JGaHDTjZE9m(CS_0024_003C_003E8__locals26.sVNuhps61OJ) || (!CS_0024_003C_003E8__locals26.sVNuhps61OJ.ImplicitPhase.HasValue && enumerable != null && enumerable.Any((GuardState g) => g.SkillId == CS_0024_003C_003E8__locals26.sVNuhps61OJ.SkillId && g.ElapsedTurns > 0 && g.StartedAtRound != 0 && g.StartedAtRound < CS_0024_003C_003E8__locals26.eQvuhs2n44H.jj1HdVNt0Do)))
					{
						continue;
					}
				}
				else if (value.FUNutVCsVRU() && !eerHJNWXxPL(value, CS_0024_003C_003E8__locals26.sVNuhps61OJ, enumerable))
				{
					continue;
				}
				bMpHJ1J4mtw[pet] = (CS_0024_003C_003E8__locals26.sVNuhps61OJ.SkillId, bMpHJ1J4mtw.Count + 1);
				uint skillId = CS_0024_003C_003E8__locals26.sVNuhps61OJ.SkillId;
				bool flag = ((skillId == 2591 || skillId == 3666) ? true : false);
				if (!flag || !mHoHJ9tR8jk.TryGetValue((pet, CS_0024_003C_003E8__locals26.sVNuhps61OJ.SkillId), out var value2) || value2.nsIumVvLU2F() == P_0.Round)
				{
					IC5HJfykw7y[(pet, CS_0024_003C_003E8__locals26.sVNuhps61OJ.SkillId)] = P_0.Round;
				}
				iEdHJzfaVkf[pet] = CS_0024_003C_003E8__locals26.sVNuhps61OJ.Order;
			}
		}
		KeyValuePair<(Pet, uint), DueInduction>[] array = sZKHJAmorZs.ToArray();
		foreach (KeyValuePair<(Pet, uint), DueInduction> keyValuePair in array)
		{
			KeyValuePair<(Pet, uint), DueInduction> keyValuePair2 = keyValuePair;
			var (tuple2, dueInduction2) = keyValuePair2;
			if (dueInduction2.NuLuwoNFk7Y().HasValue)
			{
				sZKHJAmorZs.Remove(tuple2);
			}
			if (zTEHd0lsHK8.Contains(tuple2) || !bMpHJ1J4mtw.TryGetValue(dueInduction2.Target, out var value3) || (value3.Item1 != dueInduction2.Tl5uwgCAjmd() && !dueInduction2.AmquwPpXaCc()) || (!dueInduction2.AmquwPpXaCc() && bMpHJ1J4mtw.GetValueOrDefault(tuple2.Item1).Item1 == tuple2.Item2))
			{
				continue;
			}
			int valueOrDefault = iEdHJzfaVkf.GetValueOrDefault(dueInduction2.Target);
			int? num3 = dueInduction2.NuLuwoNFk7Y();
			if (num3.HasValue)
			{
				int valueOrDefault2 = num3.GetValueOrDefault();
				if (valueOrDefault > valueOrDefault2)
				{
					continue;
				}
			}
			if (!dueInduction2.NuLuwoNFk7Y().HasValue && P_0.CombatResInfo == null && !bMpHJ1J4mtw.ContainsKey(tuple2.Item1))
			{
				continue;
			}
			int num4 = iEdHJzfaVkf.GetValueOrDefault(tuple2.Item1);
			num3 = dueInduction2.NuLuwoNFk7Y();
			if (num3.HasValue)
			{
				int valueOrDefault3 = num3.GetValueOrDefault();
				if (num4 > valueOrDefault3)
				{
					num4 = 0;
				}
			}
			ContinuationEffectNotice continuationEffectNotice = new ContinuationEffectNotice(jj1HdVNt0Do, Math.Max(valueOrDefault, num4), tuple2.Item1.E7RuUfi7sG6(), tuple2.Item1.PR4umyUGuao(), tuple2.Item2, dueInduction2.KGQuwEOCwa7());
			continuationEffectNotice.Bvwg2c556Tk(valueOrDefault > num4);
			ContinuationEffectNotice continuationEffectNotice2 = continuationEffectNotice;
			FightSettlementContext wCHHdu4c5Ur2 = WCHHdu4c5Ur;
			if (wCHHdu4c5Ur2 == null || wCHHdu4c5Ur2.KI5gUvN5i5W(continuationEffectNotice2))
			{
				lcWHd3NQSMB.Add(continuationEffectNotice2);
				zTEHd0lsHK8.Add(tuple2);
				if (tuple2.Item2 == 3350 && dueInduction2.Tl5uwgCAjmd() == 2797 && value3.Item1 == dueInduction2.Tl5uwgCAjmd())
				{
					continuations?.LPKgtBuHVyh(jj1HdVNt0Do, dueInduction2.Target.E7RuUfi7sG6(), dueInduction2.Target.PR4umyUGuao());
				}
			}
		}
		MJTHdyaO4Qq = 0;
	}

	private void a9eHJx8uyUq(Pet P_0)
	{
		CallbackScope69_0 CS_0024_003C_003E8__locals3 = new CallbackScope69_0();
		CS_0024_003C_003E8__locals3.YKQuhAITfDc = P_0;
		if (wJBHdM9VhIT.Count != 0)
		{
			wJBHdM9VhIT.Remove(CS_0024_003C_003E8__locals3.YKQuhAITfDc);
			Pet[] array = wJBHdM9VhIT.Where(delegate(KeyValuePair<Pet, SeedDrain> pair)
			{
				KeyValuePair<Pet, SeedDrain> keyValuePair = pair;
				return keyValuePair.Value.Source == CS_0024_003C_003E8__locals3.YKQuhAITfDc;
			}).Select(delegate(KeyValuePair<Pet, SeedDrain> pair)
			{
				KeyValuePair<Pet, SeedDrain> keyValuePair = pair;
				return keyValuePair.Key;
			}).ToArray();
			foreach (Pet key in array)
			{
				wJBHdM9VhIT.Remove(key);
			}
		}
	}

	private void DS8HJcZtbkQ(BuffAffect P_0, int P_1, CombatModel P_2)
	{
		if (P_0.BuffId != 9 || wJBHdM9VhIT.Count == 0)
		{
			return;
		}
		Pet pet = new Pet(P_0.Id, P_0.Index);
		if (!wJBHdM9VhIT.TryGetValue(pet, out var value))
		{
			return;
		}
		if (P_0.IsRemove == 0 && jj1HdVNt0Do - value.IBnumxLXWM3() < 8)
		{
			if (jj1HdVNt0Do == value.ISwum5DlHRu() || !D5CHJuBwjRN(pet) || !D5CHJuBwjRN(value.Source))
			{
				return;
			}
			HpVar hpVar = P_0.HpVar;
			if ((object)hpVar == null || hpVar.HitTimes != 1 || hpVar.HpV >= 0)
			{
				return;
			}
			BuffAffect other = P_0.Other;
			if (other == null || other.BuffId != 9)
			{
				return;
			}
			hpVar = other.HpVar;
			if ((object)hpVar != null && hpVar.HitTimes == 1 && hpVar.HpV > 0 && other.Id == value.Source.E7RuUfi7sG6() && other.Index == value.Source.PR4umyUGuao())
			{
				SpiritState spiritState = BattleState.Find((pet.E7RuUfi7sG6() == P_2.MyUin) ? P_2.MySpirits : P_2.RivalSpirits, pet.PR4umyUGuao());
				if (spiritState != null && -P_0.HpVar.HpV == spiritState.MaxHp / 8 && other.HpVar.HpV == -P_0.HpVar.HpV)
				{
					int? p_ = ((value.ISwum5DlHRu() + 1 != jj1HdVNt0Do) ? ((int?)null) : (value.YZ8umOBrODF() + 1));
					Dictionary<Pet, SeedDrain> dictionary = wJBHdM9VhIT;
					Pet key = pet;
					SeedDrain seedDrain = value.J3uumP0jeZi();
					seedDrain.o5humLhVxqC(jj1HdVNt0Do);
					seedDrain.PUhumDHjWpJ(p_);
					dictionary[key] = seedDrain;
					List<ContinuationEffectNotice> list = lcWHd3NQSMB;
					ContinuationEffectNotice continuationEffectNotice = new ContinuationEffectNotice(jj1HdVNt0Do, P_1, value.Source.E7RuUfi7sG6(), value.Source.PR4umyUGuao(), 345u, p_.GetValueOrDefault(), Permanent: false, IsGuard: false, IsExpiry: false, OnDeath: false, BroadcastContinuationKind.ConditionalSettlement);
					continuationEffectNotice.XNKg2bC1RMU(P_0);
					list.Add(continuationEffectNotice);
				}
			}
		}
		else
		{
			wJBHdM9VhIT.Remove(pet);
		}
	}

	private static void ApplyObservedStageChanges(SettlementObservationState observation, SpiritProps changes)
	{
		int[] deltas = { changes.Pa, changes.Pd, changes.Ma, changes.Md, changes.Ve, changes.Sp, changes.Dp, changes.Crit };
		for (int index = 0; index < deltas.Length; index++)
		{
			observation.VTZutpgEQNT[index] = Math.Clamp(observation.VTZutpgEQNT[index] + deltas[index], index == 5 ? -12 : -6, 6);
		}
	}

	private static bool JkyHJ5oNDD6(AttackResInfo P_0, Pet P_1, int P_2)
	{
		bool flag = false;
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			if (attackAffect.Id == P_1.E7RuUfi7sG6() && attackAffect.Index == P_1.PR4umyUGuao() && attackAffect.HpVar.HitTimes != 0)
			{
				if (flag && attackAffect.HpVar.HpV == P_2 && attackAffect.HpVar.HpLeft == 1 + P_2)
				{
					return true;
				}
				HpVar hpVar = attackAffect.HpVar;
				flag = (object)hpVar != null && hpVar.HpV < 0 && hpVar.HpLeft == 1;
			}
		}
		return false;
	}

	private bool D8DHJLYQl38(Pet P_0, byte P_1)
	{
		if (P_1 == 0)
		{
			return false;
		}
		byte? b = dCIHdKHiPKW.GetValueOrDefault(P_0)?.FBWutNGfuRt;
		byte? b2 = b;
		if (b2.HasValue)
		{
			byte valueOrDefault = b2.GetValueOrDefault();
			int num = ((valueOrDefault != 0) ? valueOrDefault : 100);
			if (P_1 < num)
			{
				return Math.Abs(10 * P_1 - num) < 10;
			}
			return false;
		}
		if (IccHdI21hY0 && jj1HdVNt0Do == 1 && DxmHdiOpVBY.Count == 1)
		{
			return P_1 == 10;
		}
		return false;
	}

	private static bool gOYHJ8Oe05H(AttackResInfo P_0)
	{
		CallbackScope74_0 CS_0024_003C_003E8__locals7 = new CallbackScope74_0();
		CS_0024_003C_003E8__locals7.gZWuhzwmDaO = P_0;
		if (!CS_0024_003C_003E8__locals7.gZWuhzwmDaO.IsMiss)
		{
			return CS_0024_003C_003E8__locals7.gZWuhzwmDaO.AttackAffects.Any(delegate(AttackAffect f)
			{
				while (true)
				{
					if (f.Id != CS_0024_003C_003E8__locals7.gZWuhzwmDaO.OffenseId)
					{
						goto IL_002b;
					}
					goto IL_0074;
					IL_002b:
					if (f.Id != CS_0024_003C_003E8__locals7.gZWuhzwmDaO.DefenseId || f.Index != CS_0024_003C_003E8__locals7.gZWuhzwmDaO.DefenseIndex)
					{
						return false;
					}
					goto IL_00fb;
					IL_0074:
					int num;
					if (f.Index == CS_0024_003C_003E8__locals7.gZWuhzwmDaO.OffenseIndex)
					{
						if (f.ProVars.Dp == -1 || f.ProVars.Ve == -1)
						{
							break;
						}
						if (f.BuffVars.Any((BuffInfo b) => b.BuffType == 2))
						{
							num = 12;
							goto IL_012a;
						}
					}
					goto IL_002b;
					IL_00fb:
					if (f.ProVars.Pa == 0)
					{
						goto IL_0117;
					}
					num = 3;
					goto IL_012a;
					IL_0117:
					return f.ProVars.Ma != 0;
					IL_012a:
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 1:
							break;
						case 2:
							goto IL_002b;
						default:
							goto IL_0074;
						case 4:
							goto IL_00fb;
						case 5:
							goto IL_0117;
						case 3:
							return true;
						case 993:
							continue;
						case 12:
							goto end_IL_0009;
						}
						break;
					}
					continue;
					end_IL_0009:
					break;
				}
				return true;
			});
		}
		return false;
	}

	private bool IsWindowActivated(ImplicitContinuationCatalog.Window window, AttackResInfo attack, Pet source, Pet target, CombatModel model, CombatCatalog? catalog, GuardFormulaObserver? guardFormula = null)
	{
		if (attack.IsMiss && window.K6buZ2HK8y7() != ImplicitContinuationCatalog.ActivationCondition.Always && !window.T2HuZzXT2U6())
		{
			return false;
		}
		SpiritState sourceSpirit = BattleState.Find(source.E7RuUfi7sG6() == model.MyUin ? model.MySpirits : model.RivalSpirits, source.PR4umyUGuao());
		SpiritState targetSpirit = BattleState.Find(target.E7RuUfi7sG6() == model.MyUin ? model.MySpirits : model.RivalSpirits, target.PR4umyUGuao());
		CombatSpirit targetSpecies = targetSpirit != null ? catalog?.Spirit(targetSpirit.Id) : null;
		switch (window.K6buZ2HK8y7())
		{
		case ImplicitContinuationCatalog.ActivationCondition.ExtraPp:
		{
			if (attack.OtherUsePp == 0) return false;
			SettlementObservationState observation = dCIHdKHiPKW.GetValueOrDefault(target);
			return observation != null && !observation.oLout9h1G1Q && (attack.SkillId != 2398 || aDYHdlvWMa7 == 17);
		}
		case ImplicitContinuationCatalog.ActivationCondition.NegativeImmune:
			return attack.OtherImdebuff == 1;
		case ImplicitContinuationCatalog.ActivationCondition.OwnNegativeGuard:
			return attack.MyImdebuff == 1 && CkPHJeKcC6x(source, attack);
		case ImplicitContinuationCatalog.ActivationCondition.DawnFlowOpening:
			return ImplicitContinuationCatalog.uJeHD9qdSCR(attack);
		case ImplicitContinuationCatalog.ActivationCondition.PuppetMaskOpening:
			return (attack != null && attack.Weather == 15 && attack.SkillBgFlag == 4)
				|| attack.AttackAffects.Any(effect => effect.Id == source.E7RuUfi7sG6() && effect.Index == source.PR4umyUGuao()
					&& effect.HpVar is not null && effect.HpVar.HitTimes > 0 && effect.HpVar.HpV > 0);
		case ImplicitContinuationCatalog.ActivationCondition.FirePpPair:
		{
			if (attack.MyUsePp == 0 || attack.OtherUsePp == 0 || !D5CHJuBwjRN(target)) return false;
			SettlementObservationState sourceObservation = dCIHdKHiPKW.GetValueOrDefault(source);
			if (sourceObservation == null || !sourceObservation.oLout9h1G1Q) return true;
			SettlementObservationState targetObservation = dCIHdKHiPKW.GetValueOrDefault(target);
			return targetObservation == null || !targetObservation.oLout9h1G1Q || (aDYHdlvWMa7 == 0 && attack.Weather == 0);
		}
		case ImplicitContinuationCatalog.ActivationCondition.BloodMoon:
			return (attack.Weather != 0 ? attack.Weather : aDYHdlvWMa7) == 13;
		case ImplicitContinuationCatalog.ActivationCondition.FearImmuneRefund:
			return (attack.OtherImbuff == 8191 || (attack.OtherImbuff & 0x8080) != 0
				|| attack.AttackAffects.Any(effect => effect.Id == target.E7RuUfi7sG6() && effect.Index == target.PR4umyUGuao()
					&& effect.ImmunityVars.Any(immunity => immunity.TypeId == 8)))
				&& !attack.AttackAffects.Any(effect => effect.Id == target.E7RuUfi7sG6() && effect.Index == target.PR4umyUGuao()
					&& effect.BuffVars.Any(buff => buff is not null && buff.Id == 8 && buff.BuffType == 1));
		case ImplicitContinuationCatalog.ActivationCondition.Lightning:
			return (attack.Weather != 0 ? attack.Weather : aDYHdlvWMa7) == 4;
		case ImplicitContinuationCatalog.ActivationCondition.ArmorShieldOpening:
			return attack.MyProxy > 0 && attack.AttackAffects.Any(effect => effect.Id == source.E7RuUfi7sG6() && effect.HasAllHp
				&& effect.AllSpiritsHp.Take(6).Where((hp, index) =>
				{
					if (hp != 1 || index + 1 == source.PR4umyUGuao()) return false;
					SettlementObservationState observation = dCIHdKHiPKW.GetValueOrDefault(new Pet(source.E7RuUfi7sG6(), (byte)(index + 1)));
					return observation != null && observation.W9nutQvFVRE > 1 && (observation.W9nutQvFVRE - 1) * 3 / 2 == attack.MyProxy;
				}).Any());
		case ImplicitContinuationCatalog.ActivationCondition.OwnStageLock:
		{
			if (attack.SkillType != 1 || attack.MyIntensify != byte.MaxValue) return false;
			byte? previous = dCIHdKHiPKW.GetValueOrDefault(source)?.dtout2hoZO3;
			return (previous.HasValue && previous.Value < byte.MaxValue) || gOYHJ8Oe05H(attack);
		}
		case ImplicitContinuationCatalog.ActivationCondition.PotionHealingReduction:
			return D8DHJLYQl38(window.MEUuZpasecd() ? target : source, window.MEUuZpasecd() ? attack.OtherDetreat : attack.MyDetreat);
		case ImplicitContinuationCatalog.ActivationCondition.KaliArgumentOpening:
			return attack != null && attack.SkillType == 1 && !attack.IsMiss && D5CHJuBwjRN(target);
		case ImplicitContinuationCatalog.ActivationCondition.FirePowerBoost:
			return sourceSpirit != null && sourceSpirit.Id == 2949 && !sourceSpirit.SkillIds.Contains((ushort)2690)
				&& (sourceSpirit.SkillIds.All(id => id != 0)
					|| attack.AttackAffects.Any(effect => effect.Id == source.E7RuUfi7sG6() && effect.Index == source.PR4umyUGuao()
						&& effect.HpVar is not null && effect.HpVar.HitTimes > 0 && effect.HpVar.HpV > 0));
		case ImplicitContinuationCatalog.ActivationCondition.NoPriorDamageReduction:
			return !p9RHdL9dcSk.Contains(source) && attack.OtherDetreat > 0 && attack.OtherDetreat < 100;
		case ImplicitContinuationCatalog.ActivationCondition.DragonHorseOpening:
			return attack != null && attack.Weather == 10 && attack.SkillBgFlag == 6 && (attack.MyImbuff & 0x8000) != 0
				&& attack.AttackAffects.Any(effect => effect.Id == source.E7RuUfi7sG6() && effect.Index == source.PR4umyUGuao()
					&& effect.HpVar is not null && effect.HpVar.HitTimes > 0 && effect.HpVar.HpV > 0);
		case ImplicitContinuationCatalog.ActivationCondition.ShirleyFogWeakness:
			return IccHdI21hY0 && sourceSpirit != null && sourceSpirit.Id == 2930 && D5CHJuBwjRN(target)
				&& !mHoHJ9tR8jk.ContainsKey((source, 2622u)) && !kVNHJFrjw8h(attack.MyImbuff, attack.MyImdebuff)
				&& ((attack.OtherImbuff & 0x9000) != 0
					|| attack.AttackAffects.Any(effect => effect.Id == target.E7RuUfi7sG6() && effect.Index == target.PR4umyUGuao()
						&& effect.ImmunityVars.Any(immunity => immunity.ImmunityType == 2 && immunity.TypeId == 13)))
				&& attack.AttackAffects.Any(effect => effect.Id == target.E7RuUfi7sG6() && effect.Index == target.PR4umyUGuao()
					&& effect.HpVar is not null && effect.HpVar.HitTimes > 0 && effect.HpVar.HpV < 0)
				&& !attack.AttackAffects.Any(effect => effect.Id == target.E7RuUfi7sG6() && effect.Index == target.PR4umyUGuao()
					&& effect.BuffVars.Any(buff => buff.Id == 13 && buff.BuffType is 1 or 2));
		case ImplicitContinuationCatalog.ActivationCondition.MagicAboveTwo:
		{
			SettlementObservationState observation = dCIHdKHiPKW.GetValueOrDefault(source);
			return observation != null && observation.VTZutpgEQNT[2] > 2;
		}
		case ImplicitContinuationCatalog.ActivationCondition.DemonShieldDefense:
			return ImplicitContinuationCatalog.iw1HDh6SkMv(attack, 3);
		case ImplicitContinuationCatalog.ActivationCondition.HealingDrops25:
		{
			byte? previous = dCIHdKHiPKW.GetValueOrDefault(target)?.FBWutNGfuRt;
			if (!previous.HasValue)
			{
				return IccHdI21hY0 && jj1HdVNt0Do == 1 && DxmHdiOpVBY.Count == 1 && source.E7RuUfi7sG6() == model.MyUin
					&& D5CHJuBwjRN(target) && attack != null && attack.SkillType == 1 && attack.OtherDetreat == 75
					&& model.GetActionRequestTracker().HasMatchingAck(jj1HdVNt0Do, source.PR4umyUGuao(), attack.SkillId)
					&& ImplicitContinuationCatalog.R9nHDm9Mgi4(attack);
			}
			int previousRate = previous.Value == 0 ? 100 : previous.Value;
			return attack.OtherDetreat > 0 && attack.OtherDetreat < previousRate && Math.Abs(4 * attack.OtherDetreat - 3 * previousRate) <= 3;
		}
		case ImplicitContinuationCatalog.ActivationCondition.SuperEffectiveHit:
			return NOvHd5X5Ktv.Contains(source);
		case ImplicitContinuationCatalog.ActivationCondition.GodTarget:
			return targetSpecies != null && targetSpecies.Features.Any(AttrChart.IsGod);
		case ImplicitContinuationCatalog.ActivationCondition.AfterTargetAction:
			return B55HdDCcydT.ContainsKey(target.E7RuUfi7sG6());
		case ImplicitContinuationCatalog.ActivationCondition.LowerCurrentHp:
			return target.E7RuUfi7sG6() != source.E7RuUfi7sG6() && D5CHJuBwjRN(source) && D5CHJuBwjRN(target)
				&& dCIHdKHiPKW[source].W9nutQvFVRE < dCIHdKHiPKW[target].W9nutQvFVRE;
		case ImplicitContinuationCatalog.ActivationCondition.ShirleyFogReduction:
			return sourceSpirit != null && sourceSpirit.Id == 2930 && D5CHJuBwjRN(target)
				&& mHoHJ9tR8jk.ContainsKey((source, 2622u)) && kVNHJFrjw8h(attack.MyImbuff, attack.MyImdebuff)
				&& targetSpirit != null && targetSpirit.MaxHp > 0
				&& YKTHJn21iOl(attack, target, targetSpirit.MaxHp, !RecordPolicy.IsPlayer(model.CombatType, model.RivalUin) && target.E7RuUfi7sG6() == model.RivalUin);
		case ImplicitContinuationCatalog.ActivationCondition.PreviousPower:
			return CKNHdOh5ukK.TryGetValue(target, out uint previousSkill) && catalog?.Skill(previousSkill)?.DamageType is 1 or 2;
		case ImplicitContinuationCatalog.ActivationCondition.LionStageLock:
			return attack.OtherIntensify == byte.MaxValue && ((sourceSpirit != null && sourceSpirit.NextPiJiaUnconditional) || V35HJDhE009(attack, model));
		case ImplicitContinuationCatalog.ActivationCondition.PurpleBarrierExtraPp:
			return guardFormula != null && guardFormula.Resolve(source.E7RuUfi7sG6(), source.PR4umyUGuao(), attack.SkillId) == 0;
		case ImplicitContinuationCatalog.ActivationCondition.CharmedTargetReduction:
			return attack.OtherDetreat == 75 || (targetSpirit != null && targetSpirit.Charmed && targetSpirit.HealingRate.HasValue
				&& targetSpirit.HealingRate.Value > 0 && attack.OtherDetreat > 0 && attack.OtherDetreat < targetSpirit.HealingRate);
		case ImplicitContinuationCatalog.ActivationCondition.FreezeImmune:
			return Ct9HJ4s5s0m(attack, target);
		case ImplicitContinuationCatalog.ActivationCondition.A101Overdrive:
			return sourceSpirit != null && sourceSpirit.Id == 2930;
		case ImplicitContinuationCatalog.ActivationCondition.FireWeakening:
			return sourceSpirit != null && sourceSpirit.Id == 2949 && sourceSpirit.RuinQi > 0 && target.E7RuUfi7sG6() != source.E7RuUfi7sG6();
		case ImplicitContinuationCatalog.ActivationCondition.LowerAfterRecovery:
			return target.E7RuUfi7sG6() != source.E7RuUfi7sG6() && D5CHJuBwjRN(target) && cDaHJdMpKhu(attack, source, target, sourceSpirit?.MaxHp ?? 0);
		case ImplicitContinuationCatalog.ActivationCondition.ResistedPower:
		{
			if (attack.SkillType != 1 || target.E7RuUfi7sG6() == source.E7RuUfi7sG6()) return false;
			AttackAffect effect = attack.AttackAffects.FirstOrDefault(effect => effect.Id == target.E7RuUfi7sG6()
				&& effect.Index == target.PR4umyUGuao() && !effect.IsPp && effect.HpVar.HitTimes > 0);
			return effect != null && effect.HpVar is not null && effect.HpVar.HpV < 0 && effect.RestrainType is -3 or -2;
		}
		case ImplicitContinuationCatalog.ActivationCondition.Rate70:
			return attack.OtherDetreat == 70;
		case ImplicitContinuationCatalog.ActivationCondition.NegativeTarget:
			return dCIHdKHiPKW.GetValueOrDefault(target)?.VTZutpgEQNT.Any(stage => stage < 0) ?? false;
		case ImplicitContinuationCatalog.ActivationCondition.RhythmExtraPp:
			return target.E7RuUfi7sG6() != source.E7RuUfi7sG6() && attack != null && attack.IsHurt && attack.OtherUsePp != 0;
		case ImplicitContinuationCatalog.ActivationCondition.Rose:
			return sourceSpirit != null && sourceSpirit.Id == 2379 && IccHdI21hY0 && !LegHdrcF4b3.Contains(source);
		case ImplicitContinuationCatalog.ActivationCondition.OwnGuard:
			return (attack.MyImbuff & 0x8000) != 0;
		case ImplicitContinuationCatalog.ActivationCondition.Hit:
		case ImplicitContinuationCatalog.ActivationCondition.Always:
		{
			if (attack.SkillId != 2436 || attack.OtherDetreat == 65) return true;
			SpiritState spirit = BattleState.Find(target.E7RuUfi7sG6() == model.MyUin ? model.MySpirits : model.RivalSpirits, target.PR4umyUGuao());
			return spirit != null && spirit.TalentDisplayMarks.Values.Any(mark => mark.Key == "ileana_lock" && mark.Count == null);
		}
		default:
			return false;
		}
	}

	private bool V35HJDhE009(AttackResInfo P_0, CombatModel P_1)
	{
		CallbackScope76_0 CS_0024_003C_003E8__locals12 = new CallbackScope76_0();
		CS_0024_003C_003E8__locals12.N7SuXLcuu6L = P_0;
		CS_0024_003C_003E8__locals12.mmsuXD245in = this;
		CS_0024_003C_003E8__locals12.jNKuX8x3UF2 = P_1.State.SideOf(CS_0024_003C_003E8__locals12.N7SuXLcuu6L.OffenseId);
		if (CS_0024_003C_003E8__locals12.jNKuX8x3UF2 != null)
		{
			CS_0024_003C_003E8__locals12.OcauXOF9Mwu = CS_0024_003C_003E8__locals12.N7SuXLcuu6L.AttackAffects.LastOrDefault((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals12.N7SuXLcuu6L.OffenseId && f.HasAllHp)?.AllSpiritsHp;
			if (CS_0024_003C_003E8__locals12.HSsuX5YpPCR(CS_0024_003C_003E8__locals12.N7SuXLcuu6L.OffenseIndex - 1))
			{
				return CS_0024_003C_003E8__locals12.HSsuX5YpPCR(CS_0024_003C_003E8__locals12.N7SuXLcuu6L.OffenseIndex + 1);
			}
			return false;
		}
		return false;
	}

	private bool gPUHJJl4BOv(AttackResInfo P_0)
	{
		CallbackScope77_0 CS_0024_003C_003E8__locals18 = new CallbackScope77_0();
		CS_0024_003C_003E8__locals18.IZ4uXdAS6Jm = P_0;
		bool result;
		if (CS_0024_003C_003E8__locals18.IZ4uXdAS6Jm != null && CS_0024_003C_003E8__locals18.IZ4uXdAS6Jm.SkillId == 2321 && CS_0024_003C_003E8__locals18.IZ4uXdAS6Jm.SkillType == 1 && CS_0024_003C_003E8__locals18.IZ4uXdAS6Jm.IsHurt && !CS_0024_003C_003E8__locals18.IZ4uXdAS6Jm.IsMiss && CS_0024_003C_003E8__locals18.IZ4uXdAS6Jm.OffenseId != CS_0024_003C_003E8__locals18.IZ4uXdAS6Jm.DefenseId)
		{
			foreach (AttackAffect item in CS_0024_003C_003E8__locals18.IZ4uXdAS6Jm.AttackAffects.Where((AttackAffect e) => e.Id == CS_0024_003C_003E8__locals18.IZ4uXdAS6Jm.DefenseId && e.HasAllHp))
			{
				CallbackScope77_1 CS_0024_003C_003E8__locals21 = new CallbackScope77_1();
				CS_0024_003C_003E8__locals21.YEguXiv06x4 = CS_0024_003C_003E8__locals18;
				CS_0024_003C_003E8__locals21.jIruXetfiGm = 0;
				int num = 0;
				while (true)
				{
					if (num < item.AllSpiritsHp.Count)
					{
						if (num + 1 != CS_0024_003C_003E8__locals21.YEguXiv06x4.IZ4uXdAS6Jm.DefenseIndex)
						{
							if (dCIHdKHiPKW.TryGetValue(new Pet(item.Id, (byte)(num + 1)), out var value))
							{
								CS_0024_003C_003E8__locals21.jIruXetfiGm += Math.Max(0, value.W9nutQvFVRE - item.AllSpiritsHp[num]);
							}
							else if (item.AllSpiritsHp[num] != 0)
							{
								result = false;
								break;
							}
						}
						num++;
						continue;
					}
					if (CS_0024_003C_003E8__locals21.jIruXetfiGm <= 0 || !CS_0024_003C_003E8__locals21.YEguXiv06x4.IZ4uXdAS6Jm.AttackAffects.Any((AttackAffect e) => e.Id == CS_0024_003C_003E8__locals21.YEguXiv06x4.IZ4uXdAS6Jm.OffenseId && e.Index == CS_0024_003C_003E8__locals21.YEguXiv06x4.IZ4uXdAS6Jm.OffenseIndex && e.HpVar.HitTimes > 0 && e.HpVar.HpV == CS_0024_003C_003E8__locals21.jIruXetfiGm))
					{
						goto IL_0277;
					}
					result = true;
					break;
				}
				goto IL_029d;
				IL_0277:;
			}
			return false;
		}
		return false;
		IL_029d:
		return result;
	}

	private bool cDaHJdMpKhu(AttackResInfo P_0, Pet P_1, Pet P_2, int P_3)
	{
		int num = dCIHdKHiPKW.GetValueOrDefault(P_2)?.W9nutQvFVRE ?? 0;
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			if (attackAffect.Id == P_2.E7RuUfi7sG6())
			{
				if (attackAffect.Index == P_2.PR4umyUGuao() && attackAffect.HpVar.HitTimes > 0)
				{
					num = attackAffect.HpVar.HpLeft;
				}
				if (attackAffect.HasAllHp && P_2.PR4umyUGuao() >= 1 && P_2.PR4umyUGuao() <= attackAffect.AllSpiritsHp.Count)
				{
					num = attackAffect.AllSpiritsHp[P_2.PR4umyUGuao() - 1];
				}
			}
			if (attackAffect.Id == P_1.E7RuUfi7sG6() && attackAffect.Index == P_1.PR4umyUGuao() && attackAffect.HpVar.HitTimes != 0)
			{
				HpVar hpVar = attackAffect.HpVar;
				if (hpVar.HpV > 0 || (!P_0.IsMiss && hpVar.HpV == 0 && hpVar.HpLeft == P_3 && P_3 > 0))
				{
					return hpVar.HpLeft < num;
				}
			}
		}
		return false;
	}

	private bool HasNegativeStageReversal(AttackResInfo attack, Pet pet)
	{
		if (attack.SkillType != 5 || attack.IsMiss || !dCIHdKHiPKW.TryGetValue(pet, out SettlementObservationState observation))
		{
			return false;
		}
		foreach (AttackAffect effect in attack.AttackAffects)
		{
			if (effect.Id != pet.E7RuUfi7sG6() || effect.Index != pet.PR4umyUGuao() || effect.IsPp) continue;
			SpiritProps changes = effect.ProVars;
			int[] deltas = { changes.Pa, changes.Pd, changes.Ma, changes.Md, changes.Ve, changes.Sp, changes.Dp };
			for (int index = 0; index < deltas.Length; index++)
			{
				int stage = observation.VTZutpgEQNT[index];
				if (stage < 0 && deltas[index] == Math.Min(6, -stage) - stage) return true;
			}
		}
		return false;
	}

	private static bool Ct9HJ4s5s0m(AttackResInfo P_0, Pet P_1)
	{
		CallbackScope80_0 CS_0024_003C_003E8__locals3 = new CallbackScope80_0();
		CS_0024_003C_003E8__locals3.P5EuX7ou3cO = P_1;
		IEnumerable<AttackAffect> source = P_0.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals3.P5EuX7ou3cO.E7RuUfi7sG6() && f.Index == CS_0024_003C_003E8__locals3.P5EuX7ou3cO.PR4umyUGuao());
		bool flag = source.Any((AttackAffect f) => f.ImmunityVars.Any((ImmunityInfo im) => im.TypeId == 4));
		if (P_0.SkillId != 2600)
		{
			return flag;
		}
		if (!source.Any((AttackAffect f) => f.BuffVars.Any((BuffInfo buff) => (object)buff != null && buff.Id == 4 && buff.BuffType == 1)))
		{
			if (!flag)
			{
				if (P_0.IsHurt)
				{
					return (P_0.OtherImbuff & 0x8008) != 0;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private bool CkPHJeKcC6x(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope81_0 CS_0024_003C_003E8__locals4 = new CallbackScope81_0();
		CS_0024_003C_003E8__locals4.tj2uXa8OQnk = P_0;
		if (!dCIHdKHiPKW.TryGetValue(CS_0024_003C_003E8__locals4.tj2uXa8OQnk, out var value))
		{
			return false;
		}
		SettlementObservationState settlementObservationState = new SettlementObservationState
		{
			VTZutpgEQNT = (int[])value.VTZutpgEQNT.Clone()
		};
		foreach (AttackAffect item in P_1.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals4.tj2uXa8OQnk.E7RuUfi7sG6() && f.Index == CS_0024_003C_003E8__locals4.tj2uXa8OQnk.PR4umyUGuao()))
		{
			ApplyObservedStageChanges(settlementObservationState, item.ProVars);
		}
		return settlementObservationState.VTZutpgEQNT.All((int v) => v >= 0);
	}

	private static bool k9YHJivacNr(ImplicitContinuationCatalog.Window P_0, AttackResInfo P_1)
	{
		if (P_0.acAuUEp9k0n())
		{
			if (!(P_0.Effect == "negative-immunity"))
			{
				return (P_1.MyImbuff & 0x8000) != 0;
			}
			return P_1.MyImdebuff == 1;
		}
		return false;
	}

	private static bool kVNHJFrjw8h(ushort P_0, byte P_1)
	{
		if ((P_0 & 0x8000) != 0)
		{
			return P_1 != 0;
		}
		return false;
	}

	private static bool q1mHJ7JZiGL(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 2622 && P_0.SkillType == 1 && !P_0.IsMiss)
		{
			byte superformType = P_0.SuperformType;
			if (superformType == 1 || superformType == 3)
			{
				return true;
			}
		}
		return false;
	}

	private bool YKTHJn21iOl(AttackResInfo P_0, Pet P_1, int P_2, bool P_3)
	{
		CallbackScope85_0 CS_0024_003C_003E8__locals15 = new CallbackScope85_0();
		CS_0024_003C_003E8__locals15.ldQuXI3cKaI = P_1;
		CS_0024_003C_003E8__locals15.BeSuXW6bQMc = P_0;
		AttackAffect[] array = CS_0024_003C_003E8__locals15.BeSuXW6bQMc.AttackAffects.Where(delegate(AttackAffect f)
		{
			if (f.Id == CS_0024_003C_003E8__locals15.ldQuXI3cKaI.E7RuUfi7sG6() && f.Index == CS_0024_003C_003E8__locals15.ldQuXI3cKaI.PR4umyUGuao() && !f.IsPp)
			{
				HpVar hpVar = f.HpVar;
				if ((object)hpVar != null && hpVar.HitTimes > 0)
				{
					return hpVar.HpV < 0;
				}
				return false;
			}
			return false;
		}).Take(2).ToArray();
		if (array.Length != 2)
		{
			return false;
		}
		AttackAffect attackAffect = CS_0024_003C_003E8__locals15.BeSuXW6bQMc.AttackAffects.FirstOrDefault(delegate(AttackAffect f)
		{
			if (f.Id == CS_0024_003C_003E8__locals15.BeSuXW6bQMc.OffenseId && f.Index == CS_0024_003C_003E8__locals15.BeSuXW6bQMc.OffenseIndex && !f.IsPp)
			{
				HpVar hpVar = f.HpVar;
				if ((object)hpVar != null && hpVar.HitTimes > 0)
				{
					return hpVar.HpV > 0;
				}
				return false;
			}
			return false;
		});
		if (attackAffect == null)
		{
			return false;
		}
		if (array[0].HpVar.HpV == -(P_2 * 15 / 100))
		{
			return true;
		}
		if (P_3 && P_2 * 15 / 100 > 100 && array[0].HpVar.HpV == -100 && attackAffect.HpVar.HpV == 100 && CS_0024_003C_003E8__locals15.BeSuXW6bQMc.AttackAffects.IndexOf(array[0]) < CS_0024_003C_003E8__locals15.BeSuXW6bQMc.AttackAffects.IndexOf(attackAffect) && CS_0024_003C_003E8__locals15.BeSuXW6bQMc.AttackAffects.IndexOf(attackAffect) < CS_0024_003C_003E8__locals15.BeSuXW6bQMc.AttackAffects.IndexOf(array[1]))
		{
			byte? b = dCIHdKHiPKW.GetValueOrDefault(CS_0024_003C_003E8__locals15.ldQuXI3cKaI)?.FBWutNGfuRt;
			if (b.HasValue)
			{
				byte valueOrDefault = b.GetValueOrDefault();
				if (CS_0024_003C_003E8__locals15.BeSuXW6bQMc.OtherDetreat > 0)
				{
					return Math.Abs(4 * CS_0024_003C_003E8__locals15.BeSuXW6bQMc.OtherDetreat - 3 * ((valueOrDefault == 0) ? 100 : valueOrDefault)) <= 3;
				}
			}
		}
		return false;
	}

	private static bool qraHJaQ9jyT(AttackResInfo P_0)
	{
		CallbackScope86_0 CS_0024_003C_003E8__locals20 = new CallbackScope86_0();
		CS_0024_003C_003E8__locals20.n3auXZ01029 = P_0;
		if (CS_0024_003C_003E8__locals20.n3auXZ01029 != null && CS_0024_003C_003E8__locals20.n3auXZ01029.SkillId == 3665 && CS_0024_003C_003E8__locals20.n3auXZ01029.SkillType == 1 && CS_0024_003C_003E8__locals20.n3auXZ01029.Weather == 0 && CS_0024_003C_003E8__locals20.n3auXZ01029.SkillBgFlag == 0 && !CS_0024_003C_003E8__locals20.n3auXZ01029.IsMiss && CS_0024_003C_003E8__locals20.n3auXZ01029.IsHurt && CS_0024_003C_003E8__locals20.n3auXZ01029.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals20.n3auXZ01029.OffenseId && f.Index == CS_0024_003C_003E8__locals20.n3auXZ01029.OffenseIndex && f.BuffVars.Any((BuffInfo b) => b.BuffType == 2)) && CS_0024_003C_003E8__locals20.n3auXZ01029.AttackAffects.Any(delegate(AttackAffect f)
		{
			if (f.Id == CS_0024_003C_003E8__locals20.n3auXZ01029.DefenseId && f.Index == CS_0024_003C_003E8__locals20.n3auXZ01029.DefenseIndex)
			{
				HpVar hpVar = f.HpVar;
				if ((object)hpVar != null && hpVar.HitTimes > 0)
				{
					return hpVar.HpV < 0;
				}
				return false;
			}
			return false;
		}) && CS_0024_003C_003E8__locals20.n3auXZ01029.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals20.n3auXZ01029.DefenseId && f.Index == CS_0024_003C_003E8__locals20.n3auXZ01029.DefenseIndex && f.IsPp))
		{
			return CS_0024_003C_003E8__locals20.n3auXZ01029.AttackAffects.Any(delegate(AttackAffect f)
			{
				if (f.Id == CS_0024_003C_003E8__locals20.n3auXZ01029.OffenseId && f.Index == CS_0024_003C_003E8__locals20.n3auXZ01029.OffenseIndex)
				{
					HpVar hpVar = f.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes > 0)
					{
						return hpVar.HpV > 0;
					}
					return false;
				}
				return false;
			});
		}
		return false;
	}

	private static bool XYwHJ3VK46S(uint P_0, ImplicitContinuationCatalog.Window P_1)
	{
		ImplicitContinuationCatalog.ActivationCondition activationCondition = P_1.K6buZ2HK8y7();
		bool flag = ((activationCondition == ImplicitContinuationCatalog.ActivationCondition.RhythmExtraPp || activationCondition == ImplicitContinuationCatalog.ActivationCondition.PurpleBarrierExtraPp) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			bool flag3 = P_1.K6buZ2HK8y7() == ImplicitContinuationCatalog.ActivationCondition.ExtraPp;
			if (flag3)
			{
				bool flag4 = ((P_0 == 1842 || P_0 == 2398) ? true : false);
				int num = (flag4 ? 1 : (ImplicitContinuationCatalog.LZqHD2L9Lr4(P_0) ? 1 : 0));
				flag3 = (byte)num != 0;
			}
			flag2 = flag3;
		}
		return flag2;
	}

	private static bool LAiHJVYstcs(AttackResInfo P_0, Pet P_1, Pet P_2)
	{
		if (P_0 != null && P_0.SkillType == 1 && P_0.IsHurt && !CombatModel.t4ggvr3bS3v(P_0))
		{
			if (P_0.OffenseId == P_1.E7RuUfi7sG6() && P_0.OffenseIndex == P_1.PR4umyUGuao() && P_0.DefenseId == P_2.E7RuUfi7sG6() && P_0.DefenseIndex == P_2.PR4umyUGuao() && P_0.OtherUsePp != 0)
			{
				return true;
			}
			if (P_0.OffenseId == P_2.E7RuUfi7sG6() && P_0.OffenseIndex == P_2.PR4umyUGuao() && P_0.DefenseId == P_1.E7RuUfi7sG6() && P_0.DefenseIndex == P_1.PR4umyUGuao())
			{
				return P_0.MyUsePp != 0;
			}
			return false;
		}
		return false;
	}

	internal bool tIhHJlR42Kf(uint P_0, int P_1, AttackResInfo P_2)
	{
		if (P_0 == jj1HdVNt0Do && uulHdYHZ3Y2.TryGetValue((P_1, new Pet(P_2.OffenseId, P_2.OffenseIndex), P_2.SkillId), out var value))
		{
			return value.FUNutVCsVRU();
		}
		return false;
	}

	internal bool KSpHJI6EQEe(uint P_0, int P_1, AttackResInfo P_2)
	{
		if (P_0 == jj1HdVNt0Do && uulHdYHZ3Y2.TryGetValue((P_1, new Pet(P_2.OffenseId, P_2.OffenseIndex), P_2.SkillId), out var value) && value.FUNutVCsVRU() && value.cfLutn0xs8u() > 0)
		{
			return !value.eF4utWvI7Ac();
		}
		return false;
	}

	internal bool AeCHJWdWyut(uint P_0, int P_1, AttackResInfo P_2)
	{
		if (P_0 == jj1HdVNt0Do && P_2.SkillType == 1 && uulHdYHZ3Y2.TryGetValue((P_1, new Pet(P_2.OffenseId, P_2.OffenseIndex), P_2.SkillId), out var value) && !value.FUNutVCsVRU())
		{
			return !value.eF4utWvI7Ac();
		}
		return false;
	}

	internal IEnumerable<ContinuationEffectNotice> JINHJq2HQ9G(uint P_0)
	{
		CallbackScope92_0 CS_0024_003C_003E8__locals2 = new CallbackScope92_0();
		CS_0024_003C_003E8__locals2.GlwuXmV7Zy3 = P_0;
		return lcWHd3NQSMB.Where((ContinuationEffectNotice n) => n.Round == CS_0024_003C_003E8__locals2.GlwuXmV7Zy3);
	}

	internal ContinuationEffectNotice[] oDxHJvhq3nk()
	{
		if (p3lHdbEYuQm.Count == 0)
		{
			return Array.Empty<ContinuationEffectNotice>();
		}
		ContinuationEffectNotice[] array = p3lHdbEYuQm.Values.Where((ContinuationEffectNotice n) => n.AWVg2oEK9sE()).ToArray();
		ContinuationEffectNotice[] array2 = array;
		foreach (ContinuationEffectNotice continuationEffectNotice in array2)
		{
			p3lHdbEYuQm.Remove((new Pet(continuationEffectNotice.OwnerUin, continuationEffectNotice.SourceIndex), continuationEffectNotice.SkillId));
		}
		return array;
	}

	internal ContinuationEffectNotice[] v6HHJBPk5EY(FightResult P_0, ContinuationEffectNotice[] P_1)
	{
		if (p3lHdbEYuQm.Count != 0 || P_1.Any((ContinuationEffectNotice n) => n.SkillId == 2152 || n.AWVg2oEK9sE()))
		{
			FightSettlementContext wCHHdu4c5Ur = WCHHdu4c5Ur;
			if (wCHHdu4c5Ur == null || !wCHHdu4c5Ur.ghFgUQqgkFF())
			{
				CombatResultInfo combatResInfo = P_0.CombatResInfo;
				if (combatResInfo == null || combatResInfo.Finished == 0)
				{
					List<ContinuationEffectNotice> list = new List<ContinuationEffectNotice>(P_1.Length);
					foreach (ContinuationEffectNotice continuationEffectNotice in P_1)
					{
						if (continuationEffectNotice.SkillId != 2152 && !continuationEffectNotice.AWVg2oEK9sE())
						{
							list.Add(continuationEffectNotice);
						}
						else
						{
							p3lHdbEYuQm[(new Pet(continuationEffectNotice.OwnerUin, continuationEffectNotice.SourceIndex), continuationEffectNotice.SkillId)] = continuationEffectNotice;
						}
					}
					KeyValuePair<(Pet, uint), ContinuationEffectNotice>[] array = p3lHdbEYuQm.ToArray();
					KeyValuePair<(Pet, uint), ContinuationEffectNotice>[] array2 = array;
					for (int num2 = 0; num2 < array2.Length; num2++)
					{
						KeyValuePair<(Pet, uint), ContinuationEffectNotice> keyValuePair = array2[num2];
						var (tuple2, continuationEffectNotice3) = keyValuePair;
						if (continuationEffectNotice3.AWVg2oEK9sE() || (mHoHJ9tR8jk.TryGetValue(tuple2, out var value) && value.nsIumVvLU2F() + continuationEffectNotice3.Phase == P_0.Round && D5CHJuBwjRN(tuple2.Item1) && D5CHJuBwjRN(value.Target)))
						{
							bool flag = bMpHJ1J4mtw.ContainsKey(tuple2.Item1);
							if (!flag && P_0.CombatResInfo == null)
							{
								Dictionary<(Pet, uint), ContinuationEffectNotice> dictionary = p3lHdbEYuQm;
								(Pet, uint) key = tuple2;
								ContinuationEffectNotice continuationEffectNotice4 = continuationEffectNotice3.Clone();
								continuationEffectNotice4.AfterOrder = 0;
								dictionary[key] = continuationEffectNotice4;
								continue;
							}
							int afterOrder = (continuationEffectNotice3.AWVg2oEK9sE() ? continuationEffectNotice3.AfterOrder : int.MaxValue);
							if (flag)
							{
								afterOrder = iEdHJzfaVkf.GetValueOrDefault(tuple2.Item1);
							}
							ContinuationEffectNotice continuationEffectNotice5 = continuationEffectNotice3.Clone();
							continuationEffectNotice5.AfterOrder = afterOrder;
							list.Add(continuationEffectNotice5);
						}
						p3lHdbEYuQm.Remove(tuple2);
					}
					return list.OrderBy((ContinuationEffectNotice n) => n.AfterOrder).ToArray();
				}
			}
			ContinuationEffectNotice[] array3 = oDxHJvhq3nk();
			p3lHdbEYuQm.Clear();
			if (array3.Length != 0)
			{
				ContinuationEffectNotice[] array4 = array3;
				int num3 = 0;
				ContinuationEffectNotice[] array5 = new ContinuationEffectNotice[array4.Length + P_1.Length];
				ReadOnlySpan<ContinuationEffectNotice> readOnlySpan = new ReadOnlySpan<ContinuationEffectNotice>(array4);
				readOnlySpan.CopyTo(new Span<ContinuationEffectNotice>(array5).Slice(num3, readOnlySpan.Length));
				num3 += readOnlySpan.Length;
				ReadOnlySpan<ContinuationEffectNotice> readOnlySpan2 = new ReadOnlySpan<ContinuationEffectNotice>(P_1);
				readOnlySpan2.CopyTo(new Span<ContinuationEffectNotice>(array5).Slice(num3, readOnlySpan2.Length));
				_ = num3 + readOnlySpan2.Length;
				return array5;
			}
			return P_1;
		}
		return P_1;
	}

	internal (int, uint)? pGFHJjaxNrS(AttackResInfo action)
	{
		if (fKgHd4scq9d.TryGetValue(action, out var value))
		{
			return value;
		}
		return null;
	}

	internal void ObserveRound(FightResult frame, CombatModel model, CombatCatalog? catalog, Func<AttackResInfo, bool>? priorContinuation = null, Func<AttackResInfo, int?>? flameLayersAt = null, IReadOnlySet<uint>? P_5 = null, Func<AttackResInfo, bool>? a101Primary = null, GuardFormulaObserver? guardFormula = null, SkillEffectEvidenceTracker? skillEvidence = null)
	{
		List<SpiritState>.Enumerator enumerator = default(List<SpiritState>.Enumerator);
		uint num = 0u;
		(Pet, uint) tuple = default((Pet, uint));
		Dictionary<string, int> dictionary = null;
		Dictionary<string, int> dictionary2 = null;
		Dictionary<string, int> dictionary3 = null;
		AttackResInfo attackResInfo = null;
		uint num2 = 0u;
		bool flag = false;
		(int, ushort, byte) value = default((int, ushort, byte));
		AttackResInfo attackResInfo2 = null;
		Dictionary<Pet, int> dictionary4 = null;
		Dictionary<Pet, (uint, int)> dictionary5 = null;
		Dictionary<(Pet, uint), (int, int, Pet, AttackResInfo)> dictionary6 = null;
		List<ContinuationEffectNotice> list = null;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		FightSettlementContext fightSettlementContext = null;
		bool flag7 = false;
		bool flag8 = false;
		KeyValuePair<(Pet, uint), Cycle> keyValuePair = default(KeyValuePair<(Pet, uint), Cycle>);
		(Pet, uint) key = default((Pet, uint));
		Cycle value2 = null;
		bool flag9 = false;
		bool flag10 = false;
		bool flag11 = false;
		bool flag12 = false;
		bool flag13 = false;
		bool flag14 = false;
		bool flag15 = false;
		bool flag16 = false;
		bool flag17 = false;
		bool flag18 = false;
		Readout readout = default(Readout);
		BroadcastContinuationKind broadcastContinuationKind = BroadcastContinuationKind.Unspecified;
		bool flag19 = false;
		CallbackScope96_8 _003C_003Ec__DisplayClass96_25 = null;
		bool flag20 = false;
		Cycle cycle = null;
		ImplicitContinuationCatalog.Window[] array = null;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		Readout value3 = default(Readout);
		SpiritState spiritState = null;
		SpiritState spiritState2 = null;
		ImplicitContinuationCatalog.Window[] array2 = null;
		bool flag21 = false;
		bool flag22 = false;
		bool flag23 = false;
		bool flag24 = false;
		(Pet, uint)[] array3 = null;
		SettlementObservationState value4 = null;
		(Pet, uint) tuple2 = default((Pet, uint));
		byte? b2 = null;
		int? num7 = null;
		(Pet, uint) value5 = default((Pet, uint));
		bool flag25 = false;
		bool flag26 = false;
		SettlementObservationState value6 = null;
		int num11 = 0;
		byte b3 = 0;
		(Pet, uint) value7 = default((Pet, uint));
		int num12 = 0;
		int num13 = 0;
		(Pet, uint) value8 = default((Pet, uint));
		uint num14 = 0u;
		(Pet, uint) value9 = default((Pet, uint));
		int num15 = 0;
		bool flag27 = false;
		int num16 = 0;
		bool flag28 = false;
		bool flag29 = false;
		bool flag30 = false;
		GuardState guardState = null;
		Readout readout2 = default(Readout);
		bool flag31 = false;
		int num17 = 0;
		SpiritState spiritState3 = null;
		GuardState guardState2 = null;
		bool flag32 = false;
		SpiritState spiritState4 = null;
		bool flag33 = false;
		GuardState guardState3 = null;
		(Pet, uint) tuple3 = default((Pet, uint));
		Cycle value10 = null;
		(Pet, uint) tuple4 = default((Pet, uint));
		Cycle cycle2 = null;
		ImplicitContinuationCatalog.Window[] array4 = null;
		bool flag34 = false;
		SpiritState spiritState5 = null;
		Cycle value11 = null;
		DueInduction value12 = default(DueInduction);
		string text = null;
		int num18 = 0;
		(uint, SpiritState)[] array5 = null;
		List<ContinuationEffectNotice>.Enumerator enumerator7 = default(List<ContinuationEffectNotice>.Enumerator);
		int num19 = 0;
		Dictionary<(Pet, uint), Cycle> dictionary7 = null;
		KeyValuePair<(Pet, uint), Cycle>[] array6 = null;
		int value13 = 0;
		bool flag35 = false;
		bool flag36 = false;
		bool flag37 = false;
		bool flag38 = false;
		uint num20 = 0u;
		Dictionary<Pet, (int, int, Pet, AttackResInfo)>.Enumerator enumerator10 = default(Dictionary<Pet, (int, int, Pet, AttackResInfo)>.Enumerator);
		uint num21 = 0u;
		SpiritState spiritState6 = null;
		Cycle value14 = null;
		CallbackScope96_17 _003C_003Ec__DisplayClass96_27 = null;
		(Pet, uint) tuple5 = default((Pet, uint));
		bool flag39 = false;
		GuardState guardState4 = null;
		Pet pet = default(Pet);
		(uint, List<SpiritState>, int)[] array7 = null;
		List<SpiritState> list2 = null;
		int num22 = 0;
		Pet pet2 = default(Pet);
		GuardState guardState5 = null;
		(Pet, uint) tuple6 = default((Pet, uint));
		Cycle cycle3 = null;
		int num23 = 0;
		uint num24 = 0u;
		(uint, int) tuple7 = default((uint, int));
		(uint, int) tuple8 = default((uint, int));
		int num25 = 0;
		bool flag40 = false;
		int num26 = 0;
		bool flag41 = false;
		bool flag42 = false;
		int num27 = 0;
		bool flag43 = false;
		GuardState guardState6 = null;
		ImplicitContinuationCatalog.Window window = null;
		int num28 = 0;
		(int, ushort, byte) tuple9 = default((int, ushort, byte));
		(int, ushort, byte) tuple10 = default((int, ushort, byte));
		int num29 = 0;
		(int, ushort, byte) value15 = default((int, ushort, byte));
		int num30 = 0;
		int num31 = 0;
		CallbackScope96_0 CS_0024_003C_003E8__locals774 = new CallbackScope96_0();
		CS_0024_003C_003E8__locals774.jgVuR0qj55e = model;
		CS_0024_003C_003E8__locals774.x7auREHDk8J = catalog;
		CS_0024_003C_003E8__locals774.WrmuRuBAPkL = this;
		CS_0024_003C_003E8__locals774.WjCuRGqV7K4 = priorContinuation;
		CS_0024_003C_003E8__locals774.foxuR6YbkgY = guardFormula;
		CS_0024_003C_003E8__locals774.G4juRSGawAH = P_5;
		fKgHd4scq9d.Clear();
		if (frame.Round < jj1HdVNt0Do)
		{
			return;
		}
		lcWHd3NQSMB.Clear();
		iEdHJzfaVkf.Clear();
		MJTHdyaO4Qq = 0;
		if (LN7HdPpr0Es.Count == 0)
		{
			IccHdI21hY0 = CS_0024_003C_003E8__locals774.jgVuR0qj55e.Round == 0 && frame.Round == 1;
			array7 = new(uint, List<SpiritState>, int)[2]
			{
				(CS_0024_003C_003E8__locals774.jgVuR0qj55e.MyUin, CS_0024_003C_003E8__locals774.jgVuR0qj55e.MySpirits, CS_0024_003C_003E8__locals774.jgVuR0qj55e.MyActiveIndex),
				(CS_0024_003C_003E8__locals774.jgVuR0qj55e.RivalUin, CS_0024_003C_003E8__locals774.jgVuR0qj55e.RivalSpirits, CS_0024_003C_003E8__locals774.jgVuR0qj55e.RivalActiveIndex)
			};
			for (int i = 0; i < array7.Length; i++)
			{
				List<SpiritState> list3;
				int num32;
				(num, list3, num32) = array7[i];
				LN7HdPpr0Es[num] = (byte)num32;
				foreach (SpiritState item5 in list3)
				{
					dCIHdKHiPKW[new Pet(num, (byte)item5.Index)] = new SettlementObservationState
					{
						W9nutQvFVRE = item5.Hp,
						oLout9h1G1Q = item5.ExtraPp,
						FBWutNGfuRt = item5.HealingRate,
						VTZutpgEQNT = (int[])item5.Stages.Clone(),
						bpwutsBnTka = (item5.PpKnown ? ((byte[])item5.Pps.Clone()) : Array.Empty<byte>())
					};
				}
			}
		}
		if (frame.Round > jj1HdVNt0Do)
		{
			using (HashSet<(Pet, uint)>.Enumerator enumerator14 = iFpHdJSA6hV.GetEnumerator())
			{
				while (enumerator14.MoveNext())
				{
					CallbackScope96_1 CS_0024_003C_003E8__locals782 = new CallbackScope96_1();
					CS_0024_003C_003E8__locals782.qB7uR5CNRvw = CS_0024_003C_003E8__locals774;
					key = enumerator14.Current;
					(CS_0024_003C_003E8__locals782.rdXuRriVL7p, _) = key;
					if (key.Item2 == 3909 && bMpHJ1J4mtw.Any<KeyValuePair<Pet, (uint, int)>>(delegate(KeyValuePair<Pet, (uint Skill, int Sequence)> opponent)
					{
						if (opponent.Key.E7RuUfi7sG6() == CS_0024_003C_003E8__locals782.rdXuRriVL7p.E7RuUfi7sG6())
						{
							return false;
						}
						CombatCatalog combatCatalog = CS_0024_003C_003E8__locals782.qB7uR5CNRvw.x7auREHDk8J;
						int result;
						if (combatCatalog != null)
						{
							CombatSkill? combatSkill = combatCatalog.Skill(opponent.Value.Skill);
							result = ((combatSkill != null && combatSkill.DamageType == 3) ? 1 : 0);
						}
						else
						{
							result = 0;
						}
						return (byte)result != 0;
					}))
					{
						NshHdd71Seo.Add(CS_0024_003C_003E8__locals782.rdXuRriVL7p);
					}
				}
			}
			FightSettlementContext wCHHdu4c5Ur = WCHHdu4c5Ur;
			if (wCHHdu4c5Ur != null && wCHHdu4c5Ur.ghFgUQqgkFF() && frame.Round == jj1HdVNt0Do + 1)
			{
				array6 = mHoHJ9tR8jk.ToArray();
				for (int i = 0; i < array6.Length; i++)
				{
					CallbackScope96_0 N0QuQPEsVbr = CS_0024_003C_003E8__locals774;
					keyValuePair = array6[i];
					keyValuePair.Deconstruct(out key, out value2);
					tuple5 = key;
					Cycle XuHuQKBQQQq = value2;
					if (XuHuQKBQQQq.nsIumVvLU2F() < jj1HdVNt0Do && !zTEHd0lsHK8.Contains(tuple5) && XuHuQKBQQQq.Windows.Any((ImplicitContinuationCatalog.Window w) => N0QuQPEsVbr.WrmuRuBAPkL.jj1HdVNt0Do - XuHuQKBQQQq.nsIumVvLU2F() <= w.BjduZR6jWPa()))
					{
						Dictionary<(Pet, uint), Cycle> dictionary8 = mHoHJ9tR8jk;
						(Pet, uint) key2 = tuple5;
						Cycle cycle4 = XuHuQKBQQQq.V04um7Hdxhs();
						cycle4.YBDumlvKetR(XuHuQKBQQQq.nsIumVvLU2F() + 1);
						cycle4.tR4utG6hugL(XuHuQKBQQQq.KvcutPKnX7T() + 1);
						dictionary8[key2] = cycle4;
					}
				}
			}
			zTEHd0lsHK8.Clear();
			p3lHdbEYuQm.Clear();
			qndHdcN1gjv.Clear();
			sZKHJAmorZs.Clear();
			if (jj1HdVNt0Do != 0 && frame.Round != jj1HdVNt0Do + 1)
			{
				LgCHJkMWuuR.Clear();
				mHoHJ9tR8jk.Clear();
				gWtHdgXavVQ.Clear();
				VcSHd6T568D.Clear();
				AdkHdoZIxEX.Clear();
				wJBHdM9VhIT.Clear();
				oGCHdS2YWiU.Clear();
				IccHdI21hY0 = false;
			}
			array6 = mHoHJ9tR8jk.ToArray();
			for (int i = 0; i < array6.Length; i++)
			{
				keyValuePair = array6[i];
				keyValuePair.Deconstruct(out key, out value2);
				tuple6 = key;
				cycle3 = value2;
				if (!HipHJgbLOQw(tuple6.Item2, cycle3))
				{
					continue;
				}
				num23 = (int)(frame.Round - cycle3.nsIumVvLU2F());
				num24 = cycle3.OrZumpi5Pkl();
				if (jj1HdVNt0Do == cycle3.BOrutoP1rO1())
				{
					tuple7 = bMpHJ1J4mtw.GetValueOrDefault(tuple6.Item1);
					tuple8 = bMpHJ1J4mtw.GetValueOrDefault(cycle3.Target);
					if (tuple7.Item1 != tuple6.Item2 || (tuple6.Item2 == 3228 && tuple8.Item2 >= tuple7.Item2))
					{
						num24 = 0u;
					}
					else
					{
						(num24, _) = tuple8;
					}
					Dictionary<(Pet, uint), Cycle> dictionary9 = mHoHJ9tR8jk;
					(Pet, uint) key3 = tuple6;
					Cycle cycle5 = cycle3.V04um7Hdxhs();
					cycle5.JBmums9BqdG(num24);
					dictionary9[key3] = cycle5;
				}
				num25 = ((tuple6.Item2 == 3228) ? 1 : cycle3.Windows[0].BjduZR6jWPa());
				if (num24 != 0 && num23 > 0 && num23 <= num25)
				{
					Dictionary<(Pet, uint), DueInduction> dictionary10 = sZKHJAmorZs;
					(Pet, uint) key4 = tuple6;
					Pet target = cycle3.Target;
					uint p_ = num24;
					int p_2 = num23;
					dictionary10[key4] = new DueInduction(target, p_, p_2);
				}
			}
			bMpHJ1J4mtw.Clear();
			CKNHdOh5ukK.Clear();
			foreach (KeyValuePair<Pet, uint> item6 in gX3Hd8fXr30)
			{
				CKNHdOh5ukK[item6.Key] = item6.Value;
			}
			MdqHJpyJloH.Clear();
			YiiHJTYOA00.Clear();
			gX3Hd8fXr30.Clear();
			B55HdDCcydT.Clear();
			iFpHdJSA6hV.Clear();
			in4Hded3EHN.Clear();
			DxmHdiOpVBY.Clear();
			PWfHdFnMV1d.Clear();
			UYyHd7MPdrS.Clear();
			owTHdxU5GaC.Clear();
			NOvHd5X5Ktv.Clear();
			p9RHdL9dcSk.Clear();
			jj1HdVNt0Do = frame.Round;
			s61HdnFXhll.Clear();
			Li5HdalU8TS.Clear();
			aDYHdlvWMa7 = ((CS_0024_003C_003E8__locals774.jgVuR0qj55e.State.WeatherEndRound > frame.Round) ? CS_0024_003C_003E8__locals774.jgVuR0qj55e.State.WeatherId : 0);
			array7 = new(uint, List<SpiritState>, int)[2]
			{
				(CS_0024_003C_003E8__locals774.jgVuR0qj55e.MyUin, CS_0024_003C_003E8__locals774.jgVuR0qj55e.MySpirits, CS_0024_003C_003E8__locals774.jgVuR0qj55e.MyActiveIndex),
				(CS_0024_003C_003E8__locals774.jgVuR0qj55e.RivalUin, CS_0024_003C_003E8__locals774.jgVuR0qj55e.RivalSpirits, CS_0024_003C_003E8__locals774.jgVuR0qj55e.RivalActiveIndex)
			};
			for (int i = 0; i < array7.Length; i++)
			{
				(uint, List<SpiritState>, int) tuple14 = array7[i];
				num20 = tuple14.Item1;
				list2 = tuple14.Item2;
				num22 = tuple14.Item3;
				pet2 = new Pet(num20, (byte)num22);
				qaPHJK7d5tl(pet2, jj1HdVNt0Do);
				object obj = BattleState.Find(list2, (byte)num22)?.GuardEffects.GetValueOrDefault(2436u);
				guardState5 = (GuardState)obj;
				if (guardState5 != null && guardState5.Turns == 1 && !guardState5.CountdownUnknown && !guardState5.Permanent && guardState5.StartedAtRound + 1 == jj1HdVNt0Do && guardState5.StartedAtRound != 0)
				{
					LgCHJkMWuuR[(pet2, 2436u)] = (pet2, guardState5.StartedAtRound);
				}
				enumerator = list2.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						SpiritState current3 = enumerator.Current;
						Pet pet3 = new Pet(num20, (byte)current3.Index);
						if (dCIHdKHiPKW.TryGetValue(pet3, out SettlementObservationState value16))
						{
							ushort hp = current3.Hp;
							XQrHJ6K2j63(pet3, hp);
							value16.VTZutpgEQNT = (int[])current3.Stages.Clone();
							value16.gtLutTfM2gr = value16.bpwutsBnTka;
							value16.bpwutsBnTka = (current3.PpKnown ? ((byte[])current3.Pps.Clone()) : Array.Empty<byte>());
							value16.Y01utknEtMA = value16.bpwutsBnTka.Length == 4 && value16.bpwutsBnTka.All((byte pp) => pp == 0);
							value16.oLout9h1G1Q = current3.ExtraPp;
							value16.FBWutNGfuRt = current3.HealingRate;
							value16.dtout2hoZO3 = ((current3.FieldStatusKnown || IccHdI21hY0) ? new byte?(current3.IntensifyLock) : ((byte?)null));
						}
					}
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
			}
		}
		WCHHdu4c5Ur = frame.wi2gqyHa9Yj;
		bfiHJsSnq9V.Clear();
		uulHdYHZ3Y2.Clear();
		CS_0024_003C_003E8__locals774.a6tuRP0sHdO = 0;
		dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		dictionary2 = new Dictionary<string, int>(StringComparer.Ordinal);
		dictionary3 = new Dictionary<string, int>(StringComparer.Ordinal);
		CS_0024_003C_003E8__locals774.N72uRo1XVca = frame.Blocks.Select((FightBlock fightBlock) => fightBlock.Value).OfType<AttackResInfo>().ToArray();
		CombatResultInfo combatResInfo = frame.CombatResInfo;
		CS_0024_003C_003E8__locals774.aMFuRMp8dGQ = combatResInfo != null && combatResInfo.Finished == 0;
		attackResInfo = null;
		attackResInfo2 = null;
		dictionary4 = new Dictionary<Pet, int>();
		CS_0024_003C_003E8__locals774.IutuRKhlIa8 = null;
		dictionary5 = null;
		dictionary6 = null;
		list = null;
		Pet key18;
		foreach (FightBlock block in frame.Blocks)
		{
			CallbackScope96_6 CS_0024_003C_003E8__locals783 = new CallbackScope96_6();
			CS_0024_003C_003E8__locals783.uPkuNGh2iBn = CS_0024_003C_003E8__locals774;
			BuffAffect buffAffect = block.Value as BuffAffect;
			string text2;
			int valueOrDefault;
			bool flag56;
			bool flag58;
			byte skillType;
			int i;
			if (buffAffect == null)
			{
				object value17 = block.Value;
				CS_0024_003C_003E8__locals783.x8muNg57OdJ = value17 as AttackResInfo;
				if (CS_0024_003C_003E8__locals783.x8muNg57OdJ == null)
				{
					continue;
				}
				i = CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO;
				CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO = i + 1;
				MJTHdyaO4Qq = CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO;
				if (!CS_0024_003C_003E8__locals783.uPkuNGh2iBn.gBnuXtjR6BB(CS_0024_003C_003E8__locals783.x8muNg57OdJ.OffenseId))
				{
					continue;
				}
				FightSettlementContext wCHHdu4c5Ur2 = WCHHdu4c5Ur;
				if (wCHHdu4c5Ur2 != null && wCHHdu4c5Ur2.B8VgUVEvgv7(CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO))
				{
					continue;
				}
				CS_0024_003C_003E8__locals783.UDsuNyZFaA6 = new Pet(CS_0024_003C_003E8__locals783.x8muNg57OdJ.OffenseId, CS_0024_003C_003E8__locals783.x8muNg57OdJ.OffenseIndex);
				CS_0024_003C_003E8__locals783.yvDuNHkSnbZ = new Pet(CS_0024_003C_003E8__locals783.x8muNg57OdJ.DefenseId, CS_0024_003C_003E8__locals783.x8muNg57OdJ.DefenseIndex);
				text2 = JsonSerializer.Serialize(CS_0024_003C_003E8__locals783.x8muNg57OdJ);
				valueOrDefault = dictionary.GetValueOrDefault(text2);
				dictionary[text2] = valueOrDefault + 1;
				if (MdqHJpyJloH.TryGetValue((text2, valueOrDefault), out var value18))
				{
					bfiHJsSnq9V[(CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId)] = value18;
				}
				if (!in4Hded3EHN.TryGetValue((text2, valueOrDefault), out var value19))
				{
					if (!DxmHdiOpVBY.Add((text2, valueOrDefault)))
					{
						continue;
					}
					if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 2)
					{
						num2 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId;
						if (num2 >= 1 && num2 <= 6)
						{
							qaPHJK7d5tl(new Pet(CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6(), (byte)CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId), jj1HdVNt0Do);
						}
					}
					flag56 = eOeHdGwZ6Dm.GetValueOrDefault(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) == jj1HdVNt0Do && LN7HdPpr0Es.GetValueOrDefault(CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6()) != CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao();
					flag58 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.AttackAffects.Count > 0;
					if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 1 && flag58 && !flag56)
					{
						qaPHJK7d5tl(CS_0024_003C_003E8__locals783.UDsuNyZFaA6, jj1HdVNt0Do);
						if (CS_0024_003C_003E8__locals783.uPkuNGh2iBn.gBnuXtjR6BB(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.E7RuUfi7sG6()) && (eOeHdGwZ6Dm.GetValueOrDefault(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ) != jj1HdVNt0Do || D5CHJuBwjRN(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ)))
						{
							qaPHJK7d5tl(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, jj1HdVNt0Do);
						}
					}
					CS_0024_003C_003E8__locals783.lkduNEuY3oo = (CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId);
					mHoHJ9tR8jk.TryGetValue(CS_0024_003C_003E8__locals783.lkduNEuY3oo, out CS_0024_003C_003E8__locals783.DsNuN0BBRaL);
					if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 5 && sZKHJAmorZs.TryGetValue(CS_0024_003C_003E8__locals783.lkduNEuY3oo, out value12) && !value12.NuLuwoNFk7Y().HasValue && value12.Target == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ && (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId != 3350 || (CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsHurt && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss)))
					{
						Dictionary<(Pet, uint), DueInduction> dictionary11 = sZKHJAmorZs;
						(Pet, uint) key5 = CS_0024_003C_003E8__locals783.lkduNEuY3oo;
						DueInduction value20 = value12;
						value20.sNQuwGMwAgB(P_0: true);
						dictionary11[key5] = value20;
					}
					skillType = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType;
					if (skillType == 1)
					{
						flag2 = true;
					}
					else
					{
						if (skillType != 5)
						{
							flag2 = false;
							goto IL_0cb0;
						}
						flag2 = true;
					}
					if (!CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss && CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.E7RuUfi7sG6() != CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ) && dCIHdKHiPKW[CS_0024_003C_003E8__locals783.yvDuNHkSnbZ].W9nutQvFVRE > 1 && mHoHJ9tR8jk.TryGetValue((CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, 2137u), out value11) && value11.nsIumVvLU2F() + 1 == jj1HdVNt0Do)
					{
						List<SpiritState> list4 = ((CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.E7RuUfi7sG6() != CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.MyUin) ? CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.RivalSpirits : CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.MySpirits);
						spiritState5 = BattleState.Find(list4, CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.PR4umyUGuao());
						if (spiritState5 != null && spiritState5.MaxHp > 2 && JkyHJ5oNDD6(CS_0024_003C_003E8__locals783.x8muNg57OdJ, CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, spiritState5.MaxHp / 2))
						{
							(dictionary5 ?? (dictionary5 = new Dictionary<Pet, (uint, int)>())).TryAdd(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, (value11.nsIumVvLU2F(), CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO));
						}
					}
					goto IL_0cb0;
				}
				Dictionary<(int, Pet, uint), Readout> dictionary12 = uulHdYHZ3Y2;
				(int, Pet, uint) key6 = (CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId);
				value3 = value19;
				value3.lFhutl8Be9C(P_0: true);
				value3.NxxutqjokLO(value19.eF4utWvI7Ac() || T2yHdHMs6bA.Contains((CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId)) || (!value19.FUNutVCsVRU() && (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 3909 || ImplicitContinuationCatalog.LZqHD2L9Lr4(CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId))));
				dictionary12[key6] = value3;
				continue;
			}
			text = JsonSerializer.Serialize(buffAffect);
			num18 = dictionary3.GetValueOrDefault(text);
			dictionary3[text] = num18 + 1;
			if (UYyHd7MPdrS.Add((text, num18)))
			{
				DS8HJcZtbkQ(buffAffect, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e);
				KPcHJol4vy1(buffAffect, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO);
			}
			continue;
			IL_66a4:
			if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 2625 && (object)_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL != null && GT1HJGilTnx(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL) && num4 == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.Windows[0].BjduZR6jWPa())
			{
				mHoHJ9tR8jk.Remove(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.lkduNEuY3oo);
			}
			goto IL_9482;
			IL_3d8d:
			int num37;
			flag8 = (byte)num37 != 0;
			goto IL_3efa;
			IL_1ffd:
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 3909 && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6))
			{
				if (flag15 && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss && (CS_0024_003C_003E8__locals783.WGuuNPEN18v || flag7 || CS_0024_003C_003E8__locals783.x8muNg57OdJ.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() && f.Index == CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao() && f.HpVar.HitTimes > 0 && f.HpVar.HpV >= 0)))
				{
					iFpHdJSA6hV.Add(CS_0024_003C_003E8__locals783.lkduNEuY3oo);
					mHoHJ9tR8jk[CS_0024_003C_003E8__locals783.lkduNEuY3oo] = new Cycle(jj1HdVNt0Do, CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, new ImplicitContinuationCatalog.Window[1]
					{
						new ImplicitContinuationCatalog.Window("belch-immunity", 2, ImplicitContinuationCatalog.ActivationCondition.Hit, P_3: false)
					}, 0);
					Dictionary<(int, Pet, uint), Readout> dictionary13 = uulHdYHZ3Y2;
					(int, Pet, uint) key7 = (CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId);
					Readout readout3 = (in4Hded3EHN[(text2, valueOrDefault)] = new Readout(0, P_1: false));
					Readout readout5 = readout3;
					readout3 = (dictionary13[key7] = readout5);
					Readout readout7 = readout3;
					value3 = readout7;
				}
				else if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 5 && !flag58 && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss)
				{
					int num38 = (int)(((object)CS_0024_003C_003E8__locals783.DsNuN0BBRaL != null) ? (jj1HdVNt0Do - CS_0024_003C_003E8__locals783.DsNuN0BBRaL.nsIumVvLU2F()) : 0);
					int num39 = num38;
					Dictionary<(int, Pet, uint), Readout> dictionary14 = uulHdYHZ3Y2;
					(int, Pet, uint) key8 = (CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId);
					Readout readout3 = (in4Hded3EHN[(text2, valueOrDefault)] = new Readout(num39, P_1: true, num39 < 1 || num39 > ImgHJHMUQqh(CS_0024_003C_003E8__locals783.UDsuNyZFaA6)));
					Readout readout5 = readout3;
					readout3 = (dictionary14[key8] = readout5);
					Readout readout7 = readout3;
					value3 = readout7;
				}
			}
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 2997 && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6))
			{
				if (ImplicitContinuationCatalog.z8BHDkR6kBM(CS_0024_003C_003E8__locals783.x8muNg57OdJ, CS_0024_003C_003E8__locals783.WGuuNPEN18v) && CS_0024_003C_003E8__locals783.DsNuN0BBRaL?.nsIumVvLU2F() != jj1HdVNt0Do)
				{
					mHoHJ9tR8jk[CS_0024_003C_003E8__locals783.lkduNEuY3oo] = new Cycle(jj1HdVNt0Do, CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, new ImplicitContinuationCatalog.Window[1]
					{
						new ImplicitContinuationCatalog.Window("fox-bell-control", 3, ImplicitContinuationCatalog.ActivationCondition.Hit, P_3: false)
					}, 0);
				}
				else if (CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 5 && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss && CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsHurt && !flag58 && (object)CS_0024_003C_003E8__locals783.DsNuN0BBRaL != null && jj1HdVNt0Do == CS_0024_003C_003E8__locals783.DsNuN0BBRaL.nsIumVvLU2F() + 3 && !ImplicitContinuationCatalog.Gu5HDXOEXsO(CS_0024_003C_003E8__locals783.x8muNg57OdJ.MyImbuff))
				{
					Readout value21 = new Readout((int)(jj1HdVNt0Do - CS_0024_003C_003E8__locals783.DsNuN0BBRaL.nsIumVvLU2F()), P_1: true);
					in4Hded3EHN[(text2, valueOrDefault)] = value21;
					uulHdYHZ3Y2[(CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId)] = value21;
				}
			}
			int num40;
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 3768 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.MyImbuff == 8)
			{
				num5 = 5;
				if (CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 5 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsHurt && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss && !flag58 && num40 == 0 && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6))
				{
					List<SpiritState> list5 = ((CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() != CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.MyUin) ? CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.RivalSpirits : CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.MySpirits);
					guardState = BattleState.Find(list5, CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao())?.GuardEffects.GetValueOrDefault(CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId);
					if (guardState != null && guardState.Turns == 1 && !guardState.Permanent && !guardState.CountdownUnknown && guardState.StartedAtRound != 0 && guardState.ElapsedTurns == num5 && guardState.LastSettledRound + 1 == jj1HdVNt0Do)
					{
						readout2 = new Readout(num5, P_1: true);
						in4Hded3EHN[(text2, valueOrDefault)] = readout2;
						uulHdYHZ3Y2[(CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId)] = readout2;
					}
				}
			}
			else
			{
				num5 = 0;
			}
			ImplicitContinuationCatalog.Window[] array8;
			int num41 = ((array8.Length != 0 && !ImplicitContinuationCatalog.jPcHDlID8rx(CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId)) ? 1 : 0);
			flag8 = (byte)num41 != 0;
			if (flag8)
			{
				skillType = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType;
				if (skillType == 1)
				{
					flag2 = true;
					flag8 = true;
				}
				else
				{
					if (skillType != 5)
					{
						flag2 = false;
						flag8 = false;
						goto IL_211e;
					}
					flag2 = true;
					flag8 = true;
				}
			}
			else if (!flag8)
			{
				goto IL_211e;
			}
			if (!(CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId != 3746 || flag15))
			{
				goto IL_211e;
			}
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 3666 && (object)CS_0024_003C_003E8__locals783.DsNuN0BBRaL != null && (flag15 || (CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 5 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsHurt && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss)))
			{
				CS_0024_003C_003E8__locals783.uPkuNGh2iBn.IPvuXCXZAdP(CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.DsNuN0BBRaL, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO);
			}
			int num42;
			int num43;
			if (!flag20)
			{
				if (flag15)
				{
					array = array8.Where((ImplicitContinuationCatalog.Window w) => (!w.MEUuZpasecd() || CS_0024_003C_003E8__locals783.uPkuNGh2iBn.WrmuRuBAPkL.D5CHJuBwjRN(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ)) && CS_0024_003C_003E8__locals783.uPkuNGh2iBn.WrmuRuBAPkL.IsWindowActivated(w, CS_0024_003C_003E8__locals783.x8muNg57OdJ, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.x7auREHDk8J, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.foxuR6YbkgY)).ToArray();
					if (array.Length != 0)
					{
						T2yHdHMs6bA.Remove(CS_0024_003C_003E8__locals783.lkduNEuY3oo);
						ybfHdEaTBoe.Remove(CS_0024_003C_003E8__locals783.lkduNEuY3oo);
					}
					if (!CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss && (CS_0024_003C_003E8__locals783.PFnuNuInuD7 | CS_0024_003C_003E8__locals783.WGuuNPEN18v) && array.Any((ImplicitContinuationCatalog.Window w) => w.acAuUEp9k0n()))
					{
						gWtHdgXavVQ.Remove(CS_0024_003C_003E8__locals783.lkduNEuY3oo);
						array3 = mHoHJ9tR8jk.Where((KeyValuePair<(Pet, uint), Cycle> row) => row.Key.Item1 == CS_0024_003C_003E8__locals783.UDsuNyZFaA6 && row.Value.Windows.Any((ImplicitContinuationCatalog.Window w) => w.acAuUEp9k0n()) && ControlGuard.ReplacesGuard(CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId, row.Key.Item2)).Select(delegate(KeyValuePair<(Pet, uint), Cycle> row)
						{
							KeyValuePair<(Pet, uint), Cycle> keyValuePair2 = row;
							return keyValuePair2.Key;
						}).ToArray();
						for (i = 0; i < array3.Length; i++)
						{
							tuple2 = array3[i];
							mHoHJ9tR8jk.Remove(tuple2);
							gWtHdgXavVQ.Add(tuple2);
						}
					}
					num3 = 0;
					byte? b4 = dCIHdKHiPKW.GetValueOrDefault(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ)?.FBWutNGfuRt;
					b2 = b4;
					if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 2711 && (object)CS_0024_003C_003E8__locals783.DsNuN0BBRaL != null && CS_0024_003C_003E8__locals783.DsNuN0BBRaL.hG4umRBA8tb() > 0)
					{
						num42 = ((CS_0024_003C_003E8__locals783.DsNuN0BBRaL.Target == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ) ? 1 : 0);
						if (num42 != 0 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.OtherDetreat > 0)
						{
							num43 = ((CS_0024_003C_003E8__locals783.x8muNg57OdJ.OtherDetreat == b2) ? 1 : 0);
							goto IL_7d69;
						}
					}
					else
					{
						num42 = 0;
					}
					num43 = 0;
					goto IL_7d69;
				}
				num2 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId;
				if (num2 == 3666)
				{
					flag8 = true;
				}
				else
				{
					if (num2 != 3697)
					{
						flag8 = false;
						_003C_003Ec__DisplayClass96_25 = new CallbackScope96_8();
						_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH = CS_0024_003C_003E8__locals783;
						if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 2711 && !_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsMiss && D5CHJuBwjRN(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6) && (object)_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL != null && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.E4eum2EVMlD() != 0 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.Target == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.yvDuNHkSnbZ && D5CHJuBwjRN(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.yvDuNHkSnbZ) && !CombatModel.t4ggvr3bS3v(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ))
						{
							num15 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.Windows[0].BjduZR6jWPa();
							if (jj1HdVNt0Do > _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.nsIumVvLU2F() + num15 && jj1HdVNt0Do <= _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.E4eum2EVMlD() + num15 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.OtherDetreat == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.FySumjyMXFt())
							{
								CallbackScope96_6 callbackScope96_5 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH;
								Cycle cycle6 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.V04um7Hdxhs();
								cycle6.YBDumlvKetR(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.E4eum2EVMlD());
								cycle6.tR4utG6hugL(0u);
								cycle6.pkrum97c3yk(0u);
								callbackScope96_5.DsNuN0BBRaL = cycle6;
								mHoHJ9tR8jk[_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.lkduNEuY3oo] = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL;
								fKgHd4scq9d[_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ] = (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.hG4umRBA8tb(), _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.nsIumVvLU2F());
							}
							else if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.OtherDetreat == 0 || jj1HdVNt0Do > _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.E4eum2EVMlD() + num15)
							{
								Dictionary<(Pet, uint), Cycle> dictionary15 = mHoHJ9tR8jk;
								(Pet, uint) key9 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.lkduNEuY3oo;
								Cycle cycle7 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.V04um7Hdxhs();
								cycle7.pkrum97c3yk(0u);
								dictionary15[key9] = cycle7;
							}
						}
						_003C_003Ec__DisplayClass96_25.qYIuN53YUTB = (int)(((object)_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL != null && jj1HdVNt0Do > _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.nsIumVvLU2F()) ? (jj1HdVNt0Do - _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.nsIumVvLU2F()) : 0);
						_003C_003Ec__DisplayClass96_25.YevuNLTd2CP = !flag58 && !_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsMiss;
						_003C_003Ec__DisplayClass96_25.inpuN867ipd = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 3665 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ != null && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsHurt && !flag58 && D5CHJuBwjRN(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6);
						object obj2 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL?.Windows.Where(delegate(ImplicitContinuationCatalog.Window w)
						{
							bool flag91 = _003C_003Ec__DisplayClass96_25.qYIuN53YUTB > 0 && _003C_003Ec__DisplayClass96_25.qYIuN53YUTB <= w.BjduZR6jWPa() && (!w.MEUuZpasecd() || (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.Target == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.yvDuNHkSnbZ && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.WrmuRuBAPkL.D5CHJuBwjRN(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.yvDuNHkSnbZ)));
							if (flag91)
							{
								uint skillId = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId;
								bool flag116;
								if (skillId != 500 && skillId != 2622)
								{
									uint skillId2 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId;
									bool flag115;
									if (skillId2 != 2939 && skillId2 != 2941)
									{
										uint skillId3 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId;
										bool flag114;
										if (skillId3 != 2035 && skillId3 != 3198)
										{
											bool flag92;
											if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 2625)
											{
												flag92 = ((_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ != null && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsHurt) & _003C_003Ec__DisplayClass96_25.YevuNLTd2CP) && !_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.RjyumAITCYQ();
											}
											else
											{
												bool flag93;
												if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 2105)
												{
													flag93 = (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ != null && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.Weather == 0 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillBgFlag == 0 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsHurt) & _003C_003Ec__DisplayClass96_25.YevuNLTd2CP;
												}
												else
												{
													bool flag113;
													if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId != 1596)
													{
														bool flag112;
														if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId != 3665)
														{
															bool flag111;
															if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId != 1734)
															{
																bool flag94;
																if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 3350)
																{
																	flag94 = false;
																}
																else
																{
																	bool flag110;
																	if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId != 2134)
																	{
																		bool flag109;
																		if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId != 2137)
																		{
																			uint skillId4 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId;
																			bool flag108;
																			if (skillId4 - 2673 > 2)
																			{
																				bool flag107;
																				if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId != 3965)
																				{
																					bool flag106;
																					if (w.Kind != BroadcastContinuationKind.ConditionalSettlement)
																					{
																						bool flag95;
																						if (w.Kind == BroadcastContinuationKind.DelayedSettlement)
																						{
																							flag95 = (_003C_003Ec__DisplayClass96_25.qYIuN53YUTB == w.BjduZR6jWPa()) & _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.PFnuNuInuD7;
																						}
																						else
																						{
																							bool flag105;
																							if (!XYwHJ3VK46S(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId, w))
																							{
																								bool flag104;
																								if (w.K6buZ2HK8y7() != ImplicitContinuationCatalog.ActivationCondition.ExtraPp)
																								{
																									bool flag96;
																									if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 2684)
																									{
																										flag96 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && !CombatModel.t4ggvr3bS3v(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ) && (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.OtherDetreat == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.FySumjyMXFt() || (!_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsMiss && _003C_003Ec__DisplayClass96_25.qYIuN53YUTB == w.BjduZR6jWPa() && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.OtherDetreat == 0));
																									}
																									else
																									{
																										bool flag97;
																										if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 2152)
																										{
																											flag97 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ != null && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsHurt && !_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsMiss && !CombatModel.t4ggvr3bS3v(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ) && ((w.jm1uZAAbV8u() && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.FySumjyMXFt() > 0 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.OtherDetreat == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.FySumjyMXFt()) || (((_003C_003Ec__DisplayClass96_25.qYIuN53YUTB == w.BjduZR6jWPa()) & _003C_003Ec__DisplayClass96_25.YevuNLTd2CP) && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.OtherDetreat == 0));
																										}
																										else
																										{
																											bool flag103;
																											if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId != 2682)
																											{
																												bool flag98;
																												if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 3309)
																												{
																													flag98 = (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.noquNKDY0mS || _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5) && (k9YHJivacNr(w, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ) || (_003C_003Ec__DisplayClass96_25.qYIuN53YUTB == w.BjduZR6jWPa() && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.MyImdebuff == 0));
																												}
																												else
																												{
																													bool flag102;
																													if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId != 2565)
																													{
																														bool flag101;
																														if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId != 3044 || !CombatModel.t4ggvr3bS3v(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ))
																														{
																															bool flag100;
																															if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId != 3915 || !CombatModel.t4ggvr3bS3v(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ))
																															{
																																bool flag99 = _003C_003Ec__DisplayClass96_25.YevuNLTd2CP;
																																if (flag99)
																																{
																																	uint skillId5 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId;
																																	flag99 = (skillId5 != 3494 && skillId5 != 3915) || k9YHJivacNr(w, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ);
																																}
																																flag100 = flag99 || (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 1426 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsMiss) || (w.jm1uZAAbV8u() && (!CombatModel.t4ggvr3bS3v(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ) || _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsMiss) && ((_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.FySumjyMXFt() > 0 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.OtherDetreat == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.FySumjyMXFt()) || _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsMiss)) || (k9YHJivacNr(w, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ) & _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.PFnuNuInuD7);
																															}
																															else
																															{
																																flag100 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.noquNKDY0mS && k9YHJivacNr(w, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ) && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.Aj7uRgoEjT4(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6, checkLoss: false);
																															}
																															flag101 = flag100;
																														}
																														else
																														{
																															flag101 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.noquNKDY0mS && k9YHJivacNr(w, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ) && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.Aj7uRgoEjT4(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6, checkLoss: true);
																														}
																														flag102 = flag101;
																													}
																													else
																													{
																														flag102 = ((!w.MEUuZpasecd()) ? (_003C_003Ec__DisplayClass96_25.qYIuN53YUTB == 1 && !_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.WGuuNPEN18v && CombatModel.t4ggvr3bS3v(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ) && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.vPLuRyFh8S8(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6)) : ((_003C_003Ec__DisplayClass96_25.YevuNLTd2CP && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5) || (((_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.Windows.Length == 1 && _003C_003Ec__DisplayClass96_25.qYIuN53YUTB == 1) & _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.noquNKDY0mS) && CombatModel.t4ggvr3bS3v(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ) && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.vPLuRyFh8S8(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6))));
																													}
																													flag98 = flag102;
																												}
																												flag103 = flag98;
																											}
																											else
																											{
																												flag103 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && (k9YHJivacNr(w, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ) || (((_003C_003Ec__DisplayClass96_25.qYIuN53YUTB == w.BjduZR6jWPa()) & _003C_003Ec__DisplayClass96_25.YevuNLTd2CP) && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsHurt && ((_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.WrmuRuBAPkL.s61HdnFXhll.GetValueOrDefault(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6).Item2 | _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.WrmuRuBAPkL.Li5HdalU8TS.GetValueOrDefault(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6).Item2) & 0x8000) != 0));
																											}
																											flag97 = flag103;
																										}
																										flag96 = flag97;
																									}
																									flag104 = flag96;
																								}
																								else
																								{
																									flag104 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.OtherUsePp != 0;
																								}
																								flag105 = flag104;
																							}
																							else
																							{
																								uint skillId6 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId;
																								flag105 = ((skillId6 == 1842 || skillId6 == 2437) && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.OtherUsePp != 0) || (((_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ != null && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsHurt) & _003C_003Ec__DisplayClass96_25.YevuNLTd2CP) && (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.OtherUsePp != 0 || (_003C_003Ec__DisplayClass96_25.qYIuN53YUTB == w.BjduZR6jWPa() && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.N72uRo1XVca.Take(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.a6tuRP0sHdO - 1).Any((AttackResInfo head) => LAiHJVYstcs(head, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.yvDuNHkSnbZ)))));
																							}
																							flag95 = flag105;
																						}
																						flag106 = flag95;
																					}
																					else
																					{
																						flag106 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.PFnuNuInuD7 && !_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsMiss && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.iZMuXTvyrAr(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6.E7RuUfi7sG6(), _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.yvDuNHkSnbZ.E7RuUfi7sG6());
																					}
																					flag107 = flag106;
																				}
																				else
																				{
																					flag107 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.WrmuRuBAPkL.HasNegativeStageReversal(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6);
																				}
																				flag108 = flag107;
																			}
																			else
																			{
																				int num115 = ((_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ != null && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsHurt && !_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsMiss) ? 1 : 0);
																				flag108 = (num115 & (_003C_003Ec__DisplayClass96_25.YevuNLTd2CP ? 1 : 0)) != 0 && !_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.RjyumAITCYQ();
																			}
																			flag109 = flag108;
																		}
																		else
																		{
																			flag109 = (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5) & _003C_003Ec__DisplayClass96_25.YevuNLTd2CP;
																		}
																		flag110 = flag109;
																	}
																	else
																	{
																		flag110 = ImplicitContinuationCatalog.sudHDCQYNIJ(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ);
																	}
																	flag94 = flag110;
																}
																flag111 = flag94;
															}
															else
															{
																flag111 = false;
															}
															flag112 = flag111;
														}
														else
														{
															flag112 = (_003C_003Ec__DisplayClass96_25.inpuN867ipd && !_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsMiss) || qraHJaQ9jyT(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ);
														}
														flag113 = flag112;
													}
													else
													{
														flag113 = (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ != null && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsHurt) & _003C_003Ec__DisplayClass96_25.YevuNLTd2CP;
													}
													flag93 = flag113;
												}
												flag92 = flag93;
											}
											flag114 = flag92;
										}
										else
										{
											flag114 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5;
										}
										flag115 = flag114;
									}
									else
									{
										flag115 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5;
									}
									flag116 = flag115;
								}
								else
								{
									flag116 = false;
								}
								flag91 = flag116;
							}
							return flag91;
						}).ToArray();
						if (obj2 == null)
						{
							obj2 = Array.Empty<ImplicitContinuationCatalog.Window>();
						}
						array2 = (ImplicitContinuationCatalog.Window[])obj2;
						int num44 = (((object)_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL != null) ? ((_003C_003Ec__DisplayClass96_25.qYIuN53YUTB > _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.Windows.Max((ImplicitContinuationCatalog.Window w) => w.BjduZR6jWPa())) ? 1 : 0) : 0);
						flag21 = (byte)num44 != 0;
						num4 = ((D5CHJuBwjRN(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6) && array2.Length != 0) ? _003C_003Ec__DisplayClass96_25.qYIuN53YUTB : 0);
						int num45 = ((_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ != null && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 1252 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsHurt && !_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsMiss) ? 1 : 0);
						if ((num45 & (_003C_003Ec__DisplayClass96_25.YevuNLTd2CP ? 1 : 0)) != 0 && num4 > 0)
						{
							Dictionary<(Pet, uint), Cycle> dictionary16 = mHoHJ9tR8jk;
							(Pet, uint) key10 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.lkduNEuY3oo;
							Cycle cycle8 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.V04um7Hdxhs();
							cycle8.eI9umtCeDGv(num4);
							dictionary16[key10] = cycle8;
						}
						int num46 = ((_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ != null && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 1842 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsHurt && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.OtherUsePp == 0) ? 1 : 0);
						if ((num46 & (_003C_003Ec__DisplayClass96_25.YevuNLTd2CP ? 1 : 0)) != 0 && (object)_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL != null && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.Target == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.yvDuNHkSnbZ && _003C_003Ec__DisplayClass96_25.qYIuN53YUTB == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.Windows[0].BjduZR6jWPa())
						{
							mHoHJ9tR8jk.Remove(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.lkduNEuY3oo);
						}
						if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 3915 && (object)_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL != null && _003C_003Ec__DisplayClass96_25.qYIuN53YUTB > 0 && D5CHJuBwjRN(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6))
						{
							num14 = ((_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.FJRutgFwiZs() == 0) ? _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.nsIumVvLU2F() : _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.FJRutgFwiZs());
							if (num4 <= 0 || (num14 + 1 != jj1HdVNt0Do && num14 != jj1HdVNt0Do))
							{
								int num47 = ((num14 + 1 == jj1HdVNt0Do && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.tXxumz4CiuY() != 0 && jj1HdVNt0Do == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.tXxumz4CiuY() + 2 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ != null && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsHurt && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.MyImbuff == 0) ? 1 : 0);
								if ((num47 & (_003C_003Ec__DisplayClass96_25.YevuNLTd2CP ? 1 : 0)) != 0 && (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.i3PuX2xOBGQ(s61HdnFXhll.GetValueOrDefault(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6)) || _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.i3PuX2xOBGQ(Li5HdalU8TS.GetValueOrDefault(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6))))
								{
									num4 = _003C_003Ec__DisplayClass96_25.qYIuN53YUTB;
									flag21 = false;
									mHoHJ9tR8jk.Remove(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.lkduNEuY3oo);
								}
							}
							else
							{
								Dictionary<(Pet, uint), Cycle> dictionary17 = mHoHJ9tR8jk;
								(Pet, uint) key11 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.lkduNEuY3oo;
								Cycle cycle9 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.V04um7Hdxhs();
								cycle9.xcMutH51nnE(jj1HdVNt0Do);
								cycle9.QqbutbiDEk1((k9YHJivacNr(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.Windows[0], _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ) && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.KN2uRHTcatO(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6)) ? jj1HdVNt0Do : _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.tXxumz4CiuY());
								dictionary17[key11] = cycle9;
							}
						}
						if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 500 && (object)_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL != null && _003C_003Ec__DisplayClass96_25.qYIuN53YUTB > 0 && D5CHJuBwjRN(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6) && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ != null && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && !_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsHurt && !_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsMiss)
						{
							int num48;
							if (_003C_003Ec__DisplayClass96_25.YevuNLTd2CP && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.dJ2ummLotxr() == 4 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.LyaumCmUiXL() < jj1HdVNt0Do && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.MyImdebuff == 1)
							{
								IReadOnlySet<uint> readOnlySet = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.G4juRSGawAH;
								num48 = ((readOnlySet == null || !readOnlySet.Contains(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6.E7RuUfi7sG6())) ? 1 : 0);
							}
							else
							{
								num48 = 0;
							}
							flag33 = (byte)num48 != 0;
							if (_003C_003Ec__DisplayClass96_25.qYIuN53YUTB >= 5 && (flag33 || ImplicitContinuationCatalog.iw1HDh6SkMv(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ, -3)))
							{
								num4 = 5;
								flag21 = false;
								mHoHJ9tR8jk.Remove(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.lkduNEuY3oo);
							}
							else if (_003C_003Ec__DisplayClass96_25.YevuNLTd2CP && (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.dJ2ummLotxr() < 4 || _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.LyaumCmUiXL() == jj1HdVNt0Do))
							{
								num4 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.enuuXhmbncs(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.lkduNEuY3oo, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL);
								flag21 = false;
							}
						}
						int num49 = ((_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 2622 && (object)_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL != null && _003C_003Ec__DisplayClass96_25.qYIuN53YUTB > 0) ? (D5CHJuBwjRN(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6) ? 1 : 0) : 0);
						flag8 = (byte)num49 != 0;
						if (!flag8)
						{
							if (flag8)
							{
								goto IL_30e5;
							}
						}
						else if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ == null)
						{
							flag2 = false;
							flag8 = false;
						}
						else
						{
							skillType = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType;
							if (skillType != 1 && skillType != 5)
							{
								flag2 = false;
								flag8 = false;
							}
							else if (!_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsHurt)
							{
								flag2 = false;
								flag8 = false;
							}
							else
							{
								if (!_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsMiss)
								{
									flag2 = true;
									flag8 = true;
									goto IL_30e5;
								}
								flag2 = false;
								flag8 = false;
							}
						}
						goto IL_31fa;
					}
					flag8 = true;
				}
				readout = new Readout(0, P_1: true, P_2: true);
			}
			else
			{
				readout = new Readout(0, P_1: true, P_2: true);
			}
			goto IL_9482;
			IL_30e5:
			if (!flag58)
			{
				skillType = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SuperformType;
				if (skillType == 2)
				{
					flag8 = true;
					flag32 = true;
				}
				else if (skillType != 4)
				{
					flag8 = false;
					flag32 = false;
					if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ == null || _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType != 5 || _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SuperformType != 0 || !kVNHJFrjw8h(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.MyImbuff, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.MyImdebuff))
					{
						goto IL_31fa;
					}
				}
				else
				{
					flag8 = true;
					flag32 = true;
				}
				num4 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.yt4uXXvF698(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL);
				flag21 = false;
				if (flag32)
				{
					mHoHJ9tR8jk.Remove(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.lkduNEuY3oo);
				}
			}
			goto IL_31fa;
			IL_14ee:
			skillType = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType;
			if (skillType == 1)
			{
				flag = true;
			}
			else
			{
				if (skillType != 5)
				{
					flag = false;
					flag8 = false;
					goto IL_1675;
				}
				flag = true;
			}
			flag8 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 1771;
			goto IL_161e;
			IL_3bb1:
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.Weather != 0)
			{
				aDYHdlvWMa7 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.Weather;
			}
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 3044 && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) && mHoHJ9tR8jk.ContainsKey(CS_0024_003C_003E8__locals783.lkduNEuY3oo) && (CS_0024_003C_003E8__locals783.x8muNg57OdJ.MyImbuff & 0x8000) != 0 && dCIHdKHiPKW[CS_0024_003C_003E8__locals783.UDsuNyZFaA6].bpwutsBnTka.Length == 4)
			{
				dCIHdKHiPKW[CS_0024_003C_003E8__locals783.UDsuNyZFaA6].nCwutAB8rGJ = (jj1HdVNt0Do, dCIHdKHiPKW[CS_0024_003C_003E8__locals783.UDsuNyZFaA6].bpwutsBnTka);
			}
			foreach (AttackAffect attackAffect in CS_0024_003C_003E8__locals783.x8muNg57OdJ.AttackAffects)
			{
				Pet pet4 = new Pet(attackAffect.Id, attackAffect.Index);
				string text3 = JsonSerializer.Serialize(new
				{
					CS_0024_003C_003E8__locals783.x8muNg57OdJ.OffenseId,
					CS_0024_003C_003E8__locals783.x8muNg57OdJ.OffenseIndex,
					CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId,
					CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType,
					attackAffect.Id,
					attackAffect.Index,
					attackAffect.HpVar,
					attackAffect.ProVars,
					attackAffect.HasAllHp,
					attackAffect.AllSpiritsHp,
					attackAffect.BuffVars,
					attackAffect.ImmunityVars
				});
				int valueOrDefault2 = dictionary2.GetValueOrDefault(text3);
				dictionary2[text3] = valueOrDefault2 + 1;
				if (dCIHdKHiPKW.TryGetValue(pet4, out SettlementObservationState value22) && attackAffect.IsPp)
				{
					value22.bpwutsBnTka = (byte[])attackAffect.PpVar.Clone();
				}
				if (!PWfHdFnMV1d.Add((text3, valueOrDefault2)))
				{
					continue;
				}
				if (attackAffect.BuffVars.Any(delegate(BuffInfo status)
				{
					bool flag91 = status.Id == 9;
					if (flag91)
					{
						byte buffType = status.BuffType;
						bool flag92 = (uint)(buffType - 1) <= 1u;
						flag91 = flag92;
					}
					return flag91;
				}))
				{
					wJBHdM9VhIT.Remove(pet4);
					if (flag15 && CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 345 && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss && pet4 == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ && pet4.E7RuUfi7sG6() != CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) && D5CHJuBwjRN(pet4) && attackAffect.BuffVars.Any((BuffInfo status) => (object)status != null && status.Id == 9 && status.BuffType == 1 && status.Cause == 1))
					{
						wJBHdM9VhIT[pet4] = new SeedDrain(CS_0024_003C_003E8__locals783.UDsuNyZFaA6, jj1HdVNt0Do, jj1HdVNt0Do, 0);
					}
				}
				if (attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0))
				{
					Pet p_3 = pet4;
					ushort hpLeft = attackAffect.HpVar.HpLeft;
					int? p_4 = ((attackAffect.HpVar.HpV < 0) ? new int?(CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO) : ((int?)null));
					XQrHJ6K2j63(p_3, hpLeft, p_4, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, attackAffect);
				}
				if (attackAffect.Id != CS_0024_003C_003E8__locals783.x8muNg57OdJ.OffenseId && attackAffect.HpVar.HpV < 0 && (attackAffect.HpVar.HitTimes > 0 || !attackAffect.IsPp))
				{
					p9RHdL9dcSk.Add(pet4);
					dictionary4[pet4] = CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO;
				}
				if (attackAffect.HpVar.HpV < 0 && attackAffect.RestrainType == 1)
				{
					NOvHd5X5Ktv.Add(pet4);
				}
				if (dCIHdKHiPKW.TryGetValue(pet4, out SettlementObservationState value23))
				{
					ApplyObservedStageChanges(value23, attackAffect.ProVars);
				}
				if (attackAffect.HasAllHp)
				{
					for (int num50 = 0; num50 < Math.Min(6, attackAffect.AllSpiritsHp.Count); num50++)
					{
						Pet p_5 = new Pet(attackAffect.Id, (byte)(num50 + 1));
						ushort p_6 = attackAffect.AllSpiritsHp[num50];
						num7 = CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO;
						object value17 = attackAffect;
						XQrHJ6K2j63(p_5, p_6, null, num7, value17, P_5: true);
					}
				}
			}
			continue;
			IL_3f10:
			int num51;
			flag = (byte)num51 != 0;
			if (flag)
			{
				goto IL_4c8f;
			}
			flag18 = (num4 == 0) & _003C_003Ec__DisplayClass96_25.YevuNLTd2CP;
			if (!flag18)
			{
				goto IL_4c89;
			}
			num2 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId;
			if (num2 <= 2134)
			{
				if (num2 > 1596)
				{
					if (num2 != 1762 && num2 != 1842 && num2 != 2134)
					{
						goto IL_40f6;
					}
				}
				else if (num2 != 1426 && num2 != 1438 && num2 != 1596)
				{
					flag16 = false;
					flag18 = false;
					flag = false;
					goto IL_4c8f;
				}
			}
			else if (num2 > 2623)
			{
				if (num2 - 2673 > 2 && num2 != 2684 && num2 != 3350)
				{
					goto IL_40f6;
				}
			}
			else if (num2 != 2137 && num2 != 2437 && num2 != 2623)
			{
				goto IL_40f6;
			}
			flag16 = true;
			goto IL_4ca4;
			IL_3d6d:
			int num56 = ((num4 == 0 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 3665 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && !_003C_003Ec__DisplayClass96_25.inpuN867ipd) ? 1 : 0);
			goto IL_3dba;
			IL_18b9:
			int num57;
			flag13 = (byte)num57 != 0;
			goto IL_196a;
			IL_1794:
			int num58 = (CS_0024_003C_003E8__locals783.WGuuNPEN18v ? (ImplicitContinuationCatalog.R9nHDm9Mgi4(CS_0024_003C_003E8__locals783.x8muNg57OdJ) ? 1 : 0) : 0);
			flag9 = (byte)num58 != 0;
			int num59 = ((CS_0024_003C_003E8__locals783.WGuuNPEN18v && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 2565 && CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.Weather == 1 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillBgFlag == 5) ? 1 : 0);
			flag10 = (byte)num59 != 0;
			flag11 = (object)CS_0024_003C_003E8__locals783.DsNuN0BBRaL != null && jj1HdVNt0Do > CS_0024_003C_003E8__locals783.DsNuN0BBRaL.nsIumVvLU2F() + CS_0024_003C_003E8__locals783.DsNuN0BBRaL.Windows.Max((ImplicitContinuationCatalog.Window w) => w.BjduZR6jWPa());
			int num60 = ((!flag58 && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss) ? (array8.Any((ImplicitContinuationCatalog.Window w) => w.owLuUgstFs4()) ? 1 : 0) : 0);
			flag12 = (byte)num60 != 0;
			flag8 = num40 == 1;
			if (!flag8)
			{
				if (!flag8)
				{
					num57 = 0;
					goto IL_18b9;
				}
			}
			else
			{
				num2 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId;
				if (num2 == 1842)
				{
					flag2 = true;
					flag8 = true;
				}
				else if (num2 == 2437)
				{
					flag2 = true;
					flag8 = true;
				}
				else
				{
					if (num2 != 2684)
					{
						flag2 = false;
						flag8 = false;
						flag13 = false;
						goto IL_196a;
					}
					flag2 = true;
					flag8 = true;
				}
			}
			num57 = (array8.Any((ImplicitContinuationCatalog.Window w) => CS_0024_003C_003E8__locals783.uPkuNGh2iBn.WrmuRuBAPkL.IsWindowActivated(w, CS_0024_003C_003E8__locals783.x8muNg57OdJ, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.x7auREHDk8J)) ? 1 : 0);
			goto IL_18b9;
			IL_3dba:
			flag2 = (byte)num56 != 0;
			if (!flag2)
			{
				flag18 = num4 == 0;
				if (flag18)
				{
					num2 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId;
					if (num2 > 2035)
					{
						if (num2 == 2398)
						{
							flag16 = true;
							flag18 = true;
							flag2 = true;
							num51 = 1;
						}
						else if (num2 == 2622)
						{
							flag16 = true;
							flag18 = true;
							flag2 = true;
							num51 = 1;
						}
						else
						{
							if (num2 != 2625)
							{
								flag16 = false;
								flag18 = false;
								flag2 = false;
								goto IL_1e88;
							}
							flag16 = true;
							flag18 = true;
							flag2 = true;
							num51 = 1;
						}
					}
					else if (num2 == 500)
					{
						flag16 = true;
						flag18 = true;
						flag2 = true;
						num51 = 1;
					}
					else if (num2 == 1734)
					{
						flag16 = true;
						flag18 = true;
						flag2 = true;
						num51 = 1;
					}
					else
					{
						if (num2 != 2035)
						{
							flag16 = false;
							flag18 = false;
							flag2 = false;
							goto IL_1e88;
						}
						flag16 = true;
						flag18 = true;
						flag2 = true;
						num51 = 1;
					}
					goto IL_3f10;
				}
				flag2 = flag18;
			}
			if (!flag2)
			{
				goto IL_1e88;
			}
			num51 = 1;
			goto IL_3f10;
			IL_1622:
			if (!CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) && (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 1636 || D5CHJuBwjRN(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ)))
			{
				int num61 = (B55HdDCcydT.TryGetValue(CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6(), out value9) ? ((value9.Item2 != CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId) ? 1 : 0) : 0);
				flag31 = (byte)num61 != 0;
				num17 = z0mHJmsHg6k(CS_0024_003C_003E8__locals783.x8muNg57OdJ, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e, CS_0024_003C_003E8__locals783.WGuuNPEN18v, flag7, flag31);
				if (num17 > 0)
				{
					Dictionary<(int, Pet, uint), int> dictionary18 = bfiHJsSnq9V;
					(int, Pet, uint) key12 = (CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId);
					int num62 = (MdqHJpyJloH[(text2, valueOrDefault)] = num17);
					int num64 = num62;
					num62 = (dictionary18[key12] = num64);
					int num66 = num62;
					i = num66;
				}
			}
			goto IL_1675;
			IL_1dd7:
			if (flag15 && ybfHdEaTBoe.Contains(CS_0024_003C_003E8__locals783.lkduNEuY3oo) && !CS_0024_003C_003E8__locals783.WGuuNPEN18v && !flag7)
			{
				flag17 = !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss && CS_0024_003C_003E8__locals783.x8muNg57OdJ.AttackAffects.Any(delegate(AttackAffect f)
				{
					if (f.Id == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.E7RuUfi7sG6() && f.Index == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.PR4umyUGuao())
					{
						if (f.HpVar.HpV == 0 && f.BuffVars.Count <= 0)
						{
							SpiritProps proVars = f.ProVars;
							if ((object)proVars != null)
							{
								proVars.Deconstruct(out var Pa, out var Pd, out var Ma, out var Md, out var Ve, out var Sp, out var Dp, out var Crit);
								if (Pa == 0 && Pd == 0 && Ma == 0 && Md == 0 && Ve == 0 && Sp == 0 && Dp == 0 && Crit == 0)
								{
									if (f.IsPp && CS_0024_003C_003E8__locals783.uPkuNGh2iBn.WrmuRuBAPkL.dCIHdKHiPKW.TryGetValue(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, out SettlementObservationState value36))
									{
										return f.PpVar.Zip(value36.bpwutsBnTka, (byte after, byte before) => after < before).Any((bool decreased) => decreased);
									}
									return false;
								}
							}
						}
						return true;
					}
					return false;
				});
				if (CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() != CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.MyUin || !CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.GetActionRequestTracker().HasDifferentAck(jj1HdVNt0Do, CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao(), CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId))
				{
					if (CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() != CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.MyUin || !CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.GetActionRequestTracker().HasMatchingRequestOrAck(jj1HdVNt0Do, CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao(), CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId))
					{
						if (flag17)
						{
							Func<AttackResInfo, bool> func = CS_0024_003C_003E8__locals783.uPkuNGh2iBn.WjCuRGqV7K4;
							if (func == null || !func(CS_0024_003C_003E8__locals783.x8muNg57OdJ))
							{
								flag15 = !CS_0024_003C_003E8__locals783.uPkuNGh2iBn.nbQuXNEc6PI(CS_0024_003C_003E8__locals783.x8muNg57OdJ);
								goto IL_1dea;
							}
						}
						flag15 = false;
					}
					else
					{
						flag15 = true;
					}
				}
				else
				{
					flag15 = false;
				}
			}
			goto IL_1dea;
			IL_1e88:
			num51 = ((_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 3965 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5) ? ((_003C_003Ec__DisplayClass96_25.YevuNLTd2CP || !D5CHJuBwjRN(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6)) ? 1 : 0) : 0);
			goto IL_3f10;
			IL_3231:
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 2941)
			{
				Cycle cycle10 = CS_0024_003C_003E8__locals783.DsNuN0BBRaL;
				num37 = (((object)cycle10 == null || !(cycle10.Target == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ)) ? 1 : 0);
			}
			else
			{
				num37 = 1;
			}
			goto IL_3d8d;
			IL_211e:
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 1596 && (CS_0024_003C_003E8__locals783.x8muNg57OdJ.MyImbuff & 0x8000) == 0)
			{
				IReadOnlySet<uint> readOnlySet2 = CS_0024_003C_003E8__locals783.uPkuNGh2iBn.G4juRSGawAH;
				if (readOnlySet2 == null || !readOnlySet2.Contains(CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6()))
				{
					value3 = uulHdYHZ3Y2.GetValueOrDefault((CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId));
					if (value3.cfLutn0xs8u() == 1 && !value3.eF4utWvI7Ac() && (CS_0024_003C_003E8__locals783.uPkuNGh2iBn.i3PuX2xOBGQ(s61HdnFXhll.GetValueOrDefault(CS_0024_003C_003E8__locals783.UDsuNyZFaA6)) || CS_0024_003C_003E8__locals783.uPkuNGh2iBn.i3PuX2xOBGQ(Li5HdalU8TS.GetValueOrDefault(CS_0024_003C_003E8__locals783.UDsuNyZFaA6))) && mHoHJ9tR8jk.TryGetValue((CS_0024_003C_003E8__locals783.UDsuNyZFaA6, 1593u), out Cycle value24) && jj1HdVNt0Do == value24.nsIumVvLU2F() + value24.Windows[0].BjduZR6jWPa())
					{
						lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO - 1, CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6(), CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao(), 1593u, value24.Windows[0].BjduZR6jWPa()));
					}
				}
			}
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 1760 && flag15 && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss)
			{
				LegHdrcF4b3.Add(CS_0024_003C_003E8__locals783.UDsuNyZFaA6);
			}
			eN0HJt3Ukjf(CS_0024_003C_003E8__locals783.x8muNg57OdJ, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, flag15, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e);
			if (flag15 && CS_0024_003C_003E8__locals783.uPkuNGh2iBn.x7auREHDk8J != null)
			{
				c4FHJhnMRIn(CS_0024_003C_003E8__locals783.x8muNg57OdJ, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.x7auREHDk8J);
			}
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.MyUsePp != 0 || CS_0024_003C_003E8__locals783.x8muNg57OdJ.OtherUsePp != 0)
			{
				using Dictionary<(Pet, uint), Cycle>.Enumerator enumerator18 = mHoHJ9tR8jk.GetEnumerator();
				while (enumerator18.MoveNext())
				{
					CallbackScope96_9 CS_0024_003C_003E8__locals784 = new CallbackScope96_9();
					enumerator18.Current.Deconstruct(out key, out value2);
					CS_0024_003C_003E8__locals784.mNkuNdCWbUg = key;
					Cycle cycle11 = value2;
					if (LAiHJVYstcs(CS_0024_003C_003E8__locals783.x8muNg57OdJ, CS_0024_003C_003E8__locals784.mNkuNdCWbUg.Item1, cycle11.Target) && cycle11.nsIumVvLU2F() < jj1HdVNt0Do && D5CHJuBwjRN(CS_0024_003C_003E8__locals784.mNkuNdCWbUg.Item1) && D5CHJuBwjRN(cycle11.Target))
					{
						CS_0024_003C_003E8__locals784.m7ruNYXtaPC = (int)(jj1HdVNt0Do - cycle11.nsIumVvLU2F());
						if (cycle11.Windows.Any((ImplicitContinuationCatalog.Window w) => XYwHJ3VK46S(CS_0024_003C_003E8__locals784.mNkuNdCWbUg.Item2, w) && CS_0024_003C_003E8__locals784.m7ruNYXtaPC <= w.BjduZR6jWPa()))
						{
							(dictionary6 ?? (dictionary6 = new Dictionary<(Pet, uint), (int, int, Pet, AttackResInfo)>())).TryAdd(CS_0024_003C_003E8__locals784.mNkuNdCWbUg, (CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals784.m7ruNYXtaPC, cycle11.Target, CS_0024_003C_003E8__locals783.x8muNg57OdJ));
						}
					}
				}
			}
			skillType = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType;
			if (skillType == 1)
			{
				flag = true;
			}
			else
			{
				if (skillType != 5)
				{
					flag = false;
					goto IL_3bb1;
				}
				flag = true;
			}
			if (!CombatModel.t4ggvr3bS3v(CS_0024_003C_003E8__locals783.x8muNg57OdJ))
			{
				if (D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) && dCIHdKHiPKW.TryGetValue(CS_0024_003C_003E8__locals783.UDsuNyZFaA6, out value4))
				{
					value4.FBWutNGfuRt = CS_0024_003C_003E8__locals783.x8muNg57OdJ.MyDetreat;
					value4.oLout9h1G1Q = CS_0024_003C_003E8__locals783.x8muNg57OdJ.MyUsePp != 0;
					value4.dtout2hoZO3 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.MyIntensify;
				}
				if (D5CHJuBwjRN(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ) && dCIHdKHiPKW.TryGetValue(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, out value6))
				{
					value6.FBWutNGfuRt = CS_0024_003C_003E8__locals783.x8muNg57OdJ.OtherDetreat;
					value6.oLout9h1G1Q = CS_0024_003C_003E8__locals783.x8muNg57OdJ.OtherUsePp != 0;
					byte? b5 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.prJgId3AQo6();
					if (b5.HasValue)
					{
						byte valueOrDefault3 = b5.GetValueOrDefault();
						value6.dtout2hoZO3 = valueOrDefault3;
					}
				}
			}
			goto IL_3bb1;
			IL_1dea:
			int num67;
			if (skillEvidence == null)
			{
				num67 = 0;
			}
			else
			{
				num67 = (skillEvidence.Uq6gCUa7NrW(CS_0024_003C_003E8__locals783.x8muNg57OdJ) ? 1 : 0);
			}
			flag20 = (byte)num67 != 0;
			if (flag20)
			{
				flag15 = false;
			}
			if (!flag20)
			{
				if (!flag15)
				{
					Func<AttackResInfo, bool> func2 = CS_0024_003C_003E8__locals783.uPkuNGh2iBn.WjCuRGqV7K4;
					if ((func2 != null && func2(CS_0024_003C_003E8__locals783.x8muNg57OdJ)) || CS_0024_003C_003E8__locals783.uPkuNGh2iBn.nbQuXNEc6PI(CS_0024_003C_003E8__locals783.x8muNg57OdJ))
					{
						goto IL_1ffd;
					}
				}
				skillType = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType;
				if (skillType >= 1 && skillType <= 4 && (flag15 || CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType != 1 || (array8.Length == 0 && (!CombatModel.t4ggvr3bS3v(CS_0024_003C_003E8__locals783.x8muNg57OdJ) || CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss))))
				{
					if (B55HdDCcydT.TryAdd(CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6(), (CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId)) && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 1)
					{
						s61HdnFXhll[CS_0024_003C_003E8__locals783.UDsuNyZFaA6] = (CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.x8muNg57OdJ.MyImbuff, CS_0024_003C_003E8__locals783.x8muNg57OdJ.MyImdebuff);
						tuple3 = (CS_0024_003C_003E8__locals783.UDsuNyZFaA6, 3736u);
						if (mHoHJ9tR8jk.TryGetValue(tuple3, out value10) && value10.nsIumVvLU2F() + 1 == jj1HdVNt0Do)
						{
							int num68 = (CS_0024_003C_003E8__locals783.PFnuNuInuD7 ? 1 : (CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss ? 1 : 0));
							if ((num68 | (CS_0024_003C_003E8__locals783.WGuuNPEN18v ? 1 : 0)) != 0 && !zTEHd0lsHK8.Contains(tuple3))
							{
								flag34 = WCHHdu4c5Ur?.xmKgUmDnQNx().Any((FightSettlementContext.Death d) => d.PEfEcC9EoTD() && d.iAFEcjNFDrF() != CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() && d.WQTEcabDvPS() == CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO && d.PSPEclgDSJi() == CS_0024_003C_003E8__locals783.x8muNg57OdJ) ?? false;
								List<ContinuationEffectNotice> list6 = lcWHd3NQSMB;
								ContinuationEffectNotice continuationEffectNotice = new ContinuationEffectNotice(jj1HdVNt0Do, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6(), CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao(), tuple3.Item2, 1);
								continuationEffectNotice.P66g2uGGp8c(flag34 ? CS_0024_003C_003E8__locals783.x8muNg57OdJ : null);
								list6.Add(continuationEffectNotice);
								mHoHJ9tR8jk.Remove(tuple3);
							}
						}
						if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId != 0 && (CS_0024_003C_003E8__locals783.PFnuNuInuD7 || CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss || (CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsHurt && !flag58)) && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ))
						{
							if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId != 2137)
							{
								Cycle valueOrDefault4 = mHoHJ9tR8jk.GetValueOrDefault((CS_0024_003C_003E8__locals783.UDsuNyZFaA6, 2137u));
								if ((((object)valueOrDefault4 == null) ? ((uint?)null) : new uint?(valueOrDefault4.nsIumVvLU2F() + 1)) == jj1HdVNt0Do)
								{
									owTHdxU5GaC.Add(CS_0024_003C_003E8__locals783.UDsuNyZFaA6);
								}
							}
							Li5HdalU8TS[CS_0024_003C_003E8__locals783.yvDuNHkSnbZ] = (CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.x8muNg57OdJ.OtherImbuff, CS_0024_003C_003E8__locals783.x8muNg57OdJ.OtherImdebuff);
							if (CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() == CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.MyUin)
							{
								attackResInfo = CS_0024_003C_003E8__locals783.x8muNg57OdJ;
							}
							else
							{
								attackResInfo2 = CS_0024_003C_003E8__locals783.x8muNg57OdJ;
							}
							if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss && CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsHurt && mHoHJ9tR8jk.TryGetValue((CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, 1758u), out Cycle value25) && value25.nsIumVvLU2F() + 1 == jj1HdVNt0Do)
							{
								qndHdcN1gjv.TryAdd(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, CS_0024_003C_003E8__locals783.x8muNg57OdJ);
							}
							fightSettlementContext = WCHHdu4c5Ur;
							if (fightSettlementContext != null && fightSettlementContext.ghFgUQqgkFF())
							{
								foreach (KeyValuePair<(Pet, uint), Cycle> item7 in mHoHJ9tR8jk)
								{
									item7.Deconstruct(out key, out value2);
									(Pet, uint) tuple15 = key;
									Pet item = tuple15.Item1;
									uint item2 = tuple15.Item2;
									Cycle cycle12 = value2;
									CallbackScope96_7 CS_0024_003C_003E8__locals785 = new CallbackScope96_7();
									if (item != CS_0024_003C_003E8__locals783.yvDuNHkSnbZ || cycle12.Target != CS_0024_003C_003E8__locals783.UDsuNyZFaA6 || jj1HdVNt0Do <= cycle12.nsIumVvLU2F() || !CS_0024_003C_003E8__locals783.uPkuNGh2iBn.DKuuXw4p6fw(item2, cycle12))
									{
										continue;
									}
									CS_0024_003C_003E8__locals785.dyCuNx5DNJ6 = (int)(jj1HdVNt0Do - cycle12.nsIumVvLU2F());
									if (cycle12.Windows.Any((ImplicitContinuationCatalog.Window w) => w.MEUuZpasecd() && w.TouuUSQ3Rsl() && CS_0024_003C_003E8__locals785.dyCuNx5DNJ6 <= w.BjduZR6jWPa()))
									{
										ContinuationEffectNotice continuationEffectNotice2 = new ContinuationEffectNotice(jj1HdVNt0Do, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, item.E7RuUfi7sG6(), item.PR4umyUGuao(), item2, CS_0024_003C_003E8__locals785.dyCuNx5DNJ6);
										if (fightSettlementContext.KI5gUvN5i5W(continuationEffectNotice2))
										{
											(list ?? (list = new List<ContinuationEffectNotice>())).Add(continuationEffectNotice2);
										}
									}
								}
							}
							if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsHurt && CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() != CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.E7RuUfi7sG6())
							{
								if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId != 2565)
								{
									CS_0024_003C_003E8__locals783.uPkuNGh2iBn.DFBuXRCUC6o(CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, CS_0024_003C_003E8__locals783.x8muNg57OdJ);
								}
								CS_0024_003C_003E8__locals783.uPkuNGh2iBn.DFBuXRCUC6o(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.x8muNg57OdJ);
							}
						}
					}
					if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 1)
					{
						gX3Hd8fXr30[CS_0024_003C_003E8__locals783.UDsuNyZFaA6] = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId;
					}
				}
			}
			goto IL_1ffd;
			IL_13a2:
			int num69;
			CS_0024_003C_003E8__locals783.noquNKDY0mS = (byte)num69 != 0;
			flag7 = CS_0024_003C_003E8__locals783.uPkuNGh2iBn.sZhuXQFeMge(CS_0024_003C_003E8__locals783.x8muNg57OdJ);
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 3405 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 5 && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss && num40 == 0 && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) && (CS_0024_003C_003E8__locals783.x8muNg57OdJ.MyImbuff & 0x8000) == 0 && (CS_0024_003C_003E8__locals783.uPkuNGh2iBn.i3PuX2xOBGQ(s61HdnFXhll.GetValueOrDefault(CS_0024_003C_003E8__locals783.UDsuNyZFaA6)) || CS_0024_003C_003E8__locals783.uPkuNGh2iBn.i3PuX2xOBGQ(Li5HdalU8TS.GetValueOrDefault(CS_0024_003C_003E8__locals783.UDsuNyZFaA6))))
			{
				List<SpiritState> list7 = ((CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() != CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.MyUin) ? CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.RivalSpirits : CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.MySpirits);
				spiritState3 = BattleState.Find(list7, CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao());
				if (spiritState3 != null && spiritState3.FieldStatusKnown && (spiritState3.ImmuneStatus & 0x8000) != 0)
				{
					guardState2 = spiritState3.GuardEffects.GetValueOrDefault(CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId);
					if (guardState2 != null && guardState2.Turns == 1 && !guardState2.Permanent && !guardState2.CountdownUnknown && guardState2.StartedAtRound + 1 == jj1HdVNt0Do)
					{
						Dictionary<(int, Pet, uint), int> dictionary19 = bfiHJsSnq9V;
						(int, Pet, uint) key13 = (CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId);
						int num62 = (MdqHJpyJloH[(text2, valueOrDefault)] = 1);
						int num64 = num62;
						num62 = (dictionary19[key13] = num64);
						int num66 = num62;
						i = num66;
					}
				}
			}
			flag2 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 1;
			if (flag2)
			{
				num2 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId;
				if (num2 == 1636)
				{
					flag = true;
					flag2 = true;
					flag8 = true;
				}
				else
				{
					if (num2 != 2038 && num2 != 3898)
					{
						flag = false;
						flag2 = false;
						flag8 = false;
						goto IL_14ee;
					}
					flag = true;
					flag2 = true;
					flag8 = true;
				}
				goto IL_1622;
			}
			flag8 = flag2;
			if (!flag8)
			{
				goto IL_14ee;
			}
			goto IL_161e;
			IL_1675:
			skillType = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType;
			if (skillType == 1)
			{
				flag8 = true;
			}
			else
			{
				if (skillType != 3)
				{
					flag8 = false;
					goto IL_1794;
				}
				flag8 = true;
			}
			if (!D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6))
			{
				goto IL_1794;
			}
			int num72 = ((LgCHJkMWuuR.TryGetValue((CS_0024_003C_003E8__locals783.UDsuNyZFaA6, 1636u), out value5) && value5.Item2 + 1 == jj1HdVNt0Do && aDYHdlvWMa7 == 7) ? 1 : 0);
			flag8 = (byte)num72 != 0;
			if (!flag8)
			{
				if (!flag8)
				{
					goto IL_1760;
				}
			}
			else
			{
				skillType = CS_0024_003C_003E8__locals783.x8muNg57OdJ.Weather;
				if (skillType == 0)
				{
					flag2 = true;
					flag8 = true;
				}
				else
				{
					if (skillType != 7)
					{
						flag2 = false;
						flag8 = false;
						goto IL_1760;
					}
					flag2 = true;
					flag8 = true;
				}
			}
			if (((CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 3) | CS_0024_003C_003E8__locals783.WGuuNPEN18v) || (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId != 1636 && num40 == 1 && (CS_0024_003C_003E8__locals783.PFnuNuInuD7 || CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsHurt || !CS_0024_003C_003E8__locals783.uPkuNGh2iBn.N72uRo1XVca.Take(CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO - 1).Any(delegate(AttackResInfo x)
			{
				if (x.OffenseId == CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6())
				{
					byte skillType2 = x.SkillType;
					if (skillType2 >= 1)
					{
						return skillType2 <= 4;
					}
					return false;
				}
				return false;
			}))))
			{
				lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6(), CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao(), 1636u, 1));
			}
			goto IL_1760;
			IL_161e:
			if (flag8)
			{
				goto IL_1622;
			}
			goto IL_1675;
			IL_4c89:
			flag = flag18;
			goto IL_4c8f;
			IL_196a:
			flag14 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 2134 && CS_0024_003C_003E8__locals783.uPkuNGh2iBn.nbQuXNEc6PI(CS_0024_003C_003E8__locals783.x8muNg57OdJ);
			int num73;
			bool flag73;
			bool flag74;
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId != 2622)
			{
				num73 = ((!flag73 && !flag14 && !qraHJaQ9jyT(CS_0024_003C_003E8__locals783.x8muNg57OdJ) && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 1 && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) && (!CS_0024_003C_003E8__locals783.noquNKDY0mS || flag13 || flag9 || flag10) && (num40 == 1 || flag7) && (!gWtHdgXavVQ.Contains(CS_0024_003C_003E8__locals783.lkduNEuY3oo) | CS_0024_003C_003E8__locals783.PFnuNuInuD7 | CS_0024_003C_003E8__locals783.WGuuNPEN18v) && (CS_0024_003C_003E8__locals783.PFnuNuInuD7 || flag12 || CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss || flag13 || flag4 || flag9 || flag10 || flag74 || (flag5 && (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 1749 || !CombatModel.t4ggvr3bS3v(CS_0024_003C_003E8__locals783.x8muNg57OdJ)))) && ((((object)CS_0024_003C_003E8__locals783.DsNuN0BBRaL == null || flag7) | CS_0024_003C_003E8__locals783.WGuuNPEN18v) || flag11 || flag13 || flag74 || flag4 || (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId != 1097 && (CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss || (CS_0024_003C_003E8__locals783.PFnuNuInuD7 && !array8.Any(delegate(ImplicitContinuationCatalog.Window w)
				{
					bool flag91 = w.acAuUEp9k0n();
					if (!flag91)
					{
						BroadcastContinuationKind kind = w.Kind;
						bool flag92 = (uint)(kind - 3) <= 1u;
						flag91 = flag92;
					}
					return flag91;
				})) || (CS_0024_003C_003E8__locals783.PFnuNuInuD7 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 3665) || (CS_0024_003C_003E8__locals783.PFnuNuInuD7 && ImplicitContinuationCatalog.WGBHDZiuZxy(CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId) > 0))))) ? 1 : 0);
			}
			else if (!D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) || flag56)
			{
				num73 = 0;
			}
			else if (!q1mHJ7JZiGL(CS_0024_003C_003E8__locals783.x8muNg57OdJ) && (a101Primary == null || !a101Primary(CS_0024_003C_003E8__locals783.x8muNg57OdJ)))
			{
				int num74 = ((CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 1 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SuperformType == 0 && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss) ? 1 : 0);
				num73 = (((num74 & (CS_0024_003C_003E8__locals783.PFnuNuInuD7 ? 1 : 0)) != 0) ? ((CS_0024_003C_003E8__locals783.WGuuNPEN18v || flag7) ? 1 : 0) : 0);
			}
			else
			{
				num73 = 1;
			}
			flag15 = (byte)num73 != 0;
			if (flag6 && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) && !flag56)
			{
				flag15 = true;
			}
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 2035)
			{
				flag15 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 1 && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) && !flag56 && ((CS_0024_003C_003E8__locals783.WGuuNPEN18v | CS_0024_003C_003E8__locals783.PFnuNuInuD7) || flag7 || CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss) && (CS_0024_003C_003E8__locals783.uPkuNGh2iBn.foxuR6YbkgY?.IsConfirmedPrimary(CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6(), CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao(), CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId) ?? false);
			}
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 2591 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 1 && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) && !flag56 && num40 == 1 && (CS_0024_003C_003E8__locals783.WGuuNPEN18v || (CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss && CS_0024_003C_003E8__locals783.x8muNg57OdJ.Weather == 16 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillBgFlag >= 2) || gOYHJ8Oe05H(CS_0024_003C_003E8__locals783.x8muNg57OdJ)))
			{
				flag15 = true;
			}
			bool flag75;
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 3494 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 1 && num40 == 1 && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) && !flag56 && CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() != CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.E7RuUfi7sG6() && !B55HdDCcydT.ContainsKey(CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6()))
			{
				int num75;
				if (CS_0024_003C_003E8__locals783.WGuuNPEN18v)
				{
					num75 = 1;
				}
				else
				{
					num75 = ((CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.Weather == 14 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillBgFlag == 3) ? 1 : 0);
				}
				if ((num75 | (flag75 ? 1 : 0)) != 0 || CS_0024_003C_003E8__locals783.x8muNg57OdJ.AttackAffects.Any(delegate(AttackAffect f)
				{
					if (f.Id == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.E7RuUfi7sG6() && f.Index == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.PR4umyUGuao())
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
					flag15 = true;
				}
			}
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 2939)
			{
				flag15 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 1 && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) && !flag56 && (CS_0024_003C_003E8__locals783.WGuuNPEN18v || flag7 || (CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.Weather == 10 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillBgFlag == 6) || CS_0024_003C_003E8__locals783.x8muNg57OdJ.AttackAffects.Any(delegate(AttackAffect f)
				{
					if (f.Id == CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() && f.Index == CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao())
					{
						HpVar hpVar = f.HpVar;
						if ((object)hpVar != null && hpVar.HitTimes > 0)
						{
							return hpVar.HpV > 0;
						}
						return false;
					}
					return false;
				}));
			}
			if (!T2yHdHMs6bA.Contains(CS_0024_003C_003E8__locals783.lkduNEuY3oo))
			{
				goto IL_1dd7;
			}
			if (!D5CHJuBwjRN(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ))
			{
				flag15 = false;
			}
			else
			{
				if (CS_0024_003C_003E8__locals783.WGuuNPEN18v || flag7 || CS_0024_003C_003E8__locals783.PFnuNuInuD7)
				{
					goto IL_1dd7;
				}
				flag15 = false;
			}
			goto IL_1dea;
			IL_7d69:
			flag26 = (byte)num43 != 0;
			if (num42 != 0 && p9RHdL9dcSk.Contains(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) && b2.HasValue && b2.GetValueOrDefault() > 0 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.OtherDetreat == 0)
			{
				fKgHd4scq9d[CS_0024_003C_003E8__locals783.x8muNg57OdJ] = (0, jj1HdVNt0Do);
			}
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 2711 && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.yvDuNHkSnbZ) && !p9RHdL9dcSk.Contains(CS_0024_003C_003E8__locals783.UDsuNyZFaA6))
			{
				int? num76 = flameLayersAt?.Invoke(CS_0024_003C_003E8__locals783.x8muNg57OdJ);
				num7 = num76;
				if (num7.HasValue)
				{
					num11 = num7.GetValueOrDefault();
					if (b2.HasValue)
					{
						b3 = b2.GetValueOrDefault();
						int num77 = ((b3 != 0) ? b3 : 100);
						num12 = num77;
						num13 = 15 + 5 * num11;
						if (!flag26 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.OtherDetreat > 0 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.OtherDetreat < num12 && Math.Abs(100 * CS_0024_003C_003E8__locals783.x8muNg57OdJ.OtherDetreat - num12 * (100 - num13)) < 100)
						{
							num3 = num13;
							fKgHd4scq9d[CS_0024_003C_003E8__locals783.x8muNg57OdJ] = (num13, jj1HdVNt0Do);
							array = array8;
						}
						else if (flag26 && (object)CS_0024_003C_003E8__locals783.DsNuN0BBRaL != null && jj1HdVNt0Do == CS_0024_003C_003E8__locals783.DsNuN0BBRaL.nsIumVvLU2F() + CS_0024_003C_003E8__locals783.DsNuN0BBRaL.Windows[0].BjduZR6jWPa() && CS_0024_003C_003E8__locals783.x8muNg57OdJ.OtherDetreat == CS_0024_003C_003E8__locals783.DsNuN0BBRaL.FySumjyMXFt() && CS_0024_003C_003E8__locals783.DsNuN0BBRaL.hG4umRBA8tb() == num13)
						{
							Dictionary<(Pet, uint), Cycle> dictionary20 = mHoHJ9tR8jk;
							(Pet, uint) key14 = CS_0024_003C_003E8__locals783.lkduNEuY3oo;
							Cycle cycle13 = CS_0024_003C_003E8__locals783.DsNuN0BBRaL.V04um7Hdxhs();
							cycle13.pkrum97c3yk(jj1HdVNt0Do);
							dictionary20[key14] = cycle13;
						}
					}
				}
			}
			int num78 = ((CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 2684 && array.Length == 0 && !flag11 && (object)CS_0024_003C_003E8__locals783.DsNuN0BBRaL != null && CS_0024_003C_003E8__locals783.DsNuN0BBRaL.FySumjyMXFt() > 0 && CS_0024_003C_003E8__locals783.DsNuN0BBRaL.Target == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ) ? ((CS_0024_003C_003E8__locals783.x8muNg57OdJ.OtherDetreat == CS_0024_003C_003E8__locals783.DsNuN0BBRaL.FySumjyMXFt()) ? 1 : 0) : 0);
			flag27 = (byte)num78 != 0;
			int num79 = ((CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 2675 && array.Length == 0) ? (((object)CS_0024_003C_003E8__locals783.DsNuN0BBRaL != null) ? (CS_0024_003C_003E8__locals783.DsNuN0BBRaL.RjyumAITCYQ() ? 1 : 0) : 0) : 0);
			flag28 = (byte)num79 != 0;
			int num80 = ((ImplicitContinuationCatalog.LZqHD2L9Lr4(CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId) && (object)CS_0024_003C_003E8__locals783.DsNuN0BBRaL != null && CS_0024_003C_003E8__locals783.DsNuN0BBRaL.Target == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ) ? (CS_0024_003C_003E8__locals783.DsNuN0BBRaL.Windows.Any((ImplicitContinuationCatalog.Window w) => XYwHJ3VK46S(CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId, w) && CS_0024_003C_003E8__locals783.uPkuNGh2iBn.WrmuRuBAPkL.jj1HdVNt0Do <= CS_0024_003C_003E8__locals783.DsNuN0BBRaL.nsIumVvLU2F() + w.BjduZR6jWPa()) ? 1 : 0) : 0);
			flag29 = (byte)num80 != 0;
			flag30 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 2625 && array.Length == 0 && (object)CS_0024_003C_003E8__locals783.DsNuN0BBRaL != null && GT1HJGilTnx(CS_0024_003C_003E8__locals783.DsNuN0BBRaL) && (CS_0024_003C_003E8__locals783.DsNuN0BBRaL.RjyumAITCYQ() || !flag11);
			if (!flag26 && !flag27 && !flag28 && !flag30 && !flag29 && CS_0024_003C_003E8__locals783.DsNuN0BBRaL?.nsIumVvLU2F() != jj1HdVNt0Do)
			{
				if (array.Length == 0)
				{
					flag8 = flag11;
					if (flag8)
					{
						goto IL_3efa;
					}
					flag2 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId != 3666;
					if (flag2)
					{
						num2 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId;
						if (num2 == 2591)
						{
							flag = true;
							flag2 = false;
							num37 = 0;
						}
						else
						{
							if (num2 != 3198)
							{
								flag = false;
								flag2 = true;
								goto IL_3231;
							}
							flag = true;
							flag2 = false;
							num37 = 0;
						}
					}
					else
					{
						if (flag2)
						{
							goto IL_3231;
						}
						num37 = 0;
					}
					goto IL_3d8d;
				}
				if (array.Any((ImplicitContinuationCatalog.Window w) => w.Effect == "weakness"))
				{
					array3 = mHoHJ9tR8jk.Where(delegate(KeyValuePair<(Pet, uint), Cycle> row)
					{
						(Pet, uint) key23 = row.Key;
						(Pet, uint) tuple37 = CS_0024_003C_003E8__locals783.lkduNEuY3oo;
						return (key23.Item1 != tuple37.Item1 || key23.Item2 != tuple37.Item2) && row.Value.Target == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ && row.Value.Windows.Any((ImplicitContinuationCatalog.Window w) => w.Effect == "weakness");
					}).Select(delegate(KeyValuePair<(Pet, uint), Cycle> row)
					{
						KeyValuePair<(Pet, uint), Cycle> keyValuePair2 = row;
						return keyValuePair2.Key;
					}).ToArray();
					for (i = 0; i < array3.Length; i++)
					{
						tuple4 = array3[i];
						cycle2 = mHoHJ9tR8jk[tuple4];
						array4 = cycle2.Windows.Where((ImplicitContinuationCatalog.Window w) => w.Effect != "weakness").ToArray();
						if (array4.Length != 0)
						{
							Dictionary<(Pet, uint), Cycle> dictionary21 = mHoHJ9tR8jk;
							(Pet, uint) key15 = tuple4;
							Cycle cycle14 = cycle2.V04um7Hdxhs();
							cycle14.Windows = array4;
							dictionary21[key15] = cycle14;
						}
						else
						{
							mHoHJ9tR8jk.Remove(tuple4);
						}
					}
				}
				cycle = new Cycle(P_3: (byte)(array.Any((ImplicitContinuationCatalog.Window w) => w.jm1uZAAbV8u() || w.K6buZ2HK8y7() == ImplicitContinuationCatalog.ActivationCondition.ShirleyFogReduction) ? ((CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId != 2436) ? CS_0024_003C_003E8__locals783.x8muNg57OdJ.OtherDetreat : 65) : 0), P_0: jj1HdVNt0Do, P_1: CS_0024_003C_003E8__locals783.yvDuNHkSnbZ, P_2: array, P_4: 0, P_5: 0u, P_6: num3);
				if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 3228)
				{
					List<SpiritState> list8 = ((CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() == CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.MyUin) ? CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.MySpirits : CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.RivalSpirits);
					spiritState = BattleState.Find(list8, CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao());
					List<SpiritState> list9 = ((CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.E7RuUfi7sG6() != CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.MyUin) ? CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.RivalSpirits : CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.MySpirits);
					spiritState2 = BattleState.Find(list9, CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.PR4umyUGuao());
					flag22 = (spiritState != null && spiritState.BaiDuo >= 5) || (spiritState != null && spiritState.BaiDuo == 4 && spiritState2 != null && spiritState2.Id != 0 && !spiritState.BaiDuoTargets.Contains((spiritState2.Index, spiritState2.Id)));
					Cycle cycle15 = cycle.V04um7Hdxhs();
					cycle15.zrMutu73RO8((!flag22) ? 1 : 2);
					cycle = cycle15;
				}
				mHoHJ9tR8jk[CS_0024_003C_003E8__locals783.lkduNEuY3oo] = cycle;
				if (CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 1880 && CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO != 1)
				{
					mHoHJ9tR8jk.Remove(CS_0024_003C_003E8__locals783.lkduNEuY3oo);
				}
			}
			goto IL_915a;
			IL_40f6:
			flag16 = false;
			goto IL_4ca4;
			IL_9482:
			if (readout.FUNutVCsVRU() && T2yHdHMs6bA.Contains(CS_0024_003C_003E8__locals783.lkduNEuY3oo) && ((object)CS_0024_003C_003E8__locals783.DsNuN0BBRaL == null || readout.cfLutn0xs8u() == 0))
			{
				value3 = readout;
				value3.NxxutqjokLO(P_0: true);
				readout = value3;
			}
			in4Hded3EHN[(text2, valueOrDefault)] = readout;
			uulHdYHZ3Y2[(CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId)] = readout;
			goto IL_211e;
			IL_915a:
			flag25 = !iFpHdJSA6hV.Add(CS_0024_003C_003E8__locals783.lkduNEuY3oo);
			readout = new Readout(0, flag25, flag25 && ImplicitContinuationCatalog.LZqHD2L9Lr4(CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId));
			goto IL_9482;
			IL_31fa:
			if ((flag21 & _003C_003Ec__DisplayClass96_25.YevuNLTd2CP) && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ != null && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsHurt && D5CHJuBwjRN(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6) && ImplicitContinuationCatalog.cDjHDUv3Zhx(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId) == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.MyImbuff)
			{
				List<SpiritState> list10 = ((_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6.E7RuUfi7sG6() != _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.jgVuR0qj55e.MyUin) ? _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.jgVuR0qj55e.RivalSpirits : _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.jgVuR0qj55e.MySpirits);
				spiritState4 = BattleState.Find(list10, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6.PR4umyUGuao());
				if (spiritState4 != null && spiritState4.FieldStatusKnown && (spiritState4.ImmuneStatus & 0x8000) != 0)
				{
					guardState3 = spiritState4.GuardEffects.GetValueOrDefault(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId);
					if (guardState3 != null && guardState3.Turns == 1 && !guardState3.Permanent && !guardState3.CountdownUnknown && guardState3.ElapsedTurns > 0 && guardState3.StartedAtRound == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.BOrutoP1rO1() && guardState3.LastSettledRound < jj1HdVNt0Do)
					{
						num4 = ImplicitContinuationCatalog.OTFHDqtTUMT(guardState3) + 1;
						flag21 = false;
					}
				}
			}
			int num81 = ((num4 == 0 && !_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.IsMiss && CombatModel.t4ggvr3bS3v(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ) && !_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.PFnuNuInuD7) ? 1 : 0);
			flag23 = (byte)num81 != 0;
			broadcastContinuationKind = array2.FirstOrDefault()?.Kind ?? BroadcastContinuationKind.ImplicitSettlement;
			if (num4 > 0 && (object)_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL != null && broadcastContinuationKind == BroadcastContinuationKind.ConditionalSettlement)
			{
				num16 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.dJ2ummLotxr() + ((_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.LyaumCmUiXL() != jj1HdVNt0Do) ? 1 : 0);
				Dictionary<(Pet, uint), Cycle> dictionary22 = mHoHJ9tR8jk;
				(Pet, uint) key16 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.lkduNEuY3oo;
				Cycle cycle16 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.V04um7Hdxhs();
				cycle16.eI9umtCeDGv(num16);
				cycle16.WB9umhkv2JE(jj1HdVNt0Do);
				dictionary22[key16] = cycle16;
				num4 = num16;
			}
			if (num4 > 0 && broadcastContinuationKind == BroadcastContinuationKind.DelayedSettlement)
			{
				num4 = 1;
			}
			flag24 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 3228 && (object)_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL != null;
			_003C_003Ec__DisplayClass96_25.anfuNONjZTw = (int)(flag24 ? (jj1HdVNt0Do - _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.nsIumVvLU2F()) : 0);
			if (_003C_003Ec__DisplayClass96_25.anfuNONjZTw > 0 && num4 == 0 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL.Windows.Any((ImplicitContinuationCatalog.Window w) => _003C_003Ec__DisplayClass96_25.anfuNONjZTw <= w.BjduZR6jWPa()))
			{
				num4 = _003C_003Ec__DisplayClass96_25.anfuNONjZTw;
			}
			int num82 = ((!flag73 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 1 && num40 == 1) ? 1 : 0);
			flag19 = (num82 & (flag12 ? 1 : 0)) != 0 && !_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.noquNKDY0mS && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.N72uRo1XVca.Count(delegate(AttackResInfo x)
			{
				if (x.OffenseId == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6.E7RuUfi7sG6())
				{
					byte skillType2 = x.SkillType;
					if (skillType2 >= 1)
					{
						return skillType2 <= 4;
					}
					return false;
				}
				return false;
			}) == 1 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.N72uRo1XVca.Take(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.uPkuNGh2iBn.a6tuRP0sHdO - 1).Any((AttackResInfo x) => x.OffenseId == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6.E7RuUfi7sG6() && x.OffenseIndex == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6.PR4umyUGuao() && x.SkillId == _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId && x.SkillType == 5);
			i = num4;
			int num83 = ((_003C_003Ec__DisplayClass96_25.YevuNLTd2CP && (gWtHdgXavVQ.Contains(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.lkduNEuY3oo) || (flag21 && !_003C_003Ec__DisplayClass96_25.inpuN867ipd))) ? 1 : 0);
			int num84 = (((num83 | (flag23 ? 1 : 0)) != 0 || (flag73 && num4 == 0)) ? 1 : 0);
			flag8 = (byte)num84 != 0;
			if (!flag8)
			{
				flag18 = num4 == 0;
				if (flag18)
				{
					num2 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId;
					if (num2 > 2941)
					{
						if (num2 == 3198)
						{
							flag16 = true;
							flag18 = true;
							flag8 = true;
							num56 = 1;
						}
						else
						{
							if (num2 != 3229 && num2 != 3791)
							{
								flag16 = false;
								flag18 = false;
								flag8 = false;
								goto IL_3d6d;
							}
							flag16 = true;
							flag18 = true;
							flag8 = true;
							num56 = 1;
						}
					}
					else if (num2 == 2591)
					{
						flag16 = true;
						flag18 = true;
						flag8 = true;
						num56 = 1;
					}
					else
					{
						if (num2 != 2939 && num2 != 2941)
						{
							flag16 = false;
							flag18 = false;
							flag8 = false;
							goto IL_3d6d;
						}
						flag16 = true;
						flag18 = true;
						flag8 = true;
						num56 = 1;
					}
					goto IL_3dba;
				}
				flag8 = flag18;
			}
			if (!flag8)
			{
				goto IL_3d6d;
			}
			num56 = 1;
			goto IL_3dba;
			IL_4c8f:
			readout = new Readout(i, P_1: true, flag, broadcastContinuationKind, flag19);
			if (_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5 && (HipHJgbLOQw(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL) || sZKHJAmorZs.ContainsKey(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.lkduNEuY3oo) || _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 3228))
			{
				readout = new Readout(0, P_1: true, P_2: true);
			}
			if (((_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 1758 && _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5) & _003C_003Ec__DisplayClass96_25.YevuNLTd2CP) && num4 == 1 && (object)_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL != null)
			{
				qndHdcN1gjv.TryAdd(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.UDsuNyZFaA6, _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ);
				value3 = readout;
				value3.NxxutqjokLO(P_0: true);
				readout = value3;
			}
			flag = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillType == 5;
			if (flag)
			{
				num2 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId;
				int num85;
				if (num2 == 1661 || num2 == 3736)
				{
					flag2 = true;
					num85 = 1;
				}
				else
				{
					flag2 = false;
					num85 = ((_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId == 1880 && (object)_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.DsNuN0BBRaL != null) ? 1 : 0);
				}
				flag = (byte)num85 != 0;
			}
			if (flag)
			{
				readout = new Readout(0, P_1: true, P_2: true);
			}
			if (flag73)
			{
				mHoHJ9tR8jk.Remove(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.lkduNEuY3oo);
			}
			flag = num4 > 0;
			if (flag)
			{
				num2 = _003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.x8muNg57OdJ.SkillId;
				if (num2 == 2137)
				{
					flag2 = true;
					flag = true;
				}
				else
				{
					if (num2 != 2675)
					{
						flag2 = false;
						flag = false;
						goto IL_66a4;
					}
					flag2 = true;
					flag = true;
				}
			}
			else if (!flag)
			{
				goto IL_66a4;
			}
			mHoHJ9tR8jk.Remove(_003C_003Ec__DisplayClass96_25.CcLuNDu2UvH.lkduNEuY3oo);
			goto IL_66a4;
			IL_1760:
			if (LgCHJkMWuuR.TryGetValue((CS_0024_003C_003E8__locals783.UDsuNyZFaA6, 1771u), out value8) && jj1HdVNt0Do > value8.Item2 && jj1HdVNt0Do - value8.Item2 <= 2 && D5CHJuBwjRN(value8.Item1) && !CS_0024_003C_003E8__locals783.uPkuNGh2iBn.N72uRo1XVca.Any((AttackResInfo x) => x.OffenseId == CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() && x.OffenseIndex == CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao() && x.SkillId == 1771))
			{
				lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6(), CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao(), 1771u, (int)(jj1HdVNt0Do - value8.Item2)));
			}
			goto IL_1794;
			IL_0cb0:
			array8 = ImplicitContinuationCatalog.Windows(CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId);
			num40 = CS_0024_003C_003E8__locals783.uPkuNGh2iBn.N72uRo1XVca.Count((AttackResInfo x) => x.OffenseId == CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() && x.OffenseIndex == CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao() && x.SkillId == CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId && x.SkillType == 1);
			CS_0024_003C_003E8__locals783.WGuuNPEN18v = CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() == CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.MyUin && num40 == 1 && CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.GetActionRequestTracker().HasMatchingAck(jj1HdVNt0Do, CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao(), CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId);
			flag75 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.E7RuUfi7sG6() && f.Index == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.PR4umyUGuao() && f.IsPp);
			bool flag84 = num40 == 1 && ImplicitContinuationCatalog.O6gHDthHPC4(CS_0024_003C_003E8__locals783.x8muNg57OdJ);
			int num86 = ((CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 2037 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 1 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.Weather == 9 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillBgFlag == 6 && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss && num40 == 1) ? (((CS_0024_003C_003E8__locals783.x8muNg57OdJ.MyImbuff & 0x8000) != 0) ? 1 : 0) : 0);
			bool flag85 = (byte)num86 != 0;
			CS_0024_003C_003E8__locals783.PFnuNuInuD7 = flag85 || flag84 || (flag58 && (!CombatModel.t4ggvr3bS3v(CS_0024_003C_003E8__locals783.x8muNg57OdJ) || flag75)) || (flag58 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 1762);
			flag73 = CombatModel.RRygvoGfYoa(CS_0024_003C_003E8__locals783.x8muNg57OdJ) && !((CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 1) & CS_0024_003C_003E8__locals783.WGuuNPEN18v);
			int num87 = ((CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 2600 && num40 == 1) ? 1 : 0);
			int num88 = (((num87 & (CS_0024_003C_003E8__locals783.PFnuNuInuD7 ? 1 : 0)) != 0) ? (CS_0024_003C_003E8__locals783.WGuuNPEN18v ? 1 : ((!B55HdDCcydT.ContainsKey(CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6()) && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss) ? (CS_0024_003C_003E8__locals783.x8muNg57OdJ.AttackAffects.Any(delegate(AttackAffect f)
			{
				if (f.Id == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.E7RuUfi7sG6() && f.Index == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.PR4umyUGuao() && !f.IsPp)
				{
					HpVar hpVar = f.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes > 0)
					{
						return hpVar.HpV < 0;
					}
					return false;
				}
				return false;
			}) ? 1 : 0) : 0)) : 0);
			bool flag87 = (byte)num88 != 0;
			flag74 = num40 == 1 && ImplicitContinuationCatalog.bS9HDRgDG7c(CS_0024_003C_003E8__locals783.x8muNg57OdJ);
			int num89;
			if (num40 != 1)
			{
				num89 = 0;
			}
			else if (!ImplicitContinuationCatalog.uJeHD9qdSCR(CS_0024_003C_003E8__locals783.x8muNg57OdJ))
			{
				num89 = 0;
			}
			else
			{
				num89 = (CS_0024_003C_003E8__locals783.x8muNg57OdJ.AttackAffects.Any(delegate(AttackAffect f)
				{
					if (f.Id == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.E7RuUfi7sG6() && f.Index == CS_0024_003C_003E8__locals783.yvDuNHkSnbZ.PR4umyUGuao())
					{
						HpVar hpVar = f.HpVar;
						if ((object)hpVar != null && hpVar.HitTimes > 0)
						{
							return hpVar.HpV < 0;
						}
						return false;
					}
					return false;
				}) ? 1 : 0);
			}
			flag3 = (byte)num89 != 0;
			int num90 = ((CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 3350 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 1 && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss && num40 == 1 && (CS_0024_003C_003E8__locals783.WGuuNPEN18v || (CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.Weather == 7 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillBgFlag == 5))) ? 1 : 0);
			flag4 = (byte)num90 != 0;
			flag2 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 1;
			if (flag2)
			{
				flag8 = flag87 || flag74 || flag3 || flag84 || flag4;
				if (!flag8)
				{
					flag = CS_0024_003C_003E8__locals783.WGuuNPEN18v;
					if (flag)
					{
						flag18 = ImplicitContinuationCatalog.WGBHDZiuZxy(CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId) > 0;
						if (!flag18)
						{
							num2 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId;
							flag16 = ((num2 == 1426 || num2 == 1749) ? true : false);
							flag18 = flag16;
						}
						flag = flag18;
					}
					flag8 = flag;
				}
				flag2 = flag8;
			}
			flag5 = flag2;
			int num91 = ((num40 == 1 && !B55HdDCcydT.ContainsKey(CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6()) && (ImplicitContinuationCatalog.IKCHDpgPRS6(CS_0024_003C_003E8__locals783.x8muNg57OdJ) || gPUHJJl4BOv(CS_0024_003C_003E8__locals783.x8muNg57OdJ)) && (CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() != CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.MyUin || !CS_0024_003C_003E8__locals783.uPkuNGh2iBn.jgVuR0qj55e.GetActionRequestTracker().HasDifferentAck(jj1HdVNt0Do, CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao(), CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId))) ? 1 : 0);
			flag6 = (byte)num91 != 0;
			flag5 = flag5 || flag6;
			if (flag85 && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6))
			{
				LgCHJkMWuuR[CS_0024_003C_003E8__locals783.lkduNEuY3oo] = (CS_0024_003C_003E8__locals783.UDsuNyZFaA6, jj1HdVNt0Do);
			}
			if (CS_0024_003C_003E8__locals783.x8muNg57OdJ != null && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId == 2037 && CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillType == 5 && !CS_0024_003C_003E8__locals783.x8muNg57OdJ.IsMiss && CS_0024_003C_003E8__locals783.x8muNg57OdJ.MyImbuff == 0 && !flag58 && D5CHJuBwjRN(CS_0024_003C_003E8__locals783.UDsuNyZFaA6) && LgCHJkMWuuR.TryGetValue(CS_0024_003C_003E8__locals783.lkduNEuY3oo, out value7) && value7.Item2 + 5 == jj1HdVNt0Do && (CS_0024_003C_003E8__locals783.uPkuNGh2iBn.i3PuX2xOBGQ(s61HdnFXhll.GetValueOrDefault(CS_0024_003C_003E8__locals783.UDsuNyZFaA6)) || CS_0024_003C_003E8__locals783.uPkuNGh2iBn.i3PuX2xOBGQ(Li5HdalU8TS.GetValueOrDefault(CS_0024_003C_003E8__locals783.UDsuNyZFaA6))))
			{
				Dictionary<(int, Pet, uint), int> dictionary23 = bfiHJsSnq9V;
				(int, Pet, uint) key17 = (CS_0024_003C_003E8__locals783.uPkuNGh2iBn.a6tuRP0sHdO, CS_0024_003C_003E8__locals783.UDsuNyZFaA6, CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId);
				int num62 = (MdqHJpyJloH[(text2, valueOrDefault)] = 5);
				int num64 = num62;
				num62 = (dictionary23[key17] = num64);
				int num66 = num62;
				i = num66;
			}
			if (!flag5)
			{
				if (B55HdDCcydT.TryGetValue(CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6(), out var value26))
				{
					(Pet, uint) tuple16 = value26;
					key18 = CS_0024_003C_003E8__locals783.UDsuNyZFaA6;
					num2 = CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId;
					if (tuple16.Item1 != key18 || tuple16.Item2 != num2)
					{
						num69 = 1;
						goto IL_13a2;
					}
				}
				num69 = (CS_0024_003C_003E8__locals783.uPkuNGh2iBn.N72uRo1XVca.Any(delegate(AttackResInfo x)
				{
					if (x.OffenseId == CS_0024_003C_003E8__locals783.UDsuNyZFaA6.E7RuUfi7sG6() && x.OffenseIndex == CS_0024_003C_003E8__locals783.UDsuNyZFaA6.PR4umyUGuao() && x.SkillType == 1 && x.SkillId != CS_0024_003C_003E8__locals783.x8muNg57OdJ.SkillId && x.AttackAffects.Count > 0)
					{
						Func<AttackResInfo, bool> func3 = CS_0024_003C_003E8__locals783.uPkuNGh2iBn.WjCuRGqV7K4;
						if (func3 == null || !func3(x))
						{
							return !CS_0024_003C_003E8__locals783.uPkuNGh2iBn.nbQuXNEc6PI(x);
						}
					}
					return false;
				}) ? 1 : 0);
			}
			else
			{
				num69 = 0;
			}
			goto IL_13a2;
			IL_4ca4:
			flag18 = flag16;
			goto IL_4c89;
			IL_3efa:
			if (flag8)
			{
				mHoHJ9tR8jk.Remove(CS_0024_003C_003E8__locals783.lkduNEuY3oo);
			}
			goto IL_915a;
		}
		using (Dictionary<Pet, AttackResInfo>.Enumerator enumerator19 = qndHdcN1gjv.GetEnumerator())
		{
			while (enumerator19.MoveNext())
			{
				CallbackScope96_11 CS_0024_003C_003E8__locals786 = new CallbackScope96_11();
				enumerator19.Current.Deconstruct(out key18, out var value27);
				CS_0024_003C_003E8__locals786.B7cuRJ86w4w = key18;
				AttackResInfo value28 = value27;
				if (!D5CHJuBwjRN(CS_0024_003C_003E8__locals786.B7cuRJ86w4w) || zTEHd0lsHK8.Contains((CS_0024_003C_003E8__locals786.B7cuRJ86w4w, 1758u)) || CS_0024_003C_003E8__locals774.tMEuX1naNQI(CS_0024_003C_003E8__locals786.B7cuRJ86w4w, 1758u))
				{
					continue;
				}
				CS_0024_003C_003E8__locals786.i8PuRdZ267s = B55HdDCcydT.GetValueOrDefault(CS_0024_003C_003E8__locals786.B7cuRJ86w4w.E7RuUfi7sG6());
				int num94 = CS_0024_003C_003E8__locals774.T8huXkMwcj3(CS_0024_003C_003E8__locals786.B7cuRJ86w4w, 1758u);
				if (CS_0024_003C_003E8__locals786.i8PuRdZ267s.Item1 != CS_0024_003C_003E8__locals786.B7cuRJ86w4w && !CS_0024_003C_003E8__locals774.aMFuRMp8dGQ && num94 == 0)
				{
					continue;
				}
				int afterOrder = ((num94 > 0) ? num94 : CS_0024_003C_003E8__locals774.N72uRo1XVca.Length);
				if (CS_0024_003C_003E8__locals786.i8PuRdZ267s.Item1 == CS_0024_003C_003E8__locals786.B7cuRJ86w4w)
				{
					AttackResInfo attackResInfo3 = ((CS_0024_003C_003E8__locals786.B7cuRJ86w4w.E7RuUfi7sG6() == CS_0024_003C_003E8__locals774.jgVuR0qj55e.MyUin) ? attackResInfo : attackResInfo2);
					int num95 = ((attackResInfo3 != null && attackResInfo3.OffenseIndex == CS_0024_003C_003E8__locals786.B7cuRJ86w4w.PR4umyUGuao()) ? Array.IndexOf(CS_0024_003C_003E8__locals774.N72uRo1XVca, attackResInfo3) : Array.FindIndex(CS_0024_003C_003E8__locals774.N72uRo1XVca, delegate(AttackResInfo a)
					{
						if (a.OffenseId == CS_0024_003C_003E8__locals786.B7cuRJ86w4w.E7RuUfi7sG6() && a.OffenseIndex == CS_0024_003C_003E8__locals786.B7cuRJ86w4w.PR4umyUGuao())
						{
							byte skillType2 = a.SkillType;
							if (skillType2 >= 1 && skillType2 <= 4)
							{
								return a.SkillId == CS_0024_003C_003E8__locals786.i8PuRdZ267s.Item2;
							}
						}
						return false;
					}));
					afterOrder = ((num95 >= 0) ? (num95 + 1) : (Array.IndexOf(CS_0024_003C_003E8__locals774.N72uRo1XVca, value28) + 1));
				}
				lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, afterOrder, CS_0024_003C_003E8__locals786.B7cuRJ86w4w.E7RuUfi7sG6(), CS_0024_003C_003E8__locals786.B7cuRJ86w4w.PR4umyUGuao(), 1758u, 1));
			}
		}
		array5 = new(uint, SpiritState)[2]
		{
			(CS_0024_003C_003E8__locals774.jgVuR0qj55e.MyUin, CS_0024_003C_003E8__locals774.jgVuR0qj55e.MyActive),
			(CS_0024_003C_003E8__locals774.jgVuR0qj55e.RivalUin, CS_0024_003C_003E8__locals774.jgVuR0qj55e.RivalActive)
		};
		for (int i = 0; i < array5.Length; i++)
		{
			(uint, SpiritState) tuple17 = array5[i];
			num21 = tuple17.Item1;
			spiritState6 = tuple17.Item2;
			object obj3 = spiritState6?.GuardEffects.GetValueOrDefault(3746u);
			guardState4 = (GuardState)obj3;
			if (guardState4 == null || guardState4.Turns != 1 || guardState4.CountdownUnknown || guardState4.Permanent || guardState4.StartedAtRound == 0 || guardState4.LastSettledRound + 1 != jj1HdVNt0Do || guardState4.StartedAtRound + 3 != jj1HdVNt0Do)
			{
				continue;
			}
			pet = new Pet(num21, (byte)spiritState6.Index);
			if (!D5CHJuBwjRN(pet))
			{
				continue;
			}
			IReadOnlySet<uint> readOnlySet3 = CS_0024_003C_003E8__locals774.G4juRSGawAH;
			if (readOnlySet3 != null && readOnlySet3.Contains(num21))
			{
				continue;
			}
			if (iFpHdJSA6hV.Contains((pet, 3746u)))
			{
				GuardFormulaObserver guardFormulaObserver = CS_0024_003C_003E8__locals774.foxuR6YbkgY;
				if (guardFormulaObserver == null || guardFormulaObserver.Resolve(num21, pet.PR4umyUGuao(), 3746u) != 0)
				{
					continue;
				}
			}
			if ((s61HdnFXhll.GetValueOrDefault(pet).Item2 & 0x8000) != 0 || (Li5HdalU8TS.GetValueOrDefault(pet).Item2 & 0x8000) != 0)
			{
				lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, CS_0024_003C_003E8__locals774.N72uRo1XVca.Length, num21, pet.PR4umyUGuao(), 3746u, 3, Permanent: false, IsGuard: true));
			}
		}
		(Pet, uint) key19;
		(Pet, uint) value29;
		foreach (KeyValuePair<(Pet, uint), (Pet, uint)> item8 in LgCHJkMWuuR)
		{
			item8.Deconstruct(out key19, out value29);
			(Pet, uint) tuple18 = key19;
			Pet item3 = tuple18.Item1;
			uint item4 = tuple18.Item2;
			(Pet, uint) tuple19 = value29;
			if (item4 == 2436 && tuple19.Item2 + 1 == jj1HdVNt0Do && D5CHJuBwjRN(item3) && !CS_0024_003C_003E8__locals774.Q82uXfYNbFB(item3, item4) && (CS_0024_003C_003E8__locals774.aMFuRMp8dGQ || B55HdDCcydT.GetValueOrDefault(item3.E7RuUfi7sG6()).Item1 == item3))
			{
				lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, CS_0024_003C_003E8__locals774.s4ouXphmTyi(item3, item4), item3.E7RuUfi7sG6(), item3.PR4umyUGuao(), item4, 1, Permanent: false, IsGuard: true));
			}
		}
		(Pet, uint) key20;
		if (CS_0024_003C_003E8__locals774.aMFuRMp8dGQ)
		{
			FightSettlementContext wCHHdu4c5Ur3 = WCHHdu4c5Ur;
			if (wCHHdu4c5Ur3 == null || !wCHHdu4c5Ur3.ghFgUQqgkFF())
			{
				using Dictionary<(Pet, uint), (Pet, uint)>.Enumerator enumerator20 = LgCHJkMWuuR.GetEnumerator();
				while (enumerator20.MoveNext())
				{
					CallbackScope96_14 CS_0024_003C_003E8__locals787 = new CallbackScope96_14();
					enumerator20.Current.Deconstruct(out key19, out value29);
					key20 = key19;
					CS_0024_003C_003E8__locals787.u55uR3WfpAe = key20.Item1;
					CS_0024_003C_003E8__locals787.aJTuRVYxrYK = key20.Item2;
					(Pet, uint) tuple20 = value29;
					if (!D5CHJuBwjRN(CS_0024_003C_003E8__locals787.u55uR3WfpAe) || jj1HdVNt0Do <= tuple20.Item2 || CS_0024_003C_003E8__locals774.Q82uXfYNbFB(CS_0024_003C_003E8__locals787.u55uR3WfpAe, CS_0024_003C_003E8__locals787.aJTuRVYxrYK))
					{
						continue;
					}
					int num96 = (int)(jj1HdVNt0Do - tuple20.Item2);
					num2 = CS_0024_003C_003E8__locals787.aJTuRVYxrYK;
					switch (num2)
					{
					case 1636u:
						flag = num96 == 1 && aDYHdlvWMa7 == 7;
						break;
					default:
					{
						if (num2 != 2038)
						{
							flag = false;
							continue;
						}
						int num97;
						if (num96 <= 2)
						{
							SpiritState spiritState7 = BattleState.Find((CS_0024_003C_003E8__locals787.u55uR3WfpAe.E7RuUfi7sG6() == CS_0024_003C_003E8__locals774.jgVuR0qj55e.MyUin) ? CS_0024_003C_003E8__locals774.jgVuR0qj55e.MySpirits : CS_0024_003C_003E8__locals774.jgVuR0qj55e.RivalSpirits, CS_0024_003C_003E8__locals787.u55uR3WfpAe.PR4umyUGuao());
							num97 = ((spiritState7 != null && spiritState7.Id == 2559) ? 1 : 0);
						}
						else
						{
							num97 = 0;
						}
						flag = (byte)num97 != 0;
						break;
					}
					case 1771u:
						flag = num96 <= 2 && D5CHJuBwjRN(tuple20.Item1);
						break;
					}
					if (flag && !zTEHd0lsHK8.Contains((CS_0024_003C_003E8__locals787.u55uR3WfpAe, CS_0024_003C_003E8__locals787.aJTuRVYxrYK)) && !bfiHJsSnq9V.Keys.Any<(int, Pet, uint)>(((int Order, Pet Source, uint Skill) k) => k.Source == CS_0024_003C_003E8__locals787.u55uR3WfpAe && k.Skill == CS_0024_003C_003E8__locals787.aJTuRVYxrYK) && !lcWHd3NQSMB.Any((ContinuationEffectNotice n) => n.OwnerUin == CS_0024_003C_003E8__locals787.u55uR3WfpAe.E7RuUfi7sG6() && n.SourceIndex == CS_0024_003C_003E8__locals787.u55uR3WfpAe.PR4umyUGuao() && n.SkillId == CS_0024_003C_003E8__locals787.aJTuRVYxrYK))
					{
						lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, CS_0024_003C_003E8__locals774.s4ouXphmTyi(CS_0024_003C_003E8__locals787.u55uR3WfpAe, CS_0024_003C_003E8__locals787.aJTuRVYxrYK), CS_0024_003C_003E8__locals787.u55uR3WfpAe.E7RuUfi7sG6(), CS_0024_003C_003E8__locals787.u55uR3WfpAe.PR4umyUGuao(), CS_0024_003C_003E8__locals787.aJTuRVYxrYK, num96));
					}
				}
			}
		}
		if (list != null)
		{
			foreach (ContinuationEffectNotice item9 in list)
			{
				if (!CS_0024_003C_003E8__locals774.tMEuX1naNQI(new Pet(item9.OwnerUin, item9.SourceIndex), item9.SkillId))
				{
					lcWHd3NQSMB.Add(item9);
				}
			}
		}
		if (dictionary5 != null)
		{
			foreach (KeyValuePair<Pet, (uint, int)> item10 in dictionary5)
			{
				item10.Deconstruct(out key18, out var value30);
				(uint, int) tuple21 = value30;
				Pet pet5 = key18;
				var (num98, afterOrder2) = tuple21;
				if (!CS_0024_003C_003E8__locals774.tMEuX1naNQI(pet5, 2137u))
				{
					Cycle valueOrDefault5 = mHoHJ9tR8jk.GetValueOrDefault((pet5, 2137u));
					if ((object)valueOrDefault5 != null && valueOrDefault5.nsIumVvLU2F() == num98)
					{
						mHoHJ9tR8jk.Remove((pet5, 2137u));
					}
					lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, afterOrder2, pet5.E7RuUfi7sG6(), pet5.PR4umyUGuao(), 2137u, 1, Permanent: false, IsGuard: false, IsExpiry: true));
				}
			}
		}
		(int, int, Pet, AttackResInfo) value31;
		if (CS_0024_003C_003E8__locals774.IutuRKhlIa8 != null)
		{
			enumerator10 = CS_0024_003C_003E8__locals774.IutuRKhlIa8.GetEnumerator();
			try
			{
				while (enumerator10.MoveNext())
				{
					enumerator10.Current.Deconstruct(out key18, out value31);
					(int, int, Pet, AttackResInfo) tuple23 = value31;
					Pet source = key18;
					var (afterOrder3, phase, pet6, p_7) = tuple23;
					if (!CS_0024_003C_003E8__locals774.tMEuX1naNQI(source, 2565u))
					{
						List<ContinuationEffectNotice> list11 = lcWHd3NQSMB;
						ContinuationEffectNotice continuationEffectNotice3 = new ContinuationEffectNotice(jj1HdVNt0Do, afterOrder3, source.E7RuUfi7sG6(), source.PR4umyUGuao(), 2565u, phase);
						continuationEffectNotice3.P66g2uGGp8c(p_7);
						continuationEffectNotice3.iHwg260V8wQ = (pet6.E7RuUfi7sG6(), pet6.PR4umyUGuao());
						list11.Add(continuationEffectNotice3);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator10).Dispose();
			}
		}
		if (dictionary6 != null)
		{
			foreach (KeyValuePair<(Pet, uint), (int, int, Pet, AttackResInfo)> item11 in dictionary6)
			{
				item11.Deconstruct(out key20, out value31);
				(Pet, uint) tuple25 = key20;
				(int, int, Pet, AttackResInfo) tuple26 = value31;
				var (source2, num99) = tuple25;
				var (afterOrder4, phase2, pet7, p_8) = tuple26;
				if (!CS_0024_003C_003E8__locals774.tMEuX1naNQI(source2, num99))
				{
					List<ContinuationEffectNotice> list12 = lcWHd3NQSMB;
					ContinuationEffectNotice continuationEffectNotice4 = new ContinuationEffectNotice(jj1HdVNt0Do, afterOrder4, source2.E7RuUfi7sG6(), source2.PR4umyUGuao(), num99, phase2);
					continuationEffectNotice4.P66g2uGGp8c(p_8);
					continuationEffectNotice4.iHwg260V8wQ = (pet7.E7RuUfi7sG6(), pet7.PR4umyUGuao());
					continuationEffectNotice4.s6Gg2MYUQ9c(P_0: true);
					list12.Add(continuationEffectNotice4);
				}
			}
		}
		FightSettlementContext wCHHdu4c5Ur4 = WCHHdu4c5Ur;
		object obj4 = ((wCHHdu4c5Ur4 == null || !wCHHdu4c5Ur4.ghFgUQqgkFF()) ? null : new Dictionary<(Pet, uint), Cycle>(mHoHJ9tR8jk));
		dictionary7 = (Dictionary<(Pet, uint), Cycle>)obj4;
		array6 = mHoHJ9tR8jk.ToArray();
		for (int i = 0; i < array6.Length; i++)
		{
			CallbackScope96_15 cycleContext = new CallbackScope96_15();
			cycleContext.uqEuR9nVCf0 = CS_0024_003C_003E8__locals774;
			keyValuePair = array6[i];
			keyValuePair.Deconstruct(out key, out value2);
			tuple = key;
			cycleContext.tlauRXujYia = value2;
			CallbackScope96_15 callbackScope96_6 = cycleContext;
			(Pet, uint) tuple29 = tuple;
			callbackScope96_6.Oc1uRQkxN5W = tuple29.Item1;
			cycleContext.gqAuRNmDEjW = tuple.Item2;
			if (!D5CHJuBwjRN(cycleContext.Oc1uRQkxN5W))
			{
				continue;
			}
			CallbackScope96_15 callbackScope96_7 = cycleContext;
			callbackScope96_7.rLvuR2QDcnh = ((cycleContext.tlauRXujYia.Target.E7RuUfi7sG6() == cycleContext.uqEuR9nVCf0.jgVuR0qj55e.MyUin) ? attackResInfo : attackResInfo2);
			int num100;
			if (cycleContext.rLvuR2QDcnh != null)
			{
				byte offenseIndex = cycleContext.rLvuR2QDcnh.OffenseIndex;
				if (offenseIndex == cycleContext.tlauRXujYia.Target.PR4umyUGuao() && cycleContext.rLvuR2QDcnh.DefenseId == cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6() && cycleContext.rLvuR2QDcnh.DefenseIndex == cycleContext.Oc1uRQkxN5W.PR4umyUGuao())
				{
					num100 = (D5CHJuBwjRN(cycleContext.tlauRXujYia.Target) ? 1 : 0);
					goto IL_bf5d;
				}
			}
			num100 = 0;
			goto IL_bf5d;
			IL_d3fe:
			if (!cycleContext.uqEuR9nVCf0.tMEuX1naNQI(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW))
			{
				List<ContinuationEffectNotice> list13 = lcWHd3NQSMB;
				ContinuationEffectNotice continuationEffectNotice5 = new ContinuationEffectNotice(jj1HdVNt0Do, num19, cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6(), cycleContext.Oc1uRQkxN5W.PR4umyUGuao(), cycleContext.gqAuRNmDEjW, cycleContext.P7DuRRTbPVk);
				continuationEffectNotice5.s6Gg2MYUQ9c(flag38);
				list13.Add(continuationEffectNotice5);
				if (cycleContext.gqAuRNmDEjW == 2137 || (cycleContext.gqAuRNmDEjW == 2625 && GT1HJGilTnx(cycleContext.tlauRXujYia) && cycleContext.P7DuRRTbPVk == cycleContext.tlauRXujYia.Windows[0].BjduZR6jWPa()))
				{
					mHoHJ9tR8jk.Remove(tuple);
				}
			}
			continue;
			IL_dcae:
			CallbackScope96_17 callbackScope96_8;
			int num101;
			callbackScope96_8.r0huRAwdgxT = (byte)num101 != 0;
			if (!_003C_003Ec__DisplayClass96_27.SZJuR1KowLC.tlauRXujYia.Windows.Any((ImplicitContinuationCatalog.Window w) => w.acAuUEp9k0n() && (w.iW8uUPHH6ek() > _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.P7DuRRTbPVk || (_003C_003Ec__DisplayClass96_27.r0huRAwdgxT && _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.P7DuRRTbPVk == w.BjduZR6jWPa())) && ((!(w.Effect == "negative-immunity")) ? ((_003C_003Ec__DisplayClass96_27.VFluRTRSJxI.Item2 & 0x8000) != 0) : (_003C_003Ec__DisplayClass96_27.VFluRTRSJxI.Item3 == 1))))
			{
				continue;
			}
			goto IL_dd47;
			IL_c41b:
			flag41 = _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.uqEuR9nVCf0.vIguXsUeZbP(_003C_003Ec__DisplayClass96_27.SZJuR1KowLC.Oc1uRQkxN5W, _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.gqAuRNmDEjW, _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.tlauRXujYia.BOrutoP1rO1(), _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.P7DuRRTbPVk);
			goto IL_c4f4;
			IL_bf5d:
			flag35 = (byte)num100 != 0;
			flag35 &= cycleContext.uqEuR9nVCf0.DKuuXw4p6fw(cycleContext.gqAuRNmDEjW, cycleContext.tlauRXujYia);
			flag = jj1HdVNt0Do <= cycleContext.tlauRXujYia.nsIumVvLU2F();
			if (flag)
			{
				goto IL_c0e7;
			}
			num2 = cycleContext.gqAuRNmDEjW;
			int num102;
			if (num2 == 2684)
			{
				flag2 = true;
			}
			else
			{
				if (num2 != 3198)
				{
					flag2 = false;
					num102 = 0;
					goto IL_c0dd;
				}
				flag2 = true;
			}
			num102 = (iFpHdJSA6hV.Contains(tuple) ? 1 : 0);
			goto IL_c0dd;
			IL_c0dd:
			flag = (byte)num102 != 0;
			goto IL_c0e7;
			IL_c0e7:
			if (flag)
			{
				continue;
			}
			cycleContext.P7DuRRTbPVk = (int)(jj1HdVNt0Do - cycleContext.tlauRXujYia.nsIumVvLU2F());
			if (cycleContext.uqEuR9nVCf0.aMFuRMp8dGQ)
			{
				FightSettlementContext wCHHdu4c5Ur5 = WCHHdu4c5Ur;
				flag36 = wCHHdu4c5Ur5 == null || !wCHHdu4c5Ur5.ghFgUQqgkFF();
			}
			else
			{
				flag36 = false;
			}
			if (cycleContext.gqAuRNmDEjW != 3909)
			{
				if (cycleContext.gqAuRNmDEjW == 3697)
				{
					if (cycleContext.P7DuRRTbPVk > cycleContext.tlauRXujYia.Windows[0].BjduZR6jWPa())
					{
						mHoHJ9tR8jk.Remove(tuple);
					}
					else
					{
						if (zTEHd0lsHK8.Contains(tuple) || (!cycleContext.uqEuR9nVCf0.aMFuRMp8dGQ && !s61HdnFXhll.ContainsKey(cycleContext.Oc1uRQkxN5W)))
						{
							continue;
						}
						AttackResInfo hWJuRp6cjBO = ((cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6() == cycleContext.uqEuR9nVCf0.jgVuR0qj55e.MyUin) ? attackResInfo : attackResInfo2);
						FightSettlementContext wCHHdu4c5Ur6 = WCHHdu4c5Ur;
						int num103;
						if (wCHHdu4c5Ur6 != null)
						{
							num103 = ((wCHHdu4c5Ur6.ghFgUQqgkFF() && hWJuRp6cjBO != null && !hWJuRp6cjBO.IsMiss && hWJuRp6cjBO.SkillType == 1 && hWJuRp6cjBO.OffenseIndex == cycleContext.Oc1uRQkxN5W.PR4umyUGuao() && ImplicitContinuationCatalog.aj1HDwRww10(hWJuRp6cjBO.SkillId)) ? (hWJuRp6cjBO.AttackAffects.Any(delegate(AttackAffect f)
							{
								if (f.Id == hWJuRp6cjBO.OffenseId && f.Index == hWJuRp6cjBO.OffenseIndex)
								{
									HpVar hpVar = f.HpVar;
									if ((object)hpVar != null && hpVar.HitTimes > 0)
									{
										return hpVar.HpV > 0;
									}
									return false;
								}
								return false;
							}) ? 1 : 0) : 0);
						}
						else
						{
							num103 = 0;
						}
						flag40 = (byte)num103 != 0;
						int num104 = (flag40 ? (Array.IndexOf(cycleContext.uqEuR9nVCf0.N72uRo1XVca, hWJuRp6cjBO) + 1) : cycleContext.uqEuR9nVCf0.s4ouXphmTyi(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW));
						num26 = num104;
						List<ContinuationEffectNotice> list14 = lcWHd3NQSMB;
						ContinuationEffectNotice continuationEffectNotice6 = new ContinuationEffectNotice(jj1HdVNt0Do, num26, cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6(), cycleContext.Oc1uRQkxN5W.PR4umyUGuao(), cycleContext.gqAuRNmDEjW, cycleContext.P7DuRRTbPVk);
						continuationEffectNotice6.P66g2uGGp8c(flag40 ? hWJuRp6cjBO : null);
						list14.Add(continuationEffectNotice6);
					}
				}
				else if (cycleContext.gqAuRNmDEjW != 2035)
				{
					if (cycleContext.gqAuRNmDEjW == 3666)
					{
						if (frame.CombatResInfo != null && (cycleContext.uqEuR9nVCf0.aMFuRMp8dGQ || cycleContext.uqEuR9nVCf0.N72uRo1XVca.Any((AttackResInfo a) => a.SkillType == 1)))
						{
							cycleContext.uqEuR9nVCf0.IPvuXCXZAdP(cycleContext.Oc1uRQkxN5W, cycleContext.tlauRXujYia, cycleContext.uqEuR9nVCf0.N72uRo1XVca.Length);
							if (cycleContext.P7DuRRTbPVk >= cycleContext.tlauRXujYia.Windows[0].BjduZR6jWPa())
							{
								mHoHJ9tR8jk.Remove(tuple);
							}
						}
						continue;
					}
					if (HipHJgbLOQw(cycleContext.gqAuRNmDEjW, cycleContext.tlauRXujYia))
					{
						if (cycleContext.gqAuRNmDEjW != 1757 || cycleContext.P7DuRRTbPVk >= cycleContext.tlauRXujYia.Windows[0].BjduZR6jWPa())
						{
							mHoHJ9tR8jk.Remove(tuple);
						}
						continue;
					}
					if (cycleContext.gqAuRNmDEjW == 2622)
					{
						guardState6 = BattleState.Find((cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6() == cycleContext.uqEuR9nVCf0.jgVuR0qj55e.MyUin) ? cycleContext.uqEuR9nVCf0.jgVuR0qj55e.MySpirits : cycleContext.uqEuR9nVCf0.jgVuR0qj55e.RivalSpirits, cycleContext.Oc1uRQkxN5W.PR4umyUGuao())?.GuardEffects.GetValueOrDefault(cycleContext.gqAuRNmDEjW);
						int num105 = ((guardState6 == null || guardState6.CountdownUnknown || guardState6.Turns <= 0 || guardState6.StartedAtRound != cycleContext.tlauRXujYia.BOrutoP1rO1()) ? 3 : Math.Clamp(guardState6.ElapsedTurns - 1 + guardState6.Turns, 3, 4));
						num28 = num105;
						tuple9 = s61HdnFXhll.GetValueOrDefault(cycleContext.Oc1uRQkxN5W);
						tuple10 = Li5HdalU8TS.GetValueOrDefault(cycleContext.Oc1uRQkxN5W);
						if (cycleContext.uqEuR9nVCf0.aMFuRMp8dGQ && !cycleContext.uqEuR9nVCf0.Q82uXfYNbFB(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW) && cycleContext.tlauRXujYia.LyaumCmUiXL() != jj1HdVNt0Do && cycleContext.tlauRXujYia.dJ2ummLotxr() < num28 && !cycleContext.uqEuR9nVCf0.tMEuX1naNQI(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW) && (kVNHJFrjw8h(tuple9.Item2, tuple9.Item3) || kVNHJFrjw8h(tuple10.Item2, tuple10.Item3)))
						{
							lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, cycleContext.uqEuR9nVCf0.s4ouXphmTyi(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW), cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6(), cycleContext.Oc1uRQkxN5W.PR4umyUGuao(), cycleContext.gqAuRNmDEjW, cycleContext.uqEuR9nVCf0.yt4uXXvF698(cycleContext.Oc1uRQkxN5W, cycleContext.tlauRXujYia)));
						}
						continue;
					}
					if (cycleContext.gqAuRNmDEjW == 500)
					{
						if (cycleContext.uqEuR9nVCf0.aMFuRMp8dGQ && !cycleContext.uqEuR9nVCf0.Q82uXfYNbFB(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW) && cycleContext.tlauRXujYia.LyaumCmUiXL() != jj1HdVNt0Do && cycleContext.tlauRXujYia.dJ2ummLotxr() < 5 && (cycleContext.tlauRXujYia.dJ2ummLotxr() < 4 || !cycleContext.uqEuR9nVCf0.N72uRo1XVca.Any((AttackResInfo a) => a.OffenseId == cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6() && a.OffenseIndex == cycleContext.Oc1uRQkxN5W.PR4umyUGuao() && a.SkillId == cycleContext.gqAuRNmDEjW)) && cycleContext.uqEuR9nVCf0.N72uRo1XVca.Any(delegate(AttackResInfo a)
						{
							byte skillType2 = a.SkillType;
							if ((skillType2 != 1 && skillType2 != 3) || CombatModel.t4ggvr3bS3v(a))
							{
								return false;
							}
							if (a.OffenseId == cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6() && a.OffenseIndex == cycleContext.Oc1uRQkxN5W.PR4umyUGuao())
							{
								return true;
							}
							return a.DefenseId == cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6() && a.DefenseIndex == cycleContext.Oc1uRQkxN5W.PR4umyUGuao();
						}) && !cycleContext.uqEuR9nVCf0.tMEuX1naNQI(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW))
						{
							lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, cycleContext.uqEuR9nVCf0.s4ouXphmTyi(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW), cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6(), cycleContext.Oc1uRQkxN5W.PR4umyUGuao(), cycleContext.gqAuRNmDEjW, cycleContext.uqEuR9nVCf0.enuuXhmbncs(tuple, cycleContext.tlauRXujYia)));
						}
						continue;
					}
					if (cycleContext.gqAuRNmDEjW == 1734)
					{
						num29 = cycleContext.tlauRXujYia.Windows[0].BjduZR6jWPa();
						if (cycleContext.uqEuR9nVCf0.aMFuRMp8dGQ && cycleContext.P7DuRRTbPVk <= num29 && cycleContext.tlauRXujYia.LyaumCmUiXL() != jj1HdVNt0Do && !cycleContext.uqEuR9nVCf0.Q82uXfYNbFB(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW))
						{
							lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, cycleContext.uqEuR9nVCf0.s4ouXphmTyi(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW), cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6(), cycleContext.Oc1uRQkxN5W.PR4umyUGuao(), cycleContext.gqAuRNmDEjW, cycleContext.P7DuRRTbPVk));
							Dictionary<(Pet, uint), Cycle> dictionary24 = mHoHJ9tR8jk;
							(Pet, uint) key21 = tuple;
							Cycle cycle17 = cycleContext.tlauRXujYia.V04um7Hdxhs();
							cycle17.WB9umhkv2JE(jj1HdVNt0Do);
							dictionary24[key21] = cycle17;
						}
						if (cycleContext.P7DuRRTbPVk > num29 || ((cycleContext.P7DuRRTbPVk == num29) & cycleContext.uqEuR9nVCf0.aMFuRMp8dGQ))
						{
							mHoHJ9tR8jk.Remove(tuple);
						}
						continue;
					}
					if (cycleContext.gqAuRNmDEjW != 1565)
					{
						if (cycleContext.gqAuRNmDEjW != 1650)
						{
							if (cycleContext.gqAuRNmDEjW != 3228)
							{
								num2 = cycleContext.gqAuRNmDEjW;
								if (num2 == 1661)
								{
									flag = true;
								}
								else
								{
									if (num2 != 1880 && num2 != 3736)
									{
										flag = false;
										if (cycleContext.gqAuRNmDEjW != 2997)
										{
											flag38 = false;
											int num106 = ((cycleContext.gqAuRNmDEjW == 2137 && cycleContext.P7DuRRTbPVk == 1) ? 1 : 0);
											if ((num106 & (cycleContext.uqEuR9nVCf0.aMFuRMp8dGQ ? 1 : 0)) != 0 && owTHdxU5GaC.Contains(cycleContext.Oc1uRQkxN5W))
											{
												num19 = cycleContext.uqEuR9nVCf0.N72uRo1XVca.Length;
											}
											else
											{
												if ((cycleContext.gqAuRNmDEjW == 1596 && cycleContext.P7DuRRTbPVk == 1) & cycleContext.uqEuR9nVCf0.aMFuRMp8dGQ)
												{
													IReadOnlySet<uint> readOnlySet4 = cycleContext.uqEuR9nVCf0.G4juRSGawAH;
													if ((readOnlySet4 == null || !readOnlySet4.Contains(cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6())) && mHoHJ9tR8jk.TryGetValue((cycleContext.Oc1uRQkxN5W, 1593u), out value14) && jj1HdVNt0Do <= value14.nsIumVvLU2F() + value14.Windows[0].BjduZR6jWPa() && ((s61HdnFXhll.GetValueOrDefault(cycleContext.Oc1uRQkxN5W).Item2 | Li5HdalU8TS.GetValueOrDefault(cycleContext.Oc1uRQkxN5W).Item2) & 0x8000) != 0)
													{
														num19 = cycleContext.uqEuR9nVCf0.N72uRo1XVca.Length;
														goto IL_d3fe;
													}
												}
												if ((cycleContext.gqAuRNmDEjW == 2105 && cycleContext.P7DuRRTbPVk == 1) & cycleContext.uqEuR9nVCf0.aMFuRMp8dGQ)
												{
													IReadOnlySet<uint> readOnlySet5 = cycleContext.uqEuR9nVCf0.G4juRSGawAH;
													if ((readOnlySet5 == null || !readOnlySet5.Contains(cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6())) && (B55HdDCcydT.GetValueOrDefault(cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6()).Item1 == cycleContext.Oc1uRQkxN5W || Li5HdalU8TS.ContainsKey(cycleContext.Oc1uRQkxN5W)) && !cycleContext.uqEuR9nVCf0.N72uRo1XVca.Any((AttackResInfo a) => a.OffenseId == cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6() && a.OffenseIndex == cycleContext.Oc1uRQkxN5W.PR4umyUGuao() && a.SkillId == cycleContext.gqAuRNmDEjW))
													{
														num19 = cycleContext.uqEuR9nVCf0.N72uRo1XVca.Length;
														goto IL_d3fe;
													}
												}
												int num107 = ((cycleContext.gqAuRNmDEjW == 2625) ? ((cycleContext.P7DuRRTbPVk <= cycleContext.tlauRXujYia.Windows[0].BjduZR6jWPa()) ? 1 : 0) : 0);
												if ((num107 & (cycleContext.uqEuR9nVCf0.aMFuRMp8dGQ ? 1 : 0)) != 0 && !cycleContext.tlauRXujYia.RjyumAITCYQ() && D5CHJuBwjRN(cycleContext.tlauRXujYia.Target))
												{
													IReadOnlySet<uint> readOnlySet6 = cycleContext.uqEuR9nVCf0.G4juRSGawAH;
													if ((readOnlySet6 == null || !readOnlySet6.Contains(cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6())) && cycleContext.uqEuR9nVCf0.N72uRo1XVca.Any(delegate(AttackResInfo a)
													{
														byte skillType2 = a.SkillType;
														if ((skillType2 != 1 && skillType2 != 3) || CombatModel.t4ggvr3bS3v(a) || ((a.OffenseId != cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6() || a.OffenseIndex != cycleContext.Oc1uRQkxN5W.PR4umyUGuao() || a.DefenseId != cycleContext.tlauRXujYia.Target.E7RuUfi7sG6() || a.DefenseIndex != cycleContext.tlauRXujYia.Target.PR4umyUGuao()) && (a.OffenseId != cycleContext.tlauRXujYia.Target.E7RuUfi7sG6() || a.OffenseIndex != cycleContext.tlauRXujYia.Target.PR4umyUGuao() || a.DefenseId != cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6() || a.DefenseIndex != cycleContext.Oc1uRQkxN5W.PR4umyUGuao())))
														{
															return false;
														}
														return cycleContext.tlauRXujYia.Windows[0].K6buZ2HK8y7() == ImplicitContinuationCatalog.ActivationCondition.ShirleyFogWeakness || (cycleContext.tlauRXujYia.FySumjyMXFt() > 0 && ((a.OffenseId == cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6()) ? a.OtherDetreat : a.MyDetreat) == cycleContext.tlauRXujYia.FySumjyMXFt());
													}))
													{
														num19 = cycleContext.uqEuR9nVCf0.N72uRo1XVca.Length;
														goto IL_d3fe;
													}
												}
												if (cycleContext.gqAuRNmDEjW == 3746 && cycleContext.P7DuRRTbPVk == 1)
												{
													if (iFpHdJSA6hV.Contains(tuple) || (!flag36 && !s61HdnFXhll.ContainsKey(cycleContext.Oc1uRQkxN5W)))
													{
														continue;
													}
													num27 = Array.FindIndex(cycleContext.uqEuR9nVCf0.N72uRo1XVca, (AttackResInfo a) => a.OffenseId == cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6() && a.OffenseIndex == cycleContext.Oc1uRQkxN5W.PR4umyUGuao() && a.SkillId == cycleContext.gqAuRNmDEjW && a.SkillType == 5);
													num19 = ((num27 >= 0) ? (num27 + 1) : cycleContext.uqEuR9nVCf0.s4ouXphmTyi(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW));
												}
												else if (cycleContext.gqAuRNmDEjW != 2674 || cycleContext.P7DuRRTbPVk > cycleContext.tlauRXujYia.Windows[0].BjduZR6jWPa() || !D5CHJuBwjRN(cycleContext.tlauRXujYia.Target) || !cycleContext.uqEuR9nVCf0.N72uRo1XVca.Any((AttackResInfo a) => a != null && a.SkillType == 1 && a.MyUsePp != 0 && a.OtherUsePp != 0 && !CombatModel.t4ggvr3bS3v(a) && ((a.OffenseId == cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6() && a.OffenseIndex == cycleContext.Oc1uRQkxN5W.PR4umyUGuao() && a.DefenseId == cycleContext.tlauRXujYia.Target.E7RuUfi7sG6() && a.DefenseIndex == cycleContext.tlauRXujYia.Target.PR4umyUGuao()) || (a.OffenseId == cycleContext.tlauRXujYia.Target.E7RuUfi7sG6() && a.OffenseIndex == cycleContext.tlauRXujYia.Target.PR4umyUGuao() && a.DefenseId == cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6() && a.DefenseIndex == cycleContext.Oc1uRQkxN5W.PR4umyUGuao()))))
												{
													if (flag35)
													{
														window = cycleContext.tlauRXujYia.Windows.FirstOrDefault((ImplicitContinuationCatalog.Window w) => cycleContext.P7DuRRTbPVk <= w.BjduZR6jWPa() && (w.TouuUSQ3Rsl() || (w.jm1uZAAbV8u() && cycleContext.tlauRXujYia.FySumjyMXFt() > 0 && cycleContext.rLvuR2QDcnh.MyDetreat == cycleContext.tlauRXujYia.FySumjyMXFt())));
														if ((object)window != null)
														{
															num19 = Array.IndexOf(cycleContext.uqEuR9nVCf0.N72uRo1XVca, cycleContext.rLvuR2QDcnh) + 1;
															int num108 = ((window.jm1uZAAbV8u() && cycleContext.gqAuRNmDEjW != 2152) ? 1 : 0);
															flag38 = (byte)num108 != 0;
															goto IL_d3fe;
														}
													}
													int num109 = ((cycleContext.gqAuRNmDEjW == 2398 && cycleContext.P7DuRRTbPVk == 1) ? 1 : 0);
													if ((num109 & (flag36 ? 1 : 0)) != 0 && cycleContext.tlauRXujYia.Windows.Any((ImplicitContinuationCatalog.Window w) => w.Effect == "evasion") && (dictionary6 == null || !dictionary6.ContainsKey(tuple)) && !zTEHd0lsHK8.Contains(tuple))
													{
														num19 = cycleContext.uqEuR9nVCf0.s4ouXphmTyi(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW);
													}
													else
													{
														int num110 = ((cycleContext.gqAuRNmDEjW == 1426 && cycleContext.tlauRXujYia.Windows.All((ImplicitContinuationCatalog.Window w) => !w.MEUuZpasecd())) ? ((cycleContext.P7DuRRTbPVk <= cycleContext.tlauRXujYia.Windows[0].BjduZR6jWPa()) ? 1 : 0) : 0);
														if ((num110 & (cycleContext.uqEuR9nVCf0.aMFuRMp8dGQ ? 1 : 0)) != 0 && s61HdnFXhll.TryGetValue(cycleContext.Oc1uRQkxN5W, out value))
														{
															(num19, _, _) = value;
														}
														else if (!dictionary4.TryGetValue(cycleContext.Oc1uRQkxN5W, out value13) || !cycleContext.tlauRXujYia.Windows.Any((ImplicitContinuationCatalog.Window w) => w.BoXuUrt98D5() && cycleContext.P7DuRRTbPVk < w.BjduZR6jWPa()))
														{
															if (!flag36 || cycleContext.tlauRXujYia.RjyumAITCYQ() || !cycleContext.uqEuR9nVCf0.DKuuXw4p6fw(cycleContext.gqAuRNmDEjW, cycleContext.tlauRXujYia) || !cycleContext.tlauRXujYia.Windows.Any(delegate(ImplicitContinuationCatalog.Window w)
															{
																if (!w.nItuUJrU9hc() || cycleContext.P7DuRRTbPVk > w.BjduZR6jWPa())
																{
																	return false;
																}
																return !w.MEUuZpasecd() || cycleContext.uqEuR9nVCf0.WrmuRuBAPkL.D5CHJuBwjRN(cycleContext.tlauRXujYia.Target);
															}))
															{
																_003C_003Ec__DisplayClass96_27 = new CallbackScope96_17();
																_003C_003Ec__DisplayClass96_27.SZJuR1KowLC = cycleContext;
																if (_003C_003Ec__DisplayClass96_27.SZJuR1KowLC.uqEuR9nVCf0.Q82uXfYNbFB(_003C_003Ec__DisplayClass96_27.SZJuR1KowLC.Oc1uRQkxN5W, _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.gqAuRNmDEjW))
																{
																	continue;
																}
																flag39 = s61HdnFXhll.TryGetValue(_003C_003Ec__DisplayClass96_27.SZJuR1KowLC.Oc1uRQkxN5W, out _003C_003Ec__DisplayClass96_27.VFluRTRSJxI) || Li5HdalU8TS.TryGetValue(_003C_003Ec__DisplayClass96_27.SZJuR1KowLC.Oc1uRQkxN5W, out _003C_003Ec__DisplayClass96_27.VFluRTRSJxI);
																if (_003C_003Ec__DisplayClass96_27.SZJuR1KowLC.uqEuR9nVCf0.aMFuRMp8dGQ)
																{
																	FightSettlementContext wCHHdu4c5Ur7 = WCHHdu4c5Ur;
																	if ((wCHHdu4c5Ur7 == null || !wCHHdu4c5Ur7.ghFgUQqgkFF()) && _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.tlauRXujYia.Windows.Any((ImplicitContinuationCatalog.Window w) => w.HGfuU8a0beG() && _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.P7DuRRTbPVk <= w.BjduZR6jWPa()) && (!ControlGuard.PausesAfterMiss(_003C_003Ec__DisplayClass96_27.SZJuR1KowLC.gqAuRNmDEjW) || !_003C_003Ec__DisplayClass96_27.SZJuR1KowLC.uqEuR9nVCf0.N72uRo1XVca.Any((AttackResInfo a) => a.OffenseId == _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.Oc1uRQkxN5W.E7RuUfi7sG6() && a.OffenseIndex == _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.Oc1uRQkxN5W.PR4umyUGuao() && a.IsMiss)))
																	{
																		goto IL_c41b;
																	}
																}
																if (flag39 || !ImplicitContinuationCatalog.HLyHDQhpaKY(_003C_003Ec__DisplayClass96_27.SZJuR1KowLC.gqAuRNmDEjW))
																{
																	flag41 = false;
																	goto IL_c4f4;
																}
																goto IL_c41b;
															}
															num19 = cycleContext.uqEuR9nVCf0.s4ouXphmTyi(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW);
														}
														else
														{
															num19 = value13;
														}
													}
												}
												else
												{
													num19 = cycleContext.uqEuR9nVCf0.N72uRo1XVca.Length;
												}
											}
											goto IL_d3fe;
										}
										flag37 = ImplicitContinuationCatalog.Gu5HDXOEXsO(s61HdnFXhll.GetValueOrDefault(cycleContext.Oc1uRQkxN5W).Item2) || ImplicitContinuationCatalog.Gu5HDXOEXsO(Li5HdalU8TS.GetValueOrDefault(cycleContext.Oc1uRQkxN5W).Item2);
										if (cycleContext.P7DuRRTbPVk < 3 && flag37 && !cycleContext.uqEuR9nVCf0.tMEuX1naNQI(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW))
										{
											lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, cycleContext.uqEuR9nVCf0.N72uRo1XVca.Length, cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6(), cycleContext.Oc1uRQkxN5W.PR4umyUGuao(), cycleContext.gqAuRNmDEjW, cycleContext.P7DuRRTbPVk));
										}
										continue;
									}
									flag = true;
								}
								if (cycleContext.uqEuR9nVCf0.aMFuRMp8dGQ || !(B55HdDCcydT.GetValueOrDefault(cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6()).Item1 != cycleContext.Oc1uRQkxN5W) || cycleContext.uqEuR9nVCf0.T8huXkMwcj3(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW) != 0)
								{
									if (cycleContext.P7DuRRTbPVk == 1 && !cycleContext.uqEuR9nVCf0.tMEuX1naNQI(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW) && !cycleContext.uqEuR9nVCf0.Q82uXfYNbFB(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW))
									{
										lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, cycleContext.uqEuR9nVCf0.s4ouXphmTyi(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW), cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6(), cycleContext.Oc1uRQkxN5W.PR4umyUGuao(), cycleContext.gqAuRNmDEjW, 1));
									}
									mHoHJ9tR8jk.Remove(tuple);
								}
							}
							else if (cycleContext.P7DuRRTbPVk >= 2)
							{
								mHoHJ9tR8jk.Remove(tuple);
							}
							continue;
						}
						if (cycleContext.P7DuRRTbPVk <= 2 && !cycleContext.uqEuR9nVCf0.tMEuX1naNQI(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW) && !cycleContext.uqEuR9nVCf0.Q82uXfYNbFB(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW))
						{
							int num111;
							(int, ushort, byte) value32;
							if (s61HdnFXhll.TryGetValue(cycleContext.Oc1uRQkxN5W, out value15))
							{
								(num111, _, _) = value15;
							}
							else if (Li5HdalU8TS.TryGetValue(cycleContext.Oc1uRQkxN5W, out value32))
							{
								(num111, _, _) = value32;
							}
							else
							{
								num111 = cycleContext.uqEuR9nVCf0.N72uRo1XVca.Length;
							}
							num31 = num111;
							lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, num31, cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6(), cycleContext.Oc1uRQkxN5W.PR4umyUGuao(), cycleContext.gqAuRNmDEjW, cycleContext.P7DuRRTbPVk));
						}
						if (cycleContext.P7DuRRTbPVk >= 2)
						{
							mHoHJ9tR8jk.Remove(tuple);
						}
						continue;
					}
					if (cycleContext.P7DuRRTbPVk == 1 && cycleContext.tlauRXujYia.LyaumCmUiXL() != jj1HdVNt0Do && !cycleContext.uqEuR9nVCf0.tMEuX1naNQI(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW) && !cycleContext.uqEuR9nVCf0.Q82uXfYNbFB(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW))
					{
						int num112;
						(int, ushort, byte) value34;
						if (s61HdnFXhll.TryGetValue(cycleContext.Oc1uRQkxN5W, out var value33))
						{
							(num112, _, _) = value33;
						}
						else if (Li5HdalU8TS.TryGetValue(cycleContext.Oc1uRQkxN5W, out value34))
						{
							(num112, _, _) = value34;
						}
						else
						{
							num112 = cycleContext.uqEuR9nVCf0.N72uRo1XVca.Length;
						}
						num30 = num112;
						lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, num30, cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6(), cycleContext.Oc1uRQkxN5W.PR4umyUGuao(), cycleContext.gqAuRNmDEjW, 1));
					}
					mHoHJ9tR8jk.Remove(tuple);
				}
				else if (!cycleContext.tlauRXujYia.Windows.All((ImplicitContinuationCatalog.Window w) => cycleContext.P7DuRRTbPVk > w.BjduZR6jWPa()))
				{
					flag42 = cycleContext.tlauRXujYia.Windows.Any((ImplicitContinuationCatalog.Window w) => !w.MEUuZpasecd() && cycleContext.P7DuRRTbPVk <= w.BjduZR6jWPa()) && (flag36 || s61HdnFXhll.ContainsKey(cycleContext.Oc1uRQkxN5W) || Li5HdalU8TS.ContainsKey(cycleContext.Oc1uRQkxN5W));
					int num113 = ((D5CHJuBwjRN(cycleContext.tlauRXujYia.Target) && (flag36 || s61HdnFXhll.ContainsKey(cycleContext.tlauRXujYia.Target))) ? (cycleContext.tlauRXujYia.Windows.Any((ImplicitContinuationCatalog.Window w) => w.MEUuZpasecd() && cycleContext.P7DuRRTbPVk <= w.BjduZR6jWPa()) ? 1 : 0) : 0);
					flag43 = (byte)num113 != 0;
					if (cycleContext.uqEuR9nVCf0.aMFuRMp8dGQ && !cycleContext.uqEuR9nVCf0.Q82uXfYNbFB(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW) && !cycleContext.uqEuR9nVCf0.tMEuX1naNQI(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW) && (flag42 || flag43) && (dictionary6 == null || !dictionary6.ContainsKey(tuple)))
					{
						List<ContinuationEffectNotice> list15 = lcWHd3NQSMB;
						ContinuationEffectNotice continuationEffectNotice7 = new ContinuationEffectNotice(jj1HdVNt0Do, flag42 ? cycleContext.uqEuR9nVCf0.s4ouXphmTyi(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW) : cycleContext.uqEuR9nVCf0.c0cuX9ihh2U(cycleContext.tlauRXujYia.Target), cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6(), cycleContext.Oc1uRQkxN5W.PR4umyUGuao(), cycleContext.gqAuRNmDEjW, cycleContext.P7DuRRTbPVk);
						continuationEffectNotice7.Bvwg2c556Tk(!flag42);
						list15.Add(continuationEffectNotice7);
					}
				}
				else
				{
					mHoHJ9tR8jk.Remove(tuple);
				}
			}
			else if (cycleContext.P7DuRRTbPVk > ImgHJHMUQqh(cycleContext.Oc1uRQkxN5W))
			{
				mHoHJ9tR8jk.Remove(tuple);
			}
			else if (flag36 && !zTEHd0lsHK8.Contains(tuple) && !cycleContext.uqEuR9nVCf0.tMEuX1naNQI(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW))
			{
				lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, cycleContext.uqEuR9nVCf0.s4ouXphmTyi(cycleContext.Oc1uRQkxN5W, cycleContext.gqAuRNmDEjW), cycleContext.Oc1uRQkxN5W.E7RuUfi7sG6(), cycleContext.Oc1uRQkxN5W.PR4umyUGuao(), cycleContext.gqAuRNmDEjW, cycleContext.P7DuRRTbPVk));
			}
			continue;
			IL_dd47:
			int num114 = (flag39 ? _003C_003Ec__DisplayClass96_27.VFluRTRSJxI.Item1 : _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.uqEuR9nVCf0.N72uRo1XVca.Length);
			num19 = num114;
			goto IL_d3fe;
			IL_c4f4:
			if ((!flag39 && !flag41) || !_003C_003Ec__DisplayClass96_27.SZJuR1KowLC.tlauRXujYia.Windows.Any((ImplicitContinuationCatalog.Window w) => w.acAuUEp9k0n()))
			{
				continue;
			}
			if (flag39 && !flag41)
			{
				callbackScope96_8 = _003C_003Ec__DisplayClass96_27;
				if (_003C_003Ec__DisplayClass96_27.SZJuR1KowLC.gqAuRNmDEjW == 3112 && (_003C_003Ec__DisplayClass96_27.VFluRTRSJxI.Item2 & 0x8000) != 0)
				{
					GuardState guardState7 = BattleState.Find((_003C_003Ec__DisplayClass96_27.SZJuR1KowLC.Oc1uRQkxN5W.E7RuUfi7sG6() == _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.uqEuR9nVCf0.jgVuR0qj55e.MyUin) ? _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.uqEuR9nVCf0.jgVuR0qj55e.MySpirits : _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.uqEuR9nVCf0.jgVuR0qj55e.RivalSpirits, _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.Oc1uRQkxN5W.PR4umyUGuao())?.GuardEffects.GetValueOrDefault(_003C_003Ec__DisplayClass96_27.SZJuR1KowLC.gqAuRNmDEjW);
					if (guardState7 != null && guardState7.Turns == 1 && !guardState7.CountdownUnknown && !guardState7.Permanent && guardState7.StartedAtRound == _003C_003Ec__DisplayClass96_27.SZJuR1KowLC.tlauRXujYia.BOrutoP1rO1())
					{
						num101 = ((guardState7.LastSettledRound + 1 == jj1HdVNt0Do) ? 1 : 0);
						goto IL_dcae;
					}
				}
				num101 = 0;
				goto IL_dcae;
			}
			goto IL_dd47;
		}
		foreach (KeyValuePair<(int, Pet, uint), Readout> item12 in uulHdYHZ3Y2)
		{
			item12.Deconstruct(out var key22, out value3);
			(int, Pet, uint) tuple35 = key22;
			Readout readout10 = value3;
			if (readout10.FUNutVCsVRU() && !readout10.eF4utWvI7Ac() && readout10.cfLutn0xs8u() > 0)
			{
				zTEHd0lsHK8.Add((tuple35.Item2, tuple35.Item3));
			}
		}
		CS_0024_003C_003E8__locals774.kKLuRx6lour = WCHHdu4c5Ur;
		if (CS_0024_003C_003E8__locals774.kKLuRx6lour != null && CS_0024_003C_003E8__locals774.kKLuRx6lour.ghFgUQqgkFF())
		{
			lcWHd3NQSMB.RemoveAll((ContinuationEffectNotice n) => !CS_0024_003C_003E8__locals774.kKLuRx6lour.KI5gUvN5i5W(n));
		}
		enumerator7 = lcWHd3NQSMB.GetEnumerator();
		try
		{
			while (enumerator7.MoveNext())
			{
				ContinuationEffectNotice current7 = enumerator7.Current;
				if (!current7.IsGuard || current7.SkillId != 2436)
				{
					zTEHd0lsHK8.Add((new Pet(current7.OwnerUin, current7.SourceIndex), current7.SkillId));
				}
			}
		}
		finally
		{
			((IDisposable)enumerator7).Dispose();
		}
		if (dictionary7 != null)
		{
			foreach (KeyValuePair<(Pet, uint), Cycle> item13 in dictionary7)
			{
				item13.Deconstruct(out key, out value2);
				(Pet, uint) tuple36 = key;
				Cycle value35 = value2;
				if (!zTEHd0lsHK8.Contains(tuple36))
				{
					mHoHJ9tR8jk[tuple36] = value35;
				}
			}
		}
		if (frame.CombatResInfo != null && frame.Spirit0Uid != frame.Spirit1Uid && (CS_0024_003C_003E8__locals774.a6tuRP0sHdO > 0 || frame.Blocks.Any((FightBlock block) => block.Kind == FightBlockKind.Buff)))
		{
			CS_0024_003C_003E8__locals774.v92uRbwLW8X(frame.Spirit0Uid, frame.Spirit0Base.Md);
			CS_0024_003C_003E8__locals774.v92uRbwLW8X(frame.Spirit1Uid, frame.Spirit1Base.Md);
		}
	}

	private void FtWHJUy4t2e(Pet P_0)
	{
		if (LgCHJkMWuuR.Count == 0)
		{
			return;
		}
		KeyValuePair<(Pet, uint), (Pet, uint)>[] array = LgCHJkMWuuR.ToArray();
		KeyValuePair<(Pet, uint), (Pet, uint)>[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			KeyValuePair<(Pet, uint), (Pet, uint)> keyValuePair = array2[i];
			var (key, tuple3) = keyValuePair;
			if (key.Item1 == P_0 || (key.Item2 != 1636 && tuple3.Item1 == P_0))
			{
				LgCHJkMWuuR.Remove(key);
			}
		}
	}

	private int z0mHJmsHg6k(AttackResInfo P_0, Pet P_1, Pet P_2, CombatModel P_3, bool P_4, bool P_5, bool P_6)
	{
		CallbackScope98_0 CS_0024_003C_003E8__locals71 = new CallbackScope98_0();
		CS_0024_003C_003E8__locals71.HgxuNnUH5uT = P_2;
		CS_0024_003C_003E8__locals71.VsBuNaJLLUO = P_1;
		CS_0024_003C_003E8__locals71.vMFuNVXUSU9 = P_0;
		(Pet, uint) key = (CS_0024_003C_003E8__locals71.VsBuNaJLLUO, CS_0024_003C_003E8__locals71.vMFuNVXUSU9.SkillId);
		AttackAffect[] source = CS_0024_003C_003E8__locals71.vMFuNVXUSU9.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals71.HgxuNnUH5uT.E7RuUfi7sG6() && f.Index == CS_0024_003C_003E8__locals71.HgxuNnUH5uT.PR4umyUGuao()).ToArray();
		AttackAffect[] source2 = CS_0024_003C_003E8__locals71.vMFuNVXUSU9.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals71.VsBuNaJLLUO.E7RuUfi7sG6() && f.Index == CS_0024_003C_003E8__locals71.VsBuNaJLLUO.PR4umyUGuao()).ToArray();
		CS_0024_003C_003E8__locals71.RQmuN3x5Old = BattleState.Find((CS_0024_003C_003E8__locals71.VsBuNaJLLUO.E7RuUfi7sG6() == P_3.MyUin) ? P_3.MySpirits : P_3.RivalSpirits, CS_0024_003C_003E8__locals71.VsBuNaJLLUO.PR4umyUGuao());
		if (CS_0024_003C_003E8__locals71.RQmuN3x5Old == null)
		{
			return 0;
		}
		CS_0024_003C_003E8__locals71.ulYuNl3y10h = CS_0024_003C_003E8__locals71.vMFuNVXUSU9.SkillId == 2038 && CS_0024_003C_003E8__locals71.RQmuN3x5Old.Id == 2559;
		(Pet, uint) value;
		bool flag = LgCHJkMWuuR.TryGetValue(key, out value) && jj1HdVNt0Do > value.Item2 && (((CS_0024_003C_003E8__locals71.vMFuNVXUSU9.SkillId == 1636) | CS_0024_003C_003E8__locals71.ulYuNl3y10h) || value.Item1 == CS_0024_003C_003E8__locals71.HgxuNnUH5uT);
		if (CS_0024_003C_003E8__locals71.vMFuNVXUSU9.SkillId != 1771)
		{
			if (CS_0024_003C_003E8__locals71.vMFuNVXUSU9.SkillId == 1636)
			{
				if (CS_0024_003C_003E8__locals71.vMFuNVXUSU9 == null || CS_0024_003C_003E8__locals71.vMFuNVXUSU9.Weather != 7 || CS_0024_003C_003E8__locals71.vMFuNVXUSU9.SkillBgFlag != 6 || (!P_4 && !source2.Any((AttackAffect f) => f.ProVars.Ve == -2)))
				{
					if (flag && jj1HdVNt0Do - value.Item2 == 2 && aDYHdlvWMa7 == 7 && !P_4 && !P_5 && CS_0024_003C_003E8__locals71.RQmuN3x5Old.MaxHp > 0 && source2.Any((AttackAffect f) => f.HpVar.HitTimes > 0 && (f.HpVar.HpV == CS_0024_003C_003E8__locals71.RQmuN3x5Old.MaxHp / 2 || (CS_0024_003C_003E8__locals71.vMFuNVXUSU9.MyDetreat > 0 && f.HpVar.HpV == CS_0024_003C_003E8__locals71.RQmuN3x5Old.MaxHp / 2 * CS_0024_003C_003E8__locals71.vMFuNVXUSU9.MyDetreat / 100))) && source2.Any((AttackAffect f) => f.ProVars.Md == 2) && source2.Any((AttackAffect f) => f.IsPp))
					{
						return 2;
					}
				}
				else
				{
					LgCHJkMWuuR[key] = (CS_0024_003C_003E8__locals71.HgxuNnUH5uT, jj1HdVNt0Do);
				}
				return 0;
			}
			if (CS_0024_003C_003E8__locals71.vMFuNVXUSU9.SkillId == 3898)
			{
				if (source.Any((AttackAffect f) => f.HpVar.HitTimes > 0) && (source.Any((AttackAffect f) => f.IsPp) || (source2.Any((AttackAffect f) => f.ProVars.Ma < 0) && !source2.Any((AttackAffect f) => f.ProVars.Ma > 0))))
				{
					LgCHJkMWuuR[key] = (CS_0024_003C_003E8__locals71.HgxuNnUH5uT, jj1HdVNt0Do);
				}
				else if (flag && jj1HdVNt0Do - value.Item2 == 2 && !P_4 && !P_5 && source.Any(delegate(AttackAffect f)
				{
					HpVar hpVar = f.HpVar;
					return (object)hpVar != null && hpVar.HitTimes > 0 && hpVar.HpV < 0;
				}) && source2.Any((AttackAffect f) => f.ProVars.Ma == 2))
				{
					return 1;
				}
				return 0;
			}
			CS_0024_003C_003E8__locals71.aPJuNWDVGbe = CS_0024_003C_003E8__locals71.RQmuN3x5Old.QCogiQBbtDU(CS_0024_003C_003E8__locals71.vMFuNVXUSU9.SkillId);
			bool flag2 = CS_0024_003C_003E8__locals71.RQmuN3x5Old.MaxHp <= 0;
			if (!flag2)
			{
				bool flag3 = ((CS_0024_003C_003E8__locals71.aPJuNWDVGbe < 0 || CS_0024_003C_003E8__locals71.aPJuNWDVGbe >= 4) ? true : false);
				flag2 = flag3;
			}
			if (flag2)
			{
				return 0;
			}
			CS_0024_003C_003E8__locals71.nV9uNI1T3ZJ = (from f in source2
				where f.IsPp && f.PpVar.Length == 4
				select f.PpVar).ToArray();
			if (!(!flag || P_4 || P_5) || (CS_0024_003C_003E8__locals71.vMFuNVXUSU9.OtherImbuff != 8191 && (CS_0024_003C_003E8__locals71.vMFuNVXUSU9.OtherImbuff & 0x8080) == 0) || !(P_4 || P_5) || CS_0024_003C_003E8__locals71.nV9uNI1T3ZJ.Length == 0 || !source2.Any((AttackAffect f) => f.HpVar.HitTimes > 0 && (!CS_0024_003C_003E8__locals71.ulYuNl3y10h || f.HpVar.HpV == CS_0024_003C_003E8__locals71.RQmuN3x5Old.MaxHp / 10)))
			{
				CallbackScope98_1 CS_0024_003C_003E8__locals79 = new CallbackScope98_1();
				CS_0024_003C_003E8__locals79.FhYuNjT1lch = CS_0024_003C_003E8__locals71;
				if (flag && jj1HdVNt0Do - value.Item2 <= 2 && !P_4 && !P_5)
				{
					CS_0024_003C_003E8__locals79.KkUuNBF35Nd = dCIHdKHiPKW[CS_0024_003C_003E8__locals79.FhYuNjT1lch.VsBuNaJLLUO].bpwutsBnTka;
					if (CS_0024_003C_003E8__locals79.KkUuNBF35Nd != null && CS_0024_003C_003E8__locals79.KkUuNBF35Nd.Length == 4 && CS_0024_003C_003E8__locals79.FhYuNjT1lch.nV9uNI1T3ZJ.Length == 1 && CS_0024_003C_003E8__locals79.FhYuNjT1lch.nV9uNI1T3ZJ[0][CS_0024_003C_003E8__locals79.FhYuNjT1lch.aPJuNWDVGbe] == CS_0024_003C_003E8__locals79.KkUuNBF35Nd[CS_0024_003C_003E8__locals79.FhYuNjT1lch.aPJuNWDVGbe] && (CS_0024_003C_003E8__locals79.KkUuNBF35Nd[CS_0024_003C_003E8__locals79.FhYuNjT1lch.aPJuNWDVGbe] == 0 || (CS_0024_003C_003E8__locals79.FhYuNjT1lch.RQmuN3x5Old.Id == 2559 && (P_6 || (CS_0024_003C_003E8__locals79.FhYuNjT1lch.VsBuNaJLLUO.E7RuUfi7sG6() == P_3.MyUin && P_3.GetActionRequestTracker().HasDifferentAck(jj1HdVNt0Do, CS_0024_003C_003E8__locals79.FhYuNjT1lch.VsBuNaJLLUO.PR4umyUGuao(), CS_0024_003C_003E8__locals79.FhYuNjT1lch.vMFuNVXUSU9.SkillId))))) && source2.Any((AttackAffect f) => f.HpVar.HitTimes > 0 && f.HpVar.HpV == CS_0024_003C_003E8__locals79.FhYuNjT1lch.RQmuN3x5Old.MaxHp / 10) && Enumerable.Range(0, 4).All((int i) => CS_0024_003C_003E8__locals79.FhYuNjT1lch.nV9uNI1T3ZJ[0][i] == CS_0024_003C_003E8__locals79.KkUuNBF35Nd[i] || (i != CS_0024_003C_003E8__locals79.FhYuNjT1lch.aPJuNWDVGbe && CS_0024_003C_003E8__locals79.FhYuNjT1lch.nV9uNI1T3ZJ[0][i] == CS_0024_003C_003E8__locals79.KkUuNBF35Nd[i] + 1)) && (Enumerable.Range(0, 4).Any((int i) => CS_0024_003C_003E8__locals79.FhYuNjT1lch.nV9uNI1T3ZJ[0][i] > CS_0024_003C_003E8__locals79.KkUuNBF35Nd[i]) || CS_0024_003C_003E8__locals79.FhYuNjT1lch.RQmuN3x5Old.Id == 2559))
					{
						return (int)(jj1HdVNt0Do - value.Item2);
					}
				}
			}
			else
			{
				LgCHJkMWuuR[key] = (CS_0024_003C_003E8__locals71.ulYuNl3y10h ? CS_0024_003C_003E8__locals71.VsBuNaJLLUO : CS_0024_003C_003E8__locals71.HgxuNnUH5uT, jj1HdVNt0Do);
			}
			return 0;
		}
		if (CS_0024_003C_003E8__locals71.vMFuNVXUSU9.SkillType == 1 && source2.Any((AttackAffect f) => f.ProVars.Ma == -1) && (P_4 || source.Any(delegate(AttackAffect f)
		{
			HpVar hpVar = f.HpVar;
			return (object)hpVar != null && hpVar.HitTimes > 0 && hpVar.HpV < 0;
		})))
		{
			LgCHJkMWuuR[key] = (CS_0024_003C_003E8__locals71.HgxuNnUH5uT, jj1HdVNt0Do);
		}
		else if (flag && !P_4)
		{
			uint num = jj1HdVNt0Do - value.Item2;
			if ((num - 1 <= 1 && CS_0024_003C_003E8__locals71.vMFuNVXUSU9.SkillType == 5) || (num == 3 && source.Any(delegate(AttackAffect f)
			{
				HpVar hpVar = f.HpVar;
				return (object)hpVar != null && hpVar.HitTimes > 0 && hpVar.HpV == -9999;
			})))
			{
				return (int)num;
			}
		}
		return 0;
	}

	private void eN0HJt3Ukjf(AttackResInfo P_0, Pet P_1, bool P_2, int P_3, CombatModel P_4)
	{
		if (P_2 && P_0 != null && P_0.SkillId == 3699 && P_0.SkillType == 1 && P_0.IsHurt && !P_0.IsMiss && P_0.SkillBgFlag == 6 && P_0.Weather == 14 && P_0.MyImdebuff == 1 && (P_0.MyImbuff & 0x8000) != 0)
		{
			VcSHd6T568D[P_1] = jj1HdVNt0Do;
		}
		int num = ((VcSHd6T568D.Count == 0 || aDYHdlvWMa7 != 14) ? 1 : 0);
		bool flag = (byte)num != 0;
		if (flag)
		{
			goto IL_0125;
		}
		bool flag2;
		if (P_0 != null)
		{
			byte skillType = P_0.SkillType;
			if ((skillType == 1 || skillType == 5) && !P_0.IsMiss)
			{
				byte weather = P_0.Weather;
				if (weather != 0 && weather != 14)
				{
					flag2 = true;
					goto IL_02fa;
				}
			}
		}
		flag2 = false;
		goto IL_02fa;
		IL_02fa:
		flag = !flag2;
		goto IL_0125;
		IL_0125:
		if (flag)
		{
			return;
		}
		KeyValuePair<Pet, uint>[] array = VcSHd6T568D.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			CallbackScope99_0 CS_0024_003C_003E8__locals10 = new CallbackScope99_0();
			KeyValuePair<Pet, uint> keyValuePair = array[i];
			CallbackScope99_0 callbackScope99_ = CS_0024_003C_003E8__locals10;
			KeyValuePair<Pet, uint> keyValuePair2 = keyValuePair;
			uint num3;
			(callbackScope99_.t6JuNUurBVa, num3) = keyValuePair2;
			VcSHd6T568D.Remove(CS_0024_003C_003E8__locals10.t6JuNUurBVa);
			if (CS_0024_003C_003E8__locals10.t6JuNUurBVa.E7RuUfi7sG6() != P_1.E7RuUfi7sG6() && D5CHJuBwjRN(CS_0024_003C_003E8__locals10.t6JuNUurBVa) && jj1HdVNt0Do < num3 + 6)
			{
				SpiritState spiritState = BattleState.Find((CS_0024_003C_003E8__locals10.t6JuNUurBVa.E7RuUfi7sG6() == P_4.MyUin) ? P_4.MySpirits : P_4.RivalSpirits, CS_0024_003C_003E8__locals10.t6JuNUurBVa.PR4umyUGuao());
				if (spiritState != null && spiritState.TalentId == 109 && spiritState.TalentLevel > 0 && P_0.AttackAffects.Any((AttackAffect af) => ji3HJwWImWV(af, CS_0024_003C_003E8__locals10.t6JuNUurBVa)) && s3vHJChbQm5(P_0, P_1, CS_0024_003C_003E8__locals10.t6JuNUurBVa))
				{
					List<ContinuationEffectNotice> list = lcWHd3NQSMB;
					ContinuationEffectNotice continuationEffectNotice = new ContinuationEffectNotice(jj1HdVNt0Do, P_3, CS_0024_003C_003E8__locals10.t6JuNUurBVa.E7RuUfi7sG6(), CS_0024_003C_003E8__locals10.t6JuNUurBVa.PR4umyUGuao(), 3699u, 1, Permanent: false, IsGuard: false, IsExpiry: false, OnDeath: false, BroadcastContinuationKind.ConditionalSettlement);
					continuationEffectNotice.P66g2uGGp8c(P_0);
					list.Add(continuationEffectNotice);
				}
			}
		}
	}

	private static bool ji3HJwWImWV(AttackAffect P_0, Pet P_1)
	{
		if (P_0.Id == P_1.E7RuUfi7sG6() && P_0.Index == P_1.PR4umyUGuao() && !P_0.IsPp && !P_0.HasAllHp)
		{
			HpVar hpVar = P_0.HpVar;
			if ((object)hpVar != null && hpVar.HitTimes == 0 && hpVar.HpV == 0 && P_0.BuffVars.Count == 0 && P_0.ImmunityVars.Count == 0)
			{
				return P_0.ProVars == new SpiritProps(0, 0, 0, 1, 0, 0, 0, 0);
			}
		}
		return false;
	}

	private bool s3vHJChbQm5(AttackResInfo P_0, Pet P_1, Pet P_2)
	{
		SettlementObservationState value = null;
		Cycle value2 = null;
		uint value3 = 0u;
		CallbackScope101_0 CS_0024_003C_003E8__locals10 = new CallbackScope101_0();
		CS_0024_003C_003E8__locals10.RKLuhqxxWiY = P_1;
		CS_0024_003C_003E8__locals10.sVbuhvaoXhE = P_2;
		byte weather;
		byte skillBgFlag;
		if (P_0 != null)
		{
			uint skillId = P_0.SkillId;
			if (skillId > 3270)
			{
				if (skillId <= 3676)
				{
					if (skillId > 3405)
					{
						if (skillId <= 3598)
						{
							if (skillId == 3489)
							{
								weather = P_0.Weather;
								if (weather == 16)
								{
									goto IL_0522;
								}
							}
							else if (skillId == 3598)
							{
								weather = P_0.Weather;
								if (weather == 8)
								{
									goto IL_0522;
								}
								goto IL_0458;
							}
						}
						else
						{
							if (skillId == 3602)
							{
								goto IL_064f;
							}
							if (skillId == 3676)
							{
								weather = P_0.Weather;
								if (weather == 21)
								{
									goto IL_0522;
								}
							}
						}
					}
					else if (skillId != 3309 && skillId != 3402)
					{
						if (skillId == 3405)
						{
							goto IL_0504;
						}
					}
					else
					{
						weather = P_0.Weather;
						if (weather == 9)
						{
							goto IL_0522;
						}
					}
				}
				else if (skillId > 3812)
				{
					if (skillId <= 3896)
					{
						if (skillId == 3839)
						{
							goto IL_043b;
						}
						if (skillId == 3896)
						{
							goto IL_01b9;
						}
					}
					else
					{
						if (skillId == 3910)
						{
							goto IL_01b9;
						}
						if (skillId == 3932)
						{
							goto IL_0504;
						}
					}
				}
				else
				{
					if (skillId == 3694)
					{
						goto IL_039b;
					}
					if (skillId == 3696)
					{
						weather = P_0.Weather;
						if (weather == 11)
						{
							goto IL_0669;
						}
					}
					else if (skillId == 3812)
					{
						goto IL_0504;
					}
				}
			}
			else if (skillId > 2710)
			{
				if (skillId > 3044)
				{
					if (skillId > 3225)
					{
						if (skillId == 3267)
						{
							goto IL_039b;
						}
						if (skillId == 3270)
						{
							goto IL_043b;
						}
					}
					else if (skillId == 3047)
					{
						weather = P_0.Weather;
						if (weather == 19)
						{
							goto IL_0669;
						}
					}
					else if (skillId == 3225)
					{
						weather = P_0.Weather;
						if (weather != 9)
						{
							goto IL_0458;
						}
						goto IL_0522;
					}
				}
				else
				{
					if (skillId == 2796)
					{
						goto IL_0504;
					}
					if (skillId != 2798)
					{
						if (skillId == 3044)
						{
							weather = P_0.Weather;
							if (weather == 19)
							{
								goto IL_0522;
							}
						}
					}
					else
					{
						weather = P_0.Weather;
						if (weather == 21)
						{
							skillBgFlag = P_0.SkillBgFlag;
							if (skillBgFlag >= 1 && skillBgFlag <= 3)
							{
								goto IL_064b;
							}
						}
					}
				}
			}
			else if (skillId <= 2412)
			{
				if (skillId != 1756)
				{
					if (skillId != 2004)
					{
						if (skillId == 2412)
						{
							goto IL_039b;
						}
					}
					else
					{
						weather = P_0.Weather;
						if (weather == 11)
						{
							goto IL_0591;
						}
					}
				}
				else
				{
					weather = P_0.Weather;
					if (weather == 16)
					{
						goto IL_0591;
					}
				}
			}
			else
			{
				if (skillId == 2646)
				{
					goto IL_064f;
				}
				if (skillId == 2674)
				{
					goto IL_0504;
				}
				if (skillId == 2710)
				{
					weather = P_0.Weather;
					if (weather == 5)
					{
						goto IL_0522;
					}
				}
			}
		}
		goto IL_06a3;
		IL_039b:
		weather = P_0.Weather;
		if (weather == 11)
		{
			goto IL_0522;
		}
		goto IL_06a3;
		IL_0504:
		weather = P_0.Weather;
		if (weather == 100)
		{
			goto IL_064b;
		}
		goto IL_06a3;
		IL_0923:
		bool flag;
		if (!flag || !AdkHdoZIxEX.TryGetValue(CS_0024_003C_003E8__locals10.sVbuhvaoXhE, out value3) || jj1HdVNt0Do - value3 > 1 || !dCIHdKHiPKW.TryGetValue(CS_0024_003C_003E8__locals10.sVbuhvaoXhE, out value))
		{
			return false;
		}
		short[] array = (from af in P_0.AttackAffects
			where af.Id == CS_0024_003C_003E8__locals10.sVbuhvaoXhE.E7RuUfi7sG6() && af.Index == CS_0024_003C_003E8__locals10.sVbuhvaoXhE.PR4umyUGuao() && af.ProVars.Md != 0
			select af.ProVars.Md).ToArray();
		if (value.VTZutpgEQNT[3] == 0 && array != null && array.Length == 1 && array[0] == 1)
		{
			return true;
		}
		if (P_0.SkillId != 3633 || value.VTZutpgEQNT[3] != 1)
		{
			return false;
		}
		if (array == null || array.Length != 3 || array[0] != -1 || array[1] != -1)
		{
			return false;
		}
		return array[2] == 1;
		IL_064f:
		weather = P_0.Weather;
		if (weather == 8)
		{
			goto IL_0522;
		}
		goto IL_06a3;
		IL_0458:
		if (weather == 13)
		{
			goto IL_0522;
		}
		goto IL_06a3;
		IL_064b:
		flag = true;
		goto IL_06a7;
		IL_091b:
		flag = true;
		goto IL_0923;
		IL_0522:
		skillBgFlag = P_0.SkillBgFlag;
		if (skillBgFlag == 6)
		{
			goto IL_064b;
		}
		goto IL_06a3;
		IL_06a3:
		flag = false;
		goto IL_06a7;
		IL_06a7:
		if (flag)
		{
			return true;
		}
		if (P_0 != null && P_0.SkillId == 1284 && P_0.Weather == 21 && P_0.SkillBgFlag == 2 && CKNHdOh5ukK.GetValueOrDefault(CS_0024_003C_003E8__locals10.RKLuhqxxWiY) == 2797 && P_0.AttackAffects.Any(delegate(AttackAffect af)
		{
			if (af.Id == CS_0024_003C_003E8__locals10.RKLuhqxxWiY.E7RuUfi7sG6() && af.Index == CS_0024_003C_003E8__locals10.RKLuhqxxWiY.PR4umyUGuao())
			{
				HpVar hpVar = af.HpVar;
				if ((object)hpVar != null && hpVar.HitTimes > 0 && hpVar.HpV < 0)
				{
					return hpVar.HpLeft == 0;
				}
				return false;
			}
			return false;
		}))
		{
			return true;
		}
		if (P_0 != null && P_0.SkillId == 3492 && P_0.Weather == 16 && P_0.SkillBgFlag == 5 && mHoHJ9tR8jk.TryGetValue((CS_0024_003C_003E8__locals10.RKLuhqxxWiY, 3489u), out value2) && jj1HdVNt0Do < value2.nsIumVvLU2F() + 6)
		{
			return true;
		}
		if (P_0 != null)
		{
			uint skillId = P_0.SkillId;
			if (skillId == 3277)
			{
				if (P_0.Weather == 8 && P_0.SkillBgFlag == 4)
				{
					goto IL_091b;
				}
			}
			else if (skillId == 3633 && P_0.Weather == 100)
			{
				goto IL_091b;
			}
		}
		flag = false;
		goto IL_0923;
		IL_0669:
		skillBgFlag = P_0.SkillBgFlag;
		if (skillBgFlag == 3)
		{
			goto IL_064b;
		}
		goto IL_06a3;
		IL_01b9:
		weather = P_0.Weather;
		if (weather == 24)
		{
			goto IL_0522;
		}
		goto IL_06a3;
		IL_0591:
		skillBgFlag = P_0.SkillBgFlag;
		if (skillBgFlag == 5)
		{
			goto IL_064b;
		}
		goto IL_06a3;
		IL_043b:
		weather = P_0.Weather;
		if (weather == 11)
		{
			skillBgFlag = P_0.SkillBgFlag;
			if (skillBgFlag == 4)
			{
				goto IL_064b;
			}
		}
		goto IL_06a3;
	}

	private void c4FHJhnMRIn(AttackResInfo P_0, Pet P_1, int P_2, CombatModel P_3, CombatCatalog P_4)
	{
		CallbackScope102_0 CS_0024_003C_003E8__locals26 = new CallbackScope102_0();
		CS_0024_003C_003E8__locals26.FmCuhmEjOue = P_1;
		CS_0024_003C_003E8__locals26.QgeuhtgOP7i = P_4;
		CS_0024_003C_003E8__locals26.Id0uhwCYdYl = P_0;
		if (CS_0024_003C_003E8__locals26.Id0uhwCYdYl.SkillId != 3940 && !oGCHdS2YWiU.Contains(CS_0024_003C_003E8__locals26.FmCuhmEjOue))
		{
			return;
		}
		CombatSkill combatSkill = CS_0024_003C_003E8__locals26.QgeuhtgOP7i.Skill(CS_0024_003C_003E8__locals26.Id0uhwCYdYl.SkillId);
		if (combatSkill == null || combatSkill.Property != 18)
		{
			return;
		}
		List<SpiritState> list = ((CS_0024_003C_003E8__locals26.FmCuhmEjOue.E7RuUfi7sG6() == P_3.MyUin) ? P_3.MySpirits : P_3.RivalSpirits);
		SpiritState spiritState = BattleState.Find(list, CS_0024_003C_003E8__locals26.FmCuhmEjOue.PR4umyUGuao());
		if (oGCHdS2YWiU.Remove(CS_0024_003C_003E8__locals26.FmCuhmEjOue) && CS_0024_003C_003E8__locals26.Id0uhwCYdYl != null && CS_0024_003C_003E8__locals26.Id0uhwCYdYl.SkillId == 3938 && CS_0024_003C_003E8__locals26.Id0uhwCYdYl.Weather == 22 && CS_0024_003C_003E8__locals26.Id0uhwCYdYl.SkillBgFlag == 6 && !CS_0024_003C_003E8__locals26.Id0uhwCYdYl.IsMiss)
		{
			int[][] array = (from pet in list
				where pet.Index != CS_0024_003C_003E8__locals26.FmCuhmEjOue.PR4umyUGuao()
				select CS_0024_003C_003E8__locals26.QgeuhtgOP7i.Spirit(pet.Id)?.Features).ToArray();
			if (array.Length != 0 && array.All((int[] features) => features != null && features.Length != 0 && features.All((int id) => id > 0)))
			{
				int num = 15 * array.Sum((int[] features) => features.Length);
				object obj = CS_0024_003C_003E8__locals26.Id0uhwCYdYl.AttackAffects.LastOrDefault(delegate(AttackAffect effect)
				{
					if (effect.Id == CS_0024_003C_003E8__locals26.Id0uhwCYdYl.DefenseId && effect.Index == CS_0024_003C_003E8__locals26.Id0uhwCYdYl.DefenseIndex && !effect.IsPp)
					{
						HpVar hpVar2 = effect.HpVar;
						if ((object)hpVar2 != null && hpVar2.HitTimes > 0)
						{
							return hpVar2.HpV < 0;
						}
						return false;
					}
					return false;
				})?.HpVar;
				HpVar hpVar = (HpVar)obj;
				if ((object)hpVar != null && hpVar.HitTimes == 1 && hpVar.HpV == -num)
				{
					lcWHd3NQSMB.Add(new ContinuationEffectNotice(jj1HdVNt0Do, P_2, CS_0024_003C_003E8__locals26.FmCuhmEjOue.E7RuUfi7sG6(), CS_0024_003C_003E8__locals26.FmCuhmEjOue.PR4umyUGuao(), 3940u, 1, Permanent: false, IsGuard: false, IsExpiry: false, OnDeath: false, BroadcastContinuationKind.ConditionalSettlement));
				}
			}
		}
		if (CS_0024_003C_003E8__locals26.Id0uhwCYdYl.SkillId == 3940 && !CS_0024_003C_003E8__locals26.Id0uhwCYdYl.IsMiss && spiritState != null && spiritState.SkillIds.Length == 4)
		{
			int[] array2 = spiritState.SkillIds.Select((ushort id) => CS_0024_003C_003E8__locals26.QgeuhtgOP7i.Skill(id)?.Property ?? 0).Distinct().ToArray();
			if (array2.Length <= 2 && array2.All((int id) => id > 0))
			{
				oGCHdS2YWiU.Add(CS_0024_003C_003E8__locals26.FmCuhmEjOue);
			}
		}
	}

	internal int H9qHJXNdopc(SkillCastEvent P_0)
	{
		if (P_0.Round != jj1HdVNt0Do)
		{
			return 0;
		}
		return bfiHJsSnq9V.GetValueOrDefault((P_0.Order, new Pet(P_0.CasterUin, P_0.CasterIndex), P_0.SkillId));
	}

	internal bool UVkHJRnFlTb(SkillCastEvent P_0)
	{
		return YiiHJTYOA00.Add((new Pet(P_0.CasterUin, P_0.CasterIndex), P_0.SkillId));
	}

	internal int? BCAHJQtceVH(SkillCastEvent P_0, BattleState P_1, out bool P_2)
	{
		P_2 = false;
		int num = H9qHJXNdopc(P_0);
		if (num > 0)
		{
			return num;
		}
		if (P_0.Round != jj1HdVNt0Do || !uulHdYHZ3Y2.TryGetValue((P_0.Order, new Pet(P_0.CasterUin, P_0.CasterIndex), P_0.SkillId), out var value))
		{
			return null;
		}
		List<SpiritState> list = ((P_0.CasterUin == P_1.MyUin) ? P_1.MySpirits : P_1.RivalSpirits);
		if (eerHJNWXxPL(value, P_0, BattleState.Find(list, P_0.CasterIndex)?.Guards))
		{
			return 0;
		}
		P_2 = value.eF4utWvI7Ac();
		return (value.FUNutVCsVRU() && !value.eF4utWvI7Ac()) ? value.cfLutn0xs8u() : 0;
	}

	private static bool eerHJNWXxPL(Readout P_0, SkillCastEvent P_1, IEnumerable<GuardState>? guards)
	{
		CallbackScope106_0 CS_0024_003C_003E8__locals5 = new CallbackScope106_0();
		CS_0024_003C_003E8__locals5.agmuhh8qbAd = P_1;
		if (P_0.BJhutZ2vSCH() && CS_0024_003C_003E8__locals5.agmuhh8qbAd.SkillType == 1)
		{
			return guards?.Any((GuardState g) => g.SkillId == CS_0024_003C_003E8__locals5.agmuhh8qbAd.SkillId && g.StartedAtRound == CS_0024_003C_003E8__locals5.agmuhh8qbAd.Round && g.LastSettledRound == CS_0024_003C_003E8__locals5.agmuhh8qbAd.Round && g.ElapsedTurns == 1 && ImplicitContinuationCatalog.W8JHDIracP0(g)) ?? false;
		}
		return false;
	}

	internal SkillCastEvent Q91HJ2qbRoq(SkillCastEvent P_0, BattleState P_1)
	{
		Cycle value = null;
		CallbackScope107_0 CS_0024_003C_003E8__locals33 = new CallbackScope107_0();
		CS_0024_003C_003E8__locals33.IdGuhRrfVdQ = P_0;
		int num = H9qHJXNdopc(CS_0024_003C_003E8__locals33.IdGuhRrfVdQ);
		Readout value2;
		IEnumerable<GuardState> enumerable;
		bool flag4;
		bool flag3;
		if (num <= 0)
		{
			if (CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.Round != jj1HdVNt0Do || !uulHdYHZ3Y2.TryGetValue((CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.Order, new Pet(CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.CasterUin, CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.CasterIndex), CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.SkillId), out value2))
			{
				if (CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.SkillId == 2436 && CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.ImplicitContinuation)
				{
					int? implicitPhase = CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.ImplicitPhase;
					if (implicitPhase.HasValue && implicitPhase.GetValueOrDefault() > 1)
					{
						return CS_0024_003C_003E8__locals33.IdGuhRrfVdQ with
						{
							ImplicitPhase = CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.ImplicitPhase - 1,
							ContinuationKind = BroadcastContinuationKind.ImplicitSettlement
						};
					}
				}
				return CS_0024_003C_003E8__locals33.IdGuhRrfVdQ;
			}
			List<SpiritState> list = ((CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.CasterUin != P_1.MyUin) ? P_1.RivalSpirits : P_1.MySpirits);
			Pet item = new Pet(CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.CasterUin, CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.CasterIndex);
			enumerable = BattleState.Find(list, CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.CasterIndex)?.Guards;
			if (eerHJNWXxPL(value2, CS_0024_003C_003E8__locals33.IdGuhRrfVdQ, enumerable))
			{
				bool flag = iFpHdJSA6hV.Add((item, CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.SkillId));
				if (flag && mHoHJ9tR8jk.TryGetValue((item, CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.SkillId), out value))
				{
					Dictionary<(Pet, uint), Cycle> dictionary = mHoHJ9tR8jk;
					(Pet, uint) key = (item, CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.SkillId);
					Cycle cycle = value.V04um7Hdxhs();
					cycle.YBDumlvKetR(CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.Round);
					cycle.tR4utG6hugL(0u);
					cycle.Target = new Pet(CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.TargetUin, CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.TargetIndex);
					dictionary[key] = cycle;
				}
				return CS_0024_003C_003E8__locals33.IdGuhRrfVdQ with
				{
					ImplicitPhase = 0,
					ImplicitContinuation = false,
					ContinuationPhaseUnknown = false,
					IsImplicitExpiry = false,
					ShowActivePhase = false,
					SuppressContinuationCast = !flag,
					ContinuationKind = BroadcastContinuationKind.ImplicitSettlement
				};
			}
			int num2 = ((value2.FUNutVCsVRU() && value2.Kind == BroadcastContinuationKind.ImplicitSettlement) ? 1 : 0);
			bool flag2 = (byte)num2 != 0;
			uint skillId;
			if (flag2)
			{
				skillId = CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.SkillId;
				flag3 = ((skillId == 2622 || skillId == 3909 || skillId == 3965) ? true : false);
				flag2 = !flag3;
			}
			flag4 = flag2;
			if (!flag4)
			{
				goto IL_051b;
			}
			skillId = CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.SkillId;
			if (skillId > 2711)
			{
				if (skillId == 2970 || skillId == 2997)
				{
					goto IL_02ca;
				}
			}
			else if (skillId - 2646 <= 1 || skillId == 2711)
			{
				goto IL_02ca;
			}
			flag3 = false;
			goto IL_02cf;
		}
		return CS_0024_003C_003E8__locals33.IdGuhRrfVdQ with
		{
			ImplicitPhase = num,
			ImplicitContinuation = true,
			ContinuationPhaseUnknown = false,
			IsImplicitExpiry = false,
			ShowActivePhase = false,
			SuppressContinuationCast = false,
			ContinuationKind = BroadcastContinuationKind.ImplicitSettlement
		};
		IL_02ca:
		flag3 = true;
		goto IL_02cf;
		IL_02cf:
		int num3 = ((!flag3 || value2.cfLutn0xs8u() == 0) ? 1 : 0);
		flag4 = (byte)num3 != 0;
		goto IL_051b;
		IL_051b:
		if (flag4 && enumerable != null && enumerable.Any((GuardState g) => g.SkillId == CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.SkillId && g.ElapsedTurns > 1 && g.LastSettledRound == CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.Round && ImplicitContinuationCatalog.W8JHDIracP0(g)))
		{
			return CS_0024_003C_003E8__locals33.IdGuhRrfVdQ with
			{
				ImplicitPhase = null,
				ContinuationPhaseUnknown = false,
				IsImplicitExpiry = false,
				SuppressContinuationCast = false,
				ContinuationKind = BroadcastContinuationKind.ImplicitSettlement
			};
		}
		return CS_0024_003C_003E8__locals33.IdGuhRrfVdQ with
		{
			ImplicitPhase = value2.cfLutn0xs8u(),
			ImplicitContinuation = value2.FUNutVCsVRU(),
			ContinuationPhaseUnknown = (value2.FUNutVCsVRU() && value2.cfLutn0xs8u() == 0 && CS_0024_003C_003E8__locals33.IdGuhRrfVdQ.SkillId != 3665),
			IsImplicitExpiry = false,
			ShowActivePhase = false,
			SuppressContinuationCast = value2.eF4utWvI7Ac(),
			ContinuationKind = value2.Kind
		};
	}

	public ImplicitContinuationTracker()
	{
		mHoHJ9tR8jk = new Dictionary<(Pet, uint), Cycle>();
		LgCHJkMWuuR = new Dictionary<(Pet, uint), (Pet, uint)>();
		MdqHJpyJloH = new Dictionary<(string, int), int>();
		bfiHJsSnq9V = new Dictionary<(int, Pet, uint), int>();
		YiiHJTYOA00 = new HashSet<(Pet, uint)>();
		sZKHJAmorZs = new Dictionary<(Pet, uint), DueInduction>();
		bMpHJ1J4mtw = new Dictionary<Pet, (uint, int)>();
		IC5HJfykw7y = new Dictionary<(Pet, uint), uint>();
		iEdHJzfaVkf = new Dictionary<Pet, int>();
		p3lHdbEYuQm = new Dictionary<(Pet, uint), ContinuationEffectNotice>();
		gWtHdgXavVQ = new HashSet<(Pet, uint)>();
		T2yHdHMs6bA = new HashSet<(Pet, uint)>();
		zTEHd0lsHK8 = new HashSet<(Pet, uint)>();
		ybfHdEaTBoe = new HashSet<(Pet, uint)>();
		dCIHdKHiPKW = new Dictionary<Pet, SettlementObservationState>();
		LN7HdPpr0Es = new Dictionary<uint, byte>();
		eOeHdGwZ6Dm = new Dictionary<Pet, uint>();
		VcSHd6T568D = new Dictionary<Pet, uint>();
		AdkHdoZIxEX = new Dictionary<Pet, uint>();
		wJBHdM9VhIT = new Dictionary<Pet, SeedDrain>();
		oGCHdS2YWiU = new HashSet<Pet>();
		owTHdxU5GaC = new HashSet<Pet>();
		qndHdcN1gjv = new Dictionary<Pet, AttackResInfo>();
		LegHdrcF4b3 = new HashSet<Pet>();
		NOvHd5X5Ktv = new HashSet<Pet>();
		p9RHdL9dcSk = new HashSet<Pet>();
		gX3Hd8fXr30 = new Dictionary<Pet, uint>();
		CKNHdOh5ukK = new Dictionary<Pet, uint>();
		B55HdDCcydT = new Dictionary<uint, (Pet, uint)>();
		iFpHdJSA6hV = new HashSet<(Pet, uint)>();
		NshHdd71Seo = new HashSet<Pet>();
		uulHdYHZ3Y2 = new Dictionary<(int, Pet, uint), Readout>();
		fKgHd4scq9d = new Dictionary<AttackResInfo, (int, uint)>();
		in4Hded3EHN = new Dictionary<(string, int), Readout>();
		DxmHdiOpVBY = new HashSet<(string, int)>();
		PWfHdFnMV1d = new HashSet<(string, int)>();
		UYyHd7MPdrS = new HashSet<(string, int)>();
		s61HdnFXhll = new Dictionary<Pet, (int, ushort, byte)>();
		Li5HdalU8TS = new Dictionary<Pet, (int, ushort, byte)>();
		lcWHd3NQSMB = new List<ContinuationEffectNotice>();
	}

	static ImplicitContinuationTracker()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
