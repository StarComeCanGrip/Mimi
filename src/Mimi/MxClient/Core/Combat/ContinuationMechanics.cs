using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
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

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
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

		static Cycle()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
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

		static Readout()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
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

		static PartialCast()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope100_0
	{
		public Pet QTAE8Wr6PGi;

		public AttackResInfo RKDE8qGZoAf;

		public ContinuationMechanics Tm8E8vAmTiB;

		static CallbackScope100_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope101_0
	{
		public AttackResInfo IoKE8ZpjIhH;

		public Pet BJZE8UgdQXr;

		public int Pu3E8mVxoC0;

		public byte[] Iu9E8tkxUKn;

		static CallbackScope101_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope102_0
	{
		public int zN3E8h32K7t;

		public Pet K6iE8XdcOuc;

		public int QHWE8RwbpHO;

		public SpiritState Ss4E8QY5qLh;

		static CallbackScope102_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope104_0
	{
		public ContinuationMechanics b2UE8ku6SlA;

		public SpiritState KodE8p5rOHo;

		static CallbackScope104_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope106_0
	{
		public AttackResInfo ofFE8TJ7Mgg;

		static CallbackScope106_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope106_1
	{
		public AttackResInfo NmoE8fns0OG;

		static CallbackScope106_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope107_0
	{
		public Pet JYOEObQ72O7;

		static CallbackScope107_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope108_0
	{
		public AttackResInfo lOeEOgEYkYf;

		static CallbackScope108_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope109_0
	{
		public AttackResInfo jAeEOEB3juF;

		static CallbackScope109_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope110_0
	{
		public AttackResInfo CJtEOKA0lJj;

		static CallbackScope110_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope110_1
	{
		public Pet qq1EOGJlKHk;

		public (uint, int, byte[]) jJrEO63CKro;

		public int ECSEOo57DIb;

		static CallbackScope110_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope110_2
	{
		public AttackAffect byHEOSERpJX;

		public CallbackScope110_1 elcEOxr0PSR;

		static CallbackScope110_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope111_0
	{
		public AttackResInfo a4PEOLq63qD;

		static CallbackScope111_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope114_0
	{
		public Pet zlFEOYGpurq;

		public bool QMsEO4s0J2e;

		static CallbackScope114_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope119_0
	{
		public AttackResInfo WCCEO3E2DlV;

		static CallbackScope119_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope122_0
	{
		public AttackResInfo z4xEOl9Vn0b;

		static CallbackScope122_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope122_1
	{
		public Pet FqgEOwEPELh;

		public AttackResInfo mmBEOCO4Mi3;

		public ContinuationMechanics uyTEOhHdT6M;

		static CallbackScope122_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope122_2
	{
		public AttackResInfo KpFEORLowfC;

		static CallbackScope122_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope130_0
	{
		public uint a1eEONnZK4J;

		static CallbackScope130_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope136_0
	{
		public AttackResInfo bH0EOkaH3cX;

		static CallbackScope136_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope138_0
	{
		public AttackResInfo KnlEO107KMn;

		public ContinuationMechanics tYuEOfdvvcB;

		static CallbackScope138_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope60_0
	{
		public AttackResInfo N9kEDbQg22s;

		public ContinuationMechanics j0qEDyJYNiG;

		static CallbackScope60_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope64_0
	{
		public AttackResInfo VFnED0W9kBw;

		static CallbackScope64_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope65_0
	{
		public AttackResInfo JF6EDK3vjNa;

		static CallbackScope65_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope70_0
	{
		public AttackResInfo vVAEDGL8tm8;

		static CallbackScope70_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope75_0
	{
		public ContinuationMechanics WXwEDMgIq3g;

		public Pet yhcEDSIZhSd;

		static CallbackScope75_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope76_0
	{
		public AttackResInfo Q4cEDcFL5hl;

		static CallbackScope76_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope78_0
	{
		public AttackResInfo rOcEDOXfvly;

		static CallbackScope78_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope79_0
	{
		public AttackResInfo gnbEDdJEJZr;

		static CallbackScope79_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope82_0
	{
		public AttackResInfo WsCEDepoWVY;

		static CallbackScope82_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope83_0
	{
		public AttackResInfo svDEDFZxPcD;

		static CallbackScope83_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope85_0
	{
		public AttackResInfo tTiEDnEG2YQ;

		static CallbackScope85_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope87_0
	{
		public AttackResInfo I8GED3mtARv;

		static CallbackScope87_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope88_0
	{
		public AttackResInfo kvIEDl8V3cs;

		static CallbackScope88_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope89_0
	{
		public AttackResInfo OwSEDW9ZeJt;

		static CallbackScope89_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope91_0
	{
		public AttackResInfo xJJEDBMrgha;

		static CallbackScope91_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope93_0
	{
		public AttackResInfo oQZEDtpjCAf;

		static CallbackScope93_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope93_1
	{
		public AttackResInfo F91EDhy2gKS;

		static CallbackScope93_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope95_0
	{
		public AttackResInfo Pa0EDQCadI0;

		public SpiritState VQdEDNUquJu;

		static CallbackScope95_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_0
	{
		public Pet DfdEDsRTmkT;

		public int l7HEDTwkMNF;

		public byte[] Mp1EDApHJT0;

		static CallbackScope96_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope97_0
	{
		public AttackResInfo UgMEJgWQisy;

		public Pet x0nEJHNShKF;

		public AttackAffect KLuEJ068pF0;

		public byte[] K0bEJEVxpta;

		static CallbackScope97_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope98_0
	{
		public AttackResInfo zjlEJr8elAE;

		static CallbackScope98_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope99_0
	{
		public AttackResInfo GBOEJO3U24o;

		static CallbackScope99_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class FarCloudEndingsIterator : IEnumerable<ContinuationEffectNotice>, IEnumerable, IEnumerator<ContinuationEffectNotice>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private ContinuationEffectNotice _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public ContinuationMechanics _003C_003E4__this;

		private int order;

		public int _003C_003E3__order;

		private bool roundClosed;

		public bool _003C_003E3__roundClosed;

		private Dictionary<uint, byte>.Enumerator _003C_003E7__wrap1;

		ContinuationEffectNotice IEnumerator<ContinuationEffectNotice>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public FarCloudEndingsIterator(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num != -3 && num != 1)
			{
				return;
			}
			try
			{
			}
			finally
			{
				_003C_003Em__Finally1();
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				ContinuationMechanics continuationMechanics = _003C_003E4__this;
				switch (num)
				{
				case 0:
					_003C_003E1__state = -1;
					if (continuationMechanics.Or5gCO4gyWT)
					{
						FightSettlementContext dbmgCdBY10V = continuationMechanics.dbmgCdBY10V;
						if (dbmgCdBY10V == null || !dbmgCdBY10V.ghFgUQqgkFF())
						{
							_003C_003E7__wrap1 = continuationMechanics.v3EgC0ndTdd.GetEnumerator();
							_003C_003E1__state = -3;
							break;
						}
					}
					return false;
				case 1:
					_003C_003E1__state = -3;
					break;
				default:
					return false;
				}
				while (_003C_003E7__wrap1.MoveNext())
				{
					_003C_003E7__wrap1.Current.Deconstruct(out var key, out var value);
					uint p_ = key;
					byte p_2 = value;
					ContinuationEffectNotice continuationEffectNotice = continuationMechanics.I5ggwtSLa6Q(new Pet(p_, p_2), order, roundClosed);
					if ((object)continuationEffectNotice != null)
					{
						_003C_003E2__current = continuationEffectNotice;
						_003C_003E1__state = 1;
						return true;
					}
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap1 = default(Dictionary<uint, byte>.Enumerator);
				return false;
			}
			catch
			{
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			return MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap1).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<ContinuationEffectNotice> IEnumerable<ContinuationEffectNotice>.GetEnumerator()
		{
			FarCloudEndingsIterator farCloudEndingsIterator;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				farCloudEndingsIterator = this;
			}
			else
			{
				farCloudEndingsIterator = new FarCloudEndingsIterator(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			farCloudEndingsIterator.order = _003C_003E3__order;
			farCloudEndingsIterator.roundClosed = _003C_003E3__roundClosed;
			return farCloudEndingsIterator;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<ContinuationEffectNotice>)this).GetEnumerator();
		}

		static FarCloudEndingsIterator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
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
		CallbackScope60_0 CS_0024_003C_003E8__locals7 = new CallbackScope60_0();
		CS_0024_003C_003E8__locals7.N9kEDbQg22s = P_0;
		CS_0024_003C_003E8__locals7.j0qEDyJYNiG = this;
		if (!CS_0024_003C_003E8__locals7.N9kEDbQg22s.IsMiss)
		{
			return CS_0024_003C_003E8__locals7.N9kEDbQg22s.AttackAffects.Any((AttackAffect f) => f.HpVar.HitTimes > 0 || (!f.IsPp && f.HpVar.HpV != 0) || (f.HasAllHp && (CS_0024_003C_003E8__locals7.N9kEDbQg22s.SkillId != 2683 || CS_0024_003C_003E8__locals7.N9kEDbQg22s.SkillType != 5 || CS_0024_003C_003E8__locals7.j0qEDyJYNiG.peugtmudqpZ(f, P_1: true))) || f.BuffVars.Count > 0 || f.ImmunityVars.Count > 0 || f.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0));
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
		CallbackScope64_0 CS_0024_003C_003E8__locals14 = new CallbackScope64_0();
		CS_0024_003C_003E8__locals14.VFnED0W9kBw = P_0;
		if (CS_0024_003C_003E8__locals14.VFnED0W9kBw != null && CS_0024_003C_003E8__locals14.VFnED0W9kBw.SkillId == 2106 && CS_0024_003C_003E8__locals14.VFnED0W9kBw.SkillType == 1 && CS_0024_003C_003E8__locals14.VFnED0W9kBw.IsHurt && CS_0024_003C_003E8__locals14.VFnED0W9kBw.Weather == 22 && (CS_0024_003C_003E8__locals14.VFnED0W9kBw.SkillBgFlag == 6 || (CS_0024_003C_003E8__locals14.VFnED0W9kBw.SkillBgFlag == 3 && CS_0024_003C_003E8__locals14.VFnED0W9kBw.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals14.VFnED0W9kBw.OffenseId && f.Index == CS_0024_003C_003E8__locals14.VFnED0W9kBw.OffenseIndex && f.IsPp && f.PpVar.Length == 4))))
		{
			return CS_0024_003C_003E8__locals14.VFnED0W9kBw.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals14.VFnED0W9kBw.DefenseId && f.Index == CS_0024_003C_003E8__locals14.VFnED0W9kBw.DefenseIndex && f.IsPp && f.PpVar.Length == 4);
		}
		return false;
	}

	private static bool gHGgthKxA5Q(AttackResInfo P_0)
	{
		CallbackScope65_0 CS_0024_003C_003E8__locals11 = new CallbackScope65_0();
		CS_0024_003C_003E8__locals11.JF6EDK3vjNa = P_0;
		if (CS_0024_003C_003E8__locals11.JF6EDK3vjNa.SkillType == 1 && CS_0024_003C_003E8__locals11.JF6EDK3vjNa.SkillId == 1581 && CS_0024_003C_003E8__locals11.JF6EDK3vjNa.MyIntensify == byte.MaxValue && CS_0024_003C_003E8__locals11.JF6EDK3vjNa.OtherIntensify == byte.MaxValue && CS_0024_003C_003E8__locals11.JF6EDK3vjNa.AttackAffects.Any((AttackAffect f) => !f.IsPp && f.Id == CS_0024_003C_003E8__locals11.JF6EDK3vjNa.OffenseId && f.Index == CS_0024_003C_003E8__locals11.JF6EDK3vjNa.OffenseIndex))
		{
			return CS_0024_003C_003E8__locals11.JF6EDK3vjNa.AttackAffects.Any((AttackAffect f) => !f.IsPp && f.Id == CS_0024_003C_003E8__locals11.JF6EDK3vjNa.DefenseId && f.Index == CS_0024_003C_003E8__locals11.JF6EDK3vjNa.DefenseIndex);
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
		CallbackScope70_0 CS_0024_003C_003E8__locals24 = new CallbackScope70_0();
		CS_0024_003C_003E8__locals24.vVAEDGL8tm8 = P_0;
		int num = ((vqJgCr12klh.Contains(CS_0024_003C_003E8__locals24.vVAEDGL8tm8) || HIWgtCEv9ZR(CS_0024_003C_003E8__locals24.vVAEDGL8tm8) || (CS_0024_003C_003E8__locals24.vVAEDGL8tm8.SkillId == 3496 && to6gwLfkXdj(CS_0024_003C_003E8__locals24.vVAEDGL8tm8))) ? 1 : (ImplicitContinuationCatalog.O6gHDthHPC4(CS_0024_003C_003E8__locals24.vVAEDGL8tm8) ? 1 : 0));
		bool flag = (byte)num != 0;
		if (!flag)
		{
			bool flag2 = TK7gtNmqH78(CS_0024_003C_003E8__locals24.vVAEDGL8tm8);
			if (flag2)
			{
				bool flag3 = spvgtUy0MTh(CS_0024_003C_003E8__locals24.vVAEDGL8tm8) || (CS_0024_003C_003E8__locals24.vVAEDGL8tm8.SkillId == 3911 && !CS_0024_003C_003E8__locals24.vVAEDGL8tm8.IsMiss && (CS_0024_003C_003E8__locals24.vVAEDGL8tm8.AttackAffects.Count == 0 || (CS_0024_003C_003E8__locals24.vVAEDGL8tm8.IsHurt && CombatModel.t4ggvr3bS3v(CS_0024_003C_003E8__locals24.vVAEDGL8tm8) && CS_0024_003C_003E8__locals24.vVAEDGL8tm8.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals24.vVAEDGL8tm8.OffenseId && f.Index == CS_0024_003C_003E8__locals24.vVAEDGL8tm8.OffenseIndex && f.PpVar.Length == 4))));
				if (!flag3)
				{
					uint skillId = CS_0024_003C_003E8__locals24.vVAEDGL8tm8.SkillId;
					bool flag4 = ((skillId == 1805 || skillId == 1840 || skillId == 2385) ? true : false);
					flag3 = flag4 && QlagtpL8PAN(CS_0024_003C_003E8__locals24.vVAEDGL8tm8);
				}
				flag2 = flag3 || (CS_0024_003C_003E8__locals24.vVAEDGL8tm8.SkillId == 1426 && CS_0024_003C_003E8__locals24.vVAEDGL8tm8.AttackAffects.Count == 0 && !CS_0024_003C_003E8__locals24.vVAEDGL8tm8.IsMiss) || j26gtwEmxlo(CS_0024_003C_003E8__locals24.vVAEDGL8tm8) || ImplicitContinuationCatalog.R9nHDm9Mgi4(CS_0024_003C_003E8__locals24.vVAEDGL8tm8) || (ContinuationDefinitionCatalog.ApTgtvAYRix.GetValueOrDefault(CS_0024_003C_003E8__locals24.vVAEDGL8tm8.SkillId)?.z9wgtccb3MF() ?? false);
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
		CallbackScope75_0 CS_0024_003C_003E8__locals8 = new CallbackScope75_0();
		CS_0024_003C_003E8__locals8.WXwEDMgIq3g = this;
		if (!TK7gtNmqH78(P_0))
		{
			return false;
		}
		if (!Y3Ggt2Twnrc(P_0))
		{
			CS_0024_003C_003E8__locals8.yhcEDSIZhSd = new Pet(P_0.DefenseId, P_0.DefenseIndex);
			if (P_0.IsHurt && Cbqgtj10kyl(CS_0024_003C_003E8__locals8.yhcEDSIZhSd.mwPErNYnf7U()) && CS_0024_003C_003E8__locals8.yhcEDSIZhSd.mwPErNYnf7U() != P_0.OffenseId && P_0.AttackAffects.Any((AttackAffect e) => e.IsPp && e.PpVar.Length == 4 && e.Id == CS_0024_003C_003E8__locals8.yhcEDSIZhSd.mwPErNYnf7U() && e.Index == CS_0024_003C_003E8__locals8.yhcEDSIZhSd.VBQErkZ1GMD()))
			{
				if (P_0.SkillId != 1841)
				{
					return kpBgttksG68(P_0, CS_0024_003C_003E8__locals8.yhcEDSIZhSd, P_2: true);
				}
				return true;
			}
			return false;
		}
		if (!P_0.IsMiss && P_0.AttackAffects.Count != 0)
		{
			return P_0.AttackAffects.Any((AttackAffect e) => !e.HasAllHp || e.HpVar.HitTimes > 0 || e.BuffVars.Count > 0 || e.ImmunityVars.Count > 0 || e.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0) || CS_0024_003C_003E8__locals8.WXwEDMgIq3g.peugtmudqpZ(e));
		}
		return true;
	}

	private static bool p2KgtAmFcKI(AttackResInfo P_0)
	{
		CallbackScope76_0 CS_0024_003C_003E8__locals7 = new CallbackScope76_0();
		CS_0024_003C_003E8__locals7.Q4cEDcFL5hl = P_0;
		AttackAffect attackAffect = CS_0024_003C_003E8__locals7.Q4cEDcFL5hl.AttackAffects.FirstOrDefault();
		if (attackAffect != null && attackAffect.IsPp && attackAffect.Id == CS_0024_003C_003E8__locals7.Q4cEDcFL5hl.OffenseId && attackAffect.Index == CS_0024_003C_003E8__locals7.Q4cEDcFL5hl.OffenseIndex)
		{
			AttackAffect[] array = CS_0024_003C_003E8__locals7.Q4cEDcFL5hl.AttackAffects.Where(delegate(AttackAffect e)
			{
				if (e.Id == CS_0024_003C_003E8__locals7.Q4cEDcFL5hl.DefenseId && e.Index == CS_0024_003C_003E8__locals7.Q4cEDcFL5hl.DefenseIndex)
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
		CallbackScope78_0 CS_0024_003C_003E8__locals16 = new CallbackScope78_0();
		CS_0024_003C_003E8__locals16.rOcEDOXfvly = P_0;
		if (CS_0024_003C_003E8__locals16.rOcEDOXfvly != null && CS_0024_003C_003E8__locals16.rOcEDOXfvly.SkillId == 2045 && CS_0024_003C_003E8__locals16.rOcEDOXfvly.SkillType == 1 && !CS_0024_003C_003E8__locals16.rOcEDOXfvly.IsMiss && CS_0024_003C_003E8__locals16.rOcEDOXfvly.IsHurt && CS_0024_003C_003E8__locals16.rOcEDOXfvly.AttackAffects.Any(delegate(AttackAffect e)
		{
			if (e.Id == CS_0024_003C_003E8__locals16.rOcEDOXfvly.OffenseId && e.Index == CS_0024_003C_003E8__locals16.rOcEDOXfvly.OffenseIndex)
			{
				HpVar hpVar = e.HpVar;
				if ((object)hpVar != null && hpVar.HitTimes > 0)
				{
					return hpVar.HpV == 100;
				}
				return false;
			}
			return false;
		}) && CS_0024_003C_003E8__locals16.rOcEDOXfvly.AttackAffects.Any((AttackAffect e) => e.Id == CS_0024_003C_003E8__locals16.rOcEDOXfvly.DefenseId && e.Index == CS_0024_003C_003E8__locals16.rOcEDOXfvly.DefenseIndex && e.HpVar.HpV < 0) && CS_0024_003C_003E8__locals16.rOcEDOXfvly.AttackAffects.Any((AttackAffect e) => e.Id == CS_0024_003C_003E8__locals16.rOcEDOXfvly.OffenseId && e.HasAllHp))
		{
			return CS_0024_003C_003E8__locals16.rOcEDOXfvly.AttackAffects.Any((AttackAffect e) => e.Id == CS_0024_003C_003E8__locals16.rOcEDOXfvly.DefenseId && e.HasAllHp);
		}
		return false;
	}

	private static bool H3agtzVyIB7(AttackResInfo P_0)
	{
		CallbackScope79_0 CS_0024_003C_003E8__locals16 = new CallbackScope79_0();
		CS_0024_003C_003E8__locals16.gnbEDdJEJZr = P_0;
		if (CS_0024_003C_003E8__locals16.gnbEDdJEJZr != null && CS_0024_003C_003E8__locals16.gnbEDdJEJZr.SkillType == 1 && CS_0024_003C_003E8__locals16.gnbEDdJEJZr.SkillId == 3496 && CS_0024_003C_003E8__locals16.gnbEDdJEJZr.Weather == 0 && !CS_0024_003C_003E8__locals16.gnbEDdJEJZr.IsMiss && CS_0024_003C_003E8__locals16.gnbEDdJEJZr.OffenseId != CS_0024_003C_003E8__locals16.gnbEDdJEJZr.DefenseId && !to6gwLfkXdj(CS_0024_003C_003E8__locals16.gnbEDdJEJZr))
		{
			int num = CS_0024_003C_003E8__locals16.gnbEDdJEJZr.AttackAffects.FindIndex(delegate(AttackAffect f)
			{
				if (f.Id == CS_0024_003C_003E8__locals16.gnbEDdJEJZr.DefenseId && f.Index == CS_0024_003C_003E8__locals16.gnbEDdJEJZr.DefenseIndex)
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
			IEnumerable<AttackAffect> source = from f in CS_0024_003C_003E8__locals16.gnbEDdJEJZr.AttackAffects.Take((num < 0) ? CS_0024_003C_003E8__locals16.gnbEDdJEJZr.AttackAffects.Count : num)
				where f.Id == CS_0024_003C_003E8__locals16.gnbEDdJEJZr.OffenseId && f.Index == CS_0024_003C_003E8__locals16.gnbEDdJEJZr.OffenseIndex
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
		CallbackScope82_0 CS_0024_003C_003E8__locals12 = new CallbackScope82_0();
		CS_0024_003C_003E8__locals12.WsCEDepoWVY = P_0;
		if (CS_0024_003C_003E8__locals12.WsCEDepoWVY != null && CS_0024_003C_003E8__locals12.WsCEDepoWVY.SkillId == 1818 && CS_0024_003C_003E8__locals12.WsCEDepoWVY.SkillType == 1 && !CS_0024_003C_003E8__locals12.WsCEDepoWVY.IsMiss && CS_0024_003C_003E8__locals12.WsCEDepoWVY.MyProxy == 100 && CS_0024_003C_003E8__locals12.WsCEDepoWVY.AttackAffects.Any((AttackAffect effect) => effect.Id == CS_0024_003C_003E8__locals12.WsCEDepoWVY.OffenseId && effect.Index == CS_0024_003C_003E8__locals12.WsCEDepoWVY.OffenseIndex && effect.ProVars.Pd == 2))
		{
			return CS_0024_003C_003E8__locals12.WsCEDepoWVY.AttackAffects.Any((AttackAffect effect) => effect.Id == CS_0024_003C_003E8__locals12.WsCEDepoWVY.OffenseId && effect.Index == CS_0024_003C_003E8__locals12.WsCEDepoWVY.OffenseIndex && effect.ProVars.Md == 1);
		}
		return false;
	}

	private bool lWbgwH2bin1(AttackResInfo P_0)
	{
		CallbackScope83_0 CS_0024_003C_003E8__locals15 = new CallbackScope83_0();
		CS_0024_003C_003E8__locals15.svDEDFZxPcD = P_0;
		if (CS_0024_003C_003E8__locals15.svDEDFZxPcD.DefenseId == CS_0024_003C_003E8__locals15.svDEDFZxPcD.OffenseId || v3EgC0ndTdd.GetValueOrDefault(CS_0024_003C_003E8__locals15.svDEDFZxPcD.DefenseId) != CS_0024_003C_003E8__locals15.svDEDFZxPcD.DefenseIndex || olvgCETFpRv.GetValueOrDefault(new Pet(CS_0024_003C_003E8__locals15.svDEDFZxPcD.DefenseId, CS_0024_003C_003E8__locals15.svDEDFZxPcD.DefenseIndex)) <= 0)
		{
			return false;
		}
		if (CS_0024_003C_003E8__locals15.svDEDFZxPcD.AttackAffects.Count > 0)
		{
			return CS_0024_003C_003E8__locals15.svDEDFZxPcD.AttackAffects.All(delegate(AttackAffect effect)
			{
				if (effect.Id == CS_0024_003C_003E8__locals15.svDEDFZxPcD.DefenseId && effect.Index == CS_0024_003C_003E8__locals15.svDEDFZxPcD.DefenseIndex && !effect.IsPp)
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
		if (CS_0024_003C_003E8__locals15.svDEDFZxPcD.IsHurt && !CS_0024_003C_003E8__locals15.svDEDFZxPcD.IsMiss)
		{
			SpiritState spiritState = gRRgtZ5hfbe(new Pet(CS_0024_003C_003E8__locals15.svDEDFZxPcD.DefenseId, CS_0024_003C_003E8__locals15.svDEDFZxPcD.DefenseIndex));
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
		CallbackScope85_0 CS_0024_003C_003E8__locals5 = new CallbackScope85_0();
		CS_0024_003C_003E8__locals5.tTiEDnEG2YQ = P_0;
		return CS_0024_003C_003E8__locals5.tTiEDnEG2YQ.AttackAffects.Any(delegate(AttackAffect affect)
		{
			bool flag = !affect.IsPp && affect.Id == CS_0024_003C_003E8__locals5.tTiEDnEG2YQ.DefenseId && affect.Index == CS_0024_003C_003E8__locals5.tTiEDnEG2YQ.DefenseIndex && affect.HpVar.HitTimes > 0;
			if (flag)
			{
				bool flag2;
				if (CS_0024_003C_003E8__locals5.tTiEDnEG2YQ.SkillId != 2733)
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
		CallbackScope87_0 CS_0024_003C_003E8__locals10 = new CallbackScope87_0();
		CS_0024_003C_003E8__locals10.I8GED3mtARv = P_0;
		if (CS_0024_003C_003E8__locals10.I8GED3mtARv != null && CS_0024_003C_003E8__locals10.I8GED3mtARv.SkillId == 3405 && CS_0024_003C_003E8__locals10.I8GED3mtARv.SkillType == 5 && CS_0024_003C_003E8__locals10.I8GED3mtARv.IsHurt && !CS_0024_003C_003E8__locals10.I8GED3mtARv.IsMiss && CS_0024_003C_003E8__locals10.I8GED3mtARv.Weather == 0 && CS_0024_003C_003E8__locals10.I8GED3mtARv.SkillBgFlag == 0)
		{
			return CS_0024_003C_003E8__locals10.I8GED3mtARv.AttackAffects.All(delegate(AttackAffect effect)
			{
				if (U8Sgwu0csxY(CS_0024_003C_003E8__locals10.I8GED3mtARv, effect) && effect.ProVars == new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0))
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
		CallbackScope88_0 CS_0024_003C_003E8__locals11 = new CallbackScope88_0();
		CS_0024_003C_003E8__locals11.kvIEDl8V3cs = P_0;
		if (CS_0024_003C_003E8__locals11.kvIEDl8V3cs != null && CS_0024_003C_003E8__locals11.kvIEDl8V3cs.SkillId == 3813 && CS_0024_003C_003E8__locals11.kvIEDl8V3cs.SkillType == 5 && CS_0024_003C_003E8__locals11.kvIEDl8V3cs.Weather == 0 && CS_0024_003C_003E8__locals11.kvIEDl8V3cs.SkillBgFlag == 0)
		{
			List<AttackAffect> attackAffects = CS_0024_003C_003E8__locals11.kvIEDl8V3cs.AttackAffects;
			if (attackAffects != null && attackAffects.Count == 1)
			{
				AttackAffect attackAffect = CS_0024_003C_003E8__locals11.kvIEDl8V3cs.AttackAffects[0];
				if (attackAffect != null && !attackAffect.IsPp)
				{
					HpVar hpVar = attackAffect.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes == 0 && hpVar.HpV == 0 && U8Sgwu0csxY(CS_0024_003C_003E8__locals11.kvIEDl8V3cs, attackAffect) && attackAffect.ProVars == new SpiritProps(0, 0, 0, 0, -1, 0, 0, 0))
					{
						return P_1.Any((AttackResInfo head) => head.OffenseId == CS_0024_003C_003E8__locals11.kvIEDl8V3cs.OffenseId && head.OffenseIndex == CS_0024_003C_003E8__locals11.kvIEDl8V3cs.OffenseIndex && Ye2gwGnkdGw(head));
					}
				}
			}
		}
		return false;
	}

	private static bool Ye2gwGnkdGw(AttackResInfo P_0)
	{
		CallbackScope89_0 CS_0024_003C_003E8__locals6 = new CallbackScope89_0();
		CS_0024_003C_003E8__locals6.OwSEDW9ZeJt = P_0;
		if (CS_0024_003C_003E8__locals6.OwSEDW9ZeJt.SkillType == 1 && CS_0024_003C_003E8__locals6.OwSEDW9ZeJt.SkillId != 3813)
		{
			return CS_0024_003C_003E8__locals6.OwSEDW9ZeJt.AttackAffects.Any((AttackAffect effect) => effect.Id == CS_0024_003C_003E8__locals6.OwSEDW9ZeJt.OffenseId && effect.Index == CS_0024_003C_003E8__locals6.OwSEDW9ZeJt.OffenseIndex && effect.ProVars.Ve == 1);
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
		CallbackScope91_0 CS_0024_003C_003E8__locals14 = new CallbackScope91_0();
		CS_0024_003C_003E8__locals14.xJJEDBMrgha = P_0;
		if (CS_0024_003C_003E8__locals14.xJJEDBMrgha != null && CS_0024_003C_003E8__locals14.xJJEDBMrgha.SkillId == 2997 && CS_0024_003C_003E8__locals14.xJJEDBMrgha.SkillType == 1 && CS_0024_003C_003E8__locals14.xJJEDBMrgha.IsHurt && !CS_0024_003C_003E8__locals14.xJJEDBMrgha.IsMiss && CS_0024_003C_003E8__locals14.xJJEDBMrgha.Weather == 4 && CS_0024_003C_003E8__locals14.xJJEDBMrgha.SkillBgFlag == 6)
		{
			if (CS_0024_003C_003E8__locals14.xJJEDBMrgha.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals14.xJJEDBMrgha.OffenseId && f.Index == CS_0024_003C_003E8__locals14.xJJEDBMrgha.OffenseIndex && f.ProVars.Pa == -1))
			{
				return true;
			}
			if ((object)cycle != null && cycle.DasE5G47ULA() == 2 && !cycle.nOKE5cbLWer() && cycle.kvkE5ujx5JF() + 1 == P_2)
			{
				return CS_0024_003C_003E8__locals14.xJJEDBMrgha.AttackAffects.Any(delegate(AttackAffect f)
				{
					if (f.Id == CS_0024_003C_003E8__locals14.xJJEDBMrgha.DefenseId && f.Index == CS_0024_003C_003E8__locals14.xJJEDBMrgha.DefenseIndex)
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
		CallbackScope93_0 CS_0024_003C_003E8__locals34 = new CallbackScope93_0();
		CS_0024_003C_003E8__locals34.oQZEDtpjCAf = P_0;
		if (CS_0024_003C_003E8__locals34.oQZEDtpjCAf != null && CS_0024_003C_003E8__locals34.oQZEDtpjCAf.SkillId == 3676 && CS_0024_003C_003E8__locals34.oQZEDtpjCAf.SkillType == 1 && CS_0024_003C_003E8__locals34.oQZEDtpjCAf.IsHurt && CS_0024_003C_003E8__locals34.oQZEDtpjCAf.AttackAffects.Any(delegate(AttackAffect e)
		{
			if (e.Id != CS_0024_003C_003E8__locals34.oQZEDtpjCAf.OffenseId || e.Index != CS_0024_003C_003E8__locals34.oQZEDtpjCAf.OffenseIndex || !e.IsPp)
			{
				if (e.Id == CS_0024_003C_003E8__locals34.oQZEDtpjCAf.DefenseId && e.Index == CS_0024_003C_003E8__locals34.oQZEDtpjCAf.DefenseIndex)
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
			return P_1.TakeWhile((AttackResInfo h) => h != CS_0024_003C_003E8__locals34.oQZEDtpjCAf).Any(delegate(AttackResInfo h)
			{
				CallbackScope93_1 CS_0024_003C_003E8__locals35 = new CallbackScope93_1();
				CS_0024_003C_003E8__locals35.F91EDhy2gKS = h;
				return CS_0024_003C_003E8__locals35.F91EDhy2gKS.OffenseId == CS_0024_003C_003E8__locals34.oQZEDtpjCAf.OffenseId && CS_0024_003C_003E8__locals35.F91EDhy2gKS.OffenseIndex == CS_0024_003C_003E8__locals34.oQZEDtpjCAf.OffenseIndex && CS_0024_003C_003E8__locals35.F91EDhy2gKS != null && CS_0024_003C_003E8__locals35.F91EDhy2gKS.SkillId == 3673 && CS_0024_003C_003E8__locals35.F91EDhy2gKS.SkillType == 1 && !CS_0024_003C_003E8__locals35.F91EDhy2gKS.IsMiss && (ImplicitContinuationCatalog.IKCHDpgPRS6(CS_0024_003C_003E8__locals35.F91EDhy2gKS) || (CS_0024_003C_003E8__locals35.F91EDhy2gKS != null && CS_0024_003C_003E8__locals35.F91EDhy2gKS.Weather == 22 && CS_0024_003C_003E8__locals35.F91EDhy2gKS.SkillBgFlag == 6 && CS_0024_003C_003E8__locals34.oQZEDtpjCAf != null && CS_0024_003C_003E8__locals34.oQZEDtpjCAf.Weather == 22 && CS_0024_003C_003E8__locals34.oQZEDtpjCAf.SkillBgFlag == 3 && CS_0024_003C_003E8__locals35.F91EDhy2gKS.AttackAffects.Any(delegate(AttackAffect e)
				{
					if (e.Id == CS_0024_003C_003E8__locals35.F91EDhy2gKS.OffenseId && e.Index == CS_0024_003C_003E8__locals35.F91EDhy2gKS.OffenseIndex)
					{
						HpVar hpVar = e.HpVar;
						if ((object)hpVar != null && hpVar.HitTimes > 0)
						{
							return hpVar.HpV > 0;
						}
						return false;
					}
					return false;
				}) && CS_0024_003C_003E8__locals34.oQZEDtpjCAf.AttackAffects.Any((AttackAffect e) => e.Id == CS_0024_003C_003E8__locals34.oQZEDtpjCAf.OffenseId && e.Index == CS_0024_003C_003E8__locals34.oQZEDtpjCAf.OffenseIndex && e.IsPp)));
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
		CallbackScope95_0 CS_0024_003C_003E8__locals19 = new CallbackScope95_0();
		CS_0024_003C_003E8__locals19.Pa0EDQCadI0 = P_0;
		if (CS_0024_003C_003E8__locals19.Pa0EDQCadI0 != null && CS_0024_003C_003E8__locals19.Pa0EDQCadI0.SkillId == 2103 && CS_0024_003C_003E8__locals19.Pa0EDQCadI0.SkillType == 1 && CS_0024_003C_003E8__locals19.Pa0EDQCadI0.IsHurt)
		{
			CS_0024_003C_003E8__locals19.VQdEDNUquJu = gRRgtZ5hfbe(new Pet(CS_0024_003C_003E8__locals19.Pa0EDQCadI0.OffenseId, CS_0024_003C_003E8__locals19.Pa0EDQCadI0.OffenseIndex));
			if (CS_0024_003C_003E8__locals19.VQdEDNUquJu != null && CS_0024_003C_003E8__locals19.VQdEDNUquJu.MaxHp > 0 && !CS_0024_003C_003E8__locals19.Pa0EDQCadI0.AttackAffects.Any((AttackAffect e) => e.Id != CS_0024_003C_003E8__locals19.Pa0EDQCadI0.OffenseId || e.Index != CS_0024_003C_003E8__locals19.Pa0EDQCadI0.OffenseIndex || e.IsPp))
			{
				return CS_0024_003C_003E8__locals19.Pa0EDQCadI0.AttackAffects.Any(delegate(AttackAffect e)
				{
					HpVar hpVar = e.HpVar;
					return (object)hpVar != null && hpVar.HitTimes > 0 && hpVar.HpV > 0 && ((CS_0024_003C_003E8__locals19.Pa0EDQCadI0 != null && CS_0024_003C_003E8__locals19.Pa0EDQCadI0.Weather == 22 && CS_0024_003C_003E8__locals19.Pa0EDQCadI0.SkillBgFlag == 6) || e.HpVar.HpV == CS_0024_003C_003E8__locals19.VQdEDNUquJu.MaxHp * 2 / 5 || e.HpVar.HpV == CS_0024_003C_003E8__locals19.VQdEDNUquJu.MaxHp / 4);
				});
			}
		}
		return false;
	}

	private bool MDGgwr43373(AttackResInfo P_0, IEnumerable<AttackResInfo> P_1)
	{
		CallbackScope96_0 CS_0024_003C_003E8__locals20 = new CallbackScope96_0();
		if (P_0 != null && P_0.SkillId == 2106 && P_0.SkillType == 1 && P_0.IsHurt)
		{
			CS_0024_003C_003E8__locals20.DfdEDsRTmkT = new Pet(P_0.OffenseId, P_0.OffenseIndex);
			if (!HIWgtCEv9ZR(P_0))
			{
				if (VjwgCuvnKKZ.TryGetValue(CS_0024_003C_003E8__locals20.DfdEDsRTmkT, out CS_0024_003C_003E8__locals20.Mp1EDApHJT0))
				{
					SpiritState spiritState = gRRgtZ5hfbe(CS_0024_003C_003E8__locals20.DfdEDsRTmkT);
					if (spiritState != null)
					{
						CS_0024_003C_003E8__locals20.l7HEDTwkMNF = Array.IndexOf(spiritState.SkillIds, (ushort)P_0.SkillId);
						if (CS_0024_003C_003E8__locals20.l7HEDTwkMNF < 0 || CS_0024_003C_003E8__locals20.Mp1EDApHJT0[CS_0024_003C_003E8__locals20.l7HEDTwkMNF] == 0 || !P_0.AttackAffects.Any((AttackAffect e) => e.Id == CS_0024_003C_003E8__locals20.DfdEDsRTmkT.mwPErNYnf7U() && e.Index == CS_0024_003C_003E8__locals20.DfdEDsRTmkT.VBQErkZ1GMD() && e.IsPp && e.PpVar.Length == 4 && e.PpVar[CS_0024_003C_003E8__locals20.l7HEDTwkMNF] + 1 == CS_0024_003C_003E8__locals20.Mp1EDApHJT0[CS_0024_003C_003E8__locals20.l7HEDTwkMNF]))
						{
							return false;
						}
						return P_1.Any((AttackResInfo h) => h != null && h.SkillId == 2103 && h.SkillType == 1 && h.OffenseId == CS_0024_003C_003E8__locals20.DfdEDsRTmkT.mwPErNYnf7U() && h.OffenseIndex == CS_0024_003C_003E8__locals20.DfdEDsRTmkT.VBQErkZ1GMD() && h.AttackAffects.All((AttackAffect e) => e.Id == CS_0024_003C_003E8__locals20.DfdEDsRTmkT.mwPErNYnf7U() && e.Index == CS_0024_003C_003E8__locals20.DfdEDsRTmkT.VBQErkZ1GMD()) && h.AttackAffects.Any((AttackAffect e) => e.HpVar.HpV > 0) && h.AttackAffects.Any((AttackAffect e) => e.IsPp && e.PpVar.Length == 4 && e.PpVar[CS_0024_003C_003E8__locals20.l7HEDTwkMNF] == CS_0024_003C_003E8__locals20.Mp1EDApHJT0[CS_0024_003C_003E8__locals20.l7HEDTwkMNF]));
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
		CallbackScope97_0 CS_0024_003C_003E8__locals27 = new CallbackScope97_0();
		CS_0024_003C_003E8__locals27.UgMEJgWQisy = P_0;
		if (CS_0024_003C_003E8__locals27.UgMEJgWQisy == null || CS_0024_003C_003E8__locals27.UgMEJgWQisy.SkillId != 2103 || CS_0024_003C_003E8__locals27.UgMEJgWQisy.SkillType != 1 || !CS_0024_003C_003E8__locals27.UgMEJgWQisy.IsHurt || !CS_0024_003C_003E8__locals27.UgMEJgWQisy.AttackAffects.Any((AttackAffect e) => e.HpVar.HpV > 0) || CS_0024_003C_003E8__locals27.UgMEJgWQisy.AttackAffects.Any((AttackAffect e) => e.Id != CS_0024_003C_003E8__locals27.UgMEJgWQisy.OffenseId || e.Index != CS_0024_003C_003E8__locals27.UgMEJgWQisy.OffenseIndex || e.IsPp))
		{
			return false;
		}
		CS_0024_003C_003E8__locals27.x0nEJHNShKF = new Pet(CS_0024_003C_003E8__locals27.UgMEJgWQisy.OffenseId, CS_0024_003C_003E8__locals27.UgMEJgWQisy.OffenseIndex);
		Pet key = new Pet(CS_0024_003C_003E8__locals27.UgMEJgWQisy.DefenseId, CS_0024_003C_003E8__locals27.UgMEJgWQisy.DefenseIndex);
		if (v3EgC0ndTdd.GetValueOrDefault(CS_0024_003C_003E8__locals27.x0nEJHNShKF.mwPErNYnf7U()) != CS_0024_003C_003E8__locals27.x0nEJHNShKF.VBQErkZ1GMD() || v3EgC0ndTdd.GetValueOrDefault(key.mwPErNYnf7U()) != key.VBQErkZ1GMD() || !VjwgCuvnKKZ.TryGetValue(key, out CS_0024_003C_003E8__locals27.K0bEJEVxpta))
		{
			return false;
		}
		AttackResInfo attackResInfo = P_1.FirstOrDefault((AttackResInfo h) => h.OffenseId == CS_0024_003C_003E8__locals27.x0nEJHNShKF.mwPErNYnf7U() && h.OffenseIndex == CS_0024_003C_003E8__locals27.x0nEJHNShKF.VBQErkZ1GMD() && h.SkillType == 1);
		if (attackResInfo != null && attackResInfo.SkillId == 2106 && attackResInfo.Weather == 0)
		{
			List<AttackAffect> attackAffects = attackResInfo.AttackAffects;
			if (attackAffects != null && attackAffects.Count == 1)
			{
				CS_0024_003C_003E8__locals27.KLuEJ068pF0 = attackAffects[0];
				if (CS_0024_003C_003E8__locals27.KLuEJ068pF0.IsPp && CS_0024_003C_003E8__locals27.KLuEJ068pF0.Id == key.mwPErNYnf7U() && CS_0024_003C_003E8__locals27.KLuEJ068pF0.Index == key.VBQErkZ1GMD() && CS_0024_003C_003E8__locals27.KLuEJ068pF0.PpVar.Length == 4)
				{
					return Enumerable.Range(0, 4).Count((int i) => CS_0024_003C_003E8__locals27.KLuEJ068pF0.PpVar[i] > 0 && CS_0024_003C_003E8__locals27.K0bEJEVxpta[i] - CS_0024_003C_003E8__locals27.KLuEJ068pF0.PpVar[i] == 1) >= 2;
				}
			}
		}
		return false;
	}

	private static bool to6gwLfkXdj(AttackResInfo P_0)
	{
		CallbackScope98_0 CS_0024_003C_003E8__locals61 = new CallbackScope98_0();
		CS_0024_003C_003E8__locals61.zjlEJr8elAE = P_0;
		bool flag = CS_0024_003C_003E8__locals61.zjlEJr8elAE.SkillType == 1;
		if (flag)
		{
			int num = ((HIWgtCEv9ZR(CS_0024_003C_003E8__locals61.zjlEJr8elAE) || (CS_0024_003C_003E8__locals61.zjlEJr8elAE.SkillId == 2628 && CS_0024_003C_003E8__locals61.zjlEJr8elAE.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals61.zjlEJr8elAE.OffenseId && f.Index == CS_0024_003C_003E8__locals61.zjlEJr8elAE.OffenseIndex && f.ProVars.Md > 0))) ? 1 : ((CS_0024_003C_003E8__locals61.zjlEJr8elAE != null && CS_0024_003C_003E8__locals61.zjlEJr8elAE.SkillId == 2322 && CS_0024_003C_003E8__locals61.zjlEJr8elAE.IsHurt && CS_0024_003C_003E8__locals61.zjlEJr8elAE.Weather == 5 && CS_0024_003C_003E8__locals61.zjlEJr8elAE.SkillBgFlag == 6 && CS_0024_003C_003E8__locals61.zjlEJr8elAE.AttackAffects.Any((AttackAffect e) => e.Id == CS_0024_003C_003E8__locals61.zjlEJr8elAE.DefenseId && e.Index == CS_0024_003C_003E8__locals61.zjlEJr8elAE.DefenseIndex && e.HasAllHp)) ? 1 : 0));
			bool flag2 = (byte)num != 0;
			if (!flag2)
			{
				bool flag3 = !CS_0024_003C_003E8__locals61.zjlEJr8elAE.IsMiss;
				if (flag3)
				{
					bool flag4;
					switch (CS_0024_003C_003E8__locals61.zjlEJr8elAE.SkillId)
					{
					default:
						flag4 = false;
						break;
					case 3805u:
						flag4 = HfNgw8kJu8k(CS_0024_003C_003E8__locals61.zjlEJr8elAE);
						break;
					case 3768u:
						flag4 = TwinIceMechanics.M27HeyomTyr(CS_0024_003C_003E8__locals61.zjlEJr8elAE);
						break;
					case 3913u:
						flag4 = PandoraMechanics.RneHHjin4Cy(CS_0024_003C_003E8__locals61.zjlEJr8elAE, CS_0024_003C_003E8__locals61.zjlEJr8elAE.OffenseIndex);
						break;
					case 3813u:
						flag4 = CS_0024_003C_003E8__locals61.zjlEJr8elAE.AttackAffects.Any((AttackAffect f) => f.IsPp && f.Id == CS_0024_003C_003E8__locals61.zjlEJr8elAE.DefenseId && f.Index == CS_0024_003C_003E8__locals61.zjlEJr8elAE.DefenseIndex);
						break;
					case 3496u:
						flag4 = CS_0024_003C_003E8__locals61.zjlEJr8elAE.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals61.zjlEJr8elAE.DefenseId && f.Index == CS_0024_003C_003E8__locals61.zjlEJr8elAE.DefenseIndex && f.IsPp) || (CS_0024_003C_003E8__locals61.zjlEJr8elAE != null && CS_0024_003C_003E8__locals61.zjlEJr8elAE.Weather == 2 && CS_0024_003C_003E8__locals61.zjlEJr8elAE.SkillBgFlag == 3);
						break;
					case 3491u:
						flag4 = CS_0024_003C_003E8__locals61.zjlEJr8elAE != null && CS_0024_003C_003E8__locals61.zjlEJr8elAE.IsHurt && CS_0024_003C_003E8__locals61.zjlEJr8elAE.Weather == 16 && CS_0024_003C_003E8__locals61.zjlEJr8elAE.SkillBgFlag == 3;
						break;
					case 3676u:
						flag4 = CS_0024_003C_003E8__locals61.zjlEJr8elAE.AttackAffects.Any((AttackAffect e) => e.Id == CS_0024_003C_003E8__locals61.zjlEJr8elAE.DefenseId && e.Index == CS_0024_003C_003E8__locals61.zjlEJr8elAE.DefenseIndex && e.BuffVars.Any((BuffInfo b) => b.Id == 11 && b.BuffType == 1));
						break;
					case 3700u:
						flag4 = p2KgtAmFcKI(CS_0024_003C_003E8__locals61.zjlEJr8elAE);
						break;
					case 2385u:
						flag4 = WtRgwbUiFSg(CS_0024_003C_003E8__locals61.zjlEJr8elAE);
						break;
					case 2856u:
						flag4 = CS_0024_003C_003E8__locals61.zjlEJr8elAE.IsHurt && CS_0024_003C_003E8__locals61.zjlEJr8elAE.AttackAffects.Any((AttackAffect f) => f.IsPp && f.Id == CS_0024_003C_003E8__locals61.zjlEJr8elAE.DefenseId && f.Index == CS_0024_003C_003E8__locals61.zjlEJr8elAE.DefenseIndex);
						break;
					case 3268u:
						flag4 = CS_0024_003C_003E8__locals61.zjlEJr8elAE.MyImbuff == 32768 && CS_0024_003C_003E8__locals61.zjlEJr8elAE.AttackAffects.Any(delegate(AttackAffect f)
						{
							if (f.Id == CS_0024_003C_003E8__locals61.zjlEJr8elAE.OffenseId && f.Index == CS_0024_003C_003E8__locals61.zjlEJr8elAE.OffenseIndex)
							{
								HpVar hpVar = f.HpVar;
								if ((object)hpVar != null && hpVar.HitTimes > 0)
								{
									return hpVar.HpV > 0;
								}
								return false;
							}
							return false;
						}) && !CS_0024_003C_003E8__locals61.zjlEJr8elAE.AttackAffects.Any(delegate(AttackAffect f)
						{
							if (f.Id == CS_0024_003C_003E8__locals61.zjlEJr8elAE.DefenseId && f.Index == CS_0024_003C_003E8__locals61.zjlEJr8elAE.DefenseIndex)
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
						flag4 = ImplicitContinuationCatalog.z8BHDkR6kBM(CS_0024_003C_003E8__locals61.zjlEJr8elAE, P_1: false);
						break;
					case 2103u:
					{
						int num2 = ((CS_0024_003C_003E8__locals61.zjlEJr8elAE != null && CS_0024_003C_003E8__locals61.zjlEJr8elAE.Weather == 22 && CS_0024_003C_003E8__locals61.zjlEJr8elAE.SkillBgFlag == 6) ? (CS_0024_003C_003E8__locals61.zjlEJr8elAE.AttackAffects.Any(delegate(AttackAffect f)
						{
							if (f.Id == CS_0024_003C_003E8__locals61.zjlEJr8elAE.OffenseId && f.Index == CS_0024_003C_003E8__locals61.zjlEJr8elAE.OffenseIndex)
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
						flag4 = CS_0024_003C_003E8__locals61.zjlEJr8elAE.AttackAffects.Any((AttackAffect e) => e.Id == CS_0024_003C_003E8__locals61.zjlEJr8elAE.DefenseId && e.Index == CS_0024_003C_003E8__locals61.zjlEJr8elAE.DefenseIndex && e.BuffVars.Any((BuffInfo b) => b.Id == 8 && b.BuffType == 1));
						break;
					case 1818u:
						flag4 = F05gwgqutVa(CS_0024_003C_003E8__locals61.zjlEJr8elAE);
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
		CallbackScope99_0 CS_0024_003C_003E8__locals11 = new CallbackScope99_0();
		CS_0024_003C_003E8__locals11.GBOEJO3U24o = P_0;
		int num = CS_0024_003C_003E8__locals11.GBOEJO3U24o.AttackAffects.FindIndex(delegate(AttackAffect f)
		{
			if (f.Id == CS_0024_003C_003E8__locals11.GBOEJO3U24o.DefenseId && f.Index == CS_0024_003C_003E8__locals11.GBOEJO3U24o.DefenseIndex)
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
		IEnumerable<AttackAffect> source = CS_0024_003C_003E8__locals11.GBOEJO3U24o.AttackAffects.Take(num);
		if (source.Any(delegate(AttackAffect f)
		{
			if (f.Id == CS_0024_003C_003E8__locals11.GBOEJO3U24o.OffenseId && f.Index == CS_0024_003C_003E8__locals11.GBOEJO3U24o.OffenseIndex)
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
			return source.Any((AttackAffect f) => (f.Id == CS_0024_003C_003E8__locals11.GBOEJO3U24o.OffenseId && f.Index == CS_0024_003C_003E8__locals11.GBOEJO3U24o.OffenseIndex && f.ProVars.Ve < 0) || (f.Id == CS_0024_003C_003E8__locals11.GBOEJO3U24o.DefenseId && f.Index == CS_0024_003C_003E8__locals11.GBOEJO3U24o.DefenseIndex && f.ProVars.Ve > 0));
		}
		return false;
	}

	private bool swxgwO93Pgl(AttackResInfo P_0, IEnumerable<AttackResInfo> P_1)
	{
		CallbackScope100_0 CS_0024_003C_003E8__locals19 = new CallbackScope100_0();
		CS_0024_003C_003E8__locals19.RKDE8qGZoAf = P_0;
		CS_0024_003C_003E8__locals19.Tm8E8vAmTiB = this;
		if (CS_0024_003C_003E8__locals19.RKDE8qGZoAf != null && CS_0024_003C_003E8__locals19.RKDE8qGZoAf.SkillId == 3409 && CS_0024_003C_003E8__locals19.RKDE8qGZoAf.SkillType == 1 && !CS_0024_003C_003E8__locals19.RKDE8qGZoAf.IsMiss && CS_0024_003C_003E8__locals19.RKDE8qGZoAf.IsHurt && CS_0024_003C_003E8__locals19.RKDE8qGZoAf.Weather == 7 && CS_0024_003C_003E8__locals19.RKDE8qGZoAf.SkillBgFlag == 2)
		{
			List<AttackAffect> attackAffects = CS_0024_003C_003E8__locals19.RKDE8qGZoAf.AttackAffects;
			if (attackAffects != null && attackAffects.Count == 0)
			{
				CS_0024_003C_003E8__locals19.QTAE8Wr6PGi = new Pet(CS_0024_003C_003E8__locals19.RKDE8qGZoAf.OffenseId, CS_0024_003C_003E8__locals19.RKDE8qGZoAf.OffenseIndex);
				Cycle valueOrDefault = FSVgwTxZ0VL.GetValueOrDefault((CS_0024_003C_003E8__locals19.QTAE8Wr6PGi, 3633u));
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
								if (tail.OffenseId == CS_0024_003C_003E8__locals19.QTAE8Wr6PGi.mwPErNYnf7U() && tail.OffenseIndex == CS_0024_003C_003E8__locals19.QTAE8Wr6PGi.VBQErkZ1GMD() && tail != null && tail.SkillId == 3633 && tail.SkillType == 1 && tail.IsHurt && !tail.IsMiss && tail.Weather == 0)
								{
									List<AttackAffect> attackAffects2 = tail.AttackAffects;
									if (attackAffects2 != null && attackAffects2.Count == 1 && tail.MyProxy == CS_0024_003C_003E8__locals19.RKDE8qGZoAf.MyProxy && tail.MyProxy > 0 && !CS_0024_003C_003E8__locals19.Tm8E8vAmTiB.abbgt9aOLJ3(tail) && !CS_0024_003C_003E8__locals19.Tm8E8vAmTiB.JgvgwDsmdNa(tail))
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
		CallbackScope101_0 CS_0024_003C_003E8__locals20 = new CallbackScope101_0();
		CS_0024_003C_003E8__locals20.IoKE8ZpjIhH = P_0;
		ContinuationDefinition valueOrDefault = ContinuationDefinitionCatalog.ApTgtvAYRix.GetValueOrDefault(CS_0024_003C_003E8__locals20.IoKE8ZpjIhH.SkillId);
		if ((object)valueOrDefault != null && valueOrDefault.V0mgtb5Vjgi())
		{
			return false;
		}
		CS_0024_003C_003E8__locals20.BJZE8UgdQXr = new Pet(CS_0024_003C_003E8__locals20.IoKE8ZpjIhH.OffenseId, CS_0024_003C_003E8__locals20.IoKE8ZpjIhH.OffenseIndex);
		SpiritState spiritState = gRRgtZ5hfbe(CS_0024_003C_003E8__locals20.BJZE8UgdQXr);
		CS_0024_003C_003E8__locals20.Pu3E8mVxoC0 = ((spiritState != null) ? Array.FindIndex(spiritState.SkillIds, (ushort id) => id == CS_0024_003C_003E8__locals20.IoKE8ZpjIhH.SkillId) : (-1));
		if (CS_0024_003C_003E8__locals20.IoKE8ZpjIhH.SkillType == 1 && CS_0024_003C_003E8__locals20.IoKE8ZpjIhH.MyUsePp == 0 && CS_0024_003C_003E8__locals20.Pu3E8mVxoC0 >= 0 && VjwgCuvnKKZ.TryGetValue(CS_0024_003C_003E8__locals20.BJZE8UgdQXr, out CS_0024_003C_003E8__locals20.Iu9E8tkxUKn))
		{
			return CS_0024_003C_003E8__locals20.IoKE8ZpjIhH.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals20.BJZE8UgdQXr.mwPErNYnf7U() && f.Index == CS_0024_003C_003E8__locals20.BJZE8UgdQXr.VBQErkZ1GMD() && f.IsPp && CS_0024_003C_003E8__locals20.Pu3E8mVxoC0 < f.PpVar.Length && f.PpVar[CS_0024_003C_003E8__locals20.Pu3E8mVxoC0] < CS_0024_003C_003E8__locals20.Iu9E8tkxUKn[CS_0024_003C_003E8__locals20.Pu3E8mVxoC0]);
		}
		return false;
	}

	private bool IQSgwJt8c7w(AttackResInfo P_0, Pet P_1, Cycle P_2, ContinuationDefinition P_3, uint P_4)
	{
		CallbackScope102_0 CS_0024_003C_003E8__locals21 = new CallbackScope102_0();
		CS_0024_003C_003E8__locals21.K6iE8XdcOuc = P_1;
		if (P_0.SkillType == 1 && CS_0024_003C_003E8__locals21.K6iE8XdcOuc.mwPErNYnf7U() == mg7gwsyPyhx.MyUin && P_2.kvkE5ujx5JF() + 1 == P_4 && !mg7gwsyPyhx.GetActionRequestTracker().HasMatchingRequestOrAck(P_4, CS_0024_003C_003E8__locals21.K6iE8XdcOuc.VBQErkZ1GMD(), P_0.SkillId) && !to6gwLfkXdj(P_0))
		{
			CS_0024_003C_003E8__locals21.Ss4E8QY5qLh = gRRgtZ5hfbe(CS_0024_003C_003E8__locals21.K6iE8XdcOuc);
			if (CS_0024_003C_003E8__locals21.Ss4E8QY5qLh != null && CS_0024_003C_003E8__locals21.Ss4E8QY5qLh.PpKnown)
			{
				CS_0024_003C_003E8__locals21.zN3E8h32K7t = P_2.DasE5G47ULA() + 1;
				if (!P_3.EU7gtLS1yyi().Any(delegate(ContinuationRefund r)
				{
					ContinuationRefundScope continuationRefundScope = r.H22gmofafPs();
					bool flag = ((continuationRefundScope == ContinuationRefundScope.Self || continuationRefundScope == ContinuationRefundScope.OwnSkill) ? true : false);
					if (!flag || CS_0024_003C_003E8__locals21.zN3E8h32K7t < r.ePVgmxeYF2b())
					{
						return false;
					}
					return r.D5wgm5jvvHW() == 0 || CS_0024_003C_003E8__locals21.zN3E8h32K7t <= r.D5wgm5jvvHW();
				}))
				{
					return false;
				}
				CS_0024_003C_003E8__locals21.QHWE8RwbpHO = Array.IndexOf(CS_0024_003C_003E8__locals21.Ss4E8QY5qLh.SkillIds, (ushort)P_0.SkillId);
				if (CS_0024_003C_003E8__locals21.QHWE8RwbpHO >= 0 && CS_0024_003C_003E8__locals21.Ss4E8QY5qLh.Pps[CS_0024_003C_003E8__locals21.QHWE8RwbpHO] > 0)
				{
					return P_0.AttackAffects.Any((AttackAffect f) => f.IsPp && f.Id == CS_0024_003C_003E8__locals21.K6iE8XdcOuc.mwPErNYnf7U() && f.Index == CS_0024_003C_003E8__locals21.K6iE8XdcOuc.VBQErkZ1GMD() && CS_0024_003C_003E8__locals21.QHWE8RwbpHO < f.PpVar.Length && f.PpVar[CS_0024_003C_003E8__locals21.QHWE8RwbpHO] > CS_0024_003C_003E8__locals21.Ss4E8QY5qLh.Pps[CS_0024_003C_003E8__locals21.QHWE8RwbpHO]);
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
		CallbackScope104_0 CS_0024_003C_003E8__locals7 = new CallbackScope104_0();
		CS_0024_003C_003E8__locals7.b2UE8ku6SlA = this;
		CS_0024_003C_003E8__locals7.KodE8p5rOHo = P_0;
		if (sTjgCYyKNIA == null || CS_0024_003C_003E8__locals7.KodE8p5rOHo.SkillIds.Any((ushort id) => id != 0 && CS_0024_003C_003E8__locals7.b2UE8ku6SlA.sTjgCYyKNIA.Skill(id) == null))
		{
			return -1;
		}
		return (from i in Enumerable.Range(0, 4)
			where CS_0024_003C_003E8__locals7.KodE8p5rOHo.SkillIds[i] != 0
			orderby CS_0024_003C_003E8__locals7.b2UE8ku6SlA.sTjgCYyKNIA.Skill(CS_0024_003C_003E8__locals7.KodE8p5rOHo.SkillIds[i]).Speed descending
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
		CallbackScope106_0 CS_0024_003C_003E8__locals27 = new CallbackScope106_0();
		CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg = P_0;
		if (CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg != null && CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg.SkillId == 2038 && CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg.SkillType == 1 && CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg.IsHurt && !CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg.IsMiss)
		{
			List<AttackAffect> attackAffects = CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg.AttackAffects;
			if (attackAffects != null && attackAffects.Count == 1 && (CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg.OtherImbuff & 0x8000) != 0)
			{
				SpiritState spiritState = gRRgtZ5hfbe(new Pet(CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg.OffenseId, CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg.OffenseIndex));
				if (spiritState != null && spiritState.Id == 2560)
				{
					AttackAffect attackAffect = CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg.AttackAffects[0];
					if (attackAffect.IsPp && attackAffect.Id == CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg.OffenseId && attackAffect.Index == CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg.OffenseIndex && attackAffect.PpVar.Length == 4 && attackAffect.PpVar.Any((byte value) => value > 0))
					{
						return P_1.Any(delegate(AttackResInfo hit)
						{
							CallbackScope106_1 CS_0024_003C_003E8__locals33 = new CallbackScope106_1();
							CS_0024_003C_003E8__locals33.NmoE8fns0OG = hit;
							return CS_0024_003C_003E8__locals33.NmoE8fns0OG != null && CS_0024_003C_003E8__locals33.NmoE8fns0OG.SkillId == 2041 && CS_0024_003C_003E8__locals33.NmoE8fns0OG.SkillType == 1 && CS_0024_003C_003E8__locals33.NmoE8fns0OG.IsHurt && CS_0024_003C_003E8__locals33.NmoE8fns0OG.OffenseId == CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg.OffenseId && CS_0024_003C_003E8__locals33.NmoE8fns0OG.OffenseIndex == CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg.OffenseIndex && CS_0024_003C_003E8__locals33.NmoE8fns0OG.DefenseId == CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg.DefenseId && CS_0024_003C_003E8__locals33.NmoE8fns0OG.DefenseIndex == CS_0024_003C_003E8__locals27.ofFE8TJ7Mgg.DefenseIndex && CS_0024_003C_003E8__locals33.NmoE8fns0OG.AttackAffects.Any((AttackAffect e) => e.Id == CS_0024_003C_003E8__locals33.NmoE8fns0OG.DefenseId && e.Index == CS_0024_003C_003E8__locals33.NmoE8fns0OG.DefenseIndex && e.HpVar.HpV < 0) && CS_0024_003C_003E8__locals33.NmoE8fns0OG.AttackAffects.Any((AttackAffect e) => e.Id == CS_0024_003C_003E8__locals33.NmoE8fns0OG.OffenseId && e.Index == CS_0024_003C_003E8__locals33.NmoE8fns0OG.OffenseIndex && e.HpVar.HpV > 0);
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
		CallbackScope107_0 CS_0024_003C_003E8__locals5 = new CallbackScope107_0();
		CS_0024_003C_003E8__locals5.JYOEObQ72O7 = P_2;
		if (!(P_0.SkillId != 2041 || (object)prior == null || P_4 || prior.kvkE5ujx5JF() + 1 != Qk1gC4l4I8c || !xBFgC5WDdI6.Contains(P_0) || P_5) && !TK7gtNmqH78(P_0) && !to6gwLfkXdj(P_0) && VjwgCuvnKKZ.TryGetValue(CS_0024_003C_003E8__locals5.JYOEObQ72O7, out var value))
		{
			SpiritState spiritState = gRRgtZ5hfbe(CS_0024_003C_003E8__locals5.JYOEObQ72O7);
			if (spiritState != null)
			{
				int num = spiritState.QCogiQBbtDU(P_0.SkillId);
				if (num >= 0 && num < value.Length)
				{
					if (P_1.Skip(Array.IndexOf(P_1, P_0)).SelectMany((AttackResInfo a) => a.AttackAffects).Any((AttackAffect e) => e.IsPp && e.Id == CS_0024_003C_003E8__locals5.JYOEObQ72O7.mwPErNYnf7U() && e.Index == CS_0024_003C_003E8__locals5.JYOEObQ72O7.VBQErkZ1GMD()))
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
		CallbackScope108_0 CS_0024_003C_003E8__locals5 = new CallbackScope108_0();
		CS_0024_003C_003E8__locals5.lOeEOgEYkYf = P_0;
		if (CS_0024_003C_003E8__locals5.lOeEOgEYkYf.SkillId == 2041)
		{
			int? num = P_3.VxdE5BPuYoK();
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				if (P_3.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c)
				{
					CombatSkill combatSkill = sTjgCYyKNIA?.Skill(CS_0024_003C_003E8__locals5.lOeEOgEYkYf.SkillId);
					if (combatSkill != null && combatSkill.PpMax > 0 && valueOrDefault > 0 && valueOrDefault - 1 + 5 >= combatSkill.PpMax)
					{
						SpiritState spiritState = gRRgtZ5hfbe(P_2);
						if (spiritState != null)
						{
							int num2 = spiritState.QCogiQBbtDU(CS_0024_003C_003E8__locals5.lOeEOgEYkYf.SkillId);
							if (num2 < 0)
							{
								return false;
							}
							foreach (AttackResInfo item in P_1.TakeWhile((AttackResInfo a) => a != CS_0024_003C_003E8__locals5.lOeEOgEYkYf))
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
		CallbackScope109_0 CS_0024_003C_003E8__locals5 = new CallbackScope109_0();
		CS_0024_003C_003E8__locals5.jAeEOEB3juF = P_0;
		if (!CS_0024_003C_003E8__locals5.jAeEOEB3juF.IsMiss)
		{
			AttackAffect[] array = CS_0024_003C_003E8__locals5.jAeEOEB3juF.AttackAffects.Where(delegate(AttackAffect e)
			{
				if (e.Id == CS_0024_003C_003E8__locals5.jAeEOEB3juF.DefenseId && e.Index == CS_0024_003C_003E8__locals5.jAeEOEB3juF.DefenseIndex)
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
		using IEnumerator<AttackResInfo> enumerator = P_0.Where((AttackResInfo a) => a != null && a.SkillId == 2041 && a.SkillType == 1 && a.IsHurt).GetEnumerator();
		while (enumerator.MoveNext())
		{
			CallbackScope110_0 CS_0024_003C_003E8__locals47 = new CallbackScope110_0();
			CS_0024_003C_003E8__locals47.CJtEOKA0lJj = enumerator.Current;
			CallbackScope110_1 CS_0024_003C_003E8__locals48 = new CallbackScope110_1();
			CS_0024_003C_003E8__locals48.qq1EOGJlKHk = new Pet(CS_0024_003C_003E8__locals47.CJtEOKA0lJj.OffenseId, CS_0024_003C_003E8__locals47.CJtEOKA0lJj.OffenseIndex);
			SpiritState spiritState = gRRgtZ5hfbe(CS_0024_003C_003E8__locals48.qq1EOGJlKHk);
			if (spiritState == null || spiritState.Id != 2560)
			{
				continue;
			}
			if (wBogCLWog25.TryGetValue(CS_0024_003C_003E8__locals48.qq1EOGJlKHk, out CS_0024_003C_003E8__locals48.jJrEO63CKro) && CS_0024_003C_003E8__locals48.jJrEO63CKro.Item1 + 1 == Qk1gC4l4I8c && P_0 != null && P_0.Length == 3)
			{
				AttackResInfo attackResInfo = P_0[0];
				AttackResInfo p_ = P_0[1];
				AttackResInfo attackResInfo2 = P_0[2];
				if (attackResInfo2 == CS_0024_003C_003E8__locals47.CJtEOKA0lJj && attackResInfo != null && attackResInfo.SkillId == 3490 && attackResInfo.SkillType == 1 && attackResInfo.DefenseId == CS_0024_003C_003E8__locals48.qq1EOGJlKHk.mwPErNYnf7U() && attackResInfo.DefenseIndex == CS_0024_003C_003E8__locals48.qq1EOGJlKHk.VBQErkZ1GMD() && ggigweEKRyF(p_, new SingleItemListAdapter<AttackResInfo>(CS_0024_003C_003E8__locals47.CJtEOKA0lJj)) && v3EgC0ndTdd.GetValueOrDefault(CS_0024_003C_003E8__locals48.qq1EOGJlKHk.mwPErNYnf7U()) == CS_0024_003C_003E8__locals48.qq1EOGJlKHk.VBQErkZ1GMD())
				{
					CS_0024_003C_003E8__locals48.ECSEOo57DIb = Array.IndexOf(spiritState.SkillIds, (ushort)2038);
					if (CS_0024_003C_003E8__locals48.ECSEOo57DIb >= 0 && attackResInfo.AttackAffects.Any(delegate(AttackAffect e)
					{
						CallbackScope110_2 CS_0024_003C_003E8__locals52 = new CallbackScope110_2();
						CS_0024_003C_003E8__locals52.elcEOxr0PSR = CS_0024_003C_003E8__locals48;
						CS_0024_003C_003E8__locals52.byHEOSERpJX = e;
						return CS_0024_003C_003E8__locals52.byHEOSERpJX.IsPp && CS_0024_003C_003E8__locals52.byHEOSERpJX.Id == CS_0024_003C_003E8__locals48.qq1EOGJlKHk.mwPErNYnf7U() && CS_0024_003C_003E8__locals52.byHEOSERpJX.Index == CS_0024_003C_003E8__locals48.qq1EOGJlKHk.VBQErkZ1GMD() && CS_0024_003C_003E8__locals52.byHEOSERpJX.PpVar.Length == 4 && CS_0024_003C_003E8__locals48.jJrEO63CKro.Item3[CS_0024_003C_003E8__locals48.jJrEO63CKro.Item2] >= 3 && CS_0024_003C_003E8__locals48.jJrEO63CKro.Item3[CS_0024_003C_003E8__locals48.ECSEOo57DIb] >= 3 && CS_0024_003C_003E8__locals48.jJrEO63CKro.Item3[CS_0024_003C_003E8__locals48.jJrEO63CKro.Item2] - CS_0024_003C_003E8__locals52.byHEOSERpJX.PpVar[CS_0024_003C_003E8__locals48.jJrEO63CKro.Item2] == 3 && CS_0024_003C_003E8__locals48.jJrEO63CKro.Item3[CS_0024_003C_003E8__locals48.ECSEOo57DIb] - CS_0024_003C_003E8__locals52.byHEOSERpJX.PpVar[CS_0024_003C_003E8__locals48.ECSEOo57DIb] == 3 && Enumerable.Range(0, 4).Any((int i) => i != CS_0024_003C_003E8__locals52.elcEOxr0PSR.jJrEO63CKro.Item2 && i != CS_0024_003C_003E8__locals52.elcEOxr0PSR.ECSEOo57DIb && CS_0024_003C_003E8__locals52.byHEOSERpJX.PpVar[i] > 0 && CS_0024_003C_003E8__locals52.elcEOxr0PSR.jJrEO63CKro.Item3[i] - CS_0024_003C_003E8__locals52.byHEOSERpJX.PpVar[i] == 2);
					}))
					{
						FSVgwTxZ0VL[(CS_0024_003C_003E8__locals48.qq1EOGJlKHk, 2041u)] = new Cycle(CS_0024_003C_003E8__locals48.jJrEO63CKro.Item1, CS_0024_003C_003E8__locals48.jJrEO63CKro.Item1, 1);
					}
				}
			}
			int num = Array.IndexOf(spiritState.SkillIds, (ushort)2041);
			if (num >= 0)
			{
				FightSettlementContext fightSettlementContext = dbmgCdBY10V;
				if (fightSettlementContext != null && fightSettlementContext.ghFgUQqgkFF() && P_0.Length == 1 && VjwgCuvnKKZ.TryGetValue(CS_0024_003C_003E8__locals48.qq1EOGJlKHk, out var value) && CS_0024_003C_003E8__locals47.CJtEOKA0lJj.AttackAffects.Any(delegate(AttackAffect e)
				{
					if (e.Id == CS_0024_003C_003E8__locals47.CJtEOKA0lJj.DefenseId && e.Index == CS_0024_003C_003E8__locals47.CJtEOKA0lJj.DefenseIndex)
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
					wBogCLWog25[CS_0024_003C_003E8__locals48.qq1EOGJlKHk] = (Qk1gC4l4I8c, num, value);
				}
			}
		}
	}

	private bool O5ngwaDXfju(AttackResInfo P_0, AttackResInfo[] P_1, FightResult P_2)
	{
		CallbackScope111_0 CS_0024_003C_003E8__locals25 = new CallbackScope111_0();
		CS_0024_003C_003E8__locals25.a4PEOLq63qD = P_0;
		if (CS_0024_003C_003E8__locals25.a4PEOLq63qD != null)
		{
			uint skillId = CS_0024_003C_003E8__locals25.a4PEOLq63qD.SkillId;
			if ((skillId == 2041 || skillId == 2322 || skillId == 3676) && CS_0024_003C_003E8__locals25.a4PEOLq63qD.SkillType == 1 && CS_0024_003C_003E8__locals25.a4PEOLq63qD.IsHurt)
			{
				CombatResultInfo combatResInfo = P_2.CombatResInfo;
				if (combatResInfo != null && combatResInfo.Finished == 0)
				{
					FightSettlementContext fightSettlementContext = dbmgCdBY10V;
					if ((fightSettlementContext == null || !fightSettlementContext.ghFgUQqgkFF()) && CS_0024_003C_003E8__locals25.a4PEOLq63qD.OffenseId != CS_0024_003C_003E8__locals25.a4PEOLq63qD.DefenseId && ((CS_0024_003C_003E8__locals25.a4PEOLq63qD.MyImbuff & 0x8000) != 0 || ImplicitContinuationCatalog.Gu5HDXOEXsO(CS_0024_003C_003E8__locals25.a4PEOLq63qD.MyImbuff)) && !BxbgwkQxXTx().tt9gCjyVH0G(CS_0024_003C_003E8__locals25.a4PEOLq63qD) && (CS_0024_003C_003E8__locals25.a4PEOLq63qD.OffenseId != mg7gwsyPyhx.MyUin || !mg7gwsyPyhx.GetActionRequestTracker().HasDifferentAck(Qk1gC4l4I8c, CS_0024_003C_003E8__locals25.a4PEOLq63qD.OffenseIndex, CS_0024_003C_003E8__locals25.a4PEOLq63qD.SkillId)))
					{
						Pet pet = new Pet(CS_0024_003C_003E8__locals25.a4PEOLq63qD.OffenseId, CS_0024_003C_003E8__locals25.a4PEOLq63qD.OffenseIndex);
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
						int num = Array.IndexOf(spiritState.SkillIds, (ushort)CS_0024_003C_003E8__locals25.a4PEOLq63qD.SkillId);
						if (num < 0 || num >= value.Length || value[num] == 0 || P_1.Any(delegate(AttackResInfo h)
						{
							if (h != CS_0024_003C_003E8__locals25.a4PEOLq63qD && h.OffenseId == CS_0024_003C_003E8__locals25.a4PEOLq63qD.OffenseId)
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
						if (!CS_0024_003C_003E8__locals25.a4PEOLq63qD.AttackAffects.Any((AttackAffect e) => e.Id == CS_0024_003C_003E8__locals25.a4PEOLq63qD.DefenseId && e.Index == CS_0024_003C_003E8__locals25.a4PEOLq63qD.DefenseIndex && e.HpVar.HitTimes > 0))
						{
							if (CS_0024_003C_003E8__locals25.a4PEOLq63qD.IsMiss)
							{
								return CS_0024_003C_003E8__locals25.a4PEOLq63qD.AttackAffects.Any(delegate(AttackAffect e)
								{
									if (e.Id == CS_0024_003C_003E8__locals25.a4PEOLq63qD.OffenseId && e.Index == CS_0024_003C_003E8__locals25.a4PEOLq63qD.OffenseIndex)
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

	private void pdmgw3Bl55x(Pet P_0, bool P_1 = false)
	{
		CallbackScope114_0 CS_0024_003C_003E8__locals15 = new CallbackScope114_0();
		CS_0024_003C_003E8__locals15.zlFEOYGpurq = P_0;
		CS_0024_003C_003E8__locals15.QMsEO4s0J2e = P_1;
		wBogCLWog25.Remove(CS_0024_003C_003E8__locals15.zlFEOYGpurq);
		P2PgwfNvDim.Remove(CS_0024_003C_003E8__locals15.zlFEOYGpurq);
		(Pet, uint)[] array = SIWgw1qKjSW.Keys.Where<(Pet, uint)>(((Pet Owner, uint Skill) k) => k.Owner == CS_0024_003C_003E8__locals15.zlFEOYGpurq).ToArray();
		foreach ((Pet, uint) key in array)
		{
			SIWgw1qKjSW.Remove(key);
		}
		(Pet, uint)[] array2 = VdHgwA1tdgS.Keys.Where(((Pet, uint) k) => k.Item1 == CS_0024_003C_003E8__locals15.zlFEOYGpurq).ToArray();
		foreach ((Pet, uint) key2 in array2)
		{
			VdHgwA1tdgS.Remove(key2);
		}
		ref(Pet, uint)? reference = ref enCgwztMXtA;
		if (reference.HasValue && reference.GetValueOrDefault().Item1 == CS_0024_003C_003E8__locals15.zlFEOYGpurq)
		{
			enCgwztMXtA = null;
		}
		array2 = nMegCbQ6ADd.Keys.Where(((Pet, uint) k) => k.Item1 == CS_0024_003C_003E8__locals15.zlFEOYGpurq).ToArray();
		foreach ((Pet, uint) key3 in array2)
		{
			nMegCbQ6ADd.Remove(key3);
		}
		array2 = DjbgCyvCiiS.Keys.Where(((Pet, uint) k) => k.Item1 == CS_0024_003C_003E8__locals15.zlFEOYGpurq).ToArray();
		foreach ((Pet, uint) key4 in array2)
		{
			DjbgCyvCiiS.Remove(key4);
		}
		array2 = FSVgwTxZ0VL.Keys.Where(delegate((Pet, uint) k)
		{
			if (k.Item1 == CS_0024_003C_003E8__locals15.zlFEOYGpurq)
			{
				if (!CS_0024_003C_003E8__locals15.QMsEO4s0J2e)
				{
					ContinuationDefinition valueOrDefault = ContinuationDefinitionCatalog.ApTgtvAYRix.GetValueOrDefault(k.Item2);
					if ((object)valueOrDefault == null)
					{
						return true;
					}
					return !valueOrDefault.p9dgtHlCEYR();
				}
				return true;
			}
			return false;
		}).ToArray();
		foreach ((Pet, uint) key5 in array2)
		{
			FSVgwTxZ0VL.Remove(key5);
		}
		IbigCgnD89N.Remove(CS_0024_003C_003E8__locals15.zlFEOYGpurq);
		FUWgCHKpmD1.Remove(CS_0024_003C_003E8__locals15.zlFEOYGpurq);
		if (CS_0024_003C_003E8__locals15.zlFEOYGpurq.mwPErNYnf7U() == mg7gwsyPyhx.MyUin)
		{
			mg7gwsyPyhx.GetActionRequestTracker().ClearForPet(CS_0024_003C_003E8__locals15.zlFEOYGpurq.VBQErkZ1GMD());
		}
	}

	private void wNcgwVLZVSZ(uint P_0, byte P_1)
	{
		bool flag = !Cbqgtj10kyl(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (!flag && gRRgtZ5hfbe(new Pet(P_0, P_1)) != null)
		{
			byte valueOrDefault = v3EgC0ndTdd.GetValueOrDefault(P_0);
			if (valueOrDefault != P_1)
			{
				pdmgw3Bl55x(new Pet(P_0, valueOrDefault));
				v3EgC0ndTdd[P_0] = P_1;
				FUWgCHKpmD1[new Pet(P_0, P_1)] = Qk1gC4l4I8c;
			}
		}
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

	private static bool rffgwWRyMZB(AttackResInfo P_0, Pet P_1)
	{
		CallbackScope119_0 CS_0024_003C_003E8__locals8 = new CallbackScope119_0();
		CS_0024_003C_003E8__locals8.WCCEO3E2DlV = P_0;
		byte skillType = CS_0024_003C_003E8__locals8.WCCEO3E2DlV.SkillType;
		if ((skillType == 1 || skillType == 5) && CS_0024_003C_003E8__locals8.WCCEO3E2DlV.OffenseId != P_1.mwPErNYnf7U() && CS_0024_003C_003E8__locals8.WCCEO3E2DlV.DefenseId == P_1.mwPErNYnf7U() && CS_0024_003C_003E8__locals8.WCCEO3E2DlV.DefenseIndex == P_1.VBQErkZ1GMD())
		{
			IEnumerable<AttackAffect> source = CS_0024_003C_003E8__locals8.WCCEO3E2DlV.AttackAffects.Where((AttackAffect affect) => affect.Id == CS_0024_003C_003E8__locals8.WCCEO3E2DlV.OffenseId && affect.Index == CS_0024_003C_003E8__locals8.WCCEO3E2DlV.OffenseIndex);
			if (source.Any((AttackAffect affect) => affect.ProVars.Pa != 0))
			{
				return source.Any((AttackAffect affect) => affect.ProVars.Ma != 0);
			}
			return false;
		}
		return false;
	}

	private void pWCgwqgfPMO(BuffAffect P_0, int P_1)
	{
		if (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpLeft > 0)
		{
			AifgwIVOv2Q(new Pet(P_0.Id, P_0.Index), P_0.HpVar.HpLeft, P_1, P_0);
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			pWCgwqgfPMO(other, P_1);
		}
	}

	internal void zIxgwvC2J93(uint P_0)
	{
		FightSettlementContext fightSettlementContext = dbmgCdBY10V;
		if (fightSettlementContext == null || !fightSettlementContext.ghFgUQqgkFF() || P_0 != Qk1gC4l4I8c + 1)
		{
			return;
		}
		KeyValuePair<(Pet, uint), Cycle>[] array = FSVgwTxZ0VL.ToArray();
		int i = 0;
		ContinuationDefinition value = null;
		for (; i < array.Length; i++)
		{
			KeyValuePair<(Pet, uint), Cycle> keyValuePair = array[i];
			keyValuePair.Deconstruct(out var key, out var value2);
			(Pet, uint) tuple = key;
			Cycle cycle = value2;
			bool flag = cycle.kvkE5ujx5JF() < Qk1gC4l4I8c && !cycle.Ya7E5LbiSRO() && ContinuationDefinitionCatalog.ApTgtvAYRix.TryGetValue(tuple.Item2, out value);
			if (flag)
			{
				bool flag2 = !N28gtQnwnYa(cycle, value, Qk1gC4l4I8c);
				if (!flag2)
				{
					bool flag3 = cycle.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c;
					if (flag3)
					{
						uint item = tuple.Item2;
						bool flag4 = ((item == 2856 || item == 2997 || item == 3268) ? true : false);
						flag3 = flag4;
					}
					flag2 = flag3;
				}
				flag = flag2;
			}
			if (flag)
			{
				Dictionary<(Pet, uint), Cycle> fSVgwTxZ0VL = FSVgwTxZ0VL;
				(Pet, uint) key2 = tuple;
				Cycle cycle2 = cycle.zjZErz08mu1();
				cycle2.iPJE50YWkX3(cycle.DDEE5HcO9vh() + 1);
				cycle2.uMgE5Kig3V2(cycle.kvkE5ujx5JF() + 1);
				fSVgwTxZ0VL[key2] = cycle2;
			}
		}
		dbmgCdBY10V = null;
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
		if (Qk1gC4l4I8c == result.Round)
		{
			goto IL_02af;
		}
		int num;
		if (Or5gCO4gyWT && Qk1gC4l4I8c + 1 == result.Round)
		{
			CombatResultInfo result2 = mg7gwsyPyhx.Result;
			if (result2 != null && result2.Finished == 0 && !CombatBar.From(result2.CanCombat).CanAttack && !mg7gwsyPyhx.Bar.CanAttack)
			{
				SpiritState myActive = mg7gwsyPyhx.MyActive;
				if (myActive != null && !myActive.Died && myActive.Buffs.Any((BuffInfo buffInfo) => buffInfo.Id == 11))
				{
					num = myActive.Index;
					goto IL_0144;
				}
			}
		}
		num = 0;
		goto IL_0144;
		IL_0144:
		hgsgCDVLCB9 = num;
		zIxgwvC2J93(result.Round);
		jdbgCPZZttN.Clear();
		if (Qk1gC4l4I8c != 0 && result.Round > Qk1gC4l4I8c + 1)
		{
			FSVgwTxZ0VL.Clear();
			IbigCgnD89N.Clear();
			P2PgwfNvDim.Clear();
		}
		else
		{
			foreach (KeyValuePair<uint, (Pet, uint, byte)> item3 in DmNgCK7ZCmd)
			{
				jdbgCPZZttN[item3.Key] = item3.Value;
			}
		}
		Qk1gC4l4I8c = result.Round;
		DmNgCK7ZCmd.Clear();
		ogggCoQqABO.Clear();
		C6MgCMlcRbJ.Clear();
		enCgwztMXtA = null;
		SIWgw1qKjSW.Clear();
		(Pet, uint)[] array = VdHgwA1tdgS.Where(delegate(KeyValuePair<(Pet, uint), uint> k)
		{
			uint qk1gC4l4I8c7 = Qk1gC4l4I8c;
			KeyValuePair<(Pet, uint), uint> keyValuePair6 = k;
			return qk1gC4l4I8c7 - keyValuePair6.Value > 1;
		}).Select(delegate(KeyValuePair<(Pet, uint), uint> k)
		{
			KeyValuePair<(Pet, uint), uint> keyValuePair6 = k;
			return keyValuePair6.Key;
		}).ToArray();
		(Pet, uint)[] array2 = array;
		(Pet, uint)[] array3 = array2;
		foreach ((Pet, uint) key in array3)
		{
			VdHgwA1tdgS.Remove(key);
		}
		Or5gCO4gyWT = false;
		goto IL_02af;
		IL_02af:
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
			CallbackScope122_0 CS_0024_003C_003E8__locals369 = new CallbackScope122_0();
			CS_0024_003C_003E8__locals369.z4xEOl9Vn0b = array4[num6];
			if (xYBgtT3Q4Ec(CS_0024_003C_003E8__locals369.z4xEOl9Vn0b) && !array4.Take(num6).Any((AttackResInfo prev) => prev.SkillType == 2 && prev.OffenseId == CS_0024_003C_003E8__locals369.z4xEOl9Vn0b.OffenseId))
			{
				FightSettlementContext fightSettlementContext = dbmgCdBY10V;
				if (fightSettlementContext == null || fightSettlementContext.xrRgUqoOviR(num6 + 1, CS_0024_003C_003E8__locals369.z4xEOl9Vn0b.OffenseId, CS_0024_003C_003E8__locals369.z4xEOl9Vn0b.OffenseIndex, CS_0024_003C_003E8__locals369.z4xEOl9Vn0b.SkillId))
				{
					enCgwztMXtA = (new Pet(CS_0024_003C_003E8__locals369.z4xEOl9Vn0b.OffenseId, CS_0024_003C_003E8__locals369.z4xEOl9Vn0b.OffenseIndex), CS_0024_003C_003E8__locals369.z4xEOl9Vn0b.SkillId);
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
			CallbackScope122_1 CS_0024_003C_003E8__locals400 = new CallbackScope122_1();
			CS_0024_003C_003E8__locals400.uyTEOhHdT6M = this;
			int num16;
			string text;
			int valueOrDefault;
			bool flag43;
			bool flag44;
			bool flag46;
			if (!(block.Value is BuffAffect p_))
			{
				object value13 = block.Value;
				CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 = value13 as AttackResInfo;
				if (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 == null)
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
				if (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.Weather != 0)
				{
					num5 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.Weather;
				}
				CS_0024_003C_003E8__locals400.FqgEOwEPELh = new Pet(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.OffenseId, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.OffenseIndex);
				if (!Cbqgtj10kyl(CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U()) || (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 2 && (!BougwlhmBld(CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U(), CS_0024_003C_003E8__locals400.FqgEOwEPELh.VBQErkZ1GMD(), CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId) || mg7gwsyPyhx.pgCgvcQMYPb(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3, CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U(), v3EgC0ndTdd.GetValueOrDefault(CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U())) != CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)))
				{
					continue;
				}
				text = JsonSerializer.Serialize(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3);
				valueOrDefault = dictionary.GetValueOrDefault(text);
				dictionary[text] = valueOrDefault + 1;
				if (C6MgCMlcRbJ.Contains((text, valueOrDefault)) && Ye2gwGnkdGw(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3))
				{
					(list ?? (list = new List<(AttackResInfo, int)>())).Add((CS_0024_003C_003E8__locals400.mmBEOCO4Mi3, num3));
				}
				if (!ogggCoQqABO.TryGetValue((text, valueOrDefault), out var value14))
				{
					flag43 = jZPgwPVnXO9(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3, array4.Take(num3 - 1));
					if (!flag43 && !CraneResonanceMechanics.GJbghMV18fA(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && !VregwKgZGLw(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3))
					{
						if (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 != null && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 3496 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 5 && !CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss)
						{
							list2 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.AttackAffects;
							if (list2 != null && list2.Count == 0)
							{
								goto IL_589b;
							}
						}
						if (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 != null && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 3599 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 5 && !CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss)
						{
							list2 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.AttackAffects;
							if (list2 != null && list2.Count == 0)
							{
								goto IL_589b;
							}
						}
						int num17 = ((v3EgC0ndTdd.GetValueOrDefault(CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U()) == CS_0024_003C_003E8__locals400.FqgEOwEPELh.VBQErkZ1GMD() && olvgCETFpRv.GetValueOrDefault(CS_0024_003C_003E8__locals400.FqgEOwEPELh) > 0) ? 1 : 0);
						flag44 = (byte)num17 != 0;
						if (flag44)
						{
							flag36 = DawnGuardMechanics.McDgRmMJH3j(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3, sTjgCYyKNIA);
							if (flag36.HasValue)
							{
								flag37 = flag36 == true;
								if (FSVgwTxZ0VL.TryGetValue((CS_0024_003C_003E8__locals400.FqgEOwEPELh, 2106u), out value12))
								{
									Dictionary<(Pet, uint), Cycle> fSVgwTxZ0VL2 = FSVgwTxZ0VL;
									(Pet, uint) key7 = (CS_0024_003C_003E8__locals400.FqgEOwEPELh, 2106u);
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
						if (!(flag46 && flag44) || !Sh3gtkqviDJ(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId) || !QlagtpL8PAN(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) || !Cbqgtj10kyl(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseId) || CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseId == CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U() || v3EgC0ndTdd.GetValueOrDefault(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseId) != CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseIndex || olvgCETFpRv.GetValueOrDefault(new Pet(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseId, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseIndex)) <= 0 || DmNgCK7ZCmd.ContainsKey(CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U()) || array4.Count(delegate(AttackResInfo x)
						{
							if (x.OffenseId == CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U())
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
						else if (!FSVgwTxZ0VL.TryGetValue((CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId), out value2) || value2.kvkE5ujx5JF() + 1 < Qk1gC4l4I8c || !ContinuationDefinitionCatalog.ApTgtvAYRix.TryGetValue(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId, out value3) || r50gtRuHDhE(value2, value3))
						{
							num19 = ((CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId != 3038) ? 1 : ((num16 != 10 && FUWgCHKpmD1.TryGetValue(CS_0024_003C_003E8__locals400.FqgEOwEPELh, out var value15) && value15 + 1 >= Qk1gC4l4I8c && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 != null && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.Weather == 0 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillBgFlag == 0 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.MyImdebuff == 0) ? (((CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.MyImbuff & CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.OtherImbuff & 0x8000) != 0) ? 1 : 0) : 0));
						}
						else
						{
							num19 = 0;
						}
						flag3 = (byte)num19 != 0;
						if (flag3)
						{
							vqJgCr12klh.Add(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3);
						}
						if (flag46 && flag44 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.AttackAffects.Count == 0 && (WtRgwbUiFSg(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) || bP3gwylk0io(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3)) && !DmNgCK7ZCmd.ContainsKey(CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U()) && array4.Count(delegate(AttackResInfo x)
						{
							if (x.OffenseId == CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U())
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
							vqJgCr12klh.Add(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3);
						}
						flag5 = CombatModel.t4ggvr3bS3v(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3);
						flag6 = spvgtUy0MTh(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) || Y3Ggt2Twnrc(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3);
						int num24;
						if (!Gl2gCcc9qm1.Contains(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3))
						{
							b = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType;
							num24 = (((b >= 2 && b <= 4) || ocMgw4Er2Ny(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3)) ? 1 : 0);
						}
						else
						{
							num24 = 0;
						}
						flag7 = (byte)num24 != 0;
						if (flag7 && TK7gtNmqH78(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3))
						{
							tuple2 = enCgwztMXtA;
							if (tuple2.HasValue)
							{
								tuple5 = tuple2.GetValueOrDefault();
								if (tuple5.Item1 == CS_0024_003C_003E8__locals400.FqgEOwEPELh && tuple5.Item2 == CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId && DmNgCK7ZCmd.TryGetValue(CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U(), out value11) && value11.Item1 == CS_0024_003C_003E8__locals400.FqgEOwEPELh && value11.Item3 == 1)
								{
									DmNgCK7ZCmd[CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U()] = (CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType);
									goto IL_10b8;
								}
							}
						}
						if (flag7)
						{
							DmNgCK7ZCmd.TryAdd(CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U(), (CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType));
						}
						goto IL_10b8;
					}
					goto IL_589b;
				}
				MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = value14;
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
					if (attackResInfo2.OffenseId == CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U() && attackResInfo2.OffenseIndex == CS_0024_003C_003E8__locals400.FqgEOwEPELh.VBQErkZ1GMD())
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
			MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = readout;
			ogggCoQqABO[(text, valueOrDefault)] = readout;
			goto IL_5aa7;
			IL_5aa7:
			if (!C6MgCMlcRbJ.Add((text, valueOrDefault)))
			{
				continue;
			}
			foreach (AttackAffect attackAffect in CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.AttackAffects)
			{
				Pet pet4 = new Pet(attackAffect.Id, attackAffect.Index);
				if (attackAffect.IsPp && attackAffect.PpVar.Length >= 4)
				{
					VjwgCuvnKKZ[pet4] = (byte[])attackAffect.PpVar.Clone();
				}
				if (attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0))
				{
					AifgwIVOv2Q(pet4, attackAffect.HpVar.HpLeft, num3, attackAffect, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3);
				}
				if (attackAffect.HasAllHp)
				{
					for (int num25 = 0; num25 < attackAffect.AllSpiritsHp.Count; num25++)
					{
						AifgwIVOv2Q(new Pet(attackAffect.Id, (byte)(num25 + 1)), attackAffect.AllSpiritsHp[num25], num3, attackAffect, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3, P_5: true);
					}
				}
			}
			continue;
			IL_1b27:
			if (flag6 && tuple4.Item1 != Qk1gC4l4I8c)
			{
				nMegCbQ6ADd[tuple3] = (Qk1gC4l4I8c, tuple4.Item1);
			}
			object obj = ((flag5 && (object)value6 != null && !flag14 && (flag10 || CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 5 || flag15)) ? xRggwdjAD5a(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3, value5, value6) : null);
			continuationRefund = (ContinuationRefund)obj;
			if ((object)continuationRefund != null || (flag5 && flag15))
			{
				flag22 = true;
			}
			else if (flag5 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 2106 && (object)value6 != null && !flag14 && !TK7gtNmqH78(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && (flag10 || CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 5))
			{
				if (!kpBgttksG68(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3, new Pet(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseId, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseIndex), P_2: true))
				{
					if (flag46 && value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c && !value6.nOKE5cbLWer() && value6.MfkE5WpIqXi())
					{
						pet2 = value6.w3XE5VU1Fbo();
						pet3 = new Pet(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseId, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseIndex);
						Pet? pet5 = pet2;
						Pet pet6 = pet3;
						if (pet5.HasValue && pet5.GetValueOrDefault() == pet6 && v3EgC0ndTdd.GetValueOrDefault(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseId) == CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseIndex && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 != null && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 1 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.Weather == 0 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillBgFlag == 0 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsHurt && !CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss)
						{
							flag22 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.AttackAffects.All((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseId && f.Index == CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseIndex && f.PpVar.Length == 4 && f.PpVar.All((byte b2) => b2 == 0));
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
				if (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 5 && ((!flag6 && (flag14 || CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 2683)) || (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 195 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.AttackAffects.Count == 0 && ((object)value6 == null || flag14))))
				{
					flag4 = flag14 && !flag6 && (object)value6 != null && !value6.UNeE5ihGVQJ() && !value6.nOKE5cbLWer() && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.AttackAffects.Count == 0;
					MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout(0, P_1: true, P_2: false, flag4, P_4: true);
				}
				else if (XfggtfwTDCZ(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && !TK7gtNmqH78(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3))
				{
					Dictionary<(Pet, uint), Cycle> fSVgwTxZ0VL3 = FSVgwTxZ0VL;
					(Pet, uint) key8 = tuple3;
					uint qk1gC4l4I8c = Qk1gC4l4I8c;
					uint qk1gC4l4I8c2 = Qk1gC4l4I8c;
					fSVgwTxZ0VL3[key8] = new Cycle(qk1gC4l4I8c, qk1gC4l4I8c2, 3, 3, P_4: false, P_5: true);
					MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout(3, P_1: true, P_2: false);
				}
				else if (F2SgwoKQOhX(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3, value6, Qk1gC4l4I8c) && !TK7gtNmqH78(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3))
				{
					Dictionary<(Pet, uint), Cycle> fSVgwTxZ0VL4 = FSVgwTxZ0VL;
					(Pet, uint) key9 = tuple3;
					uint p_2 = value6?.DDEE5HcO9vh() ?? Qk1gC4l4I8c;
					uint qk1gC4l4I8c3 = Qk1gC4l4I8c;
					fSVgwTxZ0VL4[key9] = new Cycle(p_2, qk1gC4l4I8c3, 3, 3);
					MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout(3, P_1: true, P_2: false);
				}
				else if (flag33 && value5.qdjgtGulHfe() && (object)value6 != null && !flag14)
				{
					MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout(0, P_1: false, P_2: false);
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
					MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout(num15, P_1: false, P_2: false);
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
						List<SpiritState> source = ((CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U() != mg7gwsyPyhx.MyUin) ? mg7gwsyPyhx.MySpirits : mg7gwsyPyhx.RivalSpirits);
						num26 = GangQiPolicy.QiYunLength(source.Sum((SpiritState sp) => sp.GangB));
					}
					else
					{
						num26 = qiYunLength(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3);
					}
					num11 = num26;
					uint qk1gC4l4I8c4 = Qk1gC4l4I8c;
					uint qk1gC4l4I8c5 = Qk1gC4l4I8c;
					bool p_3 = Jtbgw67rBK0(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3);
					int? p_4 = num11;
					bool p_5 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 != null && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 3633 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.Weather == 100 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.MyProxy > 0 && !CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss;
					bool p_6 = flag3 && !TK7gtNmqH78(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3);
					bool p_7 = bP3gwylk0io(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) || F05gwgqutVa(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3);
					Pet? p_8 = ((CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 2106) ? new Pet?(new Pet(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseId, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseIndex)) : ((Pet?)null));
					value6 = new Cycle(qk1gC4l4I8c4, qk1gC4l4I8c5, 1, 1, P_4: false, p_3, p_4, p_5, p_6, p_7, p_8, HIWgtCEv9ZR(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3), pjMgwiQ23Ys(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3, array4, CS_0024_003C_003E8__locals400.FqgEOwEPELh, value6, flag14, flag16));
					FSVgwTxZ0VL[tuple3] = value6;
					MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout(1, P_1: false, P_2: false, P_3: false, P_4: false, P_5: false, value6.VxdE5BPuYoK().HasValue ? dFfgw7OqBo2(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) : ((int?)null));
				}
				else if ((object)value6 != null && flag6 && flag23 && !flag14 && (!value6.UNeE5ihGVQJ() || flag32))
				{
					int num27 = ((!flag13 || flag34) ? ((int)(Qk1gC4l4I8c - value6.DDEE5HcO9vh() + 1)) : (value6.DasE5G47ULA() + ((Qk1gC4l4I8c > value6.kvkE5ujx5JF()) ? 1 : 0)));
					num13 = num27;
					flag35 = value6.nOKE5cbLWer() || G82gwFVDul3(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3, array4, CS_0024_003C_003E8__locals400.FqgEOwEPELh, value6);
					if (value6.kvkE5ujx5JF() == Qk1gC4l4I8c)
					{
						num13 = value6.SRFE5MUEqtm();
					}
					int num28 = ((value5.jaHgmhYiKSU() == ContinuationTimingBasis.SuccessfulHits && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss) ? value6.DasE5G47ULA() : num13);
					num12 = num28;
					Cycle cycle4 = value6.zjZErz08mu1();
					cycle4.uMgE5Kig3V2(Qk1gC4l4I8c);
					cycle4.YgBE56BIEUm(num12);
					cycle4.LJGE5SG7hx9(num13);
					cycle4.YdFE5r0mGtR(flag35);
					cycle4.hPAE5j9SAG2(null);
					cycle4.RO7E58OR4E9(((object)continuationRefund != null && continuationRefund.FNogmdhUdGI()) || Jtbgw67rBK0(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) || (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 != null && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 3805 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.Weather == 16 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillBgFlag == 6 && !CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss));
					cycle4.cPbE5FgkKq1(P_0: false);
					value6 = cycle4;
					FSVgwTxZ0VL[tuple3] = value6;
					MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout((!flag35) ? num13 : 0, P_1: true, flag35, P_3: false, P_4: false, P_5: false, (flag35 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 2041) ? dFfgw7OqBo2(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) : ((int?)null));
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
						MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout(2, P_1: true, P_2: false);
					}
					else if (flag19)
					{
						MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout(0, P_1: true, P_2: true, P_3: false, P_4: true);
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
						int num30 = (((num29 & (flag44 ? 1 : 0)) != 0 && CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U() == mg7gwsyPyhx.MyUin && (object)value6 != null && !value6.nOKE5cbLWer() && !value6.UNeE5ihGVQJ() && value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c && !flag14 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 1) ? 1 : 0);
						if ((num30 & (flag6 ? 1 : 0)) != 0 && !flag16 && !abbgt9aOLJ3(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && mg7gwsyPyhx.GetActionRequestTracker().HasDifferentRequest(Qk1gC4l4I8c, CS_0024_003C_003E8__locals400.FqgEOwEPELh.VBQErkZ1GMD(), CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId) && !(value5.jaHgmhYiKSU() != ContinuationTimingBasis.ObservedExecutions || flag34) && !value5.qdjgtGulHfe() && !value5.f5QgtM8dZwZ())
						{
							SIWgw1qKjSW.TryAdd(tuple3, new PartialCast(value6, (text, valueOrDefault), CS_0024_003C_003E8__locals400.mmBEOCO4Mi3));
							MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout(0, P_1: true, P_2: true, P_3: false, P_4: true);
						}
						else if ((object)value6 != null && flag6)
						{
							MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout(0, P_1: false, P_2: true);
						}
					}
					else
					{
						MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout(0, P_1: true, P_2: true);
					}
				}
				else
				{
					MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout((!value6.nOKE5cbLWer()) ? value6.SRFE5MUEqtm() : 0, value6.SRFE5MUEqtm() > 1 || flag23, value6.nOKE5cbLWer());
				}
			}
			else
			{
				MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout(0, P_1: true, P_2: false, P_3: false, P_4: true);
			}
			if (value5.jaHgmhYiKSU() == ContinuationTimingBasis.Unknown && (flag6 || flag23))
			{
				MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout(0, flag23, P_2: true, P_3: false, MkigC6aFiMM.GetValueOrDefault((num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)).iChELPvZaBU());
			}
			if (value5.YpdgmQYmQsQ() == ContinuationDecision.Continue)
			{
				flag12 = true;
			}
			else if (bP3gwylk0io(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3))
			{
				flag12 = true;
			}
			else
			{
				flag12 = A0wgwcUC5vr(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3);
			}
			if (flag33)
			{
				VdHgwA1tdgS.Remove(tuple3);
				if (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 2443)
				{
					flag12 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.Weather == 22 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillBgFlag == 6 && num16 != 22;
				}
				if (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 3242 && flag46)
				{
					array6 = array4.Where((AttackResInfo x) => x.OffenseId == CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseId && x.OffenseIndex == CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseIndex && CS_0024_003C_003E8__locals400.uyTEOhHdT6M.ocMgw4Er2Ny(x)).Take(2).ToArray();
					if (array6.Length == 1)
					{
						num10 = Array.IndexOf(array4, array6[0]) + 1;
						FightSettlementContext fightSettlementContext4 = dbmgCdBY10V;
						if (fightSettlementContext4 == null || fightSettlementContext4.xrRgUqoOviR(num10, array6[0].OffenseId, array6[0].OffenseIndex, array6[0].SkillId))
						{
							CombatCatalog combatCatalog = sTjgCYyKNIA;
							if (combatCatalog != null && combatCatalog.Skill(array6[0].SkillId)?.DamageType == 3)
							{
								P2PgwfNvDim.Add(CS_0024_003C_003E8__locals400.FqgEOwEPELh);
							}
							int num31 = (P2PgwfNvDim.Contains(CS_0024_003C_003E8__locals400.FqgEOwEPELh) ? ((num3 < num10) ? 1 : 0) : 0);
							flag12 = (byte)num31 != 0;
						}
					}
				}
			}
			if (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss)
			{
				if (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 140)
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
			if (!flag5 || flag22 || CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss || Y3Ggt2Twnrc(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3))
			{
				int num33 = ((TwinIceMechanics.Gp7H4pQCmfo(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && (object)value6 != null && !(value6.nOKE5cbLWer() || flag14) && !TK7gtNmqH78(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3)) ? 1 : 0);
				flag24 = (byte)(num33 & (flag10 ? 1 : 0)) != 0;
				int num34 = ((flag46 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 2733 && QlagtpL8PAN(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && (object)value6 != null && !value6.UNeE5ihGVQJ() && !value6.nOKE5cbLWer() && !flag14) ? ((value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c) ? 1 : 0) : 0);
				if ((num34 & (flag10 ? 1 : 0)) != 0 && DmNgCK7ZCmd.ContainsKey(CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U()) && !TK7gtNmqH78(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3))
				{
					spiritState = gRRgtZ5hfbe(CS_0024_003C_003E8__locals400.FqgEOwEPELh);
					if (spiritState != null && spiritState.MaxHp > 0)
					{
						num35 = ((olvgCETFpRv.GetValueOrDefault(CS_0024_003C_003E8__locals400.FqgEOwEPELh) == spiritState.MaxHp) ? 1 : 0);
						goto IL_1dd0;
					}
				}
				num35 = 0;
				goto IL_1dd0;
			}
			MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)] = new Readout(0, P_1: false, P_2: false, P_3: false, P_4: true);
			goto IL_5aa7;
			IL_25e1:
			FSVgwTxZ0VL.Remove(tuple3);
			if (flag33 && (value5.YpdgmQYmQsQ() == ContinuationDecision.Unknown || CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 1868) && (abbgt9aOLJ3(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) || flag16))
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
				(Pet, uint, byte) valueOrDefault2 = DmNgCK7ZCmd.GetValueOrDefault(CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U());
				pet = valueOrDefault2.Item1;
				num9 = valueOrDefault2.Item2;
				b = valueOrDefault2.Item3;
				pet3 = CS_0024_003C_003E8__locals400.FqgEOwEPELh;
				key6 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId;
				value4 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType;
				num36 = ((pet == pet3 && num9 == key6) ? ((b == value4) ? 1 : 0) : 0);
			}
			flag8 = (byte)num36 != 0;
			if (flag8 && flag44 && flag6 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 != null && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 3189 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 1 && !flag5)
			{
				FSVgwTxZ0VL.Remove((CS_0024_003C_003E8__locals400.FqgEOwEPELh, 3188u));
			}
			if (flag8 && flag44 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 != null && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 3263 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 1 && !CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss && (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.MyImbuff & 0x8000) != 0 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.AttackAffects.Any(delegate(AttackAffect f)
			{
				if (f.Id == CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U() && f.Index == CS_0024_003C_003E8__locals400.FqgEOwEPELh.VBQErkZ1GMD())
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
				IbigCgnD89N[CS_0024_003C_003E8__locals400.FqgEOwEPELh] = Qk1gC4l4I8c;
			}
			if (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 2)
			{
				key6 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId;
				if (key6 >= 1 && key6 <= 6)
				{
					wNcgwVLZVSZ(CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U(), (byte)CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId);
				}
			}
			value4 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType;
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
			if (ContinuationDefinitionCatalog.ApTgtvAYRix.TryGetValue(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId, out value5) && (flag44 || (value5.mFPgtuQElVi() && olvgCETFpRv.GetValueOrDefault(CS_0024_003C_003E8__locals400.FqgEOwEPELh) > 0 && FSVgwTxZ0VL.ContainsKey((CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)))))
			{
				tuple3 = (CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId);
				FSVgwTxZ0VL.TryGetValue(tuple3, out value6);
				if (!(!flag2 && flag44) || CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 == null || CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId != 2997 || CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType != 5 || !CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsHurt || CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss || !aCLgwUXVjdY(value6))
				{
					flag10 = (DmNgCK7ZCmd.TryGetValue(CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U(), out value7) && (value7.Item1 != CS_0024_003C_003E8__locals400.FqgEOwEPELh || value7.Item2 != CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId || value7.Item3 != 1)) || array4.Any((AttackResInfo x) => x.OffenseId == CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U() && x.OffenseIndex == CS_0024_003C_003E8__locals400.FqgEOwEPELh.VBQErkZ1GMD() && x.SkillId != CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId && CS_0024_003C_003E8__locals400.uyTEOhHdT6M.ocMgw4Er2Ny(x));
					flag11 = e36gtsdlqBB(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3);
					flag10 |= flag11 || sFegwSDgtHn(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3, array4);
					if ((object)value6 == null && flag11 && flag6 && VdHgwA1tdgS.TryGetValue(tuple3, out value8) && value8 + 1 == Qk1gC4l4I8c && value5.jaHgmhYiKSU() == ContinuationTimingBasis.ObservedExecutions && !value5.qdjgtGulHfe() && !value5.f5QgtM8dZwZ() && !to6gwLfkXdj(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && !JgvgwDsmdNa(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && array4.Count(delegate(AttackResInfo x)
					{
						int num57 = ((x.OffenseId == CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U() && x.OffenseIndex == CS_0024_003C_003E8__locals400.FqgEOwEPELh.VBQErkZ1GMD()) ? ((x.SkillId == CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId) ? 1 : 0) : 0);
						bool flag51 = (byte)num57 != 0;
						if (flag51)
						{
							byte skillType = x.SkillType;
							bool flag52 = ((skillType == 1 || skillType == 5) ? true : false);
							flag51 = flag52;
						}
						return flag51;
					}) == 1 && ((CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 1 && value5.OsVgmZkA8FV() >= 2) || CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.AttackAffects.Any(delegate(AttackAffect e)
					{
						if (!e.IsPp && e.Id == CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseId && e.Index == CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.DefenseIndex)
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
					flag15 = (object)value6 != null && !flag14 && IQSgwJt8c7w(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, value6, value5, Qk1gC4l4I8c);
					flag10 |= CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 1808 && CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U() == mg7gwsyPyhx.MyUin && (object)value6 != null && !flag14 && mg7gwsyPyhx.GetActionRequestTracker().HasDifferentAck(Qk1gC4l4I8c, CS_0024_003C_003E8__locals400.FqgEOwEPELh.VBQErkZ1GMD(), CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId);
					flag16 = !flag15 && JgvgwDsmdNa(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3);
					int num38 = ((CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 != null && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 2045 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 1 && CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U() == mg7gwsyPyhx.MyUin && CS_0024_003C_003E8__locals400.FqgEOwEPELh.VBQErkZ1GMD() == hgsgCDVLCB9 && (object)value6 != null && !value6.nOKE5cbLWer() && !flag14 && !(value6.kvkE5ujx5JF() + 1 != Qk1gC4l4I8c || flag16) && !mg7gwsyPyhx.GetActionRequestTracker().HasMatchingRequestOrAck(Qk1gC4l4I8c, CS_0024_003C_003E8__locals400.FqgEOwEPELh.VBQErkZ1GMD(), CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId)) ? 1 : 0);
					flag17 = (byte)num38 != 0;
					tuple4 = nMegCbQ6ADd.GetValueOrDefault(tuple3);
					flag18 = Qk1gC4l4I8c > 1 && (tuple4.Item1 + 1 == Qk1gC4l4I8c || (tuple4.Item1 == Qk1gC4l4I8c && tuple4.Item2 + 1 == Qk1gC4l4I8c));
					int num39 = ((flag6 && value5.jaHgmhYiKSU() == ContinuationTimingBasis.ObservedExecutions) ? 1 : 0);
					int num40;
					if ((num39 & (flag18 ? 1 : 0)) != 0)
					{
						num40 = ((!flag16 && !abbgt9aOLJ3(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3)) ? (BxbgwkQxXTx().tt9gCjyVH0G(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) ? 1 : 0) : 0);
					}
					else
					{
						num40 = 0;
					}
					flag19 = (byte)num40 != 0;
					key6 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId;
					flag9 = ((key6 == 2279 || key6 == 3700 || key6 == 3918) ? true : false);
					if (flag9 && flag6)
					{
						bool flag49 = fTVgwQbvN5T(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3, array4, num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh);
						flag20 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 3918 && array4.Any(delegate(AttackResInfo x)
						{
							CallbackScope122_2 CS_0024_003C_003E8__locals402 = new CallbackScope122_2();
							CS_0024_003C_003E8__locals402.KpFEORLowfC = x;
							return CS_0024_003C_003E8__locals402.KpFEORLowfC.OffenseId == CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U() && CS_0024_003C_003E8__locals402.KpFEORLowfC.OffenseIndex == CS_0024_003C_003E8__locals400.FqgEOwEPELh.VBQErkZ1GMD() && CS_0024_003C_003E8__locals402.KpFEORLowfC != null && CS_0024_003C_003E8__locals402.KpFEORLowfC.SkillType == 1 && CS_0024_003C_003E8__locals402.KpFEORLowfC.SkillId == 3917 && !CS_0024_003C_003E8__locals402.KpFEORLowfC.IsMiss && CS_0024_003C_003E8__locals402.KpFEORLowfC.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals402.KpFEORLowfC.DefenseId && f.Index == CS_0024_003C_003E8__locals402.KpFEORLowfC.DefenseIndex && f.IsPp);
						});
						int num41 = (flag49 ? 1 : (abbgt9aOLJ3(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) ? 1 : 0));
						if ((num41 | (flag16 ? 1 : 0)) != 0)
						{
							DjbgCyvCiiS[tuple3] = (Qk1gC4l4I8c, Qk1gC4l4I8c);
							flag19 = false;
							flag21 = false;
							goto IL_1b27;
						}
						if (DjbgCyvCiiS.TryGetValue(tuple3, out value9) && value9.Item2 + 1 == Qk1gC4l4I8c && Qk1gC4l4I8c - value9.Item1 < value5.tMpgm1i34PP() && (flag19 || flag20 || flag10 || CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 5))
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
				aYXgwmsVkrG(CS_0024_003C_003E8__locals400.FqgEOwEPELh, num3);
				Dictionary<(string, int), Readout> dictionary2 = ogggCoQqABO;
				(string, int) key12 = (text, valueOrDefault);
				Readout readout2 = (MkigC6aFiMM[(num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, 2997u)] = new Readout(0, P_1: true, P_2: false, P_3: false, P_4: true));
				Readout readout4 = readout2;
				Readout value16 = readout4;
				dictionary2[key12] = value16;
			}
			goto IL_5aa7;
			IL_223f:
			int num43 = ((flag9 && value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c && !flag16 && !TK7gtNmqH78(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && !CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss) ? (PandoraMechanics.a8RHHBa7Kfq(mg7gwsyPyhx.State, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3, (CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U() != mg7gwsyPyhx.MyUin) ? 1 : 0, value6.DasE5G47ULA(), out P_) ? 1 : 0) : 0);
			flag31 = (byte)num43 != 0;
			flag9 = flag31 || flag30;
			if (!flag9)
			{
				key6 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId;
				P_ = ((key6 == 2733 || key6 == 3871) ? true : false);
				int num44 = ((P_ && (object)value6 != null && value6.UNeE5ihGVQJ()) ? ((value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c) ? 1 : 0) : 0);
				int num45 = (((num44 & (flag10 ? 1 : 0)) != 0 && !TK7gtNmqH78(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && !CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss) ? (Bo9gwENiKF2(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) ? 1 : 0) : 0);
				flag9 = (byte)num45 != 0;
			}
			flag32 = flag9;
			int num46 = ((CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 5) ? 1 : (Gl2gCcc9qm1.Contains(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) ? 1 : 0));
			flag23 = (num46 | (flag10 ? 1 : 0) | (flag31 ? 1 : 0) | (flag15 ? 1 : 0) | (flag17 ? 1 : 0) | (flag21 ? 1 : 0) | (flag29 ? 1 : 0)) != 0 || H3agtzVyIB7(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) || ((value5.xVZgmtLmRFq() || value5.f5QgtM8dZwZ()) && (object)value6 != null && !flag16 && !TK7gtNmqH78(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3));
			if (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 3599 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss && (object)value6 != null && value6.DDEE5HcO9vh() < Qk1gC4l4I8c && !flag14 && !flag16 && !TK7gtNmqH78(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3))
			{
				flag23 = true;
			}
			flag23 |= SsLgwxp4gQU(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3);
			int num47 = ((!flag19 && flag6 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 1) ? 1 : 0);
			if ((num47 & (flag8 ? 1 : 0)) == 0 || flag10)
			{
				flag33 = false;
			}
			else
			{
				int num48 = (((object)value6 == null) ? 1 : (abbgt9aOLJ3(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) ? 1 : 0));
				flag33 = (byte)(num48 | (flag16 ? 1 : 0) | (flag14 ? 1 : 0)) != 0;
			}
			flag34 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 3268;
			if (!flag2 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 2997 && flag33)
			{
				aYXgwmsVkrG(CS_0024_003C_003E8__locals400.FqgEOwEPELh, num3 - 1);
			}
			if (!flag2 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 != null && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 2856 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 5 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsHurt && !CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss)
			{
				list2 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.AttackAffects;
				if (list2 != null && list2.Count == 0)
				{
					continuationEffectNotice2 = I5ggwtSLa6Q(CS_0024_003C_003E8__locals400.FqgEOwEPELh, num3, P_2: false);
					if ((object)continuationEffectNotice2 != null)
					{
						t3CgC8L2Af4.Add(continuationEffectNotice2);
					}
				}
			}
			int num49;
			if (flag34 && (object)value6 != null)
			{
				flag33 &= abbgt9aOLJ3(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) || flag16;
				flag23 = flag23 || (!flag33 && !flag14 && flag6);
				if (!flag2)
				{
					if (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 != null && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 5 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsHurt && !CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss)
					{
						list2 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.AttackAffects;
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
			if (MkigC6aFiMM.TryGetValue((num3, CS_0024_003C_003E8__locals400.FqgEOwEPELh, CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId), out value10) && !value10.SvfELgK1kOL())
			{
				ogggCoQqABO[(text, valueOrDefault)] = value10;
			}
			goto IL_5aa7;
			IL_1dd0:
			flag25 = (byte)num35 != 0;
			int num50 = ((flag46 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 1878 && QlagtpL8PAN(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && (object)value6 != null && !value6.UNeE5ihGVQJ() && !value6.nOKE5cbLWer() && !flag14) ? ((value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c) ? 1 : 0) : 0);
			flag26 = (num50 & (flag10 ? 1 : 0)) != 0 && !TK7gtNmqH78(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 != null && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.Weather == 0 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillBgFlag == 0;
			flag27 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 1840 && flag11 && QlagtpL8PAN(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && (object)value6 != null && value6.DasE5G47ULA() == 1 && !value6.nOKE5cbLWer() && value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c && !flag14;
			int num51 = ((flag46 && QlagtpL8PAN(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && (object)value6 != null && !value6.nOKE5cbLWer() && !flag14) ? ((value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c) ? 1 : 0) : 0);
			int num52 = (((num51 & (flag10 ? 1 : 0)) != 0 && !TK7gtNmqH78(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 != null && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.Weather == 0 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillBgFlag == 0 && ((CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 2385 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.MyImdebuff == 1 && (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.MyImbuff & 0x8000) != 0) || (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 1960 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.OtherImdebuff == 1) || (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 2856 && Q32gw0uUCM3(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3)) || (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 3188 && value6.DasE5G47ULA() == 3 && value6.DDEE5HcO9vh() + 3 == Qk1gC4l4I8c && (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.MyImbuff & 0x8000) != 0) || (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 1818 && value6.kWhE5nXw2nL() && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.MyProxy == 100))) ? 1 : 0);
			flag28 = (byte)num52 != 0;
			flag29 = flag46 && (object)value6 != null && value6.kWhE5nXw2nL() && !value6.nOKE5cbLWer() && !flag14 && value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c && !TK7gtNmqH78(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && !flag16 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 != null && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 195 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 1 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.Weather == 0 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillBgFlag == 0 && num16 == 18 && lWbgwH2bin1(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3);
			int num53 = ((flag46 && (object)value6 != null && !value6.nOKE5cbLWer() && !flag14) ? ((value6.kvkE5ujx5JF() + 1 == Qk1gC4l4I8c) ? 1 : 0) : 0);
			int num54 = (((num53 & (flag10 ? 1 : 0)) != 0 && DmNgCK7ZCmd.ContainsKey(CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U()) && !TK7gtNmqH78(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3 != null && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 3038 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillType == 1 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.Weather == 0 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillBgFlag == 0 && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsHurt && !CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.IsMiss) ? ((num16 != 10) ? ((QlagtpL8PAN(CS_0024_003C_003E8__locals400.mmBEOCO4Mi3) && CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.MyImdebuff == 1) ? (((CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.MyImbuff & 0x8000) != 0) ? 1 : 0) : 0) : (CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.AttackAffects.Any(delegate(AttackAffect effect)
			{
				if (effect.Id == CS_0024_003C_003E8__locals400.FqgEOwEPELh.mwPErNYnf7U() && effect.Index == CS_0024_003C_003E8__locals400.FqgEOwEPELh.VBQErkZ1GMD() && !effect.IsPp)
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
			flag9 = CS_0024_003C_003E8__locals400.mmBEOCO4Mi3.SkillId == 3911;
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
				lusgwwlc5oJ(CS_0024_003C_003E8__locals400.FqgEOwEPELh, value6);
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

	[IteratorStateMachine(typeof(FarCloudEndingsIterator))]
	private IEnumerable<ContinuationEffectNotice> xOlgwjWiahq(int P_0, bool P_1)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new FarCloudEndingsIterator(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__order = P_0,
			_003C_003E3__roundClosed = P_1
		};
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

	internal IEnumerable<ContinuationEffectNotice> ifYgwCnrIvo(uint P_0)
	{
		CallbackScope130_0 CS_0024_003C_003E8__locals2 = new CallbackScope130_0();
		CS_0024_003C_003E8__locals2.a1eEONnZK4J = P_0;
		return t3CgC8L2Af4.Where((ContinuationEffectNotice n) => n.Round == CS_0024_003C_003E8__locals2.a1eEONnZK4J);
	}

	internal bool wUQgwhvFZnv(int P_0)
	{
		return a0AgCSVdxKq.Contains(P_0);
	}

	internal int r77gwXFYjH1(uint P_0, byte P_1)
	{
		Cycle valueOrDefault = FSVgwTxZ0VL.GetValueOrDefault((new Pet(P_0, P_1), 3268u));
		if ((object)valueOrDefault != null)
		{
			int? num = valueOrDefault.sQQE5DxcMH1();
			if (num.HasValue)
			{
				int valueOrDefault2 = num.GetValueOrDefault();
				if (!valueOrDefault.Ya7E5LbiSRO())
				{
					return Math.Max(0, valueOrDefault2 - (int)(Qk1gC4l4I8c - valueOrDefault.DDEE5HcO9vh()) - 1);
				}
			}
		}
		return 0;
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

	public bool IsConfirmedContinuation(AttackResInfo action, int order)
	{
		if (MkigC6aFiMM.TryGetValue((order, new Pet(action.OffenseId, action.OffenseIndex), action.SkillId), out var value) && value.km7E5zTbBof() && !value.SvfELgK1kOL())
		{
			return value.edbE5Abmb2v() > 0;
		}
		return false;
	}

	internal bool KX8gwRO20Jt(AttackResInfo P_0, int P_1)
	{
		Readout valueOrDefault = MkigC6aFiMM.GetValueOrDefault((P_1, new Pet(P_0.OffenseId, P_0.OffenseIndex), P_0.SkillId));
		if (valueOrDefault.edbE5Abmb2v() == 1 && !valueOrDefault.km7E5zTbBof() && !valueOrDefault.SvfELgK1kOL())
		{
			return !valueOrDefault.iChELPvZaBU();
		}
		return false;
	}

	private bool fTVgwQbvN5T(AttackResInfo P_0, AttackResInfo[] P_1, int P_2, Pet P_3)
	{
		CallbackScope136_0 CS_0024_003C_003E8__locals17 = new CallbackScope136_0();
		CS_0024_003C_003E8__locals17.bH0EOkaH3cX = P_0;
		if (CS_0024_003C_003E8__locals17.bH0EOkaH3cX.SkillType != 1 || CS_0024_003C_003E8__locals17.bH0EOkaH3cX.IsMiss)
		{
			return false;
		}
		if (CS_0024_003C_003E8__locals17.bH0EOkaH3cX.SkillId != 3918)
		{
			if (CS_0024_003C_003E8__locals17.bH0EOkaH3cX.SkillId == 3700)
			{
				return p2KgtAmFcKI(CS_0024_003C_003E8__locals17.bH0EOkaH3cX);
			}
			AttackAffect attackAffect = CS_0024_003C_003E8__locals17.bH0EOkaH3cX.AttackAffects.FirstOrDefault();
			if (attackAffect != null && attackAffect.IsPp && attackAffect.Id == P_3.mwPErNYnf7U() && attackAffect.Index == P_3.VBQErkZ1GMD())
			{
				return CS_0024_003C_003E8__locals17.bH0EOkaH3cX.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals17.bH0EOkaH3cX.DefenseId && f.Index == CS_0024_003C_003E8__locals17.bH0EOkaH3cX.DefenseIndex && f.HpVar.HitTimes > 0);
			}
			return false;
		}
		if (CS_0024_003C_003E8__locals17.bH0EOkaH3cX.MyProxy == 0 || !CS_0024_003C_003E8__locals17.bH0EOkaH3cX.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals17.bH0EOkaH3cX.DefenseId && f.Index == CS_0024_003C_003E8__locals17.bH0EOkaH3cX.DefenseIndex && f.HpVar.HpV < 0))
		{
			return false;
		}
		int num = P_2 - 2;
		AttackResInfo attackResInfo;
		while (true)
		{
			if (num >= 0)
			{
				attackResInfo = P_1[num];
				if (attackResInfo.OffenseId == P_3.mwPErNYnf7U() && attackResInfo.OffenseIndex == P_3.VBQErkZ1GMD())
				{
					break;
				}
				if (attackResInfo.DefenseId == P_3.mwPErNYnf7U() && attackResInfo.DefenseIndex == P_3.VBQErkZ1GMD())
				{
					return CS_0024_003C_003E8__locals17.bH0EOkaH3cX.MyProxy > attackResInfo.OtherProxy;
				}
				num--;
				continue;
			}
			SpiritState spiritState = gRRgtZ5hfbe(P_3);
			if (spiritState != null && spiritState.FieldStatusKnown)
			{
				return CS_0024_003C_003E8__locals17.bH0EOkaH3cX.MyProxy > spiritState.Proxy;
			}
			return false;
		}
		return CS_0024_003C_003E8__locals17.bH0EOkaH3cX.MyProxy > attackResInfo.MyProxy;
	}

	internal bool lNSgwNEUCP1(AttackResInfo P_0, int P_1)
	{
		if (IsConfirmedContinuation(P_0, P_1))
		{
			ContinuationDefinition valueOrDefault = ContinuationDefinitionCatalog.ApTgtvAYRix.GetValueOrDefault(P_0.SkillId);
			if ((object)valueOrDefault != null && !valueOrDefault.V0mgtb5Vjgi())
			{
				ContinuationRefund[] array = valueOrDefault.EU7gtLS1yyi();
				if (array != null)
				{
					return array.Length == 0;
				}
			}
			return false;
		}
		return false;
	}

	internal bool nCWgw2FZXrQ(AttackResInfo P_0, uint P_1, FightResult? frame = null)
	{
		CallbackScope138_0 CS_0024_003C_003E8__locals35 = new CallbackScope138_0();
		CS_0024_003C_003E8__locals35.KnlEO107KMn = P_0;
		CS_0024_003C_003E8__locals35.tYuEOfdvvcB = this;
		Pet pet = new Pet(CS_0024_003C_003E8__locals35.KnlEO107KMn.OffenseId, CS_0024_003C_003E8__locals35.KnlEO107KMn.OffenseIndex);
		if (CS_0024_003C_003E8__locals35.KnlEO107KMn.SkillType == 1 && P_1 >= Qk1gC4l4I8c && P_1 <= Qk1gC4l4I8c + 1 && v3EgC0ndTdd.GetValueOrDefault(pet.mwPErNYnf7U()) == pet.VBQErkZ1GMD() && olvgCETFpRv.GetValueOrDefault(pet) > 0 && (pet.mwPErNYnf7U() != mg7gwsyPyhx.MyUin || !mg7gwsyPyhx.GetActionRequestTracker().HasMatchingAck(P_1, pet.VBQErkZ1GMD(), CS_0024_003C_003E8__locals35.KnlEO107KMn.SkillId)))
		{
			int num = ((CS_0024_003C_003E8__locals35.KnlEO107KMn != null && CS_0024_003C_003E8__locals35.KnlEO107KMn.SkillId == 3491 && CS_0024_003C_003E8__locals35.KnlEO107KMn.Weather == 16 && CS_0024_003C_003E8__locals35.KnlEO107KMn.SkillBgFlag == 3) ? ((frame != null) ? (frame.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>().TakeWhile((AttackResInfo head) => head != CS_0024_003C_003E8__locals35.KnlEO107KMn)
				.Any((AttackResInfo head) => head.SkillType == 1 && head.SkillId != CS_0024_003C_003E8__locals35.KnlEO107KMn.SkillId && head.OffenseId == CS_0024_003C_003E8__locals35.KnlEO107KMn.OffenseId && head.OffenseIndex == CS_0024_003C_003E8__locals35.KnlEO107KMn.OffenseIndex && head.Weather == CS_0024_003C_003E8__locals35.KnlEO107KMn.Weather && head.SkillBgFlag == CS_0024_003C_003E8__locals35.KnlEO107KMn.SkillBgFlag && CS_0024_003C_003E8__locals35.tYuEOfdvvcB.spvgtUy0MTh(head)) ? 1 : 0) : 0) : 0);
			bool flag = (byte)num != 0;
			if (frame == null || CS_0024_003C_003E8__locals35.KnlEO107KMn.SkillId != 2106 || !MDGgwr43373(CS_0024_003C_003E8__locals35.KnlEO107KMn, frame.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>().SkipWhile((AttackResInfo h) => h != CS_0024_003C_003E8__locals35.KnlEO107KMn)
				.Skip(1)))
			{
				if (frame != null && CS_0024_003C_003E8__locals35.KnlEO107KMn.SkillId == 2103 && xLJgw55ge4l(CS_0024_003C_003E8__locals35.KnlEO107KMn, frame.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>().SkipWhile((AttackResInfo h) => h != CS_0024_003C_003E8__locals35.KnlEO107KMn)
					.Skip(1)))
				{
					return false;
				}
				if (frame == null || CS_0024_003C_003E8__locals35.KnlEO107KMn.SkillId != 3676 || !sFegwSDgtHn(CS_0024_003C_003E8__locals35.KnlEO107KMn, frame.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>()))
				{
					if (!SsLgwxp4gQU(CS_0024_003C_003E8__locals35.KnlEO107KMn) && !H3agtzVyIB7(CS_0024_003C_003E8__locals35.KnlEO107KMn))
					{
						if (FSVgwTxZ0VL.TryGetValue((pet, CS_0024_003C_003E8__locals35.KnlEO107KMn.SkillId), out var value) && value.DDEE5HcO9vh() < P_1 && ContinuationDefinitionCatalog.ApTgtvAYRix.TryGetValue(CS_0024_003C_003E8__locals35.KnlEO107KMn.SkillId, out var value2) && !value2.f5QgtM8dZwZ() && !N28gtQnwnYa(value, value2, P_1) && (!JgvgwDsmdNa(CS_0024_003C_003E8__locals35.KnlEO107KMn) || IQSgwJt8c7w(CS_0024_003C_003E8__locals35.KnlEO107KMn, pet, value, value2, P_1)) && (!to6gwLfkXdj(CS_0024_003C_003E8__locals35.KnlEO107KMn) || flag) && !A0wgwcUC5vr(CS_0024_003C_003E8__locals35.KnlEO107KMn) && !paggwMLHFJu(CS_0024_003C_003E8__locals35.KnlEO107KMn))
						{
							return !qRZgt1jw3KE(CS_0024_003C_003E8__locals35.KnlEO107KMn, P_1);
						}
						return false;
					}
					return true;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	[CompilerGenerated]
	private bool ptigw98QZh7(KeyValuePair<(Pet, uint), uint> P_0)
	{
		return Qk1gC4l4I8c - P_0.Value > 1;
	}

	static ContinuationMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
