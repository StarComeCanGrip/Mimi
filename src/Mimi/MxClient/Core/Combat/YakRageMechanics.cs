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

public sealed class YakRageMechanics
{
	private  struct Pet : IEquatable<Pet>
	{
		[CompilerGenerated]
		private  uint bfduziPqnvO;

		[CompilerGenerated]
		private  byte kbYuzFuiAYw;

		public Pet(uint P_0, byte P_1)
		{
			bfduziPqnvO = P_0;
			kbYuzFuiAYw = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint uNjuzDkLDxb()
		{
			return bfduziPqnvO;
		}

		[SpecialName]
		[CompilerGenerated]
		public void uA4uzJcva2L(uint P_0)
		{
			bfduziPqnvO = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte P3BuzYl4Crd()
		{
			return kbYuzFuiAYw;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Wp7uz424Dkj(byte P_0)
		{
			kbYuzFuiAYw = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (Q5ruz8BgSEg(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool Q5ruz8BgSEg(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(uNjuzDkLDxb().ToString());
			P_0.Append(", Index = ");
			P_0.Append(P3BuzYl4Crd().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(bfduziPqnvO) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(kbYuzFuiAYw);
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
			if (EqualityComparer<uint>.Default.Equals(bfduziPqnvO, P_0.bfduziPqnvO))
			{
				return EqualityComparer<byte>.Default.Equals(kbYuzFuiAYw, P_0.kbYuzFuiAYw);
			}
			return false;
		}

		[CompilerGenerated]
		public void l7VuzO1fW9b(out uint P_0, out byte P_1)
		{
			P_0 = uNjuzDkLDxb();
			P_1 = P3BuzYl4Crd();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal  struct Span : IEquatable<Span>
	{
		[CompilerGenerated]
		private  int PBxuzZKelAj;

		[CompilerGenerated]
		private  int QQQuzUNtiVV;

		[CompilerGenerated]
		private  int QCbuzmY5YZQ;

		public Span(int P_0, int P_1, int P_2)
		{
			PBxuzZKelAj = P_0;
			QQQuzUNtiVV = P_1;
			QCbuzmY5YZQ = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public int Vceuz3Mkw3u()
		{
			return PBxuzZKelAj;
		}

		[SpecialName]
		[CompilerGenerated]
		public void xeCuzVk3JwA(int P_0)
		{
			PBxuzZKelAj = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int x8yuzI2Rfdw()
		{
			return QQQuzUNtiVV;
		}

		[SpecialName]
		[CompilerGenerated]
		public void fsLuzWph5t6(int P_0)
		{
			QQQuzUNtiVV = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int osQuzvu9sLk()
		{
			return QCbuzmY5YZQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void eNGuzBbVE2d(int P_0)
		{
			QCbuzmY5YZQ = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Span");
			stringBuilder.Append(" { ");
			if (r35uzncTVAK(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool r35uzncTVAK(StringBuilder P_0)
		{
			P_0.Append("Min = ");
			P_0.Append(Vceuz3Mkw3u().ToString());
			P_0.Append(", Max = ");
			P_0.Append(x8yuzI2Rfdw().ToString());
			P_0.Append(", Flames = ");
			P_0.Append(osQuzvu9sLk().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Span P_0, Span P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Span P_0, Span P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<int>.Default.GetHashCode(PBxuzZKelAj) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(QQQuzUNtiVV)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(QCbuzmY5YZQ);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Span)
			{
				return Equals((Span)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Span P_0)
		{
			if (EqualityComparer<int>.Default.Equals(PBxuzZKelAj, P_0.PBxuzZKelAj) && EqualityComparer<int>.Default.Equals(QQQuzUNtiVV, P_0.QQQuzUNtiVV))
			{
				return EqualityComparer<int>.Default.Equals(QCbuzmY5YZQ, P_0.QCbuzmY5YZQ);
			}
			return false;
		}

		[CompilerGenerated]
		public void e2WuzaG0GE5(out int P_0, out int P_1, out int P_2)
		{
			P_0 = Vceuz3Mkw3u();
			P_1 = x8yuzI2Rfdw();
			P_2 = osQuzvu9sLk();
		}

		static Span()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class HealingEvidence : IEquatable<HealingEvidence>
	{
		[CompilerGenerated]
		private  int jBcuz1srSCM;

		[CompilerGenerated]
		private  int ifVuzfO4E6R;

		[CompilerGenerated]
		private  string AuouzzvjiLU;

		[CompilerGenerated]
		private Type tmnuzR3wlO9
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.YakRageMechanics.HealingEvidence).TypeHandle);
			}
		}

		public HealingEvidence(int P_0, int P_1, string P_2)
		{
			jBcuz1srSCM = P_0;
			ifVuzfO4E6R = P_1;
			AuouzzvjiLU = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public int Iq6uzQqJm7y()
		{
			return jBcuz1srSCM;
		}

		[SpecialName]
		[CompilerGenerated]
		public void IoZuzNUa0Nj(int P_0)
		{
			jBcuz1srSCM = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int fxJuz9I6Z4j()
		{
			return ifVuzfO4E6R;
		}

		[SpecialName]
		[CompilerGenerated]
		public void AFFuzk46NiQ(int P_0)
		{
			ifVuzfO4E6R = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string XFNuzsicmn5()
		{
			return AuouzzvjiLU;
		}

		[SpecialName]
		[CompilerGenerated]
		public void p9guzTNZOgD(string P_0)
		{
			AuouzzvjiLU = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("HealingEvidence");
			stringBuilder.Append(" { ");
			if (!fZBuzwRHiZ0(stringBuilder))
			{
			}
			else
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool fZBuzwRHiZ0(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Min = ");
			P_0.Append(Iq6uzQqJm7y().ToString());
			P_0.Append(", Max = ");
			P_0.Append(fxJuz9I6Z4j().ToString());
			P_0.Append(", Proof = ");
			P_0.Append((object?)XFNuzsicmn5());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(HealingEvidence? P_0, HealingEvidence? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(HealingEvidence? P_0, HealingEvidence? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(tmnuzR3wlO9) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(jBcuz1srSCM)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(ifVuzfO4E6R)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(AuouzzvjiLU);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as HealingEvidence);
		}

		[CompilerGenerated]
		public bool Equals(HealingEvidence? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && tmnuzR3wlO9 == P_0.tmnuzR3wlO9 && EqualityComparer<int>.Default.Equals(jBcuz1srSCM, P_0.jBcuz1srSCM) && EqualityComparer<int>.Default.Equals(ifVuzfO4E6R, P_0.ifVuzfO4E6R))
				{
					return EqualityComparer<string>.Default.Equals(AuouzzvjiLU, P_0.AuouzzvjiLU);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public HealingEvidence w37uzCacwba()
		{
			return new HealingEvidence(this);
		}

		[CompilerGenerated]
		private HealingEvidence(HealingEvidence P_0)
		{
			jBcuz1srSCM = P_0.jBcuz1srSCM;
			ifVuzfO4E6R = P_0.ifVuzfO4E6R;
			AuouzzvjiLU = P_0.AuouzzvjiLU;
		}

		[CompilerGenerated]
		public void TZKuzhPTKDB(out int P_0, out int P_1, out string P_2)
		{
			P_0 = Iq6uzQqJm7y();
			P_1 = fxJuz9I6Z4j();
			P_2 = XFNuzsicmn5();
		}

		static HealingEvidence()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public sealed class DeductionReadout : IEquatable<DeductionReadout>
	{

		[CompilerGenerated]
		private Type TSIKbgIfqZu
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.YakRageMechanics.DeductionReadout).TypeHandle);
			}
		}

		public uint Round { get; init; }

		public int Before { get; init; }

		public int Cost { get; init; }

		public int After { get; init; }

		public DeductionReadout(uint Round, int Before, int Cost, int After)
		{
			this.Round = Round;
			this.Before = Before;
			this.Cost = Cost;
			this.After = After;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DeductionReadout");
			stringBuilder.Append(" { ");
			if (c6RKbbc2e85(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool c6RKbbc2e85(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Round = ");
			P_0.Append(Round.ToString());
			P_0.Append(", Before = ");
			P_0.Append(Before.ToString());
			P_0.Append(", Cost = ");
			P_0.Append(Cost.ToString());
			P_0.Append(", After = ");
			P_0.Append(After.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(DeductionReadout? left, DeductionReadout? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(DeductionReadout? left, DeductionReadout? right)
		{
			if ((object)left != right)
			{
				return left?.Equals(right) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Type>.Default.GetHashCode(TSIKbgIfqZu) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.Round)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Before)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Cost)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.After);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as DeductionReadout);
		}

		[CompilerGenerated]
		public bool Equals(DeductionReadout? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null)
				{
					while (TSIKbgIfqZu == other.TSIKbgIfqZu)
					{
						while (true)
						{
							IL_003d:
							if (!EqualityComparer<uint>.Default.Equals(this.Round, other.Round))
							{
								int num = 11;
								while (true)
								{
									switch (num)
									{
									case 991:
										break;
									case 0:
										goto end_IL_0003;
									default:
										goto IL_003d;
									case 1:
									case 11:
										goto end_IL_0028;
									case 3:
										goto IL_007a;
									}
									continue;
									end_IL_0003:
									break;
								}
								break;
							}
							goto IL_007a;
							IL_007a:
							if (!EqualityComparer<int>.Default.Equals(this.Before, other.Before) || !EqualityComparer<int>.Default.Equals(this.Cost, other.Cost))
							{
								goto end_IL_0028;
							}
							return EqualityComparer<int>.Default.Equals(this.After, other.After);
						}
						continue;
						end_IL_0028:
						break;
					}
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private DeductionReadout(DeductionReadout original)
		{
			this.Round = original.Round;
			this.Before = original.Before;
			this.Cost = original.Cost;
			this.After = original.After;
		}

		[CompilerGenerated]
		public void Deconstruct(out uint Round, out int Before, out int Cost, out int After)
		{
			Round = this.Round;
			Before = this.Before;
			Cost = this.Cost;
			After = this.After;
		}

		static DeductionReadout()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class RageRoundState
	{
		public int k7dKbPtJ3IH;

		public List<Span> hCNKbGZ3JaX;

		public uint RtpKb65JkXf;

		public bool xE0KboiP4Tr;

		public bool TpSKbMg90LM;

		public bool PxRKbSnS2y5;

		public bool GdBKbx0E87C;

		public string IbEKbcJE39r;

		public string ejuKbre1tRi;

		public string hSaKb5wQ0xR;

		public string dF6KbLEugRh;

		public bool bwvKb8Buvh7;

		public DeductionReadout? NkZKbORayR1;

		public (int, int)? K53KbDRgIBK;

		public RageRoundState()
		{
			hCNKbGZ3JaX = new List<Span>
			{
				new Span(0, 0, 0)
			};
			IbEKbcJE39r = "";
			ejuKbre1tRi = "";
			hSaKb5wQ0xR = "";
			dF6KbLEugRh = "";
		}

		static RageRoundState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class RageCandidateState
	{
		public HealingEvidence? peoKbdsw9ij;

		public required List<Span> jhdKbYYg5nQ;

		public required int[] moDKb4uVKx1;

		public readonly int[] kgYKbeU0Rt3;

		public readonly HashSet<byte> cUgKbidCYDN;

		public readonly HashSet<string> sv6KbFXWGaP;

		public bool v26Kb7sGbrA;

		public bool EBIKbnAr3an;

		public bool gNqKbaZafT8;

		public bool Vr8Kb3AEsR6;

		public (int, int)? OjrKbVIVZVT;

		public RageCandidateState()
		{
			kgYKbeU0Rt3 = new int[8];
			cUgKbidCYDN = new HashSet<byte>();
			sv6KbFXWGaP = new HashSet<string>(StringComparer.Ordinal);
		}

		static RageCandidateState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class RageActionObservation
	{
		public HealingEvidence? h0ZKbI8SHJg;

		public required List<Span> D87KbW6h528;

		public required Pet nIkKbqVw6wX;

		public int CE9KbvhOthc;

		public int zfGKbBkhvPO;

		public int bpCKbj89Djr;

		public bool N2kKbZ6Z5Ev;

		public bool LmfKbU9W2Vl;

		public bool XyjKbmJsYTW;

		public bool VyUKbtmKYlF;

		public bool w8HKbwVJr3Z;

		public bool MlAKbCLoPVo;

		public bool R86KbhuWjmM;

		public int? NSRKbX51dlB;

		public bool NaVKbRiyYCp;

		public bool uFHKbQQAB3J;

		public bool XTLKbNBrNFY;

		public (int, int)? CGcKb24jKsf;

		public readonly List<(Pet, HpVar)> LaqKb9tixOc;

		public readonly HashSet<string> rLxKbkT3430;

		public RageActionObservation()
		{
			LaqKb9tixOc = new List<(Pet, HpVar)>();
			rLxKbkT3430 = new HashSet<string>(StringComparer.Ordinal);
		}

		static RageActionObservation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class RageSourceObservation
	{
		public required string Bk8KbswXnGh;

		public required List<Span> flEKbTlKlFA;

		public uint gCjKbAZ5fjS;

		public int TVVKb1hhpD7;

		public bool zxJKbfCtORf;

		public RageSourceObservation()
		{
		}

		static RageSourceObservation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class MagicHit : IEquatable<MagicHit>
	{
		[CompilerGenerated]
		private  Pet WFHKy47UFYq;

		[CompilerGenerated]
		private Type MNkKy01N6gj
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.YakRageMechanics.MagicHit).TypeHandle);
			}
		}

		public Pet Target { get; init; }

		[CompilerGenerated]
		private  uint jTpKyi6tZBq;

		[CompilerGenerated]
		private  int rJTKyFAsU3r;

		[CompilerGenerated]
		private  int ttYKy7hlkSo;

		[CompilerGenerated]
		private  int XjaKyngR1B4;

		[CompilerGenerated]
		private  int jCWKyaoeEvt;

		public MagicHit(Pet P_0, Pet P_1, uint P_2, int P_3, int P_4, int P_5, int P_6)
		{
			WFHKy47UFYq = P_0;
			this.Target = P_1;
			jTpKyi6tZBq = P_2;
			rJTKyFAsU3r = P_3;
			ttYKy7hlkSo = P_4;
			XjaKyngR1B4 = P_5;
			jCWKyaoeEvt = P_6;
		}

		[SpecialName]
		[CompilerGenerated]
		public Pet mCqKyE0mYJS()
		{
			return WFHKy47UFYq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void CNUKyuvFcI6(Pet P_0)
		{
			WFHKy47UFYq = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint rc3Ky6Ln9hO()
		{
			return jTpKyi6tZBq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ggiKyoC4BCS(uint P_0)
		{
			jTpKyi6tZBq = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int dHqKySeLiv8()
		{
			return rJTKyFAsU3r;
		}

		[SpecialName]
		[CompilerGenerated]
		public void fJAKyxRHAlC(int P_0)
		{
			rJTKyFAsU3r = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int jZAKyrEXdrb()
		{
			return ttYKy7hlkSo;
		}

		[SpecialName]
		[CompilerGenerated]
		public void l8BKy5CO57f(int P_0)
		{
			ttYKy7hlkSo = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int QKOKy87Q1ED()
		{
			return XjaKyngR1B4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void TBpKyOHyfbH(int P_0)
		{
			XjaKyngR1B4 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int RwEKyJvNxoy()
		{
			return jCWKyaoeEvt;
		}

		[SpecialName]
		[CompilerGenerated]
		public void w6CKydDNeVg(int P_0)
		{
			jCWKyaoeEvt = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MagicHit");
			stringBuilder.Append(" { ");
			if (SVWKyb6FAiW(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool SVWKyb6FAiW(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Caster = ");
			P_0.Append(mCqKyE0mYJS().ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", Round = ");
			P_0.Append(rc3Ky6Ln9hO().ToString());
			P_0.Append(", Power = ");
			P_0.Append(dHqKySeLiv8().ToString());
			P_0.Append(", Ma = ");
			P_0.Append(jZAKyrEXdrb().ToString());
			P_0.Append(", Md = ");
			P_0.Append(QKOKy87Q1ED().ToString());
			P_0.Append(", RageBeforeMax = ");
			P_0.Append(RwEKyJvNxoy().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(MagicHit? P_0, MagicHit? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(MagicHit? P_0, MagicHit? P_1)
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
			return ((((((EqualityComparer<Type>.Default.GetHashCode(MNkKy01N6gj) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(WFHKy47UFYq)) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(jTpKyi6tZBq)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(rJTKyFAsU3r)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(ttYKy7hlkSo)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(XjaKyngR1B4)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(jCWKyaoeEvt);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as MagicHit);
		}

		[CompilerGenerated]
		public bool Equals(MagicHit? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && MNkKy01N6gj == P_0.MNkKy01N6gj && EqualityComparer<Pet>.Default.Equals(WFHKy47UFYq, P_0.WFHKy47UFYq) && EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target))
				{
					if (EqualityComparer<uint>.Default.Equals(jTpKyi6tZBq, P_0.jTpKyi6tZBq) && EqualityComparer<int>.Default.Equals(rJTKyFAsU3r, P_0.rJTKyFAsU3r) && EqualityComparer<int>.Default.Equals(ttYKy7hlkSo, P_0.ttYKy7hlkSo) && EqualityComparer<int>.Default.Equals(XjaKyngR1B4, P_0.XjaKyngR1B4))
					{
						return EqualityComparer<int>.Default.Equals(jCWKyaoeEvt, P_0.jCWKyaoeEvt);
					}
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public MagicHit JwlKyyx8H35()
		{
			return new MagicHit(this);
		}

		[CompilerGenerated]
		private MagicHit(MagicHit P_0)
		{
			WFHKy47UFYq = P_0.WFHKy47UFYq;
			this.Target = P_0.Target;
			jTpKyi6tZBq = P_0.jTpKyi6tZBq;
			rJTKyFAsU3r = P_0.rJTKyFAsU3r;
			ttYKy7hlkSo = P_0.ttYKy7hlkSo;
			XjaKyngR1B4 = P_0.XjaKyngR1B4;
			jCWKyaoeEvt = P_0.jCWKyaoeEvt;
		}

		[CompilerGenerated]
		public void oQ3KygGpOLG(out Pet P_0, out Pet P_1, out uint P_2, out int P_3, out int P_4, out int P_5, out int P_6)
		{
			P_0 = mCqKyE0mYJS();
			P_1 = Target;
			P_2 = rc3Ky6Ln9hO();
			P_3 = dHqKySeLiv8();
			P_4 = jZAKyrEXdrb();
			P_5 = QKOKy87Q1ED();
			P_6 = RwEKyJvNxoy();
		}

		static MagicHit()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope58_0
	{
		public FightResult eq5KHMI0plC;

		public CallbackScope58_0()
		{
		}

		static CallbackScope58_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope60_0
	{
		public BuffInfo SKCKHciFeS7;

		public CallbackScope60_0()
		{
		}

		static CallbackScope60_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope61_0
	{
		public AttackAffect INSKH5ZDLEB;

		public CallbackScope61_0()
		{
		}

		static CallbackScope61_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope63_0
	{
		public Pet lP7KH8c84yG;

		public CallbackScope63_0()
		{
		}

		static CallbackScope63_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope64_0
	{
		public YakRageMechanics J6mKHDIHahG;

		public bool BRwKHJSYPMq;

		public CallbackScope64_0()
		{
		}

		static CallbackScope64_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope69_0
	{
		public RageRoundState QlNKHYQOct2;

		public int dORKH40sFwu;

		public CallbackScope69_0()
		{
		}

		static CallbackScope69_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope70_0
	{
		public Pet jeeKH7hchMj;

		public AttackResInfo MmvKHnGIkQX;

		public int QcaKHa4fPvk;

		public RageRoundState SmbKH3pbdrX;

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
		public int V3HKHlZ0YgN;

		public CallbackScope70_0 wDLKHIfm32c;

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
		public Pet LmfKHqmv1Zm;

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
		public HealingEvidence NEMKHmhPdY9;

		public HashSet<int> WBsKHtBnoTN;

		public CallbackScope72_0()
		{
		}

		internal bool JgTKHvXmDob(IReadOnlyList<Span> values)
		{
			if (values.Count > 0)
			{
				return values.All((Span s) => s.Vceuz3Mkw3u() == s.x8yuzI2Rfdw() && s.Vceuz3Mkw3u() >= NEMKHmhPdY9.Iq6uzQqJm7y() && s.x8yuzI2Rfdw() <= NEMKHmhPdY9.fxJuz9I6Z4j());
			}
			return false;
		}

		static CallbackScope72_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope73_0
	{
		public int ronKHCOQxaK;

		public RageRoundState l6FKHhsMPoS;

		public CallbackScope73_0()
		{
		}

		static CallbackScope73_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope74_0
	{
		public int[] JVFKHXehtgf;

		public int[] QSPKHRCq3ww;

		public bool r86KHQd14Lk;

		public int sUgKHN65CO0;

		public int FxnKH2CqdBo;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope74_1
	{
		public bool ITKKH9bLc8b;

		public bool uumKHkT6wwn;

		public int fMYKHpvSVOm;

		public int K0dKHssURbl;
	}

	[CompilerGenerated]
	private sealed class CallbackScope75_0
	{
		public RageActionObservation qNuKHAOtVn7;

		public CallbackScope75_0()
		{
		}

		static CallbackScope75_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope76_0
	{
		public RageActionObservation hh0KHfqkopm;

		public CallbackScope76_0()
		{
		}

		static CallbackScope76_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope76_1
	{
		public RageRoundState Yy5K0bkLb0H;

		public (int, int) f1jK0ynepJ7;

		public CallbackScope76_0 IxbK0gvvtgo;

		public CallbackScope76_1()
		{
		}

		static CallbackScope76_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope81_0
	{
		public Pet zOgK00Zhd8L;

		public CallbackScope81_0()
		{
		}

		static CallbackScope81_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope82_0
	{
		public RageCandidateState HPoK0GpCbk3;

		public RageRoundState MthK06Qi4MK;

		public int jnGK0oPuNYe;

		public int Hr5K0Mq2Jy9;

		public CallbackScope82_0()
		{
		}

		static CallbackScope82_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope86_0
	{
		public bool jlqK0xM41nO;

		public CallbackScope86_0()
		{
		}

		static CallbackScope86_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope87_0
	{
		public RageRoundState UnyK0rFaIyX;

		public int P2XK05xiKp3;

		public int atJK0LtToXN;

		public CallbackScope87_0()
		{
		}

		static CallbackScope87_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint Species = 3238u;

	public const uint Gather = 3438u;

	public const uint Chase = 3439u;

	public const uint Wing = 3440u;

	public const uint Horn = 3441u;

	public const ushort Talent = 94;

	private readonly CombatModel gtIH70EqkXn;

	private readonly BudMechanics? oeoH7EEpfCj;

	private FightResult? B7fH7uRC1kN;

	private readonly Dictionary<Pet, RageActionObservation> d5AH7K39ZPs;

	private readonly Dictionary<Pet, RageCandidateState> j8oH7PQyGTU;

	private readonly Dictionary<string, (int, int)> MmqH7GS224I;

	private readonly Dictionary<Pet, RageSourceObservation> f2mH76R00MB;

	private int IgpH7oIeGcj;

	private MagicHit? wH5H7MyEqVP;

	private uint piiH7SW34Pf;

	private bool b9nH7xyeReD;

	private readonly Dictionary<Pet, RageRoundState> LUPH7coXWeN;

	private readonly Dictionary<uint, byte> QaNH7r3p0p6;

	private readonly Dictionary<Pet, int> zriH75ZK8e0;

	private readonly HashSet<Pet> Bv9H7L5LN37;

	private readonly Dictionary<uint, AttackResInfo> QIEH78GyFp9;

	private readonly Dictionary<Pet, SpiritState> Y0CH7OjNn8C;

	private readonly HashSet<uint> T4IH7DTlopV;

	private readonly HashSet<string> i3mH7JDZUg6;

	private readonly HashSet<string> zjtH7dFZfJo;

	private readonly HashSet<string> fPkH7YUNHqK;

	private uint PXyH74ohY0h;

	private uint gWFH7eJYjcm;

	private bool se2H7iSkc1Z;

	private readonly HashSet<string> LFOH7FL7tks;

	private readonly Dictionary<Pet, uint> YZMH77lqFxP;

	private CombatCatalog? tC9H7nKDtfy;

	public YakRageMechanics(CombatModel model, BudMechanics? buds = null)
	{
		d5AH7K39ZPs = new Dictionary<Pet, RageActionObservation>();
		j8oH7PQyGTU = new Dictionary<Pet, RageCandidateState>();
		MmqH7GS224I = new Dictionary<string, (int, int)>(StringComparer.Ordinal);
		f2mH76R00MB = new Dictionary<Pet, RageSourceObservation>();
		LUPH7coXWeN = new Dictionary<Pet, RageRoundState>();
		QaNH7r3p0p6 = new Dictionary<uint, byte>();
		zriH75ZK8e0 = new Dictionary<Pet, int>();
		Bv9H7L5LN37 = new HashSet<Pet>();
		QIEH78GyFp9 = new Dictionary<uint, AttackResInfo>();
		Y0CH7OjNn8C = new Dictionary<Pet, SpiritState>();
		T4IH7DTlopV = new HashSet<uint>();
		i3mH7JDZUg6 = new HashSet<string>(StringComparer.Ordinal);
		zjtH7dFZfJo = new HashSet<string>(StringComparer.Ordinal);
		fPkH7YUNHqK = new HashSet<string>(StringComparer.Ordinal);
		LFOH7FL7tks = new HashSet<string>(StringComparer.Ordinal);
		YZMH77lqFxP = new Dictionary<Pet, uint>();
		gtIH70EqkXn = model;
		oeoH7EEpfCj = buds;
	}

	private bool pl4HFdSZwkG(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != gtIH70EqkXn.MyUin)
			{
				return P_0 == gtIH70EqkXn.RivalUin;
			}
			return true;
		}
		return false;
	}

	private SpiritState? sEpHFYUMb57(Pet P_0)
	{
		if (P_0.uNjuzDkLDxb() != gtIH70EqkXn.MyUin)
		{
			if (P_0.uNjuzDkLDxb() != gtIH70EqkXn.RivalUin)
			{
				return null;
			}
			return BattleState.Find(gtIH70EqkXn.RivalSpirits, P_0.P3BuzYl4Crd());
		}
		return BattleState.Find(gtIH70EqkXn.MySpirits, P_0.P3BuzYl4Crd());
	}

	private bool jJrHF4FWYST(Pet P_0)
	{
		SpiritState spiritState = sEpHFYUMb57(P_0);
		if (spiritState != null)
		{
			if (!BloodRules.HasAwakenedTalent(spiritState, 94))
			{
				if (P_0.uNjuzDkLDxb() == gtIH70EqkXn.RivalUin && spiritState.Id == 3238)
				{
					return spiritState.TalentId == 0;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private RageRoundState? wYwHFewssMP(Pet P_0)
	{
		if (jJrHF4FWYST(P_0))
		{
			SpiritState spiritState = sEpHFYUMb57(P_0);
			if (spiritState != null)
			{
				if (!LUPH7coXWeN.TryGetValue(P_0, out RageRoundState value))
				{
					Dictionary<Pet, RageRoundState> lUPH7coXWeN = LUPH7coXWeN;
					RageRoundState obj = new RageRoundState
					{
						k7dKbPtJ3IH = spiritState.MaxHp
					};
					value = obj;
					lUPH7coXWeN[P_0] = obj;
				}
				if (value.k7dKbPtJ3IH == 0 && spiritState.MaxHp > 0)
				{
					value.k7dKbPtJ3IH = spiritState.MaxHp;
					if (value.TpSKbMg90LM)
					{
						value.hCNKbGZ3JaX = new List<Span>
						{
							new Span(0, value.k7dKbPtJ3IH, 0)
						};
					}
				}
				return value;
			}
		}
		return null;
	}

	public void Reset()
	{
		foreach (SpiritState item in gtIH70EqkXn.MySpirits.Concat(gtIH70EqkXn.RivalSpirits))
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("yak/", StringComparison.Ordinal)).ToArray();
			foreach (string key in array)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
		d5AH7K39ZPs.Clear();
		j8oH7PQyGTU.Clear();
		LFOH7FL7tks.Clear();
		YZMH77lqFxP.Clear();
		LUPH7coXWeN.Clear();
		QaNH7r3p0p6.Clear();
		zriH75ZK8e0.Clear();
		Bv9H7L5LN37.Clear();
		QIEH78GyFp9.Clear();
		Y0CH7OjNn8C.Clear();
		T4IH7DTlopV.Clear();
		i3mH7JDZUg6.Clear();
		zjtH7dFZfJo.Clear();
		fPkH7YUNHqK.Clear();
		PXyH74ohY0h = (gWFH7eJYjcm = 0u);
		se2H7iSkc1Z = false;
		tC9H7nKDtfy = null;
		MmqH7GS224I.Clear();
		f2mH76R00MB.Clear();
		IgpH7oIeGcj = 0;
		wH5H7MyEqVP = null;
		piiH7SW34Pf = 0u;
		b9nH7xyeReD = false;
	}

	public void Begin()
	{
		Ov4HFi4ViMn(gtIH70EqkXn.MyUin, (byte)gtIH70EqkXn.MyActiveIndex);
		Ov4HFi4ViMn(gtIH70EqkXn.RivalUin, (byte)gtIH70EqkXn.RivalActiveIndex);
		f43H7b1m8eJ();
	}

	private void Ov4HFi4ViMn(uint P_0, byte P_1)
	{
		Pet uXyY66uzLxSp4AAPsCLp2 = new Pet(P_0, P_1);
		bool flag = !pl4HFdSZwkG(P_0);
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
		SpiritState spiritState = sEpHFYUMb57(uXyY66uzLxSp4AAPsCLp2);
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = QaNH7r3p0p6.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		if (valueOrDefault > 0)
		{
			MmqH7GS224I.Clear();
			f2mH76R00MB.Clear();
			wH5H7MyEqVP = null;
			piiH7SW34Pf = 0u;
			Pet uXyY66uzLxSp4AAPsCLp3 = new Pet(P_0, valueOrDefault);
			if (LUPH7coXWeN.TryGetValue(uXyY66uzLxSp4AAPsCLp3, out RageRoundState value))
			{
				value.xE0KboiP4Tr = true;
			}
			zriH75ZK8e0[uXyY66uzLxSp4AAPsCLp3] = 0;
			Bv9H7L5LN37.Remove(uXyY66uzLxSp4AAPsCLp3);
			if (Y0CH7OjNn8C.TryGetValue(uXyY66uzLxSp4AAPsCLp3, out SpiritState value2))
			{
				value2.Shield = 0;
				value2.Buffs.RemoveAll((BuffInfo b) => b.Id == 10);
			}
		}
		QaNH7r3p0p6[P_0] = P_1;
		wYwHFewssMP(uXyY66uzLxSp4AAPsCLp2);
	}

	private bool vGMHFF3XrLM(AttackResInfo P_0)
	{
		if (P_0.SkillType != 2 && YZMH77lqFxP.ContainsKey(new Pet(P_0.OffenseId, P_0.OffenseIndex)))
		{
			return QaNH7r3p0p6.GetValueOrDefault(P_0.OffenseId) != P_0.OffenseIndex;
		}
		return false;
	}

	private void HASHF7Rh2XX(uint P_0, byte P_1, byte P_2)
	{
		bool flag = !pl4HFdSZwkG(P_0);
		if (!flag)
		{
			bool flag2 = ((P_2 < 1 || P_2 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = sEpHFYUMb57(new Pet(P_0, P_2));
		if (spiritState != null && spiritState.Id != 0)
		{
			if (P_1 != P_2)
			{
				YZMH77lqFxP[new Pet(P_0, P_1)] = Math.Max(PXyH74ohY0h, gtIH70EqkXn.Round) + 1;
			}
			YZMH77lqFxP.Remove(new Pet(P_0, P_2));
			Ov4HFi4ViMn(P_0, P_2);
		}
	}

	public void OnReplace(ReplaceSpirit cs)
	{
		if (!QaNH7r3p0p6.ContainsKey(cs.Id))
		{
			QaNH7r3p0p6[cs.Id] = cs.OldIndex;
		}
		HASHF7Rh2XX(cs.Id, cs.OldIndex, cs.NewIndex);
		f43H7b1m8eJ();
	}

	internal byte DPKHFnCy7G8(uint P_0)
	{
		return QaNH7r3p0p6.GetValueOrDefault(P_0);
	}

	public bool BeginDecision(uint round)
	{
		return f43H7b1m8eJ();
	}

	private static bool WkvHFakk7lt(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any(delegate(AttackAffect af)
			{
				if (af.HpVar.HitTimes <= 0 && (af.IsPp || af.HpVar.HpV == 0) && !af.HasAllHp)
				{
					SpiritProps proVars = af.ProVars;
					if ((object)proVars != null && proVars.Pa == 0)
					{
						if (proVars.Pd == 0 && proVars.Ma == 0 && proVars.Md == 0 && proVars.Ve == 0 && proVars.Sp == 0 && proVars.Dp == 0 && proVars.Crit == 0 && af.BuffVars.Count <= 0)
						{
							return af.ImmunityVars.Count > 0;
						}
					}
				}
				return true;
			});
		}
		return true;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		int num = 37;
		List<FightBlock>.Enumerator enumerator2 = default(List<FightBlock>.Enumerator);
		Pet[] array = default(Pet[]);
		int num4 = default(int);
		MagicHit xdTQ3kKbz65xI3cCE7a2 = default(MagicHit);
		(uint, List<SpiritState>)[] array2 = default((uint, List<SpiritState>)[]);
		while (true)
		{
			CallbackScope58_0 CS_0024_003C_003E8__locals14 = new CallbackScope58_0();
			while (true)
			{
				CS_0024_003C_003E8__locals14.eq5KHMI0plC = result;
				num = 34;
				while (true)
				{
					if (CS_0024_003C_003E8__locals14.eq5KHMI0plC.Round < PXyH74ohY0h || CS_0024_003C_003E8__locals14.eq5KHMI0plC.Round < gtIH70EqkXn.Round)
					{
						return;
					}
					if (LUPH7coXWeN.Count != 0)
					{
						goto IL_0d9f;
					}
					goto IL_0ecd;
					IL_0d9f:
					while (true)
					{
						IL_0d9f_2:
						tC9H7nKDtfy = cat;
						while (true)
						{
							IL_0dd8:
							B7fH7uRC1kN = CS_0024_003C_003E8__locals14.eq5KHMI0plC;
							while (true)
							{
								IL_0a77:
								if (CS_0024_003C_003E8__locals14.eq5KHMI0plC.Trailing != 0)
								{
									goto IL_0a4a;
								}
								goto IL_0a53;
								IL_0a53:
								if (!b9nH7xyeReD)
								{
									CombatResultInfo? combatResInfo = CS_0024_003C_003E8__locals14.eq5KHMI0plC.CombatResInfo;
									if (combatResInfo == null || combatResInfo.SpiritPropsVar.Count <= 0)
									{
										goto IL_0f42;
									}
								}
								goto IL_0eb8;
								IL_0f42:
								num = 30;
								goto IL_0101;
								IL_0a4a:
								b9nH7xyeReD = true;
								goto IL_0a53;
								IL_0eb8:
								wH5H7MyEqVP = null;
								goto IL_0101;
								IL_0101:
								while (true)
								{
									IL_0101_2:
									if (QaNH7r3p0p6.Count == 0)
									{
										goto IL_00e6;
									}
									goto IL_0c14;
									IL_00e6:
									Begin();
									goto IL_0c14;
									IL_0c14:
									while (true)
									{
										IL_0c14_2:
										if (PXyH74ohY0h != CS_0024_003C_003E8__locals14.eq5KHMI0plC.Round)
										{
											goto IL_0a22;
										}
										goto IL_0fe7;
										IL_0fe7:
										IEnumerator<AttackResInfo> enumerator = CS_0024_003C_003E8__locals14.eq5KHMI0plC.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>().GetEnumerator();
										num = 18;
										while (true)
										{
											switch (num)
											{
											case 1033:
												break;
											case 39:
												goto end_IL_000d;
											case 30:
												goto IL_0101_2;
											case 0:
												goto IL_0123;
											case 19:
												try
												{
													while (enumerator2.MoveNext())
													{
														FightBlock current2 = enumerator2.Current;
														if (current2.Value is BuffAffect buffAffect)
														{
															wH5H7MyEqVP = null;
															Iu1HF3inLdX(buffAffect);
															BuffAffect other = buffAffect.Other;
															if (other != null)
															{
																Iu1HF3inLdX(other);
															}
															continue;
														}
														if (!(current2.Value is AttackResInfo attackResInfo2) || !pl4HFdSZwkG(attackResInfo2.OffenseId) || !i3mH7JDZUg6.Add(JsonSerializer.Serialize(attackResInfo2)))
														{
															continue;
														}
														MagicHit xdTQ3kKbz65xI3cCE7a = wH5H7MyEqVP;
														if ((object)xdTQ3kKbz65xI3cCE7a != null && !rQvHFW5WDIU(xdTQ3kKbz65xI3cCE7a, attackResInfo2))
														{
															wH5H7MyEqVP = null;
														}
														if (attackResInfo2.SkillType != 5 && LFOH7FL7tks.Add(JsonSerializer.Serialize(new { attackResInfo2.OffenseId, attackResInfo2.OffenseIndex, attackResInfo2.SkillType, attackResInfo2.SkillId, attackResInfo2.DefenseId, attackResInfo2.DefenseIndex })))
														{
															if (attackResInfo2.SkillType != 2)
															{
																if (!YZMH77lqFxP.ContainsKey(new Pet(attackResInfo2.OffenseId, attackResInfo2.OffenseIndex)))
																{
																	Ov4HFi4ViMn(attackResInfo2.OffenseId, attackResInfo2.OffenseIndex);
																}
															}
															else
															{
																uint skillId = attackResInfo2.SkillId;
																if (skillId >= 1 && skillId <= 6)
																{
																	HASHF7Rh2XX(attackResInfo2.OffenseId, attackResInfo2.OffenseIndex, (byte)attackResInfo2.SkillId);
																}
															}
															if (!YZMH77lqFxP.ContainsKey(new Pet(attackResInfo2.DefenseId, attackResInfo2.DefenseIndex)))
															{
																Ov4HFi4ViMn(attackResInfo2.DefenseId, attackResInfo2.DefenseIndex);
															}
														}
														Pet uXyY66uzLxSp4AAPsCLp2 = new Pet(attackResInfo2.OffenseId, attackResInfo2.OffenseIndex);
														CombatSkill combatSkill;
														bool flag;
														bool flag2;
														bool flag3;
														if (!vGMHFF3XrLM(attackResInfo2) && QIEH78GyFp9.TryGetValue(attackResInfo2.OffenseId, out AttackResInfo value) && value.SkillType == attackResInfo2.SkillType && value.OffenseIndex == attackResInfo2.OffenseIndex && value.SkillId == attackResInfo2.SkillId)
														{
															byte skillType = attackResInfo2.SkillType;
															if (skillType >= 1 && skillType <= 4 && (attackResInfo2.SkillType != 1 || WkvHFakk7lt(attackResInfo2)) && T4IH7DTlopV.Add(attackResInfo2.OffenseId))
															{
																if (gWFH7eJYjcm != 0)
																{
																	goto IL_01f7;
																}
																gWFH7eJYjcm = attackResInfo2.OffenseId;
																object obj;
																if (cat != null)
																{
																	obj = cat.Skill(attackResInfo2.SkillId);
																}
																else
																{
																	obj = null;
																}
																combatSkill = (CombatSkill)obj;
																flag = attackResInfo2.SkillType != 1;
																if (flag)
																{
																	goto IL_06ad;
																}
																flag2 = combatSkill != null;
																if (!flag2)
																{
																	goto IL_0741;
																}
																uint skillId = attackResInfo2.SkillId;
																if (skillId > 3491)
																{
																	if (skillId != 3768 && skillId != 3911 && skillId != 3971)
																	{
																		goto IL_019a;
																	}
																}
																else
																{
																	if (skillId != 2434 && skillId != 3268 && skillId != 3491)
																	{
																		goto IL_019a;
																	}
																}
																flag3 = true;
																goto IL_08a9;
															}
														}
														goto IL_062d;
														IL_06ad:
														se2H7iSkc1Z = flag;
														goto IL_01f7;
														IL_0741:
														flag = flag2 && !combatSkill.Description.Contains("连续", StringComparison.Ordinal) && !combatSkill.Description.Contains("额外发动", StringComparison.Ordinal);
														goto IL_06ad;
														IL_08a9:
														flag2 = !flag3;
														goto IL_0741;
														IL_01f7:
														RageRoundState fsehLuKbK7RqNS3ZUwHp = wYwHFewssMP(uXyY66uzLxSp4AAPsCLp2);
														if (fsehLuKbK7RqNS3ZUwHp != null)
														{
															if (attackResInfo2.SkillType == 1 && attackResInfo2.SkillId == 3438 && !attackResInfo2.IsMiss && attackResInfo2.Weather == 1 && attackResInfo2.SkillBgFlag == 6)
															{
																piiH7SW34Pf = PXyH74ohY0h + attackResInfo2.SkillBgFlag;
															}
															if (attackResInfo2.SkillType != 1 || attackResInfo2.SkillId == 0)
															{
																fsehLuKbK7RqNS3ZUwHp.xE0KboiP4Tr = true;
															}
															else
															{
																JFsHFmLK1pJ(uXyY66uzLxSp4AAPsCLp2, fsehLuKbK7RqNS3ZUwHp, attackResInfo2);
															}
														}
														goto IL_062d;
														IL_062d:
														if (attackResInfo2.Weather != 0)
														{
															IgpH7oIeGcj = ((attackResInfo2.Weather != 100) ? attackResInfo2.Weather : 0);
														}
														lNgHFlP2UbF(attackResInfo2);
														aLuHFXDEjA6(attackResInfo2);
														cJCHFk0RYAy(attackResInfo2);
														foreach (AttackAffect attackAffect in attackResInfo2.AttackAffects)
														{
															if (zjtH7dFZfJo.Add(JsonSerializer.Serialize(new
															{
																Kind = "state",
																OffenseId = attackResInfo2.OffenseId,
																OffenseIndex = attackResInfo2.OffenseIndex,
																SkillType = attackResInfo2.SkillType,
																SkillId = attackResInfo2.SkillId,
																Id = attackAffect.Id,
																Index = attackAffect.Index,
																IsPp = attackAffect.IsPp,
																HpVar = attackAffect.HpVar,
																ProVars = attackAffect.ProVars,
																BuffVars = attackAffect.BuffVars
															})))
															{
																xQhHFVPNEWI(new Pet(attackAffect.Id, attackAffect.Index), attackAffect.HpVar, attackAffect.ProVars, attackAffect.BuffVars, attackAffect.IsPp);
															}
														}
														if (!fPkH7YUNHqK.Add(JsonSerializer.Serialize(new { attackResInfo2.OffenseId, attackResInfo2.OffenseIndex, attackResInfo2.DefenseId, attackResInfo2.DefenseIndex, attackResInfo2.SkillType, attackResInfo2.SkillId, attackResInfo2.MyProxy, attackResInfo2.OtherProxy })))
														{
															continue;
														}
														if (attackResInfo2.SkillType == 2)
														{
															uint skillId = attackResInfo2.SkillId;
															if (skillId >= 1 && skillId <= 6)
															{
																SpiritState spiritState = sEpHFYUMb57(new Pet(attackResInfo2.OffenseId, (byte)attackResInfo2.SkillId));
																if (spiritState != null && spiritState.Id != 0)
																{
																	goto IL_0872;
																}
															}
														}
														zriH75ZK8e0[uXyY66uzLxSp4AAPsCLp2] = attackResInfo2.MyProxy;
														Bv9H7L5LN37.Remove(uXyY66uzLxSp4AAPsCLp2);
														if (Y0CH7OjNn8C.TryGetValue(uXyY66uzLxSp4AAPsCLp2, out SpiritState value2))
														{
															value2.HealingRate = attackResInfo2.MyDetreat;
														}
														goto IL_0872;
														IL_019a:
														flag3 = false;
														goto IL_08a9;
														IL_0872:
														if (pl4HFdSZwkG(attackResInfo2.DefenseId))
														{
															Pet uXyY66uzLxSp4AAPsCLp3 = new Pet(attackResInfo2.DefenseId, attackResInfo2.DefenseIndex);
															zriH75ZK8e0[uXyY66uzLxSp4AAPsCLp3] = attackResInfo2.OtherProxy;
															Bv9H7L5LN37.Remove(uXyY66uzLxSp4AAPsCLp3);
															if (Y0CH7OjNn8C.TryGetValue(uXyY66uzLxSp4AAPsCLp3, out SpiritState value3))
															{
																value3.HealingRate = attackResInfo2.OtherDetreat;
															}
														}
													}
												}
												finally
												{
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												}
												goto case 22;
											case 43:
												goto IL_09e7;
											case 31:
												goto IL_09f7;
											case 23:
												b6BHFpXWsJY();
												goto case 25;
											case 13:
												goto IL_0a12;
											case 12:
												goto IL_0a22;
											case 17:
												goto end_IL_0101;
											case 27:
												goto IL_0a63;
											case 22:
												vw7HFRvVE3g();
												goto case 23;
											case 28:
												goto IL_0a77;
											case 10:
												goto IL_0a86;
											case 1:
												goto IL_0a91;
											case 9:
												goto IL_0a9d;
											case 34:
												goto end_IL_0a77;
											case 18:
												try
												{
													while (enumerator.MoveNext())
													{
														AttackResInfo current = enumerator.Current;
														if (!pl4HFdSZwkG(current.OffenseId) || vGMHFF3XrLM(current))
														{
															continue;
														}
														byte skillType = current.SkillType;
														if (skillType >= 1 && skillType <= 4 && (current.SkillType != 1 || WkvHFakk7lt(current)) && !QIEH78GyFp9.TryAdd(current.OffenseId, current))
														{
															AttackResInfo attackResInfo = QIEH78GyFp9[current.OffenseId];
															if (attackResInfo.SkillType == current.SkillType && attackResInfo.OffenseIndex == current.OffenseIndex && attackResInfo.SkillId == current.SkillId && !WkvHFakk7lt(attackResInfo) && WkvHFakk7lt(current))
															{
																QIEH78GyFp9[current.OffenseId] = current;
															}
														}
													}
												}
												finally
												{
													enumerator?.Dispose();
												}
												enumerator2 = CS_0024_003C_003E8__locals14.eq5KHMI0plC.Blocks.GetEnumerator();
												goto case 19;
											default:
												goto IL_0c04;
											case 3:
												goto IL_0c14_2;
											case 8:
											case 11:
											case 40:
												return;
											case 32:
												goto IL_0ca9;
											case 45:
												goto IL_0cb2;
											case 44:
												goto IL_0cd9;
											case 6:
												goto IL_0cf6;
											case 29:
												goto IL_0d18;
											case 16:
												goto IL_0d28;
											case 4:
											case 41:
												goto IL_0d30;
											case 14:
												trace($"yak-rage round={PXyH74ohY0h} tracked={LUPH7coXWeN.Count}");
												return;
											case 26:
												goto IL_0d8f;
											case 52:
												goto IL_0d9f_2;
											case 25:
												f43H7b1m8eJ();
												if (trace == null)
												{
													return;
												}
												goto case 14;
											case 36:
												goto end_IL_0aaa;
											case 2:
												goto IL_0dd8;
											case 33:
												goto IL_0e88;
											case 37:
												goto end_IL_0db4;
											case 38:
												goto IL_0e98;
											case 21:
												goto IL_0eb8;
											case 5:
												goto IL_0ec4;
											case 7:
												goto IL_0ecd;
											case 42:
												goto IL_0f42;
											case 15:
											case 20:
												goto IL_0f4b;
											case 24:
												goto IL_0f88;
											}
											continue;
											end_IL_000d:
											break;
										}
										break;
										IL_0a91:
										se2H7iSkc1Z = false;
										goto IL_0cb2;
										IL_0d8f:
										Pet key = array[num4];
										YZMH77lqFxP.Remove(key);
										num4++;
										goto IL_0d30;
										IL_0cb2:
										QIEH78GyFp9.Clear();
										goto IL_09e7;
										IL_0a22:
										if (CS_0024_003C_003E8__locals14.eq5KHMI0plC.Round > PXyH74ohY0h + 1)
										{
											goto IL_0123;
										}
										goto IL_0ca9;
										IL_0123:
										MmqH7GS224I.Clear();
										f2mH76R00MB.Clear();
										goto IL_0a9d;
										IL_0a9d:
										wH5H7MyEqVP = null;
										num = 27;
										goto IL_0a63;
										IL_0a63:
										b9nH7xyeReD = true;
										goto IL_0ca9;
										IL_0ca9:
										xdTQ3kKbz65xI3cCE7a2 = wH5H7MyEqVP;
										goto IL_0d28;
										IL_0d28:
										if ((object)xdTQ3kKbz65xI3cCE7a2 != null)
										{
											goto IL_0cd9;
										}
										goto IL_0f4b;
										IL_0cd9:
										if (CS_0024_003C_003E8__locals14.eq5KHMI0plC.Round > xdTQ3kKbz65xI3cCE7a2.rc3Ky6Ln9hO() + 1)
										{
											goto IL_0ec4;
										}
										goto IL_0f4b;
										IL_0ec4:
										wH5H7MyEqVP = null;
										goto IL_0f4b;
										IL_0f4b:
										IgpH7oIeGcj = ((gtIH70EqkXn.State.WeatherEndRound > CS_0024_003C_003E8__locals14.eq5KHMI0plC.Round) ? gtIH70EqkXn.State.WeatherId : 0);
										LFOH7FL7tks.Clear();
										goto IL_0c04;
										IL_0d18:
										zjtH7dFZfJo.Clear();
										fPkH7YUNHqK.Clear();
										goto IL_09f7;
										IL_09f7:
										Y0CH7OjNn8C.Clear();
										zriH75ZK8e0.Clear();
										array2 = new(uint, List<SpiritState>)[2]
										{
											(gtIH70EqkXn.MyUin, gtIH70EqkXn.MySpirits),
											(gtIH70EqkXn.RivalUin, gtIH70EqkXn.RivalSpirits)
										};
										goto IL_0e88;
										IL_09e7:
										T4IH7DTlopV.Clear();
										i3mH7JDZUg6.Clear();
										goto IL_0d18;
										IL_0c04:
										j8oH7PQyGTU.Clear();
										goto IL_0a12;
										IL_0a12:
										d5AH7K39ZPs.Clear();
										goto IL_0f88;
										IL_0f88:
										array = (from x in YZMH77lqFxP
											where x.Value < CS_0024_003C_003E8__locals14.eq5KHMI0plC.Round
											select x.Key).ToArray();
										num4 = 0;
										goto IL_0d30;
										IL_0e98:
										if (num4 < array2.Length)
										{
											goto IL_0cf6;
										}
										goto IL_0fe7;
										IL_0e88:
										num4 = 0;
										goto IL_0e98;
										IL_0a86:
										num4++;
										goto IL_0e98;
										IL_0cf6:
										(uint, List<SpiritState>) tuple = array2[num4];
										var (num5, _) = tuple;
										foreach (SpiritState item in tuple.Item2)
										{
											Pet key2 = new Pet(num5, (byte)item.Index);
											Y0CH7OjNn8C[key2] = item.Copy();
											zriH75ZK8e0[key2] = item.Shield;
										}
										goto IL_0a86;
										IL_0d30:
										if (num4 >= array.Length)
										{
											PXyH74ohY0h = CS_0024_003C_003E8__locals14.eq5KHMI0plC.Round;
											gWFH7eJYjcm = 0u;
											goto IL_0a91;
										}
										goto IL_0d8f;
									}
									goto IL_00e6;
									end_IL_0101:
									break;
								}
								goto IL_0a4a;
								end_IL_0a77:
								break;
							}
							break;
						}
						break;
					}
					continue;
					IL_0ecd:
					if (!gtIH70EqkXn.MySpirits.Concat(gtIH70EqkXn.RivalSpirits).Any((SpiritState s) => s.TalentId == 94 || s.Id == 3238 || s.SkillIds.Any((ushort id) => (uint)id >= 3438u && (uint)id <= 3441u)))
					{
						return;
					}
					num = 52;
					goto IL_0d9f;
					end_IL_0aaa:
					break;
				}
				continue;
				end_IL_0db4:
				break;
			}
		}
	}

	private void Iu1HF3inLdX(BuffAffect P_0)
	{
		if (!zjtH7dFZfJo.Add(JsonSerializer.Serialize(new
		{
			Kind = "buff",
			Id = P_0.Id,
			Index = P_0.Index,
			BuffId = P_0.BuffId,
			HpVar = P_0.HpVar,
			ProVars = P_0.ProVars,
			IsRemove = P_0.IsRemove
		})))
		{
			return;
		}
		if (P_0.BuffId == 10 && pl4HFdSZwkG(P_0.Id))
		{
			byte index = P_0.Index;
			if (index >= 1 && index <= 6)
			{
				Bv9H7L5LN37.Add(new Pet(P_0.Id, P_0.Index));
			}
		}
		if (d5AH7K39ZPs.TryGetValue(new Pet(P_0.Id, P_0.Index), out RageActionObservation value) && (P_0.BuffId == 10 || P_0.HpVar.HpV < 0 || (P_0.HpVar.HitTimes > 0 && P_0.HpVar.HpV <= 0)))
		{
			value.uFHKbQQAB3J = true;
		}
		xQhHFVPNEWI(new Pet(P_0.Id, P_0.Index), P_0.HpVar, P_0.ProVars, new BuffInfo[1]
		{
			new BuffInfo(P_0.BuffId, (byte)((P_0.IsRemove == 0) ? 1 : 2), 0)
		});
	}

	private void xQhHFVPNEWI(Pet P_0, HpVar P_1, SpiritProps P_2, IEnumerable<BuffInfo> P_3, bool P_4 = false)
	{
		int num = 8;
		SpiritState value;
		int num2 = default(int);
		while (Y0CH7OjNn8C.TryGetValue(P_0, out value))
		{
			if (P_1.HitTimes > 0)
			{
				goto IL_0046;
			}
			goto IL_0128;
			IL_0128:
			if (!P_4)
			{
				goto IL_010b;
			}
			goto IL_012e;
			IL_0046:
			value.Hp = P_1.HpLeft;
			goto IL_012e;
			IL_012e:
			int[] array = new int[8] { P_2.Pa, P_2.Pd, P_2.Ma, P_2.Md, P_2.Ve, P_2.Sp, P_2.Dp, P_2.Crit };
			num = 15;
			while (true)
			{
				switch (num)
				{
				case 996:
					break;
				default:
					goto end_IL_000a;
				case 3:
					num2++;
					goto case 2;
				case 6:
					goto IL_010b;
				case 2:
					if (num2 >= array.Length)
					{
						goto case 4;
					}
					value.Stages[num2] = Math.Clamp(value.Stages[num2] + array[num2], (num2 == 5) ? (-12) : (-6), 6);
					goto case 3;
				case 15:
					num2 = 0;
					goto case 2;
				case 5:
					goto IL_0128;
				case 8:
					goto IL_0184;
				case 4:
				{
					using IEnumerator<BuffInfo> enumerator = P_3.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CallbackScope60_0 CS_0024_003C_003E8__locals5 = new CallbackScope60_0();
						CS_0024_003C_003E8__locals5.SKCKHciFeS7 = enumerator.Current;
						byte buffType = CS_0024_003C_003E8__locals5.SKCKHciFeS7.BuffType;
						if ((uint)(buffType - 1) <= 1u)
						{
							value.Buffs.RemoveAll((BuffInfo old) => old.Id == CS_0024_003C_003E8__locals5.SKCKHciFeS7.Id);
						}
						if (CS_0024_003C_003E8__locals5.SKCKHciFeS7.BuffType == 1)
						{
							value.Buffs.Add(CS_0024_003C_003E8__locals5.SKCKHciFeS7);
						}
					}
					return;
				}
				case 0:
				case 7:
					return;
				}
				continue;
				end_IL_000a:
				break;
			}
			goto IL_0046;
			IL_010b:
			if (P_1.HpV != 0)
			{
				goto IL_0046;
			}
			goto IL_012e;
			IL_0184:;
		}
	}

	private void lNgHFlP2UbF(AttackResInfo P_0)
	{
		CombatSkill combatSkill = tC9H7nKDtfy?.Skill(P_0.SkillId);
		bool flag = P_0.IsMiss;
		bool flag2 = default(bool);
		bool flag3;
		if (!flag)
		{
			flag2 = combatSkill != null;
			if (!flag2)
			{
				goto IL_002b;
			}
			if (combatSkill != null)
			{
				int damageType = combatSkill.DamageType;
				if ((uint)(damageType - 1) <= 1u)
				{
					if (combatSkill.PowerValue > 0)
					{
						flag3 = true;
						goto IL_0016;
					}
				}
			}
			flag3 = false;
			goto IL_0016;
		}
		goto IL_0056;
		IL_0016:
		flag2 = !flag3;
		goto IL_002b;
		IL_0056:
		if (flag)
		{
			return;
		}
		using (List<AttackAffect>.Enumerator enumerator = P_0.AttackAffects.GetEnumerator())
		{
			(int, int) value = default((int, int));
			int num10 = default(int);
			RageActionObservation value2 = default(RageActionObservation);
			int item = default(int);
			RageCandidateState value3 = default(RageCandidateState);
			while (enumerator.MoveNext())
			{
				while (true)
				{
					IL_04b5:
					CallbackScope61_0 CS_0024_003C_003E8__locals17 = new CallbackScope61_0();
					CS_0024_003C_003E8__locals17.INSKH5ZDLEB = enumerator.Current;
					Pet uXyY66uzLxSp4AAPsCLp2 = new Pet(CS_0024_003C_003E8__locals17.INSKH5ZDLEB.Id, CS_0024_003C_003E8__locals17.INSKH5ZDLEB.Index);
					if (CS_0024_003C_003E8__locals17.INSKH5ZDLEB.Id == P_0.OffenseId)
					{
						break;
					}
					while (CS_0024_003C_003E8__locals17.INSKH5ZDLEB.HpVar.HitTimes != 0 && CS_0024_003C_003E8__locals17.INSKH5ZDLEB.HpVar.HpV <= 0)
					{
						while (true)
						{
							IL_06e5:
							RageRoundState fsehLuKbK7RqNS3ZUwHp = wYwHFewssMP(uXyY66uzLxSp4AAPsCLp2);
							while (fsehLuKbK7RqNS3ZUwHp != null)
							{
								while (zjtH7dFZfJo.Add(JsonSerializer.Serialize(new
								{
									P_0.OffenseId,
									P_0.OffenseIndex,
									P_0.SkillType,
									P_0.SkillId,
									CS_0024_003C_003E8__locals17.INSKH5ZDLEB.Id,
									CS_0024_003C_003E8__locals17.INSKH5ZDLEB.Index,
									CS_0024_003C_003E8__locals17.INSKH5ZDLEB.HpVar,
									CS_0024_003C_003E8__locals17.INSKH5ZDLEB.HasAllHp,
									CS_0024_003C_003E8__locals17.INSKH5ZDLEB.AllSpiritsHp
								})))
								{
									while (true)
									{
										IL_039a:
										int num2 = Math.Max(0, -CS_0024_003C_003E8__locals17.INSKH5ZDLEB.HpVar.HpV);
										while (true)
										{
											IL_04fd:
											fsehLuKbK7RqNS3ZUwHp.hSaKb5wQ0xR = "";
											while (true)
											{
												IL_052a:
												bool flag4 = CS_0024_003C_003E8__locals17.INSKH5ZDLEB.HpVar.HitTimes == 1 && P_0.AttackAffects.Count(delegate(AttackAffect f)
												{
													return f.Id == CS_0024_003C_003E8__locals17.INSKH5ZDLEB.Id && f.Index == CS_0024_003C_003E8__locals17.INSKH5ZDLEB.Index && f.HpVar.HitTimes > 0 && f.HpVar.HpV <= 0;
												}) == 1;
												int valueOrDefault = zriH75ZK8e0.GetValueOrDefault(uXyY66uzLxSp4AAPsCLp2);
												if (!(uXyY66uzLxSp4AAPsCLp2 == new Pet(P_0.DefenseId, P_0.DefenseIndex)))
												{
													goto IL_0559;
												}
												int num3 = 27;
												goto IL_0749;
												IL_0559:
												int num4 = valueOrDefault;
												goto IL_074f;
												IL_074f:
												int num5 = num4;
												while (true)
												{
													IL_044c:
													int num6 = Math.Max(0, valueOrDefault - num5);
													while (true)
													{
														IL_01ea:
														if (!flag4)
														{
															goto IL_073e;
														}
														object obj = pGqHFBrAFgG(P_0, uXyY66uzLxSp4AAPsCLp2);
														goto IL_075f;
														IL_073e:
														obj = null;
														goto IL_075f;
														IL_075f:
														string text = (string)obj;
														if (num2 < 150 && flag4)
														{
															fsehLuKbK7RqNS3ZUwHp.hSaKb5wQ0xR = $"第{PXyH74ohY0h}回合威力实扣{num2}，未到150限伤，本次受击不增加怒火。";
															goto IL_0298;
														}
														int num7 = 0;
														while (true)
														{
															IL_0276:
															int num8 = fsehLuKbK7RqNS3ZUwHp.k7dKbPtJ3IH;
															while (true)
															{
																IL_02eb:
																if (flag4)
																{
																	goto IL_071d;
																}
																int num9 = 0;
																goto IL_0767;
																IL_071d:
																num9 = ((num2 == 150) ? 1 : 0);
																goto IL_0767;
																IL_0767:
																flag = (byte)num9 != 0;
																while (true)
																{
																	if (flag)
																	{
																		num3 = 41;
																		while (true)
																		{
																			IL_051d:
																			uint skillId = P_0.SkillId;
																			while (true)
																			{
																				IL_03b9:
																				if (skillId - 3492 <= 1)
																				{
																					num3 = 8;
																					while (true)
																					{
																						switch (num3)
																						{
																						case 1040:
																							break;
																						case 34:
																							goto end_IL_0062;
																						case 14:
																							goto end_IL_0157;
																						case 7:
																							goto IL_0174;
																						case 17:
																						case 43:
																						case 46:
																						case 50:
																							goto IL_019c;
																						case 2:
																							goto end_IL_01ea;
																						case 19:
																							goto IL_01b9;
																						case 12:
																							goto IL_01d0;
																						case 44:
																							goto IL_01ea;
																						case 15:
																							goto IL_024a;
																						case 6:
																							goto IL_0265;
																						case 30:
																							goto IL_0276;
																						case 21:
																						case 31:
																							goto IL_0291;
																						case 33:
																							goto IL_0298;
																						case 45:
																							goto IL_02a4;
																						case 51:
																							goto IL_02b2;
																						case 36:
																							goto IL_02eb;
																						case 9:
																							goto IL_0312;
																						case 25:
																							goto IL_0322;
																						case 49:
																							goto IL_0343;
																						case 37:
																							goto IL_039a;
																						case 16:
																							goto IL_03b9;
																						case 5:
																							goto IL_03e5;
																						case 0:
																						case 13:
																							goto end_IL_0587;
																						case 18:
																							goto IL_044c;
																						case 4:
																							goto IL_045e;
																						case 47:
																							goto IL_048d;
																						case 42:
																							goto IL_04b5;
																						case 8:
																							flag2 = true;
																							goto IL_0291;
																						case 29:
																							goto IL_04c8;
																						case 20:
																						case 28:
																						case 60:
																							goto IL_04e1;
																						case 22:
																							goto IL_04fd;
																						case 35:
																						case 48:
																							goto IL_050b;
																						case 41:
																							goto IL_051d;
																						case 24:
																							goto IL_052a;
																						case 3:
																							goto IL_0559;
																						case 1:
																							goto IL_0587;
																						case 10:
																							goto IL_05fb;
																						case 26:
																							goto IL_065c;
																						case 23:
																							goto IL_066a;
																						default:
																							goto IL_06e5;
																						case 40:
																							goto IL_071d;
																						case 32:
																						case 39:
																							goto IL_0728;
																						case 52:
																							goto IL_073e;
																						case 27:
																							goto IL_0749;
																						case 11:
																							return;
																						}
																						continue;
																						end_IL_0062:
																						break;
																					}
																					break;
																				}
																				flag2 = false;
																				num3 = 31;
																				goto IL_0291;
																				IL_0291:
																				flag = flag2;
																				goto IL_0560;
																			}
																			break;
																		}
																		continue;
																	}
																	goto IL_0560;
																	IL_04e1:
																	fsehLuKbK7RqNS3ZUwHp.TpSKbMg90LM |= num7 != num8;
																	goto IL_0265;
																	IL_0265:
																	fsehLuKbK7RqNS3ZUwHp.GdBKbx0E87C = true;
																	num3 = 29;
																	goto IL_04c8;
																	IL_0560:
																	if (flag)
																	{
																		goto IL_045e;
																	}
																	goto IL_0728;
																	IL_045e:
																	num7 = sNfHFvempCq(P_0, CS_0024_003C_003E8__locals17.INSKH5ZDLEB, uXyY66uzLxSp4AAPsCLp2, fsehLuKbK7RqNS3ZUwHp);
																	goto IL_0728;
																	IL_0728:
																	if (!(num2 == 150 && flag4))
																	{
																		goto IL_019c;
																	}
																	goto IL_01d0;
																	IL_01d0:
																	if (text == null)
																	{
																		goto IL_019c;
																	}
																	goto IL_0322;
																	IL_0322:
																	if (!MmqH7GS224I.TryGetValue(text, out value))
																	{
																		goto IL_019c;
																	}
																	num10 = (int)((double)value.Item1 * 0.8);
																	goto IL_065c;
																	IL_04c8:
																	if (d5AH7K39ZPs.TryGetValue(uXyY66uzLxSp4AAPsCLp2, out value2))
																	{
																		goto IL_0174;
																	}
																	goto IL_02b2;
																	IL_065c:
																	item = value.Item2;
																	goto IL_048d;
																	IL_048d:
																	if (item - num6 < 150)
																	{
																		MmqH7GS224I.Remove(text);
																		goto IL_019c;
																	}
																	num7 = Math.Max(0, num10 - num6 - 150);
																	num8 = Math.Max(0, item - num6 - 150);
																	goto IL_02a4;
																	IL_0174:
																	value2.CGcKb24jKsf = tPDHFIitLxf(value2.CGcKb24jKsf, num7, num8, fsehLuKbK7RqNS3ZUwHp.k7dKbPtJ3IH);
																	goto IL_02b2;
																	IL_02a4:
																	if (num7 != num8)
																	{
																		goto IL_019c;
																	}
																	goto IL_0343;
																	IL_0343:
																	fsehLuKbK7RqNS3ZUwHp.hSaKb5wQ0xR = $"第{PXyH74ohY0h}回合对照同条件的受击与回血，本次新增怒火{num7}。";
																	goto IL_019c;
																	IL_02b2:
																	if (!j8oH7PQyGTU.TryGetValue(uXyY66uzLxSp4AAPsCLp2, out value3))
																	{
																		num3 = 35;
																		goto IL_050b;
																	}
																	goto IL_066a;
																	IL_019c:
																	if (num2 == 150 && text != null)
																	{
																		goto IL_03e5;
																	}
																	goto IL_04e1;
																	IL_0312:
																	HCBHF1HbEGM(fsehLuKbK7RqNS3ZUwHp, num7, num8);
																	goto end_IL_0587;
																	IL_03e5:
																	if (f2mH76R00MB.TryGetValue(uXyY66uzLxSp4AAPsCLp2, out RageSourceObservation value4) && value4.gCjKbAZ5fjS == PXyH74ohY0h)
																	{
																		value4.zxJKbfCtORf = true;
																		num3 = 60;
																		goto IL_04e1;
																	}
																	goto IL_05fb;
																	IL_066a:
																	value3.OjrKbVIVZVT = tPDHFIitLxf(value3.OjrKbVIVZVT, num7, num8, fsehLuKbK7RqNS3ZUwHp.k7dKbPtJ3IH);
																	goto IL_050b;
																	IL_050b:
																	if (fsehLuKbK7RqNS3ZUwHp.k7dKbPtJ3IH <= 0)
																	{
																		goto end_IL_0587;
																	}
																	goto IL_0312;
																	IL_05fb:
																	f2mH76R00MB[uXyY66uzLxSp4AAPsCLp2] = new RageSourceObservation
																	{
																		Bk8KbswXnGh = text,
																		flEKbTlKlFA = new List<Span>(fsehLuKbK7RqNS3ZUwHp.hCNKbGZ3JaX),
																		gCjKbAZ5fjS = PXyH74ohY0h,
																		TVVKb1hhpD7 = num6
																	};
																	goto IL_04e1;
																	end_IL_0157:
																	break;
																}
																break;
															}
															break;
														}
														goto IL_0166;
														IL_0298:
														if (text == null)
														{
															goto end_IL_0587;
														}
														goto IL_0166;
														IL_0166:
														if (num5 > valueOrDefault || CS_0024_003C_003E8__locals17.INSKH5ZDLEB.HpVar.HpLeft <= 0 || num2 + num6 <= 0)
														{
															goto end_IL_0587;
														}
														goto IL_01b9;
														IL_01b9:
														j6VHFjasxNr(text, num2 + num6, num2 + num6);
														goto end_IL_0587;
														end_IL_01ea:
														break;
													}
													break;
												}
												break;
												IL_0749:
												num4 = P_0.OtherProxy;
												goto IL_074f;
											}
											break;
										}
										break;
									}
									goto IL_01ad;
									end_IL_0587:
									break;
									IL_0587:;
								}
								break;
								IL_01ad:;
							}
							break;
						}
						break;
						IL_024a:;
					}
					break;
				}
			}
			return;
		}
		IL_002b:
		flag = flag2;
		goto IL_0056;
	}

	private static (int, int) tPDHFIitLxf((int, int)? P_0, int P_1, int P_2, int P_3)
	{
		return (Math.Min(P_3, (P_0?.Item1 ?? 0) + P_1), Math.Min(P_3, (P_0?.Item2 ?? 0) + P_2));
	}

	private bool rQvHFW5WDIU(MagicHit P_0, AttackResInfo P_1)
	{
		CallbackScope63_0 CS_0024_003C_003E8__locals5 = new CallbackScope63_0();
		if (P_1.Weather != 0 || P_1.SuperformType != 0 || P_1.MyProxy != 0 || P_1.OtherProxy != 0)
		{
			return false;
		}
		if (P_1.SkillType == 5 && P_1.AttackAffects.Count == 0)
		{
			return true;
		}
		if (P_1.SkillType != 1 || PXyH74ohY0h != P_0.rc3Ky6Ln9hO() + 1 || P_1.IsMiss || T4IH7DTlopV.Contains(P_1.OffenseId))
		{
			return false;
		}
		CS_0024_003C_003E8__locals5.lP7KH8c84yG = new Pet(P_1.OffenseId, P_1.OffenseIndex);
		Pet uXyY66uzLxSp4AAPsCLp2 = new Pet(P_1.DefenseId, P_1.DefenseIndex);
		if (P_1.SkillId != 3440 || !(CS_0024_003C_003E8__locals5.lP7KH8c84yG == P_0.Target) || !(uXyY66uzLxSp4AAPsCLp2 == P_0.mCqKyE0mYJS()) || P_1.AttackAffects.Any(delegate(AttackAffect f)
		{
			int num2 = 1;
			while (!f.HasAllHp)
			{
				while (true)
				{
					IL_0047:
					if (f.BuffVars.Count > 0)
					{
						num2 = 12;
						while (true)
						{
							switch (num2)
							{
							case 993:
								break;
							case 3:
								goto end_IL_000a;
							case 0:
								goto IL_0047;
							default:
								goto IL_0059;
							case 5:
								goto IL_006e;
							case 4:
								goto IL_007a;
							case 12:
								goto end_IL_00a3;
							case 1:
								goto end_IL_0047;
							}
							continue;
							end_IL_000a:
							break;
						}
						goto IL_0037;
					}
					goto IL_0059;
					IL_0037:
					if (f.HpVar.HpV < 0)
					{
						if (f.HpVar.HitTimes > 0)
						{
							return true;
						}
						goto IL_006e;
					}
					goto IL_007a;
					IL_006e:
					return !f.IsPp;
					IL_0059:
					if (f.Id == CS_0024_003C_003E8__locals5.lP7KH8c84yG.uNjuzDkLDxb() && f.Index == CS_0024_003C_003E8__locals5.lP7KH8c84yG.P3BuzYl4Crd())
					{
						goto IL_0037;
					}
					goto IL_007a;
					IL_007a:
					return false;
					end_IL_0047:
					break;
				}
				continue;
				end_IL_00a3:
				break;
			}
			return true;
		}))
		{
			if (P_1.SkillId == 3493 && CS_0024_003C_003E8__locals5.lP7KH8c84yG == P_0.mCqKyE0mYJS())
			{
				return uXyY66uzLxSp4AAPsCLp2 == P_0.Target;
			}
			return false;
		}
		return true;
	}

	private bool QtYHFqVbmPf(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope64_0 CS_0024_003C_003E8__locals6 = new CallbackScope64_0();
		CS_0024_003C_003E8__locals6.J6mKHDIHahG = this;
		CS_0024_003C_003E8__locals6.BRwKHJSYPMq = P_0.uNjuzDkLDxb() == gtIH70EqkXn.MyUin;
		if (oeoH7EEpfCj != null)
		{
			BudState budState = oeoH7EEpfCj.Of(CS_0024_003C_003E8__locals6.BRwKHJSYPMq, P_0.P3BuzYl4Crd());
			if (budState.Present && !budState.Harvested)
			{
				int nourish = budState.Nourish;
				if (nourish > 0 && nourish < 3)
				{
					byte myDetreat = P_1.MyDetreat;
					bool flag = ((myDetreat == 0 || myDetreat == 100) ? true : false);
					if (flag && P_1.OtherDetreat == 100 + 5 * budState.Nourish)
					{
						List<SpiritState> source;
						if (!CS_0024_003C_003E8__locals6.BRwKHJSYPMq)
						{
							source = gtIH70EqkXn.RivalSpirits;
						}
						else
						{
							source = gtIH70EqkXn.MySpirits;
						}
						return source.All(delegate(SpiritState s)
						{
							if (s.Id != 0 && s.Hp > 0)
							{
								BudState budState2 = CS_0024_003C_003E8__locals6.J6mKHDIHahG.oeoH7EEpfCj.Of(CS_0024_003C_003E8__locals6.BRwKHJSYPMq, s.Index);
								if (budState2.Present)
								{
									return !budState2.Harvested;
								}
								return false;
							}
							return false;
						});
					}
					return false;
				}
			}
		}
		return false;
	}

	private int sNfHFvempCq(AttackResInfo P_0, AttackAffect P_1, Pet P_2, RageRoundState P_3)
	{
		int num = 43;
		CombatSkill combatSkill = default(CombatSkill);
		CombatResultInfo combatResultInfo = default(CombatResultInfo);
		RageActionObservation value = default(RageActionObservation);
		List<SpiritPropertysVar> spiritPropsVar = default(List<SpiritPropertysVar>);
		SpiritState valueOrDefault = default(SpiritState);
		bool flag = default(bool);
		int num3 = default(int);
		int num4 = default(int);
		int num5 = default(int);
		SpiritState valueOrDefault2 = default(SpiritState);
		int num6 = default(int);
		HealingEvidence h0ZKbI8SHJg = default(HealingEvidence);
		int item = default(int);
		while (true)
		{
			MagicHit xdTQ3kKbz65xI3cCE7a = wH5H7MyEqVP;
			while (true)
			{
				IL_060a:
				wH5H7MyEqVP = null;
				while (true)
				{
					Pet uXyY66uzLxSp4AAPsCLp2 = new Pet(P_0.OffenseId, P_0.OffenseIndex);
					while (true)
					{
						IL_01ff:
						FightResult b7fH7uRC1kN = B7fH7uRC1kN;
						if (!b9nH7xyeReD && P_0.SkillType == 1)
						{
							while (QIEH78GyFp9.GetValueOrDefault(uXyY66uzLxSp4AAPsCLp2.uNjuzDkLDxb()) == P_0)
							{
								while (!P_0.IsShaut)
								{
									while (P_0.IsHurt)
									{
										while (P_0.SuperformType == 0)
										{
											int num2;
											if (P_0.Weather != 0)
											{
												num2 = 59;
												goto IL_000a;
											}
											goto IL_0411;
											IL_0430:
											if (!(xdTQ3kKbz65xI3cCE7a.Target != P_2))
											{
												goto IL_065d;
											}
											goto IL_072a;
											IL_065d:
											if (combatSkill.PowerValue + 20 < xdTQ3kKbz65xI3cCE7a.dHqKySeLiv8())
											{
												num2 = 80;
												goto IL_000a;
											}
											goto IL_05d4;
											IL_0411:
											if (IgpH7oIeGcj != 1)
											{
												break;
											}
											goto IL_01a4;
											IL_01a4:
											if (PXyH74ohY0h >= piiH7SW34Pf)
											{
												break;
											}
											goto IL_0266;
											IL_0266:
											if (P_0.DefenseId != P_2.uNjuzDkLDxb())
											{
												break;
											}
											goto IL_058a;
											IL_058a:
											if (P_0.DefenseIndex != P_2.P3BuzYl4Crd())
											{
												break;
											}
											goto IL_020b;
											IL_020b:
											if (QaNH7r3p0p6.GetValueOrDefault(P_2.uNjuzDkLDxb()) != P_2.P3BuzYl4Crd())
											{
												break;
											}
											goto IL_0616;
											IL_0616:
											if (P_0.MyProxy != 0)
											{
												break;
											}
											goto IL_0890;
											IL_0890:
											if (P_0.OtherProxy != 0)
											{
												break;
											}
											goto IL_0303;
											IL_0303:
											if (zriH75ZK8e0.GetValueOrDefault(P_2) != 0)
											{
												break;
											}
											goto IL_0493;
											IL_0493:
											if (Bv9H7L5LN37.Contains(P_2))
											{
												break;
											}
											goto IL_0825;
											IL_0825:
											combatResultInfo = b7fH7uRC1kN?.CombatResInfo;
											goto IL_0198;
											IL_000a:
											num = num2;
											while (true)
											{
												switch (num)
												{
												case 1061:
													break;
												case 27:
													goto end_IL_000b;
												case 73:
													goto IL_015f;
												case 22:
													goto IL_0171;
												case 35:
													goto IL_0181;
												case 11:
													goto IL_0198;
												case 34:
													goto IL_01a4;
												case 25:
													goto IL_01d0;
												case 8:
													goto IL_01ff;
												case 45:
													goto IL_020b;
												case 20:
													goto IL_0242;
												case 39:
												case 59:
													goto end_IL_0171;
												case 13:
													goto IL_0266;
												case 69:
													goto IL_0292;
												case 16:
													goto IL_029f;
												case 14:
													goto IL_02b1;
												case 36:
													goto IL_02c8;
												default:
													goto end_IL_01ff;
												case 33:
												case 52:
												case 66:
													goto IL_02ea;
												case 40:
													goto IL_02ec;
												case 0:
													goto IL_0303;
												case 7:
													goto IL_0343;
												case 29:
													goto IL_0366;
												case 43:
													goto end_IL_02d2;
												case 5:
													goto IL_03c4;
												case 23:
													goto IL_03d7;
												case 60:
													goto IL_0405;
												case 72:
													goto IL_0411;
												case 49:
													goto IL_0422;
												case 19:
													goto IL_0430;
												case 50:
													goto IL_0447;
												case 12:
													goto IL_045c;
												case 58:
													goto IL_0493;
												case 30:
													goto IL_04bb;
												case 68:
													goto IL_058a;
												case 56:
													goto IL_05a1;
												case 51:
													goto IL_05c6;
												case 57:
													goto IL_05d4;
												case 28:
													goto IL_05e7;
												case 42:
													goto IL_060a;
												case 53:
													goto IL_0616;
												case 31:
													goto IL_0636;
												case 15:
													goto IL_064c;
												case 61:
													goto IL_065d;
												case 26:
													goto IL_067a;
												case 70:
													goto IL_069d;
												case 41:
													goto IL_06ad;
												case 6:
													goto IL_0703;
												case 63:
													goto IL_0718;
												case 1:
												case 4:
												case 62:
												case 80:
													goto IL_072a;
												case 54:
													goto IL_072c;
												case 32:
													goto IL_074f;
												case 65:
													goto IL_0752;
												case 18:
													goto IL_0766;
												case 17:
													goto IL_077b;
												case 3:
													goto IL_0786;
												case 55:
													goto IL_0799;
												case 44:
													goto IL_07bb;
												case 9:
													goto IL_0803;
												case 71:
													goto IL_0813;
												case 48:
													goto IL_0825;
												case 46:
													goto IL_0841;
												case 10:
													goto IL_0854;
												case 21:
													goto IL_0872;
												case 37:
													goto IL_0890;
												case 38:
													goto IL_08a0;
												case 24:
													goto IL_08b3;
												case 47:
													goto IL_08ff;
												case 67:
													goto IL_0923;
												case 64:
													goto IL_0971;
												}
												continue;
												end_IL_000b:
												break;
											}
											goto IL_0151;
											IL_0701:
											return 0;
											IL_0422:
											if (!value.N2kKbZ6Z5Ev || value.LmfKbU9W2Vl || value.XyjKbmJsYTW)
											{
												goto IL_072a;
											}
											goto IL_0971;
											IL_0198:
											if (combatResultInfo == null)
											{
												break;
											}
											num = 27;
											goto IL_0151;
											IL_08ff:
											object obj = null;
											goto IL_090d;
											IL_0151:
											spiritPropsVar = combatResultInfo.SpiritPropsVar;
											goto IL_08b3;
											IL_08b3:
											if (spiritPropsVar == null)
											{
												break;
											}
											goto IL_0872;
											IL_0872:
											if (spiritPropsVar.Count != 0)
											{
												break;
											}
											if (b7fH7uRC1kN.Trailing == 0)
											{
												valueOrDefault = Y0CH7OjNn8C.GetValueOrDefault(uXyY66uzLxSp4AAPsCLp2);
												goto IL_04bb;
											}
											num2 = 39;
											goto IL_000a;
											IL_07bb:
											flag = b7fH7uRC1kN.Spirit0Base.Md == num3;
											goto IL_0803;
											IL_045c:
											if (b7fH7uRC1kN.Spirit1Uid == P_2.uNjuzDkLDxb() && b7fH7uRC1kN.Spirit0Base.Ma == num4)
											{
												num = 26;
												goto IL_067a;
											}
											goto IL_07ec;
											IL_074f:
											return num5;
											IL_04bb:
											if (valueOrDefault == null)
											{
												goto IL_02ea;
											}
											goto IL_0766;
											IL_0766:
											if (valueOrDefault.Id != 3262 || !valueOrDefault.IsOpeningEntry || valueOrDefault.Level <= 0 || valueOrDefault.Hp <= 0)
											{
												goto IL_02ea;
											}
											goto IL_06ad;
											IL_0971:
											if (!value.D87KbW6h528.Any((Span s) => s.osQuzvu9sLk() == 3))
											{
												goto IL_069d;
											}
											goto IL_072a;
											IL_067a:
											if (b7fH7uRC1kN.Spirit1Base.Md != num3)
											{
												goto IL_07ec;
											}
											flag = true;
											goto IL_0803;
											IL_072a:
											return 0;
											IL_06ad:
											valueOrDefault2 = Y0CH7OjNn8C.GetValueOrDefault(P_2);
											if (valueOrDefault2 == null || valueOrDefault2.Id != 3238)
											{
												goto IL_02ea;
											}
											goto IL_08a0;
											IL_03d7:
											if (T4IH7DTlopV.Contains(P_2.uNjuzDkLDxb()) && !d5AH7K39ZPs.ContainsKey(P_2))
											{
												goto IL_0366;
											}
											goto IL_05c6;
											IL_08a0:
											if (!valueOrDefault2.IsOpeningEntry)
											{
												goto IL_02ea;
											}
											num = 7;
											goto IL_0343;
											IL_02ea:
											return 0;
											IL_0343:
											if (valueOrDefault2.Level <= 0)
											{
												goto IL_02ea;
											}
											goto IL_0813;
											IL_0813:
											if (!BloodRules.HasAwakenedTalent(valueOrDefault, 100) || !BloodRules.HasAwakenedTalent(valueOrDefault2, 94))
											{
												goto IL_02ea;
											}
											goto IL_0447;
											IL_0366:
											if (j8oH7PQyGTU.ContainsKey(P_2))
											{
												goto IL_05c6;
											}
											num = 67;
											goto IL_0923;
											IL_0447:
											if (valueOrDefault.Buffs.Count != 0)
											{
												goto IL_02ea;
											}
											goto IL_0636;
											IL_0636:
											if (valueOrDefault2.Buffs.Count != 0 || P_0.AttackAffects.Any((AttackAffect f) => f.BuffVars.Count != 0))
											{
												goto IL_02ea;
											}
											goto IL_0854;
											IL_069d:
											if (value.CGcKb24jKsf.HasValue)
											{
												goto IL_072a;
											}
											goto IL_072c;
											IL_05a1:
											num6 = 150 + Math.Max(0, h0ZKbI8SHJg.Iq6uzQqJm7y() - xdTQ3kKbz65xI3cCE7a.RwEKyJvNxoy() - item);
											goto IL_01d0;
											IL_0923:
											wH5H7MyEqVP = new MagicHit(uXyY66uzLxSp4AAPsCLp2, P_2, PXyH74ohY0h, combatSkill.PowerValue, num4, num3, P_3.hCNKbGZ3JaX.Max((Span s) => s.x8yuzI2Rfdw()));
											goto IL_05c6;
											IL_0854:
											if (P_1.HpVar.HpLeft * 2 <= P_3.k7dKbPtJ3IH)
											{
												goto IL_02ea;
											}
											goto IL_0799;
											IL_0799:
											if (valueOrDefault2.Hp - 150 != P_1.HpVar.HpLeft)
											{
												goto IL_02ea;
											}
											goto IL_064c;
											IL_064c:
											if (P_1.RestrainType != 2)
											{
												goto IL_02ea;
											}
											goto IL_0718;
											IL_0718:
											CombatCatalog? combatCatalog = tC9H7nKDtfy;
											if (combatCatalog == null)
											{
												goto IL_08ff;
											}
											obj = combatCatalog.Skill(P_0.SkillId);
											goto IL_090d;
											IL_072c:
											item = MnpHFsMu2CM(0, P_3.k7dKbPtJ3IH, null).Item2;
											goto IL_05a1;
											IL_090d:
											combatSkill = (CombatSkill)obj;
											if (combatSkill == null)
											{
												goto IL_02ea;
											}
											goto IL_03c4;
											IL_03c4:
											if (combatSkill.Property != 20)
											{
												goto IL_02ea;
											}
											goto IL_05e7;
											IL_05e7:
											if (combatSkill.DamageType == 2)
											{
												goto IL_015f;
											}
											goto IL_02ea;
											IL_015f:
											if (combatSkill.PowerValue > 0)
											{
												goto IL_029f;
											}
											goto IL_02ea;
											IL_029f:
											if (!QtYHFqVbmPf(P_2, P_0))
											{
												goto IL_02ea;
											}
											goto IL_02ec;
											IL_02ec:
											num4 = valueOrDefault.Stages[2];
											goto IL_0242;
											IL_0242:
											num3 = valueOrDefault2.Stages[3];
											using (List<AttackAffect>.Enumerator enumerator = P_0.AttackAffects.GetEnumerator())
											{
												while (true)
												{
													if (!enumerator.MoveNext())
													{
														break;
													}
													AttackAffect current = enumerator.Current;
													if (current != P_1)
													{
														if (current.Id == uXyY66uzLxSp4AAPsCLp2.uNjuzDkLDxb() && current.Index == uXyY66uzLxSp4AAPsCLp2.P3BuzYl4Crd())
														{
															num4 = Math.Clamp(num4 + current.ProVars.Ma, -6, 6);
														}
														if (current.Id == P_2.uNjuzDkLDxb())
														{
															if (current.Index == P_2.P3BuzYl4Crd())
															{
																num3 = Math.Clamp(num3 + current.ProVars.Md, -6, 6);
															}
														}
														continue;
													}
													break;
												}
											}
											goto IL_0181;
											IL_0181:
											if (b7fH7uRC1kN.Spirit0Uid == uXyY66uzLxSp4AAPsCLp2.uNjuzDkLDxb())
											{
												goto IL_045c;
											}
											goto IL_07ec;
											IL_07ec:
											if (b7fH7uRC1kN.Spirit1Uid == uXyY66uzLxSp4AAPsCLp2.uNjuzDkLDxb() && b7fH7uRC1kN.Spirit0Uid == P_2.uNjuzDkLDxb() && b7fH7uRC1kN.Spirit1Base.Ma == num4)
											{
												goto IL_07bb;
											}
											flag = false;
											goto IL_0803;
											IL_05d4:
											if (num4 < xdTQ3kKbz65xI3cCE7a.jZAKyrEXdrb())
											{
												goto IL_072a;
											}
											goto IL_0841;
											IL_0841:
											if (num3 > xdTQ3kKbz65xI3cCE7a.QKOKy87Q1ED() || !d5AH7K39ZPs.TryGetValue(P_2, out value))
											{
												goto IL_072a;
											}
											goto IL_077b;
											IL_05c6:
											return 0;
											IL_0803:
											if (num3 <= 0)
											{
												num = 60;
												goto IL_0405;
											}
											goto IL_0701;
											IL_01d0:
											num5 = Math.Max(0, num6 * 4 / 5 - 150);
											if (h0ZKbI8SHJg.Iq6uzQqJm7y() + num5 < P_3.k7dKbPtJ3IH)
											{
												return 0;
											}
											P_3.hSaKb5wQ0xR = $"第{PXyH74ohY0h}回合皓彩命中后，即使按最低威力伤害结算，反刍也已达到怒火上限。";
											goto IL_074f;
											IL_0405:
											if (!flag)
											{
												goto IL_0701;
											}
											goto IL_0703;
											IL_0703:
											if (P_0.SkillId != 3492)
											{
												if ((object)xdTQ3kKbz65xI3cCE7a == null)
												{
													goto IL_072a;
												}
												goto IL_0786;
											}
											goto IL_03d7;
											IL_077b:
											h0ZKbI8SHJg = value.h0ZKbI8SHJg;
											if ((object)h0ZKbI8SHJg != null)
											{
												goto IL_0422;
											}
											goto IL_072a;
											IL_0786:
											if (xdTQ3kKbz65xI3cCE7a.rc3Ky6Ln9hO() + 1 != PXyH74ohY0h)
											{
												goto IL_072a;
											}
											goto IL_0752;
											IL_0752:
											if (!(xdTQ3kKbz65xI3cCE7a.mCqKyE0mYJS() != uXyY66uzLxSp4AAPsCLp2))
											{
												goto IL_0430;
											}
											goto IL_072a;
											end_IL_0171:
											break;
											IL_0171:;
										}
										break;
										IL_0292:;
									}
									break;
									IL_02c8:;
								}
								break;
								IL_02b1:;
							}
						}
						return 0;
						end_IL_01ff:
						break;
					}
					continue;
					end_IL_02d2:
					break;
				}
				break;
			}
		}
	}

	private string? pGqHFBrAFgG(AttackResInfo P_0, Pet P_1)
	{
		if (P_0.OffenseType == 2 && P_0.SkillId == 989)
		{
			SpiritState valueOrDefault = Y0CH7OjNn8C.GetValueOrDefault(new Pet(P_0.OffenseId, P_0.OffenseIndex));
			if (valueOrDefault != null)
			{
				SpiritState valueOrDefault2 = Y0CH7OjNn8C.GetValueOrDefault(P_1);
				if (valueOrDefault2 != null)
				{
					return JsonSerializer.Serialize(new
					{
						OffenseId = P_0.OffenseId,
						OffenseIndex = P_0.OffenseIndex,
						SkillId = P_0.SkillId,
						IsShaut = P_0.IsShaut,
						IsHurt = P_0.IsHurt,
						Attacker = valueOrDefault.Id,
						AttackerLevel = valueOrDefault.Level,
						AttackStages = valueOrDefault.Stages,
						AttackBuffs = (from b in valueOrDefault.Buffs
							where b.Id != 10
							select b.Id).Order(),
						Target = P_1,
						Id = valueOrDefault2.Id,
						Level = valueOrDefault2.Level,
						DefenseStages = valueOrDefault2.Stages,
						DefenseBuffs = (from b in valueOrDefault2.Buffs
							where b.Id != 10
							select b.Id).Order(),
						Weather = IgpH7oIeGcj
					});
				}
			}
		}
		return null;
	}

	private void j6VHFjasxNr(string P_0, int P_1, int P_2)
	{
		(int, int) value = (Math.Max(0, P_1), (int)Math.Ceiling((double)(P_2 + 1) / 0.8) - 1);
		if (MmqH7GS224I.TryGetValue(P_0, out var value2))
		{
			(int, int) tuple = (Math.Max(value2.Item1, value.Item1), Math.Min(value2.Item2, value.Item2));
			if (tuple.Item1 <= tuple.Item2)
			{
				value = tuple;
			}
		}
		if (MmqH7GS224I.Count >= 256)
		{
			MmqH7GS224I.Clear();
		}
		MmqH7GS224I[P_0] = value;
	}

	private void IGeHFZScnU0(Pet P_0, AttackResInfo P_1, HealingEvidence? healing)
	{
		if (!f2mH76R00MB.Remove(P_0, out RageSourceObservation value) || (object)healing == null || value.zxJKbfCtORf || value.gCjKbAZ5fjS + 1 != PXyH74ohY0h || P_1.SkillId != 3438)
		{
			return;
		}
		SpiritState spiritState = sEpHFYUMb57(P_0);
		if (spiritState != null && healing.fxJuz9I6Z4j() < spiritState.MaxHp)
		{
			int num2 = Math.Max(0, healing.Iq6uzQqJm7y() - value.flEKbTlKlFA.Max((Span s) => s.x8yuzI2Rfdw()));
			int num3 = healing.fxJuz9I6Z4j() - value.flEKbTlKlFA.Min((Span s) => s.Vceuz3Mkw3u());
			if (num3 >= num2)
			{
				j6VHFjasxNr(value.Bk8KbswXnGh, 150 + value.TVVKb1hhpD7 + num2, 150 + value.TVVKb1hhpD7 + num3);
			}
		}
	}

	private void PCFHFU5HGoj(Pet P_0, RageRoundState rage, (int, int)? P_2, int P_3 = 0)
	{
		CallbackScope69_0 CS_0024_003C_003E8__locals7 = new CallbackScope69_0();
		CS_0024_003C_003E8__locals7.QlNKHYQOct2 = rage;
		CS_0024_003C_003E8__locals7.dORKH40sFwu = P_3;
		if (!P_2.HasValue)
		{
			return;
		}
		(int, int) valueOrDefault = P_2.GetValueOrDefault();
		if (f2mH76R00MB.TryGetValue(P_0, out RageSourceObservation value) && value.gCjKbAZ5fjS == PXyH74ohY0h)
		{
			value.flEKbTlKlFA = s9aHFfiGEEa(CS_0024_003C_003E8__locals7.QlNKHYQOct2.hCNKbGZ3JaX.Select((Span s) => new Span(s.Vceuz3Mkw3u(), Math.Min(CS_0024_003C_003E8__locals7.QlNKHYQOct2.k7dKbPtJ3IH, s.x8yuzI2Rfdw() + CS_0024_003C_003E8__locals7.dORKH40sFwu), s.osQuzvu9sLk())));
		}
		HCBHF1HbEGM(CS_0024_003C_003E8__locals7.QlNKHYQOct2, valueOrDefault.Item1, valueOrDefault.Item2);
		CS_0024_003C_003E8__locals7.QlNKHYQOct2.TpSKbMg90LM |= valueOrDefault.Item1 != valueOrDefault.Item2;
	}

	private void JFsHFmLK1pJ(Pet P_0, RageRoundState P_1, AttackResInfo P_2)
	{
		CallbackScope70_0 CS_0024_003C_003E8__locals100 = new CallbackScope70_0();
		CS_0024_003C_003E8__locals100.jeeKH7hchMj = P_0;
		CS_0024_003C_003E8__locals100.MmvKHnGIkQX = P_2;
		CS_0024_003C_003E8__locals100.SmbKH3pbdrX = P_1;
		HealingEvidence tpOCvQuzttS2t5Xm8Exq = lFZHFtFyPCo(CS_0024_003C_003E8__locals100.jeeKH7hchMj, CS_0024_003C_003E8__locals100.SmbKH3pbdrX, CS_0024_003C_003E8__locals100.MmvKHnGIkQX);
		IGeHFZScnU0(CS_0024_003C_003E8__locals100.jeeKH7hchMj, CS_0024_003C_003E8__locals100.MmvKHnGIkQX, tpOCvQuzttS2t5Xm8Exq);
		CS_0024_003C_003E8__locals100.SmbKH3pbdrX.NkZKbORayR1 = null;
		CS_0024_003C_003E8__locals100.SmbKH3pbdrX.K53KbDRgIBK = null;
		CS_0024_003C_003E8__locals100.SmbKH3pbdrX.bwvKb8Buvh7 = false;
		List<Span> list = new List<Span>(CS_0024_003C_003E8__locals100.SmbKH3pbdrX.hCNKbGZ3JaX);
		int num = 0;
		int num2 = 0;
		if (!CS_0024_003C_003E8__locals100.MmvKHnGIkQX.IsMiss && CS_0024_003C_003E8__locals100.SmbKH3pbdrX.k7dKbPtJ3IH > 0 && CS_0024_003C_003E8__locals100.MmvKHnGIkQX.SkillId == 3439)
		{
			if (gWFH7eJYjcm == CS_0024_003C_003E8__locals100.jeeKH7hchMj.uNjuzDkLDxb() && se2H7iSkc1Z)
			{
			}
			else
			{
				num = (se2H7iSkc1Z ? (CS_0024_003C_003E8__locals100.SmbKH3pbdrX.k7dKbPtJ3IH / 5) : 0);
				num2 = CS_0024_003C_003E8__locals100.SmbKH3pbdrX.k7dKbPtJ3IH / 5;
				HCBHF1HbEGM(CS_0024_003C_003E8__locals100.SmbKH3pbdrX, num, num2);
			}
		}
		uint skillId = CS_0024_003C_003E8__locals100.MmvKHnGIkQX.SkillId;
		bool flag = skillId - 3439 <= 2;
		bool flag2 = flag;
		if (flag2)
		{
			goto IL_059e;
		}
		CombatSkill combatSkill = tC9H7nKDtfy?.Skill(CS_0024_003C_003E8__locals100.MmvKHnGIkQX.SkillId);
		bool flag3;
		if (combatSkill != null)
		{
			int damageType = combatSkill.DamageType;
			if ((uint)(damageType - 1) <= 1u && combatSkill.PowerValue > 0)
			{
				flag3 = true;
				goto IL_06e3;
			}
		}
		flag3 = false;
		goto IL_06e3;
		IL_059e:
		bool flag4 = flag2;
		bool flag5 = flag4 && CS_0024_003C_003E8__locals100.SmbKH3pbdrX.RtpKb65JkXf == CS_0024_003C_003E8__locals100.MmvKHnGIkQX.SkillId;
		bool flag6 = flag5 && CS_0024_003C_003E8__locals100.SmbKH3pbdrX.xE0KboiP4Tr;
		CS_0024_003C_003E8__locals100.SmbKH3pbdrX.ejuKbre1tRi = "";
		CS_0024_003C_003E8__locals100.SmbKH3pbdrX.dF6KbLEugRh = "";
		CS_0024_003C_003E8__locals100.QcaKHa4fPvk = ((!CS_0024_003C_003E8__locals100.MmvKHnGIkQX.IsMiss && CS_0024_003C_003E8__locals100.MmvKHnGIkQX.SkillId == 3440) ? 120 : ((!CS_0024_003C_003E8__locals100.MmvKHnGIkQX.IsMiss && CS_0024_003C_003E8__locals100.MmvKHnGIkQX.SkillId == 3441) ? (30 * ((Y0CH7OjNn8C.GetValueOrDefault(CS_0024_003C_003E8__locals100.jeeKH7hchMj)?.Stages.Count((int n) => n < 0) ?? 0) + (from b in CS_0024_003C_003E8__locals100.MmvKHnGIkQX.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals100.jeeKH7hchMj.uNjuzDkLDxb() && f.Index == CS_0024_003C_003E8__locals100.jeeKH7hchMj.P3BuzYl4Crd()).SelectMany((AttackAffect f) => f.BuffVars).Where(delegate(BuffInfo b)
			{
				if (b.BuffType == 2)
				{
					byte id = b.Id;
					if (id >= 1)
					{
						return id <= 13;
					}
					return false;
				}
				return false;
			})
			select b.Id).Distinct().Count())) : 0));
		bool num4 = flag4 && CS_0024_003C_003E8__locals100.SmbKH3pbdrX.hCNKbGZ3JaX.Any(delegate(Span s)
		{
			return s.x8yuzI2Rfdw() + ((CS_0024_003C_003E8__locals100.MmvKHnGIkQX.SkillId != 3440) ? CS_0024_003C_003E8__locals100.QcaKHa4fPvk : 0) >= CS_0024_003C_003E8__locals100.SmbKH3pbdrX.k7dKbPtJ3IH && s.osQuzvu9sLk() == 3;
		});
		int num5 = 0;
		if (num4 || (flag5 && CS_0024_003C_003E8__locals100.SmbKH3pbdrX.xE0KboiP4Tr))
		{
			num5 = -1;
		}
		else if (flag5)
		{
			CallbackScope70_1 CS_0024_003C_003E8__locals104 = new CallbackScope70_1();
			CS_0024_003C_003E8__locals104.wDLKHIfm32c = CS_0024_003C_003E8__locals100;
			CS_0024_003C_003E8__locals104.V3HKHlZ0YgN = ((!CS_0024_003C_003E8__locals104.wDLKHIfm32c.MmvKHnGIkQX.IsMiss && CS_0024_003C_003E8__locals104.wDLKHIfm32c.MmvKHnGIkQX.SkillId == 3440 && se2H7iSkc1Z && gWFH7eJYjcm == CS_0024_003C_003E8__locals104.wDLKHIfm32c.jeeKH7hchMj.uNjuzDkLDxb()) ? MnpHFsMu2CM(Y0CH7OjNn8C.GetValueOrDefault(CS_0024_003C_003E8__locals104.wDLKHIfm32c.jeeKH7hchMj)?.Hp ?? 0, CS_0024_003C_003E8__locals104.wDLKHIfm32c.SmbKH3pbdrX.k7dKbPtJ3IH, null).Item1 : 0);
			int num6 = CS_0024_003C_003E8__locals104.wDLKHIfm32c.SmbKH3pbdrX.hCNKbGZ3JaX.Min((Span s) => Math.Min(120, Math.Min(CS_0024_003C_003E8__locals104.wDLKHIfm32c.SmbKH3pbdrX.k7dKbPtJ3IH, s.Vceuz3Mkw3u() + CS_0024_003C_003E8__locals104.V3HKHlZ0YgN) / 4));
			int num7 = CS_0024_003C_003E8__locals104.wDLKHIfm32c.SmbKH3pbdrX.hCNKbGZ3JaX.Max((Span s) => Math.Min(120, Math.Min(CS_0024_003C_003E8__locals104.wDLKHIfm32c.SmbKH3pbdrX.k7dKbPtJ3IH, s.x8yuzI2Rfdw() + CS_0024_003C_003E8__locals104.wDLKHIfm32c.QcaKHa4fPvk) / 4));
			num5 = ((num6 > 0) ? 1 : ((num7 != 0) ? (-1) : 0));
		}
		if (!CS_0024_003C_003E8__locals100.MmvKHnGIkQX.IsMiss && CS_0024_003C_003E8__locals100.SmbKH3pbdrX.k7dKbPtJ3IH > 0)
		{
			SpiritState value3;
			if (CS_0024_003C_003E8__locals100.MmvKHnGIkQX.SkillId == 3440 && (gWFH7eJYjcm == CS_0024_003C_003E8__locals100.jeeKH7hchMj.uNjuzDkLDxb() || !se2H7iSkc1Z))
			{
				int num8 = 0;
				int num9 = CS_0024_003C_003E8__locals100.SmbKH3pbdrX.k7dKbPtJ3IH;
				bool vyUKbtmKYlF = false;
				if (Y0CH7OjNn8C.TryGetValue(CS_0024_003C_003E8__locals100.jeeKH7hchMj, out SpiritState value))
				{
					num8 = value.Hp;
					num9 = Math.Min(CS_0024_003C_003E8__locals100.SmbKH3pbdrX.k7dKbPtJ3IH, value.Hp + (int)Math.Ceiling((double)CS_0024_003C_003E8__locals100.SmbKH3pbdrX.hCNKbGZ3JaX.Max((Span s) => s.x8yuzI2Rfdw()) * 0.1));
					vyUKbtmKYlF = value.Stages[0] < 6 && value.Stages[4] < 6 && value.IntensifyLock == 0 && value.StageLockTurns == 0 && CS_0024_003C_003E8__locals100.MmvKHnGIkQX.MyIntensify == 0;
				}
				(int, int) tuple = MnpHFsMu2CM(num8, num9, null);
				d5AH7K39ZPs[CS_0024_003C_003E8__locals100.jeeKH7hchMj] = new RageActionObservation
				{
					h0ZKbI8SHJg = tpOCvQuzttS2t5Xm8Exq,
					D87KbW6h528 = new List<Span>(CS_0024_003C_003E8__locals100.SmbKH3pbdrX.hCNKbGZ3JaX),
					nIkKbqVw6wX = new Pet(CS_0024_003C_003E8__locals100.MmvKHnGIkQX.DefenseId, CS_0024_003C_003E8__locals100.MmvKHnGIkQX.DefenseIndex),
					CE9KbvhOthc = num8,
					zfGKbBkhvPO = num9,
					bpCKbj89Djr = ((zriH75ZK8e0.GetValueOrDefault(new Pet(CS_0024_003C_003E8__locals100.MmvKHnGIkQX.DefenseId, CS_0024_003C_003E8__locals100.MmvKHnGIkQX.DefenseIndex)) > 0) ? (-1) : num5),
					N2kKbZ6Z5Ev = se2H7iSkc1Z,
					VyUKbtmKYlF = vyUKbtmKYlF,
					NSRKbX51dlB = ((!Bv9H7L5LN37.Contains(CS_0024_003C_003E8__locals100.jeeKH7hchMj) && zriH75ZK8e0.TryGetValue(CS_0024_003C_003E8__locals100.jeeKH7hchMj, out var value2)) ? new int?(value2) : ((int?)null)),
					LmfKbU9W2Vl = flag5,
					XyjKbmJsYTW = flag6
				};
				RageRoundState fsehLuKbK7RqNS3ZUwHp = CS_0024_003C_003E8__locals100.SmbKH3pbdrX;
				int num10;
				if (!se2H7iSkc1Z)
				{
					num10 = 0;
				}
				else
				{
					(num10, _) = tuple;
				}
				HCBHF1HbEGM(fsehLuKbK7RqNS3ZUwHp, num10, tuple.Item2);
				CS_0024_003C_003E8__locals100.SmbKH3pbdrX.PxRKbSnS2y5 = tuple.Item1 != tuple.Item2;
			}
			else if (CS_0024_003C_003E8__locals100.MmvKHnGIkQX.SkillId == 3441 && Y0CH7OjNn8C.TryGetValue(CS_0024_003C_003E8__locals100.jeeKH7hchMj, out value3))
			{
				j8oH7PQyGTU[CS_0024_003C_003E8__locals100.jeeKH7hchMj] = new RageCandidateState
				{
					peoKbdsw9ij = tpOCvQuzttS2t5Xm8Exq,
					jhdKbYYg5nQ = new List<Span>(CS_0024_003C_003E8__locals100.SmbKH3pbdrX.hCNKbGZ3JaX),
					moDKb4uVKx1 = (int[])value3.Stages.Clone(),
					EBIKbnAr3an = (!Y0CH7OjNn8C.TryGetValue(new Pet(CS_0024_003C_003E8__locals100.MmvKHnGIkQX.DefenseId, CS_0024_003C_003E8__locals100.MmvKHnGIkQX.DefenseIndex), out SpiritState value4) || value3.Hp < value4.Hp),
					gNqKbaZafT8 = flag5,
					Vr8Kb3AEsR6 = flag6
				};
			}
		}
		if (flag4 && CS_0024_003C_003E8__locals100.SmbKH3pbdrX.k7dKbPtJ3IH > 0)
		{
			if (CS_0024_003C_003E8__locals100.MmvKHnGIkQX.SkillId != 3440 || !d5AH7K39ZPs.TryGetValue(CS_0024_003C_003E8__locals100.jeeKH7hchMj, out RageActionObservation value5))
			{
				cVoHFACCk94(CS_0024_003C_003E8__locals100.SmbKH3pbdrX, CS_0024_003C_003E8__locals100.SmbKH3pbdrX.hCNKbGZ3JaX, flag5, flag6);
			}
			else
			{
				(int, int) tuple3 = MnpHFsMu2CM(value5.CE9KbvhOthc, value5.zfGKbBkhvPO, null);
				RageRoundState fsehLuKbK7RqNS3ZUwHp2 = CS_0024_003C_003E8__locals100.SmbKH3pbdrX;
				List<Span> hCNKbGZ3JaX = CS_0024_003C_003E8__locals100.SmbKH3pbdrX.hCNKbGZ3JaX;
				List<Span> d87KbW6h = value5.D87KbW6h528;
				int num11;
				if (!value5.N2kKbZ6Z5Ev)
				{
					num11 = 0;
				}
				else
				{
					(num11, _) = tuple3;
				}
				cVoHFACCk94(fsehLuKbK7RqNS3ZUwHp2, hCNKbGZ3JaX, flag5, flag6, d87KbW6h, num11, tuple3.Item2);
			}
		}
		else if (!flag4 && CS_0024_003C_003E8__locals100.MmvKHnGIkQX.SkillId != 3438 && tC9H7nKDtfy?.Skill(CS_0024_003C_003E8__locals100.MmvKHnGIkQX.SkillId) == null && CS_0024_003C_003E8__locals100.SmbKH3pbdrX.k7dKbPtJ3IH > 0)
		{
			CS_0024_003C_003E8__locals100.SmbKH3pbdrX.hCNKbGZ3JaX = s9aHFfiGEEa(CS_0024_003C_003E8__locals100.SmbKH3pbdrX.hCNKbGZ3JaX.Concat(Step(CS_0024_003C_003E8__locals100.SmbKH3pbdrX.hCNKbGZ3JaX, CS_0024_003C_003E8__locals100.SmbKH3pbdrX.k7dKbPtJ3IH, CS_0024_003C_003E8__locals100.SmbKH3pbdrX.RtpKb65JkXf == CS_0024_003C_003E8__locals100.MmvKHnGIkQX.SkillId)));
		}
		if (!d5AH7K39ZPs.ContainsKey(CS_0024_003C_003E8__locals100.jeeKH7hchMj) && !j8oH7PQyGTU.ContainsKey(CS_0024_003C_003E8__locals100.jeeKH7hchMj))
		{
			if (!flag4 || CS_0024_003C_003E8__locals100.SmbKH3pbdrX.k7dKbPtJ3IH <= 0)
			{
				B2ZHFwdD4i0(CS_0024_003C_003E8__locals100.SmbKH3pbdrX, tpOCvQuzttS2t5Xm8Exq);
			}
			else
			{
				l9QHFCk0lhW(CS_0024_003C_003E8__locals100.SmbKH3pbdrX, tpOCvQuzttS2t5Xm8Exq, list, num, num2, flag5, flag6);
			}
		}
		CS_0024_003C_003E8__locals100.SmbKH3pbdrX.RtpKb65JkXf = CS_0024_003C_003E8__locals100.MmvKHnGIkQX.SkillId;
		CS_0024_003C_003E8__locals100.SmbKH3pbdrX.xE0KboiP4Tr = false;
		return;
		IL_06e3:
		flag2 = flag3;
		goto IL_059e;
	}

	private HealingEvidence? lFZHFtFyPCo(Pet P_0, RageRoundState P_1, AttackResInfo P_2)
	{
		CallbackScope71_0 CS_0024_003C_003E8__locals9 = new CallbackScope71_0();
		CS_0024_003C_003E8__locals9.LmfKHqmv1Zm = P_0;
		if (!P_1.TpSKbMg90LM)
		{
			if (!P_1.GdBKbx0E87C && P_2.SkillId != 3440)
			{
				return null;
			}
		}
		SpiritState valueOrDefault = Y0CH7OjNn8C.GetValueOrDefault(CS_0024_003C_003E8__locals9.LmfKHqmv1Zm);
		uint skillId = P_2.SkillId;
		bool flag = skillId - 3438 <= 3;
		if (!flag || valueOrDefault == null || valueOrDefault.MaxHp <= 0 || valueOrDefault.Hp <= 0)
		{
			return null;
		}
		AttackAffect[] array = P_2.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals9.LmfKHqmv1Zm.uNjuzDkLDxb() && f.Index == CS_0024_003C_003E8__locals9.LmfKHqmv1Zm.P3BuzYl4Crd() && f.HpVar.HpV > 0 && (f.HpVar.HitTimes > 0 || !f.IsPp)).ToArray();
		if (array.Length != 1)
		{
			return null;
		}
		int num2 = valueOrDefault.Hp;
		foreach (AttackAffect attackAffect in P_2.AttackAffects)
		{
			if (attackAffect == array[0])
			{
				break;
			}
			if (attackAffect.Id == CS_0024_003C_003E8__locals9.LmfKHqmv1Zm.uNjuzDkLDxb() && attackAffect.Index == CS_0024_003C_003E8__locals9.LmfKHqmv1Zm.P3BuzYl4Crd())
			{
				if (attackAffect.HpVar.HitTimes > 0)
				{
				}
				else if (attackAffect.IsPp || attackAffect.HpVar.HpV == 0)
				{
					continue;
				}
				num2 = attackAffect.HpVar.HpLeft;
			}
		}
		if (!HealingAmountEstimator.HuGHogrRGe5(num2, valueOrDefault.MaxHp, array[0].HpVar))
		{
			return null;
		}
		int? num4 = HealingAmountEstimator.csRHo0tnRyq(P_2.MyDetreat, valueOrDefault.HealingRate);
		if (FlatHealingMechanics.ghcgk60Dmwl(gtIH70EqkXn, B7fH7uRC1kN, P_2))
		{
			return null;
		}
		int? num5 = HealingAmountEstimator.qhFHoHdKlDT(sEpHFYUMb57(CS_0024_003C_003E8__locals9.LmfKHqmv1Zm), B7fH7uRC1kN, P_2);
		if (!num4.HasValue || !num5.HasValue)
		{
			return null;
		}
		int num6;
		if (P_2.SkillId != 3438)
		{
			BudMechanics? budMechanics = oeoH7EEpfCj;
			BudState? budState;
			if (budMechanics == null)
			{
				budState = null;
			}
			else
			{
				budState = budMechanics.Of(CS_0024_003C_003E8__locals9.LmfKHqmv1Zm.uNjuzDkLDxb() == gtIH70EqkXn.MyUin, CS_0024_003C_003E8__locals9.LmfKHqmv1Zm.P3BuzYl4Crd());
			}
			BudState? budState2 = budState;
			if (budState2.HasValue)
			{
				BudState valueOrDefault2 = budState2.GetValueOrDefault();
				if (valueOrDefault2.Present && !valueOrDefault2.Harvested && valueOrDefault2.Nourish > 0)
				{
					num6 = ((num4 == 100 + 5 * valueOrDefault2.Nourish) ? 1 : 0);
					goto IL_0401;
				}
			}
		}
		num6 = 0;
		goto IL_0401;
		IL_0401:
		bool flag2 = (byte)num6 != 0;
		if (flag2)
		{
			num4 = 100;
		}
		(int, int)? tuple = HealingAmountEstimator.uw5HoEeNM5s(array[0].HpVar.HpV, P_1.k7dKbPtJ3IH, 10, (P_2.SkillId == 3438) ? 200 : 0, num4.Value, num5.Value);
		if (P_2.SkillId == 3438)
		{
			if (array[0].HpVar.HpV == 200 && num4 == 100 && num5 == 0)
			{
				tuple = (0, 0);
			}
		}
		if (tuple.HasValue)
		{
			(int, int) valueOrDefault3 = tuple.GetValueOrDefault();
			return new HealingEvidence(valueOrDefault3.Item1, valueOrDefault3.Item2, $"第{PXyH74ohY0h}回合主动回血{array[0].HpVar.HpV}，回复系数{num4}%，定额减疗{num5}点" + (flag2 ? "（反刍回血不计花蕾增疗）" : "") + "：已按" + ((P_2.SkillId == 3438) ? "200+怒火/10" : "怒火/10") + "校准怒火范围。");
		}
		return null;
	}

	private static void B2ZHFwdD4i0(RageRoundState rage, HealingEvidence? P_1, IReadOnlyList<Span>? P_2 = null)
	{
		CallbackScope72_0 CS_0024_003C_003E8__locals16 = new CallbackScope72_0();
		CS_0024_003C_003E8__locals16.NEMKHmhPdY9 = P_1;
		if ((object)CS_0024_003C_003E8__locals16.NEMKHmhPdY9 == null)
		{
			return;
		}
		if (CS_0024_003C_003E8__locals16.JgTKHvXmDob(rage.hCNKbGZ3JaX))
		{
			rage.K53KbDRgIBK = (rage.hCNKbGZ3JaX.Min((Span s) => s.Vceuz3Mkw3u()), rage.hCNKbGZ3JaX.Max((Span s) => s.x8yuzI2Rfdw()));
			rage.IbEKbcJE39r = CS_0024_003C_003E8__locals16.NEMKHmhPdY9.XFNuzsicmn5();
			return;
		}
		if (P_2 != null && CS_0024_003C_003E8__locals16.JgTKHvXmDob(P_2))
		{
			rage.hCNKbGZ3JaX = s9aHFfiGEEa(P_2);
			rage.TpSKbMg90LM = false;
			rage.bwvKb8Buvh7 = true;
			rage.K53KbDRgIBK = (P_2.Min((Span s) => s.Vceuz3Mkw3u()), P_2.Max((Span s) => s.x8yuzI2Rfdw()));
			rage.IbEKbcJE39r = CS_0024_003C_003E8__locals16.NEMKHmhPdY9.XFNuzsicmn5() + " 回血与此前的扣除结果相符。";
			return;
		}
		CS_0024_003C_003E8__locals16.WBsKHtBnoTN = (from s in rage.hCNKbGZ3JaX
			where s.Vceuz3Mkw3u() <= CS_0024_003C_003E8__locals16.NEMKHmhPdY9.fxJuz9I6Z4j() && s.x8yuzI2Rfdw() >= CS_0024_003C_003E8__locals16.NEMKHmhPdY9.Iq6uzQqJm7y()
			select s.osQuzvu9sLk()).ToHashSet();
		IEnumerable<Span> enumerable;
		if (CS_0024_003C_003E8__locals16.WBsKHtBnoTN.Count > 0)
		{
			enumerable = rage.hCNKbGZ3JaX.Where((Span s) => CS_0024_003C_003E8__locals16.WBsKHtBnoTN.Contains(s.osQuzvu9sLk()));
		}
		else
		{
			IEnumerable<Span> hCNKbGZ3JaX = rage.hCNKbGZ3JaX;
			enumerable = hCNKbGZ3JaX;
		}
		IEnumerable<Span> source = enumerable;
		rage.hCNKbGZ3JaX = s9aHFfiGEEa(source.Select((Span s) => new Span(CS_0024_003C_003E8__locals16.NEMKHmhPdY9.Iq6uzQqJm7y(), CS_0024_003C_003E8__locals16.NEMKHmhPdY9.fxJuz9I6Z4j(), s.osQuzvu9sLk())));
		rage.K53KbDRgIBK = (CS_0024_003C_003E8__locals16.NEMKHmhPdY9.Iq6uzQqJm7y(), CS_0024_003C_003E8__locals16.NEMKHmhPdY9.fxJuz9I6Z4j());
		rage.TpSKbMg90LM = rage.hCNKbGZ3JaX.Any((Span s) => s.Vceuz3Mkw3u() != s.x8yuzI2Rfdw());
		rage.IbEKbcJE39r = CS_0024_003C_003E8__locals16.NEMKHmhPdY9.XFNuzsicmn5();
	}

	private static void l9QHFCk0lhW(RageRoundState P_0, HealingEvidence? healing, IReadOnlyList<Span> P_2, int P_3, int P_4, bool P_5, bool P_6, bool P_7 = false)
	{
		CallbackScope73_0 CS_0024_003C_003E8__locals16 = new CallbackScope73_0();
		CS_0024_003C_003E8__locals16.ronKHCOQxaK = P_4;
		CS_0024_003C_003E8__locals16.l6FKHhsMPoS = P_0;
		CS_0024_003C_003E8__locals16.l6FKHhsMPoS.bwvKb8Buvh7 = false;
		if ((object)healing == null)
		{
			return;
		}
		bool num2 = P_2.Any((Span s) => s.x8yuzI2Rfdw() + CS_0024_003C_003E8__locals16.ronKHCOQxaK >= CS_0024_003C_003E8__locals16.l6FKHhsMPoS.k7dKbPtJ3IH);
		List<Span> list = Step(P_2, CS_0024_003C_003E8__locals16.l6FKHhsMPoS.k7dKbPtJ3IH, P_5);
		if (P_6)
		{
			list = s9aHFfiGEEa(list.Concat(Step(P_2, CS_0024_003C_003E8__locals16.l6FKHhsMPoS.k7dKbPtJ3IH, repeat: false)));
		}
		if (!num2)
		{
			B2ZHFwdD4i0(CS_0024_003C_003E8__locals16.l6FKHhsMPoS, healing, list);
			return;
		}
		CS_0024_003C_003E8__locals16.l6FKHhsMPoS.K53KbDRgIBK = (healing.Iq6uzQqJm7y(), healing.fxJuz9I6Z4j());
		CS_0024_003C_003E8__locals16.l6FKHhsMPoS.IbEKbcJE39r = healing.XFNuzsicmn5();
		if (P_2.Sum((Span s) => (long)s.x8yuzI2Rfdw() - (long)s.Vceuz3Mkw3u() + 1) * ((!P_6) ? 1 : 2) > 4096)
		{
			CS_0024_003C_003E8__locals16.l6FKHhsMPoS.bwvKb8Buvh7 = true;
			return;
		}
		(List<Span>, bool) tuple = mwgHFhaH0ed(P_2, CS_0024_003C_003E8__locals16.l6FKHhsMPoS.k7dKbPtJ3IH, P_3, CS_0024_003C_003E8__locals16.ronKHCOQxaK, P_5, P_6, healing.Iq6uzQqJm7y(), healing.fxJuz9I6Z4j(), P_7);
		if (tuple.Item1.Count > 0)
		{
			CS_0024_003C_003E8__locals16.l6FKHhsMPoS.hCNKbGZ3JaX = tuple.Item1;
			CS_0024_003C_003E8__locals16.l6FKHhsMPoS.TpSKbMg90LM = tuple.Item1.Any((Span s) => s.Vceuz3Mkw3u() != s.x8yuzI2Rfdw());
		}
		CS_0024_003C_003E8__locals16.l6FKHhsMPoS.bwvKb8Buvh7 = tuple.Item2 || tuple.Item1.Count == 0;
	}

	internal static (List<Span>, bool) mwgHFhaH0ed(IReadOnlyList<Span> P_0, int P_1, int P_2, int P_3, bool P_4, bool P_5, int P_6, int P_7, bool P_8 = false)
	{
		CallbackScope74_0 _003C_003Ec__DisplayClass74_2 = default(CallbackScope74_0);
		_003C_003Ec__DisplayClass74_2.sUgKHN65CO0 = P_6;
		_003C_003Ec__DisplayClass74_2.FxnKH2CqdBo = P_7;
		_003C_003Ec__DisplayClass74_2.JVFKHXehtgf = new int[4] { 2147483647, 2147483647, 2147483647, 2147483647 };
		_003C_003Ec__DisplayClass74_2.QSPKHRCq3ww = new int[4] { -1, -1, -1, -1 };
		_003C_003Ec__DisplayClass74_2.r86KHQd14Lk = false;
		CallbackScope74_1 _003C_003Ec__DisplayClass74_3 = default(CallbackScope74_1);
		foreach (Span item in P_0)
		{
			for (int i = item.Vceuz3Mkw3u(); i <= item.x8yuzI2Rfdw(); i++)
			{
				for (int j = 0; j < ((!P_5) ? 1 : 2); j++)
				{
					_003C_003Ec__DisplayClass74_3.ITKKH9bLc8b = P_4 && j == 0;
					_003C_003Ec__DisplayClass74_3.fMYKHpvSVOm = ((i >= P_1) ? ((item.osQuzvu9sLk() + 1) % 4) : item.osQuzvu9sLk());
					_003C_003Ec__DisplayClass74_3.K0dKHssURbl = ((i < P_1 || _003C_003Ec__DisplayClass74_3.fMYKHpvSVOm != 0) ? i : 0);
					if (_003C_003Ec__DisplayClass74_3.ITKKH9bLc8b)
					{
						_003C_003Ec__DisplayClass74_3.K0dKHssURbl -= Math.Min(120, _003C_003Ec__DisplayClass74_3.K0dKHssURbl / 4);
					}
					_003C_003Ec__DisplayClass74_3.uumKHkT6wwn = _003C_003Ec__DisplayClass74_3.K0dKHssURbl >= _003C_003Ec__DisplayClass74_2.sUgKHN65CO0 && _003C_003Ec__DisplayClass74_3.K0dKHssURbl <= _003C_003Ec__DisplayClass74_2.FxnKH2CqdBo;
					int num2 = Math.Min(P_1, i + P_2);
					int num3 = Math.Min(P_1, i + P_3);
					if (P_8 && i < P_1)
					{
						RybH7HCEfxe(num2, num3, item.osQuzvu9sLk(), ref _003C_003Ec__DisplayClass74_2, ref _003C_003Ec__DisplayClass74_3);
						continue;
					}
					if (num2 < P_1)
					{
						RybH7HCEfxe(num2, Math.Min(P_1 - 1, num3), item.osQuzvu9sLk(), ref _003C_003Ec__DisplayClass74_2, ref _003C_003Ec__DisplayClass74_3);
					}
					if (num3 >= P_1)
					{
						int num4 = (item.osQuzvu9sLk() + 1) % 4;
						RybH7HCEfxe((num4 != 0) ? P_1 : 0, (num4 != 0) ? P_1 : 0, num4, ref _003C_003Ec__DisplayClass74_2, ref _003C_003Ec__DisplayClass74_3);
					}
				}
			}
		}
		List<Span> list = new List<Span>();
		for (int k = 0; k < 4; k++)
		{
			if (_003C_003Ec__DisplayClass74_2.QSPKHRCq3ww[k] >= 0)
			{
				list.Add(new Span(_003C_003Ec__DisplayClass74_2.JVFKHXehtgf[k], _003C_003Ec__DisplayClass74_2.QSPKHRCq3ww[k], k));
			}
		}
		return (list, _003C_003Ec__DisplayClass74_2.r86KHQd14Lk);
	}

	private void aLuHFXDEjA6(AttackResInfo P_0)
	{
		CallbackScope75_0 CS_0024_003C_003E8__locals17 = new CallbackScope75_0();
		Pet uXyY66uzLxSp4AAPsCLp2 = new Pet(P_0.OffenseId, P_0.OffenseIndex);
		if (P_0.SkillType != 1 || P_0.SkillId != 3440 || !d5AH7K39ZPs.TryGetValue(uXyY66uzLxSp4AAPsCLp2, out CS_0024_003C_003E8__locals17.qNuKHAOtVn7))
		{
			return;
		}
		CS_0024_003C_003E8__locals17.qNuKHAOtVn7.VyUKbtmKYlF &= P_0.MyIntensify == 0 && !P_0.IsMiss;
		CS_0024_003C_003E8__locals17.qNuKHAOtVn7.w8HKbwVJr3Z |= AJXHF9dEHGD(P_0);
		CS_0024_003C_003E8__locals17.qNuKHAOtVn7.NaVKbRiyYCp |= P_0.MyProxy > 0;
		RageRoundState value;
		HealingEvidence tpOCvQuzttS2t5Xm8Exq = (LUPH7coXWeN.TryGetValue(uXyY66uzLxSp4AAPsCLp2, out value) ? lFZHFtFyPCo(uXyY66uzLxSp4AAPsCLp2, value, P_0) : null);
		RageActionObservation i2xup8KblX6umTfnQxEW2 = CS_0024_003C_003E8__locals17.qNuKHAOtVn7;
		if ((object)i2xup8KblX6umTfnQxEW2.h0ZKbI8SHJg == null)
		{
			i2xup8KblX6umTfnQxEW2.h0ZKbI8SHJg = tpOCvQuzttS2t5Xm8Exq;
		}
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			if (attackAffect.Id == uXyY66uzLxSp4AAPsCLp2.uNjuzDkLDxb() && attackAffect.HasAllHp)
			{
				CS_0024_003C_003E8__locals17.qNuKHAOtVn7.uFHKbQQAB3J = true;
			}
			if (attackAffect.Id == uXyY66uzLxSp4AAPsCLp2.uNjuzDkLDxb() && attackAffect.Index == uXyY66uzLxSp4AAPsCLp2.P3BuzYl4Crd())
			{
				CS_0024_003C_003E8__locals17.qNuKHAOtVn7.MlAKbCLoPVo |= attackAffect.ProVars.Pa > 0;
				CS_0024_003C_003E8__locals17.qNuKHAOtVn7.R86KbhuWjmM |= attackAffect.ProVars.Ve > 0;
				CS_0024_003C_003E8__locals17.qNuKHAOtVn7.uFHKbQQAB3J |= attackAffect.HpVar.HpV < 0 || (attackAffect.HpVar.HitTimes > 0 && attackAffect.HpVar.HpV <= 0) || attackAffect.BuffVars.Any((BuffInfo b) => b.Id == 10);
			}
			if (attackAffect.HpVar.HitTimes != 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0))
			{
				Pet uXyY66uzLxSp4AAPsCLp3 = new Pet(attackAffect.Id, attackAffect.Index);
				if ((!(uXyY66uzLxSp4AAPsCLp3 != uXyY66uzLxSp4AAPsCLp2) || !(uXyY66uzLxSp4AAPsCLp3 != CS_0024_003C_003E8__locals17.qNuKHAOtVn7.nIkKbqVw6wX)) && CS_0024_003C_003E8__locals17.qNuKHAOtVn7.rLxKbkT3430.Add(JsonSerializer.Serialize(new { attackAffect.Id, attackAffect.Index, attackAffect.HpVar })))
				{
					CS_0024_003C_003E8__locals17.qNuKHAOtVn7.LaqKb9tixOc.Add((uXyY66uzLxSp4AAPsCLp3, attackAffect.HpVar));
				}
			}
		}
		AttackAffect[] array = P_0.AttackAffects.Where(delegate(AttackAffect f)
		{
			return f.Id == CS_0024_003C_003E8__locals17.qNuKHAOtVn7.nIkKbqVw6wX.uNjuzDkLDxb() && f.Index == CS_0024_003C_003E8__locals17.qNuKHAOtVn7.nIkKbqVw6wX.P3BuzYl4Crd() && f.HpVar.HitTimes > 0 && f.HpVar.HpV <= 0;
		}).ToArray();
		CS_0024_003C_003E8__locals17.qNuKHAOtVn7.XTLKbNBrNFY |= P_0.MyProxy == 0 && (object)tpOCvQuzttS2t5Xm8Exq != null && CS_0024_003C_003E8__locals17.qNuKHAOtVn7.bpCKbj89Djr >= 0 && array.Length == CS_0024_003C_003E8__locals17.qNuKHAOtVn7.bpCKbj89Djr + 2 && array.All((AttackAffect f) => f.HpVar.HitTimes == 1);
	}

	private void vw7HFRvVE3g()
	{
		using Dictionary<Pet, RageActionObservation>.Enumerator enumerator = d5AH7K39ZPs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			CallbackScope76_0 _003C_003Ec__DisplayClass76_2 = new CallbackScope76_0();
			enumerator.Current.Deconstruct(out var key, out var value);
			Pet uXyY66uzLxSp4AAPsCLp2 = key;
			_003C_003Ec__DisplayClass76_2.hh0KHfqkopm = value;
			CallbackScope76_1 CS_0024_003C_003E8__locals63 = new CallbackScope76_1();
			CS_0024_003C_003E8__locals63.IxbK0gvvtgo = _003C_003Ec__DisplayClass76_2;
			if (!LUPH7coXWeN.TryGetValue(uXyY66uzLxSp4AAPsCLp2, out CS_0024_003C_003E8__locals63.Yy5K0bkLb0H))
			{
				continue;
			}
			((Pet, HpVar), int)[] array = (from x in CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.LaqKb9tixOc.Select<(Pet, HpVar), ((Pet, HpVar), int)>(((Pet Pet, HpVar Hp) change, int index) => (((Pet, HpVar), int))(change, index))
				where x.Item1.Item1 == CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.nIkKbqVw6wX && x.Item1.Item2.HitTimes > 0 && x.Item1.Item2.HpV <= 0
				select x).ToArray();
			int num2 = CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.CE9KbvhOthc;
			int num3 = CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.zfGKbBkhvPO;
			int? num4 = null;
			if (CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.bpCKbj89Djr >= 0 && array.Length == CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.bpCKbj89Djr + 2 && array.All((((Pet Pet, HpVar Hp) change, int index) x) => x.change.Hp.HitTimes == 1))
			{
				int num5 = ((CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.bpCKbj89Djr != 1 || array[0].Item1.Item2.HpV >= -120) ? CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.bpCKbj89Djr : 0);
				num4 = Math.Max(0, -array[num5].Item1.Item2.HpV);
				int item = array[^1].Item2;
				for (int num6 = 0; num6 < item; num6++)
				{
					if (CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.LaqKb9tixOc[num6].Item1 == uXyY66uzLxSp4AAPsCLp2)
					{
						num2 = (num3 = CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.LaqKb9tixOc[num6].Item2.HpLeft);
					}
				}
			}
			CS_0024_003C_003E8__locals63.f1jK0ynepJ7 = MnpHFsMu2CM(num2, num3, num4);
			bool flag = num4.HasValue && (object)CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.h0ZKbI8SHJg != null;
			List<Span> list = (CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.w8HKbwVJr3Z ? gOKHFQEtO2d(CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.D87KbW6h528, CS_0024_003C_003E8__locals63.Yy5K0bkLb0H.k7dKbPtJ3IH, true, true, true, true) : gOKHFQEtO2d(CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.D87KbW6h528, CS_0024_003C_003E8__locals63.Yy5K0bkLb0H.k7dKbPtJ3IH, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.VyUKbtmKYlF, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.N2kKbZ6Z5Ev && flag, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.MlAKbCLoPVo, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.R86KbhuWjmM));
			int num7;
			if (flag)
			{
				num7 = (CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.XTLKbNBrNFY ? 1 : 0);
			}
			else
			{
				num7 = 0;
			}
			bool flag2 = XC4HFNnxpV4((byte)num7 != 0, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.N2kKbZ6Z5Ev, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.NSRKbX51dlB, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.NaVKbRiyYCp, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.uFHKbQQAB3J);
			List<Span> list2 = DBGHF2FDeuv(list, CS_0024_003C_003E8__locals63.Yy5K0bkLb0H.k7dKbPtJ3IH, flag2);
			CS_0024_003C_003E8__locals63.Yy5K0bkLb0H.dF6KbLEugRh = (list.SequenceEqual(CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.D87KbW6h528) ? "" : ((CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.w8HKbwVJr3Z || (CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.MlAKbCLoPVo && CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.R86KbhuWjmM)) ? "本招焚云记录物攻、速度提升，按首焰双强化筛选伤害前满怒来源。" : "本招完整焚云头未见首焰双强化，且双项未封顶、未锁强；排除伤害前已满的首焰来源。"));
			if (!list2.SequenceEqual(list))
			{
				RageRoundState fsehLuKbK7RqNS3ZUwHp = CS_0024_003C_003E8__locals63.Yy5K0bkLb0H;
				fsehLuKbK7RqNS3ZUwHp.dF6KbLEugRh = fsehLuKbK7RqNS3ZUwHp.dF6KbLEugRh + ((CS_0024_003C_003E8__locals63.Yy5K0bkLb0H.dF6KbLEugRh.Length > 0) ? " " : "") + "本招完整焚云结算前无盾，结算中未见新盾或耗盾；排除本应新生护盾的伤害前满怒来源。";
			}
			CS_0024_003C_003E8__locals63.Yy5K0bkLb0H.hCNKbGZ3JaX = s9aHFfiGEEa(list2.Select((Span s) => new Span(Math.Min(CS_0024_003C_003E8__locals63.Yy5K0bkLb0H.k7dKbPtJ3IH, s.Vceuz3Mkw3u() + (CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.N2kKbZ6Z5Ev ? CS_0024_003C_003E8__locals63.f1jK0ynepJ7.Item1 : 0)), Math.Min(CS_0024_003C_003E8__locals63.Yy5K0bkLb0H.k7dKbPtJ3IH, s.x8yuzI2Rfdw() + CS_0024_003C_003E8__locals63.f1jK0ynepJ7.Item2), s.osQuzvu9sLk())));
			cVoHFACCk94(CS_0024_003C_003E8__locals63.Yy5K0bkLb0H, CS_0024_003C_003E8__locals63.Yy5K0bkLb0H.hCNKbGZ3JaX, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.LmfKbU9W2Vl, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.XyjKbmJsYTW, list2, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.N2kKbZ6Z5Ev ? CS_0024_003C_003E8__locals63.f1jK0ynepJ7.Item1 : 0, CS_0024_003C_003E8__locals63.f1jK0ynepJ7.Item2);
			l9QHFCk0lhW(CS_0024_003C_003E8__locals63.Yy5K0bkLb0H, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.h0ZKbI8SHJg, list2, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.N2kKbZ6Z5Ev ? CS_0024_003C_003E8__locals63.f1jK0ynepJ7.Item1 : 0, CS_0024_003C_003E8__locals63.f1jK0ynepJ7.Item2, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.LmfKbU9W2Vl, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.XyjKbmJsYTW, true);
			PCFHFU5HGoj(uXyY66uzLxSp4AAPsCLp2, CS_0024_003C_003E8__locals63.Yy5K0bkLb0H, CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.CGcKb24jKsf, ((object)CS_0024_003C_003E8__locals63.IxbK0gvvtgo.hh0KHfqkopm.h0ZKbI8SHJg != null) ? CS_0024_003C_003E8__locals63.f1jK0ynepJ7.Item2 : 0);
			CS_0024_003C_003E8__locals63.Yy5K0bkLb0H.PxRKbSnS2y5 = !num4.HasValue || CS_0024_003C_003E8__locals63.f1jK0ynepJ7.Item1 != CS_0024_003C_003E8__locals63.f1jK0ynepJ7.Item2;
		}
	}

	internal static List<Span> gOKHFQEtO2d(IReadOnlyList<Span> P_0, int P_1, bool P_2, bool P_3, bool P_4, bool P_5)
	{
		int num = 5;
		while (P_1 > 0)
		{
			while (P_2)
			{
				while (P_3 && P_4 == P_5)
				{
					List<Span> list = new List<Span>();
					while (true)
					{
						IEnumerator<Span> enumerator = P_0.GetEnumerator();
						num = 12;
						while (true)
						{
							switch (num)
							{
							case 993:
								break;
							case 12:
								try
								{
									while (enumerator.MoveNext())
									{
										Span current = enumerator.Current;
										if (P_4)
										{
											if (current.osQuzvu9sLk() == 0 && current.x8yuzI2Rfdw() >= P_1)
											{
												list.Add(new Span(P_1, P_1, 0));
											}
										}
										else if (current.osQuzvu9sLk() != 0)
										{
											list.Add(current);
										}
										else if (current.Vceuz3Mkw3u() < P_1)
										{
											list.Add(new Span(current.Vceuz3Mkw3u(), Math.Min(current.x8yuzI2Rfdw(), P_1 - 1), 0));
										}
									}
								}
								finally
								{
									enumerator?.Dispose();
								}
								goto case 0;
							case 3:
								return new List<Span>(P_0);
							case 2:
								goto end_IL_000c;
							case 0:
								if (list.Count > 0)
								{
									return s9aHFfiGEEa(list);
								}
								goto case 3;
							case 5:
								goto end_IL_00fa;
							case 4:
								goto IL_0122;
							default:
								goto IL_0127;
							}
							continue;
							end_IL_000c:
							break;
						}
						continue;
						end_IL_00fa:
						break;
					}
					goto IL_011c;
					IL_0127:;
				}
				break;
				IL_0122:;
			}
			break;
			IL_011c:;
		}
		return new List<Span>(P_0);
	}

	internal static bool XC4HFNnxpV4(bool P_0, bool P_1, int? P_2, bool P_3, bool P_4)
	{
		if (P_0 && P_1 && P_2 == 0)
		{
			if (!P_3)
			{
				return !P_4;
			}
		}
		return false;
	}

	internal static List<Span> DBGHF2FDeuv(IReadOnlyList<Span> P_0, int P_1, bool P_2)
	{
		if (P_1 > 0)
		{
			if (P_2)
			{
				List<Span> list = new List<Span>();
				foreach (Span item in P_0)
				{
					int num2 = item.osQuzvu9sLk();
					bool flag;
					if ((uint)(num2 - 1) > 1u)
					{
						flag = false;
					}
					else
					{
						flag = true;
					}
					if (!flag)
					{
						list.Add(item);
					}
					else if (item.Vceuz3Mkw3u() < P_1)
					{
						list.Add(new Span(item.Vceuz3Mkw3u(), Math.Min(item.x8yuzI2Rfdw(), P_1 - 1), item.osQuzvu9sLk()));
					}
				}
				if (list.Count <= 0)
				{
					return new List<Span>(P_0);
				}
				return s9aHFfiGEEa(list);
			}
		}
		return new List<Span>(P_0);
	}

	private static bool AJXHF9dEHGD(AttackResInfo P_0)
	{
		if (!P_0.IsMiss && P_0.MyIntensify == 0)
		{
			int num2 = default(int);
			List<AttackAffect>.Enumerator enumerator = default(List<AttackAffect>.Enumerator);
			while (true)
			{
				IL_025c:
				if (P_0.OffenseId == P_0.DefenseId)
				{
					int num = 10;
					while (true)
					{
						switch (num)
						{
						case 990:
							break;
						case 10:
							goto end_IL_0007;
						case 1:
							goto IL_0044;
						case 2:
							goto IL_0246;
						default:
							goto IL_025c;
						}
						continue;
						end_IL_0007:
						break;
					}
					break;
				}
				num2 = 0;
				goto IL_0246;
				IL_0246:
				enumerator = P_0.AttackAffects.GetEnumerator();
				goto IL_0044;
				IL_0044:
				try
				{
					while (enumerator.MoveNext())
					{
						AttackAffect current = enumerator.Current;
						if (current.Id == P_0.DefenseId && current.Index == P_0.DefenseIndex)
						{
							HpVar hpVar = current.HpVar;
							if ((object)hpVar != null && hpVar.HitTimes > 0 && hpVar.HpV < 0)
							{
								return num2 == 2;
							}
						}
						if (num2 == 2)
						{
							continue;
						}
						if (current.Id != P_0.OffenseId || current.Index != P_0.OffenseIndex)
						{
							continue;
						}
						SpiritProps proVars = current.ProVars;
						if ((object)proVars != null && proVars.Pa == 0 && proVars.Pd == 0 && proVars.Ma == 0 && proVars.Md == 0 && proVars.Ve == 0)
						{
							if (proVars.Sp == 0 && proVars.Dp == 0 && proVars.Crit == 0)
							{
								continue;
							}
						}
						SpiritProps spiritProps = ((num2 == 0) ? new SpiritProps(1, 0, 0, 0, 0, 0, 0, 0) : new SpiritProps(0, 0, 0, 0, 1, 0, 0, 0));
						if (!(current.ProVars != spiritProps))
						{
							HpVar hpVar = current.HpVar;
							if ((object)hpVar != null && hpVar.HitTimes == 0 && hpVar.HpV == 0 && current.BuffVars.Count == 0)
							{
								num2++;
								continue;
							}
						}
						return false;
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
				return false;
			}
		}
		return false;
	}

	private void cJCHFk0RYAy(AttackResInfo P_0)
	{
		CallbackScope81_0 CS_0024_003C_003E8__locals6 = new CallbackScope81_0();
		CS_0024_003C_003E8__locals6.zOgK00Zhd8L = new Pet(P_0.OffenseId, P_0.OffenseIndex);
		if (P_0.SkillType != 1 || P_0.SkillId != 3441 || !j8oH7PQyGTU.TryGetValue(CS_0024_003C_003E8__locals6.zOgK00Zhd8L, out RageCandidateState value))
		{
			return;
		}
		if ((object)value.peoKbdsw9ij == null)
		{
			if (LUPH7coXWeN.TryGetValue(CS_0024_003C_003E8__locals6.zOgK00Zhd8L, out RageRoundState value2))
			{
				value.peoKbdsw9ij = lFZHFtFyPCo(CS_0024_003C_003E8__locals6.zOgK00Zhd8L, value2, P_0);
			}
		}
		value.v26Kb7sGbrA |= value.moDKb4uVKx1[4] >= 0 && AJXHF9dEHGD(P_0);
		using IEnumerator<AttackAffect> enumerator = P_0.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals6.zOgK00Zhd8L.uNjuzDkLDxb() && f.Index == CS_0024_003C_003E8__locals6.zOgK00Zhd8L.P3BuzYl4Crd()).GetEnumerator();
		int num3 = default(int);
		IEnumerator<BuffInfo> enumerator2 = default(IEnumerator<BuffInfo>);
		while (enumerator.MoveNext())
		{
			while (true)
			{
				IL_00e3:
				AttackAffect current = enumerator.Current;
				string item = JsonSerializer.Serialize(new { current.ProVars, current.BuffVars });
				while (value.sv6KbFXWGaP.Add(item))
				{
					while (true)
					{
						IL_018b:
						int[] array = new int[8]
						{
							current.ProVars.Pa,
							current.ProVars.Pd,
							current.ProVars.Ma,
							current.ProVars.Md,
							current.ProVars.Ve,
							current.ProVars.Sp,
							current.ProVars.Dp,
							current.ProVars.Crit
						};
						int num2 = 15;
						while (true)
						{
							switch (num2)
							{
							case 995:
								break;
							case 0:
								goto end_IL_0097;
							default:
								goto IL_00e3;
							case 15:
								num3 = 0;
								goto case 4;
							case 3:
								try
								{
									while (enumerator2.MoveNext())
									{
										BuffInfo current2 = enumerator2.Current;
										value.cUgKbidCYDN.Add(current2.Id);
									}
								}
								finally
								{
									enumerator2?.Dispose();
								}
								goto end_IL_00cf;
							case 1:
								value.kgYKbeU0Rt3[num3] += array[num3];
								goto case 7;
							case 7:
								num3++;
								goto case 4;
							case 4:
								if (num3 < 8)
								{
									goto case 1;
								}
								goto case 6;
							case 2:
								goto IL_018b;
							case 6:
								enumerator2 = current.BuffVars.Where(delegate(BuffInfo b)
								{
									if (b.BuffType == 2)
									{
										byte id = b.Id;
										if (id >= 1)
										{
											return id <= 13;
										}
										return false;
									}
									return false;
								}).GetEnumerator();
								goto case 3;
							}
							continue;
							end_IL_0097:
							break;
						}
						break;
					}
					continue;
					end_IL_00cf:
					break;
				}
				break;
			}
		}
	}

	private void b6BHFpXWsJY()
	{
		using Dictionary<Pet, RageCandidateState>.Enumerator enumerator = j8oH7PQyGTU.GetEnumerator();
		while (enumerator.MoveNext())
		{
			CallbackScope82_0 CS_0024_003C_003E8__locals42 = new CallbackScope82_0();
			enumerator.Current.Deconstruct(out var key, out var value);
			Pet uXyY66uzLxSp4AAPsCLp2 = key;
			CS_0024_003C_003E8__locals42.HPoK0GpCbk3 = value;
			if (!LUPH7coXWeN.TryGetValue(uXyY66uzLxSp4AAPsCLp2, out CS_0024_003C_003E8__locals42.MthK06Qi4MK))
			{
				continue;
			}
			int num2 = CS_0024_003C_003E8__locals42.HPoK0GpCbk3.cUgKbidCYDN.Count;
			int num3 = num2;
			bool flag = CS_0024_003C_003E8__locals42.HPoK0GpCbk3.jhdKbYYg5nQ.Any((Span s) => s.osQuzvu9sLk() == 0 && s.x8yuzI2Rfdw() + 30 * (CS_0024_003C_003E8__locals42.HPoK0GpCbk3.cUgKbidCYDN.Count + CS_0024_003C_003E8__locals42.HPoK0GpCbk3.moDKb4uVKx1.Count((int n) => n < 0)) >= CS_0024_003C_003E8__locals42.MthK06Qi4MK.k7dKbPtJ3IH);
			for (int num4 = 0; num4 < 8; num4++)
			{
				if (CS_0024_003C_003E8__locals42.HPoK0GpCbk3.moDKb4uVKx1[num4] < 0)
				{
					num3++;
					if ((CS_0024_003C_003E8__locals42.HPoK0GpCbk3.moDKb4uVKx1[num4] != -1 || ((num4 != 0 || !(CS_0024_003C_003E8__locals42.HPoK0GpCbk3.EBIKbnAr3an || flag)) && !(num4 == 4 && flag))) && CS_0024_003C_003E8__locals42.HPoK0GpCbk3.moDKb4uVKx1[num4] + CS_0024_003C_003E8__locals42.HPoK0GpCbk3.kgYKbeU0Rt3[num4] >= 0)
					{
						num2++;
					}
				}
			}
			List<Span> list = CS_0024_003C_003E8__locals42.HPoK0GpCbk3.jhdKbYYg5nQ;
			CS_0024_003C_003E8__locals42.Hr5K0Mq2Jy9 = 30 * num2;
			CS_0024_003C_003E8__locals42.jnGK0oPuNYe = 30 * num3;
			if (CS_0024_003C_003E8__locals42.HPoK0GpCbk3.v26Kb7sGbrA && list.Any((Span s) => s.osQuzvu9sLk() == 0 && s.x8yuzI2Rfdw() + CS_0024_003C_003E8__locals42.jnGK0oPuNYe >= CS_0024_003C_003E8__locals42.MthK06Qi4MK.k7dKbPtJ3IH))
			{
				list = new List<Span>
				{
					new Span(CS_0024_003C_003E8__locals42.MthK06Qi4MK.k7dKbPtJ3IH, CS_0024_003C_003E8__locals42.MthK06Qi4MK.k7dKbPtJ3IH, 0)
				};
				CS_0024_003C_003E8__locals42.Hr5K0Mq2Jy9 = (CS_0024_003C_003E8__locals42.jnGK0oPuNYe = 0);
				CS_0024_003C_003E8__locals42.MthK06Qi4MK.dF6KbLEugRh = "本招烜角实收首焰的物攻、速度提升，确认净化后已满怒。";
			}
			CS_0024_003C_003E8__locals42.MthK06Qi4MK.hCNKbGZ3JaX = s9aHFfiGEEa(list.Select((Span s) => new Span(Math.Min(CS_0024_003C_003E8__locals42.MthK06Qi4MK.k7dKbPtJ3IH, s.Vceuz3Mkw3u() + CS_0024_003C_003E8__locals42.Hr5K0Mq2Jy9), Math.Min(CS_0024_003C_003E8__locals42.MthK06Qi4MK.k7dKbPtJ3IH, s.x8yuzI2Rfdw() + CS_0024_003C_003E8__locals42.jnGK0oPuNYe), s.osQuzvu9sLk())));
			cVoHFACCk94(CS_0024_003C_003E8__locals42.MthK06Qi4MK, CS_0024_003C_003E8__locals42.MthK06Qi4MK.hCNKbGZ3JaX, CS_0024_003C_003E8__locals42.HPoK0GpCbk3.gNqKbaZafT8, CS_0024_003C_003E8__locals42.HPoK0GpCbk3.Vr8Kb3AEsR6);
			l9QHFCk0lhW(CS_0024_003C_003E8__locals42.MthK06Qi4MK, CS_0024_003C_003E8__locals42.HPoK0GpCbk3.peoKbdsw9ij, list, CS_0024_003C_003E8__locals42.Hr5K0Mq2Jy9, CS_0024_003C_003E8__locals42.jnGK0oPuNYe, CS_0024_003C_003E8__locals42.HPoK0GpCbk3.gNqKbaZafT8, CS_0024_003C_003E8__locals42.HPoK0GpCbk3.Vr8Kb3AEsR6);
			PCFHFU5HGoj(uXyY66uzLxSp4AAPsCLp2, CS_0024_003C_003E8__locals42.MthK06Qi4MK, CS_0024_003C_003E8__locals42.HPoK0GpCbk3.OjrKbVIVZVT, ((object)CS_0024_003C_003E8__locals42.HPoK0GpCbk3.peoKbdsw9ij != null) ? CS_0024_003C_003E8__locals42.jnGK0oPuNYe : 0);
		}
	}

	internal static (int, int) MnpHFsMu2CM(int P_0, int P_1, int? P_2)
	{
		P_0 = Math.Max(0, P_0);
		P_1 = Math.Max(P_0, P_1);
		long num = 2L * (long)Math.Max(0, P_2.GetValueOrDefault()) + P_0;
		long num3 = (P_2.HasValue ? (2L * (long)Math.Max(0, P_2.Value) + P_1) : 1200);
		return ((int)Math.Min(120L, num / 10), (int)Math.Min(120L, num3 / 10));
	}

	private static List<Span> Step(IEnumerable<Span> states, int cap, bool repeat)
	{
		List<Span> list = new List<Span>();
		using (IEnumerator<Span> enumerator = states.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Span current = enumerator.Current;
				int val = current.Vceuz3Mkw3u();
				int val2 = current.x8yuzI2Rfdw();
				val = Math.Max(0, val);
				val2 = Math.Max(val, val2);
				if (val < cap)
				{
					list.Add(new Span(val, Math.Min(cap - 1, val2), current.osQuzvu9sLk()));
				}
				if (val2 >= cap)
				{
					int num2 = current.osQuzvu9sLk() + 1;
					list.Add((num2 >= 4) ? new Span(0, 0, 0) : new Span(cap, cap, num2));
				}
			}
		}
		IEnumerable<Span> enumerable2;
		if (!repeat)
		{
			IEnumerable<Span> enumerable = list;
			enumerable2 = enumerable;
		}
		else
		{
			enumerable2 = list.Select(delegate(Span s)
			{
				(int, int) tuple = YakRageHpReduction.NXyHFJC0jT7(s.Vceuz3Mkw3u(), s.x8yuzI2Rfdw());
				return new Span(tuple.Item1, tuple.Item2, s.osQuzvu9sLk());
			});
		}
		return s9aHFfiGEEa(enumerable2);
	}

	private static List<Span> sOtHFTe5ETp(IReadOnlyList<Span> P_0, int P_1, int P_2, int P_3)
	{
		List<Span> list = new List<Span>();
		using (IEnumerator<Span> enumerator = P_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Span current = enumerator.Current;
				if (current.Vceuz3Mkw3u() < P_1)
				{
					list.Add(new Span(Math.Min(P_1, current.Vceuz3Mkw3u() + P_2), Math.Min(P_1, Math.Min(P_1 - 1, current.x8yuzI2Rfdw()) + P_3), current.osQuzvu9sLk()));
				}
				else
				{
				}
				if (current.x8yuzI2Rfdw() >= P_1)
				{
					int num3 = current.osQuzvu9sLk() + 1;
					list.Add((num3 >= 4) ? new Span(0, 0, 0) : new Span(P_1, P_1, num3));
				}
			}
		}
		return s9aHFfiGEEa(list);
	}

	private void cVoHFACCk94(RageRoundState P_0, IEnumerable<Span> P_1, bool P_2, bool P_3, IReadOnlyList<Span>? beforeDamageGain = null, int P_5 = 0, int P_6 = 0)
	{
		CallbackScope86_0 CS_0024_003C_003E8__locals3 = new CallbackScope86_0();
		CS_0024_003C_003E8__locals3.jlqK0xM41nO = P_2;
		List<Span> list = ((beforeDamageGain == null) ? Step(P_1, P_0.k7dKbPtJ3IH, repeat: false) : sOtHFTe5ETp(beforeDamageGain, P_0.k7dKbPtJ3IH, P_5, P_6));
		P_0.NkZKbORayR1 = null;
		P_0.ejuKbre1tRi = "";
		if (CS_0024_003C_003E8__locals3.jlqK0xM41nO && !P_3)
		{
			if (list.Min((Span s) => s.Vceuz3Mkw3u()) == list.Max((Span s) => s.x8yuzI2Rfdw()))
			{
				int num2 = list[0].Vceuz3Mkw3u();
				int item = YakRageHpReduction.NXyHFJC0jT7(num2, num2).Item1;
				P_0.NkZKbORayR1 = new DeductionReadout(PXyH74ohY0h, num2, num2 - item, item);
				P_0.ejuKbre1tRi = $"本次连续惩罚：{num2}−{num2 - item}＝{item}（本招收益及满怒结算之后）。";
			}
		}
		P_0.hCNKbGZ3JaX = s9aHFfiGEEa(list.Select(delegate(Span s)
		{
			(int, int) tuple = (CS_0024_003C_003E8__locals3.jlqK0xM41nO ? YakRageHpReduction.NXyHFJC0jT7(s.Vceuz3Mkw3u(), s.x8yuzI2Rfdw()) : (s.Vceuz3Mkw3u(), s.x8yuzI2Rfdw()));
			return new Span(tuple.Item1, tuple.Item2, s.osQuzvu9sLk());
		}));
		if (P_3)
		{
			P_0.hCNKbGZ3JaX = s9aHFfiGEEa(P_0.hCNKbGZ3JaX.Concat(list));
		}
	}

	private static void HCBHF1HbEGM(RageRoundState P_0, int P_1, int P_2)
	{
		CallbackScope87_0 CS_0024_003C_003E8__locals9 = new CallbackScope87_0();
		CS_0024_003C_003E8__locals9.UnyK0rFaIyX = P_0;
		CS_0024_003C_003E8__locals9.P2XK05xiKp3 = P_1;
		CS_0024_003C_003E8__locals9.atJK0LtToXN = P_2;
		CS_0024_003C_003E8__locals9.UnyK0rFaIyX.hCNKbGZ3JaX = s9aHFfiGEEa(CS_0024_003C_003E8__locals9.UnyK0rFaIyX.hCNKbGZ3JaX.Select((Span s) => new Span(Math.Min(CS_0024_003C_003E8__locals9.UnyK0rFaIyX.k7dKbPtJ3IH, s.Vceuz3Mkw3u() + CS_0024_003C_003E8__locals9.P2XK05xiKp3), Math.Min(CS_0024_003C_003E8__locals9.UnyK0rFaIyX.k7dKbPtJ3IH, s.x8yuzI2Rfdw() + CS_0024_003C_003E8__locals9.atJK0LtToXN), s.osQuzvu9sLk())));
	}

	private static List<Span> s9aHFfiGEEa(IEnumerable<Span> P_0)
	{
		return (from s in P_0
			group s by s.osQuzvu9sLk() into g
			select new Span(g.Min((Span s) => s.Vceuz3Mkw3u()), g.Max((Span s) => s.x8yuzI2Rfdw()), g.Key) into s
			orderby s.osQuzvu9sLk()
			select s).ToList();
	}

	internal static (string, string) h7qHFzG21wL(int P_0, int P_1)
	{
		if (P_0 != P_1)
		{
			return ("焰影：待核实（当前证据不能唯一确定层数）", "");
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
		defaultInterpolatedStringHandler.AppendLiteral("焰影：");
		defaultInterpolatedStringHandler.AppendFormatted(P_0);
		defaultInterpolatedStringHandler.AppendLiteral("/4（全局保留）");
		return (defaultInterpolatedStringHandler.ToStringAndClear(), $" · 焰影 {P_0}/4");
	}

	private bool f43H7b1m8eJ()
	{
		int num = 2;
		bool flag = default(bool);
		while (true)
		{
			switch (num)
			{
			case 990:
				continue;
			case 2:
				flag = false;
				goto default;
			case 0:
				break;
			default:
				foreach (KeyValuePair<Pet, RageRoundState> item in LUPH7coXWeN)
				{
					Pet key = item.Key;
					RageRoundState value = item.Value;
					SpiritState spiritState = sEpHFYUMb57(key);
					if (spiritState == null)
					{
						continue;
					}
					if (!jJrHF4FWYST(key))
					{
						flag |= spiritState.TalentDisplayMarks.Remove("yak/self");
						continue;
					}
					int num2 = value.hCNKbGZ3JaX.Min((Span s) => s.Vceuz3Mkw3u());
					int num3 = value.hCNKbGZ3JaX.Max((Span s) => s.x8yuzI2Rfdw());
					int num4 = value.hCNKbGZ3JaX.Min((Span s) => s.osQuzvu9sLk());
					int num5 = value.hCNKbGZ3JaX.Max((Span s) => s.osQuzvu9sLk());
					(string, string) tuple = h7qHFzG21wL(num4, num5);
					string text = "";
					StringBuilder stringBuilder = new StringBuilder("反刍");
					if (value.k7dKbPtJ3IH > 0)
					{
						string text2 = $"{PetSlotListFormatter.TmTgCsfTxWl(num2, num3)}/{value.k7dKbPtJ3IH}";
						text = "怒火值 " + text2;
						stringBuilder.Append("\n怒火值：").Append(text2);
					}
					if (num4 == num5)
					{
						text += ((text.Length > 0) ? tuple.Item2 : $"焰影 {num4}/4");
					}
					stringBuilder.Append('\n').Append(tuple.Item1);
					if (value.PxRKbSnS2y5 && num2 != num3)
					{
						stringBuilder.Append("\n焚云炽翼按威力伤害×0.2+当前精力×0.1计算，上限120；当前帧未区分威力段与固伤段。");
					}
					if (value.dF6KbLEugRh.Length > 0)
					{
						stringBuilder.Append('\n').Append(value.dF6KbLEugRh);
					}
					if (value.bwvKb8Buvh7)
					{
						stringBuilder.Append("\n本招回血读取阶段仍未确认；保留已结算的焰影／爆发，不从旧阶段读数回滚。");
					}
					if (key.uNjuzDkLDxb() == gtIH70EqkXn.RivalUin && spiritState.TalentId == 0)
					{
						stringBuilder.Append("\n对方血脉未公开，以上仅按反刍候选推断。");
					}
					if (value.RtpKb65JkXf != 0)
					{
						stringBuilder.Append("\n上次主动技能：").Append(tC9H7nKDtfy?.Skill(value.RtpKb65JkXf)?.Name ?? ("#" + value.RtpKb65JkXf));
					}
					if (value.xE0KboiP4Tr)
					{
						stringBuilder.Append("\n连续使用判定待确认。");
					}
					if (value.IbEKbcJE39r.Length > 0)
					{
						stringBuilder.Append('\n').Append(value.IbEKbcJE39r);
					}
					if (value.ejuKbre1tRi.Length > 0)
					{
						stringBuilder.Append('\n').Append(value.ejuKbre1tRi);
					}
					if (value.hSaKb5wQ0xR.Length > 0)
					{
						stringBuilder.Append('\n').Append(value.hSaKb5wQ0xR);
					}
					(int, int)? k53KbDRgIBK = value.K53KbDRgIBK;
					if (k53KbDRgIBK.HasValue)
					{
						(int, int) valueOrDefault = k53KbDRgIBK.GetValueOrDefault();
						if (valueOrDefault.Item1 == valueOrDefault.Item2)
						{
							StringBuilder stringBuilder2 = stringBuilder;
							StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
							handler.AppendLiteral("\n本招回血读取怒火：");
							handler.AppendFormatted(valueOrDefault.Item1);
							handler.AppendLiteral("。");
							stringBuilder2.Append(ref handler);
						}
					}
					stringBuilder.Append("\n满怒焰影先于连续同招消费；焚云的伤害转怒火不反向触发本招威力前满怒，其他前置收益按各招条件结算。");
					TalentDisplayMark talentDisplayMark = new TalentDisplayMark("yak_rage", stringBuilder.ToString(), null, HoverOnly: true, text);
					if (spiritState.TalentDisplayMarks.TryGetValue("yak/self", out TalentDisplayMark value2))
					{
						if (!(value2 != talentDisplayMark))
						{
							continue;
						}
					}
					spiritState.TalentDisplayMarks["yak/self"] = talentDisplayMark;
					flag = true;
				}
				break;
			}
			break;
		}
		return flag;
	}

	internal (int, int, int, int)? cqoH7yN5oZY(uint P_0, byte P_1)
	{
		if (!LUPH7coXWeN.TryGetValue(new Pet(P_0, P_1), out RageRoundState value))
		{
			return null;
		}
		return (value.hCNKbGZ3JaX.Min((Span p) => p.Vceuz3Mkw3u()), value.hCNKbGZ3JaX.Max((Span p) => p.x8yuzI2Rfdw()), value.hCNKbGZ3JaX.Min((Span p) => p.osQuzvu9sLk()), value.hCNKbGZ3JaX.Max((Span p) => p.osQuzvu9sLk()));
	}

	public DeductionReadout? ReadDeduction(uint uid, byte index)
	{
		return LUPH7coXWeN.GetValueOrDefault(new Pet(uid, index))?.NkZKbORayR1;
	}

	public (int Min, int Max)? ReadHealingMoment(uint uid, byte index)
	{
		return LUPH7coXWeN.GetValueOrDefault(new Pet(uid, index))?.K53KbDRgIBK;
	}

	[CompilerGenerated]
	internal static void jRrH7g0c2eG(int P_0, int P_1, int P_2, ref CallbackScope74_0 P_3)
	{
		P_3.JVFKHXehtgf[P_2] = Math.Min(P_3.JVFKHXehtgf[P_2], P_0);
		P_3.QSPKHRCq3ww[P_2] = Math.Max(P_3.QSPKHRCq3ww[P_2], P_1);
	}

	[CompilerGenerated]
	internal static void RybH7HCEfxe(int P_0, int P_1, int P_2, ref CallbackScope74_0 P_3, ref CallbackScope74_1 P_4)
	{
		if (P_4.ITKKH9bLc8b)
		{
			P_0 -= Math.Min(120, P_0 / 4);
			P_1 -= Math.Min(120, P_1 / 4);
		}
		if (P_4.uumKHkT6wwn)
		{
			if (P_2 != P_4.fMYKHpvSVOm)
			{
				jRrH7g0c2eG(P_0, P_1, P_2, ref P_3);
				P_3.r86KHQd14Lk |= P_0 < P_3.sUgKHN65CO0 || P_1 > P_3.FxnKH2CqdBo;
			}
			else
			{
				jRrH7g0c2eG(P_4.K0dKHssURbl, P_4.K0dKHssURbl, P_4.fMYKHpvSVOm, ref P_3);
				P_3.r86KHQd14Lk |= P_0 != P_4.K0dKHssURbl || P_1 != P_4.K0dKHssURbl;
			}
		}
		int num = Math.Max(P_0, P_3.sUgKHN65CO0);
		int num3 = Math.Min(P_1, P_3.FxnKH2CqdBo);
		if (num <= num3)
		{
			jRrH7g0c2eG(num, num3, P_2, ref P_3);
		}
	}

	static YakRageMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
