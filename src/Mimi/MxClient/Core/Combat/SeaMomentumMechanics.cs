using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class SeaMomentumMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint tdvudpPWPAF = P_0;

		[CompilerGenerated]
		private byte sbyuds2w74f = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint t1CudRqDLeq()
		{
			return tdvudpPWPAF;
		}

		[SpecialName]
		[CompilerGenerated]
		public void NGMudQhPtKL(uint P_0)
		{
			tdvudpPWPAF = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte AO5ud2NPFl5()
		{
			return sbyuds2w74f;
		}

		[SpecialName]
		[CompilerGenerated]
		public void gs2ud9GTX9m(byte P_0)
		{
			sbyuds2w74f = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (YCaudhfKr9g(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool YCaudhfKr9g(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(t1CudRqDLeq().ToString());
			P_0.Append(", Index = ");
			P_0.Append(AO5ud2NPFl5().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(tdvudpPWPAF) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(sbyuds2w74f);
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
			if (EqualityComparer<uint>.Default.Equals(tdvudpPWPAF, P_0.tdvudpPWPAF))
			{
				return EqualityComparer<byte>.Default.Equals(sbyuds2w74f, P_0.sbyuds2w74f);
			}
			return false;
		}

		[CompilerGenerated]
		public void GJKudX699eo(out uint P_0, out byte P_1)
		{
			P_0 = t1CudRqDLeq();
			P_1 = AO5ud2NPFl5();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal struct Candidate(ushort P_0, int P_1, int P_2, int P_3, bool P_4, bool P_5, int P_6 = -1, int P_7 = -1, int P_8 = -1) : IEquatable<Candidate>
	{
		[CompilerGenerated]
		private ushort rxSuY4nuN4O = P_0;

		[CompilerGenerated]
		private int vLfuYeCQD9d = P_1;

		[CompilerGenerated]
		private int wGeuYiRa92E = P_2;

		[CompilerGenerated]
		private int GnuuYFEjnF7 = P_3;

		[CompilerGenerated]
		private bool mkCuY7Kwr1S = P_4;

		[CompilerGenerated]
		private bool g8wuYnHcC7x = P_5;

		[CompilerGenerated]
		private int b9AuYa7b9Fy = P_6;

		[CompilerGenerated]
		private int h0muY3Q1ZCI = P_7;

		[CompilerGenerated]
		private int MZWuYVYnRdO = P_8;

		[SpecialName]
		[CompilerGenerated]
		public ushort Msdudf0Bry3()
		{
			return rxSuY4nuN4O;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Bryudz7HL8a(ushort P_0)
		{
			rxSuY4nuN4O = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int utWuYy2N1gC()
		{
			return vLfuYeCQD9d;
		}

		[SpecialName]
		[CompilerGenerated]
		public void csluYgQ4Zs5(int P_0)
		{
			vLfuYeCQD9d = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int n1duY07tHnV()
		{
			return wGeuYiRa92E;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tcBuYEXEnOc(int P_0)
		{
			wGeuYiRa92E = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int dIVuYKGFqmr()
		{
			return GnuuYFEjnF7;
		}

		[SpecialName]
		[CompilerGenerated]
		public void jKbuYP5mhll(int P_0)
		{
			GnuuYFEjnF7 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool yLWuY66nQv6()
		{
			return mkCuY7Kwr1S;
		}

		[SpecialName]
		[CompilerGenerated]
		public void To3uYoQ4l3u(bool P_0)
		{
			mkCuY7Kwr1S = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool CijuYS1USCN()
		{
			return g8wuYnHcC7x;
		}

		[SpecialName]
		[CompilerGenerated]
		public void u92uYxi6qQq(bool P_0)
		{
			g8wuYnHcC7x = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int sswuYrg9ybW()
		{
			return b9AuYa7b9Fy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Fn8uY5wRrqa(int P_0)
		{
			b9AuYa7b9Fy = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int E1EuY8yc3An()
		{
			return h0muY3Q1ZCI;
		}

		[SpecialName]
		[CompilerGenerated]
		public void SThuYO5pJQP(int P_0)
		{
			h0muY3Q1ZCI = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int CjnuYJvr6PQ()
		{
			return MZWuYVYnRdO;
		}

		[SpecialName]
		[CompilerGenerated]
		public void HxuuYdIJkLe(int P_0)
		{
			MZWuYVYnRdO = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Candidate");
			stringBuilder.Append(" { ");
			if (x1CudAqPBSV(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool x1CudAqPBSV(StringBuilder P_0)
		{
			P_0.Append("Talent = ");
			P_0.Append(Msdudf0Bry3().ToString());
			P_0.Append(", RageMin = ");
			P_0.Append(utWuYy2N1gC().ToString());
			P_0.Append(", RageMax = ");
			P_0.Append(n1duY07tHnV().ToString());
			P_0.Append(", Will = ");
			P_0.Append(dIVuYKGFqmr().ToString());
			P_0.Append(", NextImmune = ");
			P_0.Append(yLWuY66nQv6().ToString());
			P_0.Append(", EntryImmune = ");
			P_0.Append(CijuYS1USCN().ToString());
			P_0.Append(", StarGain = ");
			P_0.Append(sswuYrg9ybW().ToString());
			P_0.Append(", InkSpendMin = ");
			P_0.Append(E1EuY8yc3An().ToString());
			P_0.Append(", InkSpendMax = ");
			P_0.Append(CjnuYJvr6PQ().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Candidate P_0, Candidate P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Candidate P_0, Candidate P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((((((EqualityComparer<ushort>.Default.GetHashCode(rxSuY4nuN4O) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vLfuYeCQD9d)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(wGeuYiRa92E)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(GnuuYFEjnF7)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(mkCuY7Kwr1S)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(g8wuYnHcC7x)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(b9AuYa7b9Fy)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(h0muY3Q1ZCI)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(MZWuYVYnRdO);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Candidate)
			{
				return Equals((Candidate)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Candidate P_0)
		{
			if (EqualityComparer<ushort>.Default.Equals(rxSuY4nuN4O, P_0.rxSuY4nuN4O) && EqualityComparer<int>.Default.Equals(vLfuYeCQD9d, P_0.vLfuYeCQD9d) && EqualityComparer<int>.Default.Equals(wGeuYiRa92E, P_0.wGeuYiRa92E) && EqualityComparer<int>.Default.Equals(GnuuYFEjnF7, P_0.GnuuYFEjnF7) && EqualityComparer<bool>.Default.Equals(mkCuY7Kwr1S, P_0.mkCuY7Kwr1S) && EqualityComparer<bool>.Default.Equals(g8wuYnHcC7x, P_0.g8wuYnHcC7x) && EqualityComparer<int>.Default.Equals(b9AuYa7b9Fy, P_0.b9AuYa7b9Fy) && EqualityComparer<int>.Default.Equals(h0muY3Q1ZCI, P_0.h0muY3Q1ZCI))
			{
				return EqualityComparer<int>.Default.Equals(MZWuYVYnRdO, P_0.MZWuYVYnRdO);
			}
			return false;
		}

		[CompilerGenerated]
		public void eUTud1ytHJg(out ushort P_0, out int P_1, out int P_2, out int P_3, out bool P_4, out bool P_5, out int P_6, out int P_7, out int P_8)
		{
			P_0 = Msdudf0Bry3();
			P_1 = utWuYy2N1gC();
			P_2 = n1duY07tHnV();
			P_3 = dIVuYKGFqmr();
			P_4 = yLWuY66nQv6();
			P_5 = CijuYS1USCN();
			P_6 = sswuYrg9ybW();
			P_7 = E1EuY8yc3An();
			P_8 = CjnuYJvr6PQ();
		}

		static Candidate()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct InkHeal(AttackAffect P_0, int P_1, int P_2, int P_3, int P_4) : IEquatable<InkHeal>
	{
		[CompilerGenerated]
		private AttackAffect S99uY2yWNhv = P_0;

		[CompilerGenerated]
		private int i1kuY9TlpfH = P_1;

		[CompilerGenerated]
		private int ggwuYkC0SpN = P_2;

		[CompilerGenerated]
		private int wFIuYprTS80 = P_3;

		[CompilerGenerated]
		private int lWcuYstSIxY = P_4;

		[SpecialName]
		[CompilerGenerated]
		public AttackAffect vJOuYqDpft1()
		{
			return S99uY2yWNhv;
		}

		[SpecialName]
		[CompilerGenerated]
		public void NOduYvbJSSy(AttackAffect P_0)
		{
			S99uY2yWNhv = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int SApuYjCuGE9()
		{
			return i1kuY9TlpfH;
		}

		[SpecialName]
		[CompilerGenerated]
		public void blGuYZCQG8c(int P_0)
		{
			i1kuY9TlpfH = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int qyjuYmsX9yn()
		{
			return ggwuYkC0SpN;
		}

		[SpecialName]
		[CompilerGenerated]
		public void DCTuYtk9N1s(int P_0)
		{
			ggwuYkC0SpN = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int VFTuYCfeA7d()
		{
			return wFIuYprTS80;
		}

		[SpecialName]
		[CompilerGenerated]
		public void uZnuYhAf66J(int P_0)
		{
			wFIuYprTS80 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int ID5uYRv46Wk()
		{
			return lWcuYstSIxY;
		}

		[SpecialName]
		[CompilerGenerated]
		public void gjFuYQdPwj3(int P_0)
		{
			lWcuYstSIxY = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("InkHeal");
			stringBuilder.Append(" { ");
			if (N5SuYIR5HOA(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool N5SuYIR5HOA(StringBuilder P_0)
		{
			P_0.Append("Main = ");
			P_0.Append(vJOuYqDpft1());
			P_0.Append(", Percent = ");
			P_0.Append(SApuYjCuGE9().ToString());
			P_0.Append(", FlatReduction = ");
			P_0.Append(qyjuYmsX9yn().ToString());
			P_0.Append(", SpendMin = ");
			P_0.Append(VFTuYCfeA7d().ToString());
			P_0.Append(", SpendMax = ");
			P_0.Append(ID5uYRv46Wk().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(InkHeal P_0, InkHeal P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(InkHeal P_0, InkHeal P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<AttackAffect>.Default.GetHashCode(S99uY2yWNhv) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(i1kuY9TlpfH)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(ggwuYkC0SpN)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(wFIuYprTS80)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(lWcuYstSIxY);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is InkHeal)
			{
				return Equals((InkHeal)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(InkHeal P_0)
		{
			if (EqualityComparer<AttackAffect>.Default.Equals(S99uY2yWNhv, P_0.S99uY2yWNhv) && EqualityComparer<int>.Default.Equals(i1kuY9TlpfH, P_0.i1kuY9TlpfH) && EqualityComparer<int>.Default.Equals(ggwuYkC0SpN, P_0.ggwuYkC0SpN) && EqualityComparer<int>.Default.Equals(wFIuYprTS80, P_0.wFIuYprTS80))
			{
				return EqualityComparer<int>.Default.Equals(lWcuYstSIxY, P_0.lWcuYstSIxY);
			}
			return false;
		}

		[CompilerGenerated]
		public void cpkuYWuKora(out AttackAffect P_0, out int P_1, out int P_2, out int P_3, out int P_4)
		{
			P_0 = vJOuYqDpft1();
			P_1 = SApuYjCuGE9();
			P_2 = qyjuYmsX9yn();
			P_3 = VFTuYCfeA7d();
			P_4 = ID5uYRv46Wk();
		}

		static InkHeal()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class MomentumCandidateState
	{
		public HashSet<Candidate> zPpuYA2kpUE;

		public uint HdwuY1j2DC7;

		public uint x2RuYfuZk9v;

		public uint uswuYzx2OZ8;

		public int vn2u4bNY2op;

		public int CGru4ydKUgU;

		public int zymu4gbd2lQ;

		public int Vplu4H6n4mb;

		public byte? Vpuu40iGL7S;

		public bool TjKu4EPd7aR;

		public bool vlRu4u4eyPn;

		public bool Aa0u4KdMBaQ;

		public bool r96u4PeV3tv;

		public bool T5iu4GS7ayn;

		public byte vRIu46tgimg;

		public uint KLKu4oU96op;

		public string COeu4M73eaU;

		public string dIau4SfWxgc;

		public string Npju4xy8aAL;

		public string ikJu4cZC2mL;

		public MomentumCandidateState()
		{
			zPpuYA2kpUE = new HashSet<Candidate>();
			COeu4M73eaU = "";
			dIau4SfWxgc = "";
			Npju4xy8aAL = "";
			ikJu4cZC2mL = "";
		}

		static MomentumCandidateState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class MomentumCounterObservation
	{
		public int rm2u45b1eM7;

		public int OiHu4LRgMbk;

		public int wlYu48hlUeD;

		public byte? WNAu4O0qFCT;

		public byte[]? z7fu4DtWPAq;

		static MomentumCounterObservation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Reduction : IEquatable<Reduction>
	{

		[CompilerGenerated]
		private Type vDcu4i3DNMx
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
		private uint Jbgu4jCbIX6;

		[CompilerGenerated]
		private bool nYIu4ZRjtJe;

		public Reduction(Pet P_0, Pet P_1, uint P_2, bool P_3 = false)
		{
			this.Source = P_0;
			this.Target = P_1;
			Jbgu4jCbIX6 = P_2;
			nYIu4ZRjtJe = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint MEuu43CoVGB()
		{
			return Jbgu4jCbIX6;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bpeu4VLR7VT(uint P_0)
		{
			Jbgu4jCbIX6 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool gb0u4IIjba7()
		{
			return nYIu4ZRjtJe;
		}

		[SpecialName]
		[CompilerGenerated]
		public void QcUu4WR2ZIH(bool P_0)
		{
			nYIu4ZRjtJe = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Reduction");
			stringBuilder.Append(" { ");
			if (ItEu4ds3mWM(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool ItEu4ds3mWM(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", End = ");
			P_0.Append(MEuu43CoVGB().ToString());
			P_0.Append(", Uncertain = ");
			P_0.Append(gb0u4IIjba7().ToString());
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
			return (((EqualityComparer<Type>.Default.GetHashCode(vDcu4i3DNMx) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Source)) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Jbgu4jCbIX6)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(nYIu4ZRjtJe);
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
				if ((object)P_0 != null && vDcu4i3DNMx == P_0.vDcu4i3DNMx && EqualityComparer<Pet>.Default.Equals(this.Source, P_0.Source) && EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target) && EqualityComparer<uint>.Default.Equals(Jbgu4jCbIX6, P_0.Jbgu4jCbIX6))
				{
					return EqualityComparer<bool>.Default.Equals(nYIu4ZRjtJe, P_0.nYIu4ZRjtJe);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Reduction TWju4YMN865()
		{
			return new Reduction(this);
		}

		[CompilerGenerated]
		private Reduction(Reduction P_0)
		{
			this.Source = P_0.Source;
			this.Target = P_0.Target;
			Jbgu4jCbIX6 = P_0.Jbgu4jCbIX6;
			nYIu4ZRjtJe = P_0.nYIu4ZRjtJe;
		}

		[CompilerGenerated]
		public void et4u44Wa5Nf(out Pet P_0, out Pet P_1, out uint P_2, out bool P_3)
		{
			P_0 = Source;
			P_1 = Target;
			P_2 = MEuu43CoVGB();
			P_3 = gb0u4IIjba7();
		}

		static Reduction()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope42_0
	{
		public ushort[] RVkuiu3jyyj;

		public MomentumCandidateState jHsuiKrrWA5;

		static CallbackScope42_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope42_1
	{
		public ushort kVOuiGHk8ZM;

		public CallbackScope42_0 Djfui6QdxYb;

		static CallbackScope42_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope47_0
	{
		public Pet HPUuiS4a8pB;

		public SeaMomentumMechanics pRIuixl19pR;

		public uint o5suicu3Bpw;

		static CallbackScope47_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope49_0
	{
		public SeaMomentumMechanics xXCui8xirCb;

		public uint GVwuiORAnX2;

		static CallbackScope49_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope53_0
	{
		public bool? oaVuid2oQc8;

		static CallbackScope53_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_0
	{
		public Candidate wLPui4TBigE;

		static CallbackScope55_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope57_0
	{
		public Pet pDruiF5ilyC;

		public AttackResInfo w2Xui7aqHwb;

		static CallbackScope57_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope57_1
	{
		public Candidate vAQuineYqEB;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope57_2
	{
		public bool OSnuiawoBCG;
	}

	[CompilerGenerated]
	private sealed class CallbackScope58_0
	{
		public Pet yZMuiVGusPN;

		static CallbackScope58_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope60_0
	{
		public InkHeal T8kuiWu192a;

		static CallbackScope60_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope61_0
	{
		public Pet hDxuiU34sDA;

		public MomentumCounterObservation lVeuimWfnU2;

		public Pet tBpuit7NJZl;

		internal bool kuxuiqMGEju(AttackAffect f)
		{
			if (f.Id == hDxuiU34sDA.t1CudRqDLeq() && f.Index == hDxuiU34sDA.AO5ud2NPFl5())
			{
				return f.HpVar.HitTimes > 0;
			}
			return false;
		}

		static CallbackScope61_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope62_0
	{
		public Pet uNuuiCklEuD;

		static CallbackScope62_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope63_0
	{
		public Pet v9suiXcpVcn;

		static CallbackScope63_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope64_0
	{
		public int zfXuiNHh5F9;

		static CallbackScope64_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope67_0
	{
		public uint Byouip9Goyc;

		public SeaMomentumMechanics PtDuisE7xWX;

		public uint YxVuiTZOvAv;

		static CallbackScope67_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel J8cHcKCjbNN;

	public const uint Species = 3092u;

	public const uint Ink = 3045u;

	public const uint Screen = 3016u;

	public const uint River = 3046u;

	public const uint Star = 3047u;

	public const ushort WaterTalent = 46;

	public const ushort SmokeTalent = 48;

	private readonly Dictionary<Pet, MomentumCandidateState> JEQHcPOwOka;

	private readonly Dictionary<Pet, MomentumCounterObservation> yYHHcGO9Gy8;

	private readonly Dictionary<uint, byte> g4BHc6IpPR3;

	private readonly Dictionary<Pet, uint> J0dHcos24JU;

	private readonly Dictionary<uint, AttackResInfo> j7ZHcMlRYtc;

	private readonly HashSet<uint> VGHHcSSfaju;

	private readonly HashSet<(uint, byte, byte, uint)> KkyHcxrfeDk;

	private readonly HashSet<string> r0ZHcc2CXu6;

	private readonly HashSet<string> HEEHcrfB23L;

	private readonly Dictionary<(Pet, Pet), Reduction> x7gHc5xOWUP;

	private readonly Dictionary<Pet, (int?, List<AttackResInfo>)> QfSHcLQrZue;

	private uint xGMHc8mOIwP;

	private uint f5dHcOcyRBu;

	private int o9gHcDG0bMk;

	private CombatCatalog? HlXHcJbujDq;

	private FightResult? dwYHcdqBF0S;

	private bool qE4HcYB1tJL;

	private bool rAtHc4XxxDo;

	private bool OYlHcefvovG;

	public SeaMomentumMechanics(CombatModel model)
	{
		J8cHcKCjbNN = model;
		JEQHcPOwOka = new Dictionary<Pet, MomentumCandidateState>();
		yYHHcGO9Gy8 = new Dictionary<Pet, MomentumCounterObservation>();
		g4BHc6IpPR3 = new Dictionary<uint, byte>();
		J0dHcos24JU = new Dictionary<Pet, uint>();
		j7ZHcMlRYtc = new Dictionary<uint, AttackResInfo>();
		VGHHcSSfaju = new HashSet<uint>();
		KkyHcxrfeDk = new HashSet<(uint, byte, byte, uint)>();
		r0ZHcc2CXu6 = new HashSet<string>(StringComparer.Ordinal);
		HEEHcrfB23L = new HashSet<string>(StringComparer.Ordinal);
		x7gHc5xOWUP = new Dictionary<(Pet, Pet), Reduction>();
		QfSHcLQrZue = new Dictionary<Pet, (int?, List<AttackResInfo>)>();
	}

	private bool mE0HxWCRbcY(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != J8cHcKCjbNN.MyUin)
			{
				return P_0 == J8cHcKCjbNN.RivalUin;
			}
			return true;
		}
		return false;
	}

	private uint qR4HxqBgLWM(uint P_0)
	{
		if (P_0 != J8cHcKCjbNN.MyUin)
		{
			return J8cHcKCjbNN.MyUin;
		}
		return J8cHcKCjbNN.RivalUin;
	}

	private List<SpiritState> sOXHxvKBo6b(uint P_0)
	{
		if (P_0 != J8cHcKCjbNN.MyUin)
		{
			return J8cHcKCjbNN.RivalSpirits;
		}
		return J8cHcKCjbNN.MySpirits;
	}

	private SpiritState? hEtHxBKB89X(Pet P_0)
	{
		if (!mE0HxWCRbcY(P_0.t1CudRqDLeq()))
		{
			return null;
		}
		return BattleState.Find(sOXHxvKBo6b(P_0.t1CudRqDLeq()), P_0.AO5ud2NPFl5());
	}

	private static bool S14HxjnNHYE(SpiritState? P_0)
	{
		bool flag = P_0 != null && P_0.Id == 3092;
		if (flag)
		{
			goto IL_008a;
		}
		ushort? num = P_0?.TalentId;
		ushort? num2 = num;
		bool flag2;
		if (num2.HasValue)
		{
			ushort valueOrDefault = num2.GetValueOrDefault();
			if (valueOrDefault == 46 || valueOrDefault == 48)
			{
				flag2 = true;
				goto IL_0090;
			}
		}
		flag2 = false;
		goto IL_0090;
		IL_008a:
		return flag;
		IL_0090:
		flag = flag2;
		goto IL_008a;
	}

	private static int P3iHxZ5YG8Y(ushort P_0)
	{
		if (P_0 != 48)
		{
			return 200;
		}
		return 300;
	}

	private ushort[] A71HxUqvIbl(SpiritState P_0, uint P_1)
	{
		ushort talentId = P_0.TalentId;
		bool flag = ((talentId == 46 || talentId == 48) ? true : false);
		if (flag && P_0.TalentLevel > 0)
		{
			return new ushort[1] { P_0.TalentId };
		}
		if (P_0.TalentId == 0 && P_1 != J8cHcKCjbNN.MyUin)
		{
			return new ushort[3] { 0, 46, 48 };
		}
		return new ushort[1];
	}

	private MomentumCandidateState? CqaHxmeRKEO(Pet P_0, bool P_1 = false)
	{
		CallbackScope42_0 CS_0024_003C_003E8__locals18 = new CallbackScope42_0();
		SpiritState p_ = hEtHxBKB89X(P_0);
		if (!S14HxjnNHYE(p_))
		{
			return null;
		}
		CS_0024_003C_003E8__locals18.RVkuiu3jyyj = A71HxUqvIbl(p_, P_0.t1CudRqDLeq());
		if (!JEQHcPOwOka.TryGetValue(P_0, out CS_0024_003C_003E8__locals18.jHsuiKrrWA5))
		{
			CS_0024_003C_003E8__locals18.jHsuiKrrWA5 = new MomentumCandidateState
			{
				r96u4PeV3tv = P_1,
				T5iu4GS7ayn = P_1
			};
			ushort[] array = CS_0024_003C_003E8__locals18.RVkuiu3jyyj;
			foreach (ushort num in array)
			{
				IEnumerable<int> enumerable;
				if (!P_1 && num != 0)
				{
					enumerable = Enumerable.Range(0, 6);
				}
				else
				{
					IEnumerable<int> enumerable2 = new int[1];
					enumerable = enumerable2;
				}
				foreach (int item in enumerable)
				{
					CS_0024_003C_003E8__locals18.jHsuiKrrWA5.zPpuYA2kpUE.Add(new Candidate(num, 0, (!P_1 && num != 0) ? P3iHxZ5YG8Y(num) : 0, item, P_4: false, P_5: false));
				}
			}
			JEQHcPOwOka.Add(P_0, CS_0024_003C_003E8__locals18.jHsuiKrrWA5);
		}
		else
		{
			HashSet<Candidate> hashSet = CS_0024_003C_003E8__locals18.jHsuiKrrWA5.zPpuYA2kpUE.Where((Candidate v) => CS_0024_003C_003E8__locals18.RVkuiu3jyyj.Contains(v.Msdudf0Bry3())).ToHashSet();
			if (hashSet.Count > 0)
			{
				CS_0024_003C_003E8__locals18.jHsuiKrrWA5.zPpuYA2kpUE = hashSet;
			}
			else
			{
				CS_0024_003C_003E8__locals18.jHsuiKrrWA5.zPpuYA2kpUE = CS_0024_003C_003E8__locals18.RVkuiu3jyyj.SelectMany(delegate(ushort t)
				{
					CallbackScope42_1 CS_0024_003C_003E8__locals22 = new CallbackScope42_1();
					CS_0024_003C_003E8__locals22.Djfui6QdxYb = CS_0024_003C_003E8__locals18;
					CS_0024_003C_003E8__locals22.kVOuiGHk8ZM = t;
					return from w in Enumerable.Range(0, (CS_0024_003C_003E8__locals22.kVOuiGHk8ZM == 0 || CS_0024_003C_003E8__locals18.jHsuiKrrWA5.T5iu4GS7ayn) ? 1 : 6)
						select new Candidate(CS_0024_003C_003E8__locals22.kVOuiGHk8ZM, 0, (CS_0024_003C_003E8__locals22.kVOuiGHk8ZM != 0 && !CS_0024_003C_003E8__locals22.Djfui6QdxYb.jHsuiKrrWA5.r96u4PeV3tv) ? P3iHxZ5YG8Y(CS_0024_003C_003E8__locals22.kVOuiGHk8ZM) : 0, w, P_4: false, P_5: false);
				}).ToHashSet();
			}
		}
		return CS_0024_003C_003E8__locals18.jHsuiKrrWA5;
	}

	public void Reset()
	{
		JEQHcPOwOka.Clear();
		yYHHcGO9Gy8.Clear();
		g4BHc6IpPR3.Clear();
		J0dHcos24JU.Clear();
		j7ZHcMlRYtc.Clear();
		VGHHcSSfaju.Clear();
		KkyHcxrfeDk.Clear();
		r0ZHcc2CXu6.Clear();
		HEEHcrfB23L.Clear();
		x7gHc5xOWUP.Clear();
		QfSHcLQrZue.Clear();
		OYlHcefvovG = false;
		xGMHc8mOIwP = (f5dHcOcyRBu = 0u);
		o9gHcDG0bMk = 0;
		qE4HcYB1tJL = (rAtHc4XxxDo = false);
		FjKHcHKGD39();
	}

	public void Begin()
	{
		qE4HcYB1tJL = true;
		rAtHc4XxxDo = J8cHcKCjbNN.Round == 0;
		g4BHc6IpPR3[J8cHcKCjbNN.MyUin] = (byte)J8cHcKCjbNN.MyActiveIndex;
		g4BHc6IpPR3[J8cHcKCjbNN.RivalUin] = (byte)J8cHcKCjbNN.RivalActiveIndex;
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(J8cHcKCjbNN.MyUin, J8cHcKCjbNN.MySpirits),
			(J8cHcKCjbNN.RivalUin, J8cHcKCjbNN.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				CqaHxmeRKEO(new Pet(p_, (byte)item.Index), rAtHc4XxxDo);
			}
		}
		xtoHc0mZ8Rw();
	}

	public void OnReplace(ReplaceSpirit cs)
	{
		if (!qE4HcYB1tJL)
		{
			Begin();
		}
		if (!g4BHc6IpPR3.ContainsKey(cs.Id))
		{
			g4BHc6IpPR3[cs.Id] = cs.OldIndex;
		}
		OPoHxw1MXUm(cs.Id, cs.NewIndex, P_2: true);
		xtoHc0mZ8Rw();
	}

	private bool bc7HxtRwqvh(uint P_0, byte P_1)
	{
		if (J0dHcos24JU.TryGetValue(new Pet(P_0, P_1), out var value))
		{
			return xGMHc8mOIwP <= value;
		}
		return false;
	}

	private void OPoHxw1MXUm(uint P_0, byte P_1, bool P_2 = false)
	{
		CallbackScope47_0 CS_0024_003C_003E8__locals16 = new CallbackScope47_0();
		CS_0024_003C_003E8__locals16.pRIuixl19pR = this;
		CS_0024_003C_003E8__locals16.o5suicu3Bpw = P_0;
		bool flag = !mE0HxWCRbcY(CS_0024_003C_003E8__locals16.o5suicu3Bpw);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = hEtHxBKB89X(new Pet(CS_0024_003C_003E8__locals16.o5suicu3Bpw, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = g4BHc6IpPR3.GetValueOrDefault(CS_0024_003C_003E8__locals16.o5suicu3Bpw);
		if (valueOrDefault == P_1)
		{
			return;
		}
		if (P_2)
		{
			J0dHcos24JU.Remove(new Pet(CS_0024_003C_003E8__locals16.o5suicu3Bpw, P_1));
			if (valueOrDefault > 0)
			{
				J0dHcos24JU[new Pet(CS_0024_003C_003E8__locals16.o5suicu3Bpw, valueOrDefault)] = Math.Max(xGMHc8mOIwP, J8cHcKCjbNN.Round) + 1;
			}
		}
		CS_0024_003C_003E8__locals16.HPUuiS4a8pB = new Pet(CS_0024_003C_003E8__locals16.o5suicu3Bpw, valueOrDefault);
		if (yYHHcGO9Gy8.TryGetValue(CS_0024_003C_003E8__locals16.HPUuiS4a8pB, out var value))
		{
			value.wlYu48hlUeD = 0;
		}
		if (JEQHcPOwOka.TryGetValue(CS_0024_003C_003E8__locals16.HPUuiS4a8pB, out var value2))
		{
			value2.zPpuYA2kpUE = j2EHxCM5V1x(value2.zPpuYA2kpUE.Select(delegate(Candidate v)
			{
				Candidate result = v;
				result.jKbuYP5mhll(Math.Max(0, v.dIVuYKGFqmr() - 2));
				result.To3uYoQ4l3u(v.yLWuY66nQv6() || v.dIVuYKGFqmr() > 0);
				result.u92uYxi6qQq(P_0: false);
				return result;
			}));
			value2.x2RuYfuZk9v = 0u;
			value2.TjKu4EPd7aR = false;
		}
		(Pet, Pet)[] array = x7gHc5xOWUP.Keys.Where<(Pet, Pet)>(((Pet Source, Pet Target) k) => k.Target == CS_0024_003C_003E8__locals16.HPUuiS4a8pB).ToArray();
		foreach ((Pet, Pet) tuple in array)
		{
			Dictionary<(Pet, Pet), Reduction> dictionary = x7gHc5xOWUP;
			(Pet, Pet) key = tuple;
			Reduction reduction = x7gHc5xOWUP[tuple].TWju4YMN865();
			reduction.QcUu4WR2ZIH(P_0: true);
			dictionary[key] = reduction;
		}
		foreach (KeyValuePair<Pet, MomentumCandidateState> item in JEQHcPOwOka.Where((KeyValuePair<Pet, MomentumCandidateState> p) => CS_0024_003C_003E8__locals16.pRIuixl19pR.qR4HxqBgLWM(p.Key.t1CudRqDLeq()) == CS_0024_003C_003E8__locals16.o5suicu3Bpw))
		{
			item.Deconstruct(out var _, out var value3);
			MomentumCandidateState momentumCandidateState = value3;
			momentumCandidateState.x2RuYfuZk9v = 0u;
			if (momentumCandidateState.vRIu46tgimg != 0)
			{
				momentumCandidateState.COeu4M73eaU = "已等到对方下一宠，叠嶂此前记录了" + BuffNames.Status(momentumCandidateState.vRIu46tgimg) + "；实际异常以服务端状态为准。";
				momentumCandidateState.vRIu46tgimg = 0;
			}
		}
		g4BHc6IpPR3[CS_0024_003C_003E8__locals16.o5suicu3Bpw] = P_1;
		MomentumCandidateState momentumCandidateState2 = CqaHxmeRKEO(new Pet(CS_0024_003C_003E8__locals16.o5suicu3Bpw, P_1));
		if (momentumCandidateState2 != null)
		{
			momentumCandidateState2.zPpuYA2kpUE = j2EHxCM5V1x(momentumCandidateState2.zPpuYA2kpUE.Select(delegate(Candidate v)
			{
				Candidate result = v;
				result.u92uYxi6qQq(v.yLWuY66nQv6());
				result.To3uYoQ4l3u(P_0: false);
				return result;
			}));
		}
	}

	private static HashSet<Candidate> j2EHxCM5V1x(IEnumerable<Candidate> P_0)
	{
		return (from g in P_0.GroupBy(delegate(Candidate v)
			{
				Candidate candidate = v;
				ushort item = candidate.Msdudf0Bry3();
				candidate = v;
				int item2 = candidate.dIVuYKGFqmr();
				candidate = v;
				bool item3 = candidate.yLWuY66nQv6();
				candidate = v;
				bool item4 = candidate.CijuYS1USCN();
				candidate = v;
				int item5 = candidate.sswuYrg9ybW();
				candidate = v;
				int item6 = candidate.E1EuY8yc3An();
				candidate = v;
				return (item, item2, item3, item4, item5, item6, candidate.CjnuYJvr6PQ());
			})
			select new Candidate(g.Key.Item1, g.Min((Candidate v) => v.utWuYy2N1gC()), g.Max((Candidate v) => v.n1duY07tHnV()), g.Key.Item2, g.Key.Item3, g.Key.Item4, g.Key.Item5, g.Key.Item6, g.Key.Item7)).ToHashSet();
	}

	private void IjcHxhRO87q(uint P_0)
	{
		CallbackScope49_0 CS_0024_003C_003E8__locals7 = new CallbackScope49_0();
		CS_0024_003C_003E8__locals7.xXCui8xirCb = this;
		CS_0024_003C_003E8__locals7.GVwuiORAnX2 = P_0;
		foreach (KeyValuePair<Pet, MomentumCandidateState> item in JEQHcPOwOka)
		{
			item.Deconstruct(out var key, out var value);
			Pet p_ = key;
			MomentumCandidateState momentumCandidateState = value;
			momentumCandidateState.dIau4SfWxgc = f4tHxQyNgn0(p_, momentumCandidateState);
			momentumCandidateState.zPpuYA2kpUE = j2EHxCM5V1x(PbuHxNPiZLg(p_, momentumCandidateState).Select(delegate(Candidate v)
			{
				Candidate result = v;
				result.Fn8uY5wRrqa(-1);
				result.SThuYO5pJQP(-1);
				result.HxuuYdIJkLe(-1);
				return result;
			}));
		}
		QfSHcLQrZue.Clear();
		OYlHcefvovG = false;
		xGMHc8mOIwP = CS_0024_003C_003E8__locals7.GVwuiORAnX2;
		f5dHcOcyRBu = Math.Max(f5dHcOcyRBu, CS_0024_003C_003E8__locals7.GVwuiORAnX2);
		j7ZHcMlRYtc.Clear();
		VGHHcSSfaju.Clear();
		KkyHcxrfeDk.Clear();
		r0ZHcc2CXu6.Clear();
		HEEHcrfB23L.Clear();
		yYHHcGO9Gy8.Clear();
		Pet[] array = J0dHcos24JU.Keys.Where((Pet p) => CS_0024_003C_003E8__locals7.xXCui8xirCb.J0dHcos24JU[p] < CS_0024_003C_003E8__locals7.GVwuiORAnX2).ToArray();
		foreach (Pet key2 in array)
		{
			J0dHcos24JU.Remove(key2);
		}
		o9gHcDG0bMk = ((J8cHcKCjbNN.State.WeatherEndRound > CS_0024_003C_003E8__locals7.GVwuiORAnX2) ? J8cHcKCjbNN.State.WeatherId : 0);
		(uint, List<SpiritState>)[] array2 = new(uint, List<SpiritState>)[2]
		{
			(J8cHcKCjbNN.MyUin, J8cHcKCjbNN.MySpirits),
			(J8cHcKCjbNN.RivalUin, J8cHcKCjbNN.RivalSpirits)
		};
		for (int num2 = 0; num2 < array2.Length; num2++)
		{
			(uint, List<SpiritState>) tuple = array2[num2];
			var (p_2, _) = tuple;
			foreach (SpiritState item2 in tuple.Item2)
			{
				yYHHcGO9Gy8[new Pet(p_2, (byte)item2.Index)] = new MomentumCounterObservation
				{
					rm2u45b1eM7 = item2.Hp,
					OiHu4LRgMbk = item2.MaxHp,
					wlYu48hlUeD = item2.Shield,
					WNAu4O0qFCT = item2.HealingRate,
					z7fu4DtWPAq = (item2.PpKnown ? ((byte[])item2.Pps.Clone()) : null)
				};
			}
		}
	}

	private static bool LtgHxXWAmql(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			if (P_0.AttackAffects.Count > 0)
			{
				if (P_0.SkillId == 3047)
				{
					return !CombatModel.t4ggvr3bS3v(P_0);
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private bool? gtRHxRUXG00(Pet P_0)
	{
		if (QfSHcLQrZue.TryGetValue(P_0, out var value))
		{
			SpiritState spiritState = hEtHxBKB89X(P_0);
			if (spiritState != null)
			{
				bool flag = ((IEnumerable<ushort>)spiritState.SkillIds).Contains((ushort)3045);
				bool flag2 = ((IEnumerable<ushort>)spiritState.SkillIds).Contains((ushort)3016);
				if (flag && flag2)
				{
					return true;
				}
				bool flag3 = spiritState.SkillIds.All((ushort id) => id != 0);
				if (!(!flag && !flag2 && flag3))
				{
					if (value.Item2.Any((AttackResInfo a) => a.Weather == 19))
					{
						if (!flag3)
						{
							return null;
						}
						return false;
					}
					int num = 0;
					int num3;
					if (OYlHcefvovG)
					{
						var (num2, _) = value;
						if (!num2.HasValue)
						{
							num3 = 0;
						}
						else
						{
							num = num2.GetValueOrDefault();
							num3 = 1;
						}
					}
					else
					{
						num3 = 0;
					}
					bool flag4 = (byte)num3 != 0;
					if (flag4)
					{
						bool flag5 = ((num == 0 || num == 19 || num == 100) ? true : false);
						flag4 = !flag5;
					}
					if (!flag4 || HlXHcJbujDq?.Weather(num) == null || !value.Item2.All((AttackResInfo a) => a.Weather == 0) || !value.Item2.Any((AttackResInfo a) => LtgHxXWAmql(a) && !a.IsMiss) || !(flag || flag2))
					{
						return null;
					}
					return true;
				}
				return false;
			}
		}
		return null;
	}

	private string f4tHxQyNgn0(Pet P_0, MomentumCandidateState P_1)
	{
		if (QfSHcLQrZue.ContainsKey(P_0) && !P_1.dIau4SfWxgc.Contains("未命中") && P_1.dIau4SfWxgc.Length != 0)
		{
			bool? flag = gtRHxRUXG00(P_0);
			return (!flag.HasValue) ? "上次飞星的配招或天气证据不完整：怒气+0/+50均保留。" : ((flag != true) ? "上次飞星未满足追加怒气条件。" : "上次飞星满足目标技能回复条件，追加50点怒气（满PP仍成立）。");
		}
		return P_1.dIau4SfWxgc;
	}

	private IEnumerable<Candidate> PbuHxNPiZLg(Pet P_0, MomentumCandidateState P_1)
	{
		CallbackScope53_0 CS_0024_003C_003E8__locals3 = new CallbackScope53_0();
		CS_0024_003C_003E8__locals3.oaVuid2oQc8 = gtRHxRUXG00(P_0);
		if (CS_0024_003C_003E8__locals3.oaVuid2oQc8.HasValue)
		{
			return P_1.zPpuYA2kpUE.Where((Candidate v) => v.sswuYrg9ybW() < 0 || v.sswuYrg9ybW() == (CS_0024_003C_003E8__locals3.oaVuid2oQc8.Value ? 1 : 0));
		}
		return P_1.zPpuYA2kpUE;
	}

	private static bool j6pHx2rFUAN(AttackResInfo P_0, AttackResInfo P_1)
	{
		if (P_0.OffenseId == P_1.OffenseId && P_0.OffenseIndex == P_1.OffenseIndex && P_0.SkillType == P_1.SkillType)
		{
			return P_0.SkillId == P_1.SkillId;
		}
		return false;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		dwYHcdqBF0S = result;
		if (JEQHcPOwOka.Count == 0 && !J8cHcKCjbNN.MySpirits.Any(S14HxjnNHYE) && !J8cHcKCjbNN.RivalSpirits.Any(S14HxjnNHYE) && !result.Blocks.Any((FightBlock b) => (b.Value is AttackResInfo { SkillId: var skillId3 } && true && (skillId3 == 3016 || skillId3 - 3045 <= 2)) ? true : false))
		{
			return;
		}
		if (!qE4HcYB1tJL)
		{
			Begin();
		}
		HlXHcJbujDq = cat ?? HlXHcJbujDq;
		if (result.Round < xGMHc8mOIwP || result.Round < J8cHcKCjbNN.Round)
		{
			return;
		}
		if (result.Round > xGMHc8mOIwP + 1)
		{
			foreach (MomentumCandidateState value4 in JEQHcPOwOka.Values)
			{
				value4.r96u4PeV3tv = (value4.T5iu4GS7ayn = false);
				value4.zPpuYA2kpUE = j2EHxCM5V1x(value4.zPpuYA2kpUE.SelectMany(delegate(Candidate v)
				{
					CallbackScope55_0 CS_0024_003C_003E8__locals5 = new CallbackScope55_0();
					CS_0024_003C_003E8__locals5.wLPui4TBigE = v;
					return Enumerable.Range(0, (CS_0024_003C_003E8__locals5.wLPui4TBigE.Msdudf0Bry3() == 0) ? 1 : 6).Select(delegate(int w)
					{
						Candidate result2 = CS_0024_003C_003E8__locals5.wLPui4TBigE;
						result2.csluYgQ4Zs5(0);
						result2.tcBuYEXEnOc((CS_0024_003C_003E8__locals5.wLPui4TBigE.Msdudf0Bry3() != 0) ? P3iHxZ5YG8Y(CS_0024_003C_003E8__locals5.wLPui4TBigE.Msdudf0Bry3()) : 0);
						result2.jKbuYP5mhll(w);
						return result2;
					});
				}));
			}
		}
		if (result.Round != xGMHc8mOIwP || yYHHcGO9Gy8.Count == 0)
		{
			IjcHxhRO87q(result.Round);
		}
		OYlHcefvovG |= result.CombatResInfo != null;
		foreach (AttackResInfo item2 in result.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
		{
			if (mE0HxWCRbcY(item2.OffenseId))
			{
				byte skillType = item2.SkillType;
				if (skillType >= 1 && skillType <= 4 && (item2.SkillType == 2 || !bc7HxtRwqvh(item2.OffenseId, item2.OffenseIndex)) && !j7ZHcMlRYtc.TryAdd(item2.OffenseId, item2) && j6pHx2rFUAN(j7ZHcMlRYtc[item2.OffenseId], item2) && !LtgHxXWAmql(j7ZHcMlRYtc[item2.OffenseId]) && LtgHxXWAmql(item2))
				{
					j7ZHcMlRYtc[item2.OffenseId] = item2;
				}
			}
		}
		foreach (FightBlock block in result.Blocks)
		{
			AttackResInfo? attackResInfo;
			if (!(block.Value is BuffAffect buffAffect))
			{
				if ((attackResInfo = block.Value as AttackResInfo) is null || !mE0HxWCRbcY(attackResInfo.OffenseId) || !r0ZHcc2CXu6.Add(JsonSerializer.Serialize(attackResInfo)))
				{
					continue;
				}
				AttackResInfo value;
				bool flag = j7ZHcMlRYtc.TryGetValue(attackResInfo.OffenseId, out value) && j6pHx2rFUAN(value, attackResInfo);
				bool flag2 = attackResInfo.SkillType != 2 && bc7HxtRwqvh(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				if ((flag || attackResInfo.SkillType == 2) && !flag2 && KkyHcxrfeDk.Add((attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.SkillType, attackResInfo.SkillId)))
				{
					if (mE0HxWCRbcY(attackResInfo.DefenseId) && !bc7HxtRwqvh(attackResInfo.DefenseId, attackResInfo.DefenseIndex))
					{
						OPoHxw1MXUm(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
					}
					if (attackResInfo.SkillType == 2)
					{
						uint skillId = attackResInfo.SkillId;
						if (skillId >= 1 && skillId <= 6)
						{
							OPoHxw1MXUm(attackResInfo.OffenseId, (byte)attackResInfo.SkillId, P_2: true);
						}
					}
					else
					{
						byte skillType2 = attackResInfo.SkillType;
						if (skillType2 >= 1 && skillType2 <= 4)
						{
							OPoHxw1MXUm(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
						}
					}
				}
				if (flag2)
				{
					continue;
				}
				Pet pet = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				bool flag3 = attackResInfo.SkillId == 3047;
				if (flag3)
				{
					byte skillType3 = attackResInfo.SkillType;
					bool flag4 = ((skillType3 == 1 || skillType3 == 5) ? true : false);
					flag3 = flag4;
				}
				if (flag3)
				{
					if (!QfSHcLQrZue.ContainsKey(pet))
					{
						QfSHcLQrZue[pet] = (null, new List<AttackResInfo>());
					}
					QfSHcLQrZue[pet].Item2.Add(attackResInfo);
				}
				int num;
				if (flag && !flag2 && attackResInfo.SkillType == 1 && attackResInfo.SkillId != 0 && LtgHxXWAmql(attackResInfo))
				{
					num = (VGHHcSSfaju.Add(attackResInfo.OffenseId) ? 1 : 0);
					if (num != 0)
					{
						MomentumCandidateState momentumCandidateState = CqaHxmeRKEO(pet);
						if (momentumCandidateState != null)
						{
							if (attackResInfo.SkillId == 3047)
							{
								QfSHcLQrZue[pet] = (o9gHcDG0bMk, QfSHcLQrZue[pet].Item2);
							}
							Use(pet, momentumCandidateState, attackResInfo, cat);
							trace?.Invoke($"sea round={result.Round} index={pet.AO5ud2NPFl5()} skill={attackResInfo.SkillId} states={momentumCandidateState.zPpuYA2kpUE.Count}");
						}
					}
				}
				else
				{
					num = 0;
				}
				if (num == 0 && flag && attackResInfo.SkillType == 1 && attackResInfo.SkillId == 3045)
				{
					MomentumCandidateState momentumCandidateState2 = CqaHxmeRKEO(pet);
					if (momentumCandidateState2 != null && momentumCandidateState2.uswuYzx2OZ8 == xGMHc8mOIwP)
					{
						InkHeal? inkHeal = qw7HxkwMpIN(pet, momentumCandidateState2, attackResInfo);
						if (inkHeal.HasValue)
						{
							InkHeal valueOrDefault = inkHeal.GetValueOrDefault();
							kSrHxsChZ7R(momentumCandidateState2, valueOrDefault);
						}
					}
				}
				foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
				{
					string item = JsonSerializer.Serialize(new
					{
						attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.SkillType, attackResInfo.SkillId, attackAffect.Id, attackAffect.IsPp, attackAffect.Index, attackAffect.HpVar, attackAffect.ProVars, attackAffect.BuffVars,
						attackAffect.HasAllHp, attackAffect.AllSpiritsHp
					});
					if (!HEEHcrfB23L.Add(item))
					{
						continue;
					}
					Pet p_ = new Pet(attackAffect.Id, attackAffect.Index);
					if (p_.t1CudRqDLeq() != attackResInfo.OffenseId)
					{
						MomentumCandidateState momentumCandidateState3 = CqaHxmeRKEO(p_);
						if (momentumCandidateState3 != null)
						{
							UjGHx9DnX1A(momentumCandidateState3, attackResInfo, attackAffect, cat);
							flag3 = momentumCandidateState3.x2RuYfuZk9v != 0 && momentumCandidateState3.x2RuYfuZk9v == xGMHc8mOIwP && VGHHcSSfaju.Contains(pet.t1CudRqDLeq());
							if (flag3)
							{
								byte skillType4 = attackResInfo.SkillType;
								bool flag5 = ((skillType4 == 1 || skillType4 == 5) ? true : false);
								flag3 = flag5;
							}
							if (flag3 && g4BHc6IpPR3.GetValueOrDefault(p_.t1CudRqDLeq()) == p_.AO5ud2NPFl5() && g4BHc6IpPR3.GetValueOrDefault(pet.t1CudRqDLeq()) == pet.AO5ud2NPFl5())
							{
								BuffInfo buffInfo = attackAffect.BuffVars.FirstOrDefault(delegate(BuffInfo b)
								{
									if (b.BuffType == 1)
									{
										byte id = b.Id;
										if (id >= 1)
										{
											return id <= 13;
										}
										return false;
									}
									return false;
								});
								if ((object)buffInfo != null)
								{
									momentumCandidateState3.vRIu46tgimg = buffInfo.Id;
									momentumCandidateState3.TjKu4EPd7aR = true;
									momentumCandidateState3.x2RuYfuZk9v = 0u;
									momentumCandidateState3.COeu4M73eaU = "";
								}
							}
						}
					}
					Et2HcbghZtS(attackAffect);
				}
				if (attackResInfo.Weather != 0)
				{
					o9gHcDG0bMk = ((attackResInfo.SkillBgFlag > 0) ? attackResInfo.Weather : 0);
				}
				if (attackResInfo.SkillType == 2)
				{
					uint skillId2 = attackResInfo.SkillId;
					if (skillId2 >= 1 && skillId2 <= 6)
					{
						goto IL_047e;
					}
				}
				if (yYHHcGO9Gy8.TryGetValue(pet, out var value2))
				{
					value2.wlYu48hlUeD = attackResInfo.MyProxy;
					value2.WNAu4O0qFCT = attackResInfo.MyDetreat;
				}
				goto IL_047e;
			}
			ofmHxzDSica(buffAffect);
			BuffAffect other = buffAffect.Other;
			if (other != null)
			{
				ofmHxzDSica(other);
			}
			continue;
			IL_047e:
			if (yYHHcGO9Gy8.TryGetValue(new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex), out var value3))
			{
				value3.wlYu48hlUeD = attackResInfo.OtherProxy;
				value3.WNAu4O0qFCT = attackResInfo.OtherDetreat;
			}
		}
		xtoHc0mZ8Rw();
	}

	private void UjGHx9DnX1A(MomentumCandidateState P_0, AttackResInfo P_1, AttackAffect P_2, CombatCatalog? cat)
	{
		if (P_0.vlRu4u4eyPn && !P_1.IsMiss && P_2.HpVar.HitTimes > 0)
		{
			CombatSkill combatSkill = cat?.Skill(P_1.SkillId);
			if (combatSkill != null && combatSkill.PowerValue > 0)
			{
				P_0.Aa0u4KdMBaQ = true;
			}
		}
		int num = -P_2.HpVar.HpV;
		if (P_2.HpVar.HitTimes == 0 || num < 200 || P_1.IsMiss)
		{
			return;
		}
		if (cat != null)
		{
			CombatSkill? combatSkill2 = cat.Skill(P_1.SkillId);
			if (combatSkill2 != null && combatSkill2.Property == 21)
			{
				return;
			}
		}
		P_0.r96u4PeV3tv = (P_0.T5iu4GS7ayn = false);
		List<Candidate> list = new List<Candidate>();
		foreach (Candidate item2 in P_0.zPpuYA2kpUE)
		{
			list.Add(item2);
			if (item2.Msdudf0Bry3() != 0)
			{
				for (int i = 0; i <= ((item2.Msdudf0Bry3() == 48) ? Math.Min(5, (int)P_2.HpVar.HitTimes) : 0); i++)
				{
					Candidate item = item2;
					item.tcBuYEXEnOc(P3iHxZ5YG8Y(item2.Msdudf0Bry3()));
					item.jKbuYP5mhll(Math.Min(5, item2.dIVuYKGFqmr() + i));
					list.Add(item);
				}
			}
		}
		P_0.zPpuYA2kpUE = j2EHxCM5V1x(list);
	}

	private void Use(Pet pet, MomentumCandidateState state, AttackResInfo a, CombatCatalog? cat)
	{
		CallbackScope57_0 CS_0024_003C_003E8__locals49 = new CallbackScope57_0();
		CS_0024_003C_003E8__locals49.w2Xui7aqHwb = a;
		CS_0024_003C_003E8__locals49.pDruiF5ilyC = new Pet(qR4HxqBgLWM(pet.t1CudRqDLeq()), g4BHc6IpPR3.GetValueOrDefault(qR4HxqBgLWM(pet.t1CudRqDLeq())));
		MomentumCounterObservation valueOrDefault = yYHHcGO9Gy8.GetValueOrDefault(CS_0024_003C_003E8__locals49.pDruiF5ilyC);
		InkHeal? inkHeal = null;
		if (CS_0024_003C_003E8__locals49.w2Xui7aqHwb.SkillId == 3045)
		{
			MomentumCounterObservation valueOrDefault2 = yYHHcGO9Gy8.GetValueOrDefault(pet);
			state.uswuYzx2OZ8 = xGMHc8mOIwP;
			state.zymu4gbd2lQ = valueOrDefault2?.rm2u45b1eM7 ?? 0;
			state.Vplu4H6n4mb = valueOrDefault2?.OiHu4LRgMbk ?? 0;
			state.Vpuu40iGL7S = valueOrDefault2?.WNAu4O0qFCT;
			inkHeal = qw7HxkwMpIN(pet, state, CS_0024_003C_003E8__locals49.w2Xui7aqHwb);
			if (inkHeal.HasValue)
			{
				InkHeal valueOrDefault3 = inkHeal.GetValueOrDefault();
				G13Hxpohb6m(state, valueOrDefault3);
			}
		}
		int? num;
		switch (CS_0024_003C_003E8__locals49.w2Xui7aqHwb.SkillId)
		{
		default:
			num = null;
			break;
		case 3016u:
		case 3047u:
			num = gqjHxAiQu2l(pet, CS_0024_003C_003E8__locals49.pDruiF5ilyC, CS_0024_003C_003E8__locals49.w2Xui7aqHwb);
			break;
		case 3046u:
			num = cIAHxT1Tm1j(pet, CS_0024_003C_003E8__locals49.pDruiF5ilyC, state, CS_0024_003C_003E8__locals49.w2Xui7aqHwb);
			break;
		}
		int? num2 = num;
		int? num3 = valueOrDefault?.rm2u45b1eM7;
		foreach (AttackAffect attackAffect in CS_0024_003C_003E8__locals49.w2Xui7aqHwb.AttackAffects)
		{
			if (attackAffect.Id == CS_0024_003C_003E8__locals49.pDruiF5ilyC.t1CudRqDLeq() && attackAffect.Index == CS_0024_003C_003E8__locals49.pDruiF5ilyC.AO5ud2NPFl5() && (attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0)))
			{
				num3 = attackAffect.HpVar.HpLeft;
			}
			if (attackAffect.Id == CS_0024_003C_003E8__locals49.pDruiF5ilyC.t1CudRqDLeq() && attackAffect.HasAllHp && attackAffect.AllSpiritsHp.Count >= CS_0024_003C_003E8__locals49.pDruiF5ilyC.AO5ud2NPFl5() && CS_0024_003C_003E8__locals49.pDruiF5ilyC.AO5ud2NPFl5() > 0)
			{
				num3 = attackAffect.AllSpiritsHp[CS_0024_003C_003E8__locals49.pDruiF5ilyC.AO5ud2NPFl5() - 1];
			}
		}
		bool? flag;
		if (valueOrDefault == null || valueOrDefault.OiHu4LRgMbk <= 0 || !num3.HasValue)
		{
			flag = null;
		}
		else
		{
			int valueOrDefault4 = num3.GetValueOrDefault();
			flag = valueOrDefault4 * 2 <= valueOrDefault.OiHu4LRgMbk;
		}
		bool? flag2 = flag;
		bool flag3 = !CS_0024_003C_003E8__locals49.w2Xui7aqHwb.IsMiss && valueOrDefault != null && valueOrDefault.wlYu48hlUeD > 0 && CS_0024_003C_003E8__locals49.w2Xui7aqHwb.OtherProxy == 0;
		bool flag4 = flag3 && CS_0024_003C_003E8__locals49.w2Xui7aqHwb.AttackAffects.Any((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals49.pDruiF5ilyC.t1CudRqDLeq() && af.Index == CS_0024_003C_003E8__locals49.pDruiF5ilyC.AO5ud2NPFl5() && af.HpVar.HitTimes > 0 && (af.HpVar.HpV < 0 || CS_0024_003C_003E8__locals49.w2Xui7aqHwb.IsHurt));
		if (flag2 != false || flag3 || (CS_0024_003C_003E8__locals49.w2Xui7aqHwb.SkillId == 3045 && !state.r96u4PeV3tv))
		{
			state.T5iu4GS7ayn = false;
		}
		if (CS_0024_003C_003E8__locals49.w2Xui7aqHwb.SkillId == 3047 && !CS_0024_003C_003E8__locals49.w2Xui7aqHwb.IsMiss && gtRHxRUXG00(pet) != false)
		{
			state.r96u4PeV3tv = false;
		}
		List<Candidate> list = new List<Candidate>();
		List<int> list2 = new List<int>();
		CallbackScope57_1 P_ = default(CallbackScope57_1);
		CallbackScope57_2 P_2 = default(CallbackScope57_2);
		foreach (Candidate item3 in state.zPpuYA2kpUE)
		{
			List<(Candidate, int)> list3 = new List<(Candidate, int)> { (item3, 0) };
			if (CS_0024_003C_003E8__locals49.w2Xui7aqHwb.SkillId == 3045)
			{
				list3.Clear();
				if (item3.utWuYy2N1gC() < 100)
				{
					int num4 = Math.Min(99, item3.n1duY07tHnV());
					Candidate item = item3;
					item.csluYgQ4Zs5(0);
					item.tcBuYEXEnOc(0);
					item.SThuYO5pJQP(item3.utWuYy2N1gC());
					item.HxuuYdIJkLe(num4);
					list3.Add((item, 0));
					list2.Add(item3.utWuYy2N1gC());
					list2.Add(num4);
				}
				if (item3.n1duY07tHnV() >= 100)
				{
					Candidate item2 = item3;
					item2.csluYgQ4Zs5(Math.Max(0, item3.utWuYy2N1gC() - 100));
					item2.tcBuYEXEnOc(item3.n1duY07tHnV() - 100);
					item2.SThuYO5pJQP(100);
					item2.HxuuYdIJkLe(100);
					list3.Add((item2, 2));
					list2.Add(100);
				}
			}
			foreach (var item4 in list3)
			{
				P_.vAQuineYqEB = item4.Item1;
				CombatSkill combatSkill = cat?.Skill(CS_0024_003C_003E8__locals49.w2Xui7aqHwb.SkillId);
				bool[] array;
				if (combatSkill != null)
				{
					bool flag5 = combatSkill.PowerValue > 0;
					if (flag5)
					{
						int damageType = combatSkill.DamageType;
						bool flag6 = (uint)(damageType - 1) <= 1u;
						flag5 = flag6;
					}
					array = new bool[1] { flag5 };
				}
				else
				{
					array = new bool[2] { false, true };
				}
				for (int damageType = 0; damageType < array.Length; damageType++)
				{
					P_2.OSnuiawoBCG = array[damageType];
					int num5 = ((P_.vAQuineYqEB.Msdudf0Bry3() != 0) ? h8lHcECepBd(Math.Min(5, P_.vAQuineYqEB.dIVuYKGFqmr() + item4.Item2), ref P_, ref P_2) : 0);
					bool[] array2 = ((P_.vAQuineYqEB.Msdudf0Bry3() != 46) ? new bool[1] : ((!flag4 && flag2 != true) ? ((flag2 == false && !flag3) ? new bool[1] : new bool[2] { false, true }) : new bool[1] { true }));
					bool[] array3 = array2;
					foreach (bool flag7 in array3)
					{
						Candidate candidate = P_.vAQuineYqEB;
						candidate.jKbuYP5mhll(Math.Min(5, num5 + (flag7 ? 1 : 0)));
						Candidate candidate2 = candidate;
						if (CS_0024_003C_003E8__locals49.w2Xui7aqHwb.SkillId == 3047 && !CS_0024_003C_003E8__locals49.w2Xui7aqHwb.IsMiss && candidate2.Msdudf0Bry3() != 0)
						{
							candidate = candidate2;
							candidate.Fn8uY5wRrqa(0);
							list.Add(candidate);
							candidate = candidate2;
							candidate.Fn8uY5wRrqa(1);
							candidate.csluYgQ4Zs5(Math.Min(P3iHxZ5YG8Y(candidate2.Msdudf0Bry3()), candidate2.utWuYy2N1gC() + 50));
							candidate.tcBuYEXEnOc(Math.Min(P3iHxZ5YG8Y(candidate2.Msdudf0Bry3()), candidate2.n1duY07tHnV() + 50));
							list.Add(candidate);
						}
						else
						{
							list.Add(candidate2);
						}
					}
				}
			}
		}
		state.zPpuYA2kpUE = j2EHxCM5V1x(list);
		if (CS_0024_003C_003E8__locals49.w2Xui7aqHwb.SkillId == 3047)
		{
			state.dIau4SfWxgc = (CS_0024_003C_003E8__locals49.w2Xui7aqHwb.IsMiss ? "上次飞星本体未命中，不追加怒气。" : "上次飞星待结算。");
		}
		if (CS_0024_003C_003E8__locals49.w2Xui7aqHwb.SkillId == 3045)
		{
			state.HdwuY1j2DC7 = xGMHc8mOIwP + 5;
			state.vn2u4bNY2op = ((list2.Count != 0) ? list2.Min() : 0);
			state.CGru4ydKUgU = ((list2.Count != 0) ? list2.Max() : 0);
			if (inkHeal.HasValue)
			{
				InkHeal valueOrDefault5 = inkHeal.GetValueOrDefault();
				kSrHxsChZ7R(state, valueOrDefault5);
				if (valueOrDefault5.SApuYjCuGE9() == 100 && valueOrDefault5.qyjuYmsX9yn() == 0)
				{
					num2 = iTYHx1BYhdY(pet, CS_0024_003C_003E8__locals49.w2Xui7aqHwb, valueOrDefault5.vJOuYqDpft1().HpVar.HpLeft, state.Vplu4H6n4mb, CS_0024_003C_003E8__locals49.w2Xui7aqHwb.AttackAffects.IndexOf(valueOrDefault5.vJOuYqDpft1()));
				}
			}
			SpiritState spiritState = hEtHxBKB89X(CS_0024_003C_003E8__locals49.pDruiF5ilyC);
			if (spiritState != null && spiritState.Id != 0)
			{
				x7gHc5xOWUP[(pet, CS_0024_003C_003E8__locals49.pDruiF5ilyC)] = new Reduction(pet, CS_0024_003C_003E8__locals49.pDruiF5ilyC, xGMHc8mOIwP + 5);
			}
		}
		if (num2.HasValue)
		{
			int valueOrDefault6 = num2.GetValueOrDefault();
			R6SHxf9ja9t(state, valueOrDefault6);
		}
		if (CS_0024_003C_003E8__locals49.w2Xui7aqHwb.SkillId != 3016)
		{
			return;
		}
		state.vlRu4u4eyPn = true;
		state.Aa0u4KdMBaQ = false;
		IEnumerable<AttackAffect> source = CS_0024_003C_003E8__locals49.w2Xui7aqHwb.AttackAffects.Where((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals49.pDruiF5ilyC.t1CudRqDLeq() && af.Index == CS_0024_003C_003E8__locals49.pDruiF5ilyC.AO5ud2NPFl5());
		bool flag8 = !source.Any((AttackAffect af) => af.BuffVars.Any((BuffInfo b) => (object)b != null && b.Id == 4 && b.BuffType == 1)) && (source.Any((AttackAffect af) => af.ImmunityVars.Any((ImmunityInfo im) => im.TypeId == 4)) || (CS_0024_003C_003E8__locals49.w2Xui7aqHwb.IsHurt && CS_0024_003C_003E8__locals49.w2Xui7aqHwb.DefenseId == CS_0024_003C_003E8__locals49.pDruiF5ilyC.t1CudRqDLeq() && CS_0024_003C_003E8__locals49.w2Xui7aqHwb.DefenseIndex == CS_0024_003C_003E8__locals49.pDruiF5ilyC.AO5ud2NPFl5() && (CS_0024_003C_003E8__locals49.w2Xui7aqHwb.OtherImbuff & 0x8008) != 0));
		string text = cat?.Weather(o9gHcDG0bMk)?.Tooltip;
		bool? flag9 = ((o9gHcDG0bMk == 0) ? new bool?(true) : ((text != null) ? new bool?(!text.Contains("阴雨", StringComparison.Ordinal) && !text.Contains("海市蜃楼", StringComparison.Ordinal)) : ((bool?)null)));
		bool? flag10 = flag9;
		if (!state.TjKu4EPd7aR && state.vRIu46tgimg == 0 && !VGHHcSSfaju.Contains(CS_0024_003C_003E8__locals49.pDruiF5ilyC.t1CudRqDLeq()) && flag8 && flag10 == true)
		{
			state.x2RuYfuZk9v = xGMHc8mOIwP;
		}
	}

	private InkHeal? qw7HxkwMpIN(Pet P_0, MomentumCandidateState P_1, AttackResInfo P_2)
	{
		CallbackScope58_0 CS_0024_003C_003E8__locals4 = new CallbackScope58_0();
		CS_0024_003C_003E8__locals4.yZMuiVGusPN = P_0;
		AttackAffect attackAffect = P_2.AttackAffects.FirstOrDefault(delegate(AttackAffect f)
		{
			if (f.Id == CS_0024_003C_003E8__locals4.yZMuiVGusPN.t1CudRqDLeq() && f.Index == CS_0024_003C_003E8__locals4.yZMuiVGusPN.AO5ud2NPFl5())
			{
				if (f.HpVar.HitTimes > 0)
				{
					return true;
				}
				if (f.IsPp)
				{
					return false;
				}
				return f.HpVar.HpV != 0;
			}
			return false;
		});
		if (attackAffect == null || !HealingAmountEstimator.HuGHogrRGe5(P_1.zymu4gbd2lQ, P_1.Vplu4H6n4mb, attackAffect.HpVar))
		{
			return null;
		}
		int? num = HealingAmountEstimator.csRHo0tnRyq(P_2.MyDetreat, P_1.Vpuu40iGL7S);
		if (num.HasValue && !FlatHealingMechanics.ghcgk60Dmwl(J8cHcKCjbNN, dwYHcdqBF0S, P_2))
		{
			int? num2 = HealingAmountEstimator.qhFHoHdKlDT(hEtHxBKB89X(CS_0024_003C_003E8__locals4.yZMuiVGusPN), dwYHcdqBF0S, P_2);
			if (num2.HasValue)
			{
				(int, int)? tuple = HealingAmountEstimator.uw5HoEeNM5s(attackAffect.HpVar.HpV, 100, 1, 100, num.Value, num2.Value);
				if (tuple.HasValue)
				{
					(int, int) valueOrDefault = tuple.GetValueOrDefault();
					return new InkHeal(attackAffect, num.Value, num2.Value, valueOrDefault.Item1, valueOrDefault.Item2);
				}
			}
			return null;
		}
		return null;
	}

	private static void G13Hxpohb6m(MomentumCandidateState P_0, InkHeal P_1)
	{
		List<Candidate> list = new List<Candidate>();
		List<Candidate> list2 = new List<Candidate>();
		foreach (Candidate item2 in P_0.zPpuYA2kpUE)
		{
			int num = ((item2.Msdudf0Bry3() != 0) ? P3iHxZ5YG8Y(item2.Msdudf0Bry3()) : 0);
			int num2 = ((P_1.ID5uYRv46Wk() == 100) ? num : Math.Min(num, P_1.ID5uYRv46Wk()));
			if (P_1.VFTuYCfeA7d() <= num2)
			{
				Candidate item = item2;
				item.csluYgQ4Zs5(P_1.VFTuYCfeA7d());
				item.tcBuYEXEnOc(num2);
				list.Add(item);
				if (item2.n1duY07tHnV() >= P_1.VFTuYCfeA7d() && item2.utWuYy2N1gC() <= num2)
				{
					item = item2;
					item.csluYgQ4Zs5(Math.Max(item2.utWuYy2N1gC(), P_1.VFTuYCfeA7d()));
					item.tcBuYEXEnOc(Math.Min(item2.n1duY07tHnV(), num2));
					list2.Add(item);
				}
			}
		}
		if (list.Count > 0)
		{
			P_0.zPpuYA2kpUE = j2EHxCM5V1x((list2.Count > 0) ? list2 : list);
		}
	}

	private void kSrHxsChZ7R(MomentumCandidateState P_0, InkHeal P_1)
	{
		CallbackScope60_0 CS_0024_003C_003E8__locals8 = new CallbackScope60_0();
		CS_0024_003C_003E8__locals8.T8kuiWu192a = P_1;
		Candidate[] array = P_0.zPpuYA2kpUE.Where((Candidate v) => v.E1EuY8yc3An() >= 0 && v.CjnuYJvr6PQ() >= CS_0024_003C_003E8__locals8.T8kuiWu192a.VFTuYCfeA7d() && v.E1EuY8yc3An() <= CS_0024_003C_003E8__locals8.T8kuiWu192a.ID5uYRv46Wk()).Select(delegate(Candidate v)
		{
			Candidate result = v;
			result.SThuYO5pJQP(Math.Max(v.E1EuY8yc3An(), CS_0024_003C_003E8__locals8.T8kuiWu192a.VFTuYCfeA7d()));
			result.HxuuYdIJkLe(Math.Min(v.CjnuYJvr6PQ(), CS_0024_003C_003E8__locals8.T8kuiWu192a.ID5uYRv46Wk()));
			return result;
		}).ToArray();
		if (array.Length != 0)
		{
			P_0.zPpuYA2kpUE = j2EHxCM5V1x(array);
			P_0.vn2u4bNY2op = array.Min((Candidate v) => v.E1EuY8yc3An());
			P_0.CGru4ydKUgU = array.Max((Candidate v) => v.CjnuYJvr6PQ());
			P_0.r96u4PeV3tv = P_0.zPpuYA2kpUE.All((Candidate v) => v.n1duY07tHnV() == 0);
			P_0.Npju4xy8aAL = $"第{xGMHc8mOIwP}回合渊云主段回血{CS_0024_003C_003E8__locals8.T8kuiWu192a.vJOuYqDpft1().HpVar.HpV}，回复系数{CS_0024_003C_003E8__locals8.T8kuiWu192a.SApuYjCuGE9()}%，定额减疗{CS_0024_003C_003E8__locals8.T8kuiWu192a.qyjuYmsX9yn()}点：已按100+实际消耗校准，消耗{F1MHcyQhHBc(P_0.vn2u4bNY2op, P_0.CGru4ydKUgU)}。";
		}
	}

	private int? cIAHxT1Tm1j(Pet P_0, Pet P_1, MomentumCandidateState P_2, AttackResInfo P_3)
	{
		CallbackScope61_0 CS_0024_003C_003E8__locals19 = new CallbackScope61_0();
		CS_0024_003C_003E8__locals19.hDxuiU34sDA = P_1;
		CS_0024_003C_003E8__locals19.tBpuit7NJZl = P_0;
		if (yYHHcGO9Gy8.TryGetValue(CS_0024_003C_003E8__locals19.tBpuit7NJZl, out var value) && yYHHcGO9Gy8.TryGetValue(CS_0024_003C_003E8__locals19.hDxuiU34sDA, out CS_0024_003C_003E8__locals19.lVeuimWfnU2) && value.OiHu4LRgMbk > 0 && value.rm2u45b1eM7 > 0 && CS_0024_003C_003E8__locals19.lVeuimWfnU2.OiHu4LRgMbk > 0)
		{
			if (CS_0024_003C_003E8__locals19.lVeuimWfnU2.rm2u45b1eM7 >= value.rm2u45b1eM7)
			{
				if (value.rm2u45b1eM7 < value.OiHu4LRgMbk)
				{
					int num = P_3.AttackAffects.FindIndex(delegate(AttackAffect f)
					{
						if (!CS_0024_003C_003E8__locals19.kuxuiqMGEju(f))
						{
							return false;
						}
						return f.HpVar.HpV < 0 || (!f.IsPp && f.HpVar.HpV == 0 && CS_0024_003C_003E8__locals19.lVeuimWfnU2.wlYu48hlUeD > 0 && f.HpVar.HpLeft == CS_0024_003C_003E8__locals19.lVeuimWfnU2.rm2u45b1eM7);
					});
					if (num >= 0 && P_3.AttackAffects[num].HpVar.HpLeft != 0)
					{
						int num2 = P_3.AttackAffects.FindIndex(num + 1, (AttackAffect f) => CS_0024_003C_003E8__locals19.kuxuiqMGEju(f) && f.HpVar.HpV < 0);
						if (num2 >= 0)
						{
							AttackAffect[] array = (from f in P_3.AttackAffects.Skip(num + 1).Take(num2 - num - 1)
								where f.Id == CS_0024_003C_003E8__locals19.tBpuit7NJZl.t1CudRqDLeq() && f.Index == CS_0024_003C_003E8__locals19.tBpuit7NJZl.AO5ud2NPFl5() && f.HpVar.HpV > 0 && (f.HpVar.HitTimes > 0 || !f.IsPp)
								select f).ToArray();
							if (array.Length == 1)
							{
								int num3 = P_3.AttackAffects.IndexOf(array[0]);
								if (!HealingAmountEstimator.HuGHogrRGe5((from f in P_3.AttackAffects.Take(num3)
									where f.Id == CS_0024_003C_003E8__locals19.tBpuit7NJZl.t1CudRqDLeq() && f.Index == CS_0024_003C_003E8__locals19.tBpuit7NJZl.AO5ud2NPFl5() && (f.HpVar.HitTimes > 0 || (!f.IsPp && f.HpVar.HpV != 0))
									select f).Select((Func<AttackAffect, int>)((AttackAffect f) => f.HpVar.HpLeft)).LastOrDefault(value.rm2u45b1eM7), value.OiHu4LRgMbk, array[0].HpVar))
								{
									return null;
								}
								int? num4 = HealingAmountEstimator.csRHo0tnRyq(P_3.MyDetreat, value.WNAu4O0qFCT);
								if (FlatHealingMechanics.ghcgk60Dmwl(J8cHcKCjbNN, dwYHcdqBF0S, P_3))
								{
									return null;
								}
								int? num5 = HealingAmountEstimator.qhFHoHdKlDT(hEtHxBKB89X(CS_0024_003C_003E8__locals19.tBpuit7NJZl), dwYHcdqBF0S, P_3);
								if (num4.HasValue && num5.HasValue)
								{
									List<Candidate> list = new List<Candidate>();
									List<Candidate> list2 = new List<Candidate>();
									foreach (Candidate item2 in P_2.zPpuYA2kpUE)
									{
										(int, int)? tuple = HealingAmountEstimator.uw5HoEeNM5s((item2.Msdudf0Bry3() == 0) ? 1 : P3iHxZ5YG8Y(item2.Msdudf0Bry3()), array[0].HpVar.HpV, 5, 60, num4.Value, num5.Value);
										if (!tuple.HasValue)
										{
											continue;
										}
										(int, int) valueOrDefault = tuple.GetValueOrDefault();
										if (item2.Msdudf0Bry3() != 0 || valueOrDefault.Item1 == 0)
										{
											int num6 = ((item2.Msdudf0Bry3() != 0) ? valueOrDefault.Item2 : 0);
											Candidate item = item2;
											item.csluYgQ4Zs5(valueOrDefault.Item1);
											item.tcBuYEXEnOc(num6);
											list.Add(item);
											if (item2.n1duY07tHnV() >= valueOrDefault.Item1 && item2.utWuYy2N1gC() <= num6)
											{
												item = item2;
												item.csluYgQ4Zs5(Math.Max(item2.utWuYy2N1gC(), valueOrDefault.Item1));
												item.tcBuYEXEnOc(Math.Min(item2.n1duY07tHnV(), num6));
												list2.Add(item);
											}
										}
									}
									if (list.Count != 0)
									{
										P_2.zPpuYA2kpUE = j2EHxCM5V1x((list2.Count > 0) ? list2 : list);
										P_2.r96u4PeV3tv = P_2.zPpuYA2kpUE.All((Candidate v) => v.n1duY07tHnV() == 0);
										P_2.Npju4xy8aAL = $"第{xGMHc8mOIwP}回合天河汲取回血{array[0].HpVar.HpV}，回复系数{num4}%，定额减疗{num5}点：已按60+怒气/5校准。";
										if (num4 == 100 && num5 == 0)
										{
											return iTYHx1BYhdY(CS_0024_003C_003E8__locals19.tBpuit7NJZl, P_3, array[0].HpVar.HpLeft, value.OiHu4LRgMbk, num3, num2);
										}
										return null;
									}
									return null;
								}
								return null;
							}
							return null;
						}
						return null;
					}
					return null;
				}
				return null;
			}
			return gqjHxAiQu2l(CS_0024_003C_003E8__locals19.tBpuit7NJZl, CS_0024_003C_003E8__locals19.hDxuiU34sDA, P_3);
		}
		return null;
	}

	private int? gqjHxAiQu2l(Pet P_0, Pet P_1, AttackResInfo P_2)
	{
		CallbackScope62_0 CS_0024_003C_003E8__locals3 = new CallbackScope62_0();
		CS_0024_003C_003E8__locals3.uNuuiCklEuD = P_1;
		if (!yYHHcGO9Gy8.TryGetValue(P_0, out var value) || P_2.IsMiss || HealingAmountEstimator.csRHo0tnRyq(P_2.MyDetreat, value.WNAu4O0qFCT) != 100 || FlatHealingMechanics.ghcgk60Dmwl(J8cHcKCjbNN, dwYHcdqBF0S, P_2) || HealingAmountEstimator.qhFHoHdKlDT(hEtHxBKB89X(P_0), dwYHcdqBF0S, P_2) != 0)
		{
			return null;
		}
		int num = P_2.AttackAffects.FindLastIndex((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals3.uNuuiCklEuD.t1CudRqDLeq() && f.Index == CS_0024_003C_003E8__locals3.uNuuiCklEuD.AO5ud2NPFl5() && f.HpVar.HitTimes > 0 && f.HpVar.HpV < 0);
		if (num >= 0)
		{
			return iTYHx1BYhdY(P_0, P_2, value.rm2u45b1eM7, value.OiHu4LRgMbk, -1, num);
		}
		return null;
	}

	private int? iTYHx1BYhdY(Pet P_0, AttackResInfo P_1, int P_2, int P_3, int P_4 = -1, int P_5 = -1)
	{
		CallbackScope63_0 CS_0024_003C_003E8__locals3 = new CallbackScope63_0();
		CS_0024_003C_003E8__locals3.v9suiXcpVcn = P_0;
		AttackAffect[] array = (from f in P_1.AttackAffects.Skip(P_4 + 1)
			where f.Id == CS_0024_003C_003E8__locals3.v9suiXcpVcn.t1CudRqDLeq() && f.Index == CS_0024_003C_003E8__locals3.v9suiXcpVcn.AO5ud2NPFl5() && (f.HpVar.HitTimes > 0 || (!f.IsPp && f.HpVar.HpV != 0))
			select f).Take(3).ToArray();
		if (((P_1.Weather == 0) ? o9gHcDG0bMk : ((P_1.SkillBgFlag > 0) ? P_1.Weather : 0)) == 19 && array.Length == 2 && !array[0].IsPp)
		{
			HpVar hpVar = array[0].HpVar;
			if ((object)hpVar != null && hpVar.HitTimes == 1 && hpVar.HpV == 50 && hpVar.HpLeft == Math.Min(P_3, P_2 + 50))
			{
				P_2 = array[0].HpVar.HpLeft;
				goto IL_0105;
			}
		}
		if (array.Length != 1)
		{
			return null;
		}
		goto IL_0105;
		IL_0105:
		if (P_1.AttackAffects.IndexOf(array[^1]) > P_5)
		{
			HpVar hpVar2 = array[^1].HpVar;
			if ((object)hpVar2 != null && hpVar2.HitTimes == 1)
			{
				short hpV = hpVar2.HpV;
				if (hpV >= 1 && hpV <= 5 && HealingAmountEstimator.HuGHogrRGe5(P_2, P_3, hpVar2))
				{
					return hpVar2.HpV;
				}
			}
		}
		return null;
	}

	private void R6SHxf9ja9t(MomentumCandidateState P_0, int P_1)
	{
		CallbackScope64_0 CS_0024_003C_003E8__locals5 = new CallbackScope64_0();
		CS_0024_003C_003E8__locals5.zfXuiNHh5F9 = P_1;
		Candidate[] array = P_0.zPpuYA2kpUE.Where((Candidate v) => v.Msdudf0Bry3() != 0).ToArray();
		if (array.Length == 0)
		{
			return;
		}
		Candidate[] array2 = array.Where((Candidate v) => v.dIVuYKGFqmr() == CS_0024_003C_003E8__locals5.zfXuiNHh5F9).ToArray();
		IEnumerable<Candidate> p_;
		if (array2.Length == 0)
		{
			p_ = array.Select(delegate(Candidate v)
			{
				Candidate result = v;
				result.jKbuYP5mhll(CS_0024_003C_003E8__locals5.zfXuiNHh5F9);
				return result;
			});
		}
		else
		{
			IEnumerable<Candidate> enumerable = array2;
			p_ = enumerable;
		}
		P_0.zPpuYA2kpUE = j2EHxCM5V1x(p_);
		P_0.T5iu4GS7ayn = false;
		P_0.ikJu4cZC2mL = $"第{xGMHc8mOIwP}回合尾段独立回复{CS_0024_003C_003E8__locals5.zfXuiNHh5F9}点，战意{CS_0024_003C_003E8__locals5.zfXuiNHh5F9}层。";
	}

	private void ofmHxzDSica(BuffAffect P_0)
	{
		if (HEEHcrfB23L.Add(JsonSerializer.Serialize(new
		{
			Kind = "buff",
			Id = P_0.Id,
			Index = P_0.Index,
			HpVar = P_0.HpVar
		})) && yYHHcGO9Gy8.TryGetValue(new Pet(P_0.Id, P_0.Index), out var value) && (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpV != 0))
		{
			value.rm2u45b1eM7 = P_0.HpVar.HpLeft;
		}
	}

	private void Et2HcbghZtS(AttackAffect P_0)
	{
		if (yYHHcGO9Gy8.TryGetValue(new Pet(P_0.Id, P_0.Index), out var value))
		{
			if (P_0.HpVar.HitTimes > 0 || (!P_0.IsPp && P_0.HpVar.HpV != 0))
			{
				value.rm2u45b1eM7 = P_0.HpVar.HpLeft;
			}
			if (P_0.IsPp)
			{
				value.z7fu4DtWPAq = (byte[])P_0.PpVar.Clone();
			}
		}
		if (!P_0.HasAllHp)
		{
			return;
		}
		for (int i = 0; i < P_0.AllSpiritsHp.Count && i < 6; i++)
		{
			if (yYHHcGO9Gy8.TryGetValue(new Pet(P_0.Id, (byte)(i + 1)), out var value2))
			{
				value2.rm2u45b1eM7 = P_0.AllSpiritsHp[i];
			}
		}
	}

	public bool BeginDecision(uint round)
	{
		CallbackScope67_0 CS_0024_003C_003E8__locals12 = new CallbackScope67_0();
		CS_0024_003C_003E8__locals12.PtDuisE7xWX = this;
		CS_0024_003C_003E8__locals12.YxVuiTZOvAv = round;
		if (CS_0024_003C_003E8__locals12.YxVuiTZOvAv < f5dHcOcyRBu)
		{
			return false;
		}
		CS_0024_003C_003E8__locals12.Byouip9Goyc = Math.Max(xGMHc8mOIwP, f5dHcOcyRBu);
		bool flag = CS_0024_003C_003E8__locals12.YxVuiTZOvAv > CS_0024_003C_003E8__locals12.Byouip9Goyc && (x7gHc5xOWUP.Values.Any((Reduction r) => r.MEuu43CoVGB() > CS_0024_003C_003E8__locals12.Byouip9Goyc) || JEQHcPOwOka.Values.Any((MomentumCandidateState s) => s.HdwuY1j2DC7 > CS_0024_003C_003E8__locals12.Byouip9Goyc));
		f5dHcOcyRBu = CS_0024_003C_003E8__locals12.YxVuiTZOvAv;
		(Pet, Pet)[] array = x7gHc5xOWUP.Keys.Where<(Pet, Pet)>(((Pet Source, Pet Target) k) => CS_0024_003C_003E8__locals12.PtDuisE7xWX.x7gHc5xOWUP[k].MEuu43CoVGB() <= CS_0024_003C_003E8__locals12.YxVuiTZOvAv).ToArray();
		foreach ((Pet, Pet) key in array)
		{
			x7gHc5xOWUP.Remove(key);
			flag = true;
		}
		foreach (KeyValuePair<Pet, MomentumCandidateState> item in JEQHcPOwOka)
		{
			item.Deconstruct(out var key2, out var value);
			Pet p_ = key2;
			MomentumCandidateState momentumCandidateState = value;
			HashSet<Candidate> zPpuYA2kpUE = momentumCandidateState.zPpuYA2kpUE;
			CqaHxmeRKEO(p_);
			flag |= !zPpuYA2kpUE.SetEquals(momentumCandidateState.zPpuYA2kpUE);
			if (momentumCandidateState.x2RuYfuZk9v != 0 && momentumCandidateState.x2RuYfuZk9v < CS_0024_003C_003E8__locals12.YxVuiTZOvAv)
			{
				momentumCandidateState.x2RuYfuZk9v = 0u;
				flag = true;
			}
			SpiritState spiritState = hEtHxBKB89X(p_);
			if (spiritState != null && momentumCandidateState.KLKu4oU96op != spiritState.BlockedSkillId)
			{
				momentumCandidateState.KLKu4oU96op = spiritState.BlockedSkillId;
				momentumCandidateState.vlRu4u4eyPn = (momentumCandidateState.Aa0u4KdMBaQ = false);
				flag = true;
			}
		}
		if (flag)
		{
			xtoHc0mZ8Rw();
		}
		return flag;
	}

	private static string F1MHcyQhHBc(int P_0, int P_1)
	{
		if (P_0 != P_1)
		{
			return $"{P_0}–{P_1}（范围）";
		}
		return P_0.ToString();
	}

	private static string t5QHcgKeaIh(IEnumerable<int> P_0)
	{
		int[] array = P_0.Distinct().Order().ToArray();
		if (array.Length != 1)
		{
			return string.Join('/', array) + "（候选）";
		}
		return array[0].ToString();
	}

	private void FjKHcHKGD39()
	{
		foreach (SpiritState item in J8cHcKCjbNN.MySpirits.Concat(J8cHcKCjbNN.RivalSpirits))
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("sea/", StringComparison.Ordinal)).ToArray();
			foreach (string key in array)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
	}

	private void xtoHc0mZ8Rw()
	{
		FjKHcHKGD39();
		foreach (var (p_, momentumCandidateState2) in JEQHcPOwOka)
		{
			CqaHxmeRKEO(p_);
			Candidate[] array = PbuHxNPiZLg(p_, momentumCandidateState2).ToArray();
			SpiritState spiritState = hEtHxBKB89X(p_);
			if (spiritState == null || array.Length == 0)
			{
				continue;
			}
			int num = array.Min((Candidate v) => v.utWuYy2N1gC());
			int num2 = array.Max((Candidate v) => v.n1duY07tHnV());
			string value = string.Join('、', from t in array.Select((Candidate v) => v.Msdudf0Bry3()).Distinct().Order()
				select t switch
				{
					48 => "凌虚含烟", 
					46 => "碧水惊秋", 
					_ => "未生效候选", 
				});
			string text = $"血脉：{value}\n怒气：{F1MHcyQhHBc(num, num2)}；上限{t5QHcgKeaIh(array.Where(delegate(Candidate v)
			{
				Candidate candidate2 = v;
				return candidate2.Msdudf0Bry3() != 0;
			}).Select(delegate(Candidate v)
			{
				Candidate candidate2 = v;
				return P3iHxZ5YG8Y(candidate2.Msdudf0Bry3());
			}).DefaultIfEmpty(0))}\n战意：{t5QHcgKeaIh(array.Select((Candidate v) => v.dIVuYKGFqmr()))} / 5（全局）";
			text += "\n战意按技能和血脉规则结算。独立尾段回血可用于校准。";
			text = text + "\n乘胜状态：" + (array.All((Candidate v) => v.dIVuYKGFqmr() > 0) ? "已进入" : (array.All((Candidate v) => v.dIVuYKGFqmr() == 0) ? "未进入" : "待确认"));
			text = text + "\n当前主动威力增威：+" + t5QHcgKeaIh(array.Select((Candidate v) => Math.Min(100, 25 * v.dIVuYKGFqmr()))) + "点；乘胜中主动威力后+1战意。";
			text += "\n主动变化：碧水消耗2战意、凌虚消耗1，乘胜时至少留1；退场统一-2且可归0退出乘胜。";
			text += "\n怒气不能由实际200点受伤反推原始溢出；未见原始值时保持范围。\n碧水≤50%对手/击破盾可获战意；凌虚触限伤可获战意，均只观察不改血量。";
			if (momentumCandidateState2.Npju4xy8aAL.Length > 0)
			{
				text = text + "\n" + momentumCandidateState2.Npju4xy8aAL;
			}
			if (momentumCandidateState2.ikJu4cZC2mL.Length > 0)
			{
				text = text + "\n" + momentumCandidateState2.ikJu4cZC2mL;
			}
			HashSet<string> hashSet = new HashSet<string>();
			Candidate[] array2 = array;
			for (int num3 = 0; num3 < array2.Length; num3++)
			{
				Candidate candidate = array2[num3];
				if (candidate.Msdudf0Bry3() == 0 || candidate.utWuYy2N1gC() == 0)
				{
					hashSet.Add("不触发");
				}
				if (candidate.n1duY07tHnV() > 0 && candidate.utWuYy2N1gC() <= 100)
				{
					hashSet.Add("高于2级视为2级");
				}
				if (candidate.n1duY07tHnV() > 100 && candidate.utWuYy2N1gC() <= 200)
				{
					hashSet.Add("高于1级视为1级");
				}
				if (candidate.n1duY07tHnV() > 200)
				{
					hashSet.Add("高于0级视为0级");
				}
			}
			text = text + "\n主动威力对手魔防上限：" + string.Join('、', hashSet) + ((hashSet.Count > 1) ? "（候选）" : "");
			text = text + "\n下一次入场免异常：" + (array.All((Candidate v) => v.yLWuY66nQv6()) ? "已准备" : (array.Any((Candidate v) => v.yLWuY66nQv6()) ? "待确认" : "无"));
			if (array.Any((Candidate v) => v.CijuYS1USCN()))
			{
				text = text + "\n本次入场免异常：" + (array.All((Candidate v) => v.CijuYS1USCN()) ? "来自上次乘胜退场" : "候选");
			}
			if (momentumCandidateState2.HdwuY1j2DC7 > Math.Max(xGMHc8mOIwP, f5dHcOcyRBu))
			{
				text += $"\n渊云还剩{momentumCandidateState2.HdwuY1j2DC7 - Math.Max(xGMHc8mOIwP, f5dHcOcyRBu)}回合；本次消耗怒气{F1MHcyQhHBc(momentumCandidateState2.vn2u4bNY2op, momentumCandidateState2.CGru4ydKUgU)}，每回合首次受伤前回复同量精力。";
			}
			if (momentumCandidateState2.HdwuY1j2DC7 > Math.Max(xGMHc8mOIwP, f5dHcOcyRBu) && momentumCandidateState2.CGru4ydKUgU >= 50)
			{
				text = text + "\n渊云消耗≥50附加：" + ((momentumCandidateState2.vn2u4bNY2op >= 50) ? "已准备" : "候选") + "，对神水/神草降魔防至-1，否则提升本次威力伤害。";
			}
			text = text + "\n叠嶂下一次威力格挡：" + ((!momentumCandidateState2.vlRu4u4eyPn) ? "未建立新的待格挡记录" : (momentumCandidateState2.Aa0u4KdMBaQ ? "消费时点待确认" : "已准备（推断）"));
			if (momentumCandidateState2.KLKu4oU96op != 0)
			{
				text = text + "\n已记录格挡技能：" + (HlXHcJbujDq?.Skill(momentumCandidateState2.KLKu4oU96op)?.Name ?? $"#{momentumCandidateState2.KLKu4oU96op}") + "；原始面板威力待确认。";
			}
			if (momentumCandidateState2.vRIu46tgimg != 0)
			{
				text = text + "\n待转移给对方下一宠的异常缓存：" + BuffNames.Status(momentumCandidateState2.vRIu46tgimg);
			}
			if (momentumCandidateState2.COeu4M73eaU.Length > 0)
			{
				text = text + "\n" + momentumCandidateState2.COeu4M73eaU;
			}
			string text2 = f4tHxQyNgn0(p_, momentumCandidateState2);
			if (text2.Length > 0)
			{
				text = text + "\n" + text2;
			}
			if (array.Any((Candidate v) => v.Msdudf0Bry3() == 48))
			{
				text += "\n凌虚队友治疗溢出波及：原始溢出量未公开时不反推精确波及。";
			}
			int[] source = array.Select((Candidate v) => v.dIVuYKGFqmr()).Distinct().ToArray();
			string summary = "怒气 " + ((num == num2) ? num.ToString() : $"{num}–{num2}") + " · 战意 " + string.Join('或', source.Order());
			spiritState.TalentDisplayMarks["sea/self"] = new TalentDisplayMark("sea_fury", text, null, HoverOnly: true, summary);
		}
		foreach (Reduction item in x7gHc5xOWUP.Values.Where((Reduction P_0) => P_0.MEuu43CoVGB() > Math.Max(xGMHc8mOIwP, f5dHcOcyRBu)))
		{
			SpiritState spiritState2 = hEtHxBKB89X(item.Target);
			if (spiritState2 != null)
			{
				int value2 = (int)(item.MEuu43CoVGB() - Math.Max(xGMHc8mOIwP, f5dHcOcyRBu));
				spiritState2.TalentDisplayMarks[$"sea/healing/{item.Source.t1CudRqDLeq()}/{item.Source.AO5ud2NPFl5()}"] = new TalentDisplayMark("healing_down", $"精力回复效果降低20%（海芙约忒·渊云点墨，推断）\n还剩{value2}回合。" + (item.gb0u4IIjba7() ? "\n目标换宠后是否存续待确认。" : ""), item.gb0u4IIjba7() ? "?" : value2.ToString(), HoverOnly: false);
			}
		}
	}

	[CompilerGenerated]
	internal static int h8lHcECepBd(int P_0, ref CallbackScope57_1 P_1, ref CallbackScope57_2 P_2)
	{
		if (P_1.vAQuineYqEB.Msdudf0Bry3() != 0 && P_0 != 0)
		{
			if (!P_2.OSnuiawoBCG)
			{
				return Math.Max(1, P_0 - ((P_1.vAQuineYqEB.Msdudf0Bry3() == 48) ? 1 : 2));
			}
			return Math.Min(5, P_0 + 1);
		}
		return P_0;
	}

	[CompilerGenerated]
	private bool jaqHcuhr15k(Reduction P_0)
	{
		return P_0.MEuu43CoVGB() > Math.Max(xGMHc8mOIwP, f5dHcOcyRBu);
	}

	static SeaMomentumMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
