using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class ContinuationMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint EOPErTBbyMN = P_0;

		[CompilerGenerated]
		private byte IOwErAtPFR8 = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint mwPErNYnf7U()
		{
			return EOPErTBbyMN;
		}

		[SpecialName]
		[CompilerGenerated]
		public void VgCEr23MqSa(uint P_0)
		{
			EOPErTBbyMN = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte VBQErkZ1GMD()
		{
			return IOwErAtPFR8;
		}

		[SpecialName]
		[CompilerGenerated]
		public void FB2Erp0yNwI(byte P_0)
		{
			IOwErAtPFR8 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (kJSErRYmCVC(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool kJSErRYmCVC(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(mwPErNYnf7U().ToString());
			P_0.Append(", Index = ");
			P_0.Append(VBQErkZ1GMD().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(EOPErTBbyMN) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(IOwErAtPFR8);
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
			if (EqualityComparer<uint>.Default.Equals(EOPErTBbyMN, P_0.EOPErTBbyMN))
			{
				return EqualityComparer<byte>.Default.Equals(IOwErAtPFR8, P_0.IOwErAtPFR8);
			}
			return false;
		}

		[CompilerGenerated]
		public void iIuErQjl4AY(out uint P_0, out byte P_1)
		{
			P_0 = mwPErNYnf7U();
			P_1 = VBQErkZ1GMD();
		}
	}

	private sealed class Cycle : IEquatable<Cycle>
	{
		[CompilerGenerated]
		private uint T3kE5U9xQD2;

		[CompilerGenerated]
		private uint i0IE5myq9XA;

		[CompilerGenerated]
		private int bo3E5tgalkn;

		[CompilerGenerated]
		private int LQOE5w2IBk9;

		[CompilerGenerated]
		private bool ma2E5CqPX1Z;

		[CompilerGenerated]
		private bool r2BE5h5cvl3;

		[CompilerGenerated]
		private int? wmEE5XEH9vh;

		[CompilerGenerated]
		private bool ijBE5RR9pD6;

		[CompilerGenerated]
		private bool J0ZE5Q64Gxd;

		[CompilerGenerated]
		private bool YhtE5NpJXSq;

		[CompilerGenerated]
		private Pet? IlBE52TwdIL;

		[CompilerGenerated]
		private bool hqJE59BEvpo;

		[CompilerGenerated]
		private int? XeEE5k5MUxG;

		[CompilerGenerated]
		private Type S2NE5gAeqLS
		{
			[CompilerGenerated]
			get
			{
				return typeof(Cycle);
			}
		}

		public Cycle(uint P_0, uint P_1, int P_2, int P_3 = 1, bool P_4 = false, bool P_5 = false, int? P_6 = null, bool P_7 = false, bool P_8 = false, bool P_9 = false, Pet? P_10 = null, bool P_11 = false, int? P_12 = null)
		{
			T3kE5U9xQD2 = P_0;
			i0IE5myq9XA = P_1;
			bo3E5tgalkn = P_2;
			LQOE5w2IBk9 = P_3;
			ma2E5CqPX1Z = P_4;
			r2BE5h5cvl3 = P_5;
			wmEE5XEH9vh = P_6;
			ijBE5RR9pD6 = P_7;
			J0ZE5Q64Gxd = P_8;
			YhtE5NpJXSq = P_9;
			IlBE52TwdIL = P_10;
			hqJE59BEvpo = P_11;
			XeEE5k5MUxG = P_12;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint DDEE5HcO9vh()
		{
			return T3kE5U9xQD2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void iPJE50YWkX3(uint P_0)
		{
			T3kE5U9xQD2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint kvkE5ujx5JF()
		{
			return i0IE5myq9XA;
		}

		[SpecialName]
		[CompilerGenerated]
		public void uMgE5Kig3V2(uint P_0)
		{
			i0IE5myq9XA = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int DasE5G47ULA()
		{
			return bo3E5tgalkn;
		}

		[SpecialName]
		[CompilerGenerated]
		public void YgBE56BIEUm(int P_0)
		{
			bo3E5tgalkn = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int SRFE5MUEqtm()
		{
			return LQOE5w2IBk9;
		}

		[SpecialName]
		[CompilerGenerated]
		public void LJGE5SG7hx9(int P_0)
		{
			LQOE5w2IBk9 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool nOKE5cbLWer()
		{
			return ma2E5CqPX1Z;
		}

		[SpecialName]
		[CompilerGenerated]
		public void YdFE5r0mGtR(bool P_0)
		{
			ma2E5CqPX1Z = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool Ya7E5LbiSRO()
		{
			return r2BE5h5cvl3;
		}

		[SpecialName]
		[CompilerGenerated]
		public void RO7E58OR4E9(bool P_0)
		{
			r2BE5h5cvl3 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int? sQQE5DxcMH1()
		{
			return wmEE5XEH9vh;
		}

		[SpecialName]
		[CompilerGenerated]
		public void xGhE5JG3x1x(int? P_0)
		{
			wmEE5XEH9vh = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool rUmE5YrV6FY()
		{
			return ijBE5RR9pD6;
		}

		[SpecialName]
		[CompilerGenerated]
		public void vOdE54595EM(bool P_0)
		{
			ijBE5RR9pD6 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool UNeE5ihGVQJ()
		{
			return J0ZE5Q64Gxd;
		}

		[SpecialName]
		[CompilerGenerated]
		public void cPbE5FgkKq1(bool P_0)
		{
			J0ZE5Q64Gxd = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool kWhE5nXw2nL()
		{
			return YhtE5NpJXSq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void TriE5aPLpgu(bool P_0)
		{
			YhtE5NpJXSq = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Pet? w3XE5VU1Fbo()
		{
			return IlBE52TwdIL;
		}

		[SpecialName]
		[CompilerGenerated]
		public void NTaE5loBk0J(Pet? P_0)
		{
			IlBE52TwdIL = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool MfkE5WpIqXi()
		{
			return hqJE59BEvpo;
		}

		[SpecialName]
		[CompilerGenerated]
		public void zJkE5qTCFfs(bool P_0)
		{
			hqJE59BEvpo = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int? VxdE5BPuYoK()
		{
			return XeEE5k5MUxG;
		}

		[SpecialName]
		[CompilerGenerated]
		public void hPAE5j9SAG2(int? P_0)
		{
			XeEE5k5MUxG = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Cycle");
			stringBuilder.Append(" { ");
			if (AeOErfNEpDV(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool AeOErfNEpDV(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Start = ");
			P_0.Append(DDEE5HcO9vh().ToString());
			P_0.Append(", Last = ");
			P_0.Append(kvkE5ujx5JF().ToString());
			P_0.Append(", Phase = ");
			P_0.Append(DasE5G47ULA().ToString());
			P_0.Append(", DisplayPhase = ");
			P_0.Append(SRFE5MUEqtm().ToString());
			P_0.Append(", Uncertain = ");
			P_0.Append(nOKE5cbLWer().ToString());
			P_0.Append(", Ended = ");
			P_0.Append(Ya7E5LbiSRO().ToString());
			P_0.Append(", QiYunLength = ");
			P_0.Append(sQQE5DxcMH1().ToString());
			P_0.Append(", ShieldedRainbow = ");
			P_0.Append(rUmE5YrV6FY().ToString());
			P_0.Append(", ProvisionalOpening = ");
			P_0.Append(UNeE5ihGVQJ().ToString());
			P_0.Append(", EmptyFollowupHasOrigin = ");
			P_0.Append(kWhE5nXw2nL().ToString());
			P_0.Append(", ScorchTarget = ");
			P_0.Append(w3XE5VU1Fbo().ToString());
			P_0.Append(", ScorchDeletesPp = ");
			P_0.Append(MfkE5WpIqXi().ToString());
			P_0.Append(", UnmeasuredEarthPp = ");
			P_0.Append(VxdE5BPuYoK().ToString());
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
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((((((((((EqualityComparer<Type>.Default.GetHashCode(S2NE5gAeqLS) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(T3kE5U9xQD2)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(i0IE5myq9XA)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(bo3E5tgalkn)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(LQOE5w2IBk9)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ma2E5CqPX1Z)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(r2BE5h5cvl3)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(wmEE5XEH9vh)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ijBE5RR9pD6)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(J0ZE5Q64Gxd)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(YhtE5NpJXSq)) * -1521134295 + EqualityComparer<Pet?>.Default.GetHashCode(IlBE52TwdIL)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(hqJE59BEvpo)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(XeEE5k5MUxG);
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
				if ((object)P_0 != null && S2NE5gAeqLS == P_0.S2NE5gAeqLS && EqualityComparer<uint>.Default.Equals(T3kE5U9xQD2, P_0.T3kE5U9xQD2) && EqualityComparer<uint>.Default.Equals(i0IE5myq9XA, P_0.i0IE5myq9XA) && EqualityComparer<int>.Default.Equals(bo3E5tgalkn, P_0.bo3E5tgalkn) && EqualityComparer<int>.Default.Equals(LQOE5w2IBk9, P_0.LQOE5w2IBk9) && EqualityComparer<bool>.Default.Equals(ma2E5CqPX1Z, P_0.ma2E5CqPX1Z) && EqualityComparer<bool>.Default.Equals(r2BE5h5cvl3, P_0.r2BE5h5cvl3) && EqualityComparer<int?>.Default.Equals(wmEE5XEH9vh, P_0.wmEE5XEH9vh) && EqualityComparer<bool>.Default.Equals(ijBE5RR9pD6, P_0.ijBE5RR9pD6) && EqualityComparer<bool>.Default.Equals(J0ZE5Q64Gxd, P_0.J0ZE5Q64Gxd) && EqualityComparer<bool>.Default.Equals(YhtE5NpJXSq, P_0.YhtE5NpJXSq) && EqualityComparer<Pet?>.Default.Equals(IlBE52TwdIL, P_0.IlBE52TwdIL) && EqualityComparer<bool>.Default.Equals(hqJE59BEvpo, P_0.hqJE59BEvpo))
				{
					return EqualityComparer<int?>.Default.Equals(XeEE5k5MUxG, P_0.XeEE5k5MUxG);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Cycle zjZErz08mu1()
		{
			return new Cycle(this);
		}

		[CompilerGenerated]
		private Cycle(Cycle P_0)
		{
			T3kE5U9xQD2 = P_0.T3kE5U9xQD2;
			i0IE5myq9XA = P_0.i0IE5myq9XA;
			bo3E5tgalkn = P_0.bo3E5tgalkn;
			LQOE5w2IBk9 = P_0.LQOE5w2IBk9;
			ma2E5CqPX1Z = P_0.ma2E5CqPX1Z;
			r2BE5h5cvl3 = P_0.r2BE5h5cvl3;
			wmEE5XEH9vh = P_0.wmEE5XEH9vh;
			ijBE5RR9pD6 = P_0.ijBE5RR9pD6;
			J0ZE5Q64Gxd = P_0.J0ZE5Q64Gxd;
			YhtE5NpJXSq = P_0.YhtE5NpJXSq;
			IlBE52TwdIL = P_0.IlBE52TwdIL;
			hqJE59BEvpo = P_0.hqJE59BEvpo;
			XeEE5k5MUxG = P_0.XeEE5k5MUxG;
		}

		[CompilerGenerated]
		public void Uy9E5bdKovw(out uint P_0, out uint P_1, out int P_2, out int P_3, out bool P_4, out bool P_5, out int? P_6, out bool P_7, out bool P_8, out bool P_9, out Pet? P_10, out bool P_11, out int? P_12)
		{
			P_0 = DDEE5HcO9vh();
			P_1 = kvkE5ujx5JF();
			P_2 = DasE5G47ULA();
			P_3 = SRFE5MUEqtm();
			P_4 = nOKE5cbLWer();
			P_5 = Ya7E5LbiSRO();
			P_6 = sQQE5DxcMH1();
			P_7 = rUmE5YrV6FY();
			P_8 = UNeE5ihGVQJ();
			P_9 = kWhE5nXw2nL();
			P_10 = w3XE5VU1Fbo();
			P_11 = MfkE5WpIqXi();
			P_12 = VxdE5BPuYoK();
		}
	}

	private struct Readout(int P_0, bool P_1, bool P_2, bool P_3 = false, bool P_4 = false, bool P_5 = false, int? P_6 = null) : IEquatable<Readout>
	{
		[CompilerGenerated]
		private int TZkEL5VYoss = P_0;

		[CompilerGenerated]
		private bool n3PELLdHBpp = P_1;

		[CompilerGenerated]
		private bool pkQEL8xetFM = P_2;

		[CompilerGenerated]
		private bool sYpELOTdegD = P_3;

		[CompilerGenerated]
		private bool BxgELDi2LT3 = P_4;

		[CompilerGenerated]
		private bool lSIELJLMl8P = P_5;

		[CompilerGenerated]
		private int? nQSELdZCNgY = P_6;

		[SpecialName]
		[CompilerGenerated]
		public int edbE5Abmb2v()
		{
			return TZkEL5VYoss;
		}

		[SpecialName]
		[CompilerGenerated]
		public void KjlE51Ae4L8(int P_0)
		{
			TZkEL5VYoss = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool km7E5zTbBof()
		{
			return n3PELLdHBpp;
		}

		[SpecialName]
		[CompilerGenerated]
		public void TOcELbGBCru(bool P_0)
		{
			n3PELLdHBpp = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool SvfELgK1kOL()
		{
			return pkQEL8xetFM;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tqTELHRDWah(bool P_0)
		{
			pkQEL8xetFM = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool BNyELEyYcbo()
		{
			return sYpELOTdegD;
		}

		[SpecialName]
		[CompilerGenerated]
		public void zOyELukNQOl(bool P_0)
		{
			sYpELOTdegD = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool iChELPvZaBU()
		{
			return BxgELDi2LT3;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bALELGrjT5s(bool P_0)
		{
			BxgELDi2LT3 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool Ky3ELo3V58u()
		{
			return lSIELJLMl8P;
		}

		[SpecialName]
		[CompilerGenerated]
		public void OsJELMx8JUl(bool P_0)
		{
			lSIELJLMl8P = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int? fe3ELxGJUMS()
		{
			return nQSELdZCNgY;
		}

		[SpecialName]
		[CompilerGenerated]
		public void fYwELcDi47J(int? P_0)
		{
			nQSELdZCNgY = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Readout");
			stringBuilder.Append(" { ");
			if (fGiE5sfYw0c(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool fGiE5sfYw0c(StringBuilder P_0)
		{
			P_0.Append("Phase = ");
			P_0.Append(edbE5Abmb2v().ToString());
			P_0.Append(", Carry = ");
			P_0.Append(km7E5zTbBof().ToString());
			P_0.Append(", Unknown = ");
			P_0.Append(SvfELgK1kOL().ToString());
			P_0.Append(", End = ");
			P_0.Append(BNyELEyYcbo().ToString());
			P_0.Append(", Suppress = ");
			P_0.Append(iChELPvZaBU().ToString());
			P_0.Append(", SongSpeedSnapshot = ");
			P_0.Append(Ky3ELo3V58u().ToString());
			P_0.Append(", ObservedDamageWithoutOrigin = ");
			P_0.Append(fe3ELxGJUMS().ToString());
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
			return (((((EqualityComparer<int>.Default.GetHashCode(TZkEL5VYoss) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(n3PELLdHBpp)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(pkQEL8xetFM)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(sYpELOTdegD)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(BxgELDi2LT3)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(lSIELJLMl8P)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(nQSELdZCNgY);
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
			if (EqualityComparer<int>.Default.Equals(TZkEL5VYoss, P_0.TZkEL5VYoss) && EqualityComparer<bool>.Default.Equals(n3PELLdHBpp, P_0.n3PELLdHBpp) && EqualityComparer<bool>.Default.Equals(pkQEL8xetFM, P_0.pkQEL8xetFM) && EqualityComparer<bool>.Default.Equals(sYpELOTdegD, P_0.sYpELOTdegD) && EqualityComparer<bool>.Default.Equals(BxgELDi2LT3, P_0.BxgELDi2LT3) && EqualityComparer<bool>.Default.Equals(lSIELJLMl8P, P_0.lSIELJLMl8P))
			{
				return EqualityComparer<int?>.Default.Equals(nQSELdZCNgY, P_0.nQSELdZCNgY);
			}
			return false;
		}

		[CompilerGenerated]
		public void cJpE5Tnq8dV(out int P_0, out bool P_1, out bool P_2, out bool P_3, out bool P_4, out bool P_5, out int? P_6)
		{
			P_0 = edbE5Abmb2v();
			P_1 = km7E5zTbBof();
			P_2 = SvfELgK1kOL();
			P_3 = BNyELEyYcbo();
			P_4 = iChELPvZaBU();
			P_5 = Ky3ELo3V58u();
			P_6 = fe3ELxGJUMS();
		}
	}

	private sealed class PartialCast : IEquatable<PartialCast>
	{
		[CompilerGenerated]
		private Cycle AVhELq9JPa9;

		[CompilerGenerated]
		private readonly (string, int) SDdELv1saAC;

		[CompilerGenerated]
		private Type L3FEL7DOFcP
		{
			[CompilerGenerated]
			get
			{
				return typeof(PartialCast);
			}
		}

		public (string Signature, int Occurrence) Receipt
		{
			[CompilerGenerated]
			get
			{
				return SDdELv1saAC;
			}
			[CompilerGenerated]
			init
			{
				SDdELv1saAC = value;
			}
		}

		public AttackResInfo Head { get; init; }

		public PartialCast(Cycle P_0, (string, int) Receipt, AttackResInfo P_2)
		{
			AVhELq9JPa9 = P_0;
			SDdELv1saAC = Receipt;
			this.Head = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public Cycle N8nELnK2MjG()
		{
			return AVhELq9JPa9;
		}

		[SpecialName]
		[CompilerGenerated]
		public void uDvELapBDsw(Cycle P_0)
		{
			AVhELq9JPa9 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("PartialCast");
			stringBuilder.Append(" { ");
			if (hwPEL4IypIn(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool hwPEL4IypIn(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Prior = ");
			P_0.Append(N8nELnK2MjG());
			P_0.Append(", Receipt = ");
			P_0.Append(Receipt.ToString());
			P_0.Append(", Head = ");
			P_0.Append(Head);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(PartialCast? P_0, PartialCast? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(PartialCast? P_0, PartialCast? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(L3FEL7DOFcP) * -1521134295 + EqualityComparer<Cycle>.Default.GetHashCode(AVhELq9JPa9)) * -1521134295 + EqualityComparer<(string, int)>.Default.GetHashCode(SDdELv1saAC)) * -1521134295 + EqualityComparer<AttackResInfo>.Default.GetHashCode(this.Head);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as PartialCast);
		}

		[CompilerGenerated]
		public bool Equals(PartialCast? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && L3FEL7DOFcP == P_0.L3FEL7DOFcP && EqualityComparer<Cycle>.Default.Equals(AVhELq9JPa9, P_0.AVhELq9JPa9) && EqualityComparer<(string, int)>.Default.Equals(SDdELv1saAC, P_0.SDdELv1saAC))
				{
					return EqualityComparer<AttackResInfo>.Default.Equals(this.Head, P_0.Head);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public PartialCast x85ELelWucn()
		{
			return new PartialCast(this);
		}

		[CompilerGenerated]
		private PartialCast(PartialCast P_0)
		{
			AVhELq9JPa9 = P_0.AVhELq9JPa9;
			SDdELv1saAC = P_0.SDdELv1saAC;
			this.Head = P_0.Head;
		}

		[CompilerGenerated]
		public void VNKELiCKF5L(out Cycle P_0, out (string, int) Receipt, out AttackResInfo P_2)
		{
			P_0 = N8nELnK2MjG();
			Receipt = this.Receipt;
			P_2 = Head;
		}
	}








	[CompilerGenerated]
	private CombatModel mg7gwsyPyhx;

	private readonly Dictionary<(Pet, uint), Cycle> FSVgwTxZ0VL;

	private readonly Dictionary<(Pet, uint), uint> VdHgwA1tdgS;

	private readonly Dictionary<(Pet, uint), PartialCast> SIWgw1qKjSW;

	private readonly HashSet<Pet> P2PgwfNvDim;

	private (Pet, uint)? enCgwztMXtA;

	private readonly Dictionary<(Pet, uint), (uint, uint)> nMegCbQ6ADd;

	private readonly Dictionary<(Pet, uint), (uint, uint)> DjbgCyvCiiS;

	private readonly Dictionary<Pet, uint> IbigCgnD89N;

	private readonly Dictionary<Pet, uint> FUWgCHKpmD1;

	private readonly Dictionary<uint, byte> v3EgC0ndTdd;

	private readonly Dictionary<Pet, int> olvgCETFpRv;

	private readonly Dictionary<Pet, byte[]> VjwgCuvnKKZ;

	private readonly Dictionary<uint, (Pet, uint, byte)> DmNgCK7ZCmd;

	private readonly Dictionary<uint, (Pet, uint, byte)> jdbgCPZZttN;

	private readonly HashSet<(uint, byte, uint)> iiagCG306Da;

	private readonly Dictionary<(int, Pet, uint), Readout> MkigC6aFiMM;

	private readonly Dictionary<(string, int), Readout> ogggCoQqABO;

	private readonly HashSet<(string, int)> C6MgCMlcRbJ;

	private readonly HashSet<int> a0AgCSVdxKq;

	private readonly Dictionary<(uint, byte, uint), int> VkOgCxlb0CZ;

	private readonly HashSet<AttackResInfo> Gl2gCcc9qm1;

	private readonly HashSet<AttackResInfo> vqJgCr12klh;

	private readonly HashSet<AttackResInfo> xBFgC5WDdI6;

	private readonly Dictionary<Pet, (uint, int, byte[])> wBogCLWog25;

	private readonly List<ContinuationEffectNotice> t3CgC8L2Af4;

	private bool Or5gCO4gyWT;

	private int hgsgCDVLCB9;

	[CompilerGenerated]
	private readonly SkillEffectEvidenceTracker QA2gCJ9Ri63;

	private FightSettlementContext? dbmgCdBY10V;

	private CombatCatalog? sTjgCYyKNIA;

	private uint Qk1gC4l4I8c;

	public ContinuationMechanics(CombatModel model)
	{
		mg7gwsyPyhx = model;
		FSVgwTxZ0VL = new Dictionary<(Pet, uint), Cycle>();
		VdHgwA1tdgS = new Dictionary<(Pet, uint), uint>();
		SIWgw1qKjSW = new Dictionary<(Pet, uint), PartialCast>();
		P2PgwfNvDim = new HashSet<Pet>();
		nMegCbQ6ADd = new Dictionary<(Pet, uint), (uint, uint)>();
		DjbgCyvCiiS = new Dictionary<(Pet, uint), (uint, uint)>();
		IbigCgnD89N = new Dictionary<Pet, uint>();
		FUWgCHKpmD1 = new Dictionary<Pet, uint>();
		v3EgC0ndTdd = new Dictionary<uint, byte>();
		olvgCETFpRv = new Dictionary<Pet, int>();
		VjwgCuvnKKZ = new Dictionary<Pet, byte[]>();
		DmNgCK7ZCmd = new Dictionary<uint, (Pet, uint, byte)>();
		jdbgCPZZttN = new Dictionary<uint, (Pet, uint, byte)>();
		iiagCG306Da = new HashSet<(uint, byte, uint)>();
		MkigC6aFiMM = new Dictionary<(int, Pet, uint), Readout>();
		ogggCoQqABO = new Dictionary<(string, int), Readout>();
		C6MgCMlcRbJ = new HashSet<(string, int)>();
		a0AgCSVdxKq = new HashSet<int>();
		VkOgCxlb0CZ = new Dictionary<(uint, byte, uint), int>();
		Gl2gCcc9qm1 = new HashSet<AttackResInfo>();
		vqJgCr12klh = new HashSet<AttackResInfo>();
		xBFgC5WDdI6 = new HashSet<AttackResInfo>();
		wBogCLWog25 = new Dictionary<Pet, (uint, int, byte[])>();
		t3CgC8L2Af4 = new List<ContinuationEffectNotice>();
		QA2gCJ9Ri63 = new SkillEffectEvidenceTracker(mg7gwsyPyhx);
	}

	[SpecialName]
	[CompilerGenerated]
	internal SkillEffectEvidenceTracker BxbgwkQxXTx()
	{
		return QA2gCJ9Ri63;
	}

	internal void LPKgtBuHVyh(uint P_0, uint P_1, byte P_2)
	{
		Pet pet = new Pet(P_1, P_2);
		(Pet, uint) key = (pet, 2797u);
		if (P_0 == Qk1gC4l4I8c && v3EgC0ndTdd.GetValueOrDefault(P_1) == P_2 && olvgCETFpRv.GetValueOrDefault(pet) > 0 && nMegCbQ6ADd.GetValueOrDefault(key).Item1 == P_0)
		{
			FSVgwTxZ0VL[key] = new Cycle(P_0, P_0, 1);
		}
	}

	private bool Cbqgtj10kyl(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != mg7gwsyPyhx.MyUin)
			{
				return P_0 == mg7gwsyPyhx.RivalUin;
			}
			return true;
		}
		return false;
	}

	private SpiritState? gRRgtZ5hfbe(Pet P_0)
	{
		if (Cbqgtj10kyl(P_0.mwPErNYnf7U()))
		{
			return BattleState.Find((P_0.mwPErNYnf7U() == mg7gwsyPyhx.MyUin) ? mg7gwsyPyhx.MySpirits : mg7gwsyPyhx.RivalSpirits, P_0.VBQErkZ1GMD());
		}
		return null;
	}

	private bool spvgtUy0MTh(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any((AttackAffect f) => f.HpVar.HitTimes > 0 || (!f.IsPp && f.HpVar.HpV != 0) || (f.HasAllHp && (P_0.SkillId != 2683 || P_0.SkillType != 5 || this.peugtmudqpZ(f, P_1: true))) || f.BuffVars.Count > 0 || f.ImmunityVars.Count > 0 || f.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0));
		}
		return true;
	}

	private bool peugtmudqpZ(AttackAffect P_0, bool P_1 = false)
	{
		for (int i = 0; i < P_0.AllSpiritsHp.Count; i++)
		{
			if (olvgCETFpRv.TryGetValue(new Pet(P_0.Id, (byte)(i + 1)), out var value) && (P_1 ? (P_0.AllSpiritsHp[i] < value) : (P_0.AllSpiritsHp[i] != value)))
			{
				return true;
			}
		}
		return false;
	}

	private bool kpBgttksG68(AttackResInfo P_0, Pet P_1, bool P_2)
	{
		if (!VjwgCuvnKKZ.TryGetValue(P_1, out var value))
		{
			return false;
		}
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			if (!attackAffect.IsPp || attackAffect.Id != P_1.mwPErNYnf7U() || attackAffect.Index != P_1.VBQErkZ1GMD())
			{
				continue;
			}
			for (int i = 0; i < Math.Min(value.Length, attackAffect.PpVar.Length); i++)
			{
				if (P_2 ? (attackAffect.PpVar[i] < value[i]) : (attackAffect.PpVar[i] > value[i]))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool j26gtwEmxlo(AttackResInfo P_0)
	{
		if (P_0.SkillId == 2106 && CombatModel.t4ggvr3bS3v(P_0))
		{
			if (!kpBgttksG68(P_0, new Pet(P_0.DefenseId, P_0.DefenseIndex), P_2: true) && !kpBgttksG68(P_0, new Pet(P_0.OffenseId, P_0.OffenseIndex), P_2: false))
			{
				if (P_0 != null && P_0.IsHurt && !P_0.IsMiss)
				{
					return JgvgwDsmdNa(P_0);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static bool HIWgtCEv9ZR(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 2106 && P_0.SkillType == 1 && P_0.IsHurt && P_0.Weather == 22 && (P_0.SkillBgFlag == 6 || (P_0.SkillBgFlag == 3 && P_0.AttackAffects.Any((AttackAffect f) => f.Id == P_0.OffenseId && f.Index == P_0.OffenseIndex && f.IsPp && f.PpVar.Length == 4))))
		{
			return P_0.AttackAffects.Any((AttackAffect f) => f.Id == P_0.DefenseId && f.Index == P_0.DefenseIndex && f.IsPp && f.PpVar.Length == 4);
		}
		return false;
	}

	private static bool gHGgthKxA5Q(AttackResInfo P_0)
	{
		if (P_0.SkillType == 1 && P_0.SkillId == 1581 && P_0.MyIntensify == byte.MaxValue && P_0.OtherIntensify == byte.MaxValue && P_0.AttackAffects.Any((AttackAffect f) => !f.IsPp && f.Id == P_0.OffenseId && f.Index == P_0.OffenseIndex))
		{
			return P_0.AttackAffects.Any((AttackAffect f) => !f.IsPp && f.Id == P_0.DefenseId && f.Index == P_0.DefenseIndex);
		}
		return false;
	}

	private static bool iyPgtXMKSiD(ContinuationDefinition P_0)
	{
		ContinuationTimingBasis continuationTimingBasis = P_0.jaHgmhYiKSU();
		return (uint)(continuationTimingBasis - 1) <= 2u;
	}

	private bool r50gtRuHDhE(Cycle P_0, ContinuationDefinition P_1)
	{
		return N28gtQnwnYa(P_0, P_1, Qk1gC4l4I8c);
	}

	private static bool N28gtQnwnYa(Cycle P_0, ContinuationDefinition P_1, uint P_2)
	{
		if (!P_0.Ya7E5LbiSRO() || P_0.kvkE5ujx5JF() >= P_2)
		{
			int? num = P_0.sQQE5DxcMH1();
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				return P_2 >= P_0.DDEE5HcO9vh() + valueOrDefault;
			}
			if (P_1.tMpgm1i34PP() > 0)
			{
				if (!iyPgtXMKSiD(P_1))
				{
					return P_2 - P_0.DDEE5HcO9vh() >= P_1.tMpgm1i34PP();
				}
				if (P_0.DasE5G47ULA() >= P_1.tMpgm1i34PP())
				{
					return P_0.kvkE5ujx5JF() < P_2;
				}
				return false;
			}
			return false;
		}
		return true;
	}

	private bool TK7gtNmqH78(AttackResInfo P_0)
	{
		if (P_0.SkillType == 1 && P_0.OffenseId == mg7gwsyPyhx.MyUin && mg7gwsyPyhx.GetActionRequestTracker().HasMatchingAck(Qk1gC4l4I8c, P_0.OffenseIndex, P_0.SkillId))
		{
			return VkOgCxlb0CZ.GetValueOrDefault((P_0.OffenseId, P_0.OffenseIndex, P_0.SkillId)) == 1;
		}
		return false;
	}

	private bool Y3Ggt2Twnrc(AttackResInfo P_0)
	{
		int num = ((vqJgCr12klh.Contains(P_0) || HIWgtCEv9ZR(P_0) || (P_0.SkillId == 3496 && to6gwLfkXdj(P_0))) ? 1 : (ImplicitContinuationCatalog.HasHit1805(P_0) ? 1 : 0));
		bool flag = (byte)num != 0;
		if (!flag)
		{
			bool flag2 = TK7gtNmqH78(P_0);
			if (flag2)
			{
				bool flag3 = spvgtUy0MTh(P_0) || (P_0.SkillId == 3911 && !P_0.IsMiss && (P_0.AttackAffects.Count == 0 || (P_0.IsHurt && CombatModel.t4ggvr3bS3v(P_0) && P_0.AttackAffects.Any((AttackAffect f) => f.Id == P_0.OffenseId && f.Index == P_0.OffenseIndex && f.PpVar.Length == 4))));
				if (!flag3)
				{
					uint skillId = P_0.SkillId;
					bool flag4 = ((skillId == 1805 || skillId == 1840 || skillId == 2385) ? true : false);
					flag3 = flag4 && QlagtpL8PAN(P_0);
				}
				flag2 = flag3 || (P_0.SkillId == 1426 && P_0.AttackAffects.Count == 0 && !P_0.IsMiss) || j26gtwEmxlo(P_0) || ImplicitContinuationCatalog.HasWeather2684(P_0) || (ContinuationDefinitionCatalog.ApTgtvAYRix.GetValueOrDefault(P_0.SkillId)?.z9wgtccb3MF() ?? false);
			}
			flag = flag2;
		}
		return flag;
	}

	private bool abbgt9aOLJ3(AttackResInfo P_0)
	{
		bool flag = false;
		uint num = 0u;
		if (TK7gtNmqH78(P_0))
		{
			goto IL_0022;
		}
		int num6;
		if (xBFgC5WDdI6.Contains(P_0))
		{
			num6 = 1;
		}
		else
		{
			if (to6gwLfkXdj(P_0) || A0wgwcUC5vr(P_0) || paggwMLHFJu(P_0))
			{
				goto IL_0022;
			}
			num6 = (qRZgt1jw3KE(P_0, Qk1gC4l4I8c) ? 1 : 0);
		}
		goto IL_0026;
		IL_0022:
		num6 = 1;
		goto IL_0026;
		IL_00af:
		if (!flag && !bP3gwylk0io(P_0))
		{
			if (!Sh3gtkqviDJ(P_0.SkillId))
			{
				return false;
			}
			return vqJgCr12klh.Contains(P_0);
		}
		return true;
		IL_00a6:
		int num7;
		flag = (byte)num7 != 0;
		goto IL_00af;
		IL_0026:
		flag = (byte)num6 != 0;
		if (flag)
		{
			goto IL_00af;
		}
		num = P_0.SkillId;
		if (num == 2103)
		{
		}
		else
		{
			if (num != 2106)
			{
				num7 = 0;
				goto IL_00a6;
			}
		}
		num7 = (vqJgCr12klh.Contains(P_0) ? 1 : 0);
		goto IL_00a6;
	}

	private static bool Sh3gtkqviDJ(uint P_0)
	{
		switch (P_0)
		{
		default:
			return false;
		case 2733u:
		case 3038u:
		case 3871u:
		case 3911u:
			return true;
		}
	}

	private static bool QlagtpL8PAN(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillType == 1 && P_0.IsHurt && !P_0.IsMiss)
		{
			List<AttackAffect> attackAffects = P_0.AttackAffects;
			if (attackAffects != null)
			{
				return attackAffects.Count == 0;
			}
		}
		return false;
	}

	private bool e36gtsdlqBB(AttackResInfo P_0)
	{
		(Pet, uint)? tuple = enCgwztMXtA;
		if (tuple.HasValue)
		{
			(Pet, uint) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item1.mwPErNYnf7U() == P_0.OffenseId && valueOrDefault.Item1.VBQErkZ1GMD() == P_0.OffenseIndex && mg7gwsyPyhx.GetActionRequestTracker().HasMatchingAck(Qk1gC4l4I8c, valueOrDefault.Item1.VBQErkZ1GMD(), valueOrDefault.Item2))
			{
				return valueOrDefault.Item2 != P_0.SkillId;
			}
		}
		return false;
	}

	private bool xYBgtT3Q4Ec(AttackResInfo P_0)
	{
		if (!TK7gtNmqH78(P_0))
		{
			return false;
		}
		if (!Y3Ggt2Twnrc(P_0))
		{
			var defender = new Pet(P_0.DefenseId, P_0.DefenseIndex);
			if (P_0.IsHurt && Cbqgtj10kyl(defender.mwPErNYnf7U()) && defender.mwPErNYnf7U() != P_0.OffenseId && P_0.AttackAffects.Any((AttackAffect e) => e.IsPp && e.PpVar.Length == 4 && e.Id == defender.mwPErNYnf7U() && e.Index == defender.VBQErkZ1GMD()))
			{
				if (P_0.SkillId != 1841)
				{
					return kpBgttksG68(P_0, defender, P_2: true);
				}
				return true;
			}
			return false;
		}
		if (!P_0.IsMiss && P_0.AttackAffects.Count != 0)
		{
			return P_0.AttackAffects.Any((AttackAffect e) => !e.HasAllHp || e.HpVar.HitTimes > 0 || e.BuffVars.Count > 0 || e.ImmunityVars.Count > 0 || e.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0) || this.peugtmudqpZ(e));
		}
		return true;
	}

	private static bool p2KgtAmFcKI(AttackResInfo P_0)
	{
		AttackAffect attackAffect = P_0.AttackAffects.FirstOrDefault();
		if (attackAffect != null && attackAffect.IsPp && attackAffect.Id == P_0.OffenseId && attackAffect.Index == P_0.OffenseIndex)
		{
			AttackAffect[] array = P_0.AttackAffects.Where(delegate(AttackAffect e)
			{
				if (e.Id == P_0.DefenseId && e.Index == P_0.DefenseIndex)
				{
					HpVar hpVar = e.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes > 0)
					{
						return hpVar.HpV < 0;
					}
					return false;
				}
				return false;
			}).Take(2).ToArray();
			if (array.Length == 2 && array[0].HpVar.HitTimes == 1)
			{
				return array[0].RestrainType == 0;
			}
			return false;
		}
		return false;
	}

	private bool qRZgt1jw3KE(AttackResInfo P_0, uint P_1)
	{
		if (P_0 != null && P_0.SkillId == 2045 && P_0.SkillType == 1 && P_0.IsHurt && !P_0.IsMiss)
		{
			Cycle valueOrDefault = FSVgwTxZ0VL.GetValueOrDefault((new Pet(P_0.OffenseId, P_0.OffenseIndex), 2045u));
			if ((object)valueOrDefault != null && valueOrDefault.DasE5G47ULA() == 2 && !valueOrDefault.nOKE5cbLWer() && !valueOrDefault.Ya7E5LbiSRO() && valueOrDefault.kvkE5ujx5JF() + 1 == P_1)
			{
				List<AttackAffect> attackAffects = P_0.AttackAffects;
				if (attackAffects != null && attackAffects.Count == 2)
				{
					AttackAffect attackAffect = attackAffects[0];
					AttackAffect attackAffect2 = attackAffects[1];
					if (attackAffect.Id == P_0.DefenseId && attackAffect.Index == P_0.DefenseIndex && attackAffect2.Id == attackAffect.Id && attackAffect2.Index == attackAffect.Index && !attackAffect.IsPp && !attackAffect2.IsPp && !attackAffect.HasAllHp && !attackAffect2.HasAllHp && attackAffect.RestrainType == 0 && (attackAffect2.RestrainType != 0 || (attackAffect2.HpVar.HpLeft > 0 && attackAffect.HpVar.HpV >= -100)))
					{
						HpVar hpVar = attackAffect.HpVar;
						if ((object)hpVar != null && hpVar.HitTimes == 1 && hpVar.HpV < 0 && hpVar.HpLeft > 0)
						{
							hpVar = attackAffect2.HpVar;
							if ((object)hpVar != null && hpVar.HitTimes == 1 && hpVar.HpV < 0)
							{
								return attackAffect2.HpVar.HpLeft < attackAffect.HpVar.HpLeft;
							}
						}
					}
					return false;
				}
			}
		}
		return false;
	}

	private static bool XfggtfwTDCZ(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 2045 && P_0.SkillType == 1 && !P_0.IsMiss && P_0.IsHurt && P_0.AttackAffects.Any(delegate(AttackAffect e)
		{
			if (e.Id == P_0.OffenseId && e.Index == P_0.OffenseIndex)
			{
				HpVar hpVar = e.HpVar;
				if ((object)hpVar != null && hpVar.HitTimes > 0)
				{
					return hpVar.HpV == 100;
				}
				return false;
			}
			return false;
		}) && P_0.AttackAffects.Any((AttackAffect e) => e.Id == P_0.DefenseId && e.Index == P_0.DefenseIndex && e.HpVar.HpV < 0) && P_0.AttackAffects.Any((AttackAffect e) => e.Id == P_0.OffenseId && e.HasAllHp))
		{
			return P_0.AttackAffects.Any((AttackAffect e) => e.Id == P_0.DefenseId && e.HasAllHp);
		}
		return false;
	}

	private static bool H3agtzVyIB7(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillType == 1 && P_0.SkillId == 3496 && P_0.Weather == 0 && !P_0.IsMiss && P_0.OffenseId != P_0.DefenseId && !to6gwLfkXdj(P_0))
		{
			int num = P_0.AttackAffects.FindIndex(delegate(AttackAffect f)
			{
				if (f.Id == P_0.DefenseId && f.Index == P_0.DefenseIndex)
				{
					HpVar hpVar = f.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes > 0)
					{
						return hpVar.HpV <= 0;
					}
					return false;
				}
				return false;
			});
			IEnumerable<AttackAffect> source = from f in P_0.AttackAffects.Take((num < 0) ? P_0.AttackAffects.Count : num)
				where f.Id == P_0.OffenseId && f.Index == P_0.OffenseIndex
				select f;
			if (source.Any(delegate(AttackAffect f)
			{
				HpVar hpVar = f.HpVar;
				return (object)hpVar != null && hpVar.HitTimes > 0 && hpVar.HpV > 0;
			}))
			{
				return source.Any((AttackAffect f) => f.IsPp);
			}
			return false;
		}
		return false;
	}

	private static bool WtRgwbUiFSg(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 2385 && P_0.SkillType == 1 && P_0.IsHurt && !P_0.IsMiss && P_0.Weather == 3 && P_0.SkillBgFlag == 6 && P_0.MyImdebuff == 1)
		{
			return (P_0.MyImbuff & 0x8000) != 0;
		}
		return false;
	}

	private static bool bP3gwylk0io(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 195 && P_0.SkillType == 1 && P_0.IsHurt && P_0.Weather == 18)
		{
			return P_0.SkillBgFlag == 6;
		}
		return false;
	}

	private static bool F05gwgqutVa(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 1818 && P_0.SkillType == 1 && !P_0.IsMiss && P_0.MyProxy == 100 && P_0.AttackAffects.Any((AttackAffect effect) => effect.Id == P_0.OffenseId && effect.Index == P_0.OffenseIndex && effect.ProVars.Pd == 2))
		{
			return P_0.AttackAffects.Any((AttackAffect effect) => effect.Id == P_0.OffenseId && effect.Index == P_0.OffenseIndex && effect.ProVars.Md == 1);
		}
		return false;
	}

	private bool lWbgwH2bin1(AttackResInfo P_0)
	{
		if (P_0.DefenseId == P_0.OffenseId || v3EgC0ndTdd.GetValueOrDefault(P_0.DefenseId) != P_0.DefenseIndex || olvgCETFpRv.GetValueOrDefault(new Pet(P_0.DefenseId, P_0.DefenseIndex)) <= 0)
		{
			return false;
		}
		if (P_0.AttackAffects.Count > 0)
		{
			return P_0.AttackAffects.All(delegate(AttackAffect effect)
			{
				if (effect.Id == P_0.DefenseId && effect.Index == P_0.DefenseIndex && !effect.IsPp)
				{
					HpVar hpVar = effect.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes == 1)
					{
						return hpVar.HpV < 0;
					}
					return false;
				}
				return false;
			});
		}
		if (P_0.IsHurt && !P_0.IsMiss)
		{
			SpiritState spiritState = gRRgtZ5hfbe(new Pet(P_0.DefenseId, P_0.DefenseIndex));
			if (spiritState != null)
			{
				CombatCatalog combatCatalog = sTjgCYyKNIA;
				if (combatCatalog == null)
				{
					return false;
				}
				bool? flag = combatCatalog.Spirit(spiritState.Id)?.Features.Any((int attribute) => (attribute == 9 || attribute == 13 || attribute == 17) ? true : false);
				bool? flag2 = flag;
				return flag2 == true;
			}
		}
		return false;
	}

	private bool Q32gw0uUCM3(AttackResInfo P_0)
	{
		Pet pet = new Pet(P_0.DefenseId, P_0.DefenseIndex);
		if (v3EgC0ndTdd.GetValueOrDefault(pet.mwPErNYnf7U()) == pet.VBQErkZ1GMD() && olvgCETFpRv.TryGetValue(pet, out var value) && value > 0)
		{
			SpiritState spiritState = gRRgtZ5hfbe(pet);
			if (spiritState != null && spiritState.MaxHp > 0)
			{
				int num = spiritState.MaxHp - value;
				if (num >= 0)
				{
					return num < 5;
				}
				return false;
			}
		}
		return false;
	}

	private static bool Bo9gwENiKF2(AttackResInfo P_0)
	{
		return P_0.AttackAffects.Any(delegate(AttackAffect affect)
		{
			bool flag = !affect.IsPp && affect.Id == P_0.DefenseId && affect.Index == P_0.DefenseIndex && affect.HpVar.HitTimes > 0;
			if (flag)
			{
				bool flag2;
				if (P_0.SkillId != 2733)
				{
					short hpV = affect.HpVar.HpV;
					flag2 = hpV >= -120 && hpV <= -50 && affect.HpVar.HpV % 10 == 0;
				}
				else
				{
					short hpV2 = affect.HpVar.HpV;
					bool flag3 = ((hpV2 == -90 || hpV2 == -60 || hpV2 == -30) ? true : false);
					flag2 = flag3;
				}
				flag = flag2;
			}
			return flag;
		});
	}

	private static bool U8Sgwu0csxY(AttackResInfo P_0, AttackAffect P_1)
	{
		if (P_1.Id == P_0.OffenseId && P_1.Index == P_0.OffenseIndex && !P_1.HasAllHp && P_1.BuffVars.Count == 0)
		{
			return P_1.ImmunityVars.Count == 0;
		}
		return false;
	}

	private static bool VregwKgZGLw(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 3405 && P_0.SkillType == 5 && P_0.IsHurt && !P_0.IsMiss && P_0.Weather == 0 && P_0.SkillBgFlag == 0)
		{
			return P_0.AttackAffects.All(delegate(AttackAffect effect)
			{
				if (U8Sgwu0csxY(P_0, effect) && effect.ProVars == new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0))
				{
					HpVar hpVar;
					if (effect.IsPp)
					{
						hpVar = effect.HpVar;
						if ((object)hpVar != null && hpVar.HitTimes == 0)
						{
							return hpVar.HpV == 0;
						}
						return false;
					}
					hpVar = effect.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes == 1)
					{
						short hpV = hpVar.HpV;
						if (hpV >= 1)
						{
							return hpV <= 5;
						}
					}
					return false;
				}
				return false;
			});
		}
		return false;
	}

	private static bool jZPgwPVnXO9(AttackResInfo P_0, IEnumerable<AttackResInfo> P_1)
	{
		if (P_0 != null && P_0.SkillId == 3813 && P_0.SkillType == 5 && P_0.Weather == 0 && P_0.SkillBgFlag == 0)
		{
			List<AttackAffect> attackAffects = P_0.AttackAffects;
			if (attackAffects != null && attackAffects.Count == 1)
			{
				AttackAffect attackAffect = P_0.AttackAffects[0];
				if (attackAffect != null && !attackAffect.IsPp)
				{
					HpVar hpVar = attackAffect.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes == 0 && hpVar.HpV == 0 && U8Sgwu0csxY(P_0, attackAffect) && attackAffect.ProVars == new SpiritProps(0, 0, 0, 0, -1, 0, 0, 0))
					{
						return P_1.Any((AttackResInfo head) => head.OffenseId == P_0.OffenseId && head.OffenseIndex == P_0.OffenseIndex && Ye2gwGnkdGw(head));
					}
				}
			}
		}
		return false;
	}

	private static bool Ye2gwGnkdGw(AttackResInfo P_0)
	{
		if (P_0.SkillType == 1 && P_0.SkillId != 3813)
		{
			return P_0.AttackAffects.Any((AttackAffect effect) => effect.Id == P_0.OffenseId && effect.Index == P_0.OffenseIndex && effect.ProVars.Ve == 1);
		}
		return false;
	}

	private static bool Jtbgw67rBK0(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 3676)
		{
			byte skillType = P_0.SkillType;
			if ((skillType == 1 || skillType == 5) && P_0.IsHurt && !P_0.IsMiss && P_0.Weather == 21 && P_0.SkillBgFlag == 6)
			{
				return true;
			}
		}
		return false;
	}

	private static bool F2SgwoKQOhX(AttackResInfo P_0, Cycle? cycle, uint P_2)
	{
		if (P_0 != null && P_0.SkillId == 2997 && P_0.SkillType == 1 && P_0.IsHurt && !P_0.IsMiss && P_0.Weather == 4 && P_0.SkillBgFlag == 6)
		{
			if (P_0.AttackAffects.Any((AttackAffect f) => f.Id == P_0.OffenseId && f.Index == P_0.OffenseIndex && f.ProVars.Pa == -1))
			{
				return true;
			}
			if ((object)cycle != null && cycle.DasE5G47ULA() == 2 && !cycle.nOKE5cbLWer() && cycle.kvkE5ujx5JF() + 1 == P_2)
			{
				return P_0.AttackAffects.Any(delegate(AttackAffect f)
				{
					if (f.Id == P_0.DefenseId && f.Index == P_0.DefenseIndex)
					{
						HpVar hpVar = f.HpVar;
						if ((object)hpVar != null && hpVar.HitTimes > 0)
						{
							return hpVar.HpV < 0;
						}
						return false;
					}
					return false;
				});
			}
			return false;
		}
		return false;
	}

	private bool paggwMLHFJu(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 3676 && P_0.SkillType == 1 && P_0.IsHurt)
		{
			SpiritState spiritState = gRRgtZ5hfbe(new Pet(P_0.OffenseId, P_0.OffenseIndex));
			if (spiritState != null && spiritState.Id == 3308 && spiritState.TalentId == 107 && spiritState.TalentLevel > 0 && ((IEnumerable<ushort>)spiritState.SkillIds).Contains((ushort)3673))
			{
				if (P_0.AttackAffects.Count == 2)
				{
					AttackAffect attackAffect = P_0.AttackAffects[0];
					if (attackAffect != null && !attackAffect.IsPp && !attackAffect.HasAllHp)
					{
						HpVar hpVar = attackAffect.HpVar;
						if ((object)hpVar != null && hpVar.HitTimes == 1 && hpVar.HpV < 0 && attackAffect.Id == P_0.DefenseId && attackAffect.Index == P_0.DefenseIndex)
						{
							List<AttackAffect> attackAffects = P_0.AttackAffects;
							AttackAffect attackAffect2 = attackAffects[attackAffects.Count - 1];
							if (attackAffect2 != null && !attackAffect2.IsPp && !attackAffect2.HasAllHp)
							{
								hpVar = attackAffect2.HpVar;
								if ((object)hpVar != null && hpVar.HitTimes == 1)
								{
									short hpV = hpVar.HpV;
									if (hpV >= 1 && hpV <= 3 && attackAffect2.Id == P_0.OffenseId && attackAffect2.Index == P_0.OffenseIndex)
									{
										return attackAffect2.HpVar.HpLeft < spiritState.MaxHp;
									}
								}
							}
						}
					}
				}
				return false;
			}
		}
		return false;
	}

	private static bool sFegwSDgtHn(AttackResInfo P_0, IEnumerable<AttackResInfo> P_1)
	{
		if (P_0 != null && P_0.SkillId == 3676 && P_0.SkillType == 1 && P_0.IsHurt && P_0.AttackAffects.Any(delegate(AttackAffect e)
		{
			if (e.Id != P_0.OffenseId || e.Index != P_0.OffenseIndex || !e.IsPp)
			{
				if (e.Id == P_0.DefenseId && e.Index == P_0.DefenseIndex)
				{
					HpVar hpVar = e.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes > 0)
					{
						return hpVar.HpV <= 0;
					}
					return false;
				}
				return false;
			}
			return true;
		}))
		{
			return P_1.TakeWhile((AttackResInfo h) => h != P_0).Any(delegate(AttackResInfo h)
			{
				return h.OffenseId == P_0.OffenseId && h.OffenseIndex == P_0.OffenseIndex && h != null && h.SkillId == 3673 && h.SkillType == 1 && !h.IsMiss && (ImplicitContinuationCatalog.HasRecovery3673(h) || (h != null && h.Weather == 22 && h.SkillBgFlag == 6 && P_0 != null && P_0.Weather == 22 && P_0.SkillBgFlag == 3 && h.AttackAffects.Any(delegate(AttackAffect e)
				{
					if (e.Id == h.OffenseId && e.Index == h.OffenseIndex)
					{
						HpVar hpVar = e.HpVar;
						if ((object)hpVar != null && hpVar.HitTimes > 0)
						{
							return hpVar.HpV > 0;
						}
						return false;
					}
					return false;
				}) && P_0.AttackAffects.Any((AttackAffect e) => e.Id == P_0.OffenseId && e.Index == P_0.OffenseIndex && e.IsPp)));
			});
		}
		return false;
	}

	private static bool SsLgwxp4gQU(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 2103 && P_0.SkillType == 1 && P_0.Weather == 0 && P_0.IsHurt)
		{
			List<AttackAffect> attackAffects = P_0.AttackAffects;
			if (attackAffects != null && attackAffects.Count == 2)
			{
				AttackAffect attackAffect = attackAffects[0];
				AttackAffect attackAffect2 = attackAffects[1];
				if (attackAffect.Id == P_0.DefenseId && attackAffect.Index == P_0.DefenseIndex && attackAffect2.Id == P_0.OffenseId && attackAffect2.Index == P_0.OffenseIndex && attackAffect.Id != attackAffect2.Id)
				{
					HpVar hpVar = attackAffect.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes > 0 && hpVar.HpV <= 0)
					{
						hpVar = attackAffect2.HpVar;
						if ((object)hpVar != null && hpVar.HitTimes > 0)
						{
							return hpVar.HpV > 0;
						}
						return false;
					}
				}
			}
		}
		return false;
	}

	private bool A0wgwcUC5vr(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 2103 && P_0.SkillType == 1 && P_0.IsHurt)
		{
			var attackerState = gRRgtZ5hfbe(new Pet(P_0.OffenseId, P_0.OffenseIndex));
			if (attackerState != null && attackerState.MaxHp > 0 && !P_0.AttackAffects.Any((AttackAffect e) => e.Id != P_0.OffenseId || e.Index != P_0.OffenseIndex || e.IsPp))
			{
				return P_0.AttackAffects.Any(delegate(AttackAffect e)
				{
					HpVar hpVar = e.HpVar;
					return (object)hpVar != null && hpVar.HitTimes > 0 && hpVar.HpV > 0 && ((P_0 != null && P_0.Weather == 22 && P_0.SkillBgFlag == 6) || e.HpVar.HpV == attackerState.MaxHp * 2 / 5 || e.HpVar.HpV == attackerState.MaxHp / 4);
				});
			}
		}
		return false;
	}

	private bool MDGgwr43373(AttackResInfo P_0, IEnumerable<AttackResInfo> P_1)
	{
		if (P_0 != null && P_0.SkillId == 2106 && P_0.SkillType == 1 && P_0.IsHurt)
		{
			var attacker = new Pet(P_0.OffenseId, P_0.OffenseIndex);
			if (!HIWgtCEv9ZR(P_0))
			{
				if (VjwgCuvnKKZ.TryGetValue(attacker, out var previousPp))
				{
					SpiritState spiritState = gRRgtZ5hfbe(attacker);
					if (spiritState != null)
					{
						var skillSlot = Array.IndexOf(spiritState.SkillIds, (ushort)P_0.SkillId);
						if (skillSlot < 0 || previousPp[skillSlot] == 0 || !P_0.AttackAffects.Any((AttackAffect e) => e.Id == attacker.mwPErNYnf7U() && e.Index == attacker.VBQErkZ1GMD() && e.IsPp && e.PpVar.Length == 4 && e.PpVar[skillSlot] + 1 == previousPp[skillSlot]))
						{
							return false;
						}
						return P_1.Any((AttackResInfo h) => h != null && h.SkillId == 2103 && h.SkillType == 1 && h.OffenseId == attacker.mwPErNYnf7U() && h.OffenseIndex == attacker.VBQErkZ1GMD() && h.AttackAffects.All((AttackAffect e) => e.Id == attacker.mwPErNYnf7U() && e.Index == attacker.VBQErkZ1GMD()) && h.AttackAffects.Any((AttackAffect e) => e.HpVar.HpV > 0) && h.AttackAffects.Any((AttackAffect e) => e.IsPp && e.PpVar.Length == 4 && e.PpVar[skillSlot] == previousPp[skillSlot]));
					}
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private bool xLJgw55ge4l(AttackResInfo P_0, IEnumerable<AttackResInfo> P_1)
	{
		if (P_0 == null || P_0.SkillId != 2103 || P_0.SkillType != 1 || !P_0.IsHurt || !P_0.AttackAffects.Any((AttackAffect e) => e.HpVar.HpV > 0) || P_0.AttackAffects.Any((AttackAffect e) => e.Id != P_0.OffenseId || e.Index != P_0.OffenseIndex || e.IsPp))
		{
			return false;
		}
		var attacker = new Pet(P_0.OffenseId, P_0.OffenseIndex);
		Pet key = new Pet(P_0.DefenseId, P_0.DefenseIndex);
		if (v3EgC0ndTdd.GetValueOrDefault(attacker.mwPErNYnf7U()) != attacker.VBQErkZ1GMD() || v3EgC0ndTdd.GetValueOrDefault(key.mwPErNYnf7U()) != key.VBQErkZ1GMD() || !VjwgCuvnKKZ.TryGetValue(key, out var previousPp))
		{
			return false;
		}
		AttackResInfo attackResInfo = P_1.FirstOrDefault((AttackResInfo h) => h.OffenseId == attacker.mwPErNYnf7U() && h.OffenseIndex == attacker.VBQErkZ1GMD() && h.SkillType == 1);
		if (attackResInfo != null && attackResInfo.SkillId == 2106 && attackResInfo.Weather == 0)
		{
			List<AttackAffect> attackAffects = attackResInfo.AttackAffects;
			if (attackAffects != null && attackAffects.Count == 1)
			{
				var firstEffect = attackAffects[0];
				if (firstEffect.IsPp && firstEffect.Id == key.mwPErNYnf7U() && firstEffect.Index == key.VBQErkZ1GMD() && firstEffect.PpVar.Length == 4)
				{
					return Enumerable.Range(0, 4).Count((int i) => firstEffect.PpVar[i] > 0 && previousPp[i] - firstEffect.PpVar[i] == 1) >= 2;
				}
			}
		}
		return false;
	}

	private static bool to6gwLfkXdj(AttackResInfo P_0)
	{
		bool flag = P_0.SkillType == 1;
		if (flag)
		{
			int num = ((HIWgtCEv9ZR(P_0) || (P_0.SkillId == 2628 && P_0.AttackAffects.Any((AttackAffect f) => f.Id == P_0.OffenseId && f.Index == P_0.OffenseIndex && f.ProVars.Md > 0))) ? 1 : ((P_0 != null && P_0.SkillId == 2322 && P_0.IsHurt && P_0.Weather == 5 && P_0.SkillBgFlag == 6 && P_0.AttackAffects.Any((AttackAffect e) => e.Id == P_0.DefenseId && e.Index == P_0.DefenseIndex && e.HasAllHp)) ? 1 : 0));
			bool flag2 = (byte)num != 0;
			if (!flag2)
			{
				bool flag3 = !P_0.IsMiss;
				if (flag3)
				{
					bool flag4;
					switch (P_0.SkillId)
					{
					default:
						flag4 = false;
						break;
					case 3805u:
						flag4 = HfNgw8kJu8k(P_0);
						break;
					case 3768u:
						flag4 = TwinIceMechanics.M27HeyomTyr(P_0);
						break;
					case 3913u:
						flag4 = PandoraMechanics.RneHHjin4Cy(P_0, P_0.OffenseIndex);
						break;
					case 3813u:
						flag4 = P_0.AttackAffects.Any((AttackAffect f) => f.IsPp && f.Id == P_0.DefenseId && f.Index == P_0.DefenseIndex);
						break;
					case 3496u:
						flag4 = P_0.AttackAffects.Any((AttackAffect f) => f.Id == P_0.DefenseId && f.Index == P_0.DefenseIndex && f.IsPp) || (P_0 != null && P_0.Weather == 2 && P_0.SkillBgFlag == 3);
						break;
					case 3491u:
						flag4 = P_0 != null && P_0.IsHurt && P_0.Weather == 16 && P_0.SkillBgFlag == 3;
						break;
					case 3676u:
						flag4 = P_0.AttackAffects.Any((AttackAffect e) => e.Id == P_0.DefenseId && e.Index == P_0.DefenseIndex && e.BuffVars.Any((BuffInfo b) => b.Id == 11 && b.BuffType == 1));
						break;
					case 3700u:
						flag4 = p2KgtAmFcKI(P_0);
						break;
					case 2385u:
						flag4 = WtRgwbUiFSg(P_0);
						break;
					case 2856u:
						flag4 = P_0.IsHurt && P_0.AttackAffects.Any((AttackAffect f) => f.IsPp && f.Id == P_0.DefenseId && f.Index == P_0.DefenseIndex);
						break;
					case 3268u:
						flag4 = P_0.MyImbuff == 32768 && P_0.AttackAffects.Any(delegate(AttackAffect f)
						{
							if (f.Id == P_0.OffenseId && f.Index == P_0.OffenseIndex)
							{
								HpVar hpVar = f.HpVar;
								if ((object)hpVar != null && hpVar.HitTimes > 0)
								{
									return hpVar.HpV > 0;
								}
								return false;
							}
							return false;
						}) && !P_0.AttackAffects.Any(delegate(AttackAffect f)
						{
							if (f.Id == P_0.DefenseId && f.Index == P_0.DefenseIndex)
							{
								HpVar hpVar = f.HpVar;
								if ((object)hpVar == null || hpVar.HitTimes <= 0)
								{
									return false;
								}
								return hpVar.HpV < 0;
							}
							return false;
						});
						break;
					case 2997u:
						flag4 = ImplicitContinuationCatalog.HasGuard2997(P_0, primary: false);
						break;
					case 2103u:
					{
						int num2 = ((P_0 != null && P_0.Weather == 22 && P_0.SkillBgFlag == 6) ? (P_0.AttackAffects.Any(delegate(AttackAffect f)
						{
							if (f.Id == P_0.OffenseId && f.Index == P_0.OffenseIndex)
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
						flag4 = (byte)num2 != 0;
						break;
					}
					case 2045u:
						flag4 = P_0.AttackAffects.Any((AttackAffect e) => e.Id == P_0.DefenseId && e.Index == P_0.DefenseIndex && e.BuffVars.Any((BuffInfo b) => b.Id == 8 && b.BuffType == 1));
						break;
					case 1818u:
						flag4 = F05gwgqutVa(P_0);
						break;
					}
					flag3 = flag4;
				}
				flag2 = flag3;
			}
			flag = flag2;
		}
		return flag;
	}

	private static bool HfNgw8kJu8k(AttackResInfo P_0)
	{
		int num = P_0.AttackAffects.FindIndex(delegate(AttackAffect f)
		{
			if (f.Id == P_0.DefenseId && f.Index == P_0.DefenseIndex)
			{
				HpVar hpVar = f.HpVar;
				if ((object)hpVar != null && hpVar.HitTimes > 0)
				{
					return hpVar.HpV < 0;
				}
				return false;
			}
			return false;
		});
		if (num <= 0)
		{
			return false;
		}
		IEnumerable<AttackAffect> source = P_0.AttackAffects.Take(num);
		if (source.Any(delegate(AttackAffect f)
		{
			if (f.Id == P_0.OffenseId && f.Index == P_0.OffenseIndex)
			{
				HpVar hpVar = f.HpVar;
				if ((object)hpVar != null && hpVar.HitTimes == 1)
				{
					return hpVar.HpV == 50;
				}
				return false;
			}
			return false;
		}))
		{
			return source.Any((AttackAffect f) => (f.Id == P_0.OffenseId && f.Index == P_0.OffenseIndex && f.ProVars.Ve < 0) || (f.Id == P_0.DefenseId && f.Index == P_0.DefenseIndex && f.ProVars.Ve > 0));
		}
		return false;
	}

	private bool swxgwO93Pgl(AttackResInfo P_0, IEnumerable<AttackResInfo> P_1)
	{
		if (P_0 != null && P_0.SkillId == 3409 && P_0.SkillType == 1 && !P_0.IsMiss && P_0.IsHurt && P_0.Weather == 7 && P_0.SkillBgFlag == 2)
		{
			List<AttackAffect> attackAffects = P_0.AttackAffects;
			if (attackAffects != null && attackAffects.Count == 0)
			{
				var attacker = new Pet(P_0.OffenseId, P_0.OffenseIndex);
				Cycle valueOrDefault = FSVgwTxZ0VL.GetValueOrDefault((attacker, 3633u));
				if ((object)valueOrDefault != null && valueOrDefault.DasE5G47ULA() == 1)
				{
					if (!valueOrDefault.rUmE5YrV6FY())
					{
						return false;
					}
					if (!valueOrDefault.Ya7E5LbiSRO())
					{
						if (valueOrDefault.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c)
						{
							return P_1.Any(delegate(AttackResInfo tail)
							{
								if (tail.OffenseId == attacker.mwPErNYnf7U() && tail.OffenseIndex == attacker.VBQErkZ1GMD() && tail != null && tail.SkillId == 3633 && tail.SkillType == 1 && tail.IsHurt && !tail.IsMiss && tail.Weather == 0)
								{
									List<AttackAffect> attackAffects2 = tail.AttackAffects;
									if (attackAffects2 != null && attackAffects2.Count == 1 && tail.MyProxy == P_0.MyProxy && tail.MyProxy > 0 && !this.abbgt9aOLJ3(tail) && !this.JgvgwDsmdNa(tail))
									{
										AttackAffect attackAffect = tail.AttackAffects[0];
										if (attackAffect != null && !attackAffect.IsPp)
										{
											HpVar hpVar = attackAffect.HpVar;
											if ((object)hpVar != null && hpVar.HitTimes == 1 && hpVar.HpV < 0 && attackAffect.Id == tail.DefenseId)
											{
												return attackAffect.Index == tail.DefenseIndex;
											}
										}
									}
								}
								return false;
							});
						}
						return false;
					}
				}
				return false;
			}
		}
		return false;
	}

	private bool JgvgwDsmdNa(AttackResInfo P_0)
	{
		ContinuationDefinition valueOrDefault = ContinuationDefinitionCatalog.ApTgtvAYRix.GetValueOrDefault(P_0.SkillId);
		if ((object)valueOrDefault != null && valueOrDefault.V0mgtb5Vjgi())
		{
			return false;
		}
		var attacker = new Pet(P_0.OffenseId, P_0.OffenseIndex);
		SpiritState spiritState = gRRgtZ5hfbe(attacker);
		var skillSlot = ((spiritState != null) ? Array.FindIndex(spiritState.SkillIds, (ushort id) => id == P_0.SkillId) : (-1));
		if (P_0.SkillType == 1 && P_0.MyUsePp == 0 && skillSlot >= 0 && VjwgCuvnKKZ.TryGetValue(attacker, out var previousPp))
		{
			return P_0.AttackAffects.Any((AttackAffect f) => f.Id == attacker.mwPErNYnf7U() && f.Index == attacker.VBQErkZ1GMD() && f.IsPp && skillSlot < f.PpVar.Length && f.PpVar[skillSlot] < previousPp[skillSlot]);
		}
		return false;
	}

	private bool IQSgwJt8c7w(AttackResInfo P_0, Pet P_1, Cycle P_2, ContinuationDefinition P_3, uint P_4)
	{
		if (P_0.SkillType == 1 && P_1.mwPErNYnf7U() == mg7gwsyPyhx.MyUin && P_2.kvkE5ujx5JF() + 1 == P_4 && !mg7gwsyPyhx.GetActionRequestTracker().HasMatchingRequestOrAck(P_4, P_1.VBQErkZ1GMD(), P_0.SkillId) && !to6gwLfkXdj(P_0))
		{
			var spirit = gRRgtZ5hfbe(P_1);
			if (spirit != null && spirit.PpKnown)
			{
				var nextPhase = P_2.DasE5G47ULA() + 1;
				if (!P_3.EU7gtLS1yyi().Any(delegate(ContinuationRefund r)
				{
					ContinuationRefundScope continuationRefundScope = r.H22gmofafPs();
					bool flag = ((continuationRefundScope == ContinuationRefundScope.Self || continuationRefundScope == ContinuationRefundScope.OwnSkill) ? true : false);
					if (!flag || nextPhase < r.ePVgmxeYF2b())
					{
						return false;
					}
					return r.D5wgm5jvvHW() == 0 || nextPhase <= r.D5wgm5jvvHW();
				}))
				{
					return false;
				}
				var skillSlot = Array.IndexOf(spirit.SkillIds, (ushort)P_0.SkillId);
				if (skillSlot >= 0 && spirit.Pps[skillSlot] > 0)
				{
					return P_0.AttackAffects.Any((AttackAffect f) => f.IsPp && f.Id == P_1.mwPErNYnf7U() && f.Index == P_1.VBQErkZ1GMD() && skillSlot < f.PpVar.Length && f.PpVar[skillSlot] > spirit.Pps[skillSlot]);
				}
				return false;
			}
		}
		return false;
	}

	private ContinuationRefund? xRggwdjAD5a(AttackResInfo P_0, ContinuationDefinition P_1, Cycle P_2)
	{
		Pet pet = new Pet(P_0.OffenseId, P_0.OffenseIndex);
		int num = ((P_2.kvkE5ujx5JF() == Qk1gC4l4I8c) ? P_2.SRFE5MUEqtm() : ((!iyPgtXMKSiD(P_1)) ? ((int)(Qk1gC4l4I8c - P_2.DDEE5HcO9vh() + 1)) : (P_2.DasE5G47ULA() + 1)));
		(Pet, uint, byte) valueOrDefault = DmNgCK7ZCmd.GetValueOrDefault(pet.mwPErNYnf7U());
		(Pet, uint, byte) valueOrDefault2 = jdbgCPZZttN.GetValueOrDefault(pet.mwPErNYnf7U());
		uint num2 = ((valueOrDefault.Item1 == pet && valueOrDefault.Item3 == 1) ? valueOrDefault.Item2 : 0u);
		uint num3 = ((valueOrDefault2.Item1 == pet && valueOrDefault2.Item3 == 1) ? valueOrDefault2.Item2 : 0u);
		ContinuationRefund[] array = P_1.EU7gtLS1yyi();
		foreach (ContinuationRefund continuationRefund in array)
		{
			if (num < continuationRefund.ePVgmxeYF2b() || (continuationRefund.D5wgm5jvvHW() > 0 && num > continuationRefund.D5wgm5jvvHW()))
			{
				continue;
			}
			foreach (AttackAffect item in P_0.AttackAffects.Where((AttackAffect f) => f.IsPp))
			{
				Pet pet2 = new Pet(item.Id, item.Index);
				SpiritState spiritState = gRRgtZ5hfbe(pet2);
				if (spiritState == null || !VjwgCuvnKKZ.TryGetValue(pet2, out var value))
				{
					continue;
				}
				for (int num4 = 0; num4 < Math.Min(4, Math.Min(value.Length, item.PpVar.Length)); num4++)
				{
					uint num5 = spiritState.SkillIds[num4];
					if (num5 == 0 || item.PpVar[num4] <= value[num4])
					{
						continue;
					}
					bool flag = pet2 == pet;
					bool flag2 = pet2.mwPErNYnf7U() == pet.mwPErNYnf7U() && pet2.VBQErkZ1GMD() != pet.VBQErkZ1GMD() && olvgCETFpRv.GetValueOrDefault(pet2) > 0;
					bool flag3;
					bool flag5;
					bool flag6;
					switch (continuationRefund.H22gmofafPs())
					{
					case ContinuationRefundScope.Self:
						flag3 = flag;
						break;
					case ContinuationRefundScope.OtherSkill:
					{
						int num18 = (flag ? ((num5 != P_0.SkillId) ? 1 : 0) : 0);
						flag3 = (byte)num18 != 0;
						break;
					}
					case ContinuationRefundScope.Specific:
					{
						int num11 = (flag ? ((num5 == continuationRefund.T7AgmO5mldj()) ? 1 : 0) : 0);
						flag3 = (byte)num11 != 0;
						break;
					}
					case ContinuationRefundScope.CurrentPower:
					{
						int num8 = (flag ? ((num5 == num2) ? 1 : 0) : 0);
						bool flag4 = (byte)num8 != 0;
						if (flag4)
						{
							flag5 = num5 - 204 <= 1;
							flag4 = !flag5;
						}
						flag6 = flag4;
						if (!flag6)
						{
							goto IL_07a6;
						}
						int? num9 = sTjgCYyKNIA?.Skill(num5)?.DamageType;
						int? num10 = num9;
						if (num10.HasValue)
						{
							int valueOrDefault3 = num10.GetValueOrDefault();
							if ((uint)(valueOrDefault3 - 1) <= 1u)
							{
								flag5 = true;
								goto IL_07a0;
							}
						}
						flag5 = false;
						goto IL_07a0;
					}
					case ContinuationRefundScope.SelfMiss:
					{
						int num21 = (flag ? (P_0.IsMiss ? 1 : 0) : 0);
						flag3 = (byte)num21 != 0;
						break;
					}
					case ContinuationRefundScope.ElectricBench:
					{
						int num12;
						if (flag2)
						{
							CombatCatalog combatCatalog = sTjgCYyKNIA;
							if (combatCatalog != null)
							{
								bool? flag7 = combatCatalog.Spirit(spiritState.Id)?.Features.Contains(7);
								bool? flag8 = flag7;
								num12 = ((flag8 == true) ? 1 : 0);
							}
							else
							{
								num12 = 0;
							}
						}
						else
						{
							num12 = 0;
						}
						flag3 = (byte)num12 != 0;
						break;
					}
					default:
						flag3 = false;
						break;
					case ContinuationRefundScope.FirstSlot:
					{
						int num17 = ((flag && num4 == 0) ? 1 : 0);
						flag3 = (byte)num17 != 0;
						break;
					}
					case ContinuationRefundScope.OwnSkill:
					{
						int num23 = (flag ? ((num5 == P_0.SkillId) ? 1 : 0) : 0);
						flag3 = (byte)num23 != 0;
						break;
					}
					case ContinuationRefundScope.CurrentAction:
					{
						int num16 = ((flag && num5 == num2) ? ((num2 != P_0.SkillId) ? 1 : 0) : 0);
						flag3 = (byte)num16 != 0;
						break;
					}
					case ContinuationRefundScope.EitherActive:
					{
						int num22 = (flag ? 1 : ((pet2.mwPErNYnf7U() == P_0.DefenseId && pet2.VBQErkZ1GMD() == P_0.DefenseIndex) ? ((v3EgC0ndTdd.GetValueOrDefault(pet2.mwPErNYnf7U()) == pet2.VBQErkZ1GMD()) ? 1 : 0) : 0));
						flag3 = (byte)num22 != 0;
						break;
					}
					case ContinuationRefundScope.CurrentOrPrevious:
					{
						int num13 = ((flag && value[num4] > 0) ? ((num5 == num2) ? 1 : ((num5 == num3) ? 1 : 0)) : 0);
						flag3 = (byte)num13 != 0;
						break;
					}
					case ContinuationRefundScope.OwnSkillMiss:
					{
						int num7 = ((flag && P_0.IsMiss) ? ((num5 == P_0.SkillId) ? 1 : 0) : 0);
						flag3 = (byte)num7 != 0;
						break;
					}
					case ContinuationRefundScope.HighestPriority:
					{
						int num15 = ((flag && num5 != P_0.SkillId) ? ((mNlgwYyYHYd(spiritState) == num4) ? 1 : 0) : 0);
						flag3 = (byte)num15 != 0;
						break;
					}
					case ContinuationRefundScope.LightPeacockBench:
					{
						int num20;
						if (!flag2)
						{
							num20 = 0;
						}
						else
						{
							object obj = sTjgCYyKNIA?.Spirit(spiritState.Id)?.Name;
							num20 = (((string)obj == "光明孔雀女王") ? 1 : 0);
						}
						flag3 = (byte)num20 != 0;
						break;
					}
					case ContinuationRefundScope.ExceptSkill:
					{
						int num14 = (flag ? ((num5 != continuationRefund.T7AgmO5mldj()) ? 1 : 0) : 0);
						flag3 = (byte)num14 != 0;
						break;
					}
					case ContinuationRefundScope.PreviousExceptFlight:
					{
						int num19 = ((flag && num5 == num3) ? ((num5 != P_0.SkillId) ? 1 : 0) : 0);
						flag6 = (byte)num19 != 0;
						if (flag6)
						{
							bool flag4 = ((num5 == 1565 || num5 == 2483) ? true : false);
							flag6 = !flag4;
						}
						flag3 = flag6;
						break;
					}
					case ContinuationRefundScope.SameBloodlineBench:
						{
							int num6 = ((flag2 && spiritState.TalentId > 0) ? ((spiritState.TalentId == gRRgtZ5hfbe(pet)?.TalentId) ? 1 : 0) : 0);
							flag3 = (byte)num6 != 0;
							break;
						}
						IL_07a6:
						flag3 = flag6;
						break;
						IL_07a0:
						flag6 = flag5;
						goto IL_07a6;
					}
					if (flag3)
					{
						return continuationRefund;
					}
				}
			}
		}
		return null;
	}

	private int mNlgwYyYHYd(SpiritState P_0)
	{
		if (sTjgCYyKNIA == null || P_0.SkillIds.Any((ushort id) => id != 0 && this.sTjgCYyKNIA.Skill(id) == null))
		{
			return -1;
		}
		return (from i in Enumerable.Range(0, 4)
			where P_0.SkillIds[i] != 0
			orderby this.sTjgCYyKNIA.Skill(P_0.SkillIds[i]).Speed descending
			select i).DefaultIfEmpty(-1).First();
	}

	private bool ocMgw4Er2Ny(AttackResInfo P_0)
	{
		if (Gl2gCcc9qm1.Contains(P_0) || e36gtsdlqBB(P_0) || H3agtzVyIB7(P_0) || SsLgwxp4gQU(P_0) || (XfggtfwTDCZ(P_0) && !TK7gtNmqH78(P_0)))
		{
			return false;
		}
		Pet pet = new Pet(P_0.OffenseId, P_0.OffenseIndex);
		if (P_0.SkillType != 1 || (!spvgtUy0MTh(P_0) && !gHGgthKxA5Q(P_0) && !Y3Ggt2Twnrc(P_0)) || (CombatModel.t4ggvr3bS3v(P_0) && !P_0.IsMiss && !Y3Ggt2Twnrc(P_0)) || v3EgC0ndTdd.GetValueOrDefault(pet.mwPErNYnf7U()) != pet.VBQErkZ1GMD() || olvgCETFpRv.GetValueOrDefault(pet) <= 0)
		{
			return false;
		}
		if (FSVgwTxZ0VL.TryGetValue((pet, P_0.SkillId), out var value) && ContinuationDefinitionCatalog.ApTgtvAYRix.TryGetValue(P_0.SkillId, out var value2))
		{
			if (r50gtRuHDhE(value, value2) || !IQSgwJt8c7w(P_0, pet, value, value2, Qk1gC4l4I8c))
			{
				if (!abbgt9aOLJ3(P_0) && !JgvgwDsmdNa(P_0))
				{
					return r50gtRuHDhE(value, value2);
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private bool ggigweEKRyF(AttackResInfo P_0, IEnumerable<AttackResInfo> P_1)
	{
		if (P_0 != null && P_0.SkillId == 2038 && P_0.SkillType == 1 && P_0.IsHurt && !P_0.IsMiss)
		{
			List<AttackAffect> attackAffects = P_0.AttackAffects;
			if (attackAffects != null && attackAffects.Count == 1 && (P_0.OtherImbuff & 0x8000) != 0)
			{
				SpiritState spiritState = gRRgtZ5hfbe(new Pet(P_0.OffenseId, P_0.OffenseIndex));
				if (spiritState != null && spiritState.Id == 2560)
				{
					AttackAffect attackAffect = P_0.AttackAffects[0];
					if (attackAffect.IsPp && attackAffect.Id == P_0.OffenseId && attackAffect.Index == P_0.OffenseIndex && attackAffect.PpVar.Length == 4 && attackAffect.PpVar.Any((byte value) => value > 0))
					{
						return P_1.Any(delegate(AttackResInfo hit)
						{
							return hit != null && hit.SkillId == 2041 && hit.SkillType == 1 && hit.IsHurt && hit.OffenseId == P_0.OffenseId && hit.OffenseIndex == P_0.OffenseIndex && hit.DefenseId == P_0.DefenseId && hit.DefenseIndex == P_0.DefenseIndex && hit.AttackAffects.Any((AttackAffect e) => e.Id == hit.DefenseId && e.Index == hit.DefenseIndex && e.HpVar.HpV < 0) && hit.AttackAffects.Any((AttackAffect e) => e.Id == hit.OffenseId && e.Index == hit.OffenseIndex && e.HpVar.HpV > 0);
						});
					}
					return false;
				}
			}
		}
		return false;
	}

	private int? pjMgwiQ23Ys(AttackResInfo P_0, AttackResInfo[] P_1, Pet P_2, Cycle? prior, bool P_4, bool P_5)
	{
		if (!(P_0.SkillId != 2041 || (object)prior == null || P_4 || prior.kvkE5ujx5JF() + 1 != Qk1gC4l4I8c || !xBFgC5WDdI6.Contains(P_0) || P_5) && !TK7gtNmqH78(P_0) && !to6gwLfkXdj(P_0) && VjwgCuvnKKZ.TryGetValue(P_2, out var value))
		{
			SpiritState spiritState = gRRgtZ5hfbe(P_2);
			if (spiritState != null)
			{
				int num = spiritState.QCogiQBbtDU(P_0.SkillId);
				if (num >= 0 && num < value.Length)
				{
					if (P_1.Skip(Array.IndexOf(P_1, P_0)).SelectMany((AttackResInfo a) => a.AttackAffects).Any((AttackAffect e) => e.IsPp && e.Id == P_2.mwPErNYnf7U() && e.Index == P_2.VBQErkZ1GMD()))
					{
						return null;
					}
					return value[num];
				}
				return null;
			}
		}
		return null;
	}

	private bool G82gwFVDul3(AttackResInfo P_0, AttackResInfo[] P_1, Pet P_2, Cycle P_3)
	{
		if (P_0.SkillId == 2041)
		{
			int? num = P_3.VxdE5BPuYoK();
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				if (P_3.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c)
				{
					CombatSkill combatSkill = sTjgCYyKNIA?.Skill(P_0.SkillId);
					if (combatSkill != null && combatSkill.PpMax > 0 && valueOrDefault > 0 && valueOrDefault - 1 + 5 >= combatSkill.PpMax)
					{
						SpiritState spiritState = gRRgtZ5hfbe(P_2);
						if (spiritState != null)
						{
							int num2 = spiritState.QCogiQBbtDU(P_0.SkillId);
							if (num2 < 0)
							{
								return false;
							}
							foreach (AttackResInfo item in P_1.TakeWhile((AttackResInfo a) => a != P_0))
							{
								foreach (AttackAffect attackAffect in item.AttackAffects)
								{
									if (!attackAffect.IsPp || attackAffect.Id != P_2.mwPErNYnf7U() || attackAffect.Index != P_2.VBQErkZ1GMD() || attackAffect.PpVar.Length <= num2)
									{
										continue;
									}
									if (item.SkillId == 2039 && item.OffenseId == P_2.mwPErNYnf7U() && item.OffenseIndex == P_2.VBQErkZ1GMD())
									{
										return attackAffect.PpVar[num2] == combatSkill.PpMax;
									}
									return false;
								}
							}
							return false;
						}
					}
				}
			}
		}
		return false;
	}

	private static int? dFfgw7OqBo2(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			AttackAffect[] array = P_0.AttackAffects.Where(delegate(AttackAffect e)
			{
				if (e.Id == P_0.DefenseId && e.Index == P_0.DefenseIndex)
				{
					HpVar hpVar = e.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes > 0)
					{
						return hpVar.HpV < 0;
					}
					return false;
				}
				return false;
			}).Take(2).ToArray();
			if (array.Length != 1)
			{
				return null;
			}
			return -array[0].HpVar.HpV;
		}
		return null;
	}

	private void OUugwnWc2pa(AttackResInfo[] P_0)
	{
		foreach (var action in P_0.Where(a => a != null && a.SkillId == 2041 && a.SkillType == 1 && a.IsHurt))
		{
			var pet = new Pet(action.OffenseId, action.OffenseIndex);
			SpiritState spiritState = gRRgtZ5hfbe(pet);
			if (spiritState == null || spiritState.Id != 2560)
			{
				continue;
			}
			if (wBogCLWog25.TryGetValue(pet, out var previous) && previous.Item1 + 1 == Qk1gC4l4I8c && P_0 != null && P_0.Length == 3)
			{
				AttackResInfo attackResInfo = P_0[0];
				AttackResInfo p_ = P_0[1];
				AttackResInfo attackResInfo2 = P_0[2];
				if (attackResInfo2 == action && attackResInfo != null && attackResInfo.SkillId == 3490 && attackResInfo.SkillType == 1 && attackResInfo.DefenseId == pet.mwPErNYnf7U() && attackResInfo.DefenseIndex == pet.VBQErkZ1GMD() && ggigweEKRyF(p_, new SingleItemListAdapter<AttackResInfo>(action)) && v3EgC0ndTdd.GetValueOrDefault(pet.mwPErNYnf7U()) == pet.VBQErkZ1GMD())
				{
					int skillSlot = Array.IndexOf(spiritState.SkillIds, (ushort)2038);
					if (skillSlot >= 0 && attackResInfo.AttackAffects.Any(delegate(AttackAffect e)
					{
						return e.IsPp && e.Id == pet.mwPErNYnf7U() && e.Index == pet.VBQErkZ1GMD() && e.PpVar.Length == 4 && previous.Item3[previous.Item2] >= 3 && previous.Item3[skillSlot] >= 3 && previous.Item3[previous.Item2] - e.PpVar[previous.Item2] == 3 && previous.Item3[skillSlot] - e.PpVar[skillSlot] == 3 && Enumerable.Range(0, 4).Any((int i) => i != previous.Item2 && i != skillSlot && e.PpVar[i] > 0 && previous.Item3[i] - e.PpVar[i] == 2);
					}))
					{
						FSVgwTxZ0VL[(pet, 2041u)] = new Cycle(previous.Item1, previous.Item1, 1);
					}
				}
			}
			int num = Array.IndexOf(spiritState.SkillIds, (ushort)2041);
			if (num >= 0)
			{
				FightSettlementContext fightSettlementContext = dbmgCdBY10V;
				if (fightSettlementContext != null && fightSettlementContext.ghFgUQqgkFF() && P_0.Length == 1 && VjwgCuvnKKZ.TryGetValue(pet, out var value) && action.AttackAffects.Any(delegate(AttackAffect e)
				{
					if (e.Id == action.DefenseId && e.Index == action.DefenseIndex)
					{
						HpVar hpVar = e.HpVar;
						if ((object)hpVar != null && hpVar.HpV < 0)
						{
							return hpVar.HpLeft == 0;
						}
						return false;
					}
					return false;
				}))
				{
					wBogCLWog25[pet] = (Qk1gC4l4I8c, num, value);
				}
			}
		}
	}

	private bool O5ngwaDXfju(AttackResInfo P_0, AttackResInfo[] P_1, FightResult P_2)
	{
		if (P_0 != null)
		{
			uint skillId = P_0.SkillId;
			if ((skillId == 2041 || skillId == 2322 || skillId == 3676) && P_0.SkillType == 1 && P_0.IsHurt)
			{
				CombatResultInfo combatResInfo = P_2.CombatResInfo;
				if (combatResInfo != null && combatResInfo.Finished == 0)
				{
					FightSettlementContext fightSettlementContext = dbmgCdBY10V;
					if ((fightSettlementContext == null || !fightSettlementContext.ghFgUQqgkFF()) && P_0.OffenseId != P_0.DefenseId && ((P_0.MyImbuff & 0x8000) != 0 || ImplicitContinuationCatalog.HasGuardMask(P_0.MyImbuff)) && !BxbgwkQxXTx().tt9gCjyVH0G(P_0) && (P_0.OffenseId != mg7gwsyPyhx.MyUin || !mg7gwsyPyhx.GetActionRequestTracker().HasDifferentAck(Qk1gC4l4I8c, P_0.OffenseIndex, P_0.SkillId)))
					{
						Pet pet = new Pet(P_0.OffenseId, P_0.OffenseIndex);
						SpiritState spiritState = gRRgtZ5hfbe(pet);
						if (spiritState == null || spiritState.Died || spiritState.Buffs.Any(delegate(BuffInfo b)
						{
							byte id = b.Id;
							if ((uint)id > 4u)
							{
								if (id != 8 && id != 11)
								{
									goto IL_003b;
								}
							}
							else if ((uint)(id - 1) > 1u && id != 4)
							{
								goto IL_003b;
							}
							return true;
							IL_003b:
							return false;
						}) || !VjwgCuvnKKZ.TryGetValue(pet, out byte[] value))
						{
							return false;
						}
						int num = Array.IndexOf(spiritState.SkillIds, (ushort)P_0.SkillId);
						if (num < 0 || num >= value.Length || value[num] == 0 || P_1.Any(delegate(AttackResInfo h)
						{
							if (h != P_0 && h.OffenseId == P_0.OffenseId)
							{
								byte skillType = h.SkillType;
								if (skillType >= 1)
								{
									return skillType <= 4;
								}
								return false;
							}
							return false;
						}))
						{
							return false;
						}
						if (!P_0.AttackAffects.Any((AttackAffect e) => e.Id == P_0.DefenseId && e.Index == P_0.DefenseIndex && e.HpVar.HitTimes > 0))
						{
							if (P_0.IsMiss)
							{
								return P_0.AttackAffects.Any(delegate(AttackAffect e)
								{
									if (e.Id == P_0.OffenseId && e.Index == P_0.OffenseIndex)
									{
										HpVar hpVar = e.HpVar;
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
						return true;
					}
				}
				return false;
			}
		}
		return false;
	}

	public void Reset()
	{
		BxbgwkQxXTx().diVgClcaT9f();
		DjbgCyvCiiS.Clear();
		nMegCbQ6ADd.Clear();
		FSVgwTxZ0VL.Clear();
		VdHgwA1tdgS.Clear();
		SIWgw1qKjSW.Clear();
		P2PgwfNvDim.Clear();
		enCgwztMXtA = null;
		IbigCgnD89N.Clear();
		FUWgCHKpmD1.Clear();
		v3EgC0ndTdd.Clear();
		olvgCETFpRv.Clear();
		VjwgCuvnKKZ.Clear();
		DmNgCK7ZCmd.Clear();
		jdbgCPZZttN.Clear();
		iiagCG306Da.Clear();
		MkigC6aFiMM.Clear();
		ogggCoQqABO.Clear();
		C6MgCMlcRbJ.Clear();
		a0AgCSVdxKq.Clear();
		VkOgCxlb0CZ.Clear();
		Gl2gCcc9qm1.Clear();
		vqJgCr12klh.Clear();
		xBFgC5WDdI6.Clear();
		t3CgC8L2Af4.Clear();
		Or5gCO4gyWT = false;
		hgsgCDVLCB9 = 0;
		Qk1gC4l4I8c = 0u;
		dbmgCdBY10V = null;
	}

	public void Begin()
	{
		(uint, List<SpiritState>, int)[] array = new(uint, List<SpiritState>, int)[2]
		{
			(mg7gwsyPyhx.MyUin, mg7gwsyPyhx.MySpirits, mg7gwsyPyhx.MyActiveIndex),
			(mg7gwsyPyhx.RivalUin, mg7gwsyPyhx.RivalSpirits, mg7gwsyPyhx.RivalActiveIndex)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (num, list, num2) = array[i];
			v3EgC0ndTdd[num] = (byte)num2;
			foreach (SpiritState item in list)
			{
				Pet key = new Pet(num, (byte)item.Index);
				olvgCETFpRv[key] = item.Hp;
				if (item.PpKnown)
				{
					VjwgCuvnKKZ[key] = (byte[])item.Pps.Clone();
				}
			}
		}
	}

	private void pdmgw3Bl55x(Pet pet, bool P_1 = false)
	{
		wBogCLWog25.Remove(pet);
		P2PgwfNvDim.Remove(pet);
		RemovePetEntries(SIWgw1qKjSW, pet);
		RemovePetEntries(VdHgwA1tdgS, pet);
		if (enCgwztMXtA is { } pending && pending.Item1 == pet)
			enCgwztMXtA = null;
		RemovePetEntries(nMegCbQ6ADd, pet);
		RemovePetEntries(DjbgCyvCiiS, pet);
		foreach (var key in FSVgwTxZ0VL.Keys.Where(key => key.Item1 == pet &&
			(P_1 || ContinuationDefinitionCatalog.ApTgtvAYRix.GetValueOrDefault(key.Item2)?.p9dgtHlCEYR() != true)).ToArray())
			FSVgwTxZ0VL.Remove(key);
		IbigCgnD89N.Remove(pet);
		FUWgCHKpmD1.Remove(pet);
		if (pet.mwPErNYnf7U() == mg7gwsyPyhx.MyUin)
			mg7gwsyPyhx.GetActionRequestTracker().ClearForPet(pet.VBQErkZ1GMD());
	}

	private static void RemovePetEntries<T>(Dictionary<(Pet, uint), T> entries, Pet pet)
	{
		foreach (var key in entries.Keys.Where(key => key.Item1 == pet).ToArray())
			entries.Remove(key);
	}

	private void wNcgwVLZVSZ(uint owner, byte index)
	{
		var incoming = new Pet(owner, index);
		if (!Cbqgtj10kyl(owner) || index is < 1 or > 6 || gRRgtZ5hfbe(incoming) == null)
			return;
		byte previous = v3EgC0ndTdd.GetValueOrDefault(owner);
		if (previous == index)
			return;
		pdmgw3Bl55x(new Pet(owner, previous));
		v3EgC0ndTdd[owner] = index;
		FUWgCHKpmD1[incoming] = Qk1gC4l4I8c;
	}

	private bool BougwlhmBld(uint P_0, byte P_1, uint P_2)
	{
		byte valueOrDefault = v3EgC0ndTdd.GetValueOrDefault(P_0);
		if (P_1 != P_2 && valueOrDefault != P_1 && valueOrDefault != P_2 && iiagCG306Da.Contains((P_0, P_1, P_2)))
		{
			return false;
		}
		iiagCG306Da.Add((P_0, P_1, P_2));
		return true;
	}

	public void OnReplace(ReplaceSpirit c)
	{
		if (v3EgC0ndTdd.TryGetValue(c.Id, out var value) && value != c.NewIndex && gRRgtZ5hfbe(new Pet(c.Id, c.NewIndex)) != null)
		{
			BxbgwkQxXTx().IfPgCvXkXV3(c.Id);
		}
		iiagCG306Da.Add((c.Id, c.OldIndex, c.NewIndex));
		wNcgwVLZVSZ(c.Id, c.NewIndex);
	}

	private void AifgwIVOv2Q(Pet P_0, int P_1, int P_2, object P_3, AttackResInfo? cause = null, bool P_5 = false)
	{
		if (!Cbqgtj10kyl(P_0.mwPErNYnf7U()))
		{
			return;
		}
		if (P_1 == 0)
		{
			FightSettlementContext fightSettlementContext = dbmgCdBY10V;
			if (fightSettlementContext != null && fightSettlementContext.zd7gUWanvpd(P_3, P_0.VBQErkZ1GMD(), P_5))
			{
				return;
			}
		}
		if (P_1 == 0 && olvgCETFpRv.GetValueOrDefault(P_0) > 0 && v3EgC0ndTdd.GetValueOrDefault(P_0.mwPErNYnf7U()) == P_0.VBQErkZ1GMD())
		{
			Cycle valueOrDefault = FSVgwTxZ0VL.GetValueOrDefault((P_0, 2797u));
			if ((object)valueOrDefault != null && !valueOrDefault.nOKE5cbLWer() && Qk1gC4l4I8c - valueOrDefault.DDEE5HcO9vh() < 4)
			{
				t3CgC8L2Af4.Add(new ContinuationEffectNotice(Qk1gC4l4I8c, P_2, P_0.mwPErNYnf7U(), P_0.VBQErkZ1GMD(), 2797u, (int)(Qk1gC4l4I8c - valueOrDefault.DDEE5HcO9vh() + 1), Permanent: false, IsGuard: false, IsExpiry: false, OnDeath: true, BroadcastContinuationKind.ContinuousSkill));
			}
			if (IbigCgnD89N.TryGetValue(P_0, out var value) && Qk1gC4l4I8c - value < 6 && cause != null && rffgwWRyMZB(cause, P_0))
			{
				t3CgC8L2Af4.Add(new ContinuationEffectNotice(Qk1gC4l4I8c, P_2, P_0.mwPErNYnf7U(), P_0.VBQErkZ1GMD(), 3263u, 1, Permanent: false, IsGuard: false, IsExpiry: false, OnDeath: true));
			}
		}
		olvgCETFpRv[P_0] = P_1;
		if (P_1 == 0)
		{
			pdmgw3Bl55x(P_0, P_1: true);
		}
	}

	private static bool rffgwWRyMZB(AttackResInfo action, Pet target)
	{
		if (action.SkillType is not (1 or 5) || action.OffenseId == target.mwPErNYnf7U() ||
			action.DefenseId != target.mwPErNYnf7U() || action.DefenseIndex != target.VBQErkZ1GMD())
			return false;
		var source = action.AttackAffects.Where(affect => affect.Id == action.OffenseId && affect.Index == action.OffenseIndex);
		return source.Any(affect => affect.ProVars.Pa != 0) && source.Any(affect => affect.ProVars.Ma != 0);
	}

	private void pWCgwqgfPMO(BuffAffect buff, int order)
	{
		for (BuffAffect? current = buff; current != null; current = current.Other)
		{
			if (current.HpVar.HitTimes > 0 || current.HpVar.HpLeft > 0)
				AifgwIVOv2Q(new Pet(current.Id, current.Index), current.HpVar.HpLeft, order, current);
		}
	}

	internal void zIxgwvC2J93(uint nextRound)
	{
		if (dbmgCdBY10V?.ghFgUQqgkFF() != true || nextRound != Qk1gC4l4I8c + 1)
			return;

		foreach (var (key, cycle) in FSVgwTxZ0VL.ToArray())
		{
			uint lastRound = cycle.kvkE5ujx5JF();
			if (lastRound >= Qk1gC4l4I8c || cycle.Ya7E5LbiSRO() ||
				!ContinuationDefinitionCatalog.ApTgtvAYRix.TryGetValue(key.Item2, out var definition))
				continue;
			if (N28gtQnwnYa(cycle, definition, Qk1gC4l4I8c) &&
				!(lastRound + 1 == Qk1gC4l4I8c && key.Item2 is 2856 or 2997 or 3268))
				continue;

			var shifted = cycle.zjZErz08mu1();
			shifted.iPJE50YWkX3(cycle.DDEE5HcO9vh() + 1);
			shifted.uMgE5Kig3V2(lastRound + 1);
			FSVgwTxZ0VL[key] = shifted;
		}
		dbmgCdBY10V = null;
	}

	private void AdvanceRound(uint round)
	{
		hgsgCDVLCB9 = 0;
		if (Or5gCO4gyWT && Qk1gC4l4I8c + 1 == round &&
			mg7gwsyPyhx.Result is { Finished: 0 } previousResult &&
			!CombatBar.From(previousResult.CanCombat).CanAttack && !mg7gwsyPyhx.Bar.CanAttack &&
			mg7gwsyPyhx.MyActive is { Died: false } active && active.Buffs.Any(buff => buff.Id == 11))
			hgsgCDVLCB9 = active.Index;

		zIxgwvC2J93(round);
		jdbgCPZZttN.Clear();
		if (Qk1gC4l4I8c != 0 && round > Qk1gC4l4I8c + 1)
		{
			FSVgwTxZ0VL.Clear();
			IbigCgnD89N.Clear();
			P2PgwfNvDim.Clear();
		}
		else
		{
			foreach (var (owner, action) in DmNgCK7ZCmd)
				jdbgCPZZttN[owner] = action;
		}

		Qk1gC4l4I8c = round;
		DmNgCK7ZCmd.Clear();
		ogggCoQqABO.Clear();
		C6MgCMlcRbJ.Clear();
		enCgwztMXtA = null;
		SIWgw1qKjSW.Clear();
		foreach (var (key, _) in VdHgwA1tdgS.Where(entry => round - entry.Value > 1).ToArray())
			VdHgwA1tdgS.Remove(key);
		Or5gCO4gyWT = false;
	}


	public void ObserveRound(FightResult result, CombatCatalog? catalog = null, Func<AttackResInfo, int, bool>? isTimedContinuation = null, Func<AttackResInfo, int, bool>? isTimedStart = null, Func<AttackResInfo, int?>? qiYunLength = null)
	{
		if (result.Round < Qk1gC4l4I8c || result.Round < mg7gwsyPyhx.Round)
		{
			return;
		}
		sTjgCYyKNIA = catalog ?? sTjgCYyKNIA;
		if (v3EgC0ndTdd.Count == 0)
		{
			Begin();
		}
		if (Qk1gC4l4I8c != result.Round)
			AdvanceRound(result.Round);
		dbmgCdBY10V = result.wi2gqyHa9Yj;
		MkigC6aFiMM.Clear();
		t3CgC8L2Af4.Clear();
		a0AgCSVdxKq.Clear();
		int num3 = 0;
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		List<(AttackResInfo, int)> list = null;
		AttackResInfo[] array4 = result.Blocks.Select((FightBlock fightBlock) => fightBlock.Value).OfType<AttackResInfo>().ToArray();
		OUugwnWc2pa(array4);
		CombatResultInfo combatResInfo = result.CombatResInfo;
		bool flag = combatResInfo != null && combatResInfo.Finished != 0;
		bool flag2 = flag && array4.FirstOrDefault(delegate(AttackResInfo a)
		{
			byte skillType = a.SkillType;
			return skillType >= 1 && skillType <= 4;
		})?.SkillType == 4;
		Or5gCO4gyWT |= result.CombatResInfo != null;
		Gl2gCcc9qm1.Clear();
		vqJgCr12klh.Clear();
		xBFgC5WDdI6.Clear();
		VkOgCxlb0CZ.Clear();
		foreach (AttackResInfo item4 in array4.Where((AttackResInfo a) => a.SkillType == 1))
		{
			(uint, byte, uint) key2 = (item4.OffenseId, item4.OffenseIndex, item4.SkillId);
			VkOgCxlb0CZ[key2] = VkOgCxlb0CZ.GetValueOrDefault(key2) + 1;
			if (item4.SkillId == 2856 && spvgtUy0MTh(item4))
			{
				(Pet, uint) key3 = (new Pet(item4.OffenseId, item4.OffenseIndex), 2856u);
				if (CUCgwZYBtHF(FSVgwTxZ0VL.GetValueOrDefault(key3)))
				{
					FSVgwTxZ0VL.Remove(key3);
				}
			}
		}
		int num4 = 0;
		List<AttackAffect> list2 = null;
		for (; num4 < array4.Length; num4++)
		{
			AttackResInfo attackResInfo = array4[num4];
			if (!ggigweEKRyF(attackResInfo, array4.Skip(num4 + 1)) && !MDGgwr43373(attackResInfo, array4.Skip(num4 + 1)) && !xLJgw55ge4l(attackResInfo, array4.Skip(num4 + 1)))
			{
				if (isTimedContinuation != null && isTimedContinuation(attackResInfo, num4 + 1))
				{
					Gl2gCcc9qm1.Add(attackResInfo);
				}
			}
			else
			{
				vqJgCr12klh.Add(attackResInfo);
			}
			if (O5ngwaDXfju(attackResInfo, array4, result))
			{
				xBFgC5WDdI6.Add(attackResInfo);
			}
			if (attackResInfo != null && attackResInfo.SkillType == 1 && attackResInfo.SkillId == 1426 && attackResInfo.IsHurt && !attackResInfo.IsMiss)
			{
				list2 = attackResInfo.AttackAffects;
				if (list2 != null && list2.Count == 0 && isTimedStart != null && isTimedStart(attackResInfo, num4 + 1))
				{
					goto IL_062c;
				}
			}
			if (!swxgwO93Pgl(attackResInfo, array4.Skip(num4 + 1)))
			{
				continue;
			}
			goto IL_062c;
			IL_062c:
			vqJgCr12klh.Add(attackResInfo);
		}
		int num5 = ((mg7gwsyPyhx.State.WeatherEndRound > Qk1gC4l4I8c) ? mg7gwsyPyhx.State.WeatherId : 0);
		for (int num6 = 0; num6 < array4.Length; num6++)
		{
			var action = array4[num6];
			if (xYBgtT3Q4Ec(action) && !array4.Take(num6).Any((AttackResInfo prev) => prev.SkillType == 2 && prev.OffenseId == action.OffenseId))
			{
				FightSettlementContext fightSettlementContext = dbmgCdBY10V;
				if (fightSettlementContext == null || fightSettlementContext.xrRgUqoOviR(num6 + 1, action.OffenseId, action.OffenseIndex, action.SkillId))
				{
					enCgwztMXtA = (new Pet(action.OffenseId, action.OffenseIndex), action.SkillId);
					break;
				}
			}
		}
		KeyValuePair<(Pet, uint), PartialCast>[] array5 = SIWgw1qKjSW.ToArray();
		(Pet, uint) key4;
		for (int num7 = 0; num7 < array5.Length; num7++)
		{
			KeyValuePair<(Pet, uint), PartialCast> keyValuePair = array5[num7];
			KeyValuePair<(Pet, uint), PartialCast> keyValuePair2 = keyValuePair;
			KeyValuePair<(Pet, uint), PartialCast> keyValuePair3 = keyValuePair2;
			keyValuePair3.Deconstruct(out key4, out var value);
			(Pet, uint) tuple = key4;
			PartialCast partialCast = value;
			if (e36gtsdlqBB(partialCast.Head) && !(FSVgwTxZ0VL.GetValueOrDefault(tuple) != partialCast.N8nELnK2MjG()) && v3EgC0ndTdd.GetValueOrDefault(tuple.Item1.mwPErNYnf7U()) == tuple.Item1.VBQErkZ1GMD() && olvgCETFpRv.GetValueOrDefault(tuple.Item1) > 0)
			{
				int num8 = partialCast.N8nELnK2MjG().DasE5G47ULA() + 1;
				Dictionary<(Pet, uint), Cycle> fSVgwTxZ0VL = FSVgwTxZ0VL;
				(Pet, uint) key5 = tuple;
				Cycle cycle = partialCast.N8nELnK2MjG().zjZErz08mu1();
				cycle.uMgE5Kig3V2(Qk1gC4l4I8c);
				cycle.YgBE56BIEUm(num8);
				cycle.LJGE5SG7hx9(num8);
				fSVgwTxZ0VL[key5] = cycle;
				ogggCoQqABO[partialCast.Receipt] = new Readout(num8, P_1: true, P_2: false);
				List<ContinuationEffectNotice> list3 = t3CgC8L2Af4;
				ContinuationEffectNotice continuationEffectNotice = new ContinuationEffectNotice(Qk1gC4l4I8c, 0, tuple.Item1.mwPErNYnf7U(), tuple.Item1.VBQErkZ1GMD(), tuple.Item2, num8, Permanent: false, IsGuard: false, IsExpiry: false, OnDeath: false, BroadcastContinuationKind.ContinuousSkill);
				continuationEffectNotice.Mpag2Hfmiqd(partialCast.Head);
				list3.Add(continuationEffectNotice);
				SIWgw1qKjSW.Remove(tuple);
			}
		}
		Cycle value2 = null;
		ContinuationDefinition value3 = null;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		byte b = 0;
		bool flag7 = false;
		(Pet, uint)? tuple2 = null;
		Pet pet = default(Pet);
		uint num9 = 0u;
		bool flag8 = false;
		byte value4 = 0;
		bool flag9 = false;
		ContinuationDefinition value5 = null;
		(Pet, uint) tuple3 = default((Pet, uint));
		Cycle value6 = null;
		(Pet, uint, byte) value7 = default((Pet, uint, byte));
		bool flag10 = false;
		bool flag11 = false;
		int num10 = 0;
		uint value8 = 0u;
		bool flag12 = false;
		bool flag13 = false;
		bool flag14 = false;
		bool flag15 = false;
		Pet? pet2 = null;
		(uint, uint) tuple4 = default((uint, uint));
		bool flag16 = false;
		SpiritState spiritState = null;
		bool flag17 = false;
		bool flag18 = false;
		bool flag19 = false;
		uint key6 = 0u;
		bool flag20 = false;
		(uint, uint) value9 = default((uint, uint));
		bool flag21 = false;
		ContinuationRefund continuationRefund = null;
		bool flag22 = false;
		bool flag23 = false;
		bool flag24 = false;
		bool flag25 = false;
		bool flag26 = false;
		bool flag27 = false;
		bool flag28 = false;
		bool flag29 = false;
		bool flag30 = false;
		bool P_ = false;
		bool flag31 = false;
		bool flag32 = false;
		Readout value10 = default(Readout);
		bool flag33 = false;
		bool flag34 = false;
		int? num11 = null;
		int num12 = 0;
		int num13 = 0;
		bool flag35 = false;
		uint? num14 = null;
		(Pet, uint) tuple5 = default((Pet, uint));
		Pet pet3 = default(Pet);
		AttackResInfo[] array6 = null;
		(Pet, uint, byte) value11 = default((Pet, uint, byte));
		int num15 = 0;
		ContinuationEffectNotice continuationEffectNotice2 = null;
		bool? flag36 = null;
		bool flag37 = false;
		Cycle value12 = null;
		Readout readout = default(Readout);
		foreach (FightBlock block in result.Blocks)
		{
			AttackResInfo? currentAction = null;
			Pet currentPet = default;
			int num16;
			string text;
			int valueOrDefault;
			bool flag43;
			bool flag44;
			bool flag46;
			if (!(block.Value is BuffAffect p_))
			{
				object value13 = block.Value;
				currentAction = value13 as AttackResInfo;
				if (currentAction == null)
				{
					continue;
				}
				num3++;
				FightSettlementContext fightSettlementContext2 = dbmgCdBY10V;
				if (fightSettlementContext2 != null && fightSettlementContext2.B8VgUVEvgv7(num3))
				{
					continue;
				}
				num16 = num5;
				if (currentAction.Weather != 0)
				{
					num5 = currentAction.Weather;
				}
				currentPet = new Pet(currentAction.OffenseId, currentAction.OffenseIndex);
				if (!Cbqgtj10kyl(currentPet.mwPErNYnf7U()) || (currentAction.SkillType == 2 && (!BougwlhmBld(currentPet.mwPErNYnf7U(), currentPet.VBQErkZ1GMD(), currentAction.SkillId) || mg7gwsyPyhx.pgCgvcQMYPb(currentAction, currentPet.mwPErNYnf7U(), v3EgC0ndTdd.GetValueOrDefault(currentPet.mwPErNYnf7U())) != currentAction.SkillId)))
				{
					continue;
				}
				text = JsonSerializer.Serialize(currentAction);
				valueOrDefault = dictionary.GetValueOrDefault(text);
				dictionary[text] = valueOrDefault + 1;
				if (C6MgCMlcRbJ.Contains((text, valueOrDefault)) && Ye2gwGnkdGw(currentAction))
				{
					(list ?? (list = new List<(AttackResInfo, int)>())).Add((currentAction, num3));
				}
				if (!ogggCoQqABO.TryGetValue((text, valueOrDefault), out var value14))
				{
					flag43 = jZPgwPVnXO9(currentAction, array4.Take(num3 - 1));
					if (!flag43 && !CraneResonanceMechanics.GJbghMV18fA(currentAction) && !VregwKgZGLw(currentAction))
					{
						if (currentAction != null && currentAction.SkillId == 3496 && currentAction.SkillType == 5 && !currentAction.IsMiss)
						{
							list2 = currentAction.AttackAffects;
							if (list2 != null && list2.Count == 0)
							{
								goto IL_589b;
							}
						}
						if (currentAction != null && currentAction.SkillId == 3599 && currentAction.SkillType == 5 && !currentAction.IsMiss)
						{
							list2 = currentAction.AttackAffects;
							if (list2 != null && list2.Count == 0)
							{
								goto IL_589b;
							}
						}
						int num17 = ((v3EgC0ndTdd.GetValueOrDefault(currentPet.mwPErNYnf7U()) == currentPet.VBQErkZ1GMD() && olvgCETFpRv.GetValueOrDefault(currentPet) > 0) ? 1 : 0);
						flag44 = (byte)num17 != 0;
						if (flag44)
						{
							flag36 = DawnGuardMechanics.McDgRmMJH3j(currentAction, sTjgCYyKNIA);
							if (flag36.HasValue)
							{
								flag37 = flag36 == true;
								if (FSVgwTxZ0VL.TryGetValue((currentPet, 2106u), out value12))
								{
									Dictionary<(Pet, uint), Cycle> fSVgwTxZ0VL2 = FSVgwTxZ0VL;
									(Pet, uint) key7 = (currentPet, 2106u);
									Cycle cycle2 = value12.zjZErz08mu1();
									cycle2.zJkE5qTCFfs(!flag37);
									fSVgwTxZ0VL2[key7] = cycle2;
								}
							}
						}
						combatResInfo = result.CombatResInfo;
						int num18 = ((combatResInfo != null && combatResInfo.Finished == 0) ? 1 : 0);
						flag46 = (byte)num18 != 0;
						int num19;
						if (!(flag46 && flag44) || !Sh3gtkqviDJ(currentAction.SkillId) || !QlagtpL8PAN(currentAction) || !Cbqgtj10kyl(currentAction.DefenseId) || currentAction.DefenseId == currentPet.mwPErNYnf7U() || v3EgC0ndTdd.GetValueOrDefault(currentAction.DefenseId) != currentAction.DefenseIndex || olvgCETFpRv.GetValueOrDefault(new Pet(currentAction.DefenseId, currentAction.DefenseIndex)) <= 0 || DmNgCK7ZCmd.ContainsKey(currentPet.mwPErNYnf7U()) || array4.Count(delegate(AttackResInfo x)
						{
							if (x.OffenseId == currentPet.mwPErNYnf7U())
							{
								byte skillType = x.SkillType;
								if (skillType >= 1)
								{
									return skillType <= 4;
								}
								return false;
							}
							return false;
						}) != 1)
						{
							num19 = 0;
						}
						else if (!FSVgwTxZ0VL.TryGetValue((currentPet, currentAction.SkillId), out value2) || value2.kvkE5ujx5JF() + 1 < Qk1gC4l4I8c || !ContinuationDefinitionCatalog.ApTgtvAYRix.TryGetValue(currentAction.SkillId, out value3) || r50gtRuHDhE(value2, value3))
						{
							num19 = ((currentAction.SkillId != 3038) ? 1 : ((num16 != 10 && FUWgCHKpmD1.TryGetValue(currentPet, out var value15) && value15 + 1 >= Qk1gC4l4I8c && currentAction != null && currentAction.Weather == 0 && currentAction.SkillBgFlag == 0 && currentAction.MyImdebuff == 0) ? (((currentAction.MyImbuff & currentAction.OtherImbuff & 0x8000) != 0) ? 1 : 0) : 0));
						}
						else
						{
							num19 = 0;
						}
						flag3 = (byte)num19 != 0;
						if (flag3)
						{
							vqJgCr12klh.Add(currentAction);
						}
						if (flag46 && flag44 && currentAction.AttackAffects.Count == 0 && (WtRgwbUiFSg(currentAction) || bP3gwylk0io(currentAction)) && !DmNgCK7ZCmd.ContainsKey(currentPet.mwPErNYnf7U()) && array4.Count(delegate(AttackResInfo x)
						{
							if (x.OffenseId == currentPet.mwPErNYnf7U())
							{
								byte skillType = x.SkillType;
								if (skillType >= 1)
								{
									return skillType <= 4;
								}
								return false;
							}
							return false;
						}) == 1)
						{
							vqJgCr12klh.Add(currentAction);
						}
						flag5 = CombatModel.t4ggvr3bS3v(currentAction);
						flag6 = spvgtUy0MTh(currentAction) || Y3Ggt2Twnrc(currentAction);
						int num24;
						if (!Gl2gCcc9qm1.Contains(currentAction))
						{
							b = currentAction.SkillType;
							num24 = (((b >= 2 && b <= 4) || ocMgw4Er2Ny(currentAction)) ? 1 : 0);
						}
						else
						{
							num24 = 0;
						}
						flag7 = (byte)num24 != 0;
						if (flag7 && TK7gtNmqH78(currentAction))
						{
							tuple2 = enCgwztMXtA;
							if (tuple2.HasValue)
							{
								tuple5 = tuple2.GetValueOrDefault();
								if (tuple5.Item1 == currentPet && tuple5.Item2 == currentAction.SkillId && DmNgCK7ZCmd.TryGetValue(currentPet.mwPErNYnf7U(), out value11) && value11.Item1 == currentPet && value11.Item3 == 1)
								{
									DmNgCK7ZCmd[currentPet.mwPErNYnf7U()] = (currentPet, currentAction.SkillId, currentAction.SkillType);
									goto IL_10b8;
								}
							}
						}
						if (flag7)
						{
							DmNgCK7ZCmd.TryAdd(currentPet.mwPErNYnf7U(), (currentPet, currentAction.SkillId, currentAction.SkillType));
						}
						goto IL_10b8;
					}
					goto IL_589b;
				}
				MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = value14;
				if (!value14.Ky3ELo3V58u())
				{
					continue;
				}
				a0AgCSVdxKq.Add(num3);
				if (list == null)
				{
					continue;
				}
				foreach (var (attackResInfo2, item) in list)
				{
					if (attackResInfo2.OffenseId == currentPet.mwPErNYnf7U() && attackResInfo2.OffenseIndex == currentPet.VBQErkZ1GMD())
					{
						a0AgCSVdxKq.Add(item);
					}
				}
				continue;
			}
			pWCgwqgfPMO(p_, num3);
			continue;
			IL_4440:
			flag9 = P_;
			goto IL_223f;
			IL_589b:
			readout = new Readout(0, P_1: true, P_2: false, P_3: false, P_4: true, flag43);
			MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = readout;
			ogggCoQqABO[(text, valueOrDefault)] = readout;
			goto IL_5aa7;
			IL_5aa7:
			if (!C6MgCMlcRbJ.Add((text, valueOrDefault)))
			{
				continue;
			}
			foreach (AttackAffect attackAffect in currentAction.AttackAffects)
			{
				Pet pet4 = new Pet(attackAffect.Id, attackAffect.Index);
				if (attackAffect.IsPp && attackAffect.PpVar.Length >= 4)
				{
					VjwgCuvnKKZ[pet4] = (byte[])attackAffect.PpVar.Clone();
				}
				if (attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0))
				{
					AifgwIVOv2Q(pet4, attackAffect.HpVar.HpLeft, num3, attackAffect, currentAction);
				}
				if (attackAffect.HasAllHp)
				{
					for (int num25 = 0; num25 < attackAffect.AllSpiritsHp.Count; num25++)
					{
						AifgwIVOv2Q(new Pet(attackAffect.Id, (byte)(num25 + 1)), attackAffect.AllSpiritsHp[num25], num3, attackAffect, currentAction, P_5: true);
					}
				}
			}
			continue;
			IL_1b27:
			if (flag6 && tuple4.Item1 != Qk1gC4l4I8c)
			{
				nMegCbQ6ADd[tuple3] = (Qk1gC4l4I8c, tuple4.Item1);
			}
			object obj = ((flag5 && (object)value6 != null && !flag14 && (flag10 || currentAction.SkillType == 5 || flag15)) ? xRggwdjAD5a(currentAction, value5, value6) : null);
			continuationRefund = (ContinuationRefund)obj;
			if ((object)continuationRefund != null || (flag5 && flag15))
			{
				flag22 = true;
			}
			else if (flag5 && currentAction.SkillId == 2106 && (object)value6 != null && !flag14 && !TK7gtNmqH78(currentAction) && (flag10 || currentAction.SkillType == 5))
			{
				if (!kpBgttksG68(currentAction, new Pet(currentAction.DefenseId, currentAction.DefenseIndex), P_2: true))
				{
					if (flag46 && value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c && !value6.nOKE5cbLWer() && value6.MfkE5WpIqXi())
					{
						pet2 = value6.w3XE5VU1Fbo();
						pet3 = new Pet(currentAction.DefenseId, currentAction.DefenseIndex);
						Pet? pet5 = pet2;
						Pet pet6 = pet3;
						if (pet5.HasValue && pet5.GetValueOrDefault() == pet6 && v3EgC0ndTdd.GetValueOrDefault(currentAction.DefenseId) == currentAction.DefenseIndex && currentAction != null && currentAction.SkillType == 1 && currentAction.Weather == 0 && currentAction.SkillBgFlag == 0 && currentAction.IsHurt && !currentAction.IsMiss)
						{
							flag22 = currentAction.AttackAffects.All((AttackAffect f) => f.Id == currentAction.DefenseId && f.Index == currentAction.DefenseIndex && f.PpVar.Length == 4 && f.PpVar.All((byte b2) => b2 == 0));
							goto IL_1bc8;
						}
					}
					flag22 = false;
				}
				else
				{
					flag22 = true;
				}
			}
			else
			{
				flag22 = false;
			}
			goto IL_1bc8;
			IL_2a1b:
			if (!flag34 || flag33 || !(!flag6 || flag14))
			{
				if (currentAction.SkillType == 5 && ((!flag6 && (flag14 || currentAction.SkillId == 2683)) || (currentAction.SkillId == 195 && currentAction.AttackAffects.Count == 0 && ((object)value6 == null || flag14))))
				{
					flag4 = flag14 && !flag6 && (object)value6 != null && !value6.UNeE5ihGVQJ() && !value6.nOKE5cbLWer() && currentAction.AttackAffects.Count == 0;
					MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout(0, P_1: true, P_2: false, flag4, P_4: true);
				}
				else if (XfggtfwTDCZ(currentAction) && !TK7gtNmqH78(currentAction))
				{
					Dictionary<(Pet, uint), Cycle> fSVgwTxZ0VL3 = FSVgwTxZ0VL;
					(Pet, uint) key8 = tuple3;
					uint qk1gC4l4I8c = Qk1gC4l4I8c;
					uint qk1gC4l4I8c2 = Qk1gC4l4I8c;
					fSVgwTxZ0VL3[key8] = new Cycle(qk1gC4l4I8c, qk1gC4l4I8c2, 3, 3, P_4: false, P_5: true);
					MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout(3, P_1: true, P_2: false);
				}
				else if (F2SgwoKQOhX(currentAction, value6, Qk1gC4l4I8c) && !TK7gtNmqH78(currentAction))
				{
					Dictionary<(Pet, uint), Cycle> fSVgwTxZ0VL4 = FSVgwTxZ0VL;
					(Pet, uint) key9 = tuple3;
					uint p_2 = value6?.DDEE5HcO9vh() ?? Qk1gC4l4I8c;
					uint qk1gC4l4I8c3 = Qk1gC4l4I8c;
					fSVgwTxZ0VL4[key9] = new Cycle(p_2, qk1gC4l4I8c3, 3, 3);
					MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout(3, P_1: true, P_2: false);
				}
				else if (flag33 && value5.qdjgtGulHfe() && (object)value6 != null && !flag14)
				{
					MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout(0, P_1: false, P_2: false);
				}
				else if (flag33 && value5.f5QgtM8dZwZ() && !((object)value6 == null || flag14) && value6.DDEE5HcO9vh() < Qk1gC4l4I8c)
				{
					num15 = ((value6.kvkE5ujx5JF() == Qk1gC4l4I8c) ? value6.SRFE5MUEqtm() : (value6.DasE5G47ULA() + 1));
					Dictionary<(Pet, uint), Cycle> fSVgwTxZ0VL5 = FSVgwTxZ0VL;
					(Pet, uint) key10 = tuple3;
					Cycle cycle3 = value6.zjZErz08mu1();
					cycle3.uMgE5Kig3V2(Qk1gC4l4I8c);
					cycle3.YgBE56BIEUm(num15);
					cycle3.LJGE5SG7hx9(num15);
					fSVgwTxZ0VL5[key10] = cycle3;
					MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout(num15, P_1: false, P_2: false);
				}
				else if (flag33)
				{
					int? num26;
					if (!flag34)
					{
						num26 = null;
					}
					else if (qiYunLength == null)
					{
						List<SpiritState> source = ((currentPet.mwPErNYnf7U() != mg7gwsyPyhx.MyUin) ? mg7gwsyPyhx.MySpirits : mg7gwsyPyhx.RivalSpirits);
						num26 = GangQiPolicy.QiYunLength(source.Sum((SpiritState sp) => sp.GangB));
					}
					else
					{
						num26 = qiYunLength(currentAction);
					}
					num11 = num26;
					uint qk1gC4l4I8c4 = Qk1gC4l4I8c;
					uint qk1gC4l4I8c5 = Qk1gC4l4I8c;
					bool p_3 = Jtbgw67rBK0(currentAction);
					int? p_4 = num11;
					bool p_5 = currentAction != null && currentAction.SkillId == 3633 && currentAction.Weather == 100 && currentAction.MyProxy > 0 && !currentAction.IsMiss;
					bool p_6 = flag3 && !TK7gtNmqH78(currentAction);
					bool p_7 = bP3gwylk0io(currentAction) || F05gwgqutVa(currentAction);
					Pet? p_8 = ((currentAction.SkillId == 2106) ? new Pet?(new Pet(currentAction.DefenseId, currentAction.DefenseIndex)) : ((Pet?)null));
					value6 = new Cycle(qk1gC4l4I8c4, qk1gC4l4I8c5, 1, 1, P_4: false, p_3, p_4, p_5, p_6, p_7, p_8, HIWgtCEv9ZR(currentAction), pjMgwiQ23Ys(currentAction, array4, currentPet, value6, flag14, flag16));
					FSVgwTxZ0VL[tuple3] = value6;
					MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout(1, P_1: false, P_2: false, P_3: false, P_4: false, P_5: false, value6.VxdE5BPuYoK().HasValue ? dFfgw7OqBo2(currentAction) : ((int?)null));
				}
				else if ((object)value6 != null && flag6 && flag23 && !flag14 && (!value6.UNeE5ihGVQJ() || flag32))
				{
					int num27 = ((!flag13 || flag34) ? ((int)(Qk1gC4l4I8c - value6.DDEE5HcO9vh() + 1)) : (value6.DasE5G47ULA() + ((Qk1gC4l4I8c > value6.kvkE5ujx5JF()) ? 1 : 0)));
					num13 = num27;
					flag35 = value6.nOKE5cbLWer() || G82gwFVDul3(currentAction, array4, currentPet, value6);
					if (value6.kvkE5ujx5JF() == Qk1gC4l4I8c)
					{
						num13 = value6.SRFE5MUEqtm();
					}
					int num28 = ((value5.jaHgmhYiKSU() == ContinuationTimingBasis.SuccessfulHits && currentAction.IsMiss) ? value6.DasE5G47ULA() : num13);
					num12 = num28;
					Cycle cycle4 = value6.zjZErz08mu1();
					cycle4.uMgE5Kig3V2(Qk1gC4l4I8c);
					cycle4.YgBE56BIEUm(num12);
					cycle4.LJGE5SG7hx9(num13);
					cycle4.YdFE5r0mGtR(flag35);
					cycle4.hPAE5j9SAG2(null);
					cycle4.RO7E58OR4E9(((object)continuationRefund != null && continuationRefund.FNogmdhUdGI()) || Jtbgw67rBK0(currentAction) || (currentAction != null && currentAction.SkillId == 3805 && currentAction.Weather == 16 && currentAction.SkillBgFlag == 6 && !currentAction.IsMiss));
					cycle4.cPbE5FgkKq1(P_0: false);
					value6 = cycle4;
					FSVgwTxZ0VL[tuple3] = value6;
					MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout((!flag35) ? num13 : 0, P_1: true, flag35, P_3: false, P_4: false, P_5: false, (flag35 && currentAction.SkillId == 2041) ? dFfgw7OqBo2(currentAction) : ((int?)null));
				}
				else if (!((object)value6 != null && value6.kvkE5ujx5JF() == Qk1gC4l4I8c && flag6))
				{
					if (flag19 && value5.tMpgm1i34PP() == 2)
					{
						Dictionary<(Pet, uint), Cycle> fSVgwTxZ0VL6 = FSVgwTxZ0VL;
						(Pet, uint) key11 = tuple3;
						uint p_9 = Qk1gC4l4I8c - 1;
						uint qk1gC4l4I8c6 = Qk1gC4l4I8c;
						fSVgwTxZ0VL6[key11] = new Cycle(p_9, qk1gC4l4I8c6, 2, 2);
						MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout(2, P_1: true, P_2: false);
					}
					else if (flag19)
					{
						MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout(0, P_1: true, P_2: true, P_3: false, P_4: true);
					}
					else if (!flag23)
					{
						int num29;
						if (result.CombatResInfo == null)
						{
							FightSettlementContext fightSettlementContext3 = dbmgCdBY10V;
							num29 = ((fightSettlementContext3 == null || !fightSettlementContext3.ghFgUQqgkFF()) ? 1 : 0);
						}
						else
						{
							num29 = 0;
						}
						int num30 = (((num29 & (flag44 ? 1 : 0)) != 0 && currentPet.mwPErNYnf7U() == mg7gwsyPyhx.MyUin && (object)value6 != null && !value6.nOKE5cbLWer() && !value6.UNeE5ihGVQJ() && value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c && !flag14 && currentAction.SkillType == 1) ? 1 : 0);
						if ((num30 & (flag6 ? 1 : 0)) != 0 && !flag16 && !abbgt9aOLJ3(currentAction) && mg7gwsyPyhx.GetActionRequestTracker().HasDifferentRequest(Qk1gC4l4I8c, currentPet.VBQErkZ1GMD(), currentAction.SkillId) && !(value5.jaHgmhYiKSU() != ContinuationTimingBasis.ObservedExecutions || flag34) && !value5.qdjgtGulHfe() && !value5.f5QgtM8dZwZ())
						{
							SIWgw1qKjSW.TryAdd(tuple3, new PartialCast(value6, (text, valueOrDefault), currentAction));
							MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout(0, P_1: true, P_2: true, P_3: false, P_4: true);
						}
						else if ((object)value6 != null && flag6)
						{
							MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout(0, P_1: false, P_2: true);
						}
					}
					else
					{
						MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout(0, P_1: true, P_2: true);
					}
				}
				else
				{
					MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout((!value6.nOKE5cbLWer()) ? value6.SRFE5MUEqtm() : 0, value6.SRFE5MUEqtm() > 1 || flag23, value6.nOKE5cbLWer());
				}
			}
			else
			{
				MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout(0, P_1: true, P_2: false, P_3: false, P_4: true);
			}
			if (value5.jaHgmhYiKSU() == ContinuationTimingBasis.Unknown && (flag6 || flag23))
			{
				MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout(0, flag23, P_2: true, P_3: false, MkigC6aFiMM.GetValueOrDefault((num3, currentPet, currentAction.SkillId)).iChELPvZaBU());
			}
			if (value5.YpdgmQYmQsQ() == ContinuationDecision.Continue)
			{
				flag12 = true;
			}
			else if (bP3gwylk0io(currentAction))
			{
				flag12 = true;
			}
			else
			{
				flag12 = A0wgwcUC5vr(currentAction);
			}
			if (flag33)
			{
				VdHgwA1tdgS.Remove(tuple3);
				if (currentAction.SkillId == 2443)
				{
					flag12 = currentAction.Weather == 22 && currentAction.SkillBgFlag == 6 && num16 != 22;
				}
				if (currentAction.SkillId == 3242 && flag46)
				{
					array6 = array4.Where((AttackResInfo x) => x.OffenseId == currentAction.DefenseId && x.OffenseIndex == currentAction.DefenseIndex && this.ocMgw4Er2Ny(x)).Take(2).ToArray();
					if (array6.Length == 1)
					{
						num10 = Array.IndexOf(array4, array6[0]) + 1;
						FightSettlementContext fightSettlementContext4 = dbmgCdBY10V;
						if (fightSettlementContext4 == null || fightSettlementContext4.xrRgUqoOviR(num10, array6[0].OffenseId, array6[0].OffenseIndex, array6[0].SkillId))
						{
							CombatCatalog combatCatalog = sTjgCYyKNIA;
							if (combatCatalog != null && combatCatalog.Skill(array6[0].SkillId)?.DamageType == 3)
							{
								P2PgwfNvDim.Add(currentPet);
							}
							int num31 = (P2PgwfNvDim.Contains(currentPet) ? ((num3 < num10) ? 1 : 0) : 0);
							flag12 = (byte)num31 != 0;
						}
					}
				}
			}
			if (currentAction.IsMiss)
			{
				if (currentAction.SkillId == 140)
				{
					goto IL_25e1;
				}
				if (flag33)
				{
					uint? num32 = FSVgwTxZ0VL.GetValueOrDefault(tuple3)?.DDEE5HcO9vh();
					num14 = num32;
					key6 = Qk1gC4l4I8c;
					if (num14 == key6 && !flag12)
					{
						goto IL_25e1;
					}
				}
			}
			goto IL_4047;
			IL_1bc8:
			int num35;
			if (!flag5 || flag22 || currentAction.IsMiss || Y3Ggt2Twnrc(currentAction))
			{
				int num33 = ((TwinIceMechanics.Gp7H4pQCmfo(currentAction) && (object)value6 != null && !(value6.nOKE5cbLWer() || flag14) && !TK7gtNmqH78(currentAction)) ? 1 : 0);
				flag24 = (byte)(num33 & (flag10 ? 1 : 0)) != 0;
				int num34 = ((flag46 && currentAction.SkillId == 2733 && QlagtpL8PAN(currentAction) && (object)value6 != null && !value6.UNeE5ihGVQJ() && !value6.nOKE5cbLWer() && !flag14) ? ((value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c) ? 1 : 0) : 0);
				if ((num34 & (flag10 ? 1 : 0)) != 0 && DmNgCK7ZCmd.ContainsKey(currentPet.mwPErNYnf7U()) && !TK7gtNmqH78(currentAction))
				{
					spiritState = gRRgtZ5hfbe(currentPet);
					if (spiritState != null && spiritState.MaxHp > 0)
					{
						num35 = ((olvgCETFpRv.GetValueOrDefault(currentPet) == spiritState.MaxHp) ? 1 : 0);
						goto IL_1dd0;
					}
				}
				num35 = 0;
				goto IL_1dd0;
			}
			MkigC6aFiMM[(num3, currentPet, currentAction.SkillId)] = new Readout(0, P_1: false, P_2: false, P_3: false, P_4: true);
			goto IL_5aa7;
			IL_25e1:
			FSVgwTxZ0VL.Remove(tuple3);
			if (flag33 && (value5.YpdgmQYmQsQ() == ContinuationDecision.Unknown || currentAction.SkillId == 1868) && (abbgt9aOLJ3(currentAction) || flag16))
			{
				VdHgwA1tdgS[tuple3] = Qk1gC4l4I8c;
			}
			goto IL_4047;
			IL_10b8:
			int num36;
			if (!flag7)
			{
				num36 = 0;
			}
			else
			{
				(Pet, uint, byte) valueOrDefault2 = DmNgCK7ZCmd.GetValueOrDefault(currentPet.mwPErNYnf7U());
				pet = valueOrDefault2.Item1;
				num9 = valueOrDefault2.Item2;
				b = valueOrDefault2.Item3;
				pet3 = currentPet;
				key6 = currentAction.SkillId;
				value4 = currentAction.SkillType;
				num36 = ((pet == pet3 && num9 == key6) ? ((b == value4) ? 1 : 0) : 0);
			}
			flag8 = (byte)num36 != 0;
			if (flag8 && flag44 && flag6 && currentAction != null && currentAction.SkillId == 3189 && currentAction.SkillType == 1 && !flag5)
			{
				FSVgwTxZ0VL.Remove((currentPet, 3188u));
			}
			if (flag8 && flag44 && currentAction != null && currentAction.SkillId == 3263 && currentAction.SkillType == 1 && !currentAction.IsMiss && (currentAction.MyImbuff & 0x8000) != 0 && currentAction.AttackAffects.Any(delegate(AttackAffect f)
			{
				if (f.Id == currentPet.mwPErNYnf7U() && f.Index == currentPet.VBQErkZ1GMD())
				{
					HpVar hpVar = f.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes > 0)
					{
						return hpVar.HpV > 0;
					}
					return false;
				}
				return false;
			}))
			{
				IbigCgnD89N[currentPet] = Qk1gC4l4I8c;
			}
			if (currentAction.SkillType == 2)
			{
				key6 = currentAction.SkillId;
				if (key6 >= 1 && key6 <= 6)
				{
					wNcgwVLZVSZ(currentPet.mwPErNYnf7U(), (byte)currentAction.SkillId);
				}
			}
			value4 = currentAction.SkillType;
			if (value4 == 1)
			{
				flag9 = true;
			}
			else
			{
				if (value4 != 5)
				{
					flag9 = false;
					goto IL_5aa7;
				}
				flag9 = true;
			}
			if (ContinuationDefinitionCatalog.ApTgtvAYRix.TryGetValue(currentAction.SkillId, out value5) && (flag44 || (value5.mFPgtuQElVi() && olvgCETFpRv.GetValueOrDefault(currentPet) > 0 && FSVgwTxZ0VL.ContainsKey((currentPet, currentAction.SkillId)))))
			{
				tuple3 = (currentPet, currentAction.SkillId);
				FSVgwTxZ0VL.TryGetValue(tuple3, out value6);
				if (!(!flag2 && flag44) || currentAction == null || currentAction.SkillId != 2997 || currentAction.SkillType != 5 || !currentAction.IsHurt || currentAction.IsMiss || !aCLgwUXVjdY(value6))
				{
					flag10 = (DmNgCK7ZCmd.TryGetValue(currentPet.mwPErNYnf7U(), out value7) && (value7.Item1 != currentPet || value7.Item2 != currentAction.SkillId || value7.Item3 != 1)) || array4.Any((AttackResInfo x) => x.OffenseId == currentPet.mwPErNYnf7U() && x.OffenseIndex == currentPet.VBQErkZ1GMD() && x.SkillId != currentAction.SkillId && this.ocMgw4Er2Ny(x));
					flag11 = e36gtsdlqBB(currentAction);
					flag10 |= flag11 || sFegwSDgtHn(currentAction, array4);
					if ((object)value6 == null && flag11 && flag6 && VdHgwA1tdgS.TryGetValue(tuple3, out value8) && value8 + 1 == Qk1gC4l4I8c && value5.jaHgmhYiKSU() == ContinuationTimingBasis.ObservedExecutions && !value5.qdjgtGulHfe() && !value5.f5QgtM8dZwZ() && !to6gwLfkXdj(currentAction) && !JgvgwDsmdNa(currentAction) && array4.Count(delegate(AttackResInfo x)
					{
						int num57 = ((x.OffenseId == currentPet.mwPErNYnf7U() && x.OffenseIndex == currentPet.VBQErkZ1GMD()) ? ((x.SkillId == currentAction.SkillId) ? 1 : 0) : 0);
						bool flag51 = (byte)num57 != 0;
						if (flag51)
						{
							byte skillType = x.SkillType;
							bool flag52 = ((skillType == 1 || skillType == 5) ? true : false);
							flag51 = flag52;
						}
						return flag51;
					}) == 1 && ((currentAction.SkillType == 1 && value5.OsVgmZkA8FV() >= 2) || currentAction.AttackAffects.Any(delegate(AttackAffect e)
					{
						if (!e.IsPp && e.Id == currentAction.DefenseId && e.Index == currentAction.DefenseIndex)
						{
							HpVar hpVar = e.HpVar;
							if ((object)hpVar != null && hpVar.HitTimes > 0)
							{
								return hpVar.HpV < 0;
							}
							return false;
						}
						return false;
					})))
					{
						uint p_10 = value8;
						uint p_11 = value8;
						value6 = new Cycle(p_10, p_11, 1);
						VdHgwA1tdgS.Remove(tuple3);
					}
					flag13 = iyPgtXMKSiD(value5);
					int num37 = (((object)value6 != null) ? (r50gtRuHDhE(value6, value5) ? 1 : 0) : 0);
					flag14 = (byte)num37 != 0;
					flag15 = (object)value6 != null && !flag14 && IQSgwJt8c7w(currentAction, currentPet, value6, value5, Qk1gC4l4I8c);
					flag10 |= currentAction.SkillId == 1808 && currentPet.mwPErNYnf7U() == mg7gwsyPyhx.MyUin && (object)value6 != null && !flag14 && mg7gwsyPyhx.GetActionRequestTracker().HasDifferentAck(Qk1gC4l4I8c, currentPet.VBQErkZ1GMD(), currentAction.SkillId);
					flag16 = !flag15 && JgvgwDsmdNa(currentAction);
					int num38 = ((currentAction != null && currentAction.SkillId == 2045 && currentAction.SkillType == 1 && currentPet.mwPErNYnf7U() == mg7gwsyPyhx.MyUin && currentPet.VBQErkZ1GMD() == hgsgCDVLCB9 && (object)value6 != null && !value6.nOKE5cbLWer() && !flag14 && !(value6.kvkE5ujx5JF() + 1 != Qk1gC4l4I8c || flag16) && !mg7gwsyPyhx.GetActionRequestTracker().HasMatchingRequestOrAck(Qk1gC4l4I8c, currentPet.VBQErkZ1GMD(), currentAction.SkillId)) ? 1 : 0);
					flag17 = (byte)num38 != 0;
					tuple4 = nMegCbQ6ADd.GetValueOrDefault(tuple3);
					flag18 = Qk1gC4l4I8c > 1 && (tuple4.Item1 + 1 == Qk1gC4l4I8c || (tuple4.Item1 == Qk1gC4l4I8c && tuple4.Item2 + 1 == Qk1gC4l4I8c));
					int num39 = ((flag6 && value5.jaHgmhYiKSU() == ContinuationTimingBasis.ObservedExecutions) ? 1 : 0);
					int num40;
					if ((num39 & (flag18 ? 1 : 0)) != 0)
					{
						num40 = ((!flag16 && !abbgt9aOLJ3(currentAction)) ? (BxbgwkQxXTx().tt9gCjyVH0G(currentAction) ? 1 : 0) : 0);
					}
					else
					{
						num40 = 0;
					}
					flag19 = (byte)num40 != 0;
					key6 = currentAction.SkillId;
					flag9 = ((key6 == 2279 || key6 == 3700 || key6 == 3918) ? true : false);
					if (flag9 && flag6)
					{
						bool flag49 = fTVgwQbvN5T(currentAction, array4, num3, currentPet);
						flag20 = currentAction.SkillId == 3918 && array4.Any(delegate(AttackResInfo x)
						{
							return x.OffenseId == currentPet.mwPErNYnf7U() && x.OffenseIndex == currentPet.VBQErkZ1GMD() && x != null && x.SkillType == 1 && x.SkillId == 3917 && !x.IsMiss && x.AttackAffects.Any((AttackAffect f) => f.Id == x.DefenseId && f.Index == x.DefenseIndex && f.IsPp);
						});
						int num41 = (flag49 ? 1 : (abbgt9aOLJ3(currentAction) ? 1 : 0));
						if ((num41 | (flag16 ? 1 : 0)) != 0)
						{
							DjbgCyvCiiS[tuple3] = (Qk1gC4l4I8c, Qk1gC4l4I8c);
							flag19 = false;
							flag21 = false;
							goto IL_1b27;
						}
						if (DjbgCyvCiiS.TryGetValue(tuple3, out value9) && value9.Item2 + 1 == Qk1gC4l4I8c && Qk1gC4l4I8c - value9.Item1 < value5.tMpgm1i34PP() && (flag19 || flag20 || flag10 || currentAction.SkillType == 5))
						{
							DjbgCyvCiiS[tuple3] = (value9.Item1, Qk1gC4l4I8c);
							if (flag19 || flag20)
							{
								int num42 = (int)(Qk1gC4l4I8c - value9.Item1);
								uint item2 = value9.Item1;
								uint p_12 = Qk1gC4l4I8c - 1;
								value6 = new Cycle(item2, p_12, num42, num42);
								flag14 = false;
								flag10 = flag10 || flag20;
							}
						}
					}
					flag21 = flag19 && (object)value6 != null && !value6.nOKE5cbLWer() && !value6.UNeE5ihGVQJ() && value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c && !flag14;
					goto IL_1b27;
				}
				aYXgwmsVkrG(currentPet, num3);
				Dictionary<(string, int), Readout> dictionary2 = ogggCoQqABO;
				(string, int) key12 = (text, valueOrDefault);
				Readout readout2 = (MkigC6aFiMM[(num3, currentPet, 2997u)] = new Readout(0, P_1: true, P_2: false, P_3: false, P_4: true));
				Readout readout4 = readout2;
				Readout value16 = readout4;
				dictionary2[key12] = value16;
			}
			goto IL_5aa7;
			IL_223f:
			int num43 = ((flag9 && value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c && !flag16 && !TK7gtNmqH78(currentAction) && !currentAction.IsMiss) ? (PandoraMechanics.a8RHHBa7Kfq(mg7gwsyPyhx.State, currentAction, (currentPet.mwPErNYnf7U() != mg7gwsyPyhx.MyUin) ? 1 : 0, value6.DasE5G47ULA(), out P_) ? 1 : 0) : 0);
			flag31 = (byte)num43 != 0;
			flag9 = flag31 || flag30;
			if (!flag9)
			{
				key6 = currentAction.SkillId;
				P_ = ((key6 == 2733 || key6 == 3871) ? true : false);
				int num44 = ((P_ && (object)value6 != null && value6.UNeE5ihGVQJ()) ? ((value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c) ? 1 : 0) : 0);
				int num45 = (((num44 & (flag10 ? 1 : 0)) != 0 && !TK7gtNmqH78(currentAction) && !currentAction.IsMiss) ? (Bo9gwENiKF2(currentAction) ? 1 : 0) : 0);
				flag9 = (byte)num45 != 0;
			}
			flag32 = flag9;
			int num46 = ((currentAction.SkillType == 5) ? 1 : (Gl2gCcc9qm1.Contains(currentAction) ? 1 : 0));
			flag23 = (num46 | (flag10 ? 1 : 0) | (flag31 ? 1 : 0) | (flag15 ? 1 : 0) | (flag17 ? 1 : 0) | (flag21 ? 1 : 0) | (flag29 ? 1 : 0)) != 0 || H3agtzVyIB7(currentAction) || ((value5.xVZgmtLmRFq() || value5.f5QgtM8dZwZ()) && (object)value6 != null && !flag16 && !TK7gtNmqH78(currentAction));
			if (currentAction.SkillId == 3599 && currentAction.IsMiss && (object)value6 != null && value6.DDEE5HcO9vh() < Qk1gC4l4I8c && !flag14 && !flag16 && !TK7gtNmqH78(currentAction))
			{
				flag23 = true;
			}
			flag23 |= SsLgwxp4gQU(currentAction);
			int num47 = ((!flag19 && flag6 && currentAction.SkillType == 1) ? 1 : 0);
			if ((num47 & (flag8 ? 1 : 0)) == 0 || flag10)
			{
				flag33 = false;
			}
			else
			{
				int num48 = (((object)value6 == null) ? 1 : (abbgt9aOLJ3(currentAction) ? 1 : 0));
				flag33 = (byte)(num48 | (flag16 ? 1 : 0) | (flag14 ? 1 : 0)) != 0;
			}
			flag34 = currentAction.SkillId == 3268;
			if (!flag2 && currentAction.SkillId == 2997 && flag33)
			{
				aYXgwmsVkrG(currentPet, num3 - 1);
			}
			if (!flag2 && currentAction != null && currentAction.SkillId == 2856 && currentAction.SkillType == 5 && currentAction.IsHurt && !currentAction.IsMiss)
			{
				list2 = currentAction.AttackAffects;
				if (list2 != null && list2.Count == 0)
				{
					continuationEffectNotice2 = I5ggwtSLa6Q(currentPet, num3, P_2: false);
					if ((object)continuationEffectNotice2 != null)
					{
						t3CgC8L2Af4.Add(continuationEffectNotice2);
					}
				}
			}
			int num49;
			if (flag34 && (object)value6 != null)
			{
				flag33 &= abbgt9aOLJ3(currentAction) || flag16;
				flag23 = flag23 || (!flag33 && !flag14 && flag6);
				if (!flag2)
				{
					if (currentAction != null && currentAction.SkillType == 5 && currentAction.IsHurt && !currentAction.IsMiss)
					{
						list2 = currentAction.AttackAffects;
						if (list2 != null)
						{
							num49 = ((list2.Count == 0) ? 1 : 0);
							goto IL_4dbc;
						}
					}
					num49 = 0;
					goto IL_4dbc;
				}
			}
			goto IL_2a1b;
			IL_4047:
			if (MkigC6aFiMM.TryGetValue((num3, currentPet, currentAction.SkillId), out value10) && !value10.SvfELgK1kOL())
			{
				ogggCoQqABO[(text, valueOrDefault)] = value10;
			}
			goto IL_5aa7;
			IL_1dd0:
			flag25 = (byte)num35 != 0;
			int num50 = ((flag46 && currentAction.SkillId == 1878 && QlagtpL8PAN(currentAction) && (object)value6 != null && !value6.UNeE5ihGVQJ() && !value6.nOKE5cbLWer() && !flag14) ? ((value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c) ? 1 : 0) : 0);
			flag26 = (num50 & (flag10 ? 1 : 0)) != 0 && !TK7gtNmqH78(currentAction) && currentAction != null && currentAction.Weather == 0 && currentAction.SkillBgFlag == 0;
			flag27 = currentAction.SkillId == 1840 && flag11 && QlagtpL8PAN(currentAction) && (object)value6 != null && value6.DasE5G47ULA() == 1 && !value6.nOKE5cbLWer() && value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c && !flag14;
			int num51 = ((flag46 && QlagtpL8PAN(currentAction) && (object)value6 != null && !value6.nOKE5cbLWer() && !flag14) ? ((value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c) ? 1 : 0) : 0);
			int num52 = (((num51 & (flag10 ? 1 : 0)) != 0 && !TK7gtNmqH78(currentAction) && currentAction != null && currentAction.Weather == 0 && currentAction.SkillBgFlag == 0 && ((currentAction.SkillId == 2385 && currentAction.MyImdebuff == 1 && (currentAction.MyImbuff & 0x8000) != 0) || (currentAction.SkillId == 1960 && currentAction.OtherImdebuff == 1) || (currentAction.SkillId == 2856 && Q32gw0uUCM3(currentAction)) || (currentAction.SkillId == 3188 && value6.DasE5G47ULA() == 3 && value6.DDEE5HcO9vh() + 3 == Qk1gC4l4I8c && (currentAction.MyImbuff & 0x8000) != 0) || (currentAction.SkillId == 1818 && value6.kWhE5nXw2nL() && currentAction.MyProxy == 100))) ? 1 : 0);
			flag28 = (byte)num52 != 0;
			flag29 = flag46 && (object)value6 != null && value6.kWhE5nXw2nL() && !value6.nOKE5cbLWer() && !flag14 && value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c && !TK7gtNmqH78(currentAction) && !flag16 && currentAction != null && currentAction.SkillId == 195 && currentAction.SkillType == 1 && currentAction.Weather == 0 && currentAction.SkillBgFlag == 0 && num16 == 18 && lWbgwH2bin1(currentAction);
			int num53 = ((flag46 && (object)value6 != null && !value6.nOKE5cbLWer() && !flag14) ? ((value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c) ? 1 : 0) : 0);
			int num54 = (((num53 & (flag10 ? 1 : 0)) != 0 && DmNgCK7ZCmd.ContainsKey(currentPet.mwPErNYnf7U()) && !TK7gtNmqH78(currentAction) && currentAction != null && currentAction.SkillId == 3038 && currentAction.SkillType == 1 && currentAction.Weather == 0 && currentAction.SkillBgFlag == 0 && currentAction.IsHurt && !currentAction.IsMiss) ? ((num16 != 10) ? ((QlagtpL8PAN(currentAction) && currentAction.MyImdebuff == 1) ? (((currentAction.MyImbuff & 0x8000) != 0) ? 1 : 0) : 0) : (currentAction.AttackAffects.Any(delegate(AttackAffect effect)
			{
				if (effect.Id == currentPet.mwPErNYnf7U() && effect.Index == currentPet.VBQErkZ1GMD() && !effect.IsPp)
				{
					HpVar hpVar = effect.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes == 1)
					{
						return hpVar.HpV == 50;
					}
					return false;
				}
				return false;
			}) ? 1 : 0)) : 0);
			flag30 = (byte)num54 != 0;
			flag6 = flag6 || flag22 || flag24 || flag25 || flag26 || flag27 || flag28 || flag29 || flag30;
			flag9 = currentAction.SkillId == 3911;
			if (!flag9)
			{
				goto IL_223f;
			}
			if ((object)value6 != null)
			{
				int num55 = value6.DasE5G47ULA();
				if ((uint)(num55 - 1) <= 1u)
				{
					P_ = true;
					goto IL_4440;
				}
			}
			P_ = false;
			goto IL_4440;
			IL_4dbc:
			if ((num49 | (flag33 ? 1 : 0)) != 0)
			{
				lusgwwlc5oJ(currentPet, value6);
			}
			goto IL_2a1b;
		}
		FightSettlementContext fightSettlementContext5 = dbmgCdBY10V;
		if ((fightSettlementContext5 == null || !fightSettlementContext5.ghFgUQqgkFF()) && !flag2 && result.CombatResInfo != null && array4.Any(delegate(AttackResInfo a)
		{
			byte skillType = a.SkillType;
			return skillType >= 1 && skillType <= 3;
		}))
		{
			KeyValuePair<(Pet, uint), Cycle>[] array7 = FSVgwTxZ0VL.Where((KeyValuePair<(Pet, uint), Cycle> x) => x.Key.Item2 == 3268).ToArray();
			KeyValuePair<(Pet, uint), Cycle>[] array8 = array7;
			for (int num56 = 0; num56 < array8.Length; num56++)
			{
				KeyValuePair<(Pet, uint), Cycle> keyValuePair4 = array8[num56];
				KeyValuePair<(Pet, uint), Cycle> keyValuePair5 = keyValuePair4;
				keyValuePair5.Deconstruct(out key4, out var value17);
				(Pet, uint) tuple7 = key4;
				Cycle p_13 = value17;
				lusgwwlc5oJ(tuple7.Item1, p_13);
			}
		}
		FightSettlementContext fightSettlementContext6 = dbmgCdBY10V;
		if ((fightSettlementContext6 == null || !fightSettlementContext6.ghFgUQqgkFF()) && !flag2 && result.CombatResInfo != null && (!flag || array4.Length != 0))
		{
			foreach (KeyValuePair<uint, byte> item5 in v3EgC0ndTdd)
			{
				item5.Deconstruct(out key6, out value4);
				uint p_14 = key6;
				byte p_15 = value4;
				aYXgwmsVkrG(new Pet(p_14, p_15), num3);
			}
		}
		if (!flag2 && (!flag || array4.Any(delegate(AttackResInfo a)
		{
			switch (a.SkillType)
			{
			case 1:
			case 3:
			case 5:
				return true;
			default:
				return false;
			}
		})))
		{
			t3CgC8L2Af4.AddRange(xOlgwjWiahq(num3, flag));
		}
		if (flag)
		{
			FSVgwTxZ0VL.Clear();
			VdHgwA1tdgS.Clear();
			SIWgw1qKjSW.Clear();
			P2PgwfNvDim.Clear();
			enCgwztMXtA = null;
			IbigCgnD89N.Clear();
		}
	}

	internal IEnumerable<ContinuationEffectNotice> liLgwB79pfO()
	{
		return xOlgwjWiahq(0, P_1: true);
	}

	private IEnumerable<ContinuationEffectNotice> xOlgwjWiahq(int order, bool P_1)
	{
		if (!Or5gCO4gyWT || dbmgCdBY10V?.ghFgUQqgkFF() == true)
			yield break;

		foreach (var (owner, index) in v3EgC0ndTdd)
		{
			var notice = I5ggwtSLa6Q(new Pet(owner, index), order, P_1);
			if (notice != null)
				yield return notice;
		}
	}

	private bool CUCgwZYBtHF(Cycle? P_0)
	{
		if ((object)P_0 != null && P_0.DasE5G47ULA() == 2 && !P_0.nOKE5cbLWer() && !P_0.Ya7E5LbiSRO())
		{
			return P_0.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c;
		}
		return false;
	}

	private bool aCLgwUXVjdY(Cycle? P_0)
	{
		if ((object)P_0 != null && P_0.DasE5G47ULA() == 3 && !P_0.nOKE5cbLWer())
		{
			return P_0.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c;
		}
		return false;
	}

	private void aYXgwmsVkrG(Pet P_0, int P_1)
	{
		(Pet, uint) key = (P_0, 2997u);
		if (FSVgwTxZ0VL.TryGetValue(key, out var value) && !value.Ya7E5LbiSRO() && aCLgwUXVjdY(value) && v3EgC0ndTdd.GetValueOrDefault(P_0.mwPErNYnf7U()) == P_0.VBQErkZ1GMD() && olvgCETFpRv.GetValueOrDefault(P_0) > 0)
		{
			Dictionary<(Pet, uint), Cycle> fSVgwTxZ0VL = FSVgwTxZ0VL;
			Cycle cycle = value.zjZErz08mu1();
			cycle.RO7E58OR4E9(P_0: true);
			fSVgwTxZ0VL[key] = cycle;
			t3CgC8L2Af4.Add(new ContinuationEffectNotice(Qk1gC4l4I8c, P_1, P_0.mwPErNYnf7U(), P_0.VBQErkZ1GMD(), 2997u, value.DasE5G47ULA()));
		}
	}

	private ContinuationEffectNotice? I5ggwtSLa6Q(Pet P_0, int P_1, bool P_2)
	{
		(Pet, uint) key = (P_0, 2856u);
		if (FSVgwTxZ0VL.TryGetValue(key, out var value) && CUCgwZYBtHF(value))
		{
			(Pet, uint, byte) valueOrDefault = DmNgCK7ZCmd.GetValueOrDefault(P_0.mwPErNYnf7U());
			if ((!(valueOrDefault.Item1 == P_0) || valueOrDefault.Item3 != 1 || valueOrDefault.Item2 != 2856) && (P_0.mwPErNYnf7U() != mg7gwsyPyhx.MyUin || !mg7gwsyPyhx.GetActionRequestTracker().HasMatchingAck(Qk1gC4l4I8c, P_0.VBQErkZ1GMD(), 2856u)))
			{
				bool flag = !P_2;
				if (flag)
				{
					bool flag2 = valueOrDefault.Item1 != P_0;
					if (!flag2)
					{
						byte item = valueOrDefault.Item3;
						bool flag3 = ((item == 1 || item == 3) ? true : false);
						flag2 = !flag3;
					}
					flag = flag2;
				}
				if (flag)
				{
					return null;
				}
				Dictionary<(Pet, uint), Cycle> fSVgwTxZ0VL = FSVgwTxZ0VL;
				Cycle cycle = value.zjZErz08mu1();
				cycle.RO7E58OR4E9(P_0: true);
				fSVgwTxZ0VL[key] = cycle;
				return new ContinuationEffectNotice(Qk1gC4l4I8c, P_1, P_0.mwPErNYnf7U(), P_0.VBQErkZ1GMD(), 2856u, value.DasE5G47ULA());
			}
			return null;
		}
		return null;
	}

	private void lusgwwlc5oJ(Pet P_0, Cycle P_1)
	{
		if (P_1.Ya7E5LbiSRO())
		{
			return;
		}
		int? num = P_1.sQQE5DxcMH1();
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (P_1.DasE5G47ULA() == valueOrDefault && P_1.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c && P_1.DDEE5HcO9vh() + valueOrDefault == Qk1gC4l4I8c && v3EgC0ndTdd.GetValueOrDefault(P_0.mwPErNYnf7U()) == P_0.VBQErkZ1GMD() && olvgCETFpRv.GetValueOrDefault(P_0) > 0)
			{
				Dictionary<(Pet, uint), Cycle> fSVgwTxZ0VL = FSVgwTxZ0VL;
				(Pet, uint) key = (P_0, 3268u);
				Cycle cycle = P_1.zjZErz08mu1();
				cycle.RO7E58OR4E9(P_0: true);
				fSVgwTxZ0VL[key] = cycle;
			}
		}
	}

	internal IEnumerable<ContinuationEffectNotice> ifYgwCnrIvo(uint round) =>
		t3CgC8L2Af4.Where(notice => notice.Round == round);

	internal bool wUQgwhvFZnv(int P_0)
	{
		return a0AgCSVdxKq.Contains(P_0);
	}

	internal int r77gwXFYjH1(uint owner, byte index)
	{
		var cycle = FSVgwTxZ0VL.GetValueOrDefault((new Pet(owner, index), 3268u));
		if (cycle == null || cycle.sQQE5DxcMH1() is not int duration || cycle.Ya7E5LbiSRO())
			return 0;
		return Math.Max(0, duration - (int)(Qk1gC4l4I8c - cycle.DDEE5HcO9vh()) - 1);
	}

	public SkillCastEvent WithReadout(SkillCastEvent cast)
	{
		if (cast.IsImplicitExpiry || cast.Round != Qk1gC4l4I8c || !MkigC6aFiMM.TryGetValue((cast.Order, new Pet(cast.CasterUin, cast.CasterIndex), cast.SkillId), out var value))
		{
			return cast;
		}
		bool flag = ContinuationDefinitionCatalog.ApTgtvAYRix.GetValueOrDefault(cast.SkillId)?.xVZgmtLmRFq() ?? false;
		bool flag2 = cast.SkillId == 3268;
		if (!flag2)
		{
			int? implicitPhase = cast.ImplicitPhase;
			if (implicitPhase.HasValue && implicitPhase.GetValueOrDefault() > 0 && (!flag || value.SvfELgK1kOL()))
			{
				return cast;
			}
		}
		SkillCastEvent skillCastEvent = cast with
		{
			ImplicitPhase = value.edbE5Abmb2v(),
			ImplicitContinuation = value.km7E5zTbBof(),
			ContinuationPhaseUnknown = value.SvfELgK1kOL(),
			IsImplicitExpiry = value.BNyELEyYcbo(),
			ShowActivePhase = !flag2,
			SuppressContinuationCast = value.iChELPvZaBU()
		};
		skillCastEvent.lrlgY3v39MF(value.fe3ELxGJUMS());
		skillCastEvent.ContinuationKind = ((value.km7E5zTbBof() && (flag2 || cast.SkillId == 614)) ? BroadcastContinuationKind.ContinuousSkill : cast.ContinuationKind);
		return skillCastEvent;
	}

	public bool IsConfirmedContinuation(AttackResInfo action, int order) =>
		MkigC6aFiMM.TryGetValue(ReadoutKey(action, order), out var readout) &&
		readout.km7E5zTbBof() && !readout.SvfELgK1kOL() && readout.edbE5Abmb2v() > 0;

	internal bool KX8gwRO20Jt(AttackResInfo action, int order) =>
		MkigC6aFiMM.TryGetValue(ReadoutKey(action, order), out var readout) &&
		readout.edbE5Abmb2v() == 1 && !readout.km7E5zTbBof() &&
		!readout.SvfELgK1kOL() && !readout.iChELPvZaBU();

	private static (int, Pet, uint) ReadoutKey(AttackResInfo action, int order) =>
		(order, new Pet(action.OffenseId, action.OffenseIndex), action.SkillId);

	private bool fTVgwQbvN5T(AttackResInfo action, AttackResInfo[] attacks, int order, Pet pet)
	{
		if (action.SkillType != 1 || action.IsMiss)
			return false;
		if (action.SkillId == 3700)
			return p2KgtAmFcKI(action);

		var targetEffects = action.AttackAffects.Where(effect =>
			effect.Id == action.DefenseId && effect.Index == action.DefenseIndex);
		uint owner = pet.mwPErNYnf7U();
		byte index = pet.VBQErkZ1GMD();
		if (action.SkillId != 3918)
		{
			var first = action.AttackAffects.FirstOrDefault();
			return first is { IsPp: true } && first.Id == owner && first.Index == index &&
				targetEffects.Any(effect => effect.HpVar.HitTimes > 0);
		}

		if (action.MyProxy == 0 || !targetEffects.Any(effect => effect.HpVar.HpV < 0))
			return false;
		for (int i = order - 2; i >= 0; i--)
		{
			var previous = attacks[i];
			if (previous.OffenseId == owner && previous.OffenseIndex == index)
				return action.MyProxy > previous.MyProxy;
			if (previous.DefenseId == owner && previous.DefenseIndex == index)
				return action.MyProxy > previous.OtherProxy;
		}
		return gRRgtZ5hfbe(pet) is { FieldStatusKnown: true } state && action.MyProxy > state.Proxy;
	}

	internal bool lNSgwNEUCP1(AttackResInfo action, int order)
	{
		if (!IsConfirmedContinuation(action, order))
			return false;
		var definition = ContinuationDefinitionCatalog.ApTgtvAYRix.GetValueOrDefault(action.SkillId);
		return definition != null && !definition.V0mgtb5Vjgi() && definition.EU7gtLS1yyi() is { Length: 0 };
	}

	internal bool nCWgw2FZXrQ(AttackResInfo action, uint round, FightResult? frame = null)
	{
		var pet = new Pet(action.OffenseId, action.OffenseIndex);
		if (action.SkillType != 1 || round < Qk1gC4l4I8c || round > Qk1gC4l4I8c + 1 ||
			v3EgC0ndTdd.GetValueOrDefault(action.OffenseId) != action.OffenseIndex ||
			olvgCETFpRv.GetValueOrDefault(pet) <= 0 ||
			(action.OffenseId == mg7gwsyPyhx.MyUin &&
			 mg7gwsyPyhx.GetActionRequestTracker().HasMatchingAck(round, action.OffenseIndex, action.SkillId)))
			return false;

		bool hasEarlierCast = false;
		if (frame != null)
		{
			var attacks = frame.Blocks.Select(block => block.Value).OfType<AttackResInfo>();
			var laterAttacks = attacks.SkipWhile(head => head != action).Skip(1);
			hasEarlierCast = action is { SkillId: 3491, Weather: 16, SkillBgFlag: 3 } &&
				attacks.TakeWhile(head => head != action).Any(head =>
					head.SkillType == 1 && head.SkillId != action.SkillId &&
					head.OffenseId == action.OffenseId && head.OffenseIndex == action.OffenseIndex &&
					head.Weather == action.Weather && head.SkillBgFlag == action.SkillBgFlag && spvgtUy0MTh(head));
			if ((action.SkillId == 2106 && MDGgwr43373(action, laterAttacks)) ||
				(action.SkillId == 2103 && xLJgw55ge4l(action, laterAttacks)))
				return false;
			if (action.SkillId == 3676 && sFegwSDgtHn(action, attacks))
				return true;
		}

		if (SsLgwxp4gQU(action) || H3agtzVyIB7(action))
			return true;

		return FSVgwTxZ0VL.TryGetValue((pet, action.SkillId), out var cycle) &&
			cycle.DDEE5HcO9vh() < round &&
			ContinuationDefinitionCatalog.ApTgtvAYRix.TryGetValue(action.SkillId, out var definition) &&
			!definition.f5QgtM8dZwZ() && !N28gtQnwnYa(cycle, definition, round) &&
			(!JgvgwDsmdNa(action) || IQSgwJt8c7w(action, pet, cycle, definition, round)) &&
			(!to6gwLfkXdj(action) || hasEarlierCast) &&
			!A0wgwcUC5vr(action) && !paggwMLHFJu(action) && !qRZgt1jw3KE(action, round);
	}
}
